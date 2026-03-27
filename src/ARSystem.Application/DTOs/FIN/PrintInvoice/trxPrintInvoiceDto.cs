using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.DTOs.FIN.PrintInvoice
{
    public class trxPrintInvoiceDto
    {
        public List<long>? ID { get; set; }
        public long? trxInvoiceID { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? CustomerRegional { get; set; } = null!;
        public string? AccountNumber { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string? AdditionalNote { get; set; }
        public string? SignaturePIC { get; set; } = null!;
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsActive { get; set; }
        public int? PICATypeID { get; set; }
        public int? PICADetailID { get; set; }
    }
}
