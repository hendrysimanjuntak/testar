using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwApprovalExceptionSONumbExceptionDetail", Schema = "dbo")]
    public class vwApprovalExceptionSONumbExceptionDetail
    {
        [Key]
        public int ID { get; set; }
        public int SONumbExceptionID { get; set; }
        public string SONumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public DateTime? DismantleDate { get; set; }
        public string? Remarks { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
    }
}
