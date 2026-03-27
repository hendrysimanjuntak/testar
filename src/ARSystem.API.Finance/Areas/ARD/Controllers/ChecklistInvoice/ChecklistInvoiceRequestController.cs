using ARSystem.API.Finance.Hubs;
using ARSystem.API.Finance.Middleware;
using ARSystem.API.Finance.Workers.Queues;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ChecklistInvoice;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.ChecklistInvoice
{
    [Area("ARD")]
    [SubArea("ChecklistInvoice")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ChecklistInvoiceRequestController : ControllerBase
    {
        private readonly IChecklistInvoiceRequestService _service;
        private readonly IHubContext<ProgressHub> _hub;
        private readonly IApplicationContext _applicationContext;
        private readonly CurrentUser _user;
        private readonly IBulkyJobQueue _bulkyJobQueue;
        public ChecklistInvoiceRequestController(
            IChecklistInvoiceRequestService checklistInvoiceRequestService, 
            IApplicationContext applicationContext, 
            IHubContext<ProgressHub> hub, 
            IBulkyJobQueue bulkyJobQueue)
        {
            _user = applicationContext.User;
            _service = checklistInvoiceRequestService;
            _applicationContext = applicationContext;
            _bulkyJobQueue = bulkyJobQueue;
            _hub = hub;
        }

        [HttpPost("SaveCNInvoiceBulky")]
        public async Task<IActionResult> SaveCNInvoiceBulky([FromBody] vmChecklistInvoiceRequest post)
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
                JobName = "Save CN Invoice",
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

                    await _service.SaveCNInvoiceBulky(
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

        [HttpPost("SaveCNInvoiceSingle")]
        public async Task<IActionResult> SaveCNInvoiceSingle([FromBody] vmChecklistInvoiceRequest post)
        {
            var result = await  _service.SaveCNInvoiceSingle(post);
            return Ok(result);
        }

        [HttpPost("ApproveInvoiceBulky")]
        public async Task<IActionResult> ApproveInvoiceBulky([FromBody] vmChecklistInvoiceRequest post)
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
                JobName = "Save CN Invoice",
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
                                Title = "Approve Invoice Bulky",
                                Percent = p.percent,
                                Message = p.message
                            }, token);
                    });

                    await _service.ApproveInvoiceBulky(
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

        [HttpPost("Submit")]
        public async Task<IActionResult> SubmitInvoice([FromBody] vmChecklistInvoiceSubmit post)
        {
            var result = await _service.Submit(post);
            return Ok(result);
        }
    }
}
