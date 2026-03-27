using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{

    [Table("idxRACustomerInvoice")]
    public class idxRACustomerInvoice
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public int? MstRAInvoiceTypeID { get; set; }

        public int? CustomerID { get; set; }

        public int? CompanyID { get; set; }

        public int? MstRARoleActivity { get; set; }

        public int? ProductID { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(30)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(30)]
        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
