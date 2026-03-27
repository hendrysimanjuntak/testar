using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{

    [Table("trxInvoiceTower", Schema = "dbo")]
    public class trxInvoiceTower : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long? trxInvoiceID { get; set; }
        public long? trxARSONumberGroupID { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? MstCompanyGroupID { get; set; }

        public int? MstCompanyID { get; set; }

        public DateTime? CreatedDate { get; set; }

        [MaxLength(30)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(30)]
        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }

    }
}
