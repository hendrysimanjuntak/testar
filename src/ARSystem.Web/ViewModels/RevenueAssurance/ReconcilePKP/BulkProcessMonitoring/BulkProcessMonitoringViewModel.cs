using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Web.ViewModels.RevenueAssurance.ReconcilePKP.BulkProcessMonitoring
{
    public class BulkProcessMonitoringViewModel
    {
        public string? RequestNumber { get; set; }
        public string? RequestDateString { get; set; }
        public string? StatusProcessName { get; set; }
        public TimeSpan? LastDuration { get; set; }
        public List<mstRABulkTransactionDynamicColumn>? DynamicColumnsList { get; set; }
        public vwRABulkTransactionReconcilePKPDetail? ColumnDataReconcilePKP { get; set; }
    }
}
