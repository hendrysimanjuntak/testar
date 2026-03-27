using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwFTTHOTCTselLog", Schema = "dbo")]
    public class vwFTTHOTCTselLog
    {
        [Key]
        public long HeaderID { get; set; }
        public string Activity { get; set; }
        public string Remarks { get; set; }
        public DateTime ActivityDate { get; set; }
        public string ActivityOwner { get; set; }
    }
}