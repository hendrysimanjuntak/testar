using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;

namespace ARSystem.Domain.Models.ViewModels.Dashboard.ARD
{
    public class vmPaymentDeductionDashboard
    {
        public string? fsYear { get; set; }
    }
}
