using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Enums.ARD.Invoices.TaxInvoice
{
    public static class WorkflowAction
    {
        public const string Create = "CREATE";
        public const string Edit = "EDIT";
        public const string Approve = "APPROVE";
        public const string Reject = "REJECT";
        public const string Resubmit = "RESUBMIT";
    }

    public static class LogDecision
    {
        public const string Submit = "Submit";
        public const string Edit = "Update";
        public const string Approve = "Approve";
        public const string Reject = "Reject";
        public const string Resubmit = "Resubmit";
    }

    public static class LogMessage
    {
        public const string Submit = "Submit Tax Invoice";
        public const string Edit = "Edit Tax Invoice";
        public const string Approve = "Approved By Dept. Head";
        public const string Reject = "Rejected By Dept. Head";
        public const string Resubmit = "Resubmit Edit Tax Invoice";
    }

    public enum TaxInvoiceStatus
    {
        [Description("Tax Created")]
        TaxCreated = 1,

        [Description("Edit Tax Requested - Waiting for Approval Dept. Head")]
        WaitingApprovalDeptHead = 2,

        [Description("Edit Tax Approved")]
        TaxApproved = 3,

        [Description("Edit Tax Rejected - Waiting Resubmit Tax Invoice")]
        TaxRejected = 4
    }

}
