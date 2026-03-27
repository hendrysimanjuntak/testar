using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidationBulky
{
    public interface IBAPSValidationBulkyDetailService
    {
        Task<vwRABAPSValidationBulkyEditDetail> GetEditDetailBAPSValidationBulky(long trxARSONumberGroupID);
        Task<vwRABapsValidationBulkyDetail?> GetDetailBySONumberGroupID(long TrxARSONumberGroupID);
    }
}
