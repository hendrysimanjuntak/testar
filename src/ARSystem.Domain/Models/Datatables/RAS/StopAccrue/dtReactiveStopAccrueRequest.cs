using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.FIN.StopAccrue
{
    public class dtReactiveStopAccrueRequest : DataTablesRequest
    {
        public int? StatusID { get; set; }
        public int? RequestTypeID { get; set; }
        public string? RequestNumber { get; set; }
        public string? InitiatiorName { get; set; }
        public string? ActivityOwner { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? StartEffectiveDate { get; set; }
        public DateTime? EndEffectiveDate { get; set; }

    }
}
