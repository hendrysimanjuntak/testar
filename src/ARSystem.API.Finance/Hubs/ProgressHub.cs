using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.SignalR;

namespace ARSystem.API.Finance.Hubs
{
    public class ProgressHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var httpCtx = Context.GetHttpContext();
            var userId = httpCtx.Request.Query["userId"].ToString();

            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
            }

            await base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            return base.OnDisconnectedAsync(exception);
        }

        public Task<string> GetConnectionId()
        {
            return Task.FromResult(Context.ConnectionId);
        }

        public async Task JoinGroup(string groupName)
        {
            if (!string.IsNullOrWhiteSpace(groupName))
                await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task NotifyGroup(string groupName, string userId, string processId, int percent, string message, string title = "Processing")
        {
            if (string.IsNullOrWhiteSpace(groupName)) return;

            var payload = new
            {
                UserId = userId,
                ProcessId = processId,
                Title = title,
                Percent = percent,
                Message = message
            };

            await Clients.Group(groupName).SendAsync("Notify", payload);
        }

        public async Task NotifyError(string userId, string title, string message)
        {
            await Clients.User(userId).SendAsync("ProgressError", new
            {
                title,
                message
            });
        }
    }
}
