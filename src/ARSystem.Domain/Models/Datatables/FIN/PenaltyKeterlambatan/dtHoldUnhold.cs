using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.FIN.StopAccrue
{
    public class dtHoldUnhold : DataTablesRequest
    {
        public string? StatusID { get; set; }                    // int? sudah nullable
        public string? CustomerID { get; set; }
        public string? ReqNumber { get; set; }
        public string? CompanyID { get; set; }
        public string? InvNo { get; set; }
        public string? StartPeriod { get; set; }
        public string? EndPeriod { get; set; }
    }
}
