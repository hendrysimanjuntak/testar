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
    [Table("vwStopAccrueActivity", Schema = "dbo")]
    public class vwStopAccrueActivity : IAuditableEntity
    {
        [Key] 
        public long ID { get; set; }
        public int TrxStopAccrueID { get; set; }
        public string? Activity { get; set; }
        public int StatusID { get; set; }
        public string? Status { get; set; }
        public string? ApprovalRemarks { get; set; }
        public string? CreatedName { get; set; }
        public string? UpdatedName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
