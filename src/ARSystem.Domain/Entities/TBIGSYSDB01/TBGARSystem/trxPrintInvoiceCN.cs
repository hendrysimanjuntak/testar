using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{

    [Table("trxPrintInvoiceCN", Schema = "dbo")]
    public class trxPrintInvoiceCN : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long trxInvoiceID { get; set; }
        public int? PICATypeID { get; set; }
	    public int? PICADetailID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsActive { get; set; }
    }
}
