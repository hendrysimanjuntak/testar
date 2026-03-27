using ARSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstDocumentInvoice", Schema = "dbo")]
    public class mstDocumentInvoice : IAuditableEntity
    {
        [Key]
        public long ID { get; set; }

        [StringLength(20)]
        public string? CustomerID { get; set; }

        [StringLength(100)]
        public string? DocumentName { get; set; }

        [StringLength(50)]
        public string? DocumentType { get; set; }

        public bool? IsActiveARData { get; set; }

        public bool? IsActiveARCollection { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(30)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(30)]
        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
