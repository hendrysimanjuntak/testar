using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwApprovalException", Schema = "dbo")]
    public class vwApprovalException
    {
        [Key]
        public int ID { get; set; }
        public string? RequestNumber { get; set; }
        public int? TotalSONumb { get; set; }
        public string? Status { get; set; }
        public string? PIC { get; set; }
        public string? PIC_ID { get; set; }
        public DateTime RequestDate { get; set; }
        public string? RequestUser { get; set; }
        public string? Attachment { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
    }
}
