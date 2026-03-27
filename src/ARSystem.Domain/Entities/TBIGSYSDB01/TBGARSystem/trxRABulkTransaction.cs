using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRABulkTransaction", Schema = "dbo")]
    public class trxRABulkTransaction : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        [StringLength(50)]
        public string RequestNumber { get; set; }

        [Required]
        public DateTime RequestDate { get; set; }

        [Required]
        [StringLength(100)]
        public string Requestor { get; set; }

        [StringLength(50)]
        public string DepartmentCode { get; set; }

        [Required]
        public int mstRABulkTransactionModuleID { get; set; }

        [Required]
        public int mstRABulkTransactionStatusProcessID { get; set; }

        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }

        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }

    }
}
