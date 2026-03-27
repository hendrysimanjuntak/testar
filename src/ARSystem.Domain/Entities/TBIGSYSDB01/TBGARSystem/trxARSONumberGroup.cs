using ARSystem.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxARSONumberGroup", Schema = "dbo")]
    public class trxARSONumberGroup : IAuditableEntity, ITenantAwareEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public string SONumber { get; set; }
        public int SIRO { get; set; }
        public int mstBAPSTypeID { get; set; }
        public int Term { get; set; }
        public int? mstARActivityStatusID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
    }
}
