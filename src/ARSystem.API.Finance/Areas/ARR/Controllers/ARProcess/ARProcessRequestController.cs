using ARSystem.API.Finance.Hubs;
using ARSystem.API.Finance.Middleware;
using ARSystem.API.Finance.Workers.Queues;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARProcess;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ARProcess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARProcess
{
    [Area("ARR")]
    [SubArea("ARProcess")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ARProcessRequestController : ControllerBase
    {
        private readonly IHubContext<ProgressHub> _hub;
        private readonly IApplicationContext _applicationContext;
        private readonly CurrentUser _user;
        private readonly IBulkyJobQueue _bulkyJobQueue;
        private readonly IARProcessRequestService _service;

        public ARProcessRequestController(
            IApplicationContext applicationContext,
            IHubContext<ProgressHub> hub,
            IBulkyJobQueue bulkyJobQueue,
            IARProcessRequestService aRProcessRequestService
            )
        {
            _user = applicationContext.User;
            _applicationContext = applicationContext;
            _bulkyJobQueue = bulkyJobQueue;
            _hub = hub;
            _service = aRProcessRequestService;
        }

        [HttpPost("UploadReceiptBulky")]
        public async Task<IActionResult> UploadReceiptBulky([FromForm] vmARProcessRequestReceipt post)
        {
            var contextData = new BackgroundRunContext
            {
                User = _user,
                CompanyGroupID = _applicationContext.CompanyGroupID,
                CompanyID = _applicationContext.CompanyID,
                CompanyGroupName = _applicationContext.CompanyGroupName
            };

            byte[]? documentBytes = null;
            string? originalFileName = null;

            if (post.DocumentReceipt != null)
            {
                using var ms = new MemoryStream();
                post.DocumentReceipt.CopyTo(ms);
                documentBytes = ms.ToArray();
                originalFileName = post.DocumentReceipt.FileName;
            }

            var userId = _user.UserId;
            var referenceId = Guid.NewGuid().ToString();

            _bulkyJobQueue.Enqueue(new BackgroundJobContext
            {
                JobName = "AR Process Upload Receipt Bulky",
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
                                    Title = "AR Process Upload Receipt Bulky",
                                    Percent = p.percent,
                                    Message = p.message
                                }, token);
                        });

                    await _service.UploadReceiptBulky(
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

        [HttpPost("SubmitPICA")]
        public async Task<IActionResult> SubmitPICA([FromBody] vmARProcessRequestPICA post)
        {
            var result = await _service.SubmitPICA(post);
            return Ok(result);
        }
    }
}
