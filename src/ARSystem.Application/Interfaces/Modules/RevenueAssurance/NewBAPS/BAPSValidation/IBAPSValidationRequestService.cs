using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.BAPSValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public interface IBAPSValidationRequestService
    {
        Task<logARActivityHistory> Create(vmBAPSValidationRequest post);
        Task<logARActivityHistory> Update(vmBAPSValidationRequest post);
        Task<string> GetActivityOwner();
        Task<trxDropFODistance> UpdateDetailDistanceCommercial(vmFODistanceCommercial data);
    }
}
