using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{

    [Table("trxPrintInvoice", Schema = "dbo")]
    public class trxPrintInvoice : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long trxInvoiceID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerRegional { get; set; } = null!;
        public string AccountNumber { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? AdditionalNote { get; set; }
        public string SignaturePIC { get; set; } = null!;
        public int? PrintCount { get; set; }
        public string? PrintUser { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsActive { get; set; }
    }
}
