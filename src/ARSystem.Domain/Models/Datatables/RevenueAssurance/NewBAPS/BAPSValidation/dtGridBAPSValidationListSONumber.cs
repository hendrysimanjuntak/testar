using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAPSValidation
{
    public class dtGridBAPSValidationListSONumber : DataTablesRequest
    {
        public string? Company { get; set; }
        public string? Customer { get; set; }
        public int? Product { get; set; }
        public int? BAPSType { get; set; }
        public int? SIRO { get; set; }
        public string? BAUKDateYear { get; set; }
    }
}
