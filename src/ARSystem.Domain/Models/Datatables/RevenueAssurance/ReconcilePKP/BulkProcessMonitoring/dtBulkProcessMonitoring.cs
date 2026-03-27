using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.RevenueAssurance.ReconcilePKP.BulkProcessMonitoring
{
    public class dtBulkProcessMonitoring : DataTablesRequest
    {
        public int? ModuleID { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? DateFromString { get; set; }
        public string? DateToString { get; set; }

        public long? trxBulkTransactionID { get; set; }
        public bool? IsValid { get; set; }
    }
}


