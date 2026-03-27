using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using System.Globalization;

namespace ARSystem.Domain.Models.ViewModels.Dashboard.ARD
{
    public class vmDashboardPenalty
    {
        public string? CustomerID { get; set; }
        public string? OperatorId { get; set; }
        public int? Year { get; set; }
        public string? StatusID { get; set; }
    }
}
