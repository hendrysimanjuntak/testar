using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using static ARSystem.Application.Services.Modules.RestHelper.RestHelperService;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [ApiController]
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class MasterSOWController : ControllerBase
    {
        private readonly IMasterSOWService _IMasterSOWService;

        public MasterSOWController(IMasterSOWService IMasterSOWService)
        {
            _IMasterSOWService = IMasterSOWService;
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit([FromForm] vmMasterSOW model)
        {
            try
            {
                var result = await _IMasterSOWService.Edit(model);
                return Ok(result).WithMessage(HttpContext, "Data has been successfully edited.");
            }
            catch
            {
                throw;
            }
        }

        [HttpPost("List")]
        public async Task<IActionResult> List(string? tenantType, string? tenantTypeCategory)
        {
            var TenantType = !string.IsNullOrEmpty(tenantType)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(tenantType))
                : null;

            var TenantTypeCategory = !string.IsNullOrEmpty(tenantTypeCategory)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(tenantTypeCategory))
                : null;

            var result = await _IMasterSOWService.List(TenantType, TenantTypeCategory);
            return Ok(result);
        }

        [HttpPost("Data")]
        public async Task<IActionResult> Data([FromBody] vmMasterSOW vmMasterSOW)
        {
            var result = await _IMasterSOWService.Data(vmMasterSOW.RealId);

            if (result == null)
            {
                return NotFound(new ApiResponseWrapper<mstSOWTenant>
                {
                    data = null
                });
            }

            var wrapper = new ApiResponseWrapper<mstSOWTenant>
            {
                data = new ApiData<mstSOWTenant> { data = new List<mstSOWTenant> { result } }
            };

            return Ok(wrapper);
        }

        [HttpPost("SummaryExport")]
        public async Task<IActionResult> SummaryExport([FromBody] vmMasterSOW vmMasterSOW)
        {
            var result = await _IMasterSOWService.List(vmMasterSOW.tenantType, vmMasterSOW.tenantTypeCategory);

            var wrapper = new ApiResponseWrapper<mstSOWTenant>
            {
                data = new ApiData<mstSOWTenant>
                {
                    draw = 1,
                    recordsTotal = result.Count(),
                    recordsFiltered = result.Count(),
                    data = result.ToList()
                }
            };
            return Ok(wrapper);
        }
    }
}
