using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFTTHReconHeader", Schema = "dbo")]
    public class trxFTTHReconHeader
    {
        [Key]
        public long ID { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string DocumentNumber { get; set; } = null!;

        public int? mstRAFTTHStatusID { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? SubmissionType { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? CustomerInvoiceID { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? CompanyInvoiceID { get; set; }

        public int? TotalValidatedRow { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal? TotalAmount { get; set; }

        // Upload SO Number
        [Column(TypeName = "varchar(255)")]
        public string? SONumberFileName { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? SONumberFilePath { get; set; }

        // Attachment
        [Column(TypeName = "varchar(255)")]
        public string? AttachmentFileName { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? AttachmentFilePath { get; set; }

        public int? ReturnCategoryID { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? ReturnRemark { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? UploadRemark { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? CreatedDate { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? UpdatedBy { get; set; }
    }
}
