using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwSONumbException", Schema = "dbo")]
    public class vwSONumbException
    {
        [Key]
        public int ID { get; set; }
        public string? RequestNumber { get; set; }
        public int? TotalSONumb { get; set; }
        public string? Status { get; set; }
        public string? PIC { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
