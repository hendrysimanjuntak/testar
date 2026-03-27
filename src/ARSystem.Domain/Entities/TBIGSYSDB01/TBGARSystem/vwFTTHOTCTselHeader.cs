using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwFTTHOTCTselHeader", Schema = "dbo")]
    public class vwFTTHOTCTselHeader
    {
        [Key]
        public long ID { get; set; }
        public string Status { get; set; }
        public string RequestNumber { get; set; }
        public string CompanyInvoice { get; set; }
        public string TotalSONumber { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string SubmittedBy { get; set; }
    }

}

