namespace ARSystem.API.RevenueAssurance.Workers.Queues
{
    public interface IBulkyJobQueue
    {
        bool Enqueue(BackgroundJobContext job);
        ValueTask<BackgroundJobContext> DequeueAsync(CancellationToken token);

        CancellationTokenSource Register(string referenceId);
        bool Cancel(string referenceId);

        void Unregister(string referenceId, string userId);
    }
}
