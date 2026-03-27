using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Domain.Models.ViewModels.StopAccrue
{
    public class vmReactiveStopAccrue
    {
        public long ID { get; set; }
        public string? RequestNumber { get; set; }

        public int? StatusID { get; set; }

        public int? SubmissionTypeID { get; set; }
        public DateTime? StartEffectiveDate { get; set; }
        public DateTime? EndEffectiveDate { get; set; }
        public string? RequestRemarks { get; set; }
        public string? DepartInitial { get; set; }
        public string? DeptCode { get; set; }
    }
}
