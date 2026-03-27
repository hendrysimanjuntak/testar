using ARSystem.API.Finance.Hubs;
using ARSystem.API.Finance.Middleware;
using ARSystem.API.Finance.Workers.Queues;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ARPayment;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARPayment
{
    [Area("ARR")]
    [SubArea("ARPayment")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ARPaymentRequestController : ControllerBase
    {
        private readonly IARPaymentRequestSingleService _singleService;
        private readonly IARPaymentRequestBulkyService _bulkyService;
        private readonly IApplicationContext _applicationContext;
        private readonly IHubContext<ProgressHub> _hub;
        private readonly IBulkyJobQueue _bulkyJobQueue;
        private readonly CurrentUser _user;

        public ARPaymentRequestController(
            IARPaymentRequestSingleService singleService,
            IARPaymentRequestBulkyService bulkyService,
            IApplicationContext applicationContext,
            IHubContext<ProgressHub> hub,
            IBulkyJobQueue bulkyJobQueue)
        {
            _singleService = singleService;
            _bulkyService = bulkyService;
            _applicationContext = applicationContext;
            _hub = hub;
            _bulkyJobQueue = bulkyJobQueue;
            _user = applicationContext.User;
        }

        [HttpPost("SubmitSingle")]
        public async Task<IActionResult> SubmitSingle([FromBody] vmARPaymentRequestSingle post)
        {
            var result = await _singleService.SubmitSingle(post);
            return Ok(result);
        }

        [HttpPost("SubmitBulky")]
        public async Task<IActionResult> SubmitBulky([FromBody] vmARPaymentRequestBulky post)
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

            _bulkyJobQueue.Enqueue(new BackgroundJobContext
            {
                JobName = "AR Payment Submit Bulky",
                ReferenceId = referenceId,
                RunContext = contextData,

                Handler = async token =>
                {
                    var progress = new Progress<(int percent, string message)>(p =>
                    {
                        _ = _hub.Clients.Group($"user-{userId}")
                            .SendAsync("Notify", new
                            {
                                UserId = userId,
                                ProcessId = referenceId,
                                Title = "CN Invoice Bulky",
                                Percent = p.percent,
                                Message = p.message
                            }, token);
                    });

                    await _bulkyService.SubmitBulky(
                        post, progress,
                        contextData
                    );
                }
            });

            return Ok(new
            {
                status = "processing started",
                referenceId
            });
        }
    }
}