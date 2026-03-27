using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstProduct", Schema = "dbo")]
    public class mstProduct
    {
        [Key]
        public int ProductID { get; set; }
        [Column(TypeName = "varchar(100)")]
        public string Product { get; set; } 
        public int? ProductSiteID { get; set; }
        public int ProductTypeID { get; set; }
        [Column(TypeName = "varchar(5)")]
        public string LegacyCode { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
    }
}
