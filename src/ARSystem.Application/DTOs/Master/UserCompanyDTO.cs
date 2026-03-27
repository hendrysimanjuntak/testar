using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.Master
{
    public class UserCompanyDto
    {
        public string UserID { get; set; }
        public int MstCompanyGroupID { get; set; }
        public string CompanyGroupName { get; set; }
    }
}
