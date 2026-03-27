namespace ARSystem.Domain.Models.ViewModels.FIN.BAPSReceiveFTTH
{
    public class vmBAPSReceiveFTTHGrid
    {
        public long? ID { get; set; }
        public string? CompanyID { get; set; }
        public string? CustomerID { get; set; }
        public int? SourceDataID { get; set; }
        public string? BAPSType { get; set; }
        public string? StartRASubmitDate { get; set; }
        public string? EndRASubmitDate { get; set; }
        public string? DocumentNumber { get; set; }
        public string? StartInvoicePeriod { get; set; }
        public string? EndInvoicePeriod { get; set; }
        public decimal? Amount { get; set; }
        public int? TotalSONumb { get; set; }
        public bool? IsSONumb { get; set; }
        public string? StartReceivedDate { get; set; }
        public string? EndReceivedDate { get; set; }
    }
}
