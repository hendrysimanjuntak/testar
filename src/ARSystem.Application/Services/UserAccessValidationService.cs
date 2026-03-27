using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services
{
    public class UserAccessValidationService : IUserAccessValidationService
    {
        //private readonly IidxCompanyGroupService _companyGroupService;
        private readonly IServiceProvider _serviceProvider; 
        public UserAccessValidationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        // TODO: Anda perlu inject repository user Anda di sini
        // private readonly IUserRepository _userRepository;
        // public UserAccessValidationService(IUserRepository userRepository) { _userRepository = userRepository; }

        public async Task<bool> IsUserAuthorizedForTenant(string userId, int companyGroupId, int? companyId)
        {
            var isAuthorized = true;
            if (companyId.HasValue)
            {
                if (await _serviceProvider.GetRequiredService<IidxCompanyGroupService>().GetCountAsync(filter: f => f.mstCompanyGroupID == companyGroupId && f.mstCompanyID == companyId) == 0) { isAuthorized = false; };
            }
            return isAuthorized; 
        }
    }
}
