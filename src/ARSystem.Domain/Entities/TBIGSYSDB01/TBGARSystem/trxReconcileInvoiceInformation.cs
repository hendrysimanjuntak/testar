using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxReconcileInvoiceInformation", Schema = "dbo")]
    public class trxReconcileInvoiceInformation : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long? trxReconcileID { get; set; }

        [StringLength(20)]
        public string? InitialPONumber { get; set; }

        [StringLength(20)]
        public string? CustomerInvoice { get; set; }

        [StringLength(20)]
        public string? CustomerAsset { get; set; }

        public int? InvTermType { get; set; }

        [StringLength(50)]
        public string? TERM { get; set; }

        public DateTime? StartLeaseDate { get; set; }

        public DateTime? EndLeaseDate { get; set; }

        public DateTime? StartInvoiceDate { get; set; }

        public DateTime? EndInvoiceDate { get; set; }
        public string? MLANumber { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
