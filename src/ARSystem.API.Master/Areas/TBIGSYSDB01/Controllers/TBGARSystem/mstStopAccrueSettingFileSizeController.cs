using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBGARSystem
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBGARSystem")]
    public class mstStopAccrueSettingFileSizeController(ImstStopAccrueSettingFileSizeService ImstStopAccrueSettingFileSizeService) : GeneralController<ImstStopAccrueSettingFileSizeService, mstStopAccrueSettingFileSize>(ImstStopAccrueSettingFileSizeService)
    {
        [HttpGet("GetSettingCriteria")]
        public async Task<mstStopAccrueSettingFileSizeDto> GetFileSetting()
        {
            var uow = ImstStopAccrueSettingFileSizeService.CreateUnitOfWork();
            var query = ImstStopAccrueSettingFileSizeService.GetListAsIQueryable(uow);


            var setting = await query
                .Where(x => x.Modul == "StopAccrueCriteria" && x.IsActive == true)
                .Select(x => new
                {
                    x.MaxFileSizeMB,
                    x.AllowedExt
                })
                .FirstAsync();


            return new mstStopAccrueSettingFileSizeDto
            {
                MaxFileSizeMB = setting.MaxFileSizeMB,
                AllowedExt = setting.AllowedExt.Split(',')
            };
        }
    }
}
