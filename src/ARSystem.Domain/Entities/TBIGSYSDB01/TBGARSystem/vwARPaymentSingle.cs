using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwARPaymentSingle", Schema = "dbo")]
    public class vwARPaymentSingle
    {
        [Key]
        public long? ID { get; set; }

        [MaxLength(100)]
        public string? InvoiceStatus { get; set; }
        [MaxLength(50)]
        public string? InvoiceNumber { get; set; }

        [MaxLength(50)]
        public string? InvoiceTemp { get; set; }

        public DateOnly? InvoiceDate { get; set; }

        public DateOnly? ReceiptDateFromCustomer { get; set; }

        [MaxLength(100)]
        public string? InvoiceTermType { get; set; }

        [MaxLength(20)]
        public string? CompanyInvoiceID { get; set; }

        [MaxLength(100)]
        public string? CompanyInvoice { get; set; }

        [MaxLength(20)]
        public string? CustomerInvoiceID { get; set; }

        [MaxLength(100)]
        public string? CustomerInvoice { get; set; }

        public int? AgingDays { get; set; }

        public string? PICInternal { get; set; }

        [MaxLength(255)]
        public string? PPHType { get; set; }

        //public int? LossPPNAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PenaltyAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalInvoice { get; set; }
        public bool? IsPPNExpired { get; set; }
        public decimal? PPNExpiredAmount { get; set; }
        public string? PaymentBank { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public long? trxARProcessID { get; set; }
        public int? MstCompanyGroupID { get; set; }

        public int? MstCompanyID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
