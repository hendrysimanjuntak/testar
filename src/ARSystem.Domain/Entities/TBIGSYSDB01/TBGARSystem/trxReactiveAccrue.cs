using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxReactiveAccrue", Schema = "dbo")]
    public class trxReactiveAccrue : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        [Required]
        [StringLength(50)]
        public string? RequestNumber { get; set; }

        [Required]
        [StringLength(20)]
        public string Initiator { get; set; }

        public int? ApprovalID { get; set; }

        public int? StatusID { get; set; }

        [Required]
        public int RequestTypeID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartEffectiveDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndEffectiveDate { get; set; }

        [StringLength(5)]
        public string DepartInitial { get; set; }

        [StringLength(20)]
        public string DeptCode { get; set; }

        [StringLength(20)]
        public string ProcessOID { get; set; }

        [StringLength(20)]
        public string ActivityOwner { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
