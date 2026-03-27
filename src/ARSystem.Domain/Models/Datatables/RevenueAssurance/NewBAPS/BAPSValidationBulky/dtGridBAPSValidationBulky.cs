using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAPSValidationBulky
{
    public class dtGridBAPSValidationBulky : DataTablesRequest
    {
        public string? Customer { get; set; }
        public string? SiteIDCompany { get; set; }
        public string? SONumber { get; set; }
        public string? CompanyAlias { get; set; }
        public int? ProductType { get; set; }
        public int? BAPSTypeID { get; set; }
        public int? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
