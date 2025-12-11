using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace CarRentalSystem.Web.Hubs
{
    public class NotificationHub : Hub
    {
        // Store user connections: userId -> connectionId
        private static readonly ConcurrentDictionary<string, string> UserConnections = new();

        public override async Task OnConnectedAsync()
        {
            var userId = Context.GetHttpContext()?.Session.GetString("UserId");
            
            if (!string.IsNullOrEmpty(userId))
            {
                UserConnections[userId] = Context.ConnectionId;
                await Clients.Caller.SendAsync("Connected", "Successfully connected to notification hub");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.GetHttpContext()?.Session.GetString("UserId");
            
            if (!string.IsNullOrEmpty(userId))
            {
                UserConnections.TryRemove(userId, out _);
            }

            await base.OnDisconnectedAsync(exception);
        }

        // Send notification to specific user
        public async Task SendNotificationToUser(string userId, string message, string type)
        {
            if (UserConnections.TryGetValue(userId, out var connectionId))
            {
                await Clients.Client(connectionId).SendAsync("ReceiveNotification", new
                {
                    message,
                    type,
                    timestamp = DateTime.Now
                });
            }
        }

        // Send notification to all connected users
        public async Task SendNotificationToAll(string message, string type)
        {
            await Clients.All.SendAsync("ReceiveNotification", new
            {
                message,
                type,
                timestamp = DateTime.Now
            });
        }

        // Mark notification as read
        public async Task MarkAsRead(int notificationId)
        {
            // This would typically update the database
            await Clients.Caller.SendAsync("NotificationRead", notificationId);
        }

        // Get connection status
        public static bool IsUserConnected(string userId)
        {
            return UserConnections.ContainsKey(userId);
        }

        // Get connection ID for user
        public static string? GetConnectionId(string userId)
        {
            UserConnections.TryGetValue(userId, out var connectionId);
            return connectionId;
        }
    }
}
