using ARSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces
{

    public interface IBackgroundProcessLogger
    {
        Task<long> StartAsync(
            string jobName,
            string referenceId,
            BackgroundRunContext context);

        Task UpdateProgressAsync(
             long jobId,
             int progress,
             string message, BackgroundRunContext context);

        Task CompleteAsync(
            long jobId, 
            BackgroundRunContext context, 
            string message = null);

        Task FailAsync(long jobId, Exception ex, BackgroundRunContext context);
    }

}
