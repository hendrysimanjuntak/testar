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

namespace ARSystem.Domain.Models.ViewModels.Dashboard.FTTH
{
    public class vmDashboardBADTPie
    {
        public string Label { get; set; } = string.Empty;   
        public int TotalItem { get; set; }                  
        public double Percentage { get; set; }              
    }
}
