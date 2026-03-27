namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class StopAccrueSONumberDetailDTO
    {
        public int TrxStopAccrueID { get; set; }
        public string RequestNumber { get; set; }
        public string RequestorID { get; set; }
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
        public DateTime? EndBapsDate { get; set; }
        public int? TrxStopAccrueCriteriaID { get; set; }
        public int? CategoryCaseID { get; set; }
        public string CategoryCase { get; set; }
        public string CaseRemarks { get; set; }
        public string RiskMitigation { get; set; }
        public string ActivityPlan { get; set; }
        public int? DetailCaseID { get; set; }
        public string DetailCase { get; set; }
        public string PICDivision { get; set; }
        public string Division { get; set; }
        public string CriteriaRemarks { get; set; }
        public DateTime? SACEffectiveDate { get; set; }
        public DateTime? ADJStartEffectiveDate { get; set; }
        public DateTime? ADJEndEffectiveDate { get; set; }
        public DateTime? HACStartEffectiveDate { get; set; }
        public DateTime? HACEndEffectiveDate { get; set; }
        public DateTime? DismantleDate { get; set; }
        public decimal? RevenueAmount { get; set; }
        public decimal? AdjustmentRevenue { get; set; }
        public decimal? CapexAmount { get; set; }
        public decimal? CompensationAmount { get; set; }
        public string ActivityOwnerID { get; set; }
        public string ActivityOwnerName { get; set; }
        public string FilePath { get; set; }
        public int RemainingLT { get; set; }
        public int RemainingApproval { get; set; }
        public string TenantTypeCategory { get; set; }
        public bool? IsChange { get; set; }
    }
}
