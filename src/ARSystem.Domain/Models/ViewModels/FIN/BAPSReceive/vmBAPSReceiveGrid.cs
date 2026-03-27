namespace ARSystem.Domain.Models.ViewModels.FIN.BAPSReceive
{
    public class vmBAPSReceiveGrid
    {
        public long? ID { get; set; }
        public long? logARActivityID { get; set; }
        public long? trxRABAPSValidationID { get; set; }
        public List<string> SONumberList { get; set; }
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
        public string? StartDateInvoice { get; set; }
        public string? EndDateInvoice { get; set; }
        public string? StartLeaseDate { get; set; }
        public string? EndLeaseDate { get; set; }
        public string? DismantleDate { get; set; }
        public string? SubmitRTIStartDate { get; set; }
        public string? SubmitRTIEndDate { get; set; }
        public string? SubmitRTIDate { get; set; }
        public string? PPHType { get; set; }
        public bool? IsLossPPN { get; set; }
        public string? Currency { get; set; }
        public decimal? BasicPrice { get; set; }
        public decimal? MaintenancePrice { get; set; }
        public decimal? Amount { get; set; }
        public decimal? PPNAmount { get; set; }
        public decimal? LossPPNAmount { get; set; }
        public string? StatusEquipment { get; set; }
        public string? SourceData { get; set; }
        public string? ErrorMessage { get; set; }
        public bool? IsFOC { get; set; }
        public string? ReceivedStartDate { get; set; }
        public string? ReceivedEndDate { get; set; }
    }
}
