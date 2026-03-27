using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwDocumentPayment", Schema = "dbo")]
    public class vwDocumentPayment
    {
        [Key]
        public long? ID { get; set; }
        public long? InvoiceID { get; set; }
        public string? DocumentPayment { get; set; }
        public string? RekeningKoranId { get; set; }
        public string? CompanyID { get; set; }
        public string? CompanyCode { get; set; }
        public string? PaymentReceivedDate { get; set; }
        public string? BankStatement { get; set; }
        public decimal? ActualTotalPayment { get; set; }
        public int? OutstandingPayment { get; set; }
        public string? Currency { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }
}
