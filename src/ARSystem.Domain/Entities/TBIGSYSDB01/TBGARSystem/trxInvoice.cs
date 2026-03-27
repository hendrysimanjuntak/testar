using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{

    [Table("trxInvoice", Schema = "dbo")]
    public class trxInvoice : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? InvoiceTemp { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CustomerInvoiceID { get; set; }
        public int? mstInvoiceTermTypeID { get; set; }
        public string? TaxNumber { get; set; }
        public bool? IsGR { get; set; }
        public int? mstPICATypeID { get; set; }
        public int? mstPICADetailID { get; set; }
        public string? Remarks { get; set; }
        public DateTime? ChecklistDateARData { get; set; }
        public DateTime? ChecklistDateARCollection { get; set; }
        public DateTime? ReceiptDateFromCustomer { get; set; }
        public int? mstARActivityStatusID { get; set; }
        public int? mstPaymentTypeID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
