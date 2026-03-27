namespace ARSystem.Domain.Models.ViewModels.FIN.PrintInvoice
{
    public class vmPrintInvoiceGrid
    {
        public long ID { get; set; }

        public string? InvoiceNumber { get; set; }
        public List<string>? InvoiceNumberList { get; set; }
        public string? InvoiceTemp { get; set; }

        public string? InvoiceStatus { get; set; }

        public string? PrintStatus { get; set; }

        public string? CompanyInvoice { get; set; }

        public string? CustomerInvoice { get; set; }

        public bool? IsTelco { get; set; }

        public string? InvoiceTermType { get; set; }

        public string? Currency { get; set; }

        public DateTime InvoiceDate { get; set; }

        public decimal? DPPAmount { get; set; }
        public decimal? PPNAmount { get; set; }

        public decimal? DiscountAmount { get; set; }

        public decimal? PenaltyAmount { get; set; }

        public decimal? TotalInvoice { get; set; }

        public string? PPHType { get; set; }
        public string? StartDateInvoice { get; set; }
        public string? EndDateInvoice { get; set; }
        public List<long>? ListID { get; set; }
    }
}
