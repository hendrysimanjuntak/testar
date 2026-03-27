using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models
{
    public class BackgroundRunContext
    {
        public CurrentUser User { get; set; }
        public int? CompanyGroupID { get; set; }
        public int? CompanyID { get; set; }
        public string CompanyGroupName { get; set; }
    }
}
