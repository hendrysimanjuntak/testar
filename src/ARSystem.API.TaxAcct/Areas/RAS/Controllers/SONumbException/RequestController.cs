using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.SONumbException;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.SONumbException
{
    [Area("RAS")]
    [SubArea("SONumbException")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class RequestController(ISONumbExceptionRequestService ISONumbExceptionService) : ControllerBase
    {
        private readonly ISONumbExceptionRequestService _soNumbExceptionService = ISONumbExceptionService;

        [HttpPost("SaveAsDraft")]
        public async Task<IActionResult> SaveAsDraft()
        {
			var form = Request.Form;
			var data = pSerializeData(form);
			data.StatusID = 1;
			var result = await _soNumbExceptionService.SubmitRequest(data);
            return Ok(result).WithMessage(HttpContext, $"Data has been successfully saved as Draft with request number : {result.RequestNumber}");
        }

        [HttpPost("SubmitRequest")]
        public async Task<IActionResult> SubmitRequest()
        {
            var form = Request.Form;
			var data = pSerializeData(form);
            data.StatusID = 2;
            var result = await _soNumbExceptionService.SubmitRequest(data);
            return Ok(result).WithMessage(HttpContext, $"Data has been successfully saved with request number : {result.RequestNumber}");
        }

		private vmSONumbException pSerializeData(IFormCollection form)
		{
            var model = new vmSONumbException
            {
				StatusID = TryParseInt(form["StatusID"]),
				Remarks = form["Remarks"],
				Action = form["Action"],
				Attachment = Request.Form.Files.FirstOrDefault(f => f.Name == "Attachment"),
				SONumberList = new List<trxSONumbExceptionDetail>(),
			};

			int i = 0;
			while (form.ContainsKey($"UploadedSONumber[{i}][SONumber]"))
			{
				model.SONumberList.Add(new trxSONumbExceptionDetail
				{
					SONumber = form[$"UploadedSONumber[{i}][SONumber]"],
					DismantleDate = TryParseDate(form[$"UploadedSONumber[{i}][DismantleDate]"]),
					Remarks = form[$"UploadedSONumber[{i}][Remarks]"]
				});
				i++;
			}
			return model;
		}
        private int? TryParseInt(string input) => int.TryParse(input, out var val) ? val : (int?)null;
        private DateTime? TryParseDate(string input) => DateTime.TryParse(input, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dt) ? dt : (DateTime?)null;

    }
}
