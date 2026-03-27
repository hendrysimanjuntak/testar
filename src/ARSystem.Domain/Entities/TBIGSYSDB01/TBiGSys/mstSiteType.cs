using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("mstSiteType", Schema = "dbo")]
    public class mstSiteType
    {
        [Key]
        [StringLength(5)]
        public string SiteTypeID { get; set; }

        [StringLength(100)]
        public string SiteType { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        [StringLength(20)]
        public string CreatedBy { get; set; }
    }
}
