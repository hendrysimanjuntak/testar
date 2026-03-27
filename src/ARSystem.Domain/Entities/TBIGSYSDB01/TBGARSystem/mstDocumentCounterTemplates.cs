using ARSystem.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstDocumentCounterTemplates", Schema = "dbo")]
    public class mstDocumentCounterTemplates : IAuditableEntity
    {
        [Key]
        public int ID { get; set; }
        public string DocCode { get; set; }
        public string FormatString { get; set; }
        public string ResetRule { get; set; }
        public string Description { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
