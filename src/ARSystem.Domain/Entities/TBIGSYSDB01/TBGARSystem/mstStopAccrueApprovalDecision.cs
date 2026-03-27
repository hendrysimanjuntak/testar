using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstStopAccrueApprovalDecision", Schema = "dbo")]
    public class mstStopAccrueApprovalDecision : IAuditableEntity
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int MstStopAccrueStatusID { get; set; }

        [Required]
        [StringLength(10)]
        public string Decision { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
