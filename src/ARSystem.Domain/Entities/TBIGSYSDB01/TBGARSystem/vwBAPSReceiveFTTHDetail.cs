using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwBAPSReceiveFTTHDetail", Schema = "dbo")]
    public class vwBAPSReceiveFTTHDetail
    {
        [Key]
        public long? ID { get; set; }
        public string? SoNumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public string? SiteIDCustomer { get; set; }

        public string? CompanyID { get; set; }
        public string? CustomerID { get; set; }
        public string? ProductType { get; set; }
        public string? BAPSType { get; set; }
        public string? PowerType { get; set; }

        public int? LengthFO { get; set; }

        public string? BAPSNumber { get; set; }
        public string? PONumber { get; set; }

        public string? CompanyInvoice { get; set; }
        public string? CustomerInvoice { get; set; }
        public string? InvoiceType { get; set; }
        public string? InvoiceTermType { get; set; }

        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? DismantleDate { get; set; }
        public DateTime? SubmitRTIDate { get; set; }

        public string? PPHType { get; set; }
        public bool? IsLossPPN { get; set; }

        public string? BaseLeaseCurrency { get; set; }
        public decimal? BaseLeasePrice { get; set; }
        public string? ServiceCurrency { get; set; }
        public decimal? ServicePrice { get; set; }

        public decimal? TotalAmount { get; set; }
        public decimal? PPNAmount { get; set; }
        public decimal? LossPPNAmount { get; set; }

        public string? EquipmentStatus { get; set; }
    }
}
