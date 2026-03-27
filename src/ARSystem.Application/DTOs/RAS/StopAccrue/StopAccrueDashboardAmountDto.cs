using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class StopAccrueDashboardAmountDto
    {
        public string Directorate { get; set; }
        public decimal? Threshold { get; set; }
        public decimal? FPOnProcess { get; set; }
        public decimal? FPOnFinished { get; set; }
        public decimal? Remaining { get; set; }
    }
}
