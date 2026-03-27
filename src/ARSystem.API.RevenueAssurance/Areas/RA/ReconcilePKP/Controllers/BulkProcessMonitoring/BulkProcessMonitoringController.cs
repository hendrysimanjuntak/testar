using Microsoft.AspNetCore.Mvc;
using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.ViewModels;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using NetTopologySuite.Operation.Valid;
using System.Linq.Expressions;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.ReconcilePKP.BulkProcessMonitoringService;
using ARSystem.Domain.Models.ViewModels.ReconcilePKP.DataUploadValidation;
using ARSystem.Domain.Models.ViewModels.ReconcilePKP.BulkProcessMonitoring;

namespace ARSystem.API.RevenueAssurance.Areas.RA.ReconcilePKP.Controllers.BulkProcessMonitoring
{
    [Area("RA")]
    [SubArea("ReconcilePKP")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class BulkProcessMonitoringController(IBulkProcessMonitoringService _IBulkProcessMonitoringService) : ControllerBase
    {
        [HttpPost("list/validation")]
        public async Task<IActionResult> PopUpValidationList([FromBody] vmBulkProcessMonitoring param)
        {
            try
            {
                var result = await _IBulkProcessMonitoringService.GetListValidationAsync(param);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateProcessValid([FromBody] vmBulkProcessMonitoring param)
        {
            try
            {
                var result = await _IBulkProcessMonitoringService.Create(param);

                return Ok(new
                {
                    isSuccess = true,
                    data = result,
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    isSuccess = false,
                    message = "Failed to upload file.",
                    error = ex.Message
                });
            }
        }
    }
}
