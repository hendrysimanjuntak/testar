using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.LogActivityService;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS
{
    public interface ILogActivityService
    {
        Task<List<ActivityHistoryDto>> GetARLogActivity(long trxARSONumberGroupID, string SONumber);
    }
}
