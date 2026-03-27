using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom
{
    public class vmFTTHReconTelkomPreview
    {
        public long ID { get; set; }
        public string DocumentNumber { get; set; }
        public string SONumber { get; set; }
        public string SiteIDCustomer { get; set; }
        public string SiteNameCustomer { get; set; }
        public string Siro { get; set; }
        public int Term { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? BaseLeaseDate { get; set; }
        public decimal? ServicePrice { get; set; }
        public decimal? InflationAmount { get; set; }
        public decimal? AdditionalAmount { get; set; }
        public decimal? Amount { get; set; }
        public string ValidationStatus { get; set; }
        public string? ValidationMessage { get; set; }
        [NotMapped]
        public bool IsValid => ValidationStatus == "VALID";
        public string? WOID { get; set; }
        public bool? Success { get; set; }
        public string? Message { get; set; }
    }
}
