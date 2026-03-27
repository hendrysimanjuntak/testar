using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwLogHoldUnhold", Schema = "dbo")]
    public class vwLogHoldUnhold
    {
        [Key]
        public int? ID { get; set; }
        public int? trxHoldUndolID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? Remarks { get; set; }
        public string? Activity { get; set; }
        public string? ReqType { get; set; }
    }
}
