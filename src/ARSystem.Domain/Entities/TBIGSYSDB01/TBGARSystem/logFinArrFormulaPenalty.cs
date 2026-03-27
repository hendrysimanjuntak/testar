using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("logFinArrFormulaPenalty", Schema = "dbo")]
    public class logFinArrFormulaPenalty : ITenantAwareEntity, IAuditableEntity

    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        public int? trxFinArrFormulaPenaltyID { get; set; }

        [Required]
        public int? StatusID { get; set; }

        [StringLength(10)]
        public string? Activity { get; set; }

        [StringLength(200)]
        public string? Remarks { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}