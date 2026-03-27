using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwSignatureUser", Schema = "dbo")]
    public class vwSignatureUser
    {
        [Key]
        public string? UserID { get; set; }
        public string? Name { get; set; }
        public string? PositionName { get; set; }
        public string? PositionCode { get; set; }
    }
}
