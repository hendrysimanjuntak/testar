using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwDocumentVerificationApprovalLog", Schema = "dbo")]
    public class vwDocumentVerificationApprovalLog
    {
        [Key]
        public int ID { get; set; }
        public int HeaderID { get; set; }
        public string? SONumber { get; set; }
        public int No { get; set; }
        public string? Document { get; set; }
        public string? DocumentSource { get; set; }
        public string? DocumentPath { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdateBy { get; set; }
    }
}

