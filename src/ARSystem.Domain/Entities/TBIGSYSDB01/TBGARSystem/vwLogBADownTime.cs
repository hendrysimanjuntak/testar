using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwLogBADownTime", Schema = "dbo")]
    public class vwLogBADownTime
    {
        [Key]
        public int? ID { get; set; }
        public int? trxBADownTimeID { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? Remarks { get; set; }
        public string? RequestNumber { get; set; }
    }
}
