using ARSystem.Application.DTOs.FIN.ARPayment;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public class ARPaymentInvoiceCollector
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ARPaymentProgressReporter _progressReporter;

        private const int BATCH_SIZE = 300;

        public ARPaymentInvoiceCollector(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceScopeFactory scopeFactory)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _scopeFactory = scopeFactory;
            _progressReporter = new ARPaymentProgressReporter(null);
        }

        // =====================================================
        // MAIN
        // =====================================================
        public async Task<InvoiceCollectionResult> CollectAndValidateInvoices(
            DataTable table,
            BackgroundRunContext contextData,
            CancellationToken cancellationToken,
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int readExcelProgress,
            int collectInvoiceProgress,
            int dbCheckProgress)
        {
            var documentPaymentList = ExtractDocumentPayments(table);
            var invoiceList = ExtractInvoiceNumbers(table);

            var duplicateInvoiceSet = FindDuplicateInvoices(invoiceList);

            var existingInvoiceSet = await CheckExistingInvoices(
                invoiceList,
                contextData,
                cancellationToken,
                realtimeProgress,
                redisKey,
                readExcelProgress,
                collectInvoiceProgress,
                dbCheckProgress);

            var documentPaymentDateMap = await CheckExistingDocumentPayments(
                documentPaymentList,
                contextData,
                cancellationToken,
                realtimeProgress,
                redisKey,
                readExcelProgress,
                collectInvoiceProgress,
                dbCheckProgress);

            return new InvoiceCollectionResult
            {
                DuplicateInvoiceSet = duplicateInvoiceSet,
                ExistingInvoiceSet = existingInvoiceSet,
                ExistingDocumentPaymentSet = documentPaymentDateMap
            };
        }

        // =====================================================
        // EXTRACT
        // =====================================================
        private List<string> ExtractDocumentPayments(DataTable table)
        {
            return table.AsEnumerable()
                .Select(r => ARPaymentStringHelper.CleanString(r["DocumentPayment"]?.ToString()))
                .Where(x =>
                    !string.IsNullOrEmpty(x) &&
                    !x.Equals("OTHERS", StringComparison.OrdinalIgnoreCase)
                )
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }


        private List<string> ExtractInvoiceNumbers(DataTable table)
        {
            return table.AsEnumerable()
                .Select(r => ARPaymentStringHelper.CleanString(r["InvoiceNumber"]?.ToString()))
                .Where(x => !string.IsNullOrEmpty(x))
                .ToList();
        }

        // =====================================================
        // DUPLICATE CHECK
        // =====================================================
        private HashSet<string> FindDuplicateInvoices(List<string> invoiceList)
        {
            return invoiceList
                .GroupBy(x => x, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        // =====================================================
        // EXISTING INVOICE CHECK
        // =====================================================
        private async Task<HashSet<string>> CheckExistingInvoices(
            List<string> invoiceList,
            BackgroundRunContext contextData,
            CancellationToken cancellationToken,
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int readExcelProgress,
            int collectInvoiceProgress,
            int dbCheckProgress)
        {
            var existingInvoiceSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var totalBatch = (int)Math.Ceiling(invoiceList.Count / (double)BATCH_SIZE);
            var currentUser = contextData.User as CurrentUser;

            for (int i = 0; i < totalBatch; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var batch = invoiceList
                    .Skip(i * BATCH_SIZE)
                    .Take(BATCH_SIZE)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var foundInvoices = await QueryInvoicesFromDatabase(
                    batch,
                    contextData,
                    currentUser,
                    cancellationToken);

                foreach (var inv in foundInvoices)
                {
                    existingInvoiceSet.Add(inv.InvoiceNumber);
                }

                var percent = readExcelProgress + collectInvoiceProgress +
                              ((i + 1) * dbCheckProgress / totalBatch);

                realtimeProgress?.Report(new RealtimeProgressDto(
                    percent,
                    $"Checking invoice batch {i + 1}/{totalBatch}",
                    null));
            }

            return existingInvoiceSet;
        }

        private async Task<List<InvoiceStatusInfo>> QueryInvoicesFromDatabase(
            List<string> batch,
            BackgroundRunContext contextData,
            CurrentUser currentUser,
            CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            using var uow = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            var scopedAppContext = scope.ServiceProvider.GetRequiredService<IApplicationContext>();
            scopedAppContext.SetRunContext(
                currentUser,
                contextData.CompanyGroupID,
                contextData.CompanyID,
                contextData.CompanyGroupName);

            var trxInvoiceService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceService>();

            return await trxInvoiceService
                .GetListAsIQueryable(uow)
                .AsNoTracking()
                .Where(x =>
                    x.InvoiceNumber != null &&
                    batch.Contains(x.InvoiceNumber)
                )
                .Select(x => new InvoiceStatusInfo
                {
                    InvoiceNumber = x.InvoiceNumber,
                    StatusID = x.mstARActivityStatusID
                })
                .ToListAsync(cancellationToken);
        }

        // =====================================================
        // DOCUMENT PAYMENT CHECK
        // =====================================================
        private async Task<Dictionary<string, DocumentPaymentInfo>> CheckExistingDocumentPayments(
            List<string> documentPayments,
            BackgroundRunContext contextData,
            CancellationToken cancellationToken,
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int readExcelProgress,
            int collectInvoiceProgress,
            int dbCheckProgress)
        {
            var map = new Dictionary<string, DocumentPaymentInfo>(StringComparer.OrdinalIgnoreCase);

            if (documentPayments.Count == 0)
                return map;

            var totalBatch = (int)Math.Ceiling(documentPayments.Count / (double)BATCH_SIZE);
            var currentUser = contextData.User as CurrentUser;

            for (int i = 0; i < totalBatch; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var batch = documentPayments
                    .Skip(i * BATCH_SIZE)
                    .Take(BATCH_SIZE)
                    .ToList();

                var list = await QueryDocumentPaymentsFromDatabase(
                    batch, contextData, currentUser, cancellationToken);

                foreach (var dp in list)
                {
                    // RULE: 1 DocumentPayment = 1 Record
                    if (!map.ContainsKey(dp.DocumentPayment))
                        map[dp.DocumentPayment] = dp;
                }
            }

            return map;
        }

        private async Task<List<DocumentPaymentInfo>> QueryDocumentPaymentsFromDatabase(
            List<string> batch,
            BackgroundRunContext contextData,
            CurrentUser currentUser,
            CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            using var uow = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            var appContext = scope.ServiceProvider.GetRequiredService<IApplicationContext>();
            appContext.SetRunContext(
                currentUser,
                contextData.CompanyGroupID,
                contextData.CompanyID,
                contextData.CompanyGroupName);

            var service = scope.ServiceProvider.GetRequiredService<IvwDocumentPaymentService>();

            // ✅ OPTION 1: Buat DTO class
            var rawData = await service
                .GetListAsIQueryable(uow)
                .AsNoTracking()
                .Where(x =>
                    x.DocumentPayment != null &&
                    batch.Contains(x.DocumentPayment))
                .Select(x => new DocumentPaymentRawData  
                {
                    DocumentPayment = x.DocumentPayment,
                    PaymentReceivedDate = x.PaymentReceivedDate,
                    ActualTotalPayment = x.ActualTotalPayment,
                    CompanyID = x.CompanyID,
                    AccountNumber = x.AccountNumber
                })
                .ToListAsync();

            var formats = new[]
            {
                "yyyy-MM-dd",
                "yyyy-MM-dd HH:mm:ss",
                "dd/MM/yyyy"
            };

            var result = new List<DocumentPaymentInfo>();

            foreach (var x in rawData)
            {
                if (!DateTime.TryParseExact(
                        x.PaymentReceivedDate,
                        formats,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var parsedDate))
                {
                    continue;
                }

                result.Add(new DocumentPaymentInfo
                {
                    DocumentPayment = x.DocumentPayment,
                    PaymentReceivedDate = parsedDate,
                    ActualTotalPayment = x.ActualTotalPayment,
                    CompanyID = ARPaymentStringHelper.CleanString(x.CompanyID),
                    AccountNumber = ARPaymentStringHelper.CleanString(x.AccountNumber)
                });
            }

            return result;
        }
    }

    // =====================================================
    // DTOs
    // =====================================================
    public class InvoiceCollectionResult
    {
        public HashSet<string> DuplicateInvoiceSet { get; set; }
        public HashSet<string> ExistingInvoiceSet { get; set; }
        public Dictionary<string, int> InvoiceStatusMap { get; set; }
        public Dictionary<string, DocumentPaymentInfo> ExistingDocumentPaymentSet { get; set; }
    }

    public class InvoiceStatusInfo
    {
        public string InvoiceNumber { get; set; }
        public int? StatusID { get; set; }
    }

    public class DocumentPaymentInfo
    {
        public string DocumentPayment { get; set; }
        public DateTime PaymentReceivedDate { get; set; }
        public decimal? ActualTotalPayment { get; set; }
        public string CompanyID { get; set; }
        public string AccountNumber { get; set; }
    }

    public class DocumentPaymentRawData
    {
        public string DocumentPayment { get; set; }
        public string PaymentReceivedDate { get; set; }
        public decimal? ActualTotalPayment { get; set; }
        public string CompanyID { get; set; }
        public string AccountNumber { get; set; }
    }

}
