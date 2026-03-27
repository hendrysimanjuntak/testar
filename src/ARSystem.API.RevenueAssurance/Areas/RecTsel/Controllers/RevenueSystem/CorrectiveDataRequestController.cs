using Microsoft.AspNetCore.Mvc;
using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.API.RevenueAssurance.Workers.Queues;
using ARSystem.Domain.Models;
using Microsoft.AspNetCore.SignalR;
using ARSystem.Domain.Enums;
using ARSystem.Application.Interfaces;
using ARSystem.API.RevenueAssurance.Hubs;
using StackExchange.Redis;
using ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.ReconcileInput;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.RevenueSystem;
using System.Text.Json;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty;
using ARSystem.Domain.Models.ViewModels.DataCorrective;


namespace ARSystem.API.RevenueAssurance.Areas.RecTsel.Controllers.ReconcileInput
{
    [Area("RecTsel")]
    [SubArea("ReconcileInput")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class CorrectiveDataRequestController : ControllerBase
    {
        private readonly ICorrectiveDataRequestService _requestService;
        private readonly CurrentUser _user;
        private readonly IApplicationContext _applicationContext;
        private readonly IHubContext<ProgressHub> _hub;
        private readonly IBulkyJobQueue _bulkyJobQueue;
        private readonly IConnectionMultiplexer _redis;

        private readonly IPenaltyKeterlambatanRequestService _saveService;

        public CorrectiveDataRequestController(ICorrectiveDataRequestService requestService, IApplicationContext applicationContext,
             IBulkyJobQueue bulkyJobQueue, IHubContext<ProgressHub> hub, IConnectionMultiplexer redis, IPenaltyKeterlambatanRequestService saveService)
        {
            _requestService = requestService;
            _user = applicationContext.User;
            _applicationContext = applicationContext;
            _bulkyJobQueue = bulkyJobQueue;
            _hub = hub;
            _redis = redis;

            _saveService = saveService;

        }

        [HttpPost("Validate")]
        public async Task<IActionResult> Validate(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required");

            byte[] documentBytes;
            await using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                documentBytes = ms.ToArray();
            }

            using var workbook = new ClosedXML.Excel.XLWorkbook(new MemoryStream(documentBytes));
            var worksheet = workbook.Worksheet(1);
            var headerRow = worksheet.FirstRowUsed();
            var headers = headerRow.Cells().Select(c => c.GetString().Trim()).ToList();

            var requiredHeaders = new[]
            {
            "SONumber",
            "RemarkAdjustment",
            "AmountAdjustment",
            "GenerateType",
            "AdjustmentOthers",
            };

            // Normalisasi header dari Excel
            var headerSet = headers
                .Select(h => h?.Trim())
                .Where(h => !string.IsNullOrEmpty(h))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            // Cari header yang hilang
            var missingHeaders = requiredHeaders
                .Where(h => !headerSet.Contains(h))
                .ToList();

            if (missingHeaders.Any())
            {
                return BadRequest(new
                {
                    status = "invalidHeader",
                    message = "Excel header is not valid",
                    missingColumns = missingHeaders
                });
            }

            var dataRows = worksheet.RowsUsed().Skip(1);

            if (!dataRows.Any())
            {
                return Ok(new
                {
                    status = "emptyBody",
                    message = "Excel does not contain any data rows"
                });
            }

            var hasAnyData = dataRows.Any(r =>
                r.Cells().Any(c => !string.IsNullOrWhiteSpace(c.GetString()))
            );

            if (!hasAnyData)
            {
                return Ok(new
                {
                    status = "emptyBody",
                    message = "Excel body is empty"
                });
            }


            var contextData = new BackgroundRunContext
            {
                User = _user,
                CompanyGroupID = _applicationContext.CompanyGroupID,
                CompanyID = _applicationContext.CompanyID,
                CompanyGroupName = _applicationContext.CompanyGroupName
            };

            var referenceId = Guid.NewGuid().ToString();
            var userId = _user.UserId;

            await _hub.Clients.Group($"user-{userId}")
                .SendAsync("Notify", new
                {
                    UserId = userId,
                    ProcessId = referenceId,
                    Title = "Validate Upload Corrective Data",
                    Status = BackgroundJobStatus.Queued.ToString(),
                    Percent = 0,
                    Message = "Job queued, waiting for execution"
                });

            var accepted = _bulkyJobQueue.Enqueue(new BackgroundJobContext
            {
                JobName = "Validate Reconcile Input",
                ReferenceId = referenceId,
                RunContext = contextData,
                Handler = async token =>
                {
                    //Kirim status running Signal R
                    await _hub.Clients.Group($"user-{userId}")
                        .SendAsync("Notify", new
                        {
                            UserId = userId,
                            ProcessId = referenceId,
                            Title = "Validate Upload Corrective Data",
                            Status = BackgroundJobStatus.Running.ToString(),
                            Percent = 0,
                            Message = "Job started"
                        }, token);

                    try
                    {
                        //Kirim setiap proses ke SignalR
                        var progress = new Progress<(int percent, string message, List<CorrectiveDataRequestService.CorrectiveDataValidationRow> records)>(async p =>
                        {
                            await _hub.Clients.Group($"user-{userId}")
                                .SendAsync("Notify", new
                                {
                                    UserId = userId,
                                    ProcessId = referenceId,
                                    Title = "Validate Upload Corrective Data",
                                    Status = BackgroundJobStatus.Running.ToString(),
                                    Percent = p.percent,
                                    Message = p.message,
                                    Records = p.records.Select(r => new
                                    {
                                        r.SONumber,
                                        r.RemarkAdjustment,
                                        r.AmountAdjustment,
                                        r.GenerateType,
                                        r.AdjustmentOthers,
                                        r.ValidationStatus,
                                        r.Message
                                    }).ToList(),
                                    Summary = new
                                    {
                                        TotalRows = p.records.Count,
                                        ValidRows = p.records.Count(r => r.IsValid),
                                        InvalidRows = p.records.Count(r => !r.IsValid)
                                    }
                                }, token);
                        });

                        var validationResult = await _requestService.Validate( //Disini
                            documentBytes,
                            file.FileName,
                            contextData,
                            progress,
                            token,
                            referenceId);

                        await _hub.Clients.Group($"user-{userId}")
                            .SendAsync("Notify", new
                            {
                                UserId = userId,
                                ProcessId = referenceId,
                                Title = "Validate Reconcile Input",
                                Status = BackgroundJobStatus.Completed.ToString(),
                                Percent = 100,
                                Message = "Validation finished successfully",
                                Records = validationResult.Records.Select(r => new
                                {
                                    r.SONumber,
                                    r.SiteID,
                                    r.SiteName,
                                    r.RemarkAdjustment,
                                    r.GenerateType,
                                    r.AmountAdjustment,
                                    r.AdjustmentOthers,
                                    r.ValidationStatus,
                                    r.Message
                                }).ToList(),
                                Summary = new
                                {
                                    validationResult.TotalRows,
                                    validationResult.ValidRows,
                                    validationResult.InvalidRows
                                }
                            });
                    }
                    catch (OperationCanceledException)
                    {
                        await _hub.Clients.Group($"user-{userId}")
                            .SendAsync("Notify", new
                            {
                                UserId = userId,
                                ProcessId = referenceId,
                                Title = "Validate Reconcile Input",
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
                                Title = "Validate Reconcile Input",
                                Status = BackgroundJobStatus.Failed.ToString(),
                                Message = ex.Message
                            });
                    }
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
                //return NotFound("ReferenceId not found or expired");
                return NotFound(new
                {
                    message = "ReferenceId not found or expired",
                    code = "REFERENCE_EXPIRED"
                });


            return Ok(JsonSerializer.Deserialize<object>(value));
        }

        [HttpPost("SubmitValid")]
        public async Task<IActionResult> CreateAsync([FromBody] List<vmDataCorrective> dataPost)
        {
            if (dataPost == null || !dataPost.Any())
                return BadRequest(new { success = false, message = "No data received" });

            var contextData = new BackgroundRunContext
            {
                User = _user,
                CompanyGroupID = _applicationContext.CompanyGroupID,
                CompanyID = _applicationContext.CompanyID,
                CompanyGroupName = _applicationContext.CompanyGroupName
            };

            var result = await _requestService.CreateBulky(
                dataPost,
                contextData,
                null);

            return Ok(new
            {
                success = true,
                message = "DataCorrective saved successfully",
                data = result
            });
        }

    }
}
