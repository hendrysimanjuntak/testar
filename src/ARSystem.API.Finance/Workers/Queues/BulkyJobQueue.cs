using System.Collections.Concurrent;
using Microsoft.Extensions.Configuration;

namespace ARSystem.API.Finance.Workers.Queues
{
    public class BulkyJobQueue : IBulkyJobQueue
    {
        private readonly ConcurrentDictionary<string, ConcurrentQueue<BackgroundJobContext>> _userQueues = new();
        private readonly ConcurrentQueue<string> _userOrder = new();
        private readonly ConcurrentDictionary<string, int> _runningCount = new();
        private readonly ConcurrentDictionary<string, CancellationTokenSource> _jobTokens = new();

        private readonly int _maxQueuedPerUser;
        private readonly int _maxRunningPerUser;

        public BulkyJobQueue(IConfiguration configuration)
        {
            _maxQueuedPerUser = configuration.GetValue("BulkyWorker:MaxQueuedPerUser", 3);
            _maxRunningPerUser = configuration.GetValue("BulkyWorker:MaxRunningPerUser", 1);
        }

        // =========================
        // ENQUEUE
        // =========================
        public bool Enqueue(BackgroundJobContext job)
        {
            var userId = job.RunContext.User.UserId;

            var queue = _userQueues.GetOrAdd(userId, _ =>
            {
                _userOrder.Enqueue(userId);
                return new ConcurrentQueue<BackgroundJobContext>();
            });

            if (queue.Count >= _maxQueuedPerUser)
                return false;

            queue.Enqueue(job);

            // pastikan user ada di RR order
            _userOrder.Enqueue(userId);

            return true;
        }

        // =========================
        // DEQUEUE (ROUND ROBIN)
        // =========================
        public async ValueTask<BackgroundJobContext> DequeueAsync(
            CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (!_userOrder.TryDequeue(out var userId))
                {
                    await Task.Delay(50, token);
                    continue;
                }

                var running = _runningCount.GetOrAdd(userId, 0);
                if (running >= _maxRunningPerUser)
                {
                    // masih running → lempar ke belakang
                    _userOrder.Enqueue(userId);
                    continue;
                }

                if (!_userQueues.TryGetValue(userId, out var queue) ||
                    !queue.TryDequeue(out var job))
                {
                    continue;
                }

                _runningCount.AddOrUpdate(userId, 1, (_, c) => c + 1);

                // kalau masih ada job, tetap ikut RR
                if (!queue.IsEmpty)
                    _userOrder.Enqueue(userId);

                return job;
            }

            throw new OperationCanceledException();
        }

        // =========================
        // REGISTER (RUNNING ONLY)
        // =========================
        public CancellationTokenSource Register(string referenceId)
        {
            var cts = new CancellationTokenSource();

            if (!_jobTokens.TryAdd(referenceId, cts))
                throw new InvalidOperationException("Duplicate referenceId");

            return cts;
        }

        // =========================
        // CANCEL (RUNNING ONLY)
        // =========================
        public bool Cancel(string referenceId)
        {
            if (_jobTokens.TryGetValue(referenceId, out var cts))
            {
                if (!cts.IsCancellationRequested)
                    cts.Cancel();

                return true;
            }
            return false;
        }

        // =========================
        // UNREGISTER (CRITICAL FIX)
        // =========================
        public void Unregister(string referenceId, string userId)
        {
            if (_jobTokens.TryRemove(referenceId, out var cts))
                cts.Dispose();

            var newCount = _runningCount.AddOrUpdate(
                userId,
                0,
                (_, c) => Math.Max(0, c - 1));

            // 🔥 INI YANG HILANG DI CODE KAMU
            // jika user masih punya queue → masukkan kembali ke RR
            if (newCount < _maxRunningPerUser &&
                _userQueues.TryGetValue(userId, out var queue) &&
                !queue.IsEmpty)
            {
                _userOrder.Enqueue(userId);
            }
        }
    }
}
