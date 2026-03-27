using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("mstCurrency", Schema = "dbo")]
    public class mstCurrency
    {
        [Key]
        public int ID { get; set; }

        [StringLength(5)]
        public string CurrencyCode { get; set; }

        [StringLength(50)]
        public string Currency { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        [StringLength(20)]
        public string CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string? UpdatedBy { get; set; }

    }
}
