using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ReceiptDateFromCustomer;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.BADownTime;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.ReconcileInput;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.RevenueSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Domain.Models.ViewModels.BAPSValidationBulky;
using ARSystem.Domain.Models.ViewModels.DataCorrective;
using ARSystem.Domain.Models.ViewModels.ReconcileInput;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Data;
using System.Globalization;


namespace ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.ReconcileInput
{

    public class CorrectiveDataRequestService : ICorrectiveDataRequestService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConnectionMultiplexer _redis;

        public CorrectiveDataRequestService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IServiceScopeFactory scopeFactory,
            IConnectionMultiplexer redis)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
            _scopeFactory = scopeFactory;
            _redis = redis;
        }

        public async Task<CorrectiveDataValidationResult> Validate(
            byte[] fileBytes,
            string originalFileName,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message, List<CorrectiveDataValidationRow> errors)> progress,
            CancellationToken cancellationToken,
            string referenceId)
        {
            const int READ_EXCEL = 5;
            const int COLLECT_INVOICE = 10;
            const int DB_CHECK = 25;
            const int ROW_VALIDATE = 60;

            var result = new CorrectiveDataValidationResult();

            var redisDb = _redis.GetDatabase();
            var redisKey = $"validateReceipt:{referenceId}";

            cancellationToken.Register(async () =>
            {
                progress?.Report((0, "Validation cancelled", result.Records));
                await SaveProgressToRedis(redisDb, redisKey, 0, "Validation cancelled", result);
            });

            using var scope = _scopeFactory.CreateScope();
            var uowAR = _unitOfWorkFactory.Create();

            if (uowAR == null)
                throw new InvalidOperationException("UnitOfWork creation failed");

            // =========================
            // READ EXCEL
            // =========================
            cancellationToken.ThrowIfCancellationRequested();

            progress?.Report((READ_EXCEL, "Reading Excel", result.Records));
            await SaveProgressToRedis(redisDb, redisKey, READ_EXCEL, "Reading Excel", result);

            var table = ReadExcelToDataTable(fileBytes);

            if (table.Rows.Count == 0)
            {
                result.Records.Add(new CorrectiveDataValidationRow
                {
                    Message = "Excel file is empty"
                });

                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);

                return result;
            }

            // =========================
            // DEFINE COLUMN NAMES
            // =========================
            const string colSONumber = "SONumber";
            const string colRemarkAdjustment = "RemarkAdjustment";
            const string colGenerateType = "GenerateType";
            const string colAmountAdjustment = "AmountAdjustment";
            const string colRemark = "AdjustmentOthers";

            // =========================
            // VALIDATE REQUIRED COLUMNS
            // =========================
            var requiredColumns = new[]
            {
                colSONumber,
                colRemarkAdjustment,
                colGenerateType,
                colAmountAdjustment,
                colRemark
            };

            var missingColumns = requiredColumns
                .Where(col => !table.Columns.Contains(col))
                .ToList();

            if (missingColumns.Any())
            {
                result.Records.Add(new CorrectiveDataValidationRow
                {
                    Message = "Invalid Excel format. Missing: " +
                              string.Join(", ", missingColumns)
                });

                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);

                return result;
            }

            // =========================
            // CLEAN FUNCTION
            // =========================
            string CleanString(object value)
            {
                if (value == null || value == DBNull.Value)
                    return string.Empty;

                return value.ToString()
                    .Trim()
                    .Replace("\u00A0", "");
            }

            // =========================
            // COLLECT SONUMBER FROM EXCEL
            // =========================
            cancellationToken.ThrowIfCancellationRequested();

            progress?.Report((READ_EXCEL + COLLECT_INVOICE,
                "Collecting SO Numbers", result.Records));

            await SaveProgressToRedis(redisDb, redisKey,
                READ_EXCEL + COLLECT_INVOICE,
                "Collecting SO Numbers", result);

            var excelSONumbers = table.AsEnumerable()
                .Select(r => CleanString(r[colSONumber]).ToUpper())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            if (!excelSONumbers.Any())
            {
                result.Records.Add(new CorrectiveDataValidationRow
                {
                    Message = "SONumber column is empty"
                });

                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);

                return result;
            }

            // =========================
            // DB CHECK
            // =========================
            var soDataDict = new Dictionary<string, vwValidateDataCorrective>();

            const int batchSize = 500;

            var totalBatch = (int)Math.Ceiling(excelSONumbers.Count / (double)batchSize);

            var trxAR = uowAR.Context
                .Set<vwValidateDataCorrective>()
                .AsNoTracking();

            for (int batchIndex = 0; batchIndex < totalBatch; batchIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var batch = excelSONumbers
                    .Skip(batchIndex * batchSize)
                    .Take(batchSize)
                    .ToList();

                if (!batch.Any())
                    continue;

                var foundList = await trxAR
                    .Where(x => x.SONumber != null &&
                                batch.Contains(x.SONumber.ToUpper()))
                    .ToListAsync(cancellationToken);

                foreach (var item in foundList)
                {
                    var key = CleanString(item.SONumber).ToUpper();

                    if (!soDataDict.ContainsKey(key))
                        soDataDict.Add(key, item);
                }

                var percent = READ_EXCEL + COLLECT_INVOICE +
                              ((batchIndex + 1) * DB_CHECK / totalBatch);

                var message = $"Checking SO batch {batchIndex + 1}/{totalBatch}";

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

                var soNumber = CleanString(row[colSONumber]).ToUpper();
                var remarkAdjustment = CleanString(row[colRemarkAdjustment]);
                var amountAdjustment = SafeDecimal(row[colAmountAdjustment]);
                var generateType = CleanString(row[colGenerateType]);
                var remark = CleanString(row[colRemark]);



                string validationStatus = "Valid";
                string message = "";

                string siteID = "";
                string siteName = "";

                // VALIDATION
                if (string.IsNullOrEmpty(soNumber))
                {
                    validationStatus = "Invalid";
                    message = "SONumber is required";
                }
                else if (!soDataDict.TryGetValue(soNumber, out var dbData))
                {
                    validationStatus = "Invalid";
                    message = "SONumber not found";
                }
                else if (generateType.Equals("Recurring", StringComparison.OrdinalIgnoreCase) && remark.Equals("Dismantle", StringComparison.OrdinalIgnoreCase))
                {
                    validationStatus = "Valid";
                    amountAdjustment = 0;
                    message = "Selecting Dismantle - Recurring will be reset the values of Amount per Period, Overblast, and Inflation to 0";
                }
                else
                {
                    siteID = dbData.SiteID ?? "";
                    siteName = dbData.SiteName ?? "";
                }

                // ADD RESULT
                result.Records.Add(new CorrectiveDataValidationRow
                {
                    SONumber = soNumber,
                    SiteID = siteID,
                    SiteName = siteName,
                    RemarkAdjustment = remarkAdjustment,
                    GenerateType = generateType,
                    AmountAdjustment = amountAdjustment, // ✅ decimal?
                    AdjustmentOthers = remark,
                    ValidationStatus = validationStatus,
                    Message = message
                });

                var percentRow =
                    READ_EXCEL +
                    COLLECT_INVOICE +
                    DB_CHECK +
                    ((i + 1) * ROW_VALIDATE / totalRows);

                var messageRow = $"Validating row {i + 1}/{totalRows}";

                progress?.Report((percentRow, messageRow, result.Records));

                await SaveProgressToRedis(redisDb,
                    redisKey,
                    percentRow,
                    messageRow,
                    result);
            }

            // =========================
            // FINISH
            // =========================
            await SaveProgressToRedis(redisDb,
                redisKey,
                100,
                "Validation completed",
                result);

            return result;
        }

        private async Task SaveProgressToRedis(IDatabase db, string key, int percent, string message, CorrectiveDataValidationResult result)
        {
            var payload = new
            {
                Percent = percent,
                Message = message,
                Records = result.Records.Select(r => new
                {
                    r.SONumber,
                    r.SiteID,
                    r.SiteName,
                    r.RemarkAdjustment,
                    r.GenerateType,
                    r.AdjustmentOthers,
                    r.AmountAdjustment,
                    r.NormalRevenue,
                    r.NetRevenue,
                    r.BalanceAcrue,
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
            await db.StringSetAsync(key, json, TimeSpan.FromHours(1));
        }

        private decimal? SafeDecimal(object value)
        {
            try
            {
                if (value == null || value == DBNull.Value)
                    return null;

                if (value is decimal d)
                    return d;

                if (value is double db)
                    return Convert.ToDecimal(db);

                var text = value.ToString()?.Trim().Replace(",", "");

                if (decimal.TryParse(text, out var result))
                    return result;

                return null;
            }
            catch
            {
                return null;
            }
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

        public async Task<bool> CreateBulky(
            List<vmDataCorrective> posts,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)>? progress = null)
        {
            if (posts == null || !posts.Any())
                throw new Exception("No data found to save.");

            var currentUser = contextData.User as CurrentUser;

            using var scope = _scopeFactory.CreateScope();

            var scopedAppContext = scope.ServiceProvider
                .GetRequiredService<IApplicationContext>();

            scopedAppContext.SetRunContext(
                currentUser,
                contextData.CompanyGroupID,
                contextData.CompanyID,
                contextData.CompanyGroupName);

            var uow = _unitOfWorkFactory.Create();
            await uow.BeginTransactionAsync();

            try
            {
                var dbSet = uow.Context.Set<trxDataCorrective>();

                int total = posts.Count;
                int processed = 0;

                var entities = new List<trxDataCorrective>();

                foreach (var post in posts)
                {
                    var entity = new trxDataCorrective
                    {
                        SONumber = post.soNumber,
                        RemarkAdjustment = post.remarkAdjustment,
                        Message = post.Message,
                        ValidationStatus = post.ValidationStatus,
                        GenerateType = post.generateType,
                        AmountAdjustment = post.AmountAdjustment,
                        Period = post.Period,
                        AdjusmentOthers = post.AdjusmentOthers, 

                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = currentUser?.UserId ?? "SYSTEM",
                        MstCompanyGroupID = contextData.CompanyGroupID,
                        MstCompanyID = contextData.CompanyID,
                        IsActive = true
                    };

                    entities.Add(entity);

                    processed++;

                    int percent = (processed * 100) / total;

                    progress?.Report((percent,
                        $"Preparing data {processed}/{total} : {post.soNumber}"));
                }

                // BULK INSERT (EF Core optimized)
                await dbSet.AddRangeAsync(entities);

                await uow.SaveChangesAsync();

                await uow.CommitAsync();

                progress?.Report((100, "Bulk insert completed"));

                return true;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();

                progress?.Report((-1, "ERROR while saving trxDataCorrective"));

                throw;
            }
        }


        public class CorrectiveDataValidationRow
        {
            public string SONumber { get; set; } = string.Empty;
            public string SiteID { get; set; } = string.Empty;
            public string SiteName { get; set; } = string.Empty;
            public string RemarkAdjustment { get; set; } = string.Empty;
            public string GenerateType { get; set; } = string.Empty;
            public decimal? TotalAdjustment { get; set; }
            public decimal? AmountAdjustment { get; set; }
            public decimal? NormalRevenue { get; set; }
            public decimal? NetRevenue { get; set; }
            public decimal? BalanceAcrue { get; set; }
            public string ValidationStatus { get; set; } = "Valid"; // "Valid" atau "Invalid"
            public string Message { get; set; } = string.Empty;
            public string AdjustmentOthers { get; set; } = string.Empty;

            public bool IsValid => ValidationStatus == "Valid";
        }

        public class CorrectiveDataValidationResult
        {
            public List<CorrectiveDataValidationRow> Records { get; set; } = new();
            public int TotalRows => Records.Count;
            public int ValidRows => Records.Count(r => r.IsValid);
            public int InvalidRows => Records.Count(r => !r.IsValid);
        }
    }
}
