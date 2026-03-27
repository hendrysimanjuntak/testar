using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.RevenueAssurance.ReconcilePKP.RTIPKP
{
    public class dtRTIPKP : DataTablesRequest
    {
        public string? ReconcileNumber { get; set; }
        public string? InvoiceNumber { get; set; }
    }
}


