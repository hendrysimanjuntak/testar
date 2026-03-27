using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwStopAccrueDetailPIC", Schema = "dbo")]
    public class vwStopAccrueDetailPIC
    {
        [Key]
        public int ID { get; set; }
        public int mstStopAccrueCategoryCaseID { get; set; }
        public string DetailName { get; set; }
        public string? PIC { get; set; }
        public string? PICDivision { get; set; }
        public string? DirectorateCode { get; set; }
    }
}
