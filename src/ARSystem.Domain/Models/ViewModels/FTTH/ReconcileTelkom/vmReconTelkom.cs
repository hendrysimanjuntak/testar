namespace ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom
{
    public class vmReconTelkom
    {
        public long? ID { get; set; }
        public string? SubmissionType { get; set; }
        public string? Status { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? SubmittedDateFrom { get; set; }
        public DateTime? SubmittedDateTo { get; set; }
        public DateTime? InvoiceStartPeriod { get; set; }
        public DateTime? InvoiceEndPeriod { get; set; }
    }
}