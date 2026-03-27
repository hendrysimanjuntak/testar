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
using static ARSystem.Application.Services.Modules.FIN.ARR.ReceiptDateFromCustomer.ReceiptDateFromCustomerRequestService;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.ReconcileInput
{
    //public class ReconcileInputRequestService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IReconcileInputRequestService
    public class ReconcileInputRequestService : IReconcileInputRequestService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConnectionMultiplexer _redis;

        public ReconcileInputRequestService(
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
        //public async Task<trxBADownTime> Create(vmBADownTime data)
        //{
        //    var uow = _unitOfWorkFactory.Create();
        //    var requestData = pMappingRequest(data);
        //    try
        //    {
        //        await uow.BeginTransactionAsync();
        //        await serviceProvider.GetRequiredService<ItrxBADownTimeService>().AddAsync(uow, requestData); //Header
        //        await uow.SaveChangesAsync();

        //        requestData.RequestNumber = await pGenerateRequestNumber(requestData);
        //        var update = serviceProvider.GetRequiredService<ItrxBADownTimeService>().UpdateAsync(uow, requestData); //Update Header (Request Number)

        //        var listDocument = new List<trxARDocument>();
        //        if (data.Attachment != null)
        //        {
        //            //string basePath = FileHelper.GetBasePath();
        //            //string folderPath = Path.Combine(basePath + "\\ARD\\BADownTime");
        //            string folderPath = HostingHelper.GetFolderPathByEnvironment("ARD", "BADownTime"); // tambahkan / ARD
        //            var file = data.Attachment;

        //            string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);
        //            await FileHelper.SaveFileAsync(file, fullFilePath);
        //            string searchString = Path.DirectorySeparatorChar + "ARD" + Path.DirectorySeparatorChar;
        //            int areaIndex = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
        //            //Directory.CreateDirectory(folderPath);
        //            string relativePath = fullFilePath.Substring(areaIndex).Replace("\\", "/");
        //            if (!relativePath.StartsWith("/"))
        //                relativePath = "/" + relativePath;

        //            var document = new trxARDocument()
        //            {
        //                trxID = data.ID.ToString(),
        //                Modul = "BA DownTime",
        //                OriginalFileName = file.FileName,
        //                FileName = Path.GetFileName(fullFilePath),
        //                FilePath = relativePath
        //            };
        //            listDocument.Add(document);
        //        }

        //        await serviceProvider.GetRequiredService<ItrxARDocumentService>().AddBulkAsync(uow, listDocument).ConfigureAwait(false);
        //        var taskDetail = serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>().AddAsync(uow, pMappingDetail(requestData, data, listDocument));
        //        var taskLog = serviceProvider.GetRequiredService<IlogBADownTimeService>().AddAsync(uow, pMappingLog(requestData, data));

        //        var taskCollection = new List<Task> {update, taskDetail, taskLog };
        //        await Task.WhenAll(taskCollection);

        //        await uow.CommitAsync();

        //        return requestData;
        //    }
        //    catch (Exception ex) 
        //    {
        //        await uow.RollbackAsync();
        //        throw ex;
        //    }
        //}


        //public async Task<vmEditReconcileInput> Update(vmEditReconcileInput dataPut)
        //{
        //    if (dataPut == null)
        //        throw new ArgumentNullException(nameof(dataPut));

        //    using var uow = _unitOfWorkFactory.Create();
        //    await uow.BeginTransactionAsync().ConfigureAwait(false);

        //    try
        //    {
        //        var reconcileInvoiceInformation = await pUpdateInvoiceInformationEditGrid(uow, dataPut);
        //        var reconcileAmount = await pUpdateAmountEditGrid(uow, dataPut);
        //        var reconcileAdditional = await pUpdateAdditionalEditGrid(uow, dataPut);

        //        var invoiceInformationService = serviceProvider.GetRequiredService<ItrxReconcileInvoiceInformationService>();
        //        var amountService = serviceProvider.GetRequiredService<ItrxReconcileAmountService>();
        //        var additionalService = serviceProvider.GetRequiredService<ItrxReconcileAdditionalInformationService>();
        //        await invoiceInformationService.UpdateAsync(uow, reconcileInvoiceInformation).ConfigureAwait(false);
        //        await amountService.UpdateAsync(uow, reconcileAmount).ConfigureAwait(false);
        //        await additionalService.UpdateAsync(uow, reconcileAdditional).ConfigureAwait(false);

        //        await uow.CommitAsync().ConfigureAwait(false);
        //        return dataPut;
        //    }
        //    catch
        //    {
        //        await uow.RollbackAsync().ConfigureAwait(false);
        //        throw;
        //    }
        //}
        //public async Task<vmEditReconcileInput> Update(vmEditReconcileInput dataPut)
        //{
        //    if (dataPut == null)
        //        throw new ArgumentNullException(nameof(dataPut));

        //    using var uow = _unitOfWorkFactory.Create();
        //    await uow.BeginTransactionAsync().ConfigureAwait(false);

        //    try
        //    {
        //        var reconcileInvoiceInformation = await pUpdateInvoiceInformationEditGrid(uow, dataPut);
        //        var reconcileAmount = await pUpdateAmountEditGrid(uow, dataPut);
        //        var reconcileAdditional = await pUpdateAdditionalEditGrid(uow, dataPut);

        //        var invoiceInformationService = serviceProvider.GetRequiredService<ItrxReconcileInvoiceInformationService>();
        //        var amountService = serviceProvider.GetRequiredService<ItrxReconcileAmountService>();
        //        var additionalService = serviceProvider.GetRequiredService<ItrxReconcileAdditionalInformationService>();

        //        /* ===============================
        //         * INVOICE INFORMATION
        //         * =============================== */
        //        var existingInvoice = await invoiceInformationService.GetByPKAsync(uow, dataPut.trxReconcileID);
        //        if (existingInvoice != null)
        //        {
        //            reconcileInvoiceInformation.ID = existingInvoice.ID;
        //            await invoiceInformationService.UpdateAsync(uow, reconcileInvoiceInformation).ConfigureAwait(false);
        //        }
        //        else
        //        {
        //            await invoiceInformationService
        //                .AddAsync(uow, reconcileInvoiceInformation)
        //                .ConfigureAwait(false);
        //        }

        //        /* ===============================
        //         * AMOUNT
        //         * =============================== */
        //        var existingAmount =
        //            await amountService
        //                .GetByPKAsync(uow, dataPut.trxReconcileID);

        //        if (existingAmount != null)
        //        {
        //            reconcileAmount.ID = existingAmount.ID;
        //            await amountService
        //                .UpdateAsync(uow, reconcileAmount)
        //                .ConfigureAwait(false);
        //        }
        //        else
        //        {
        //            await amountService
        //                .AddAsync(uow, reconcileAmount)
        //                .ConfigureAwait(false);
        //        }

        //        /* ===============================
        //         * ADDITIONAL INFORMATION
        //         * =============================== */
        //        var existingAdditional =
        //            await additionalService
        //                .GetByPKAsync(uow, dataPut.trxReconcileID);

        //        if (existingAdditional != null)
        //        {
        //            reconcileAdditional.ID = existingAdditional.ID;
        //            await additionalService
        //                .UpdateAsync(uow, reconcileAdditional)
        //                .ConfigureAwait(false);
        //        }
        //        else
        //        {
        //            await additionalService
        //                .AddAsync(uow, reconcileAdditional)
        //                .ConfigureAwait(false);
        //        }

        //        await uow.CommitAsync().ConfigureAwait(false);
        //        return dataPut;
        //    }
        //    catch
        //    {
        //        await uow.RollbackAsync().ConfigureAwait(false);
        //        throw;
        //    }
        //}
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
        private async Task<trxReconcileInvoiceInformation>pUpdateInvoiceInformationEditGrid(IUnitOfWork uow,vmEditReconcileInput dataPut)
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
        public async Task<ReconcileInputValidationResult> Validate(
            byte[] fileBytes,
            string originalFileName,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message, List<ReconcileInputValidationRow> errors)> progress,
            CancellationToken cancellationToken,
            string referenceId)
        {
            const int READ_EXCEL = 5;
            const int COLLECT_INVOICE = 10;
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

            if (uowAR == null)
            {
                throw new InvalidOperationException(
                    "Failed to create UnitOfWork for TBIGSYSDB01_TBGARSystem. " +
                    "Please check connection string configuration and UnitOfWorkFactory implementation."
                );
            }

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

            const string colInvoice = "InvoiceNumber";
            const string colReceiptDate = "ReceiptDateFromCustomer";
            if (!table.Columns.Contains(colInvoice) || !table.Columns.Contains(colReceiptDate))
            {
                result.Records.Add(new ReconcileInputValidationRow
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
                result.Records.Add(new ReconcileInputValidationRow { Message = "InvoiceNumber column is empty" });
                await SaveProgressToRedis(redisDb, redisKey, 100, "Validation completed", result);
                return result;
            }

            // =========================
            // DB CHECK (BATCH)
            // =========================
            var existingInvoiceSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            const int batchSize = 500;
            var totalBatch = (int)Math.Ceiling(excelInvoices.Count / (double)batchSize);

            var trxInvoices = uowAR.Context.Set<trxInvoice>().AsNoTracking();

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

                result.Records.Add(new ReconcileInputValidationRow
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

        public class ReconcileInputValidationRow
        {
            public string InvoiceNumber { get; set; } = string.Empty;
            public string ReceiptDateFromCustomer { get; set; } = string.Empty;
            public string ValidationStatus { get; set; } = "Valid"; // "Valid" atau "Invalid"
            public string Message { get; set; } = string.Empty;

            public bool IsValid => ValidationStatus == "Valid";
        }

        public class ReconcileInputValidationResult
        {
            public List<ReconcileInputValidationRow> Records { get; set; } = new();
            public int TotalRows => Records.Count;
            public int ValidRows => Records.Count(r => r.IsValid);
            public int InvalidRows => Records.Count(r => !r.IsValid);
        }
        //private async Task<trxBADownTimeCompany> pMappingBAD(IUnitOfWork uow, vmBADownTime dataPut, List <trxARDocument> listDocument)
        //{
        //    var existingData = await serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>().GetByPKAsync(uow, dataPut.ID);
        //    existingData.MstCompanyID = dataPut.MstCompanyID;
        //    existingData.OperatorID = dataPut.OperatorID;
        //    existingData.PenaltyAmount = dataPut.PenaltyAmount;
        //    existingData.PenaltyPeriod = dataPut.PenaltyPeriod;
        //    existingData.Remarks = dataPut.Remarks;
        //    existingData.Attachment = listDocument.FirstOrDefault()?.FilePath;

        //    return existingData;
        //}

        //public async Task<vmApprovalBADT> Approval(vmApprovalBADT dataPut) 
        //{
        //    var trxARDocumentService = serviceProvider.GetRequiredService<ItrxARDocumentService>();
        //    var uow = _unitOfWorkFactory.Create();
        //    await uow.BeginTransactionAsync().ConfigureAwait(false);
        //    var headerService = serviceProvider.GetRequiredService<ItrxBADownTimeService>();
        //    var headerData = await pUpdateHeader(uow, dataPut);

        //    var masterService = serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>();
        //    var existingData = await pUpdateApproval(uow, dataPut);

        //    var invList = pMappingInvList(dataPut);
        //    await serviceProvider.GetRequiredService<ItrxInvBADTService>().AddBulkAsync(uow, invList).ConfigureAwait(false);

        //    var taskLog = serviceProvider.GetRequiredService<IlogBADownTimeService>().AddAsync(uow, pMappingLogApproval(dataPut));


        //    await headerService.UpdateAsync(uow, headerData).ConfigureAwait(false);
        //    await masterService.UpdateAsync(uow, existingData).ConfigureAwait(false);
        //    await uow.CommitAsync().ConfigureAwait(false);
        //    return dataPut;
        //}

        //private async Task<trxBADownTime> pUpdateHeader(IUnitOfWork uow, vmApprovalBADT? dataPut)
        //{
        //    if (dataPut == null) throw new ArgumentNullException(nameof(dataPut));
        //    var headerData = await serviceProvider.GetRequiredService<ItrxBADownTimeService>().GetByPKAsync(uow, dataPut.ID);
        //    headerData.StatusID = dataPut.StatusID;
        //    headerData.Remarks = dataPut.Remarks;
        //    if (dataPut.StatusID == 3)
        //    {
        //        headerData.ActivityOwner = "";
        //    } else
        //    {
        //        headerData.ActivityOwner = headerData.CreatedBy;
        //    }
        //    return headerData;
        //}

        //private async Task<trxBADownTimeCompany> pUpdateApproval(IUnitOfWork uow, vmApprovalBADT? dataPut)
        //{
        //    if (dataPut == null) throw new ArgumentNullException(nameof(dataPut));
        //    var listdata = await serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>().GetListAsync(uow, filter: f => f.TrxBADownTimeID == dataPut.ID);
        //    var existingData = listdata.FirstOrDefault();
        //    if (existingData == null)
        //        throw new Exception($"Data with TrxBADownTimeID = {dataPut.ID} not found");
        //    existingData.Remarks = dataPut.RemarksReq;

        //    return existingData;
        //}

        //private List<trxBADTInv> pMappingInvList(vmApprovalBADT data)
        //{
        //    if (data.InvNoList == null || !data.InvNoList.Any())
        //        return new List<trxBADTInv>();

        //    return data.InvNoList
        //        .Where(inv => !string.IsNullOrWhiteSpace(inv))
        //        .Select(inv => new trxBADTInv
        //        {
        //            trxBADownTimeID = data.ID,
        //            trxBADownTimeStatusID = data.StatusID,
        //            InvNo = inv
        //        }).ToList();
        //}

        //private async Task<string> pGenerateRequestNumber(trxBADownTime headerData)
        //{
        //    string num = headerData.ID.ToString().PadLeft(4, '0');
        //    //await serviceProvider.GetRequiredService<ItrxBADownTimeService>().GetByPKAsync(headerData.ID);
        //    return $"{pMonthRomawi(DateTime.Now.Month)}/{DateTime.Now.Year}/{num}";
        //}

        //private trxBADownTime pMappingRequest(vmBADownTime data)
        //{
        //    return new trxBADownTime()
        //    {
        //        RequestNumber = data.RequestNumber,
        //        StatusID = 2,
        //        Remarks = data.Remarks,
        //        //ActivityOwner = _user.Superior
        //        //ActivityOwner = "201403180182 201803020019"
        //        ActivityOwner = "201403180182 201803020019 201306200056 201008150115"
        //    };
        //}
        //private trxBADownTimeCompany pMappingDetail(trxBADownTime request, vmBADownTime data, List<trxARDocument> listDocument)
        //{
        //    return new trxBADownTimeCompany()
        //    {
        //        //TrxBADownTimeID = request.ID,
        //        TrxBADownTimeID = (int)request.ID,
        //        CompanyID = data.CompanyID,
        //        OperatorID = data.OperatorID,
        //        PenaltyAmount = data.PenaltyAmount,
        //        PenaltyPeriod = data.PenaltyPeriod,
        //        Remarks  = data.Remarks,
        //        Attachment = listDocument.FirstOrDefault()?.FilePath
        //    };
        //}

        //private logBADownTime pMappingLog(trxBADownTime request, vmBADownTime data)
        //{
        //    return new logBADownTime()
        //    {
        //        //TrxBADownTimeID = request.ID,
        //        TrxBADownTimeID = (int)request.ID,
        //        StatusID = 2,
        //        Activity = "Create",
        //        Remarks = data.Remarks
        //   };
        //}

        //private logBADownTime pMappingLogApproval(vmApprovalBADT data)
        //{
        //    string activity;
        //    if (data.StatusID == 2)
        //    {
        //        activity = "Submitted";
        //    }
        //    else if (data.StatusID == 3)
        //    {
        //        activity = "Received";
        //    }
        //    else
        //    {
        //        activity = "Rejected";
        //    }

        //    return new logBADownTime()
        //    {
        //        TrxBADownTimeID = data.ID,
        //        StatusID = data.StatusID,
        //        Activity = activity,
        //        Remarks = data.Remarks
        //    };
        //}

        //private logBADownTime pMappingLogApproval2(vmBADownTime data)
        //{
        //    //string activity;
        //    //if (data.StatusID == 2)
        //    //{
        //    //    activity = "Submitted";
        //    //}
        //    //else if (data.StatusID == 3)
        //    //{
        //    //    activity = "Received";
        //    //}
        //    //else
        //    //{
        //    //    activity = "Rejected";
        //    //}

        //    return new logBADownTime()
        //    {
        //        TrxBADownTimeID = data.ID,
        //        StatusID = data.StatusID,
        //        Activity = "Submitted",
        //        Remarks = data.Remarks
        //    };
        //}


        //private string pMonthRomawi(int month)
        //{
        //    string monthRowami = "";
        //    switch (month)
        //    {
        //        case 1:
        //            monthRowami = "I"; break;
        //        case 2:
        //            monthRowami = "II"; break;
        //        case 3:
        //            monthRowami = "III"; break;
        //        case 4:
        //            monthRowami = "IV"; break;
        //        case 5:
        //            monthRowami = "V"; break;
        //        case 6:
        //            monthRowami = "VI"; break;
        //        case 7:
        //            monthRowami = "VII"; break;
        //        case 8:
        //            monthRowami = "VIII"; break;
        //        case 9:
        //            monthRowami = "IX"; break;
        //        case 10:
        //            monthRowami = "X"; break;
        //        case 11:
        //            monthRowami = "XI"; break;
        //        case 12:
        //            monthRowami = "XII"; break;
        //    }
        //    return monthRowami;
        //}
    }
}
