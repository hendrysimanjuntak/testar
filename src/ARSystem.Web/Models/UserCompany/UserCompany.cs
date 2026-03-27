using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.Models.UserCompany
{
    public class UserCompany
    {
        public string UserID { get; set; }
        public string MstCompanyGroupID { get; set; }
        public string CompanyGroupName { get; set; }
    }
}

