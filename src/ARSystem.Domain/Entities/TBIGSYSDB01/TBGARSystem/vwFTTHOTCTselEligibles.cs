using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwFTTHOTCTselEligibles", Schema = "dbo")]
    public class vwFTTHOTCTselEligibles
    {
        [Key]
        public string SONumber { get; set; }

        public int? ProductID { get; set; }

        public string CompanyID { get; set; }

        public string CustomerID { get; set; }

        public string WOID { get; set; }

        public string CustomerWOID { get; set; }

        public string HomepassID { get; set; }

        public DateTime? InstallationDate { get; set; }

        public DateTime? WOCompleteDate { get; set; }
    }

}

