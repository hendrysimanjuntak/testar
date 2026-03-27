using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwReceiptDateFromCustomer", Schema = "dbo")]
    public class vwReceiptDateFromCustomer
    {
        [Key]
        public long? ID { get; set; } 

        public string? InvoiceNumber { get; set; }

        public string? CompanyInvoice { get; set; }

        public string? CustomerInvoice { get; set; }

        public DateTime? ChecklistByARCollectionDate { get; set; }

        public DateTime? ReceiptDate { get; set; }

        public DateTime? SubmitToCustomerDate { get; set; }

        public DateTime? ReceiptDateFromCustomer { get; set; }

        public int? Days { get; set; }

        public DateOnly? UploadedDate { get; set; }

        public string? UploadedBy { get; set; }

        public int? MstCompanyGroupID { get; set; }

        public int? MstCompanyID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
