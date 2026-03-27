using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{

    [Table("trxSONumbExceptionDetail", Schema = "dbo")]
    public class trxSONumbExceptionDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public int SONumbExceptionID { get; set; }
        public string SONumber { get; set; }
        public DateTime? DismantleDate { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
