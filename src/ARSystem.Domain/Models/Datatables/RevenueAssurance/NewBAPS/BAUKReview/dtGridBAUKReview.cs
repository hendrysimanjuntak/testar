using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAUKReview
{
    public class dtGridBAUKReview : DataTablesRequest
    {
        public string? Customer { get; set; }
        public string? SiteIDCompany { get; set; }
        public string? SONumber { get; set; }
        public string? CompanyID { get; set; }
        public int? ProductType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Status { get; set; }
    }
}
