using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Domain.Models.ViewModels.BADownTime
{
    public class vmApprovalBADT
    {
        public int? StatusID { get; set; }
        public int? ID { get; set; }
        public string? RemarksReq { get; set; }
        public string? Remarks { get; set; }
        public List<string>? InvNoList { get; set; }
    }

}
