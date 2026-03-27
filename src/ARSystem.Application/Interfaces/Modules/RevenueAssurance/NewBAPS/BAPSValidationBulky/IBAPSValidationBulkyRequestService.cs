using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BAPSValidationBulky;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidationBulky
{
    public interface IBAPSValidationBulkyRequestService
    {
        Task<bool> CreateBulky(
            vmBAPSValidationBulkyRequest post,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress,
            byte[]? fileBytes,
            string? originalFileName);

        Task<logARActivityHistory> Update(vmBAPSValidationBulkyRequest post);
    }
}
