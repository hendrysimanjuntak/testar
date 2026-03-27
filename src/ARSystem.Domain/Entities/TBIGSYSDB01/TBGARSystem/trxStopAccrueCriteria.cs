using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxStopAccrueCriteria", Schema = "dbo")]
    public class trxStopAccrueCriteria : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public int TrxStopAccrueID { get; set; }
        public int? MstStopAccrueCategoryCaseID { get; set; }
        public int? MstStopAccrueDetailCaseID { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string Remarks { get; set; }
        public DateTime? StartEffectiveDate { get; set; }
        public DateTime? EndEffectiveDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public string? RiskMitigation { get; set; }
        public string? ActivityPlan { get; set; }
        public bool? IsChange { get; set; }
    }
}
