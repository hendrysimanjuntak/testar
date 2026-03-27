using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("mstTenant", Schema = "dbo")]
    public class mstTenant
    {
        [Key]
        [StringLength(30)]
        public string TenantID { get; set; }

        [StringLength(15)]
        public string SiteID { get; set; }

        [StringLength(20)]
        public string CustomerID { get; set; }

        [StringLength(50)]
        public string CustomerSiteID { get; set; }

        [StringLength(100)]
        public string CustomerSiteName { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(20)]
        public string CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string UpdatedBy { get; set; }
    }
}
