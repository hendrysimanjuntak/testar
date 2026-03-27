using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstInvoiceTermType", Schema = "dbo")]
    public class mstInvoiceTermType : IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }   

        [StringLength(100)]
        public string? Description { get; set; }
        public bool? IsActive { get; set; }   
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }   
        public string? UpdatedBy { get; set; }  
        public DateTime? UpdatedDate { get; set; }  
    }
}
