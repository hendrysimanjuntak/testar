using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.FIN.StopAccrue
{
    public class dtStopAccrueThresholdRequest : DataTablesRequest
    {
        public string? Directorate { get; set; }
        public bool? Status { get; set; }
        public int? PeriodYear { get; set; }
    }
}
