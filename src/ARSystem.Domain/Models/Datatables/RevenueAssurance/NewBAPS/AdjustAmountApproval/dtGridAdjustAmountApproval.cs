using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.AdjustAmountApproval
{
    public class dtGridAdjustAmountApproval : DataTablesRequest
    {
        public List<string> SONumber { get; set; }
    }
}
