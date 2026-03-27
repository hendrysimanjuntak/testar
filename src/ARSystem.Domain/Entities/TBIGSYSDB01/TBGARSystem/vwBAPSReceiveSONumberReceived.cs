using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwBAPSReceiveSONumberReceived", Schema = "dbo")]
    public class vwBAPSReceiveSONumberReceived
    {
        [Key]
        public long ID { get; set; }
        public long logARActivityID { get; set; }
        public long trxRABAPSValidationID { get; set; }
        public string? SONumber { get; set; }
        public string? SiteIDCustomer { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public string? CompanyID { get; set; }
        public string? CustomerID { get; set; }
        public string? Product { get; set; }
        public string? BapsType { get; set; }
        public string? PowerType { get; set; }
        public int? LengthFO { get; set; }
        public string? BAPSNumber { get; set; }
        public string? PONumber { get; set; }
        public string? mstCompanyInvoiceID { get; set; }
        public string? mstCustomerInvoiceID { get; set; }
        public string? InvoiceType { get; set; }
        public string? InvoiceTermType { get; set; }
        public DateTime? StartDateInvoice { get; set; }
        public DateTime? EndDateInvoice { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? DismantleDate { get; set; }
        public DateTime? SubmitRTIDate { get; set; }
        public string? PPHType { get; set; }
        public bool? IsLossPPN { get; set; }
        public string? Currency { get; set; }
        public decimal? BasicPrice { get; set; }
        public decimal? MaintenancePrice { get; set; }
        public decimal? Amount { get; set; }
        public decimal? PPNAmount { get; set; }
        public decimal? LossPPNAmount { get; set; }
        public string? StatusEquipment { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public string? BaseLeaseCurrency { get; set; }
        public string? ServiceCurrency { get; set; }
        public decimal? ServicePrice { get; set; }
    }
}
