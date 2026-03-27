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
    [Table("vwRABapsValidationDetail", Schema = "dbo")]
    public class vwRABapsValidationDetail : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public long ID { get; set; }
        public long? TrxARSONumberGroupID { get; set; }
        public string? SONumber { get; set; }
        public string? CompanyName { get; set; }
        public string CustomerID { get; set; }
        public string? ProductType { get; set; }
        public string? SiteIDTBG { get; set; }
        public string? SiteName { get; set; }
        public string? STIPCategory { get; set; }
        public string? BapsType { get; set; }
        public string? SiteIDCustomer { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? StartFreeRent { get; set; }
        public DateTime? BAPSDate { get; set; }
        public string? DocumentBAPS { get; set; }
        public int? SIRO { get; set; }
        public string? CustomerSiteName { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? EndFreeRent { get; set; }
        public string? BAPSNumber { get; set; }
        public string? Remark { get; set; }
        public int? MstRAInvoiceTermTypeID { get; set; }
        public string? InvoiceTermType { get; set; }
        public string? MstCompanyInvoiceID { get; set; }
        public DateTime? FirstInvoiceStartDate { get; set; }
        public string? RequestNumberBasic { get; set; }
        public string? BaseLeaseCurrency { get; set; }
        public string? ServiceCurrency { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? MstCustomerInvoiceID { get; set; }
        public DateTime? FirstInvoiceEndDate { get; set; }
        public string? RequestNumberOM { get; set; }
        public decimal? BaseLeasePrice { get; set; }
        public decimal? ServicePrice { get; set; }
        public decimal? CustomTotalAmount { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
