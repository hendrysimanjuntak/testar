using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ValidateAmountController(IStopAccrueValidateSONumberService IStopAccrueUpdateAmountService) : ControllerBase
    {
        private readonly IStopAccrueValidateSONumberService _UpdateAmountService = IStopAccrueUpdateAmountService;
        public static class ActionTokens
        {
            public const string ValidateAmount = "f1548e47-2d80-419d-b9c3-acfa998a19a2";
        }

        [HttpPost("ValidateAmount")]
        public async Task<IActionResult> ValidateAmount(IFormFile file, [FromForm] int SubmissionTypeID, [FromForm] string TenantTypeCategory)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is not valid or empty");
            }

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;

            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();
            if (worksheet.Tables.Any())
            {
                var table = worksheet.Tables.First();
                var rows = table.DataRange.Rows();

                var data = await _UpdateAmountService.ValidateAmount(rows, SubmissionTypeID, TenantTypeCategory);
                return Ok(data);
            }
            else
            {
                var usedRange = worksheet.RangeUsed();
                if (usedRange == null)
                {
                    return BadRequest("Excel file is empty");
                }
                var rows = usedRange.RowsUsed().Skip(1);
                var data = await _UpdateAmountService.ValidateAmount(rows, SubmissionTypeID, TenantTypeCategory);
                return Ok(data);
            }
        }
        [HttpPost("ValidateSONumb")]
        public async Task<IActionResult> ValidateSONumb(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is not valid or empty");
            }

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;

            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();
            var table = worksheet.Tables.First();
            var rows = table.DataRange.Rows();

            var data = await _UpdateAmountService.ValidateSONumb(rows);
            return Ok(data);
        }
    }
}
