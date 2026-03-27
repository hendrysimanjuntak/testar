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
    [Table("vwRABAPSValidationBulkyEditDetail", Schema = "dbo")]
    public class vwRABAPSValidationBulkyEditDetail : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public long ID { get; set; }
        public string? SONumber { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? BAPSDate { get; set; }
        public string? BAPSNumber { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? Remark { get; set; }
        public int? mstRAInvoiceTermTypeID { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CustomerInvoiceID { get; set; }
        public DateTime? FirstInvoiceStartDate { get; set; }
        public DateTime? FirstInvoiceEndDate { get; set; }
        public string? BaseLeaseCurrency { get; set; }
        public decimal? BaseLeasePrice { get; set; }
        public string? ServiceCurrency { get; set; }
        public decimal? ServicePrice { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
