using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwFTTHReconTelkom", Schema = "dbo")]
    public class vwFTTHReconTelkom
    {
        [Key]
        public string SONumber { get; set; } = null!;
        public int ProductID { get; set; }
        public string CompanyID { get; set; } = null!;
        public string CustomerID { get; set; } = null!;
        public string WOID { get; set; } = null!;
        public string CustomerWOID { get; set; } = null!;
        public string HomepassID { get; set; } = null!;
        public DateTime? InstallationDate { get; set; }
        public DateTime? WOCompleteDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}