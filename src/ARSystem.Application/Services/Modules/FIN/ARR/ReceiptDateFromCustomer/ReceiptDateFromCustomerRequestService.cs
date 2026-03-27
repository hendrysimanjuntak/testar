using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ReceiptDateFromCustomer;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ReceiptDateFromCustomer;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ReceiptDateFromCustomer
{
    public class ReceiptDateFromCustomerRequestService : IReceiptDateFromCustomerRequestService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConnectionMultiplexer _redis;

        public ReceiptDateFromCustomerRequestService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceScopeFactory scopeFactory,
            IConnectionMultiplexer redis)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _scopeFactory = scopeFactory;
            _redis = redis;
        }

        public async Task<ReceiptValidationResult> Validate(
            byte[] fileBytes,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message, List<ReceiptValidationRow> errors)> progress,
            CancellationToken cancellationToken,
            string referenceId)
        {
            const int READ_EXCEL = 5;
            const int COLLECT_INVOICE = 10;
            const int DB_CHECK = 25;
            const int ROW_VALIDATE = 60;

            var result = new ReceiptValidationResult();
            var redisDb = _redis.GetDatabase();
            var redisKey = $"validateReceipt:{referenceId}";

            cancellationToken.Register(async () =>
            {
                progress?.Report((0, "Validation cancelled", result.Records));
                await SaveProgressToRedis(redisDb, redisKey, 0, "Validation cancelled", result);
            });

            using var scope = _scopeFactory.CreateScope();
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            var trxInvoiceService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceService>();

            // =========================
            // READ EXCEL
            // =========================
            cancellationToken.ThrowIfCancellationRequested();
            progress?.Report((READ_EXCEL, "Reading Excel", result.Records));
            await SaveProgressToRedis(redisDb, redisKey, READ_EXCEL, "Reading Excel", result);

            var table = ReadExcelToDataTable(fileBytes);
            if (table.Rows.Count == 0)
            {
                result.Records.Add(new ReceiptValidationRow { Message = "Excel file is empty" });
                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);
                return result;
            }

            const string colInvoice = "InvoiceNumber";
            const string colReceiptDate = "ReceiptDateFromCustomer";
            if (!table.Columns.Contains(colInvoice) || !table.Columns.Contains(colReceiptDate))
            {
                result.Records.Add(new ReceiptValidationRow
                {
                    Message = "Invalid Excel format. Required columns: InvoiceNumber, ReceiptDateFromCustomer"
                });
                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);
                return result;
            }

            // =========================
            // COLLECT INVOICE
            // =========================
            cancellationToken.ThrowIfCancellationRequested();
            progress?.Report((READ_EXCEL + COLLECT_INVOICE, "Collecting Invoice Numbers", result.Records));
            await SaveProgressToRedis(redisDb, redisKey, READ_EXCEL + COLLECT_INVOICE, "Collecting Invoice Numbers", result);

            string CleanString(string input) => input?.Trim().Replace("\u00A0", "") ?? "";

            var excelInvoices = table.AsEnumerable()
                .Select(r => CleanString(r[colInvoice]?.ToString()))
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!excelInvoices.Any())
            {
                result.Records.Add(new ReceiptValidationRow { Message = "InvoiceNumber column is empty" });
                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);
                return result;
            }

            // =========================
            // DB CHECK (BATCH)
            // =========================
            var existingInvoiceSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            const int batchSize = 500;
            var totalBatch = (int)Math.Ceiling(excelInvoices.Count / (double)batchSize);

            var trxInvoices = uowAR.Context.Set<trxInvoice>()
                .AsNoTracking();

            for (int batchIndex = 0; batchIndex < totalBatch; batchIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var batch = excelInvoices
                    .Skip(batchIndex * batchSize)
                    .Take(batchSize)
                    .Select(x => x.Trim().ToUpper())
                    .Where(x => !string.IsNullOrEmpty(x))
                    .ToList();

                if (!batch.Any()) continue;

                var query =
                     from inv in trxInvoices
                     where inv.InvoiceNumber != null
                           && batch.Contains(inv.InvoiceNumber.ToUpper())
                           && inv.mstARActivityStatusID == 16
                     select inv.InvoiceNumber;


                var found = await query.ToListAsync(cancellationToken);

                foreach (var inv in found)
                    existingInvoiceSet.Add(inv.Trim().ToUpper());

                var percent = READ_EXCEL + COLLECT_INVOICE + ((batchIndex + 1) * DB_CHECK / totalBatch);
                var message = $"Checking invoice batch {batchIndex + 1}/{totalBatch}";
                progress?.Report((percent, message, result.Records));
                await SaveProgressToRedis(redisDb, redisKey, percent, message, result);
            }

            // =========================
            // VALIDATE ROW
            // =========================
            var totalRows = table.Rows.Count;
            for (int i = 0; i < totalRows; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var row = table.Rows[i];

                var invoice = row[colInvoice]?.ToString()?.Trim();
                var receiptDateStr = row[colReceiptDate]?.ToString()?.Trim();

                string validationStatus = "Valid";
                string message = string.Empty;
                DateTime receiptDate = DateTime.MinValue;

                // Validasi
                if (string.IsNullOrEmpty(invoice))
                {
                    validationStatus = "Invalid";
                    message = "InvoiceNo is required";
                }
                else if (string.IsNullOrEmpty(receiptDateStr))
                {
                    validationStatus = "Invalid";
                    message = "ReceiptDateFromCustomer is required";
                }
                else if (!DateTime.TryParse(receiptDateStr, out receiptDate))
                {
                    validationStatus = "Invalid";
                    message = "ReceiptDateFromCustomer must be a valid date";
                }
                else if (!existingInvoiceSet.Contains(invoice.Trim().ToUpper()))
                {
                    validationStatus = "Invalid";
                    message = "InvoiceNumber not found in system";
                }

                result.Records.Add(new ReceiptValidationRow
                {
                    InvoiceNumber = invoice ?? string.Empty,
                    ReceiptDateFromCustomer = receiptDate.ToString("yyyy-MM-dd"),
                    ValidationStatus = validationStatus,
                    Message = message
                });

                var percentRow = READ_EXCEL + COLLECT_INVOICE + DB_CHECK + ((i + 1) * ROW_VALIDATE / totalRows);
                var messageRow = $"Validating row {i + 1}/{totalRows}";
                progress?.Report((percentRow, messageRow, result.Records));
                await SaveProgressToRedis(redisDb, redisKey, percentRow, messageRow, result);
            }

            await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);
            return result;
        }

        public async Task SubmitValid(
            SubmitValidReceiptDateRequest request,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress,
            CancellationToken token,
            string referenceId)
        {
            var currentUser = contextData.User as CurrentUser
                ?? throw new InvalidOperationException("Invalid user context");

            using var scope = _scopeFactory.CreateScope();

            var scopedAppContext = scope.ServiceProvider.GetRequiredService<IApplicationContext>();
            scopedAppContext.SetRunContext(
                currentUser,
                contextData.CompanyGroupID,
                contextData.CompanyID,
                contextData.CompanyGroupName
            );

            var trxInvoiceService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceService>();
            var trxARSONumberGroupService = scope.ServiceProvider.GetRequiredService<ItrxARSONumberGroupService>();
            var trxInvoiceTowerDetailService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceTowerService>();
            var logARActivityHistoryService = scope.ServiceProvider.GetRequiredService<IlogARActivityHistoryService>();
            var logARActivityService = scope.ServiceProvider.GetRequiredService<IlogARActivityService>();

            using var uowAR =
                _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            const int nextStatusID = 24;

            int total = request.Invoices.Count;
            int processed = 0;

            const int UPDATE_PHASE_MAX = 60;
            const int BULK_UPDATE_PHASE = 70;
            const int LOG_PREPARE_PHASE = 85;

            progress?.Report((0, "Starting Upload Receipt Bulky process..."));

            await uowAR.BeginTransactionAsync();

            try
            {

                var invoiceNumbers = request.Invoices
                    .Select(x => x.InvoiceNumber)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var trxInvoices = await trxInvoiceService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => invoiceNumbers.Contains(x.InvoiceNumber))
                    .ToListAsync(token);

                var invoiceDict = trxInvoices
                    .ToDictionary(x => x.InvoiceNumber, StringComparer.OrdinalIgnoreCase);

                foreach (var item in request.Invoices)
                {
                    token.ThrowIfCancellationRequested();

                    if (!invoiceDict.TryGetValue(item.InvoiceNumber, out var trxInvoice))
                    {
                        processed++;
                        continue;
                    }

                    trxInvoice.ReceiptDateFromCustomer = item.ReceiptDateFromCustomer;
                    trxInvoice.mstARActivityStatusID = nextStatusID;
                    trxInvoice.UpdatedBy = currentUser.UserName;
                    trxInvoice.UpdatedDate = DateTime.Now;

                    processed++;

                    var percent = (int)((processed / (double)total) * UPDATE_PHASE_MAX);
                    progress?.Report((percent, $"Processing invoice {processed}/{total}"));
                }

                progress?.Report((65, "Saving invoices to database..."));
                await trxInvoiceService.UpdateBulkAsync(uowAR, trxInvoices);
                progress?.Report((BULK_UPDATE_PHASE, "Invoice update completed"));


                var invoiceIds = trxInvoices
                    .Select(x => x.ID)
                    .ToList(); // List<long>

                var trxInvoiceTowerDetails = await trxInvoiceTowerDetailService
                    .GetListAsIQueryable(uowAR)
                    .Where(x =>
                        x.trxInvoiceID.HasValue &&
                        invoiceIds.Contains(x.trxInvoiceID.Value))
                    .AsNoTracking()
                    .ToListAsync(token);

                var arsoGroupIds = trxInvoiceTowerDetails
                    .Select(x => x.trxARSONumberGroupID)
                    .Distinct()
                    .ToList();

                var trxARSONumberGroups = await trxARSONumberGroupService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => arsoGroupIds.Contains(x.ID))
                    .ToListAsync(token);

                foreach (var group in trxARSONumberGroups)
                {
                    group.mstARActivityStatusID = nextStatusID;
                    group.UpdatedBy = currentUser.UserName;
                    group.UpdatedDate = DateTime.Now;
                }

                await trxARSONumberGroupService.UpdateBulkAsync(uowAR, trxARSONumberGroups);

                var soNumbers = trxARSONumberGroups
                    .Select(x => x.SONumber)
                    .Distinct()
                    .ToList();

                var logARActivities = await logARActivityService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => soNumbers.Contains(x.SONumber))
                    .AsNoTracking()
                    .ToListAsync(token);

                progress?.Report((LOG_PREPARE_PHASE, "Preparing activity history data..."));

                var historySources =
                 (
                     from a in trxInvoiceTowerDetails
                     join b in trxARSONumberGroups
                         on a.trxARSONumberGroupID equals b.ID
                     join c in logARActivities
                         on b.SONumber equals c.SONumber
                     where
                         a.trxInvoiceID.HasValue &&
                         invoiceIds.Contains(a.trxInvoiceID.Value) 
                     select new
                     {
                         LogARActivityID = c.ID,
                         TrxARSONumberGroup = b,
                         TrxInvoiceID = a.trxInvoiceID.Value
                     }
                 ).ToList();


                if (historySources.Any())
                {
                    var histories = historySources.Select(x => new logARActivityHistory
                    {
                        logARActivityID = x.LogARActivityID,
                        trxARSONumberGroupID = x.TrxARSONumberGroup.ID,
                        trxInvoiceID = x.TrxInvoiceID,
                        Remark = "Upload Receipt Date from Customer Bulky",
                        mstARActivityStatusID = nextStatusID,
                        CreatedDate = DateTime.Now,
                        CreatedBy = currentUser.UserId,
                        IsActive = true
                    }).ToList();

                    progress?.Report((90, "Saving activity history..."));
                    await logARActivityHistoryService.AddBulkAsync(uowAR, histories);
                }

                await uowAR.CommitAsync();
                progress?.Report((100, "Upload Receipt Bulky completed successfully"));
            }
            catch(Exception ex)
            {
                await uowAR.RollbackAsync();
                throw;
            }
        }


        private async Task SaveProgressToRedis(IDatabase db, string key, int percent, string message, ReceiptValidationResult result)
        {
            var payload = new
            {
                Percent = percent,
                Message = message,
                Records = result.Records.Select(r => new
                {
                    r.InvoiceNumber,
                    r.ReceiptDateFromCustomer,
                    r.ValidationStatus,
                    r.Message
                }),
                Summary = new
                {
                    result.TotalRows,
                    result.ValidRows,
                    result.InvalidRows
                }
            };
            var json = System.Text.Json.JsonSerializer.Serialize(payload);
            //await db.StringSetAsync(key, json, TimeSpan.FromHours(1));
            await db.StringSetAsync(key, json, TimeSpan.FromMinutes(15));
        }

        private static DataTable ReadExcelToDataTable(byte[] fileBytes)
        {
            var table = new DataTable();

            using var ms = new MemoryStream(fileBytes);
            using var workbook = new XLWorkbook(ms);
            var worksheet = workbook.Worksheet(1);

            var headerRow = worksheet.FirstRowUsed();
            foreach (var cell in headerRow.Cells())
                table.Columns.Add(cell.GetString());

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                var dataRow = table.NewRow();
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    var cell = row.Cell(i + 1);

                    if (table.Columns[i].ColumnName == "ReceiptDateFromCustomer")
                    {
                        if (cell.DataType == XLDataType.DateTime)
                        {
                            var dateValue = cell.GetDateTime();
                            dataRow[i] = dateValue.ToString("yyyy-MM-dd");
                        }
                        else if (!string.IsNullOrWhiteSpace(cell.GetValue<string>()))
                        {
                            if (DateTime.TryParse(cell.GetValue<string>(), out DateTime parsedDate))
                            {
                                dataRow[i] = parsedDate.ToString("yyyy-MM-dd");
                            }
                            else
                            {
                                dataRow[i] = cell.GetValue<string>()?.Trim();
                            }
                        }
                        else
                        {
                            dataRow[i] = string.Empty;
                        }
                    }

                    else
                    {
                        dataRow[i] = cell.GetValue<string>()?.Trim();
                    }
                }
                table.Rows.Add(dataRow);
            }

            return table;
        }

        public class ReceiptValidationRow
        {
            public string InvoiceNumber { get; set; } = string.Empty;
            public string ReceiptDateFromCustomer { get; set; } = string.Empty;
            public string ValidationStatus { get; set; } = "Valid"; // "Valid" atau "Invalid"
            public string Message { get; set; } = string.Empty; 

            public bool IsValid => ValidationStatus == "Valid";
        }

        public class ReceiptValidationResult
        {
            public List<ReceiptValidationRow> Records { get; set; } = new();
            public int TotalRows => Records.Count;
            public int ValidRows => Records.Count(r => r.IsValid);
            public int InvalidRows => Records.Count(r => !r.IsValid);
        }
    }
}
