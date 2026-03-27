using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwReactiveStopAccrue", Schema = "dbo")]
    public class vwReactiveStopAccrue
    {
        [Key]
        public long ID { get; set; }

        [StringLength(50)]
        public string? RequestNumber { get; set; }

        [StringLength(100)]
        public string? InitiatorName { get; set; }

        [StringLength(100)]
        public string? ActivityOwner { get; set; }

        [StringLength(20)]
        public string? Initiator { get; set; }

        public int? SubmissionTypeID { get; set; }

        [StringLength(100)]
        public string? SubmissionType { get; set; }

        public int? StatusID { get; set; }

        [StringLength(50)]
        public string? Status { get; set; }

        [Column(TypeName = "date")]
        public DateTime? StartEffectiveDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? EndEffectiveDate { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
