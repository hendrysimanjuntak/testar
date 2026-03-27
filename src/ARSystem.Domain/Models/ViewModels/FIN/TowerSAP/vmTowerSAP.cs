namespace ARSystem.Domain.Models.ViewModels.FIN.TowerSAP
{
    public class vmTowerSAP
    {
        public long? ID { get; set; }
        public int? mstARActivityStatusID { get; set; }
        public string? ActivityStatusName { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? PrintStatus { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CustomerInvoiceID { get; set; }
        public decimal? PaidAmount { get; set; }
        public string? DocumentPayment { get; set; }
        public string? Description { get; set; }
        public string? StartPaidDate { get; set; }
        public string? EndPaidDate { get; set; }

        //Detail
        public DateTime? PaidDate { get; set; }
        public string? Receipt { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public string? PICInternal { get; set; }
        public string? PaymentBank { get; set; }

        //Detail Document Payment
        public string? CompanyCode { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? Currency { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? TotalPayment { get; set; }

        //Detail AR Monitoring
        public decimal? SubTotal { get; set; }
        public decimal? DPPAmount { get; set; }
        public decimal? VAT { get; set; }
        public decimal? IncludePPH { get; set; }
        public decimal? PPFAmount { get; set; }
        public decimal? PenaltyAfterTaxAmount { get; set; }
        public decimal? DetailAmount { get; set; }
        public decimal? PartialPaid { get; set; }
        public decimal? BalanceInvoice { get; set; }
        public decimal? TotalInvoiceIncludeTax { get; set; }
        public decimal? Rounding { get; set; }
        public decimal? WAPU { get; set; }
        public decimal? RTGS { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public string? ExpiredPPN { get; set; }
        public decimal? ExpiredPPNAmount { get; set; }
        public string? PaymentType { get; set; }
        public decimal? Balance { get; set; }
    }
}
