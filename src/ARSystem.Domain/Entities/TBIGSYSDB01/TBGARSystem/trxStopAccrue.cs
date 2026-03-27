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

    [Table("trxStopAccrue", Schema = "dbo")]
    public class trxStopAccrue : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [StringLength(50)]
        public string? RequestNumber { get; set; }

        public int StatusID { get; set; }

        public int? SubmissionTypeID { get; set; }

        [Column(TypeName = "date")]
        public DateTime? StartEffectiveDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? EndEffectiveDate { get; set; }

        [StringLength(200)]
        public string? RequestRemarks { get; set; }

        [StringLength(50)]
        public string? DeptCode { get; set; }
        public string? DirectorateCode { get; set; }

        [MaxLength]
        public string? ActivityOwner { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? SignDate { get; set; }
        public string? TenantTypeCategory { get; set; }
    }
}
