using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstPaymentBank", Schema = "dbo")]
    public class mstPaymentBank : IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public string? CompanyID { get; set; }

        public string? AccountID { get; set; }

        public string? AccountName { get; set; }

        public string? AccountNumber { get; set; }

        public string? BankGroupID { get; set; }

        public string? Address { get; set; }

        public string? Currency { get; set; }

        public bool? IsActive { get; set; }

        public int? mstPaymentCodeID { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
