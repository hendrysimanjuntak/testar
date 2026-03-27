using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DocumentController(IDocumentService _documentService) : ControllerBase
    {
        public static class ActionTokens
        {
            public const string Document = "ce30547e-07ee-4586-8494-55c1dfbe958c";
            public const string DownloadDocument = "477a3122-a98a-4050-9d0a-ba89b7b617c7";
            public const string SubmitSignedDocument = "55a8c0b5-5821-4612-87be-b0edd22d5b09";
        }

        [HttpGet]
        public async Task<IActionResult> Document(int trxStopAccrueID)
        {
            return Ok(await _documentService.GetData(trxStopAccrueID).ConfigureAwait(false));
        }

        [HttpPut("Download")]
        public async Task<IActionResult> DownloadDocument(int trxStopAccrueID)
        {
            return Ok(await _documentService.Download(trxStopAccrueID).ConfigureAwait(false));
        }

        [HttpPost("SubmitSignedDocument")]
        public async Task<IActionResult> SubmitSignedDocument()
        {
            var form = Request.Form;

            if (!int.TryParse(form["TrxStopAccrueID"], out var trxStopAccrueID))
            {
                return BadRequest("Invalid ID");
            }
            DateTime signDate;
            if (!DateTime.TryParse(form["SignDate"], out signDate))
            {
                return BadRequest("Invalid Sign Date");
            }
            var fileKey = "Document";
            var file = form.Files.FirstOrDefault(f => f.Name == fileKey);
            if (file == null || file.Length == 0)
            {
                return BadRequest("Invalid File");
            }

            var result = await _documentService.SubmitSignedDocument(trxStopAccrueID, file, signDate).ConfigureAwait(false);

            await _documentService.SendEmail(trxStopAccrueID).ConfigureAwait(false);

            return Ok(result).WithMessage(HttpContext, "Upload Document Success!");
        }
    }
}
