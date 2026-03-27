using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.FIN.StopAccrue
{
    public class dtFormulaPenalty : DataTablesRequest
    {
        public int? StatusID { get; set; }                    // int? sudah nullable
        public string? CustomerID { get; set; }
        public string? CompanyID { get; set; }
    }
}
