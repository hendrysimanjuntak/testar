using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.ViewModels;
using ARSystem.Domain.Models.ViewModels.Invoices.TaxInvoice;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.Invoices
{
	[Area("ARD")]
	[SubArea("Invoices")]
	[ApiController]
	[Route("api/[area]/[subarea]/[controller]")]
	public class TaxInvoiceController(ITaxInvoiceService _ITaxInvoiceService) : ControllerBase
	{
        [HttpPost("ProgressUpload")]
        public async Task<IActionResult> ProgressUpload([FromForm] vmTaxInvoice param)
        {
            try
            {
                param.FilePath = Path.Combine(Path.GetTempPath(), param.fileExcel.FileName);

                using (var stream = new FileStream(param.FilePath, FileMode.Create))
                {
                    await param.fileExcel.CopyToAsync(stream);
                }

                var progressResult = await _ITaxInvoiceService.GetColumnProgressAsync(param);

                param.ProgressCount = progressResult.Percentage;

                return Ok(new
                {
                    isSuccess = true,
                    percent = progressResult.Percentage,
                    totalColumn = progressResult.TotalMasterColumn,
                    filledColumn = progressResult.FilledColumn,
                    missingColumn = progressResult.MissingColumns,
                    emptyColumn = progressResult.EmptyColumns,
                    invoiceNumber = progressResult.InvoiceNumber,
                    invoiceNumberExist = progressResult.InvoiceNumberExist,
                    taxInvoiceNumber = progressResult.TaxInvoiceNumber,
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
        public async Task<IActionResult> UploadExcel([FromForm] vmTaxInvoice param)
        {
            if (param.fileExcel == null || param.fileExcel.Length == 0)
                return BadRequest("File not found or empty.");

            var ext = Path.GetExtension(param.fileExcel.FileName).ToLower();
            if (ext != ".xlsx" && ext != ".xls")
            {
                return BadRequest(new
                {
                    isValid = false,
                    message = "Invalid file format. Only .xls or .xlsx allowed."
                });
            }

            var uploadId = Guid.NewGuid();

            try
            {
                var result = await Task.Run(() => _ITaxInvoiceService.Create(param));

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    isValid = false,
                    message = "Failed to Upload Excel file.",
                    error = ex.Message
                });
            }
        }

    }
}
