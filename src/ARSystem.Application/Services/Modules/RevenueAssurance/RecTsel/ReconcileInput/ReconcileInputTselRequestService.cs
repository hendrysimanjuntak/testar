using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ReceiptDateFromCustomer;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.BADownTime;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.ReconcileInput;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Domain.Models.ViewModels.ReconcileInput;
using ARSystem.Infrastructure.Data;
using Azure.Core;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Data;
using System.Diagnostics;
using static ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.ReconcileInput.ReconcileInputRequestService;


namespace ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.ReconcileInput
{
    public class ReconcileInputTselRequestService : IReconcileInputTselRequestService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConnectionMultiplexer _redis;

        public ReconcileInputTselRequestService(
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
        
        public async Task<vmEditReconcileInput> Update(vmEditReconcileInput dataPut)
        {
            if (dataPut == null)
                throw new ArgumentNullException(nameof(dataPut));

            using var uow = _unitOfWorkFactory.Create();
            await uow.BeginTransactionAsync().ConfigureAwait(false);

            try
            {
                // Mapping dari ViewModel → Entity
                var reconcileInvoiceInformation = await pUpdateInvoiceInformationEditGrid(uow, dataPut);
                var reconcileAmount = await pUpdateAmountEditGrid(uow, dataPut);
                var reconcileAdditional = await pUpdateAdditionalEditGrid(uow, dataPut);

                // Resolve service (sekali, sudah cukup)
                var invoiceInformationService = _serviceProvider.GetRequiredService<ItrxReconcileInvoiceInformationService>();
                var amountService = _serviceProvider.GetRequiredService<ItrxReconcileAmountService>();
                var additionalService = _serviceProvider.GetRequiredService<ItrxReconcileAdditionalInformationService>();

                /* ===============================
                 * INVOICE INFORMATION (UPSERT)
                 * =============================== */
                var existingInvoice = await invoiceInformationService.GetByPKAsync(uow, dataPut.trxReconcileID);
                if (existingInvoice == null)
                {
                    await invoiceInformationService.AddAsync(uow, reconcileInvoiceInformation).ConfigureAwait(false);
                }
                else
                {
                    reconcileInvoiceInformation.ID = existingInvoice.ID;
                    await invoiceInformationService.UpdateAsync(uow, reconcileInvoiceInformation).ConfigureAwait(false);
                }

                /* ===============================
                 * AMOUNT (UPSERT)
                 * =============================== */
                var existingAmount = await amountService.GetByPKAsync(uow, dataPut.trxReconcileID);
                if (existingAmount == null)
                {
                    await amountService.AddAsync(uow, reconcileAmount).ConfigureAwait(false);
                }
                else
                {
                    reconcileAmount.ID = existingAmount.ID;
                    await amountService.UpdateAsync(uow, reconcileAmount).ConfigureAwait(false);
                }

                /* ===============================
                 * ADDITIONAL INFORMATION (UPSERT)
                 * =============================== */
                var existingAdditional =
                    await additionalService
                        .GetByPKAsync(uow, dataPut.trxReconcileID);

                if (existingAdditional == null)
                {
                    await additionalService
                        .AddAsync(uow, reconcileAdditional)
                        .ConfigureAwait(false);
                }
                else
                {
                    reconcileAdditional.ID = existingAdditional.ID;
                    await additionalService.UpdateAsync(uow, reconcileAdditional).ConfigureAwait(false);
                }
                await uow.CommitAsync().ConfigureAwait(false);
                return dataPut;
            }
            catch
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }
        public async Task<vmEditReconcileInput> UpdateAmountBulky(vmEditReconcileInput dataPut)
        {
            var uow = _unitOfWorkFactory.Create();
            await uow.BeginTransactionAsync().ConfigureAwait(false);

            //var masterService = serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>(); //disini


            //dataPut.ID = existingData.TrxBADownTimeID;
            //var headerService = serviceProvider.GetRequiredService<ItrxBADownTimeService>();
            //var headerData = await pUpdateHeader2(uow, dataPut);

            //var taskLog = serviceProvider.GetRequiredService<IlogBADownTimeService>().AddAsync(uow, pMappingLogApproval2(dataPut));

            //await headerService.UpdateAsync(uow, headerData).ConfigureAwait(false);
            //await masterService.UpdateAsync(uow, existingData).ConfigureAwait(false);

            await uow.CommitAsync();
            return dataPut;
        }
        private async Task<trxReconcileInvoiceInformation> pUpdateInvoiceInformationEditGrid(IUnitOfWork uow, vmEditReconcileInput dataPut)
        {
            if (dataPut == null)
                throw new ArgumentNullException(nameof(dataPut));
            var service = _serviceProvider.GetRequiredService<ItrxReconcileInvoiceInformationService>();
            // 🔍 Cek existing data
            var existingData = await service.GetByPKAsync(uow, dataPut.trxReconcileID).ConfigureAwait(false);
            trxReconcileInvoiceInformation entity;
            if (existingData != null)
            {
                // ✅ UPDATE
                entity = existingData;
            }
            else
            {
                // ➕ INSERT (data belum ada)
                entity = new trxReconcileInvoiceInformation
                {
                    trxReconcileID = dataPut.trxReconcileID,
                };
            }
            // 🎯 FIELD YANG DISET (berlaku untuk update & insert)
            entity.MLANumber = dataPut.MLANumber;
            return entity;
        }
        private async Task<trxReconcileAmount> pUpdateAmountEditGrid(IUnitOfWork uow, vmEditReconcileInput? dataPut)
        {
            if (dataPut == null)
                throw new ArgumentNullException(nameof(dataPut));
            var service = _serviceProvider.GetRequiredService<ItrxReconcileAmountService>();
            // 🔍 Cek existing data
            var existingData = await service.GetByPKAsync(uow, dataPut.trxReconcileID).ConfigureAwait(false);
            trxReconcileAmount entity;
            if (existingData != null)
            {
                // ✅ UPDATE
                entity = existingData;
            }
            else
            {
                // ➕ INSERT (data belum ada)
                entity = new trxReconcileAmount
                {
                    trxReconcileID = dataPut.trxReconcileID,
                };
            }
            // 🎯 FIELD YANG DISET (berlaku untuk update & insert)
            entity.AdditionalAmount = dataPut.AdditionalAmount;
            entity.InflationAmount = dataPut.InflationAmount;
            entity.DeductionAmount = dataPut.DeductionAmount;
            return entity;
        }
        private async Task<trxReconcileAdditionalInformation> pUpdateAdditionalEditGrid(IUnitOfWork uow, vmEditReconcileInput? dataPut)
        {
            if (dataPut == null)
                throw new ArgumentNullException(nameof(dataPut));
            var service = _serviceProvider.GetRequiredService<ItrxReconcileAdditionalInformationService>();
            // 🔍 Cek existing data
            var existingData = await service.GetByPKAsync(uow, dataPut.trxReconcileID).ConfigureAwait(false);
            trxReconcileAdditionalInformation entity;
            if (existingData != null)
            {
                // ✅ UPDATE
                entity = existingData;
            }
            else
            {
                // ➕ INSERT (data belum ada)
                entity = new trxReconcileAdditionalInformation
                {
                    trxReconcileID = dataPut.trxReconcileID,
                };
            }
            // 🎯 FIELD YANG DISET (berlaku untuk update & insert)
            entity.LineOA = dataPut.LineOA;
            entity.LineOAReff = dataPut.LineOAReff;
            entity.RegionalCustomer = dataPut.RegionalCustomer;
            entity.SOW = dataPut.SOW;
            entity.POReffTsel = dataPut.POReffTsel;
            entity.KeteranganPLN = dataPut.KeteranganPLN;
            entity.KeteranganMBP = dataPut.KeteranganPLN;
            return entity;
        }

        //Disini
        private string NormalizeSONumber(string s)
        {
            return string.IsNullOrWhiteSpace(s)
                ? string.Empty
                : s.Trim().Replace("\u00A0", "").ToUpper();
        }

        public async Task<ReconcileInputValidationResult> Validate(
             byte[] fileBytes,
             string originalFileName,
             BackgroundRunContext contextData,
             IProgress<(int percent, string message, List<ReconcileInputValidationRow> errors)> progress,
             CancellationToken cancellationToken,
             string referenceId)

        {
            const int READ_EXCEL = 5;
            const int COLLECT_SONUMBER = 10;
            const int DB_CHECK = 25;
            const int ROW_VALIDATE = 60;

            var result = new ReconcileInputValidationResult();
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
                result.Records.Add(new ReconcileInputValidationRow { Message = "Excel file is empty" });
                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);
                return result;
            }

            const string colSONumber = "SONumber";  
            const string colBAPSType = "BAPSType";
            const string colSiro = "Siro";
            const string colTerm = "Term";
            const string colDocumentNumber = "DocumentNumber";
            const string colStartInvoiceDate = "StartInvoiceDate";
            const string colEndInvoiceDate = "EndInvoiceDate";
            const string colStartLeaseDate = "StartLeaseDate";
            const string colEndLeaseDate = "EndLeaseDate";   // sesuai nama yang kamu kirim
            const string colBaseLeasePrice = "BaseLeasePrice";
            const string colServicePrice = "ServicePrice";
            const string colInflationAmount = "InflationAmount";
            const string colAdditionalAmount = "AdditionalAmount";
            const string colDeductionAmount = "DeductionAmount";
            const string colPenaltyAmount = "PenaltyAmount";
            const string colTotalAmount = "TotalAmount";
            const string colCompanyInvoice = "CompanyInvoice";
            const string colSiteIDCustomer = "SiteIDCustomer";
            const string colSiteNameCustomer = "SiteNameCustomer";


            var requiredColumns = new[]
             {
                colSONumber,
                colBAPSType,
                colSiro,
                colTerm,
                colDocumentNumber,
                colStartInvoiceDate,
                colEndInvoiceDate,
                colStartLeaseDate,
                colEndLeaseDate,
                colBaseLeasePrice,
                colServicePrice,
                colInflationAmount,
                colAdditionalAmount,
                colDeductionAmount,
                colPenaltyAmount,
                colTotalAmount,
                colCompanyInvoice,
                colSiteIDCustomer,
                colSiteNameCustomer
            };

            var missingColumns = requiredColumns
                .Where(c => !table.Columns.Contains(c))
                .ToList();

            if (missingColumns.Any())
            {
                result.Records.Add(new ReconcileInputValidationRow
                {
                    Message = "Invalid Excel format. Missing columns: "
                              + string.Join(", ", missingColumns)
                });

                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);
                return result;
            }

            // =========================
            // COLLECT INVOICE
            // =========================
            cancellationToken.ThrowIfCancellationRequested();
            progress?.Report((READ_EXCEL + COLLECT_SONUMBER, "Collecting Invoice Numbers", result.Records));
            await SaveProgressToRedis(redisDb, redisKey, READ_EXCEL + COLLECT_SONUMBER, "Collecting Invoice Numbers", result);

            string CleanString(string input) => input?.Trim().Replace("\u00A0", "") ?? "";

            var excelInvoices = table.AsEnumerable()
                .Select(r => NormalizeSONumber(r[colSONumber]?.ToString()))
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToList();


            if (!excelInvoices.Any())
            {
                result.Records.Add(new ReconcileInputValidationRow { Message = "InvoiceNumber column is empty" });
                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);
                return result;
            }

            // =========================
            // DB CHECK (BATCH)
            // =========================
            var existingInvoiceSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dbData = new List<vwReconcileInput>();

            const int batchSize = 500;
            var totalBatch = (int)Math.Ceiling(excelInvoices.Count / (double)batchSize);

            //var trxInvoices = uowAR.Context.Set<trxInvoice>().AsNoTracking();
            var reconcileView = uowAR.Context.Set<vwReconcileInput>().AsNoTracking();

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
                var found = await reconcileView.Where(v => v.SONumber != null && batch.Contains //GET DATA FROM DB
                (v.SONumber.Trim().Replace("\u00A0", "").ToUpper()))
                    .Select(v => new vwReconcileInput
                    {
                        SONumber = v.SONumber,
                        BAPSType = v.BAPSType,
                        Siro = v.Siro
                    })
                    .ToListAsync(cancellationToken);

                dbData.AddRange(found);

                var percent = READ_EXCEL + COLLECT_SONUMBER + ((batchIndex + 1) * DB_CHECK / totalBatch);
                var message = $"Checking invoice batch {batchIndex + 1}/{totalBatch}";
                progress?.Report((percent, message, result.Records));
                await SaveProgressToRedis(redisDb, redisKey, percent, message, result);
            }

            var dbMap = dbData
                .Where(x => !string.IsNullOrWhiteSpace(x.SONumber))
                .GroupBy(x => x.SONumber.Trim().ToUpper())
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => new
                    {
                        BAPSType = x.BAPSType?.Trim(),
                        Siro = x.Siro
                    }).ToList()
                );

            // =========================
            // VALIDATE ROW
            // =========================

            var totalRows = table.Rows.Count;
            for (int i = 0; i < totalRows; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var row = table.Rows[i];

                var soNumber = row[colSONumber]?.ToString()?.Trim();
                var bapstype = row[colBAPSType]?.ToString()?.Trim();
                var siroStr = row[colSiro]?.ToString()?.Trim();
                var soKey = NormalizeSONumber(soNumber);

                int? siro = null;

                if (!string.IsNullOrEmpty(siroStr))
                {
                    if (int.TryParse(siroStr, out var parsedSiro))
                        siro = parsedSiro;
                }


                string validationStatus = "Valid";
                string message = string.Empty;
                DateTime receiptDate = DateTime.MinValue;

                // =================
                // VALIDASI
                // =================
                if (string.IsNullOrEmpty(soNumber))
                {
                    validationStatus = "Invalid";
                    message = "InvoiceNo is required";
                }
                else if (!string.IsNullOrEmpty(siroStr) && siro == null)
                {
                    validationStatus = "Invalid";
                    message = "Siro must be numeric";
                }
                else if (!dbMap.TryGetValue(soKey, out var dbList))
                {
                    validationStatus = "Invalid";
                    message = "SONumber not found in vwReconcileInput";
                }
                else
                {
                    // === DEBUG: lihat perbandingan DB vs Excel ===
                    string NormalizeBAPS(string s)
                    {
                        return string.IsNullOrWhiteSpace(s)
                            ? string.Empty
                            : s.Trim().Replace("\u00A0", "").ToUpper();
                    };
                    var debugReasons = dbList.Select(x => new
                    {
                        // RAW (as is)
                        DbBAPS_Raw = x.BAPSType,
                        ExcelBAPS_Raw = bapstype,

                        // NORMALIZED (for matching logic)
                        DbBAPS_Norm = NormalizeBAPS(x.BAPSType),
                        ExcelBAPS_Norm = NormalizeBAPS(bapstype),

                        // Siro
                        DbSiro = x.Siro,
                        ExcelSiro = siro,

                        // Extra info: apakah match per field
                        IsBAPSMatch = NormalizeBAPS(x.BAPSType) == NormalizeBAPS(bapstype),
                        IsSiroMatch = x.Siro == siro
                    }).ToList();

                    var match = dbList.Any(x =>
                         NormalizeBAPS(x.BAPSType) == NormalizeBAPS(bapstype)
                      && x.Siro == siro
                    );

                    if (!match)
                    {
                        validationStatus = "Invalid";
                        message = "BAPSType atau Siro tidak sesuai dengan sistem";
                    }
                }




                result.Records.Add(new ReconcileInputValidationRow
                {
                    InvoiceNumber = soNumber ?? string.Empty,
                    ValidationStatus = validationStatus,
                    Message = message
                });

                var percentRow = READ_EXCEL + COLLECT_SONUMBER + DB_CHECK
                                 + ((i + 1) * ROW_VALIDATE / totalRows);

                var messageRow = $"Validating row {i + 1}/{totalRows}";
                progress?.Report((percentRow, messageRow, result.Records));
                await SaveProgressToRedis(redisDb, redisKey, percentRow, messageRow, result);
            }


            await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);
            return result;
        }

        private async Task SaveProgressToRedis(IDatabase db, string key, int percent, string message, ReconcileInputValidationResult result)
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
            await db.StringSetAsync(key, json, TimeSpan.FromHours(1));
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

        //public class ReconcileInputValidationRow
        //{
        //    public string InvoiceNumber { get; set; } = string.Empty;
        //    public string ReceiptDateFromCustomer { get; set; } = string.Empty;
        //    public string ValidationStatus { get; set; } = "Valid"; // "Valid" atau "Invalid"
        //    public string Message { get; set; } = string.Empty;

        //    public bool IsValid => ValidationStatus == "Valid";
        //}

        //public class ReconcileInputValidationResult
        //{
        //    public List<ReconcileInputValidationRow> Records { get; set; } = new();
        //    public int TotalRows => Records.Count;
        //    public int ValidRows => Records.Count(r => r.IsValid);
        //    public int InvalidRows => Records.Count(r => !r.IsValid);
        //}
      
    }
}
