using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwFTTHReconGrid", Schema = "dbo")]
    public class vwFTTHReconGrid
    {
        [Key]
        public long ID { get; set; }
        public string? Status { get; set; }
        public string? DocumentNumber { get; set; }
        public string? SubmissionType { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CustomerInvoiceID { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public string? RejectType { get; set; }
        public string? ReturnCategory { get; set; }
        public string? ReturnRemark { get; set; }
        public string? SONumberFilePath { get; set; }
        public string? AttachmentFilePath { get; set; }
        public string? uploadRemark { get; set; }
    }
}