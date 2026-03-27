using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwTowerSAP", Schema = "dbo")]
    public class vwTowerSAP
    {
        [Key]
        public long ID { get; set; }
        public int? mstARActivityStatusID { get; set; }
        public string? ActivityStatusName { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CustomerInvoiceID { get; set; }
        public DateTime? InsertDate { get; set; }
        public string? BankStatementID { get; set; }
        public string? DocumentPayment { get; set; }
        public DateTime? ReceivePaymentDate { get; set; }
        public decimal? TotalPayment { get; set; }
        public decimal? TotalInvoice { get; set; }
        public decimal? PaidAmount { get; set; }
        public string? PaymentType { get; set; }
        public string? SAPStatus { get; set; }
        public string? ResponseMessage { get; set; }
        public string? FlagOthers { get; set; }
    }
}
