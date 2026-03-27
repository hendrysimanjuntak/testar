using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.RAS.Dashboard
{
    public class DashboardDto
    {
        public string RequestNumber { get; set; }
        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public int LeadTime { get; set; }
        public string DetailName { get; set; }
        public int Total { get; set; }
    }
}
