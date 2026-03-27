namespace ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.ReconcileInput
{
    public class dtGridReconcileInput : DataTablesRequest
    {
        // =========================
        // Company / Customer
        // =========================
        public string? CompanyInv { get; set; }
        public string? CustomerInv { get; set; }

        // =========================
        // Reconcile & BAPS
        // =========================
        public string? BAPSType { get; set; }
        public int? Batch { get; set; }
        public int? ReconcileStatus { get; set; }

        // =========================
        // Period
        // =========================
        public int? RecurringYear { get; set; }
        public int? Quarter { get; set; }
        public int? ProductType { get; set; }

        // =========================
        // Invoice Period Filter
        // =========================
        public DateTime? StartInvDate { get; set; }
        public DateTime? EndInvDate { get; set; }

        // =========================
        // Reconcile Period Filter
        // =========================
        public DateTime? StartRecDate { get; set; }
        public DateTime? EndRecDate { get; set; }
    }

}
