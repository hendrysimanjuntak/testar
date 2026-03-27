using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstRACustomerInvoice", Schema = "dbo")]
    public class mstRACustomerInvoice
    {
        [Key]
        public int ID { get; set; }

        public int MstRAInvoiceTypeID { get; set; }

        [MaxLength(10)]
        public string CustomerID { get; set; }

        [MaxLength(10)]
        public string CompanyID { get; set; }

        public int? ProductID { get; set; }

        public bool? IsActive { get; set; }

        public int? MstRARoleActivityID { get; set; }

        [MaxLength(20)]
        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [MaxLength(20)]
        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
