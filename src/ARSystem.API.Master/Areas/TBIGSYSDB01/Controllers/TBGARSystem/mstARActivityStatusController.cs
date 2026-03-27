using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBGARSystem
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBGARSystem")]
    public class mstARActivityStatusController(ImstARActivityStatusService ImstARActivityStatusService) : GeneralController<ImstARActivityStatusService, mstARActivityStatus>(ImstARActivityStatusService)
    {
        [HttpGet("GetPrintInvoiceStatus")]
        public async Task<IActionResult> GetARActivityStatusList()
        {
            var uow = ImstARActivityStatusService.CreateUnitOfWork();
            var query = ImstARActivityStatusService.GetListAsIQueryable(uow);

            var ids = new List<int> { 9, 14, 18, 19, 28 };

            query = query
                .Where(x => ids.Contains(x.ID) && x.IsActive == true).OrderBy(x => x.ActivityStatusName);

            var result = await query
                .Select(x => new
                {
                    x.ID,
                    x.ActivityStatusName
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("GetTowerSAPStatus")]
        public async Task<IActionResult> GetTowerSAPStatusList()
        {
            var uow = ImstARActivityStatusService.CreateUnitOfWork();
            var query = ImstARActivityStatusService.GetListAsIQueryable(uow);

            var ids = new List<int> { (int)ARStatus.SendingToSAP, (int)ARStatus.PostedToSAP, (int)ARStatus.RejectedFromSAP };

            query = query
                .Where(x => ids.Contains(x.ID)).OrderBy(x => x.ActivityStatusName);

            var result = await query
                .Select(x => new
                {
                    x.ID,
                    x.ActivityStatusName
                })
                .ToListAsync();

            return Ok(result);
        }

    }
}
