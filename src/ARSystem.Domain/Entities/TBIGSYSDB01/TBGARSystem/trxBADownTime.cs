using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxBADownTime", Schema = "dbo")]
    public class trxBADownTime : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? ID { get; set; }
        //public long? ID { get; set; }

        public string? RequestNumber { get; set; }

        public int? StatusID { get; set; }

        [StringLength(50)]
        public string? Remarks { get; set; }

        [StringLength(50)]
        public string? RemarksAppr { get; set; }

        [StringLength(50)]
        public string? ActivityOwner { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
