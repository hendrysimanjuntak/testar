using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.HTBGDBS03.HR_TBG;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BAPSValidation;
using ARSystem.Infrastructure.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public class BAPSValidationRequestService : IBAPSValidationRequestService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly CurrentUser _user;

        public BAPSValidationRequestService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IApplicationContext applicationContext)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
            _user = applicationContext.User;
        }

        public async Task<logARActivityHistory> Create(vmBAPSValidationRequest post)
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            await uowAR.BeginTransactionAsync();
            try
            {
                var logARActivityService = _serviceProvider.GetRequiredService<IlogARActivityService>();
                var logARActivityHistoryService = _serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var trxARSONumberGroupService = _serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();
                var trxRABAPSValidationService = _serviceProvider.GetRequiredService<ItrxRABAPSValidationService>();
                var trxRABAPSService = _serviceProvider.GetRequiredService<ItrxRABAPSService>();
                var trxARDocumentService = _serviceProvider.GetRequiredService<ItrxARDocumentService>();
                var trxRAFirstInvoiceService = _serviceProvider.GetRequiredService<ItrxRAFirstInvoiceService>();
                var trxRASplitBillService = _serviceProvider.GetRequiredService<ItrxRASplitBillService>();
                var trxRABAPSAdjustAmountService = _serviceProvider.GetRequiredService<ItrxRABAPSAdjustAmountService>();

                var logARActivityId = await logARActivityService
                   .GetListAsIQueryable(uowAR)
                   .Where(x => x.SONumber == post.SONumber)
                   .Select(x => x.ID)
                   .FirstOrDefaultAsync();

                var trxARSONumberGroup = new trxARSONumberGroup
                {
                    SONumber = post.SONumber,
                    SIRO = post.SIRO,
                    mstBAPSTypeID = post.MstBapsTypeID,
                    mstARActivityStatusID = (post.IsAmountApproval == true) ? 4 : 5,
                    Term = 1
                };

                await trxARSONumberGroupService.AddAsync(uowAR, trxARSONumberGroup);
                await uowAR.SaveChangesAsync();

                var logARActivityHistory = new logARActivityHistory
                {
                    logARActivityID = logARActivityId,
                    trxARSONumberGroupID = trxARSONumberGroup.ID,
                    Remark = "Create New BAPS",
                    mstARActivityStatusID = (post.IsAmountApproval == true) ? 4 : 5
                };
                await logARActivityHistoryService.AddAsync(uowAR, logARActivityHistory);
                await uowAR.SaveChangesAsync();

                var trxRABAPSValidation = new trxRABAPSValidation
                {
                    logARActivityID = logARActivityId,
                    STIPID = post.BAPSInformation.STIPID,
                    SiteID = post.BAPSInformation.SiteID,
                    trxARSONumberGroupID = trxARSONumberGroup.ID,
                    ProductID = post.BAPSHeader.ProductID,
                    CustomerID = post.BAPSHeader.CustomerID,
                    CompanyID = post.BAPSHeader.CompanyID,
                    //mstARActivityStatusID = (post.IsAmountApproval == true) ? 4 : 5
                };

                await trxRABAPSValidationService.AddAsync(uowAR, trxRABAPSValidation);
                await uowAR.SaveChangesAsync();


                var trxRABAPS = new trxRABAPS
                {
                    trxRABAPSValidationID = trxRABAPSValidation.ID,
                    BAPSNumber = post.BAPSInformation.BAPSNumber,
                    SiteIDCustomer = post.BAPSInformation.SiteIDCustomer,
                    SiteNameCustomer = post.BAPSInformation.SiteNameCustomer,
                    mstBAPSPowerTypeID = post.BAPSInformation.mstBAPSPowerTypeID,
                    BAPSDate = post.BAPSInformation.BAPSDate,
                    StartFreeRent = post.BAPSInformation.StartFreeRent,
                    EndFreeRent = post.BAPSInformation.EndFreeRent,
                    StartLeaseDate = post.BAPSInformation.StartLeaseDate,
                    EndLeaseDate = post.BAPSInformation.EndLeaseDate,
                    Remark = post.BAPSInformation.Remark
                };

                await trxRABAPSService.AddAsync(uowAR, trxRABAPS);
                await uowAR.SaveChangesAsync();


                var trxRAFirstInvoice = new trxRAFirstInvoice
                {
                    trxRABAPSValidationID = trxRABAPSValidation.ID,
                    mstRAInvoiceTermTypeID = post.FirstInvoice.mstRAInvoiceTermTypeID,
                    mstCompanyInvoiceID = post.FirstInvoice.mstCompanyInvoiceID,
                    mstCustomerInvoiceID = post.FirstInvoice.mstCustomerInvoiceID,
                    FirstInvoiceStartDate = post.FirstInvoice.FirstInvoiceStartDate,
                    FirstInvoiceEndDate = post.FirstInvoice.FirstInvoiceEndDate,
                    RequestNumberBasic = post.FirstInvoice.RequestNumberBasic,
                    RequestNumberOM = post.FirstInvoice.RequestNumberOM,
                    OASignDate = post.FirstInvoice.OASignDate,
                    OANumber = post.FirstInvoice.OANumber,
                    BaseLeaseCurrency = post.FirstInvoice.BaseLeaseCurrency,
                    BaseLeasePrice = post.FirstInvoice.BaseLeasePrice,
                    BaseLeasePriceFO = post.FirstInvoice.BaseLeasePriceFO,
                    BaseLeaseFOCurrency = post.FirstInvoice.BaseLeaseFOCurrency,
                    DistanceCommercial = post.FirstInvoice.DistanceCommercial,
                    ServiceCurrency = post.FirstInvoice.ServiceCurrency,
                    ServicePrice = post.FirstInvoice.ServicePrice,
                    InstallationAmount = post.FirstInvoice.InstallationAmount,
                    ProrateFormulation = post.FirstInvoice.ProrateFormulation,
                    InstallationFee = post.FirstInvoice.InstallationFee,
                    TotalAmount = post.FirstInvoice.TotalAmount
                };

                await trxRAFirstInvoiceService.AddAsync(uowAR, trxRAFirstInvoice);
                await uowAR.SaveChangesAsync();

                if (post.IsSplitBill == true)
                {
                    var trxRASplitBillData = new trxRASplitBill
                    {
                        trxRABAPSValidationID = trxRABAPSValidation.ID,
                        StartDateFirstBill = post.SplitBillDetail.StartDateFirstBill,
                        EndDateFirstBill = post.SplitBillDetail.EndDateFirstBill,
                        StartDateLastBill = post.SplitBillDetail.StartDateLastBill,
                        EndDateLastBill = post.SplitBillDetail.EndDateLastBill,
                        InvoiceAmountFirstBill = post.SplitBillDetail.InvoiceAmountFirstBill,
                        InvoiceAmountLastBill = post.SplitBillDetail.InvoiceAmountLastBill
                    };
                    await trxRASplitBillService.AddAsync(uowAR, trxRASplitBillData);
                    await uowAR.SaveChangesAsync();
                }

                if (post.IsAmountApproval == true)
                {
                    var newRecord = new trxRABAPSAdjustAmount
                    {
                        trxRABAPSValidationID = trxRABAPSValidation.ID,
                        CustomTotalAmount = post.FirstInvoice.CustomTotalAmount,
                        TotalAmount = post.FirstInvoice.TotalAmount,
                        ActivityOwner = await GetActivityOwner()
                    };

                    await trxRABAPSAdjustAmountService.AddAsync(uowAR, newRecord);
                    await uowAR.SaveChangesAsync();
                }


                if (post.DocumentBAPS != null)
                {
                    var file = post.DocumentBAPS;

                    string folderPath = HostingHelper.GetFolderPathByEnvironment("RA", "NewBAPS");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);
                    await FileHelper.SaveFileAsync(file, fullFilePath);

                    string searchString = Path.DirectorySeparatorChar + "RA" + Path.DirectorySeparatorChar;
                    int index = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);

                    string relativePath = fullFilePath.Substring(index).Replace("\\", "/");
                    if (!relativePath.StartsWith("/"))
                        relativePath = "/" + relativePath;

                    var document = new trxARDocument()
                    {
                        trxID = trxRABAPSValidation.ID.ToString(),
                        Modul = "NewBAPS",
                        OriginalFileName = file.FileName,
                        FileName = Path.GetFileName(fullFilePath),
                        FilePath = relativePath
                    };

                    await trxARDocumentService.AddAsync(uowAR, document);
                    await uowAR.SaveChangesAsync();
                }

                await uowAR.CommitAsync();

                //await uowAR.RollbackAsync();

                return logARActivityHistory;
            }
            catch (Exception ex)
            {
                await uowAR.RollbackAsync();
                throw;

            }
        }

        public async Task<logARActivityHistory> Update(vmBAPSValidationRequest post)
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            await uowAR.BeginTransactionAsync();

            try
            {
                var logARActivityService = _serviceProvider.GetRequiredService<IlogARActivityService>();
                var logARActivityHistoryService = _serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var trxARSONumberGroupService = _serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();
                var trxRABAPSValidationService = _serviceProvider.GetRequiredService<ItrxRABAPSValidationService>();
                var trxRABAPSService = _serviceProvider.GetRequiredService<ItrxRABAPSService>();
                var trxRAFirstInvoiceService = _serviceProvider.GetRequiredService<ItrxRAFirstInvoiceService>();
                var trxRASplitBillService = _serviceProvider.GetRequiredService<ItrxRASplitBillService>();
                var trxRABAPSAdjustAmountService = _serviceProvider.GetRequiredService<ItrxRABAPSAdjustAmountService>();
                var trxARDocumentService = _serviceProvider.GetRequiredService<ItrxARDocumentService>();

                var logARActivityId = await logARActivityService
                   .GetListAsIQueryable(uowAR)
                   .Where(x => x.SONumber == post.SONumber)
                   .Select(x => x.ID)
                   .FirstOrDefaultAsync();

                var logARActivityHistory = new logARActivityHistory
                {
                    logARActivityID = logARActivityId,
                    trxARSONumberGroupID = post.trxARSONumberGroupID,
                    Remark = "Create New BAPS",
                    mstARActivityStatusID = (post.IsAmountApproval == true) ? 4 : 5
                };
                await logARActivityHistoryService.AddAsync(uowAR, logARActivityHistory);
                await uowAR.SaveChangesAsync();

                var existingTrxRABAPSValidation = await trxRABAPSValidationService.GetListAsIQueryable(uowAR)
                    .FirstOrDefaultAsync(x => x.trxARSONumberGroupID == post.trxARSONumberGroupID);

                existingTrxRABAPSValidation.ProductID = post.BAPSHeader.ProductID;
                existingTrxRABAPSValidation.CustomerID = post.BAPSHeader.CustomerID;
                existingTrxRABAPSValidation.CompanyID = post.BAPSHeader.CompanyID;
                existingTrxRABAPSValidation.STIPID = post.BAPSInformation.STIPID;
                existingTrxRABAPSValidation.SiteID = post.BAPSInformation.SiteID;
                //existingTrxRABAPSValidation.mstARActivityStatusID = (post.IsAmountApproval == true) ? 4 : 5;
                existingTrxRABAPSValidation.UpdatedDate = DateTime.Now;
                existingTrxRABAPSValidation.UpdatedBy = _user.UserId;

                await trxRABAPSValidationService.UpdateAsync(uowAR, existingTrxRABAPSValidation);
                await uowAR.SaveChangesAsync();

                var existingTrxARSONumberGroup = await trxARSONumberGroupService.GetByPKAsync(existingTrxRABAPSValidation.trxARSONumberGroupID);

                if (existingTrxARSONumberGroup != null)
                {
                    existingTrxARSONumberGroup.mstARActivityStatusID = (post.IsAmountApproval == true) ? 4 : 5;
                    existingTrxARSONumberGroup.UpdatedBy = _user.UserId;
                    existingTrxARSONumberGroup.UpdatedDate = DateTime.Now;
                };

                await trxARSONumberGroupService.UpdateAsync(uowAR, existingTrxARSONumberGroup);
                await uowAR.SaveChangesAsync();

                var existingTrxRABAPS = await trxRABAPSService.GetListAsIQueryable(uowAR)
                    .FirstOrDefaultAsync(x => x.trxRABAPSValidationID == existingTrxRABAPSValidation.ID);

                existingTrxRABAPS.BAPSNumber = post.BAPSInformation.BAPSNumber;
                existingTrxRABAPS.SiteIDCustomer = post.BAPSInformation.SiteIDCustomer;
                existingTrxRABAPS.SiteNameCustomer = post.BAPSInformation.SiteNameCustomer;
                existingTrxRABAPS.mstBAPSPowerTypeID = post.BAPSInformation.mstBAPSPowerTypeID;
                existingTrxRABAPS.BAPSDate = post.BAPSInformation.BAPSDate;
                existingTrxRABAPS.StartFreeRent = post.BAPSInformation.StartFreeRent;
                existingTrxRABAPS.EndFreeRent = post.BAPSInformation.EndFreeRent;
                existingTrxRABAPS.StartLeaseDate = post.BAPSInformation.StartLeaseDate;
                existingTrxRABAPS.EndLeaseDate = post.BAPSInformation.EndLeaseDate;
                existingTrxRABAPS.Remark = post.BAPSInformation.Remark;
                existingTrxRABAPS.UpdatedDate = DateTime.Now;
                existingTrxRABAPS.UpdatedBy = _user.UserId;

                await trxRABAPSService.UpdateAsync(uowAR, existingTrxRABAPS);
                await uowAR.SaveChangesAsync();


                var existingTrxRAFirstInvoice = await trxRAFirstInvoiceService.GetListAsIQueryable(uowAR)
                    .FirstOrDefaultAsync(x => x.trxRABAPSValidationID == existingTrxRABAPSValidation.ID);


                existingTrxRAFirstInvoice.mstRAInvoiceTermTypeID = post.FirstInvoice.mstRAInvoiceTermTypeID;
                existingTrxRAFirstInvoice.mstCompanyInvoiceID = post.FirstInvoice.mstCompanyInvoiceID;
                existingTrxRAFirstInvoice.mstCustomerInvoiceID = post.FirstInvoice.mstCustomerInvoiceID;
                existingTrxRAFirstInvoice.FirstInvoiceStartDate = post.FirstInvoice.FirstInvoiceStartDate;
                existingTrxRAFirstInvoice.FirstInvoiceEndDate = post.FirstInvoice.FirstInvoiceEndDate;
                existingTrxRAFirstInvoice.RequestNumberBasic = post.FirstInvoice.RequestNumberBasic;
                existingTrxRAFirstInvoice.RequestNumberOM = post.FirstInvoice.RequestNumberOM;
                existingTrxRAFirstInvoice.OASignDate = post.FirstInvoice.OASignDate;
                existingTrxRAFirstInvoice.OANumber = post.FirstInvoice.OANumber;
                existingTrxRAFirstInvoice.BaseLeaseCurrency = post.FirstInvoice.BaseLeaseCurrency;
                existingTrxRAFirstInvoice.BaseLeasePrice = post.FirstInvoice.BaseLeasePrice;
                existingTrxRAFirstInvoice.BaseLeasePriceFO = post.FirstInvoice.BaseLeasePriceFO;
                existingTrxRAFirstInvoice.BaseLeaseFOCurrency = post.FirstInvoice.BaseLeaseFOCurrency;
                existingTrxRAFirstInvoice.DistanceCommercial = post.FirstInvoice.DistanceCommercial;
                existingTrxRAFirstInvoice.ServiceCurrency = post.FirstInvoice.ServiceCurrency;
                existingTrxRAFirstInvoice.ServicePrice = post.FirstInvoice.ServicePrice;
                existingTrxRAFirstInvoice.InstallationAmount = post.FirstInvoice.InstallationAmount;
                existingTrxRAFirstInvoice.ProrateFormulation = post.FirstInvoice.ProrateFormulation;
                existingTrxRAFirstInvoice.InstallationFee = post.FirstInvoice.InstallationFee;
                existingTrxRAFirstInvoice.TotalAmount = post.FirstInvoice.TotalAmount;

                await trxRAFirstInvoiceService.UpdateAsync(uowAR, existingTrxRAFirstInvoice);
                await uowAR.SaveChangesAsync();


                if (post.IsSplitBill == true)
                {
                    var exsistingTrxRASplitBill = await trxRASplitBillService.GetListAsIQueryable(uowAR)
                        .FirstOrDefaultAsync(x => x.trxRABAPSValidationID == existingTrxRABAPSValidation.ID);
                    if (exsistingTrxRASplitBill != null)
                    {
                        var trxRASplitBillData = new trxRASplitBill
                        {
                            trxRABAPSValidationID = existingTrxRABAPSValidation.ID,
                            StartDateFirstBill = post.SplitBillDetail.StartDateFirstBill,
                            EndDateFirstBill = post.SplitBillDetail.EndDateFirstBill,
                            StartDateLastBill = post.SplitBillDetail.StartDateLastBill,
                            EndDateLastBill = post.SplitBillDetail.EndDateLastBill,
                            InvoiceAmountFirstBill = post.SplitBillDetail.InvoiceAmountFirstBill,
                            InvoiceAmountLastBill = post.SplitBillDetail.InvoiceAmountLastBill
                        };
                        await trxRASplitBillService.AddAsync(uowAR, trxRASplitBillData);
                        await uowAR.SaveChangesAsync();
                    }
                    else
                    {
                        exsistingTrxRASplitBill.StartDateFirstBill = post.SplitBillDetail.StartDateFirstBill;
                        exsistingTrxRASplitBill.EndDateFirstBill = post.SplitBillDetail.EndDateFirstBill;
                        exsistingTrxRASplitBill.StartDateLastBill = post.SplitBillDetail.StartDateLastBill;
                        exsistingTrxRASplitBill.EndDateLastBill = post.SplitBillDetail.EndDateLastBill;
                        exsistingTrxRASplitBill.InvoiceAmountFirstBill = post.SplitBillDetail.InvoiceAmountFirstBill;
                        exsistingTrxRASplitBill.InvoiceAmountLastBill = post.SplitBillDetail.InvoiceAmountLastBill;
                        exsistingTrxRASplitBill.UpdatedDate = DateTime.Now;
                        exsistingTrxRASplitBill.UpdatedBy = _user.UserId;
                        await trxRASplitBillService.UpdateAsync(uowAR, exsistingTrxRASplitBill);
                        await uowAR.SaveChangesAsync();
                    }
                }

                if (post.IsAmountApproval == true)
                {
                    var newRecord = new trxRABAPSAdjustAmount
                    {
                        trxRABAPSValidationID = existingTrxRABAPSValidation.ID,
                        CustomTotalAmount = post.FirstInvoice.CustomTotalAmount,
                        TotalAmount = post.FirstInvoice.TotalAmount,
                        ActivityOwner = await GetActivityOwner()
                    };

                    await trxRABAPSAdjustAmountService.AddAsync(uowAR, newRecord);
                    await uowAR.SaveChangesAsync();
                }

                if (post.DocumentBAPS != null)
                {
                    var existingDocuments = await trxARDocumentService
                        .GetListAsIQueryable(uowAR)
                        .Where(x =>
                            x.trxID == post.trxARSONumberGroupID.ToString() &&
                            x.Modul == "NewBAPS" &&
                            x.IsActive == true
                        )
                        .ToListAsync();

                    if (existingDocuments.Any())
                    {
                        foreach (var doc in existingDocuments)
                        {
                            doc.IsActive = false;
                            doc.UpdatedBy = _user.UserId;
                            doc.UpdatedDate = DateTime.Now;

                            await trxARDocumentService.UpdateAsync(uowAR, doc);
                        }

                        await uowAR.SaveChangesAsync();
                    }

                    var file = post.DocumentBAPS;

                    string folderPath = HostingHelper.GetFolderPathByEnvironment("RA", "NewBAPS");
                    string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);

                    await FileHelper.SaveFileAsync(file, fullFilePath);

                    string searchString = Path.DirectorySeparatorChar + "RA" + Path.DirectorySeparatorChar;
                    int index = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);

                    string relativePath = fullFilePath.Substring(index).Replace("\\", "/");
                    if (!relativePath.StartsWith("/"))
                        relativePath = "/" + relativePath;

                    var newDocument = new trxARDocument()
                    {
                        trxID = existingTrxRABAPSValidation.ID.ToString(),
                        Modul = "NewBAPS",
                        OriginalFileName = file.FileName,
                        FileName = Path.GetFileName(fullFilePath),
                        FilePath = relativePath,
                        IsActive = true,
                        CreatedBy = _user.UserId,
                        CreatedDate = DateTime.Now
                    };

                    await trxARDocumentService.AddAsync(uowAR, newDocument);
                    await uowAR.SaveChangesAsync();
                }


                await uowAR.CommitAsync();
                return logARActivityHistory;
            }
            catch (Exception ex)
            {
                await uowAR.RollbackAsync();
                throw;
            }
        }

        public async Task<string> GetActivityOwner()
        {
            var uowHR = _unitOfWorkFactory.Create(ConnectionStringKey.HTBGDBS03_HR_TBG);
            var MF_EMPLOYEEService = _serviceProvider.GetRequiredService<IMF_EMPLOYEEService>();

            var currentUserId = _user.UserId;

            var resultList = await MF_EMPLOYEEService.GetListAsIQueryable(uowHR)
                .Where(e => e.Employ_Id == currentUserId
                            && e.Resign_status == "n")
                .Select(e => e.Report_Code)
                .ToListAsync();

            var result = string.Join(";", resultList);

            return result;
        }

        public async Task<trxDropFODistance> UpdateDetailDistanceCommercial(vmFODistanceCommercial data)
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            var trxDropFODistanceService = _serviceProvider.GetRequiredService<ItrxDropFODistanceService>();

            var existingRecord = await trxDropFODistanceService.GetListAsIQueryable(uowAR)
                .FirstOrDefaultAsync(x => x.SONumber == data.SONumber);

            if (existingRecord != null)
            {
                existingRecord.Distance = data.DistanceCommercial;
                existingRecord.UpdatedDate = DateTime.Now;
                existingRecord.UpdatedBy = _user.UserId;

                await trxDropFODistanceService.UpdateAsync(uowAR, existingRecord);
            }
            else
            {
                var newRecord = new trxDropFODistance
                {
                    SONumber = data.SONumber,
                    Distance = data.DistanceCommercial,
                    CreatedDate = DateTime.Now,
                    CreatedBy = _user.UserId
                };

                await trxDropFODistanceService.AddAsync(uowAR, newRecord);
                existingRecord = newRecord;
            }

            await uowAR.CommitAsync();
            return existingRecord;
        }
    }
}
