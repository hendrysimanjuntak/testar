using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("mstCustomer", Schema = "dbo")]
    public class mstCustomer
    {
        [Key]
        [StringLength(10)]
        public string CustomerID { get; set; }

        [StringLength(3)]
        public string CustomerCode { get; set; }

        [StringLength(100)]
        public string CustomerName { get; set; }

        [StringLength(100)]
        public string CompanyName { get; set; }

        [StringLength(255)]
        public string? Address1 { get; set; }

        [StringLength(255)]
        public string? Address2 { get; set; }

        [StringLength(255)]
        public string? Address3 { get; set; }

        [StringLength(100)]
        public string? NPWP { get; set; }

        public bool? IsTelco { get; set; }

        public bool? IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        [StringLength(20)]
        public string CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string? UpdatedBy { get; set; }

        [StringLength(2)]
        public string? TitleKkey { get; set; }

        public DateTime? FoundationDate { get; set; }

        [StringLength(6)]
        public string? PostlCode { get; set; }

        [StringLength(2)]
        public string? Country { get; set; }

        [StringLength(50)]
        public string? City { get; set; }

        [StringLength(12)]
        public string? Tlp { get; set; }

        [StringLength(10)]
        public string? ExtNumber { get; set; }

        [StringLength(50)]
        public string? Email { get; set; }

        public bool? IsTrial { get; set; }
    }
}
