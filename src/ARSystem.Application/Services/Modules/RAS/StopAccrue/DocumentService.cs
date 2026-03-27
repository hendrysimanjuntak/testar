using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.EmailHelper;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.Email;
using ARSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace ARSystem.Application.Services.Modules.RAS.StopAccrue
{
    public class DocumentService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext, IConfiguration config) : IDocumentService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<DocumentDto> GetData(int trxStopAccrueID)
        {
            var headerData = await serviceProvider.GetRequiredService<ItrxStopAccrueService>().GetListAsync(filter: f => f.ID == trxStopAccrueID).ConfigureAwait(false);
            var submissionType = await serviceProvider.GetRequiredService<ImstStopAccrueSubmissionTypeService>().GetListAsync(filter: f => headerData.Select(h => h.SubmissionTypeID).Contains(f.ID)).ConfigureAwait(false);
            var criteriaData = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaService>().GetListAsync(filter: f => headerData.Select(h => h.ID).Contains(f.TrxStopAccrueID) && f.IsActive == true).ConfigureAwait(false);
            var soNumbData = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>().GetListAsync(filter: f => criteriaData.Select(c => c.ID).Contains(f.TrxStopAccrueCriteriaID)).ConfigureAwait(false);
            var detailCase = await serviceProvider.GetRequiredService<ImstStopAccrueDetailCaseService>().GetListAsync(filter: f => criteriaData.Select(x => x.MstStopAccrueDetailCaseID).Contains(f.ID)).ConfigureAwait(false);
            var categoryCase = await serviceProvider.GetRequiredService<ImstStopAccrueCategoryCaseService>().GetListAsync().ConfigureAwait(false);
            var soNumberInfo = await serviceProvider.GetRequiredService<IvwStopAccrueSiteService>().GetListAsync(filter: f => soNumbData.Select(x => x.SONumber).Contains(f.SoNumber)).ConfigureAwait(false);
            var PICInfo = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => detailCase.Select(x => x.PICDivision).Contains(f.DivisionCode) && f.Resign_status == "N" && f.LevelPositionID == "4" && f.PositionName.Contains("Division Head")).ConfigureAwait(false);
            if (!PICInfo.Any())
            {
                PICInfo = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => _user.DivisionCode.Contains(f.DivisionCode) && f.Resign_status == "N" && f.LevelPositionID == "4" && f.PositionName.Contains("Division Head")).ConfigureAwait(false);
            }
            var CFO_Pres = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => new List<string> { "PC637", "PC001" }.Contains(f.PositionCode) && f.Resign_status == "N").ConfigureAwait(false);
            var requestorInfo = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => f.Employ_Id_TBGSYS == headerData.FirstOrDefault().CreatedBy && f.Resign_status == "N").ConfigureAwait(false);
            var documentData = (from h in headerData
                                join st in submissionType on h.SubmissionTypeID equals st.ID
                                join c in criteriaData on h.ID equals c.TrxStopAccrueID
                                join so in soNumbData on c.ID equals so.TrxStopAccrueCriteriaID
                                group so by new { st.SubmissionType, h.RequestNumber, h.StartEffectiveDate, h.EndEffectiveDate } into r
                                select new DocumentDto
                                {
                                    SubmissionType = r.Key.SubmissionType,
                                    RequestNumber = r.Key.RequestNumber,
                                    HACMonth = pGetMonthName(r.Key.StartEffectiveDate),
                                    HACYear = r.Key.StartEffectiveDate?.Year ?? 0,
                                    RangeHold = pGetRangeMonth(r.Key.StartEffectiveDate, r.Key.EndEffectiveDate),
                                    CountSONumber = r.Count(),
                                    SumAdjustmentAccrue = pConvertToMillion(r.Sum(x => x.AdjustmentRevenue)),
                                    SumRevenueAmount = pConvertToMillion(r.Sum(x => x.RevenueAmount)),
                                });
            var PICDetail = (from c in criteriaData
                             join d in detailCase on c.MstStopAccrueDetailCaseID equals d.ID
                             join ca in categoryCase on d.mstStopAccrueCategoryCaseID equals ca.ID
                             from p in PICInfo
                             where d.PICDivision == "All" || d.PICDivision == p.DivisionCode
                             join so in soNumbData on c.ID equals so.TrxStopAccrueCriteriaID
                             join si in soNumberInfo on so.SONumber equals si.SoNumber
                             group so by new { p.name, p.DivisionCode, p.DirectorateCode, si.CustomerID, ca.Category, d.RootCause, d.DetailName } into r
                             select new DocumentPICDetailDto
                             {
                                 PIC = r.Key.name,
                                 PICDivision = r.Key.DivisionCode,
                                 DirectorateCode = r.Key.DirectorateCode,
                                 CountSONumberPIC = r.Count(),
                                 Operator = r.Key.CustomerID,
                                 CategoryCase = r.Key.Category,
                                 IsInternal = r.Key.Category?.Equals("Internal", StringComparison.OrdinalIgnoreCase) == true ? "v" : "",
                                 IsExternal = r.Key.Category?.Equals("External", StringComparison.OrdinalIgnoreCase) == true ? "v" : "",
                                 DetailCase = r.Key.DetailName,
                                 RootCause = r.Key.RootCause,
                                 SumRevenueAmount = pConvertToMillion(r.Sum(x => x.RevenueAmount))
                             }).ToList();


            var picAmountRequested = await serviceProvider.GetRequiredService<IvwStopAccruePICAmountService>().GetListAsync(filter: f => PICDetail.Select(x => x.PICDivision).Contains(f.PICDivision) && f.TrxStopAccrueID == trxStopAccrueID).ConfigureAwait(false);
            var thresholdYear = await serviceProvider.GetRequiredService<ImstStopAccrueThresholdService>()
                                .GetListAsync(filter: f => PICDetail.Select(x => x.DirectorateCode).Contains(f.Directorate) && f.IsActive == true, orderBy: o => o.OrderByDescending(z => z.PeriodYear))
                                .ConfigureAwait(false);

            var thresholdPIC = await serviceProvider.GetRequiredService<ImstStopAccrueThresholdService>().GetListAsync(filter: f => PICDetail.Select(x => x.DirectorateCode).Contains(f.Directorate) && f.IsActive == true && f.PeriodYear == thresholdYear.FirstOrDefault().PeriodYear).ConfigureAwait(false);

            var thresholdMap = thresholdPIC.ToDictionary(x => x.Directorate, x => x.Amount);
            //var amountMap = picAmountRequested.ToDictionary(x => x.PICDivision, x => x.TotalAmount);
            var amountMap = picAmountRequested
                            .GroupBy(x => x.PICDivision)
                            .ToDictionary(
                                g => g.Key,
                                g => g.Sum(x => x.TotalAmount)
                            );
            var PICData = PICDetail.GroupBy(x => x.PICDivision).Select(g =>
            {
                var firstItem = g.First();

                decimal? sumAccrueRequested = amountMap.TryGetValue(g.Key, out var amount)
                    ? amount
                    : null;

                decimal? percentageAccrueRequested = null;
                if (thresholdMap.TryGetValue(firstItem.DirectorateCode ?? "", out var threshold) &&
                    threshold != 0 && sumAccrueRequested.HasValue)
                {
                    percentageAccrueRequested = Math.Round((sumAccrueRequested.Value / threshold) * 100, 2);
                }
                return new DocumentPICDto
                {
                    PICDetail = g.ToList(),
                    TotalSumRevenueAmount = g.Sum(x => x.SumRevenueAmount),
                    TotalCountSONumberPIC = g.Sum(x => (decimal?)x.CountSONumberPIC),
                    SumAccrueRequested = pConvertToMillion(sumAccrueRequested),
                    PercentageAccrueRequested = percentageAccrueRequested
                };
            }).ToList();

            var targetStatus = new HashSet<int> { 3, 6, 7, 8, 10, 11, 12 };
            var accFinancialDivHead = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => new List<string>() { "PC639", "PCTBG000516" }.Contains(f.PositionCode) && f.Resign_status == "N").ConfigureAwait(false);

            var allActivities = await serviceProvider.GetRequiredService<IvwStopAccrueActivityService>()
                                                     .GetListAsync(
                                                        filter: f => f.Activity == "approve" && f.TrxStopAccrueID == trxStopAccrueID && targetStatus.Contains(f.StatusID),
                                                        orderBy: o => o.OrderByDescending(x => x.CreatedDate))
                                                     .ConfigureAwait(false);

            var activity = allActivities
                .Where(f => f.StatusID != 12 || accFinancialDivHead.Select(s => s.Employ_Id_TBGSYS).Contains(f.CreatedBy));

            var activityEmployee = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => activity.Select(x => x.CreatedBy).Contains(f.Employ_Id_TBGSYS) && f.Resign_status == "N").ConfigureAwait(false);

            var activityDetail = (from a in activity
                                  join e in activityEmployee on a.CreatedBy equals e.Employ_Id_TBGSYS
                                  select new DocumentActivityDetailDto
                                  {
                                      TrxStopAccrueID = a.TrxStopAccrueID,
                                      Activity = a.Activity,
                                      StatusID = a.StatusID,
                                      Status = a.Status,
                                      ApprovalRemarks = a.ApprovalRemarks,
                                      CreatedName = a.CreatedName,
                                      PositionName = e.PositionName,
                                      CreatedDate = a.CreatedDate.HasValue ? a.CreatedDate.Value.ToString("dd-MMM-yyyy") : null,
                                  }).OrderBy(x => x.StatusID).ToList();

            var activityByStatus = activityDetail
                .Where(x => x.StatusID is 3 or 6 or 7 or 10 or 11 or 12)
                .GroupBy(x => x.StatusID)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.CreatedDate).First()
                );

            var picStatusIDs = new[] { 8, 10 };

            var pics = from x in activityDetail
                       where picStatusIDs.Contains(x.StatusID)
                       group x by new { x.StatusID, x.CreatedName } into g
                       let latest = g.OrderByDescending(item => item.CreatedDate).First()
                       orderby latest.CreatedDate descending
                       select latest;

            var panellingDIV = activityDetail
                                .Where(x => x.StatusID == 12)
                                .OrderByDescending(x => x.CreatedDate)
                                .ToList();

            var resolvedAcc = panellingDIV.FirstOrDefault(x => x.PositionName.Contains("Accounting"));
            var resolvedFin = panellingDIV.FirstOrDefault(x => x.PositionName.Contains("Financial"));

            var activityData = new DocumentActivityDto
            {
                Submitted = activityByStatus.TryGetValue(3, out var submitted) ? submitted : null,
                Reviewed = activityByStatus.TryGetValue(6, out var reviewed) ? reviewed : null,
                ResolvedAsset = activityByStatus.TryGetValue(7, out var resolvedAsset) ? resolvedAsset : null,
                Recommended = activityByStatus.TryGetValue(11, out var recommended) ? recommended : null,
                ResolvedAcc = resolvedAcc,
                ResolvedFin = resolvedFin,
                PICs = pics.ToList()
            };



            var summaryData = from h in headerData
                              join c in criteriaData on h.ID equals c.TrxStopAccrueID
                              join so in soNumbData on c.ID equals so.TrxStopAccrueCriteriaID
                              join d in detailCase on c.MstStopAccrueDetailCaseID equals d.ID
                              join p in PICInfo on d.PICDivision equals p.DivisionCode
                              join re in requestorInfo on h.CreatedBy equals re.Employ_Id_TBGSYS
                              join ca in categoryCase on d.mstStopAccrueCategoryCaseID equals ca.ID
                              join si in soNumberInfo on so.SONumber equals si.SoNumber
                              select new DocumentSummaryDto
                              {
                                  TrxStopAccrueID = h.ID,
                                  SONumber = so.SONumber,
                                  SiteID = si.SiteID,
                                  SiteName = si.SiteName,
                                  Operator = si.CustomerID,
                                  Company = si.CompanyID,
                                  STIP = si.STIPDescription,
                                  TenancyWeight = si.TenancyWeight,
                                  DismantleDate = si.DismantleDate,
                                  TenantType = si.Product,
                                  RFIDate = si.RFIDone,
                                  EndLeaseDate = si.EndBapsDate,
                                  AcrrueBalance = pConvertToMillion(so.RevenueAmount),
                                  AdjustmentNegative = pConvertToMillion(h.SubmissionTypeID == 4 ? so.AdjustmentRevenue : 0),
                                  AdjustmentPositive = pConvertToMillion(h.SubmissionTypeID == 3 ? so.AdjustmentRevenue : 0),
                                  CategoryCase = ca.Category,
                                  RootCause = d.RootCause,
                                  RiskMitigation = c.RiskMitigation,
                                  ActivityPlan = c.ActivityPlan,
                                  Requestor = re.name,
                                  EffectiveDate = c.EffectiveDate,
                                  CapexAmount = pConvertToMillion(so.CapexAmount),
                                  CompensationAmount = pConvertToMillion(so.CompensationAmount),
                                  Attachment = "-",
                                  PIC = p.name
                              };

            var summary = summaryData.Where(x => x.TrxStopAccrueID == trxStopAccrueID).ToList();
            var result = documentData.FirstOrDefault();
            result.PICData = PICData;
            result.Activity = activityData;
            result.Summary = summary;
            result.SumBalance = summary.Sum(x => x.AcrrueBalance);
            result.SumAdjNeg = summary.Sum(x => x.AdjustmentNegative);
            result.SumAdjPos = summary.Sum(x => x.AdjustmentPositive);
            result.SumCapexAmount = summary.Sum(x => x.CapexAmount);
            result.SumCompensationAmount = summary.Sum(x => x.CompensationAmount);
            result.CFOName = CFO_Pres.FirstOrDefault(x => x.PositionCode == "PC637")?.name ?? "";
            result.PresDirName = CFO_Pres.FirstOrDefault(x => x.PositionCode == "PC001")?.name ?? "";
            return result;
        }
        public async Task<bool> Download(int trxStopAccrueID)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);
                var existingRequest = await serviceProvider.GetRequiredService<ItrxStopAccrueService>()
                                                           .GetByPKAsync(uow, trxStopAccrueID)
                                                           .ConfigureAwait(false);
                var deptHeadRas = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>()
                                     .GetListAsync(filter: f => f.PositionCode == "PCTBG000243" && f.Resign_status == "N")
                                     .ConfigureAwait(false);
                existingRequest.StatusID = 15;
                existingRequest.ActivityOwner = deptHeadRas.FirstOrDefault().Employ_Id_TBGSYS;
                await serviceProvider.GetRequiredService<ItrxStopAccrueService>()
                                     .UpdateAsync(uow, existingRequest)
                                     .ConfigureAwait(false);
                await uow.CommitAsync().ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw ex;
            }
        }
        public async Task<trxStopAccrue> SubmitSignedDocument(int trxStopAccrueID, IFormFile? doc, DateTime signDate)
        {
            var uow = unitOfWorkFactory.Create();
            var logApprovalService = serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>();

            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);
                var existingRequest = await serviceProvider.GetRequiredService<ItrxStopAccrueService>()
                                                           .GetByPKAsync(uow, trxStopAccrueID)
                                                           .ConfigureAwait(false);
                if (doc != null)
                {
                    string folderPath = HostingHelper.GetFolderPathByEnvironment("RAS", "StopAccrue");
                    var file = doc;

                    string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);
                    await FileHelper.SaveFileAsync(file, fullFilePath);
                    string searchString = Path.DirectorySeparatorChar + "RAS" + Path.DirectorySeparatorChar;
                    int areaIndex = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
                    string relativePath = fullFilePath.Substring(areaIndex).Replace("\\", "/");
                    if (!relativePath.StartsWith("/"))
                        relativePath = "/" + relativePath;

                    var document = new trxARDocument()
                    {
                        trxID = existingRequest.ID.ToString(),
                        Modul = "FP Adjustment Amount",
                        OriginalFileName = file.FileName,
                        FileName = Path.GetFileName(fullFilePath),
                        FilePath = relativePath
                    };
                    await serviceProvider.GetRequiredService<ItrxARDocumentService>()
                                         .AddAsync(uow, document)
                                         .ConfigureAwait(false);
                }
                var deptHeadRas = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>()
                                     .GetListAsync(filter: f => f.PositionCode == "PC1626" && f.Resign_status == "N")
                                     .ConfigureAwait(false);

                existingRequest.StatusID = 16;
                existingRequest.ActivityOwner = deptHeadRas.FirstOrDefault().Employ_Id_TBGSYS;
                existingRequest.SignDate = signDate;

                await serviceProvider.GetRequiredService<ItrxStopAccrueService>()
                                     .UpdateAsync(uow, existingRequest)
                                     .ConfigureAwait(false);

                await logApprovalService.AddAsync(uow, pMappingApproval(existingRequest, signDate));

                await uow.CommitAsync().ConfigureAwait(false);
                return existingRequest;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw ex;
            }
        }

        private logStopAccrueApproval pMappingApproval(trxStopAccrue data, DateTime signDate)
        {
            return new logStopAccrueApproval
            {
                TrxStopAccrueID = data.ID,
                mstStopAccrueStatusID = 16,
                Decision = "Finish",
                ApprovalRemarks = "Sign Date: " + signDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture),
            };
        }

        public async Task SendEmail(int trxStopAccrueId)
        {
            var uow = unitOfWorkFactory.Create();
            var _iurlbuilder = serviceProvider.GetRequiredService<IUrlBuilder>();

            var trxStopAccrue = await serviceProvider.GetRequiredService<ItrxStopAccrueService>()
                                         .GetByPKAsync(uow, trxStopAccrueId)
                                         .ConfigureAwait(false);

            var trxCriteria = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaService>()
                                         .GetListAsync(filter: x => x.TrxStopAccrueID == trxStopAccrueId && x.IsActive == true)
                                         .ConfigureAwait(false);

            var submissionType = await serviceProvider.GetRequiredService<ImstStopAccrueSubmissionTypeService>()
                                         .GetByPKAsync(uow, trxStopAccrue.SubmissionTypeID)
                                         .ConfigureAwait(false);

            var arDocumentFPAA = await serviceProvider.GetRequiredService<ItrxARDocumentService>()
                                         .GetListAsync(filter: x => x.trxID == trxStopAccrue.ID.ToString() && x.Modul == "FP Adjustment Amount" && x.IsActive == true)
                                         .ConfigureAwait(false);

            var criteriaIds = trxCriteria.Select(c => c.ID.ToString()).ToList();
            var arDocumentStopAccrue = await serviceProvider.GetRequiredService<ItrxARDocumentService>()
                                         .GetListAsync(filter: x => criteriaIds.Contains(x.trxID) && x.Modul == "Stop Accrue" && x.IsActive == true)
                                         .ConfigureAwait(false);

            var user = trxStopAccrue.CreatedBy;
            var dataEmployee = serviceProvider.GetRequiredService<IMF_EMPLOYEEService>();
            var userData = (await dataEmployee.GetListAsync(filter: f => f.Employ_Id_TBGSYS == user).ConfigureAwait(false)).FirstOrDefault();
            var userDiv = (await dataEmployee.GetListAsync(filter: f => f.Employ_Id == userData.Report_Code).ConfigureAwait(false)).FirstOrDefault();
            var userDir = (await dataEmployee.GetListAsync(filter: f => f.Employ_Id == userDiv.Report_Code).ConfigureAwait(false)).FirstOrDefault();
            var emailapplication = new List<string>
            {
                userData?.Email,
                userDiv?.Email,
                userDir?.Email
            };
            var positionCodes = new List<string>
            {
                "PC639",
                "PCTBG000516",
                "PC2359",
                "PC648",
                "PC3100"
            };
            var emailCC = await dataEmployee.GetListAsync(filter: f => positionCodes.Contains(f.PositionCode));
            var ccAddresses = emailCC
                                    .Where(e => !string.IsNullOrEmpty(e.Email))
                                    .Select(e => e.Email.Trim())
                                    .ToList();

            var allCc = emailapplication
                                        .Concat(ccAddresses)
                                        .Where(e => !string.IsNullOrEmpty(e))
                                        .Distinct(StringComparer.OrdinalIgnoreCase)
                                        .ToList();

            string signDocument = arDocumentFPAA.Select(x => x.FilePath).FirstOrDefault();
            string signDocumentPath = "/storage" + signDocument;

            var stopAccruePaths = arDocumentStopAccrue.Where(x => !string.IsNullOrEmpty(x.FilePath)).Select(x => "/storage" + x.FilePath).ToList();

            try
            {
                string emailTo = "revenue-earning.asset@tower-bersama.com";
                string emailCc = string.Join(", ", allCc);
                string emailBcc = "gustara.putra@tower-bersama.com";
                string Subject = "";
                string email = "";
                string Header = "";
                string Body = "";
                string Footer = "";

                Subject = $"{submissionType.SubmissionType} - Document Receive by Revenue Earning Asset - {trxStopAccrue.RequestNumber}";

                Header =
                    "<p>Dengan Hormat,</p>" +
                    $"<p>Mohon Ditindaklanjuti untuk list site dan pengajuan yang telah disetujui oleh direktur terlampir agar dapat dibukukan " +
                    $"di pencatatan pendapatan di bulan {DateTime.Now:MMMM yyyy}</p>";

                Body =
                    "<table border='0' cellpadding='5' cellspacing='0' style='width: 100%; margin-bottom: 15px;'>" +
                        "<tr>" +
                            "<td style='width: 200px; font-weight: bold;'>No Form</td>" +
                            $"<td> : {trxStopAccrue.RequestNumber}</td>" +
                        "</tr>" +
                        "<tr>" +
                            "<td style='font-weight: bold;'>Type Pengajuan</td>" +
                            $"<td> : {submissionType.SubmissionType} Accrue</td>" +
                        "</tr>" +
                        "<tr>" +
                            "<td style='font-weight: bold;'>Tgl Approval Direktur</td>" +
                            $"<td> : {trxStopAccrue.SignDate:dd MMMM yyyy}</td>" +
                        "</tr>" +
                    "</table>";

                Footer =
                    "<p>Demikian informasi ini kami sampaikan.<br>Terima kasih.</p>";

                email = Header + Body + Footer;

                var _to = new List<string>(emailTo.Split(';'));
                var _cc = new List<string>(emailCc.Split(','));
                var _bcc = new List<string>(emailBcc.Split(';'));
                var _attachment = new List<string>();

                if (!string.IsNullOrEmpty(signDocumentPath))
                {
                    _attachment.Add(config["BaseUrl"] + signDocumentPath);
                }
                if (stopAccruePaths.Any())
                {
                    foreach (var path in stopAccruePaths)
                    {
                        _attachment.Add(config["BaseUrl"] + path);
                    }
                }
                var message = new vmEmailSender()
                {
                    ApplicationID = 3,
                    Module = "Stop Accrue",
                    Subject = Subject,
                    TemplateCode = null,
                    To = _to,
                    CC = _cc,
                    BCC = _bcc,
                    Attachment = _attachment,
                    HTMLBody = email
                };

                await serviceProvider.GetRequiredService<IEmailService>()
                                     .Send(_user.UserId, message);
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw ex;
            }
        }

        private int pGetRangeMonth(DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue && endDate.HasValue)
            {
                return ((endDate.Value.Year - startDate.Value.Year) * 12) +
                       (endDate.Value.Month - startDate.Value.Month);
            }
            return 0;
        }
        private string pGetMonthName(DateTime? date, string language = "id")
        {
            if (!date.HasValue)
                return "-";

            var month = date.Value.Month;

            string[] indonesianMonths = {
                    "Januari", "Februari", "Maret", "April", "Mei", "Juni",
                    "Juli", "Agustus", "September", "Oktober", "November", "Desember"
            };

            string[] englishMonths = {
                    "January", "February", "March", "April", "May", "June",
                    "July", "August", "September", "October", "November", "December"
            };

            if (month < 1 || month > 12)
                return "Invalid Month";

            return language == "id" ? indonesianMonths[month - 1] : englishMonths[month - 1];
        }
        private decimal pConvertToMillion(decimal? value)
        {
            if (value.HasValue)
                return value.Value / 1_000_000m;
            else
                return 0;
        }
    }
}
