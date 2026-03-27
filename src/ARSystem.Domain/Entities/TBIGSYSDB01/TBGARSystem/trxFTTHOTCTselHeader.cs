using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFTTHOTCTselHeader", Schema = "dbo")]
    public class trxFTTHOTCTselHeader
    {
        [Key]
        public long ID { get; set; }
        public string RequestNumber { get; set; }
        public string Status { get; set; }
        public string CompanyInvoice { get; set; }
        public int TotalSONumber { get; set; }
        public string Remarks { get; set; }

        public string AttachmentFileName { get; set; }

        public string AttachmentFilePath { get; set; }

        public DateTime? SubmittedDate { get; set; }

        public string SubmittedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string UpdatedBy { get; set; }
    }
}
