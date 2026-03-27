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
    [Table("vwRABAPSValidationEditDetail", Schema = "dbo")]
    public class vwRABAPSValidationEditDetail : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public long ID { get; set; }

        [StringLength(30)]
        public string? SONumber { get; set; }

        [StringLength(20)]
        public string? CompanyID { get; set; }

        [StringLength(50)]
        public string? SiteID { get; set; }

        [StringLength(100)]
        public string? STIPCategory { get; set; }

        [StringLength(50)]
        public string? CompanyName { get; set; }

        [StringLength(100)]
        public string? Product { get; set; }

        public int? ProductID { get; set; }

        public string? CustomerID { get; set; }

        [StringLength(255)]
        public string? SiteName { get; set; }

        public int? FOLength { get; set; }

        public int? BAPSTypeID { get; set; }

        [StringLength(50)]
        public string? SiteIDCustomer { get; set; }

        public DateTime? StartLeaseDate { get; set; }

        public DateTime? StartFreeRent { get; set; }

        public DateTime? BAPSDate { get; set; }

        public string? Remark { get; set; }

        public int? SIRO { get; set; }
        public int? STIPID { get; set; }

        [StringLength(100)]
        public string? SiteNameCustomer { get; set; }

        public DateTime? EndLeaseDate { get; set; }

        public DateTime? EndFreeRent { get; set; }

        [StringLength(100)]
        public string? BAPSNumber { get; set; }

        public int? mstRAInvoiceTermTypeID { get; set; }

        [StringLength(100)]
        public string? InvoiceTermType { get; set; }

        public string? CompanyInvoiceID { get; set; }

        public DateTime? FirstInvoiceStartDate { get; set; }

        [StringLength(100)]
        public string? RequestNumberBasic { get; set; }

        public DateTime? OASignDate { get; set; }

        [StringLength(6)]
        public string? BaseLeaseCurrency { get; set; }

        [StringLength(6)]
        public string? BaseLeaseFOCurrency { get; set; }

        [StringLength(6)]
        public string? ServiceCurrency { get; set; }

        public bool? InstallationFee { get; set; }

        public decimal? InstallationAmount { get; set; }

        public bool? ProrateFormulation { get; set; }

        public string? CustomerInvoiceID { get; set; }

        public DateTime? FirstInvoiceEndDate { get; set; }

        [StringLength(100)]
        public string? RequestNumberOM { get; set; }

        [StringLength(100)]
        public string? OANumber { get; set; }

        public decimal? BaseLeasePrice { get; set; }

        public decimal? BaseLeasePriceFO { get; set; }

        public decimal? ServicePrice { get; set; }

        public int? DistanceCommercial { get; set; }

        public decimal? TotalAmount { get; set; }
        public string? BAUKNumber { get; set; }
        public DateTime? BAUKDate { get; set; }

        public string? FileName { get; set; }
        public string? FilePath { get; set; }

        public int? MstCompanyGroupID { get; set; }

        public int? MstCompanyID { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(30)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(30)]
        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
