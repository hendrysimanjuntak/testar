using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxReconcile", Schema = "dbo")]
    public class trxReconcile : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public int? mstBapsID { get; set; }

        public long? mstRAScheduleID { get; set; }

        public int? mstBAPSRecurringID { get; set; }

        [StringLength(100)]
        public string? BAPSNumber { get; set; }

        [StringLength(100)]
        public string? CustomerMLANumber { get; set; }

        [StringLength(50)]
        public string? CustomerSiteID { get; set; }

        [StringLength(150)]
        public string? CustomerSiteName { get; set; }

        [StringLength(100)]
        public string? CompanyInvoice { get; set; }

        public int? Year { get; set; }

        public int? Term { get; set; }

        public int? Quartal { get; set; }

        [Column(TypeName = "date")]
        public DateTime? StartInvoiceDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? EndInvoiceDate { get; set; }

        public int? mstRAActivityID { get; set; }

        public int? mstRABoqID { get; set; }

        public long? trxRAPurchaseOrderID { get; set; }

        [Column(TypeName = "numeric(13,2)")]
        public decimal? AmountIDR { get; set; }

        [Column(TypeName = "numeric(13,2)")]
        public decimal? AmountUSD { get; set; }

        public DateTime? ReconcileDate { get; set; }

        public int? trxRARTIID { get; set; }

        public int? DocumentID { get; set; }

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
