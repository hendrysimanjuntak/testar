using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwFTTHReconLog", Schema = "dbo")]
    public class vwFTTHReconLog
    {
        [Key]
        public long? ID { get; set; }
        public long? HeaderID { get; set; }
        public string? Activity { get; set; }
        public string? Remarks { get; set; }
        public DateTime? ActivityDate { get; set; }
        public string? ActivityOwner { get; set; }
    }
}