using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.Interfaces
{
    public interface ILayoutRescueService
    {
        Task<Dictionary<string, object>> GetLayoutDataAsync(ClaimsPrincipal user);
    }
}
