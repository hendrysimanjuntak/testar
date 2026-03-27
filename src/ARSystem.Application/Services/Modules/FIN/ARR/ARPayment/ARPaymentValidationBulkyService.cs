using ARSystem.Application.DTOs.FIN.ARPayment;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public class ARPaymentValidationBulkyService : IARPaymentValidationBulkyService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConnectionMultiplexer _redis;

        private readonly ARPaymentExcelReader _excelReader;
        private readonly ARPaymentInvoiceCollector _invoiceCollector;
        private readonly ARPaymentRowValidator _rowValidator;
        private readonly ARPaymentProgressReporter _progressReporter;

        private const int READ_EXCEL = 5;
        private const int COLLECT_INVOICE = 10;
        private const int DB_CHECK = 25;
        private const int ROW_VALIDATE = 60;

        public ARPaymentValidationBulkyService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceScopeFactory scopeFactory,
            IConnectionMultiplexer redis)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _scopeFactory = scopeFactory;
            _redis = redis;

            _excelReader = new ARPaymentExcelReader();
            _invoiceCollector = new ARPaymentInvoiceCollector(unitOfWorkFactory, scopeFactory);
            _rowValidator = new ARPaymentRowValidator(scopeFactory, unitOfWorkFactory);
            _progressReporter = new ARPaymentProgressReporter(redis);
        }

        public async Task<ARPaymentValidationResultDto> Validate(
            byte[] fileBytes,
            BackgroundRunContext contextData,
            IProgress<RealtimeProgressDto> realtimeProgress,
            CancellationToken cancellationToken,
            string referenceId)
        {
            var result = new ARPaymentValidationResultDto();
            string redisKey = $"ARPayment:ValidationBulky:{referenceId}";

            _progressReporter.SetupCancellationHandler(cancellationToken, redisKey);

            // Step 1: Read Excel
            cancellationToken.ThrowIfCancellationRequested();
            await _progressReporter.ReportProgress(realtimeProgress, redisKey, READ_EXCEL, "Reading Excel");

            var table = _excelReader.ReadExcelToDataTable(fileBytes);

            // Step 2: Collect and validate invoices
            cancellationToken.ThrowIfCancellationRequested();
            await _progressReporter.ReportProgress(
                realtimeProgress,
                redisKey,
                READ_EXCEL + COLLECT_INVOICE,
                "Collecting Invoice Numbers");

            var collectionResult = await _invoiceCollector.CollectAndValidateInvoices(
                table,
                contextData,
                cancellationToken,
                realtimeProgress,
                redisKey,
                READ_EXCEL,
                COLLECT_INVOICE,
                DB_CHECK);

            // Step 3: Validate rows
            await _rowValidator.ValidateRows(
                table,
                contextData,
                collectionResult.DuplicateInvoiceSet,
                collectionResult.ExistingInvoiceSet,
                collectionResult.ExistingDocumentPaymentSet,
                result,
                cancellationToken,
                realtimeProgress,
                redisKey,
                READ_EXCEL,
                COLLECT_INVOICE,
                DB_CHECK,
                ROW_VALIDATE);

            // Step 4: Complete
            await _progressReporter.ReportProgress(
                realtimeProgress,
                redisKey,
                100,
                "Validation completed",
                "Completed",
                result.Records);  // ⬅️ TAMBAHKAN PARAMETER INI

            return result;
        }
    }
}



