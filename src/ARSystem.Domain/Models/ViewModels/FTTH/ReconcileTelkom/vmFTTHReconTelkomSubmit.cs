using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom
{
    public class vmFTTHReconTelkomSubmit
    {
        public ReconHeaderVM? Header { get; set; }
        public List<ReconDetailVM>? Details { get; set; }
    }

    public class ReconHeaderVM
    {
        public long? ID { get; set; }
        public string? DocumentNumber { get; set; }
        public string? SubmissionType { get; set; }   // OTC / MRC
        public string? Status { get; set; }            // Draft / Validated / Submitted / Returned
        public int? Term { get; set; }
        public string? CustomerInvoiceID { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public DateTime StartInvoiceDate { get; set; }
        public DateTime EndInvoiceDate { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public int? TotalValidatedRow { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? ReturnCategoryID { get; set; }
        public string? ReturnRemark { get; set; }
        public string? UploadRemark { get; set; }
        public IFormFile? FileSONumber { get; set; }
        public IFormFile? FileAttachment { get; set; }
    }

    public class ReconDetailVM
    {
        public string? DocumentNumber { get; set; }
        public string? SONumber { get; set; }
        public string? WOID { get; set; }
        public string? SiteIDCustomer { get; set; }
        public string? SiteNameCustomer { get; set; }
        public int? RegionalID { get; set; }
        public string? RegionalName { get; set; }
        public int? ProvinceID { get; set; }
        public string? ProvinceName { get; set; }
        public int? CityID { get; set; }
        public string? CityName { get; set; }
        public int? Siro { get; set; }
        public int? Term { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? BaseLeaseDate { get; set; }
        public decimal? ServicePrice { get; set; }
        public decimal? InflationAmount { get; set; }
        public decimal? AdditionalAmount { get; set; }
        public decimal? Amount { get; set; }
        public string? ValidationStatus { get; set; }
        public string? ValidationMessage { get; set; }
    }
}