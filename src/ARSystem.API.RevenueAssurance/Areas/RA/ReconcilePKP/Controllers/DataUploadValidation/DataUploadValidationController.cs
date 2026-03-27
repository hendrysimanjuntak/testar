using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.ReconcilePKP.DataUploadValidation;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.ViewModels;
using ARSystem.Domain.Models.ViewModels.ReconcilePKP.DataUploadValidation;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NetTopologySuite.Operation.Valid;
using System.Linq.Expressions;

namespace ARSystem.API.RevenueAssurance.Areas.RA.ReconcilePKP.Controllers.DataUploadValidation
{
    [Area("RA")]
    [SubArea("ReconcilePKP")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DataUploadValidationController(IDataUploadValidationService _IDataUploadValidationService) : ControllerBase
    {
        [HttpPost("ProgressUpload")]
        public async Task<IActionResult> ProgressUpload([FromForm] vmDataUploadValidation param)
        {
            try
            {
                param.FilePath = Path.Combine(Path.GetTempPath(), param.fileExcel.FileName);

                using (var stream = new FileStream(param.FilePath, FileMode.Create))
                {
                    await param.fileExcel.CopyToAsync(stream);
                }

                var progressResult = await _IDataUploadValidationService.GetColumnProgressAsync(param);

                param.ProgressCount = progressResult.Percentage;

                return Ok(new
                {
                    isSuccess = true,
                    percent = progressResult.Percentage,
                    totalColumn = progressResult.TotalMasterColumn,
                    filledColumn = progressResult.FilledColumn,
                    missingColumn = progressResult.MissingColumns,
                    emptyColumn = progressResult.EmptyColumns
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

        [HttpPost("UploadExcel")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadExcel([FromForm] vmDataUploadValidation param)
        {
            if (param.fileExcel == null || param.fileExcel.Length == 0)
                return BadRequest("File not found or empty.");

            var ext = Path.GetExtension(param.fileExcel.FileName).ToLower();
            if (ext != ".xlsx" && ext != ".xls")
            {
                return BadRequest(new
                {
                    isSuccess = false,
                    isValid = false,
                    message = "Invalid file format. Only .xls or .xlsx allowed."
                });
            }

            var uploadId = Guid.NewGuid();

            try
            {
                var result = await Task.Run(() => _IDataUploadValidationService.Create(param));

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    isSuccess = false,
                    isValid = false,
                    message = "Failed to Upload Excel file.",
                    error = ex.Message
                });
            }
        }
    }
}
