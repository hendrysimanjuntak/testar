using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{

    [Table("trxInvoiceAmount", Schema = "dbo")]
    public class trxInvoiceAmount : IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long trxInvoiceID { get; set; }
        public string? Currency { get; set; }
        public decimal? DiscountAmount { get; set; }
        public int? DiscountPICID { get; set; }
        public string? DiscountPICA { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public int? PenaltyPICID { get; set; }
        public string? PenaltyPICA { get; set; }
        public decimal? DPPAmount { get; set; }
        public decimal? PPNAmount { get; set; }
        public decimal? PPHAmount { get; set; }
        public int? PPHID { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalInvoice { get; set; }
        public decimal? TotalInvoiceRounding { get; set; }
        public bool? IsLossPPN { get; set; }
        public decimal? LossPPNAmount { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
