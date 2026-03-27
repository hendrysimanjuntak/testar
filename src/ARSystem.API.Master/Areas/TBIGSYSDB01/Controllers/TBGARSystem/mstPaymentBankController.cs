using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBGARSystem
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBGARSystem")]
    public class mstPaymentBankController(ImstPaymentBankService ImstPaymentBankService) : GeneralController<ImstPaymentBankService, mstPaymentBank>(ImstPaymentBankService)
    {
        [HttpGet("GetPaymentBank")]
        public async Task<IActionResult> GetPaymentBank(string? companyInvoice)
        {
            var uow = ImstPaymentBankService.CreateUnitOfWork();
            var query = ImstPaymentBankService.GetListAsIQueryable(uow);

            if (!string.IsNullOrWhiteSpace(companyInvoice))
            {
                query = query.Where(x => x.CompanyID == companyInvoice && x.IsActive == true);
            }

            query = query.OrderBy(x => x.CompanyID);

            var result = await query
                .Select(x => new
                {
                    x.CompanyID,
                    x.BankGroupID,
                    x.AccountNumber
                })
                .ToListAsync();

            return Ok(result);
        }
    }
}
