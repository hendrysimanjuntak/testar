using ARSystem.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("logARActivityHistory")]
    public class logARActivityHistory : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long? logARActivityID { get; set; }
        public long? trxARSONumberGroupID { get; set; }
        public long? trxInvoiceID { get; set; }
        public string? Remark { get; set; }
        public int? mstARActivityStatusID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}