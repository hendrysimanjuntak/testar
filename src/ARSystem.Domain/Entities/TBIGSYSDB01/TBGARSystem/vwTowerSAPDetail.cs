using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwTowerSAPDetail", Schema = "dbo")]
    public class vwTowerSAPDetail
    {
        [Key]
        public long ID { get; set; }
        public string? CompanyInvoice { get; set; }
        public string? CustomerInvoice { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime? PaidDate { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public string? PICInternal { get; set; }
        public string? PaymentBank { get; set; }
        public string? DocumentPaymentNo { get; set; }
        public string? CompanyCode { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? Currency { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? TotalPayment { get; set; }
        public string? Description { get; set; }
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
        public decimal? PaidAmount { get; set; }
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
