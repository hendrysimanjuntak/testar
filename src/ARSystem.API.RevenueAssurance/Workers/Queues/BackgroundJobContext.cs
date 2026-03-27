using ARSystem.Domain.Models;

namespace ARSystem.API.RevenueAssurance.Workers.Queues
{
    public class BackgroundJobContext
    {
        public string JobName { get; set; }
        public string ReferenceId { get; set; }
        public BackgroundRunContext RunContext { get; set; }
        public Func<CancellationToken, Task> Handler { get; set; }
    }
}
