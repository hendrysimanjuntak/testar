using ARSystem.API.Finance.Hubs;
using ARSystem.API.Finance.Middleware;
using ARSystem.API.Finance.Workers.Queues;
using ARSystem.Application.DTOs.FIN.ARPayment;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment;
using ARSystem.Application.Services.Modules.FIN.ARR.ARPayment;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using StackExchange.Redis;
using System.Text.Json;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARPayment
{
    [Area("ARR")]
    [SubArea("ARPayment")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ValidationBulkyController : ControllerBase
    {
        private readonly IARPaymentValidationBulkyService _service;
        private readonly IApplicationContext _applicationContext;
        private readonly IHubContext<ProgressHub> _hub;
        private readonly IBulkyJobQueue _bulkyJobQueue;
        private readonly IConnectionMultiplexer _redis;
        private readonly CurrentUser _user;

        public ValidationBulkyController(
            IARPaymentValidationBulkyService service,
            IApplicationContext applicationContext,
            IBulkyJobQueue bulkyJobQueue,
            IHubContext<ProgressHub> hub,
            IConnectionMultiplexer redis)
        {
            _service = service;
            _applicationContext = applicationContext;
            _bulkyJobQueue = bulkyJobQueue;
            _hub = hub;
            _user = applicationContext.User;
            _redis = redis;
        }

        #region Validate Excel
        [HttpPost("Validate")]
        public async Task<IActionResult> Validate(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required");

            var fileBytes = await ReadFileBytes(file);

            var excelValidation = ValidateExcelFile(fileBytes, out var worksheet);
            if (!excelValidation.IsValid)
                return Ok(new { status = "invalidHeader", headerErrorMessage = excelValidation.ErrorMessage });

            var contextData = CreateBackgroundContext();
            var referenceId = Guid.NewGuid().ToString();
            var userId = _user.UserId;

            await SendQueuedNotification(referenceId, "Validate Input Payment Bulky");

            var accepted = _bulkyJobQueue.Enqueue(new BackgroundJobContext
            {
                JobName = "Validate Input Payment Bulky",
                ReferenceId = referenceId,
                RunContext = contextData,
                Handler = async token =>
                {
                    await RunValidateJob(referenceId, fileBytes, contextData, token);
                }
            });

            if (!accepted)
                return BadRequest("Queue limit reached");

            return Ok(new { status = "queued", referenceId });
        }

        [HttpGet("Progress/{referenceId}")]
        public async Task<IActionResult> GetProgress(string referenceId)
       {
            var db = _redis.GetDatabase();
            var value = await db.StringGetAsync($"ARPayment:ValidationBulky:{referenceId}");
            if (value.IsNullOrEmpty)
                return NotFound("ReferenceId not found or expired");

            return Ok(JsonSerializer.Deserialize<object>(value));
        }

        [HttpPost("Cancel/{referenceId}")]
        public async Task<IActionResult> Cancel(string referenceId)
        {
            _bulkyJobQueue.Cancel(referenceId);
            await DeleteRedisKeyAsync(referenceId);
            return Ok(new { status = "cancel requested", referenceId });
        }

        [HttpPost("Ack/{referenceId}")]
        public async Task<IActionResult> Ack(string referenceId)
        {
            await DeleteRedisKeyAsync(referenceId);
            return Ok();
        }
        #endregion

        #region Utilities
        private async Task<byte[]> ReadFileBytes(IFormFile file)
        {
            await using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            return ms.ToArray();
        }

        private (bool IsValid, string ErrorMessage) ValidateExcelFile(
            byte[] bytes,
            out IXLWorksheet worksheet)
        {
            worksheet = null!;
            try
            {
                using var workbook = new XLWorkbook(new MemoryStream(bytes));
                worksheet = workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                    return (false, "Worksheet not found");

                // =============================
                // HEADER VALIDATION
                // =============================
                var headerRow = worksheet.FirstRowUsed();
                if (headerRow == null)
                    return (false, "Excel header not found");

                var headers = headerRow
                    .Cells()
                    .Select(c => c.GetString().Trim())
                    .Where(h => !string.IsNullOrEmpty(h))
                    .ToList();

                var requiredHeaders = new List<string>
                {
                    "Invoice Number",
                    "Document Payment",
                    "Company Code",
                    "Bank Account Number",
                    "Paid Date",
                    "Paid Amount",
                    "Rounding",
                    "WAPU",
                    "RTGS",
                    "Penalty",
                    "PPN is Expired",
                    "PPH Type (%)"
                };

                var missingHeaders = requiredHeaders
                    .Where(rh => !headers.Any(h =>
                        string.Equals(h, rh, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (missingHeaders.Any())
                {
                    return (
                        false,
                        $"Excel header invalid. Missing: {string.Join(", ", missingHeaders)}"
                    );
                }

                // =============================
                // DATA ROW VALIDATION (ROW 2+)
                // =============================
                var dataRows = worksheet
                    .RowsUsed()
                    .Skip(1) // skip header row
                    .Where(r => r.Cells().Any(c => !c.IsEmpty()));

                if (!dataRows.Any())
                {
                    return (
                        false,
                        "Data upload is empty. Please upload a file that contains data"
                    );
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"Invalid Excel file: {ex.Message}");
            }
        }

        private BackgroundRunContext CreateBackgroundContext() => new()
        {
            User = _user,
            CompanyGroupID = _applicationContext.CompanyGroupID,
            CompanyID = _applicationContext.CompanyID,
            CompanyGroupName = _applicationContext.CompanyGroupName
        };

        private async Task SendQueuedNotification(string referenceId, string title) =>
            await SendProgressNotification(
                userId: _user.UserId,
                referenceId: referenceId,
                status: BackgroundJobStatus.Queued.ToString(),
                percent: 0,
                message: "Job queued, waiting for execution",
                title: title
            );

        private async Task RunValidateJob(string referenceId, byte[] fileBytes, BackgroundRunContext context, CancellationToken token)
        {
            var redisDb = _redis.GetDatabase();
            await redisDb.StringSetAsync(
                $"ARPayment:ValidationBulky:{referenceId}",
                JsonSerializer.Serialize(new { status = "Running", percent = 0, message = "Job started" }),
                TimeSpan.FromMinutes(30)
            );

            await SendProgressNotification(_user.UserId, referenceId, BackgroundJobStatus.Running.ToString(), 0, "Job started");

            try
            {
                DateTime lastCheckpoint = DateTime.UtcNow;

                var progress = new Progress<RealtimeProgressDto>(async p =>
                {
                    await SendProgressNotification(
                        _user.UserId,
                        referenceId,
                        BackgroundJobStatus.Running.ToString(),
                        p.Percent,
                        p.Message
                    );

                    if ((DateTime.UtcNow - lastCheckpoint).TotalSeconds >= 2)
                    {
                        await SaveCheckpoint(referenceId, p.Percent, p.Message);
                        lastCheckpoint = DateTime.UtcNow;
                    }
                });

                var result = await _service.Validate(fileBytes, context, progress, token, referenceId);

                await SendFinalNotification(_user.UserId, referenceId, result.Records);

                await DeleteRedisKeyAsync(referenceId);
            }
            catch (OperationCanceledException)
            {
                await SendProgressNotification(_user.UserId, referenceId, BackgroundJobStatus.Canceled.ToString(), message: "Process canceled by user");
                //await SaveCheckpoint(referenceId, 0, "Canceled", BackgroundJobStatus.Canceled.ToString());
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null
                    ? ex.InnerException.Message
                    : ex.Message;

                await SendProgressNotification(
                    _user.UserId,
                    referenceId,
                    BackgroundJobStatus.Failed.ToString(),
                    message: errorMessage
                );
            }
        }


        /// <summary>
        /// ✅ Kirim progress update via SignalR (real-time)
        /// </summary>
        private async Task SendProgressNotification(
            string userId,
            string referenceId,
            string status,
            int? percent = null,
            string message = null,
            string title = "Validate Input Payment Bulky")
        {
            try
            {
                await _hub.Clients.Group($"user-{userId}")
                    .SendAsync("Notify", new
                    {
                        UserId = userId,
                        ProcessId = referenceId,
                        Title = title,
                        Status = status,
                        Percent = percent,
                        Message = message
                    });
            }
            catch
            {
                // ignore
            }
        }

        /// <summary>
        /// ✅ Save checkpoint ke Redis (HANYA untuk fallback/recovery)
        /// </summary>
        private async Task SaveCheckpoint(
            string referenceId,
            int percent,
            string message,
            string status = "Running")
        {
            try
            {
                var redisDb = _redis.GetDatabase();
                var exists = await redisDb.KeyExistsAsync($"ARPayment:ValidationBulky:{referenceId}");
                if (!exists) return;

                var checkpoint = new
                {
                    status,
                    percent,
                    message,
                    lastUpdate = DateTime.UtcNow
                };

                await redisDb.StringSetAsync(
                    $"ARPayment:ValidationBulky:{referenceId}",
                    JsonSerializer.Serialize(checkpoint, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    }),
                    TimeSpan.FromMinutes(30)
                );
            }
            catch
            {
                // ignore
            }
        }

        /// <summary>
        /// ✅ Kirim hasil FINAL dengan semua records (1x di akhir)
        /// </summary>
        private async Task SendFinalNotification(
            string userId,
            string referenceId,
            List<ARPaymentValidationRowDto> records)
        {
            try
            {
                var summary = new
                {
                    TotalRows = records.Count,
                    ValidRows = records.Count(r => r.ValidationStatus == "Valid"),
                    InvalidRows = records.Count(r => r.ValidationStatus != "Valid")
                };

                await _hub.Clients.Group($"user-{userId}")
                    .SendAsync("Notify", new
                    {
                        UserId = userId,
                        ProcessId = referenceId,
                        Title = "Validate Input Payment Bulky",
                        Status = BackgroundJobStatus.Completed.ToString(),
                        Percent = 100,
                        Message = "Validation completed",
                        Summary = summary,
                        Records = records.Select(r => new
                        {
                            r.InvoiceID,
                            r.InvoiceNumber,
                            r.DocumentPayment,
                            r.CompanyCode,
                            r.BankAccountNumber,
                            r.PaidDate,
                            r.PaidAmount,
                            r.Rounding,
                            r.WAPU,
                            r.RTGS,
                            r.Penalty,
                            r.IsPPNExpired,
                            r.PPNExpiredAmount,
                            r.PPHType,
                            r.PPHAmount,
                            r.TotalPaid,
                            r.Balance,
                            r.PaidStatus,
                            r.DPPAmount,
                            r.SubTotal,
                            r.ValidationStatus,
                            r.Message
                        }).ToList()
                    });

                var redisDb = _redis.GetDatabase();
                var finalResult = new
                {
                    status = BackgroundJobStatus.Completed.ToString(),
                    percent = 100,
                    message = "Validation completed",
                    summary,
                    records,
                    completedAt = DateTime.UtcNow
                };

                await redisDb.StringSetAsync(
                    $"ARPayment:ValidationBulky:{referenceId}",
                    JsonSerializer.Serialize(finalResult, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    }),
                    TimeSpan.FromHours(1)  
                );
            }
            catch
            {
                // ignore
            }
        }

        private async Task DeleteRedisKeyAsync(string referenceId)
        {
            var redisDb = _redis.GetDatabase();
            await redisDb.KeyDeleteAsync($"ARPayment:ValidationBulky:{referenceId}");
        }
        #endregion
    }
}