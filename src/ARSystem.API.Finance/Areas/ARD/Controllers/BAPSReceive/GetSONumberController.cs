using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.BAPSReceive
{
    [Area("ARD")]
    [SubArea("BAPSReceive")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GetSONumberController(IBAPSReceiveGetSONumberService _getSONumberService) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> GetSONumber(IFormFile file)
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

                var data = await _getSONumberService.GetSONumber(rows);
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
                var data = await _getSONumberService.GetSONumber(rows);
                return Ok(data);
            }

        }

    }
}
