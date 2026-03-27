using ARSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwDocumentInvoiceChecklist", Schema = "dbo")]
    public class vwDocumentInvoiceChecklist : ITenantAwareEntity, IAuditableEntity
    {
        public long? ID { get; set; }
        //public string? InvoiceNumber { get; set; }
        public long trxInvoiceID { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentName { get; set; }

        public bool? IsCheckedARData { get; set; }
        public bool? IsReceivedARCollection { get; set; }

        public string? RemarkARCollection { get; set; }

        //public string? FilePath { get; set; }

        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
