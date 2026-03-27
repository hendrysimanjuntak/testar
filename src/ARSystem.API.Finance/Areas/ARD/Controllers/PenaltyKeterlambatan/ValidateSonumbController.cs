using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.PenaltyKeterlambatan
{
    [Area("ARD")]
    [SubArea("PenaltyKeterlambatan")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class ValidateSonumbController(IHoldUnholdValidateSONumberService _IHoldUnholdValidateSONumberService) : ControllerBase
    {
        private readonly IHoldUnholdValidateSONumberService _ValidateSonumbService = _IHoldUnholdValidateSONumberService;
        //public static class ActionTokens
        //{
        //    public const string ValidateAmount = "f1548e47-2d80-419d-b9c3-acfa998a19a2";
        //}

        [HttpPost("ValidateSonumb")]
        public async Task<IActionResult> ValidateSonumb(IFormFile file)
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

            var data = await _ValidateSonumbService.ValidateAmount(rows);
            return Ok(data);

        }
    }
}
