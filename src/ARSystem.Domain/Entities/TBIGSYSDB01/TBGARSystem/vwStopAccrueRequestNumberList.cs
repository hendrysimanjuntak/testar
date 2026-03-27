using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwStopAccrueRequestNumberList", Schema = "dbo")]
    public class vwStopAccrueRequestNumberList
    {
        [Key]
        public string RequestNumber { get; set; }
        public string DirectorateCode { get; set; }
        public int StatusID { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
