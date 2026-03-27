using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxReconcileAdditionalInformation", Schema = "dbo")]
    public class trxReconcileAdditionalInformation : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long? trxReconcileID { get; set; }

        [StringLength(50)]
        public string? LineOA { get; set; }

        [StringLength(50)]
        public string? LineOAReff { get; set; }

        [StringLength(50)]
        public string? RegionalCustomer { get; set; }

        [StringLength(50)]
        public string? SOW { get; set; }

        [StringLength(50)]
        public string? POReffTsel { get; set; }

        [StringLength(255)]
        public string? KeteranganPLN { get; set; }

        [StringLength(255)]
        public string? KeteranganMBP { get; set; }

        public int? MstCompanyGroupID { get; set; }

        public int? MstCompanyID { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
