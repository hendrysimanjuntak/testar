using ARSystem.Application.DTOs.FIN.CreateInvoice;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.CreateInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARD.CreateInvoice
{
    public class CreateInvoiceSubmitService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : ICreateInvoiceSubmitService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        public async Task<trxInvoice> Submit(trxInvoiceDto data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);

                var CreateInvoice = serviceProvider.GetRequiredService<ItrxInvoiceService>();
                var createInvoiceAmount = serviceProvider.GetRequiredService<ItrxInvoiceAmountService>();
                var createInvoiceSONumber = serviceProvider.GetRequiredService<ItrxInvoiceTowerService>();
                var logARHistory = serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var bapsValidation = serviceProvider.GetRequiredService<ItrxRABAPSValidationService>();
                var postingService = serviceProvider.GetRequiredService<ItrxPrintInvoiceService>();

                if(data.IsReject == false)
                {
                    string monthRoman = pMonthRomawi(_dtNow.Month);

                    string invNo = await GenerateInvoiceNumberAsync(uow, data.CompanyInvoiceID, data.CustomerInvoiceID, monthRoman);
                    data.InvoiceNumber = invNo;
                }
                
                var resultInvoice = pMappingDataInvoice(data);
                await CreateInvoice.AddAsync(uow, resultInvoice).ConfigureAwait(false);
                await uow.SaveChangesAsync().ConfigureAwait(false);

                var resultAmount = pMappingDataInvoiceAmount(data, resultInvoice);
                await createInvoiceAmount.AddAsync(uow, resultAmount).ConfigureAwait(false);
                await uow.SaveChangesAsync().ConfigureAwait(false);

                var resultPosting = pMappingDataPostingInvoice(data, resultInvoice);
                await postingService.AddAsync(uow, resultPosting).ConfigureAwait(false);
                await uow.SaveChangesAsync().ConfigureAwait(false);

                var invoiceSONumber = new List<trxInvoiceTower>();
                var logHistory = new List<logARActivityHistory>();

                for (int i = 0; i < data.listSONumber.Count; i++)
                {
                    var sonumberGroupID = data.listSONumber[i].trxARSONumberGroupID;
                    var logId = data.logARActivityID[i];

                    invoiceSONumber.Add(new trxInvoiceTower
                    {
                        trxInvoiceID = resultInvoice.ID,
                        trxARSONumberGroupID = sonumberGroupID,
                        TotalAmount = data.listSONumber[i].TotalAmount
                    });

                    logHistory.Add(new logARActivityHistory
                    {
                        logARActivityID = logId,
                        trxARSONumberGroupID = sonumberGroupID,
                        trxInvoiceID = resultInvoice.ID,
                        Remark = data.IsReject == true ? "Rejected Finance" : "Created Invoice",
                        mstARActivityStatusID = data.IsReject == true ?
                            (int)ARStatus.RejectedFinance :
                            (int)ARStatus.CreatedInvoice,
                    });
                }

                await createInvoiceSONumber.AddBulkAsync(uow, invoiceSONumber).ConfigureAwait(false);
                await logARHistory.AddBulkAsync(uow, logHistory).ConfigureAwait(false);
                await uow.SaveChangesAsync().ConfigureAwait(false);

                if (data.IsReject == true)
                {
                    var ids = data.listSONumber.Select(x => x.trxARSONumberGroupID).ToList();

                    await uow.Context.Set<trxARSONumberGroup>()
                        .Where(x => ids.Contains(x.ID))
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.mstARActivityStatusID, (int)ARStatus.RejectedFinance)
                            .SetProperty(x => x.UpdatedBy, _user.UserId)
                            .SetProperty(x => x.UpdatedDate, _dtNow)
                        );
                }
                else
                {
                    var ids = data.listSONumber.Select(x => x.trxARSONumberGroupID).ToList();

                    await uow.Context.Set<trxARSONumberGroup>()
                        .Where(x => ids.Contains(x.ID))
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.mstARActivityStatusID, (int)ARStatus.CreatedInvoice)
                            .SetProperty(x => x.UpdatedBy, _user.UserId)
                            .SetProperty(x => x.UpdatedDate, _dtNow)
                        );
                }

                await uow.CommitAsync().ConfigureAwait(false);

                return resultInvoice;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }

        private trxInvoice pMappingDataInvoice(trxInvoiceDto data)
        {
            return new trxInvoice
            {
                InvoiceNumber = data.InvoiceNumber,
                CompanyInvoiceID = data.CompanyInvoiceID,
                CustomerInvoiceID = data.CustomerInvoiceID,
                mstInvoiceTermTypeID = data.mstInvoiceTermTypeID,
                IsGR = data.IsGR,
                mstARActivityStatusID = data.IsReject == true ?
                    (int)ARStatus.RejectedFinance :
                    (int)ARStatus.CreatedInvoice,
                Remarks = data.Remarks
            };
        }
        private trxInvoiceAmount pMappingDataInvoiceAmount(trxInvoiceDto data, trxInvoice header)
        {
            return new trxInvoiceAmount
            {
                trxInvoiceID = header.ID,
                Currency = data.Currency,
                DiscountAmount = data.DiscountAmount,
                DiscountPICID = data.DiscountPICID,
                DiscountPICA = data.DiscountPICA,
                PenaltyAmount = data.PenaltyAmount,
                PenaltyPICID = data.PenaltyPICID,
                PenaltyPICA = data.PenaltyPICA,
                DPPAmount = data.DPPAmount,
                PPNAmount = data.PPNAmount,
                PPHAmount = data.PPHAmount,
                PPHID = data.PPHID,
                TotalAmount = data.TotalAmount,
                TotalInvoice = data.TotalInvoice,
                TotalInvoiceRounding = data.TotalInvoiceRounding
            };
        }
        private trxPrintInvoice pMappingDataPostingInvoice(trxInvoiceDto data, trxInvoice header)
        {
            return new trxPrintInvoice
            {
                trxInvoiceID = header.ID,
                InvoiceDate = (data.dataPosting.InvoiceDate ?? _dtNow).ToLocalTime(),
                CustomerRegional = data.dataPosting.CustomerRegional,
                AccountNumber = data.dataPosting.AccountNumber,
                Description = data.dataPosting.Description,
                AdditionalNote = data.dataPosting.AdditionalNote,
                SignaturePIC = data.dataPosting.SignaturePIC
            };
        }

        private async Task<string> GenerateInvoiceNumberAsync(IUnitOfWork uow, string companyCode, string customerID, string month)
        {
            var documentCounterService = serviceProvider.GetRequiredService<IDocumentCounterService>();
            var poContext = new Dictionary<DocumentCounterVariableKey, object>
            {
                { DocumentCounterVariableKey.CompanyCode, companyCode },
                { DocumentCounterVariableKey.CustomerID, customerID },
                { DocumentCounterVariableKey.MonthVRoman, month }
            };

            try
            {
                var poNumber = await documentCounterService.GenerateNumber(DocumentCounterType.CreateInvoice, poContext);
                return poNumber;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string pMonthRomawi(int month)
        {
            string monthRowami = "";
            switch (month)
            {
                case 1:
                    monthRowami = "I"; break;
                case 2:
                    monthRowami = "II"; break;
                case 3:
                    monthRowami = "III"; break;
                case 4:
                    monthRowami = "IV"; break;
                case 5:
                    monthRowami = "V"; break;
                case 6:
                    monthRowami = "VI"; break;
                case 7:
                    monthRowami = "VII"; break;
                case 8:
                    monthRowami = "VIII"; break;
                case 9:
                    monthRowami = "IX"; break;
                case 10:
                    monthRowami = "X"; break;
                case 11:
                    monthRowami = "XI"; break;
                case 12:
                    monthRowami = "XII"; break;
            }
            return monthRowami;
        }
    }
}
