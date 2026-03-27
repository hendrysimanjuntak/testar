using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class RequestController(IStopAccrueRequestService IStopAccrueService) : ControllerBase
    {
        public static class ActionTokens
        {
            public const string SaveAsDraft = "dd89f893-d48c-4a57-a5e7-a6890b354077";
            public const string SubmitRequest = "b946ccb8-1073-44be-8b7f-3222cb62290e";
            public const string UpdateRequest = "00ea036d-298c-4543-9927-9e4ba26a6871";
            public const string ClearDraft = "74b79211-b5fc-48d1-9c28-af33e1a8c668";
        }

        private readonly IStopAccrueRequestService _stopAccrueService = IStopAccrueService;

        [HttpPost("SaveAsDraft")]
        public async Task<IActionResult> SaveAsDraft()
        {
			var form = Request.Form;
			var data = pSerializeData(form);
			data.StatusID = 1;
			var result = await _stopAccrueService.SubmitRequest(data);
            return Ok(result).WithMessage(HttpContext, $"Data has been successfully saved as Draft with request number : {result.RequestNumber}");
        }

        [HttpPost("SubmitRequest")]
        public async Task<IActionResult> SubmitRequest()
        {
            var form = Request.Form;
			var data = pSerializeData(form);
            var result = await _stopAccrueService.SubmitRequest(data);
            return Ok(result).WithMessage(HttpContext, $"Data has been successfully saved with request number : {result.RequestNumber}");
        }

        [HttpPost("UpdateRequest")]
        public async Task<IActionResult> UpdateRequest()
        {
			var form = Request.Form;
			var data = pSerializeData(form);
			var result = await _stopAccrueService.UpdateRequest(data);
            return Ok(result).WithMessage(HttpContext, $"Data has been succesfully updated");
        }

        [HttpDelete("ClearDraft/{trxStopAccrueID}")]
        public async Task<IActionResult> ClearDraft([FromHeader] long trxStopAccrueID)
        {
            var result = await _stopAccrueService.ClearDraft(trxStopAccrueID);
            return Ok(result).WithMessage(HttpContext, "Draft has been deleted");
        }

		private vmStopAccrue pSerializeData(IFormCollection form)
		{
			var model = new vmStopAccrue
			{
				ID = TryParseInt(form["TrxStopAccrueID"]),
				SubmissionTypeID = TryParseInt(form["SubmissionTypeID"]),
                TenantTypeCategory = form["TenantTypeCategory"],
				StatusID = TryParseInt(form["StatusID"]),
				RequestRemarks = form["RequestRemarks"],
				StartEffectiveDate = TryParseDate(form["StartEffectiveDate"]),
				EndEffectiveDate = TryParseDate(form["EndEffectiveDate"]),
				Action = form["Action"],
				UploadedSONumber = new List<trxStopAccrueSONumberUploaded>(),
				CriteriaList = new List<vmStopAccrueCriteria>()
			};

			int i = 0;
			while (form.ContainsKey($"UploadedSONumber[{i}][SONumber]"))
			{
				model.UploadedSONumber.Add(new trxStopAccrueSONumberUploaded
				{
					SONumber = form[$"UploadedSONumber[{i}][SONumber]"],
					RevenueAmount = TryParseDecimal(form[$"UploadedSONumber[{i}][RevenueAmount]"]),
					AdjustmentRevenue = TryParseDecimal(form[$"UploadedSONumber[{i}][AdjustmentRevenue]"]),
					CapexAmount = TryParseDecimal(form[$"UploadedSONumber[{i}][CapexAmount]"]),
					CompensationAmount = TryParseDecimal(form[$"UploadedSONumber[{i}][CompensationAmount]"]),
					DismantleDate = TryParseDate(form[$"UploadedSONumber[{i}][DismantleDate]"]),
				});
				i++;
			}
			i = 0;
			while (form.ContainsKey($"CriteriaList[{i}][MstStopAccrueCategoryCaseID]"))
			{
				var criteria = new vmStopAccrueCriteria
				{
					ID = TryParseInt(form[$"CriteriaList[{i}][ID]"]) ?? 0,
					MstStopAccrueCategoryCaseID = TryParseInt(form[$"CriteriaList[{i}][MstStopAccrueCategoryCaseID]"]),
					MstStopAccrueDetailCaseID = TryParseInt(form[$"CriteriaList[{i}][MstStopAccrueDetailCaseID]"]),
					EffectiveDate = TryParseDate(form[$"CriteriaList[{i}][EffectiveDate]"]),
					Remarks = form[$"CriteriaList[{i}][Remarks]"],
					RiskMitigation = form[$"CriteriaList[{i}][RiskMitigation]"],
					ActivityPlan = form[$"CriteriaList[{i}][ActivityPlan]"],
					StartEffectiveDate = TryParseDate(form[$"CriteriaList[{i}][StartEffectiveDate]"]),
					EndEffectiveDate = TryParseDate(form[$"CriteriaList[{i}][EndEffectiveDate]"]),
					IsChange = Convert.ToBoolean(form[$"CriteriaList[{i}][IsChange]"]),
					SONumberList = new List<trxStopAccrueCriteriaSONumber>()
				};

				var fileKey = $"CriteriaList[{i}][Attachment]";
				var file = Request.Form.Files.FirstOrDefault(f => f.Name == fileKey);
				if (file != null)
				{
					criteria.Attachment = file;
				}

				int j = 0;
				while (form.ContainsKey($"CriteriaList[{i}][SONumberList][{j}][SONumber]"))
				{
					criteria.SONumberList.Add(new trxStopAccrueCriteriaSONumber
					{
						SONumber = form[$"CriteriaList[{i}][SONumberList][{j}][SONumber]"],
						RevenueAmount = TryParseDecimal(form[$"CriteriaList[{i}][SONumberList][{j}][RevenueAmount]"]),
						AdjustmentRevenue = TryParseDecimal(form[$"CriteriaList[{i}][SONumberList][{j}][AdjustmentRevenue]"]),
						CapexAmount = TryParseDecimal(form[$"CriteriaList[{i}][SONumberList][{j}][CapexAmount]"]),
						CompensationAmount = TryParseDecimal(form[$"CriteriaList[{i}][SONumberList][{j}][CompensationAmount]"]),
						DismantleDate = TryParseDate(form[$"CriteriaList[{i}][SONumberList][{j}][DismantleDate]"]),
					});
					j++;
				}

				model.CriteriaList.Add(criteria);
				i++;
			}
			return model;
		}
		private int? TryParseInt(string input) => int.TryParse(input, out var val) ? val : (int?)null;

		private decimal? TryParseDecimal(string input) => decimal.TryParse(input, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var val) ? val : (decimal?)null;

		private DateTime? TryParseDate(string input) => DateTime.TryParse(input, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal, out var dt) ? dt : (DateTime?)null;

	}
}
