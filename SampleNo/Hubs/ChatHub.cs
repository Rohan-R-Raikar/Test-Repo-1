using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SampleNo.Entity;
using SampleNo.Services.IServices;
using System.Security.Claims;

namespace SampleNo.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IMessageService _messageService;

        public ChatHub(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
            {
                // Each user joins a group with their UserId
                await Groups.AddToGroupAsync(Context.ConnectionId, userId);
            }

            await base.OnConnectedAsync();
        }

        public async Task SendMessage(string receiverId, string text)
        {
            var senderId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
                return;

            var message = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Text = text
            };

            // Save message to DB
            await _messageService.SendMessageAsync(message);

            var payload = new
            {
                senderId,
                receiverId,
                text,
                sentAt = message.SentAt
            };

            // Send to receiver (real-time)
            await Clients.Group(receiverId)
                .SendAsync("ReceiveMessage", payload);

            // Send back to sender (echo)
            await Clients.Group(senderId)
                .SendAsync("ReceiveMessage", payload);
        }

        public async Task MarkMessagesAsRead(string senderId)
        {
            var receiverId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(receiverId)) return;

            await _messageService.MarkAsReadAsync(senderId, receiverId);

            await Clients.Group(senderId)
                .SendAsync("MessagesRead", receiverId);
        }
    }
}
