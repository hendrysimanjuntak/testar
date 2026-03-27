namespace ARSystem.Web.Areas.Accounting.Models.RAS.StopAccrue
{
    public class StopAccrueSONumberDetailDTO
    {
        public int TrxStopAccrueID { get; set; }
        public string RequestNumber { get; set; }
        public int StatusID { get; set; }
        public string SONumber { get; set; }
        public int SubmissionTypeID { get; set; }
        public string SubmissionType { get; set; }
        public string RequestRemarks { get; set; }
        public string SiteID { get; set; }
        public string SiteName { get; set; }
        public string CompanyID { get; set; }
        public string Company { get; set; }
        public string CustomerID { get; set; }
        public string Customer { get; set; }
        public string Product { get; set; }
        public DateTime? RFIDate { get; set; }
        public int? CategoryCaseID { get; set; }
        public string CategoryCase { get; set; }
        public int? DetailCaseID { get; set; }
        public string DetailCase { get; set; }
        public string PICDivision { get; set; }
        public string Division { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public decimal? RevenueAmount { get; set; }
        public decimal? AdjustmentRevenue { get; set; }
        public decimal? CapexAmount { get; set; }
        public decimal? CompensationAmount { get; set; }
        public string ActivityOwner { get; set; }
    }
}
