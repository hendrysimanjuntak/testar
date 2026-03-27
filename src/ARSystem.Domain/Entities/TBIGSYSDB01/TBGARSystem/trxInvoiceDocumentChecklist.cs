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
    [Table("trxInvoiceDocumentChecklist", Schema = "dbo")]
    public class trxInvoiceDocumentChecklist : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long? trxInvoiceID { get; set; }

        public long? mstDocumentInvoiceID { get; set; }

        public bool? IsCheckedARData { get; set; }

        public bool? IsReceivedARCollection { get; set; }

        public string? RemarkARCollection { get; set; }

        //public DateTime? ChecklistDateARData { get; set; }

        //public DateTime? ChecklistDateARCollection { get; set; }

        public int? MstCompanyGroupID { get; set; }

        public int? MstCompanyID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
