using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstCustomerRegional", Schema = "dbo")]
    public class mstCustomerRegional
    {
        [Key]
        public string CustomerID { get; set; } = null!;

        public string CustomerRegionID { get; set; } = null!;

        public string? CustomerRegion { get; set; }

        public string? CustomerDesc { get; set; }

        public string? Address1 { get; set; }

        public string? Address2 { get; set; }

        public string? Address3 { get; set; }

        public string? Npp { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
