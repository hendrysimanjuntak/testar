using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGSAPIntegration;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGSAPIntegration;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ARPayment;
using ARSystem.Infrastructure.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public class ARPaymentRequestSingleService : IARPaymentRequestSingleService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly CurrentUser _user;

        public ARPaymentRequestSingleService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IApplicationContext applicationContext)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
            _user = applicationContext.User;
        }

        public async Task<bool> SubmitSingle(vmARPaymentRequestSingle post)
        {
            //throw new NotImplementedException();

            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            var uowSAP = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGSAPIntegration);
            await uowAR.BeginTransactionAsync();

            try
            {
                var trxInvoiceService = _serviceProvider.GetRequiredService<ItrxInvoiceService>();

                var logARActivityHistoryService = _serviceProvider.GetRequiredService<IlogARActivityHistoryService>();

                var logARActivityService = _serviceProvider.GetRequiredService<IlogARActivityService>();

                var trxARSONumberGroupService = _serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();

                var trxInvoiceTowerDetailService = _serviceProvider.GetRequiredService<ItrxInvoiceTowerService>();

                //var stgTRStatusMatchingARService = _serviceProvider.GetRequiredService<IstgTRStatusMatchingARService>();

                var trxInvoicePaymentService = _serviceProvider.GetRequiredService<ItrxInvoicePaymentService>();

                //var mstCompanyService = _serviceProvider.GetRequiredService<IvwMstCompanyTBigSysService>();

                int nextStatusID = post.PaymentType == "PARTIAL" ? 30
                    : post.PaymentType == "FULL" ? 31
                    : post.PaymentType == "OVERPAID" ? 32
                    : 0;

                int PaymentTypeID = post.PaymentType == "PARTIAL" ? 1
                    : post.PaymentType == "FULL" ? 2
                    : post.PaymentType == "OVERPAID" ? 3
                    : 0;

                var invoice = await trxInvoiceService.GetByPKAsync(post.InvoiceID);

                //var Company = await mstCompanyService.GetListAsIQueryable(uowAR).FirstAsync(x => x.CompanyID == invoice.CompanyInvoiceID);

                invoice.mstARActivityStatusID = nextStatusID;
                invoice.mstPaymentTypeID = PaymentTypeID;
                invoice.mstPaymentTypeID = PaymentTypeID;
                invoice.UpdatedBy = _user.UserId;
                invoice.UpdatedDate = DateTime.UtcNow;

                await trxInvoiceService.UpdateAsync(uowAR, invoice);

                var trxInvoicePayment = new trxInvoicePayment
                {
                    trxInvoiceID = post.InvoiceID,
                    PaidAmount = post.PaidAmount,
                    WAPU = post.WAPUAmount,
                    RTGS = post.RTGSAmount,
                    Penalty = post.PenaltyAmount,
                    Rounding = post.RoundingAmount,
                    PaidDate = post.PaidDate,
                    DocumentPayment = post.DocumentPayment
                };

                await trxInvoicePaymentService.AddAsync(uowAR, trxInvoicePayment);


                //var stgTRStatusMatchingAR = new stgTRStatusMatchingAR
                //{
                //    SourceSys = "ARSYS",
                //    DocheaderText = invoice.InvoiceNumber,
                //    Entrydate = DateTime.Now.ToString("dd.MM.yyyy"),
                //    Entrytime = DateTime.Now.ToString("HH:mm"),
                //    CompanycodeInvoice = post.CompanyCode,
                //    CustomerNumber = post.CustomerInvoice,
                //    CompanycodePayment = post.CompanyCode,
                //    DocumentPayment = post.DocumentPayment,
                //    Tanggaluangmasuk = post.PaidDate.ToString("dd.MM.yyyy"),
                //    Currency = post.Currency,

                //};


                var trxARSONumberGroup = trxARSONumberGroupService
                .GetListAsIQueryable(uowAR)
                .AsNoTracking();

                var trxInvoiceTowerDetail = trxInvoiceTowerDetailService
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                var logARActivity = logARActivityService
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                var historySources =
                     (
                         from a in trxInvoiceTowerDetailService
                             .GetListAsIQueryable(uowAR)
                             .AsNoTracking()

                         join b in trxARSONumberGroupService
                             .GetListAsIQueryable(uowAR)
                             on a.trxARSONumberGroupID equals b.ID

                         join c in logARActivityService
                             .GetListAsIQueryable(uowAR)
                             on b.SONumber equals c.SONumber

                         where a.trxInvoiceID == invoice.ID
                         select new
                         {
                             LogARActivityID = c.ID,
                             TrxARSONumberGroup = b
                         }
                     ).ToList();

                foreach (var item in historySources)
                {
                    item.TrxARSONumberGroup.mstARActivityStatusID = nextStatusID;
                    item.TrxARSONumberGroup.UpdatedBy = _user.UserId;
                    item.TrxARSONumberGroup.UpdatedDate = DateTime.Now;

                    await trxARSONumberGroupService.UpdateAsync(item.TrxARSONumberGroup);
                }

                if (historySources.Any())
                {
                    var historyEntities = historySources.Select(x => new logARActivityHistory
                    {
                        logARActivityID = x.LogARActivityID,
                        trxARSONumberGroupID = x.TrxARSONumberGroup.ID,
                        trxInvoiceID = invoice.ID,
                        Remark = "CN Invoice",
                        mstARActivityStatusID = nextStatusID,
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = _user.UserId,
                        IsActive = true
                    }).ToList();


                    await logARActivityHistoryService.AddBulkAsync(uowAR, historyEntities);
                }

                await uowAR.SaveChangesAsync();
                await uowAR.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await uowAR.RollbackAsync();
                throw ex;
            }
        }
    }
}
