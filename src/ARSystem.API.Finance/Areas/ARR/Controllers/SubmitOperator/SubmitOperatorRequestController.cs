using ARSystem.API.Finance.Hubs;
using ARSystem.API.Finance.Middleware;
using ARSystem.API.Finance.Workers.Queues;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using ARSystem.Application.Services.Modules.FIN.ARD.ChecklistInvoice;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.SubmitOperator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.SubmitOperator
{
    [Area("ARR")]
    [SubArea("SubmitOperator")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class SubmitOperatorRequestController : ControllerBase
    {
        private readonly IHubContext<ProgressHub> _hub;
        private readonly IApplicationContext _applicationContext;
        private readonly CurrentUser _user;
        private readonly IBulkyJobQueue _bulkyJobQueue;
        private readonly ISubmitOperatorRequestService _service;

        public SubmitOperatorRequestController(
            IApplicationContext applicationContext,
            IHubContext<ProgressHub> hub,
            IBulkyJobQueue bulkyJobQueue,
            ISubmitOperatorRequestService submitOperatorRequestService
            )
        {
            _user = applicationContext.User;
            _applicationContext = applicationContext;
            _bulkyJobQueue = bulkyJobQueue;
            _hub = hub;
            _service = submitOperatorRequestService;
        }

        [HttpPost("SubmitInvoiceBulky")]
        public async Task<IActionResult> SubmitInvoiceBulky([FromBody] vmSubmitOperatorRequest post)
        {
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
                JobName = "Submit Operator Bulky",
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
                                Title = "Submit Operator Bulky",
                                Percent = p.percent,
                                Message = p.message
                            }, token);
                    });

                    await _service.SubmitInvoiceBulky(
                        post,
                        contextData,
                        progress);
                }
            });

            return Ok(new
            {
                status = "processing started",
                referenceId
            });
        }

        [HttpPost("SubmitSingle")]
        public async Task<IActionResult> SubmitInvoice([FromBody] vmSubmitOperatorRequestSingle post)
        {
            var result = await _service.SubmitSingle(post);
            return Ok(result);
        }
    }
}
