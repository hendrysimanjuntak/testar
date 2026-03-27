using ARSystem.Application.DTOs.FIN.PrintInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.DTOs.FIN.CreateInvoice
{
    public class trxInvoiceDto
    {
        public long? ID { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? InvoiceTemp { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CustomerInvoiceID { get; set; }
        public int? mstInvoiceTermTypeID { get; set; }
        public string? TaxNumber { get; set; }
        public decimal? DiscountAmount { get; set; }
        public int? DiscountPICID { get; set; }
        public string? DiscountPICA { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public int? PenaltyPICID { get; set; }
        public string? PenaltyPICA { get; set; }
        public decimal? DPPAmount { get; set; }
        public decimal? PPNAmount { get; set; }
        public decimal? PPHAmount { get; set; }
        public int? PPHID { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalInvoice { get; set; }
        public decimal? TotalInvoiceRounding { get; set; }
        public string? Currency { get; set; }
        public bool? IsRoundDown { get; set; }
        public bool? IsGR { get; set; }
        public bool? IsReject { get; set; }
        public int? mstPICATypeID { get; set; }
        public int? mstPICADetailID { get; set; }
        public string? Remarks { get; set; }
        public List<long> logARActivityID { get; set; }
        public List<trxInvoiceTower> listSONumber { get; set; }
        public trxPrintInvoiceDto dataPosting { get; set; }
    }
}
