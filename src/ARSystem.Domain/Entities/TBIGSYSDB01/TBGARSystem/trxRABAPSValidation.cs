using ARSystem.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRABAPSValidation")]
    public class trxRABAPSValidation : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long? logARActivityID { get; set; }
        public long? trxARSONumberGroupID { get; set; }

        //[StringLength(30)]
        //public string SONumber { get; set; }

        //public int? SIRO { get; set; }

        //public int? MstBAPSTypeID { get; set; }

        public int? ProductID { get; set; }

        public string? CustomerID { get; set; }

        public string? CompanyID { get; set; }

        public int? STIPID { get; set; }

        public string? SiteID { get; set; }

        //public int? mstARActivityStatusID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
