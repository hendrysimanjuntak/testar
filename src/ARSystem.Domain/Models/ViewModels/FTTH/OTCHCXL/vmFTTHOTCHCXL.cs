namespace ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL
{
    public class vmFTTHOTCHXCL
    {
        public string? PONumber { get; set; }
        public string? POStatus { get; set; }
        public List<string>? HomepassID { get; set; }
        public string? Category { get; set; }
        public DateTime? InvoiceStartDate { get; set; }
        public DateTime? InvoiceEndDate { get; set; }
        public DateTime? PODate { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
    }
}