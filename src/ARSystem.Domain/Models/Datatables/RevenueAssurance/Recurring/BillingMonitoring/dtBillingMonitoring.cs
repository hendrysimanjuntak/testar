using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring
{
    public class dtBillingMonitoring : DataTablesRequest
    {
        public string? CompanyID { get; set; }
        public string? CustomerID { get; set; }
        public int? ProductTypeID { get; set; }
        public int? RegionID { get; set; }
        public string? SONumber { get; set; }
        public int? BAPSID { get; set; }
        public int? BAPSTypeID { get; set; }
        public long? RTIID { get; set; }

        //File
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? ContentType { get; set; }
    }
}
