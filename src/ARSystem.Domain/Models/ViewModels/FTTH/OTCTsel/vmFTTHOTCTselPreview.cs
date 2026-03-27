namespace ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel
{
    public class vmFTTHOTCTselPreview
    {
        public string ValidationStatus { get; set; }
        public string Message { get; set; }
        public string SONumber { get; set; }
        public string CompanyInvoice { get; set; }
        public string SiteIDCustomer { get; set; }
        public string SiteNameCustomer { get; set; }
        public string Siro { get; set; }
        public int? Term { get; set; }
        public string DocumentNumber { get; set; }
        public string StartInvoiceDateRaw { get; set; }
        public string EndInvoiceDateRaw { get; set; }
        public string StartLeaseDateRaw { get; set; }
        public string EndLeaseDateRaw { get; set; }
        public string BaseLeasePriceRaw { get; set; }
        public string SalesFeeRaw { get; set; }
        public string MarketingFeeRaw { get; set; }
        public string ManagementFeeRaw { get; set; }
        public string DeductionAmountRaw { get; set; }
        public string PenaltyAmountRaw { get; set; }
        public string TotalAmountRaw { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public decimal? BaseLeasePrice { get; set; }
        public decimal? SalesFee { get; set; }
        public decimal? MarketingFee { get; set; }
        public decimal? ManagementFee { get; set; }
        public decimal? DeductionAmount { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
