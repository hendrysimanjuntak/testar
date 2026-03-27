using ARSystem.Application.DTOs.FIN.ARPayment;
using ARSystem.Application.Services.Modules.FIN.ARR.ARPayment;
using ARSystem.Domain.Models;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment
{
    public interface IARPaymentInvoiceCollector
    {
        Task<InvoiceCollectionResult> CollectAndValidateInvoices(
            DataTable table,
            BackgroundRunContext contextData,
            CancellationToken cancellationToken,
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int readExcelProgress,
            int collectInvoiceProgress,
            int dbCheckProgress);
    }
}