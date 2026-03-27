using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwNewBAPSCheckingDocumentList", Schema = "dbo")]
    public class vwNewBAPSCheckingDocumentList
    {
        [Key]
        public int? ID { get; set; }
        public string? DocName { get; set; }
        public bool? CheckedProject { get; set; }
        public string? Remarks { get; set; }
        public string? LinkFile { get; set; }
        public string? FileName { get; set; }
        public string? SiteID { get; set; }
        public string? CustomerID { get; set; }
        public string? SONumber { get; set; }
        public bool? IsLegacy { get; set; }
    }
}
