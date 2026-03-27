using Microsoft.AspNetCore.Mvc;
using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.ReconcileInput;
using ARSystem.Domain.Models.ViewModels.ReconcileInput;
using ARSystem.API.RevenueAssurance.Workers.Queues;
using ARSystem.Domain.Models;
using Microsoft.AspNetCore.SignalR;
using ARSystem.Application.Services.Modules.FIN.ARR.ReceiptDateFromCustomer;
using ARSystem.Domain.Enums;
using ARSystem.Application.Interfaces;
using ARSystem.API.RevenueAssurance.Hubs;
using StackExchange.Redis;
using ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.ReconcileInput;


namespace ARSystem.API.RevenueAssurance.Areas.RecTsel.Controllers.ReconcileInput
{
    [Area("RecTsel")]
    [SubArea("ReconcileInput")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class ReconcileInputRequestController : ControllerBase
    {
        private readonly IReconcileInputRequestService _requestService;
        private readonly CurrentUser _user;
        private readonly IApplicationContext _applicationContext;
        private readonly IHubContext<ProgressHub> _hub;
        private readonly IBulkyJobQueue _bulkyJobQueue;
        private readonly IConnectionMultiplexer _redis;


        public ReconcileInputRequestController(IReconcileInputRequestService requestService, IApplicationContext applicationContext,
             IBulkyJobQueue bulkyJobQueue,IHubContext<ProgressHub> hub,IConnectionMultiplexer redis)
        {
            _requestService = requestService;
            _user = applicationContext.User;
            _applicationContext = applicationContext;
            _bulkyJobQueue = bulkyJobQueue;
            _hub = hub;
            _redis = redis;
        }

        //[HttpPost("Create")]
        ////public async Task<IActionResult> CreateAsync([FromBody] vmBADownTime dataPost)
        //    public async Task<IActionResult> CreateAsync([FromForm] vmBADownTime dataPost)
        //{
        //    var result = await _requestService.Create(dataPost);
        //    //return Ok(result).WithMessage(HttpContext, "Data has been created");
        //    return Ok(result).WithMessage(HttpContext, $"Data has been saved with request number : {result.RequestNumber}");
        //}

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] vmEditReconcileInput dataPost)
        {
            var result = await _requestService.Update(dataPost);
            return Ok(result).WithMessage(HttpContext, "Data has been updated");
        }

        
        [HttpPut("UpdateBulkyAmount")]
        public async Task<IActionResult> UpdateBulky([FromBody] vmEditReconcileInput dataPost)
        {
            var result = await _requestService.UpdateAmountBulky(dataPost);
            return Ok(result).WithMessage(HttpContext, "Data has been updated");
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
            "BAPSType",
            "Siro",
            "Term",
            "DocumentNumber",
            "StartInvoiceDate",
            "EndInvoiceDate",
            "StartLeaseDate",
            "EndtLeaseDate",
            "BaseLeasePrice",
            "ServicePrice",
            "InflationAmount",
            "AdditionalAmount",
            "DeductionAmount",
            "PenaltyAmount",
            "TotalAmount",
            "CompanyInvoice",
            "SiteIDCustomer",
            "SiteNameCustomer"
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
                    Title = "Validate Reconcile Input",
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
                            Title = "Validate Reconcile Input",
                            Status = BackgroundJobStatus.Running.ToString(),
                            Percent = 0,
                            Message = "Job started"
                        }, token);

                    try
                    {
                        //Kirim setiap proses ke SignalR
                        var progress = new Progress<(int percent, string message, List<ReconcileInputRequestService.ReconcileInputValidationRow> records)>(async p =>
                        {
                            await _hub.Clients.Group($"user-{userId}")
                                .SendAsync("Notify", new
                                {
                                    UserId = userId,
                                    ProcessId = referenceId,
                                    Title = "Validate Reconcile Input",
                                    Status = BackgroundJobStatus.Running.ToString(),
                                    Percent = p.percent,
                                    Message = p.message,
                                    Records = p.records.Select(r => new
                                    {
                                        r.InvoiceNumber,
                                        r.ReceiptDateFromCustomer,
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
                                    r.InvoiceNumber,
                                    r.ReceiptDateFromCustomer,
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

        //[HttpPut("Approval")]
        //public async Task<IActionResult> UpdateAsync2(vmApprovalBADT dataPost)
        //{
        //    var result = await _requestService.Approval(dataPost);
        //    return Ok(result).WithMessage(HttpContext, "Data has been updated");
        //}
    }

}
