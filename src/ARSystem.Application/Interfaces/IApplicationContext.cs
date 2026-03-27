using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Models;

namespace ARSystem.Application.Interfaces
{
    public interface IApplicationContext
    {
        CurrentUser User { get; } // Informasi User Login (dari token di cookie auth)
        int? CompanyGroupID { get; } // CompanyGroupID dari cookie HTTP
        string? CompanyGroupName { get; } // CompanyGroupName dari cookie HTTP
        int? CompanyID { get; }    // CompanyID dari cookie HTTP (bisa null)

        Task<bool> IsUserAuthorizedForTenant(int companyGroupId, int? companyId);

        void SetRunContext(CurrentUser user, int? companyGroupId, int? companyId, string? companyGroupName);
    }

}
