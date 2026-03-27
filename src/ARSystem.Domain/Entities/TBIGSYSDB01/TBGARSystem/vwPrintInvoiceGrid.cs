using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwPrintInvoiceGrid", Schema = "dbo")]
    public class vwPrintInvoiceGrid
    {
        [Key]
        public long ID { get; set; }

        public string? InvoiceNumber { get; set; }
        public string? InvoiceTemp { get; set; }
        public int? InvoiceStatusID { get; set; }
        public string? InvoiceStatus { get; set; }

        public string PrintStatus { get; set; } = null!;

        public string? CompanyInvoice { get; set; }

        public string? CustomerInvoice { get; set; }

        public bool? IsTelco { get; set; }

        public string? InvoiceTermType { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string? Currency { get; set; }

        public decimal? DPPAmount { get; set; }
        public decimal? PPNAmount { get; set; }

        public decimal? DiscountAmount { get; set; }

        public decimal? PenaltyAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalInvoice { get; set; }
        public string? Terbilang { get; set; }
        public string? PPHType { get; set; }
        public string? PPNText { get; set; }
        public int? PrintCount { get; set; }
        public string? PrintUser { get; set; }
        public string? CustomerDesc { get; set; }
        public string? Address { get; set; }
        public string? Address3 { get; set; }
        public string? Section { get; set; }
        public bool? IsPPHFinal { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public string? SignaturePIC { get; set; }
        public string? PositionName { get; set; }
        public string? Description { get; set; }
        public string? AdditionalNote { get; set; }
        public bool? IsPPH { get; set; }
        public string? BAPSType { get; set; }
        public string? CompanyInvoiceName { get; set; }
        public string? ReprintString { get; set; }
    }
}
