using ARSystem.API.RevenueAssurance.Hubs;
using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.API.RevenueAssurance.Workers.Queues;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidationBulky;
using ARSystem.Application.Services;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BAPSValidation;
using ARSystem.Domain.Models.ViewModels.BAPSValidationBulky;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Text.Json;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.BAPSValidationBulky
{
    [Area("NewBAPS")]
    [SubArea("BAPSValidationBulky")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class BAPSValidationBulkyRequestController : ControllerBase
    {
        private readonly IBAPSValidationBulkyRequestService _service;
        private readonly IHubContext<ProgressHub> _hub;
        private readonly CurrentUser _user;
        private readonly IApplicationContext _applicationContext;
        private readonly IBulkyJobQueue _bulkyJobQueue;

        public BAPSValidationBulkyRequestController(
            IApplicationContext applicationContext,
            IBAPSValidationBulkyRequestService service,
            IHubContext<ProgressHub> hub,
            IBulkyJobQueue bulkyJobQueue)
        {
            _user = applicationContext.User;
            _applicationContext = applicationContext;
            _service = service;
            _hub = hub;
            _bulkyJobQueue = bulkyJobQueue;
        }

        [HttpPost("CreateBAPSBulky")]
        public IActionResult CreateBAPSBulky([FromForm] vmBAPSValidationBulkyRequest post)
        {
            post.SODatas =
                JsonSerializer.Deserialize<List<BulkySONumber>>(post.SODatasJson);

            post.Detail =
                JsonSerializer.Deserialize<BAPSDetail>(post.DetailJson);

            byte[]? documentBytes = null;
            string? originalFileName = null;

            if (post.DocumentBAPS != null)
            {
                using var ms = new MemoryStream();
                post.DocumentBAPS.CopyTo(ms);
                documentBytes = ms.ToArray();
                originalFileName = post.DocumentBAPS.FileName;
            }

            var contextData = new BackgroundRunContext
            {
                User = _user,
                CompanyGroupID = _applicationContext.CompanyGroupID,
                CompanyID = _applicationContext.CompanyID,
                CompanyGroupName = _applicationContext.CompanyGroupName
            };

            var userId = _user.UserId;
            var referenceId = Guid.NewGuid().ToString();

            _bulkyJobQueue.Enqueue(new BackgroundJobContext
            {
                JobName = "BAPS Validation Bulky",
                ReferenceId = referenceId,
                RunContext = contextData,

                Handler = async token =>
                {
                    var progress = new Progress<(int percent, string message)>(
                        async p =>
                        {
                            await _hub.Clients.Group($"user-{userId}")
                                .SendAsync("Notify", new
                                {
                                    UserId = userId,
                                    ProcessId = referenceId,
                                    Title = "BAPS Validation Bulky",
                                    Percent = p.percent,
                                    Message = p.message
                                }, token);
                        });

                    await _service.CreateBulky(
                        post,
                        contextData,
                        progress,
                        documentBytes,
                        originalFileName);
                }
            });

            return Ok(new
            {
                status = "processing started",
                referenceId
            });
        }

        [HttpPost("UpdateBAPSBulky")]
        public async Task<IActionResult> UpdateBAPS([FromForm] vmBAPSValidationBulkyRequest post)
        {
            post.Detail = JsonSerializer.Deserialize<BAPSDetail>(post.DetailJson);
            var result = await _service.Update(post);

            return Ok();
        }

        [HttpPost("TestSignalR")] //testing only
        public async Task<IActionResult> SubmitBAPSBulky([FromBody] TestRequest req)
        {
            if (req == null)
                return BadRequest("Request body is required.");

            var userId = _user.UserId;

            string processId = Guid.NewGuid().ToString();

            string processTitle = !string.IsNullOrEmpty(req.Test) ? req.Test : "Processing Bulk BAPS";

            int[] percentages = { 5, 15, 25, 40, 55, 70, 85, 95, 100 };
            string[] messages = {
                "Initializing...",
                "Validating data...",
                "Loading records...",
                "Processing records...",
                "Processing records...",
                "Applying business rules...",
                "Finalizing...",
                "Almost done...",
                "Done!"
            };

            for (int i = 0; i < percentages.Length; i++)
            {
                await _hub.Clients.Group($"user-{userId}").SendAsync("Notify", new
                {
                    UserId = userId,
                    ProcessId = processId,
                    Title = processTitle,
                    Percent = percentages[i],
                    Message = messages[i]
                });

                await Task.Delay(3000);
            }

            return Ok(new { message = "OK" });
        }


        public class TestRequest
        {
            public string Test { get; set; }
        }


    }
}