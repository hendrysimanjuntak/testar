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
    [Table("trxRAFirstInvoice", Schema = "dbo")]
    public class trxRAFirstInvoice : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long? trxRABAPSValidationID { get; set; }
        public int? mstRAInvoiceTermTypeID { get; set; }
        public string? mstCompanyInvoiceID { get; set; }
        public string? mstCustomerInvoiceID { get; set; }
        public DateTime? FirstInvoiceStartDate { get; set; }
        public DateTime? FirstInvoiceEndDate { get; set; }
        public string? RequestNumberBasic { get; set; }
        public string? RequestNumberOM { get; set; }
        public DateTime? OASignDate { get; set; }
        public string? OANumber { get; set; }
        public string? BaseLeaseCurrency { get; set; }
        public string? BaseLeaseFOCurrency { get; set; }
        public decimal? BaseLeasePrice { get; set; }
        public decimal? BaseLeasePriceFO { get; set; }
        public int? DistanceCommercial { get; set; }
        public string? ServiceCurrency { get; set; }
        public decimal? ServicePrice { get; set; }
        public bool? InstallationFee { get; set; }
        public decimal? InstallationAmount { get; set; }
        public bool? ProrateFormulation { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
