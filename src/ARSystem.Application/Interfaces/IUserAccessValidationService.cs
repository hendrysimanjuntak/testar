using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Models;

namespace ARSystem.Application.Interfaces
{
    public interface IUserAccessValidationService
    {
        // Mengecek hak akses user ke Company/Group
        Task<bool> IsUserAuthorizedForTenant(string userId, int companyGroupId, int? companyId);
    }
}
