using System.Text;
using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.Dashboard
{
    [Area("RAS")]
    [SubArea("Dashboard")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DashboardController(IDashboardService DashboardService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Dashboard(string? directorateCode, string? RequestStatus, string? StartDate, string? EndDate, string? RequestNumber, string? GroupBy)
        {
            string? dirCode = !string.IsNullOrEmpty(directorateCode)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(directorateCode))
                : null;

            int? reqStatus = !string.IsNullOrEmpty(RequestStatus)
                ? int.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(RequestStatus)))
                : null;

            var startDate = !string.IsNullOrEmpty(StartDate)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(StartDate))
                : null;

            var endDate = !string.IsNullOrEmpty(EndDate)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(EndDate))
                : null;
            var reqNumber = !string.IsNullOrEmpty(RequestNumber)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(RequestNumber))
                : null;
            var groupBy = !string.IsNullOrEmpty(GroupBy)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(GroupBy))
                : null;

            return Ok(await DashboardService.GetData(dirCode, reqStatus, startDate, endDate, reqNumber, groupBy));
        }

        [HttpGet("GetRequestNumber")]
        public async Task<IActionResult> GetRequestNumber(string? directorateCode, string? RequestStatus, string? StartDate, string? EndDate)
        {
            string? dirCode = !string.IsNullOrEmpty(directorateCode)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(directorateCode))
                : null;

            int? reqStatus = !string.IsNullOrEmpty(RequestStatus)
                ? int.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(RequestStatus)))
                : null;

            var startDate = !string.IsNullOrEmpty(StartDate)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(StartDate))
                : null;

            var endDate = !string.IsNullOrEmpty(EndDate)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(EndDate))
                : null;

            return Ok(await DashboardService.GetRequestNumber(dirCode, reqStatus, startDate, endDate));
        }

        [HttpGet("GetExportByRequestNumber")]
        public async Task<dynamic> GetExportByRequestNumber(string? StartDate, string? EndDate, string? directorateCode, string? RequestNumber)
        {
            string? dirCode = !string.IsNullOrEmpty(directorateCode)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(directorateCode))
                : null;

            var startDate = !string.IsNullOrEmpty(StartDate)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(StartDate))
                : null;

            var endDate = !string.IsNullOrEmpty(EndDate)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(EndDate))
                : null;
            var reqNumber = !string.IsNullOrEmpty(RequestNumber)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(RequestNumber))
                : null;

            return Ok(await DashboardService.GetExportByRequestNumber(startDate, endDate, dirCode, reqNumber));
        }
    }
}
