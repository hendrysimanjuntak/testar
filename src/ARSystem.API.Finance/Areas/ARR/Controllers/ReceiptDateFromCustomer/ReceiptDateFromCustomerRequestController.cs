using ARSystem.API.Finance.Hubs;
using ARSystem.API.Finance.Middleware;
using ARSystem.API.Finance.Workers.Queues;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ReceiptDateFromCustomer;
using ARSystem.Application.Services.Modules.FIN.ARR.ReceiptDateFromCustomer;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ReceiptDateFromCustomer;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using StackExchange.Redis;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ReceiptDateFromCustomer
{
    [Area("ARR")]
    [SubArea("ReceiptDateFromCustomer")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ReceiptDateFromCustomerRequestController : ControllerBase
    {
        private readonly IReceiptDateFromCustomerRequestService _service;
        private readonly IApplicationContext _applicationContext;
        private readonly IHubContext<ProgressHub> _hub;
        private readonly IBulkyJobQueue _bulkyJobQueue;
        private readonly IConnectionMultiplexer _redis;
        private readonly CurrentUser _user;

        public ReceiptDateFromCustomerRequestController(
            IReceiptDateFromCustomerRequestService service,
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

            var documentBytes = await ReadFileBytes(file);

            var excelValidation = ValidateExcelFile(documentBytes, out var worksheet);
            if (!excelValidation.IsValid)
                return Ok(new { status = "invalidHeader", headerErrorMessage = excelValidation.ErrorMessage });

            var contextData = CreateBackgroundContext();
            var referenceId = Guid.NewGuid().ToString();

            await SendQueuedNotification(referenceId, "Validate Receipt from Customer");

            var accepted = _bulkyJobQueue.Enqueue(new BackgroundJobContext
            {
                JobName = "Validate Receipt from Customer",
                ReferenceId = referenceId,
                RunContext = contextData,
                Handler = async token =>
                {
                    await RunValidateJob(referenceId, documentBytes, contextData, token);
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
            var value = await db.StringGetAsync($"validateReceipt:{referenceId}");
            if (value.IsNullOrEmpty)
                return NotFound("ReferenceId not found or expired");

            return Ok(JsonSerializer.Deserialize<object>(value));
        }

        [HttpPost("Cancel")]
        public async Task<IActionResult> Cancel(string referenceId)
        {
            var canceled = _bulkyJobQueue.Cancel(referenceId);

            var redisDb = _redis.GetDatabase();
            await redisDb.KeyDeleteAsync($"validateReceipt:{referenceId}");

            return Ok(new
            {
                status = canceled ? "cancel requested" : "job not found",
                referenceId
            });
        }

        [HttpPost("{referenceId}/ack")]
        public async Task<IActionResult> Ack(string referenceId)
        {
            var redisDb = _redis.GetDatabase();
            await redisDb.KeyDeleteAsync($"validateReceipt:{referenceId}");
            return Ok();
        }
        #endregion

        [HttpPost("SubmitValid")]
        public async Task<IActionResult> SubmitValid([FromBody] SubmitValidReceiptDateRequest request)
        {
            var contextData = new BackgroundRunContext
            {
                User = _user,
                CompanyGroupID = _applicationContext.CompanyGroupID,
                CompanyID = _applicationContext.CompanyID,
                CompanyGroupName = _applicationContext.CompanyGroupName
            };

            var referenceId = Guid.NewGuid().ToString();
            var userId = _user.UserId;

            var accepted = _bulkyJobQueue.Enqueue(new BackgroundJobContext
            {
                JobName = "Submit Valid Receipt Date",
                ReferenceId = referenceId,
                RunContext = contextData,
                Handler = async token =>
                {
                    await _hub.Clients.Group($"user-{userId}")
                        .SendAsync("Notify", new
                        {
                            UserId = userId,
                            ProcessId = referenceId,
                            Title = "Submit Valid Receipt Date",
                            Status = BackgroundJobStatus.Running.ToString(),
                            Percent = 0,
                            Message = "Job started"
                        }, token);

                    try
                    {
                        var total = request.Invoices.Count;
                        var processed = 0;

                        var progress =
                            new Progress<(int percent, string message)>(async p =>
                            {
                                await _hub.Clients.Group($"user-{userId}")
                                    .SendAsync("Notify", new
                                    {
                                        UserId = userId,
                                        ProcessId = referenceId,
                                        Title = "Submit Valid Receipt Date",
                                        Status = BackgroundJobStatus.Running.ToString(),
                                        Percent = p.percent,
                                        Message = p.message
                                    }, token);
                            });

                        await _service.SubmitValid(
                            request,
                            contextData,
                            progress,
                            token,
                            referenceId);

                        await _hub.Clients.Group($"user-{userId}")
                            .SendAsync("Notify", new
                            {
                                UserId = userId,
                                ProcessId = referenceId,
                                Title = "Submit Valid Receipt Date",
                                Status = BackgroundJobStatus.Completed.ToString(),
                                Percent = 100,
                                Message = "Submit valid receipt date finished"
                            });
                    }
                    catch (OperationCanceledException)
                    {
                        await _hub.Clients.Group($"user-{userId}")
                            .SendAsync("Notify", new
                            {
                                UserId = userId,
                                ProcessId = referenceId,
                                Title = "Submit Valid Receipt Date",
                                Status = BackgroundJobStatus.Canceled.ToString(),
                                Message = "Process canceled by user"
                            });
                    }
                    catch (Exception ex)
                    {
                        await _hub.Clients.Group($"user-{userId}")
                            .SendAsync("Notify", new
                            {
                                UserId = userId,
                                ProcessId = referenceId,
                                Title = "Submit Valid Receipt Date",
                                Status = BackgroundJobStatus.Failed.ToString(),
                                Message = ex.Message
                            });
                    }
                }
            });

            if (!accepted)
                return BadRequest("Queue limit reached");

            return Ok(new
            {
                status = "queued",
                referenceId
            });
        }


        #region Utility
        private async Task<byte[]> ReadFileBytes(IFormFile file)
        {
            await using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            return ms.ToArray();
        }

        private (bool IsValid, string ErrorMessage) ValidateExcelFile(byte[] bytes, out ClosedXML.Excel.IXLWorksheet worksheet)
        {
            using var workbook = new ClosedXML.Excel.XLWorkbook(new MemoryStream(bytes));
            worksheet = workbook.Worksheet(1);
            var headers = worksheet.FirstRowUsed().Cells().Select(c => c.GetString().Trim()).ToList();

            if (!headers.Contains("InvoiceNumber") || !headers.Contains("ReceiptDateFromCustomer"))
                return (false, "Excel header is not valid. Required columns: InvoiceNumber, ReceiptDateFromCustomer");

            var dataRows = worksheet.RowsUsed().Skip(1);
            if (!dataRows.Any() || !dataRows.Any(r => r.Cells().Any(c => !string.IsNullOrWhiteSpace(c.GetString()))))
                return (false, "Excel body is empty");

            return (true, null);
        }

        private BackgroundRunContext CreateBackgroundContext() =>
            new()
            {
                User = _user,
                CompanyGroupID = _applicationContext.CompanyGroupID,
                CompanyID = _applicationContext.CompanyID,
                CompanyGroupName = _applicationContext.CompanyGroupName
            };

        private async Task SendQueuedNotification(string referenceId, string title) =>
            await SafeHubNotify(
                    userId: _user.UserId,
                    referenceId: referenceId,
                    status: BackgroundJobStatus.Queued.ToString(),
                    percent: 0,
                    message: "Job queued, waiting for execution",
                    title: "Validate Receipt from Customer"
                );

        private async Task RunValidateJob(string referenceId, byte[] documentBytes, BackgroundRunContext context, CancellationToken token)
        {
            await SafeHubNotify(_user.UserId, referenceId, BackgroundJobStatus.Running.ToString(), 0, "Job started");

            try
            {
                var progress = new Progress<(int percent, string message, List<ReceiptDateFromCustomerRequestService.ReceiptValidationRow> records)>(p =>
                {
                    _ = SafeHubNotify(_user.UserId, referenceId, "Running", p.percent, p.message, p.records);
                });

                var result = await _service.Validate(documentBytes, context, progress, token, referenceId);

                await SafeHubNotify(_user.UserId, referenceId, BackgroundJobStatus.Completed.ToString(), 100, "Validation finished successfully", result.Records);

                await DeleteRedisKeyAsync(referenceId);
            }
            catch (OperationCanceledException)
            {
                await SafeHubNotify(_user.UserId, referenceId, BackgroundJobStatus.Canceled.ToString(), message: "Process canceled by user");
            }
            catch (Exception ex)
            {
                await SafeHubNotify(_user.UserId, referenceId, BackgroundJobStatus.Failed.ToString(), message: ex.Message);
            }
        }
        private async Task SafeHubNotify(string userId, string referenceId, string status, int? percent = null, string message = null,
            List<ReceiptDateFromCustomerRequestService.ReceiptValidationRow> records = null, string title = "Validate Receipt from Customer")
        {
            try
            {
                var summary = records == null ? null : new
                {
                    TotalRows = records.Count,
                    ValidRows = records.Count(r => r.IsValid),
                    InvalidRows = records.Count(r => !r.IsValid)
                };

                await _hub.Clients.Group($"user-{userId}")
                    .SendAsync("Notify", new
                    {
                        UserId = userId,
                        ProcessId = referenceId,
                        Title = title,
                        Status = status,
                        Percent = percent,
                        Message = message,
                        Records = records?.Select(r => new
                        {
                            r.InvoiceNumber,
                            r.ReceiptDateFromCustomer,
                            r.ValidationStatus,
                            r.Message
                        }).ToList(),
                        Summary = summary
                    });
                var redisDb = _redis.GetDatabase();
                var redisValue = JsonSerializer.Serialize(new { status, percent, message, summary });
                await redisDb.StringSetAsync($"validateReceipt:{referenceId}", redisValue, TimeSpan.FromMinutes(30));
            }
            catch
            {

            }
        }

        private async Task DeleteRedisKeyAsync(string referenceId)
        {
            var redisDb = _redis.GetDatabase();
            await redisDb.KeyDeleteAsync($"validateReceipt:{referenceId}");
        }

        //debug only
        [HttpPost("Debug/Start")]
        public async Task<IActionResult> DebugStart()
        {
            var referenceId = Guid.NewGuid().ToString();
            var userId = _user.UserId;

            var contextData = new BackgroundRunContext
            {
                User = _user,
                CompanyGroupID = _applicationContext.CompanyGroupID,
                CompanyID = _applicationContext.CompanyID,
                CompanyGroupName = _applicationContext.CompanyGroupName
            };

            // 🔔 QUEUED NOTIFICATION (langsung)
            await _hub.Clients.Group($"user-{userId}")
                .SendAsync("Notify", new
                {
                    UserId = userId,
                    ProcessId = referenceId,
                    Title = "DEBUG Long Running Job",
                    Status = BackgroundJobStatus.Queued.ToString(),
                    Percent = 0,
                    Message = "Job queued, waiting for execution"
                });

            var accepted = _bulkyJobQueue.Enqueue(new BackgroundJobContext
            {
                JobName = "DEBUG Long Running Job",
                ReferenceId = referenceId,
                RunContext = contextData,

                Handler = async token =>
                {
                    // 🚀 JOB STARTED
                    await _hub.Clients.Group($"user-{userId}")
                        .SendAsync("Notify", new
                        {
                            UserId = userId,
                            ProcessId = referenceId,
                            Title = "DEBUG Long Running Job",
                            Status = BackgroundJobStatus.Running.ToString(),
                            Percent = 0,
                            Message = "Job started"
                        }, token);

                    try
                    {
                        for (int i = 1; i <= 30; i++)
                        {
                            token.ThrowIfCancellationRequested();
                            await Task.Delay(1000, token);

                            await _hub.Clients.Group($"user-{userId}")
                                .SendAsync("Notify", new
                                {
                                    UserId = userId,
                                    ProcessId = referenceId,
                                    Title = "DEBUG Long Running Job",
                                    Status = BackgroundJobStatus.Running.ToString(),
                                    Percent = i * 100 / 30,
                                    Message = $"Running step {i}/30"
                                }, token);
                        }

                        await _hub.Clients.Group($"user-{userId}")
                            .SendAsync("Notify", new
                            {
                                UserId = userId,
                                ProcessId = referenceId,
                                Title = "DEBUG Long Running Job",
                                Status = BackgroundJobStatus.Completed.ToString(),
                                Percent = 100,
                                Message = "Job finished successfully"
                            });
                    }
                    catch (OperationCanceledException)
                    {
                        await _hub.Clients.Group($"user-{userId}")
                            .SendAsync("Notify", new
                            {
                                UserId = userId,
                                ProcessId = referenceId,
                                Title = "DEBUG Long Running Job",
                                Status = BackgroundJobStatus.Canceled.ToString(),
                                Message = "Job canceled"
                            });
                    }
                    catch (Exception ex)
                    {
                        await _hub.Clients.Group($"user-{userId}")
                            .SendAsync("Notify", new
                            {
                                UserId = userId,
                                ProcessId = referenceId,
                                Title = "DEBUG Long Running Job",
                                Status = BackgroundJobStatus.Failed.ToString(),
                                Message = ex.Message
                            });
                    }
                }
            });

            if (!accepted)
                return BadRequest("Queue limit reached");

            return Ok(new
            {
                status = "queued",
                referenceId
            });
        }
        #endregion
    }
}
