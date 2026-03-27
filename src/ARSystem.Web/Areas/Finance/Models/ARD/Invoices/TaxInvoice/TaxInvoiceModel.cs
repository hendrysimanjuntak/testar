namespace ARSystem.Web.Areas.Finance.Models.ARD.Invoices.TaxInvoice
{
    public class TaxInvoiceModel
    {
        public string? InvoiceNumber { get; set; }
        public string? TaxInvoiceNumber { get; set; }
        public DateTime? TaxInvoiceDate { get; set; }
        public string? Remarks { get; set; }
    }
}
