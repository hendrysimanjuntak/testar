using ARSystem.Application.DTOs.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.Master
{
    public interface IUserCompanyGroupService
    {
        Task<List<UserCompanyDto>> GetUserCompanyGroup(string userID);
    }
}
