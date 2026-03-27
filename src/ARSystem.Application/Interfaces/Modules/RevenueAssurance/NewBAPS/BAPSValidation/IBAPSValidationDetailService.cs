using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAPSValidation.BAPSValidationDetailService;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public interface IBAPSValidationDetailService
    {
        Task<vwRABapsValidationDetail> GetDetailBySONumber(long TrxARSONumberGroupID);
        Task<FODto> GetDetailFO(string SONumber);
        Task<StipPriceDto> GetDetailBasePrice(string SONumber);
        Task<vwRABAPSValidationEditDetail> GetEditDetail(long trxARSONumberGroupID);
    }
}
