using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxReceiveDocumentBAUK", Schema = "dbo")]
    public class trxReceiveDocumentBAUK
    {
        [Key]
        public long ID { get; set; }

        //public DateTime? BaukSubmitBySystem { get; set; } ga ke pake di prod

        [StringLength(20)]
        public string? SONumber { get; set; }

        [StringLength(20)]
        public string? SiteID { get; set; }

        //[StringLength(255)]
        //public string? SiteName { get; set; } ga perlu

        [StringLength(100)]
        public string? CustomerName { get; set; }

        [StringLength(150)]
        public string? Remarks { get; set; }

        [StringLength(50)]
        public string? StatusDocument { get; set; }

        [StringLength(50)]
        public string? PICReceive { get; set; }

        public DateTime? ReceiveDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

    }
}
