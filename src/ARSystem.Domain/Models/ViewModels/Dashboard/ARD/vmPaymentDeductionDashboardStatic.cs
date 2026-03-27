namespace ARSystem.Domain.Models.ViewModels.Dashboard.ARD
{
    public class vmPaymentDeductionDashboardStatic
    {
        public List<int>? GroupDeploymentNumber { get; set; }
        public int RFSSubmitted { get; set; }
        public int RFSReceived { get; set; }
        public int RFSRejected { get; set; }
        public int RFSTotalRequest { get; set; }
    }
}
