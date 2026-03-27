using ARSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRABAPS")]
    public class trxRABAPS : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long? trxRABAPSValidationID { get; set; }

        [StringLength(100)]
        public string? BAPSNumber { get; set; }

        //[StringLength(30)]
        //public string? SONumber { get; set; }

        //public int? SIRO { get; set; }

        //public int? MstBAPSTypeID { get; set; }

        public string? SiteIDCustomer { get; set; }
        public string? SiteNameCustomer { get; set; }

        public int? mstBAPSPowerTypeID { get; set; }

        //public int? mstCustomerInvoiceID { get; set; }

        //public int? mstCompanyInvoiceID { get; set; }

        public DateTime? BAPSDate { get; set; }

        public DateTime? StartFreeRent { get; set; }

        public DateTime? EndFreeRent { get; set; }

        //[StringLength(100)]
        //public string? BAPSNo { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        [StringLength(255)]
        public string? Remark { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
