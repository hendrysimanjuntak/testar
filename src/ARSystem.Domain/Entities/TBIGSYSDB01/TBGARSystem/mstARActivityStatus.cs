using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstARActivityStatus", Schema = "dbo")]
    public class mstARActivityStatus : IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public int mstARActivityStatusGroupID { get; set; }
        public int mstARActivityID { get; set; }
        public string? ActivityStatusName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
