using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFTTHReconLog", Schema = "dbo")]
    public class trxFTTHReconLog
    {
        [Key]
        public long ID { get; set; }
        public long HeaderID { get; set; }
        public int? mstRAFTTHStatusID { get; set; }
        public string? Remarks { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}