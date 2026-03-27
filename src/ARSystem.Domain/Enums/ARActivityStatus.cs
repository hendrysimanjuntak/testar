using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Enums
{
    public enum ARActivityStatus
    {
        ReadyToProcessBAUKReview = 1,
        ApprovedBAUKReview = 2,
        RejectedBAUKReview = 3,
        WaitingAmountApproval = 4,
        SubmitedBAPSValidation = 5,
        RejectedAmountApproval = 6,
        RejectedFinance = 7,
        ReceivedBAPS = 8,
        PrintedByARData = 9,
        WaitingForARCollectionVerification = 10,
        WaitingGRorSAP = 11,
        ReceivedByARCollection = 12,
        RejectedByARCollection = 13,
        CreatedInvoice = 14,
        CNInvoiceARData = 15,
        ReceiptUploadedByARCollection = 16,
        CNInvoiceByARCollection = 17
    }
}
