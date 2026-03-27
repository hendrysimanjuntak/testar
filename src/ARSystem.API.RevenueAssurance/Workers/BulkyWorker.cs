using ARSystem.API.RevenueAssurance.Workers.Queues;
using ARSystem.Application.Interfaces;

namespace ARSystem.API.RevenueAssurance.Workers
{
    public class BulkyWorker : BackgroundService
    {
        private readonly IBulkyJobQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BulkyWorker> _logger;
        private readonly int _workerCount;

        public BulkyWorker(
            IBulkyJobQueue queue,
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<BulkyWorker> logger)
        {
            _queue = queue;
            _scopeFactory = scopeFactory;
            _logger = logger;

            _workerCount = Math.Max(
                1,
                configuration.GetValue<int>("BulkyWorker:WorkerCount"));
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var tasks = new List<Task>();

            for (int i = 0; i < _workerCount; i++)
            {
                int workerId = i + 1;
                tasks.Add(Task.Run(
                    () => RunWorkerAsync(workerId, stoppingToken),
                    stoppingToken));
            }

            _logger.LogInformation(
                "BulkyWorker started with {WorkerCount} workers",
                _workerCount);

            return Task.WhenAll(tasks);
        }

        private async Task RunWorkerAsync(int workerId, CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker #{WorkerId} started", workerId);

            while (!stoppingToken.IsCancellationRequested)
            {
                BackgroundJobContext jobCtx;

                try
                {
                    jobCtx = await _queue.DequeueAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                var userId = jobCtx.RunContext.User.UserId;

                using var scope = _scopeFactory.CreateScope();
                var processLogger =
                    scope.ServiceProvider.GetRequiredService<IBackgroundProcessLogger>();

                long jobId = 0;
                bool completed = false;

                var jobCts = _queue.Register(jobCtx.ReferenceId);

                try
                {
                    jobId = await processLogger.StartAsync(
                        jobCtx.JobName,
                        jobCtx.ReferenceId,
                        jobCtx.RunContext);

                    using var linkedCts =
                        CancellationTokenSource.CreateLinkedTokenSource(
                            stoppingToken,
                            jobCts.Token);

                    await jobCtx.Handler(linkedCts.Token);

                    completed = true;
                }
                catch (OperationCanceledException)
                {
                    _logger.LogWarning(
                        "Job {RefId} canceled (Worker #{WorkerId})",
                        jobCtx.ReferenceId, workerId);

                    if (jobId > 0)
                    {
                        await processLogger.FailAsync(
                            jobId,
                            new OperationCanceledException("Job canceled"),
                            jobCtx.RunContext);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Job {RefId} failed (Worker #{WorkerId})",
                        jobCtx.ReferenceId, workerId);

                    if (jobId > 0)
                    {
                        await processLogger.FailAsync(jobId, ex, jobCtx.RunContext);
                    }
                }
                finally
                {
                    _queue.Unregister(jobCtx.ReferenceId, userId);

                    if (jobId > 0 && completed)
                    {
                        await processLogger.CompleteAsync(
                            jobId,
                            jobCtx.RunContext,
                            "Success");
                    }
                }
            }

            _logger.LogInformation("Worker #{WorkerId} stopped", workerId);
        }
    }
}
