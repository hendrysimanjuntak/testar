using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Models.ViewModels.BADownTime
{
    public class BADownTimeFilterModel
    {
        public string? CompanyID { get; set; }
        public string? OperatorID { get; set; }
        public string? StartPeriod { get; set; }
        public string? EndPeriod { get; set; }
        public string? ReqNumber { get; set; }
        public string? StatusID { get; set; }
    }
}
