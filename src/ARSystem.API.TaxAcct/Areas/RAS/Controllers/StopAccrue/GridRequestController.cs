using ARSystem.API.TaxAcct.Controllers;
using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Text;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridRequestController(IStopAccrueGridRequestService _gridService) : ControllerBase
    {
        public static class ActionTokens
        {
            public const string GridRequest = "73bf2179-5794-43d7-bdf4-ffa294ed784b";
            public const string GridApproval = "4aa4c1ce-7338-4e2b-a439-be9926298640";
        }

        [HttpGet("parameter")]
        public async Task<IActionResult> GridRequest(string? StatusID, string? SubmissionTypeID, string? StartPeriod, string? EndPeriod)
        {
            int? statusId = !string.IsNullOrEmpty(StatusID)
                ? int.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(StatusID)))
                : null;

            int? submissionTypeId = !string.IsNullOrEmpty(SubmissionTypeID)
                ? int.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(SubmissionTypeID)))
                : null;

            var startPeriod = !string.IsNullOrEmpty(StartPeriod)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(StartPeriod))
                : null;

            var endPeriod = !string.IsNullOrEmpty(EndPeriod)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(EndPeriod))
                : null;

            return Ok(await _gridService.GetListByRoleAsync(statusId, submissionTypeId, startPeriod, endPeriod));
        }

        [HttpGet("Approval")]
        public async Task<IActionResult> GridApproval(string? StatusID, string? SubmissionTypeID)
        {
            int? statusId = !string.IsNullOrEmpty(StatusID)
                ? int.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(StatusID)))
                : null;

            int? submissionTypeId = !string.IsNullOrEmpty(SubmissionTypeID)
                ? int.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(SubmissionTypeID)))
                : null;

            return Ok(await _gridService.GetListApprovalByRoleAsync(statusId, submissionTypeId).ConfigureAwait(false));
        }
    }
}
