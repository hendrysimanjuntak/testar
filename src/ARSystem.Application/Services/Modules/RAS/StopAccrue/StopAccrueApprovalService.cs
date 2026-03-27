using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.EmailHelper;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.Email;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.StopAccrue
{
    public class StopAccrueApprovalService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IStopAccrueApprovalService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<trxStopAccrue> SubmitApprovalRequest(vmStopAccrueApproval data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync();
                var existingRequest = await serviceProvider.GetRequiredService<ItrxStopAccrueService>().GetByPKAsync(uow, data.trxStopAccrueID);
                var userData = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => f.Employ_Id_TBGSYS == _user.UserId);

                if (existingRequest.StatusID == 11)
                {
                    if (data.Decision == "approve")
                    {
                        existingRequest.StatusID = 12;
                        existingRequest.ActivityOwner = "Panelling";
                    }
                    else if (data.Decision == "feedback")
                    {
                        var latestLogData = await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>().GetListAsync(uow, filter: f => f.TrxStopAccrueID == existingRequest.ID, orderBy: o => o.OrderByDescending(o => o.CreatedDate));
                        var latestLog = latestLogData.FirstOrDefault();
                        existingRequest.StatusID = latestLog.mstStopAccrueStatusID.Value;
                        existingRequest.ActivityOwner = latestLog.CreatedBy;
                    }
                    else if (data.Decision == "reject")
                    {
                        existingRequest.StatusID = 5;
                        existingRequest.ActivityOwner = existingRequest.CreatedBy;
                    }
                    var approvalDataPDI = pMappingApproval(data);
                    Task taskApprovalPDI = serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>().AddAsync(uow, approvalDataPDI);
                    Task taskRequestPDI = serviceProvider.GetRequiredService<ItrxStopAccrueService>().UpdateAsync(uow, existingRequest);
                    List<Task> taskCollectionPDI = new List<Task> { taskRequestPDI, taskApprovalPDI };
                    await Task.WhenAll(taskCollectionPDI);
                    await uow.CommitAsync();

                    var vwStopAccrueEmailPanelling = (await serviceProvider
                        .GetRequiredService<IvwStopAccrueEmailService>()
                        .GetListAsync(f => f.RequestNumber == existingRequest.RequestNumber))
                        .ToList();

                    await pEmailAsync(vwStopAccrueEmailPanelling, existingRequest.ActivityOwner, data.Decision);

                    return existingRequest!;

                }
                if (userData.FirstOrDefault().LevelPositionID.Trim() == "4")
                {
                    if (data.Decision == "approve")
                    {
                        if (userData.FirstOrDefault().Report_Code == null || userData.FirstOrDefault().Report_Code == "")
                        {
                            var detail = await serviceProvider
                            .GetRequiredService<ItrxStopAccrueCriteriaService>()
                            .GetListAsync(filter: f => f.TrxStopAccrueID == existingRequest.ID);

                            var detailCaseIds = detail.Select(x => x.MstStopAccrueDetailCaseID).ToList();

                            var detailCase = await serviceProvider
                                .GetRequiredService<ImstStopAccrueDetailCaseService>()
                                .GetListAsync(filter: f => detailCaseIds.Contains(f.ID));

                            var detailCasePIC = detailCase.Select(x => x.PICPositionCode).ToList();

                            var PIC = await serviceProvider
                                .GetRequiredService<IMF_EMPLOYEEService>()
                                .GetListAsync(filter: f => detailCasePIC.Contains(f.PositionCode)
                                                        && f.Resign_status == "N");

                            existingRequest.StatusID = 8;
                            existingRequest.ActivityOwner = string.Join(",", PIC.Select(x => x.Employ_Id_TBGSYS));
                        }
                        else
                        {
                            existingRequest.StatusID = 6;
                            existingRequest.ActivityOwner = userData.FirstOrDefault().Report_Code;
                        }
                    }
                    else if (data.Decision == "feedback")
                    {
                        existingRequest.StatusID = 4;
                        existingRequest.ActivityOwner = existingRequest.CreatedBy;
                    }
                    else if (data.Decision == "reject")
                    {
                        existingRequest.StatusID = 5;
                        existingRequest.ActivityOwner = existingRequest.CreatedBy;
                    }
                    var approvalData = pMappingApproval(data);
                    await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>().AddAsync(uow, approvalData);
                }
                else if (new List<string> { "2", "3" }.Contains(userData.FirstOrDefault().LevelPositionID.Trim()))
                {
                    if (data.Decision == "approve")
                    {
                        var detail = await serviceProvider
                            .GetRequiredService<ItrxStopAccrueCriteriaService>()
                            .GetListAsync(filter: f => f.TrxStopAccrueID == existingRequest.ID);

                        var detailCaseIds = detail.Select(x => x.MstStopAccrueDetailCaseID).ToList();

                        var detailCase = await serviceProvider
                            .GetRequiredService<ImstStopAccrueDetailCaseService>()
                            .GetListAsync(filter: f => detailCaseIds.Contains(f.ID));

                        if (!detail.Any(x => (bool)x.IsChange))
                        {
                            if (existingRequest.SubmissionTypeID != 1)
                            {
                                existingRequest.StatusID = 12;
                                existingRequest.ActivityOwner = "Panelling";
                            }
                            else
                            {
                                var sowTenant = await serviceProvider.GetRequiredService<ImstSOWTenantService>().GetListAsync(filter: f => f.TenantTypeCategory == existingRequest.TenantTypeCategory).ConfigureAwait(false);
                                var emp = sowTenant.Select(x => x.Chief).FirstOrDefault();
                                var chief = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => f.name == emp && f.Resign_status == "N").ConfigureAwait(false);
                                existingRequest.StatusID = 11;
                                existingRequest.ActivityOwner = chief.FirstOrDefault().Employ_Id_TBGSYS;
                            }
                        }
                        else
                        {
                            var detailPIC = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaService>().GetListAsync(filter: f => f.TrxStopAccrueID == existingRequest.ID && f.IsChange == true);
                            var detailCaseID = detailPIC.Select(x => x.MstStopAccrueDetailCaseID).ToList();
                            var detailCaseChange = await serviceProvider.GetRequiredService<ImstStopAccrueDetailCaseService>().GetListAsync(filter: f => detailCaseID.Contains(f.ID));
                            var detailCasePIC = detailCaseChange.Select(x => x.PICDivision).ToList();

                            var PIC = await serviceProvider
                                .GetRequiredService<IMF_EMPLOYEEService>()
                                .GetListAsync(filter: f => detailCasePIC.Contains(f.DivisionCode)
                                                        && f.LevelPositionID.Trim() == "4"
                                                        && f.Resign_status == "N");

                            existingRequest.StatusID = 8;
                            existingRequest.ActivityOwner = string.Join(",", PIC.Select(x => x.Employ_Id_TBGSYS));
                        }
                    }
                    else if (data.Decision == "feedback")
                    {
                        var latestLogData = await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>().GetListAsync(uow, filter: f => f.TrxStopAccrueID == existingRequest.ID, orderBy: o => o.OrderByDescending(o => o.CreatedDate));
                        var latestLog = latestLogData.FirstOrDefault();
                        existingRequest.StatusID = latestLog.mstStopAccrueStatusID.Value == 2 ? 4 : 3;
                        existingRequest.ActivityOwner = latestLog.CreatedBy;
                    }
                    else if (data.Decision == "reject")
                    {
                        existingRequest.StatusID = 5;
                        existingRequest.ActivityOwner = existingRequest.CreatedBy;
                    }

                    var approvalData = pMappingApproval(data);
                    await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>().AddAsync(uow, approvalData);
                }
                else
                {
                    throw new Exception("employee is not authenticated");
                }
                await serviceProvider.GetRequiredService<ItrxStopAccrueService>().UpdateAsync(uow, existingRequest);
                await uow.CommitAsync();

                var vwStopAccrueEmail = (await serviceProvider
                    .GetRequiredService<IvwStopAccrueEmailService>()
                    .GetListAsync(f => f.RequestNumber == existingRequest.RequestNumber))
                    .ToList();
                await pEmailAsync(vwStopAccrueEmail, existingRequest.ActivityOwner, data.Decision);

                return existingRequest!;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }
        public async Task<trxStopAccrue> SubmitApprovalPIC(vmStopAccrueApproval data)
        {
            var RequestService = serviceProvider.GetRequiredService<ItrxStopAccrueService>();
            var logApprovalService = serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>();

            var uow = unitOfWorkFactory.Create();
            var existingRequest = await RequestService.GetByPKAsync(data.trxStopAccrueID);
            try
            {
                await uow.BeginTransactionAsync();
                var userData = await serviceProvider
                    .GetRequiredService<IMF_EMPLOYEEService>()
                    .GetListAsync(filter: f => f.Employ_Id_TBGSYS == _user.UserId);

                var approver = userData.FirstOrDefault();
                var approverId = approver?.Employ_Id_TBGSYS;
                var approverReportCode = approver?.Report_Code;

                var owners = (existingRequest.ActivityOwner ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                if (approver == null)
                    throw new Exception("Approver data not found");

                if (approver.LevelPositionID.Trim() == "4")
                {
                    owners.Remove(approverId);

                    if (data.Decision == "approve")
                    {
                        if (!owners.Contains(approverReportCode))
                        {
                            owners.Add(approverReportCode);
                        }

                        existingRequest.StatusID = 10;
                        existingRequest.ActivityOwner = string.Join(",", owners);
                    }
                    if (data.Decision == "feedback")
                    {
                        existingRequest.StatusID = 9;
                        existingRequest.ActivityOwner = existingRequest.CreatedBy;
                    }
                    if (data.Decision == "reject")
                    {
                        existingRequest.StatusID = 5;
                        existingRequest.ActivityOwner = existingRequest.CreatedBy;
                    }

                    await RequestService.UpdateAsync(uow, existingRequest).ConfigureAwait(false);
                    await logApprovalService.AddAsync(uow, pMappingApproval(data)).ConfigureAwait(false);
                }
                else if (new List<string> { "2", "3" }.Contains(approver.LevelPositionID.Trim()))
                {
                    if (data.Decision == "approve")
                    {
                        owners.Remove(approverId);

                        if (owners.Any())
                        {
                            existingRequest.ActivityOwner = string.Join(",", owners);
                            existingRequest.StatusID = 17;
                        }
                        else
                        {
                            if (existingRequest.SubmissionTypeID != 1)
                            {
                                existingRequest.StatusID = 12;
                                existingRequest.ActivityOwner = "Panelling";
                            }
                            else
                            {
                                var sowTenant = await serviceProvider.GetRequiredService<ImstSOWTenantService>().GetListAsync(filter: f => f.TenantTypeCategory == existingRequest.TenantTypeCategory).ConfigureAwait(false);
                                var emp = sowTenant.Select(x => x.Chief).FirstOrDefault();
                                var chief = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => f.name == emp && f.Resign_status == "N").ConfigureAwait(false);
                                existingRequest.StatusID = 11;
                                existingRequest.ActivityOwner = chief.FirstOrDefault().Employ_Id_TBGSYS;
                            }
                        }

                        var taskRequest = RequestService.UpdateAsync(uow, existingRequest);
                        var taskLogApproval = logApprovalService.AddAsync(uow, pMappingApproval(data));
                        await Task.WhenAll(taskRequest, taskLogApproval);
                    }

                    if (data.Decision == "feedback")
                    {
                        var latestLogData = await serviceProvider
                            .GetRequiredService<IlogStopAccrueApprovalService>()
                            .GetListAsync(uow, filter: f => f.TrxStopAccrueID == existingRequest.ID,
                                orderBy: o => o.OrderByDescending(o => o.CreatedDate));

                        var latestLog = latestLogData.FirstOrDefault();
                        existingRequest.ActivityOwner = latestLog?.CreatedBy;
                        existingRequest.StatusID = 8;

                        var taskRequest = RequestService.UpdateAsync(uow, existingRequest);
                        var taskLogApproval = logApprovalService.AddAsync(uow, pMappingApproval(data));
                        await Task.WhenAll(taskRequest, taskLogApproval);
                    }

                    if (data.Decision == "reject")
                    {
                        existingRequest.StatusID = 5;
                        existingRequest.ActivityOwner = existingRequest.CreatedBy;

                        var taskRequest = RequestService.UpdateAsync(uow, existingRequest);
                        var taskLogApproval = logApprovalService.AddAsync(uow, pMappingApproval(data));
                        await Task.WhenAll(taskRequest, taskLogApproval);
                    }
                }

                else
                {
                    throw new Exception("employee is not authenticated");
                }
                await uow.CommitAsync();

                var vwStopAccrueEmail = (await serviceProvider
                    .GetRequiredService<IvwStopAccrueEmailService>()
                    .GetListAsync(f => f.RequestNumber == existingRequest.RequestNumber))
                    .ToList();

                await pEmailAsync(vwStopAccrueEmail, existingRequest.ActivityOwner, data.Decision);

                return existingRequest;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }
        public async Task<trxStopAccrue> SubmitApprovalPanneling(vmStopAccrueApproval data)
        {
            var RequestService = serviceProvider.GetRequiredService<ItrxStopAccrueService>();
            var logApprovalService = serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>();

            var uow = unitOfWorkFactory.Create();
            var existingRequest = await RequestService.GetByPKAsync(data.trxStopAccrueID).ConfigureAwait(false);
            var empData = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => f.Employ_Id_TBGSYS == _user.UserId && f.Resign_status == "N").ConfigureAwait(false);
            try
            {
                if (empData.FirstOrDefault().LevelPositionID.Trim() == "5")
                {
                    if (data.Decision == "approve")
                    {
                        existingRequest.StatusID = 12;
                    }
                    else if (data.Decision == "feedback")
                    {
                        existingRequest.StatusID = 13;
                        existingRequest.ActivityOwner = existingRequest.CreatedBy;
                    }
                    else if (data.Decision == "reject")
                    {
                        existingRequest.StatusID = 5;
                    }
                    else
                    {
                        throw new Exception("Decision is not valid");
                    }

                    await RequestService.UpdateAsync(uow, existingRequest).ConfigureAwait(false);
                    await logApprovalService.AddAsync(uow, pMappingApproval(data));
                }
                else if (empData.FirstOrDefault().LevelPositionID.Trim() == "4")
                {
                    if (data.Decision == "approve")
                    {
                        existingRequest.StatusID = 12;
                    }
                    else if (data.Decision == "feedback")
                    {
                        existingRequest.StatusID = 13;
                        existingRequest.ActivityOwner = existingRequest.CreatedBy;
                    }
                    else if (data.Decision == "reject")
                    {
                        existingRequest.StatusID = 5;
                    }
                    else
                    {
                        throw new Exception("Decision is not valid");
                    }

                    await RequestService.UpdateAsync(uow, existingRequest).ConfigureAwait(false);
                    await logApprovalService.AddAsync(uow, pMappingApproval(data));
                }
                else
                {
                    throw new Exception("Employee is not authenticated");
                }

                await uow.SaveChangesAsync().ConfigureAwait(false);

                if (existingRequest.StatusID != 13)
                {
                    await pSyncApprovalPanelling(uow, existingRequest, data.Decision).ConfigureAwait(false);
                }
                else
                {
                    await uow.CommitAsync().ConfigureAwait(false);
                    var vwStopAccrueEmail = (await serviceProvider
                    .GetRequiredService<IvwStopAccrueEmailService>()
                    .GetListAsync(f => f.RequestNumber == existingRequest.RequestNumber))
                    .ToList();

                    await pEmailAsync(vwStopAccrueEmail, existingRequest.ActivityOwner, data.Decision);
                }

                return existingRequest;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw ex;
            }
        }

        #region Helper
        private logStopAccrueApproval pMappingApproval(vmStopAccrueApproval data)
        {
            return new logStopAccrueApproval
            {
                TrxStopAccrueID = data.trxStopAccrueID,
                mstStopAccrueStatusID = data.mstStopAccrueStatusID,
                Decision = data.Decision,
                ApprovalRemarks = data.ApprovalRemarks
            };
        }
        private async Task pSyncApprovalPanelling(IUnitOfWork uow, trxStopAccrue requestData, string decision)
        {
            var data = await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>().GetCountAsync(uow, filter: f => f.TrxStopAccrueID == requestData.ID && f.mstStopAccrueStatusID == 12 && f.Decision == "approve").ConfigureAwait(false);
            var countPanelling = await serviceProvider.GetRequiredService<ImstStopAccruePanellingParticipantService>().GetCountAsync(uow).ConfigureAwait(false);

            if (data % countPanelling == 0)
            {
                requestData.StatusID = 15;
                requestData.ActivityOwner = requestData.CreatedBy;
                await serviceProvider.GetRequiredService<ItrxStopAccrueService>().UpdateAsync(uow, requestData);
                await uow.CommitAsync().ConfigureAwait(false);

                var vwStopAccrueEmail = (await serviceProvider
                .GetRequiredService<IvwStopAccrueEmailService>()
                .GetListAsync(f => f.RequestNumber == requestData.RequestNumber))
                .ToList();

                await pEmailUploadDocumentAsync(vwStopAccrueEmail, requestData.ActivityOwner, decision);
            }
        }
        private async Task pEmailAsync(List<vwStopAccrueEmail> data, string ActivityOwner, string decision)
        {
            string emailTo = "";
            if (ActivityOwner == "Panelling")
            {
                var panneling = await serviceProvider
                    .GetRequiredService<ImstStopAccruePanellingParticipantService>()
                    .GetListAsync()
                    .ConfigureAwait(false);

                var pannelingPositionCode = panneling.Select(x => x.PositionCode).ToList();

                var emp = await serviceProvider
                    .GetRequiredService<IMF_EMPLOYEEService>()
                    .GetListAsync(filter: f => pannelingPositionCode.Contains(f.PositionCode))
                    .ConfigureAwait(false);

                var emails = emp.Select(x => x.Email).ToList();
                emailTo = string.Join(",", emails);
            }
            else
            {
                var ownerIds = ActivityOwner.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(x => x.Trim())
                            .ToList();

                var emp = await serviceProvider
                    .GetRequiredService<IMF_EMPLOYEEService>()
                    .GetListAsync(filter: f => ownerIds.Contains(f.Employ_Id_TBGSYS))
                    .ConfigureAwait(false);

                var emails = emp.Select(x => x.Email).ToList();
                emailTo = string.Join(",", emails);
            }

            string emailCc = "revenue-earning.asset@tower-bersama.com";
            string emailBcc = "";
            string Subject = "";
            string email = "";
            string Header = "";
            string Body = "";
            string Footer = "";

            var urlBuilder = serviceProvider.GetRequiredService<IUrlBuilder>();
            string linkUrl = urlBuilder.BuildAbsoluteUrl("/Accounting/RAS/StopAccrue/Approval");

            Subject = $"{string.Join(", ", data.Select(x => x.SubmissionType).FirstOrDefault()) + " Accrue"} - " +
                      $"{string.Join(", ", data.Select(x => x.Status).FirstOrDefault())} - " +
                      $"{string.Join(", ", data.Select(x => x.RequestNumber).FirstOrDefault())}";

            if (decision == "reject")
            {
                Header =
                    "<p>Dengan Hormat,</p>" +
                    "<p>Berikut ini kami sampaikan, pengajuan FP Adjustment dengan detail sebagai berikut :</p>";
            }
            else if (decision == "feedback")
            {
                Header =
                    "<p>Dengan Hormat,</p>" +
                    "<p>Silahkan diperbaiki pengajuan site berikut ini :</p>";

                Footer =
                    "<p>Permintaan dapat di access di menu berikut:<br>" +
                    $"<a href='{linkUrl}'>Link URL Aplikasi Stop Accrue</a></p>";
            }
            else
            {
                Header =
                    "<p>Dengan Hormat,</p>" +
                    "<p>Mohon Approvalnya untuk site berikut ini :</p>";

                Footer =
                    "<p>Permintaan dapat di access di menu berikut:<br>" +
                    $"<a href='{linkUrl}'>Link URL Aplikasi Stop Accrue</a></p>";
            }
            Header += $"<table>" +
                        $"	<tr><td>No Form <td>: {string.Join(", ", data.Select(x => x.RequestNumber).FirstOrDefault())}</td></td></tr>" +
                        $"	<tr><td>Type Pengajuan <td>: {string.Join(", ", data.Select(x => x.SubmissionType).FirstOrDefault()) + " Accrue"}</td></td></tr>" +
                        $"	<tr><td>Status Pengajuan <td>: {string.Join(", ", data.Select(x => x.Status).FirstOrDefault())}</td></td></tr>" +
                        $"	<tr><td>Remark <td>: {string.Join(", ", data.Select(x => x.ApprovalRemarks).FirstOrDefault())}</td></td></tr>" +
                        $"	<tr><td>Site <td>: </td></td></tr>" +
                        $"</table>";

            Body = "<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse; width: 100%;'>" +
                        "<thead style='background-color: #f2f2f2; font-weight: bold;'>" +
                            "<tr>" +
                                "<th>SO Number</th>" +
                                "<th>Site ID</th>" +
                                "<th>Site Name</th>" +
                                "<th>Operator Name</th>" +
                                "<th>Effective Date</th>" +
                            "</tr>" +
                        "</thead>" +
                        "<tbody>";

            foreach (var x in data)
            {
                Body += "<tr>";
                Body += $"<td>{x.SONumber ?? "-"}</td>";
                Body += $"<td>{x.SiteID ?? "-"}</td>";
                Body += $"<td>{x.SiteName ?? "-"}</td>";
                Body += $"<td>{x.OperatorID ?? "-"}</td>";
                Body += $"<td>{x.EffectiveDate:dd MMM yyyy}</td>";
                Body += "</tr>";
            }

            Body += "</tbody></table>";

            Footer += "<p>Demikian informasi ini kami sampaikan.<br>Terima kasih.</p>" +
                        "<table style='border-style:none;font-family:arial;font-size:14px;'>" +
                            "<tr style='text-decoration: underline; font-weight:bold;'>" +
                                "<td align='left'>AR System Notification</td>" +
                            "</tr>" +
                            "<tr style='font-size:12px; font-style:italic;'>" +
                                "<td align ='left'>*This is an automatic e-mail, please do not reply.</td>" +
                            "</tr>" +
                        "</table>";
            email = Header + Body + Footer;

            var _to = new List<string>(emailTo.Split(','));
            var _cc = new List<string>(emailCc.Split(','));
            var _bcc = new List<string>(emailBcc.Split(','));
            var _attachment = new List<string>();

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
        #endregion

        #region Email Upload Document
        private async Task pEmailUploadDocumentAsync(List<vwStopAccrueEmail> data, string ActivityOwner, string decision)
        {
            string emailTo = "";
            var ownerIds = ActivityOwner.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .ToList();

            var emp = await serviceProvider
                .GetRequiredService<IMF_EMPLOYEEService>()
                .GetListAsync(filter: f => ownerIds.Contains(f.Employ_Id_TBGSYS))
                .ConfigureAwait(false);

            var emails = emp.Select(x => x.Email).ToList();
            emailTo = string.Join(",", emails);

            string emailCc = "revenue-earning.asset@tower-bersama.com";
            string emailBcc = "";
            string Subject = "";
            string email = "";
            string Header = "";
            string Body = "";
            string Footer = "";

            var urlBuilder = serviceProvider.GetRequiredService<IUrlBuilder>();
            string linkUrl = urlBuilder.BuildAbsoluteUrl("/Accounting/RAS/StopAccrue/Request");

            Subject = $"{string.Join(", ", data.Select(x => x.SubmissionType).FirstOrDefault()) + " Accrue"} - " +
                      $"{string.Join(", ", data.Select(x => x.Status).FirstOrDefault())} - " +
                      $"{string.Join(", ", data.Select(x => x.RequestNumber).FirstOrDefault())}";

            Header = "<p>Dengan Hormat,</p>" +
                        $"<table>" +
                        $"	<tr><td>No Form <td>: {string.Join(", ", data.Select(x => x.RequestNumber).FirstOrDefault())}</td></td></tr>" +
                        $"	<tr><td>Type Pengajuan <td>: {string.Join(", ", data.Select(x => x.SubmissionType).FirstOrDefault()) + " Accrue"}</td></td></tr>" +
                        $"	<tr><td>Site <td>: </td></td></tr>" +
                        $"</table>";

            Body = "<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse; width: 100%;'>" +
                        "<thead style='background-color: #f2f2f2; font-weight: bold;'>" +
                            "<tr>" +
                                "<th>SO Number</th>" +
                                "<th>Site ID</th>" +
                                "<th>Site Name</th>" +
                                "<th>Operator Name</th>" +
                                "<th>Effective Date</th>" +
                            "</tr>" +
                        "</thead>" +
                        "<tbody>";

            foreach (var x in data)
            {
                Body += "<tr>";
                Body += $"<td>{x.SONumber ?? "-"}</td>";
                Body += $"<td>{x.SiteID ?? "-"}</td>";
                Body += $"<td>{x.SiteName ?? "-"}</td>";
                Body += $"<td>{x.OperatorID ?? "-"}</td>";
                Body += $"<td>{x.EffectiveDate:dd MMM yyyy}</td>";
                Body += "</tr>";
            }

            Body += "</tbody></table>";

            Footer = "<p>Silahkan submit document untuk melanjutkan proses FP Adjustment<br><br>" +
                        "<p>Submit document dapat dilakukan di menu berikut :<br>" +
                        $"<a href='{linkUrl}'>Link URL Aplikasi Stop Accrue</a></p>" +
                        "<p>Demikian informasi ini kami sampaikan.<br>Terima kasih.</p>" +
                        "<table style='border-style:none;font-family:arial;font-size:14px;'>" +
                            "<tr style='text-decoration: underline; font-weight:bold;'>" +
                                "<td align='left'>AR System Notification</td>" +
                            "</tr>" +
                            "<tr style='font-size:12px; font-style:italic;'>" +
                                "<td align ='left'>*This is an automatic e-mail, please do not reply.</td>" +
                            "</tr>" +
                        "</table>";
            email = Header + Body + Footer;

            var _to = new List<string>(emailTo.Split(','));
            var _cc = new List<string>(emailCc.Split(','));
            var _bcc = new List<string>(emailBcc.Split(','));
            var _attachment = new List<string>();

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
        #endregion
    }
}
