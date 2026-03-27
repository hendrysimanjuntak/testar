using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFTTHOTCTselLog", Schema = "dbo")]
    public class trxFTTHOTCTselLog
    {
        [Key]
        public long ID { get; set; }

        public long HeaderID { get; set; }

        public string Activity { get; set; }

        public string Remarks { get; set; }

        public DateTime ActivityDate { get; set; }

        public string ActivityOwner { get; set; }
    }
}
