using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwSONumbExceptionLog", Schema = "dbo")]
    public class vwSONumbExceptionLog
    {
        [Key]
        public long ID { get; set; }
        public int trxSONumbExceptionID { get; set; }
        public string? Activity { get; set; }
        public DateTime ActionDate { get; set; }
        public string? ActionBy { get; set; }
        public string? Remarks { get; set; }
    }
}
