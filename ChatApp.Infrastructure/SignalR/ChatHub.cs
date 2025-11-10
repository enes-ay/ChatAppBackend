using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Infrastructure.SignalR
{
    public class ChatHub : Hub
    {
        // client => SendMessage(roomId, senderId, content)
        public async Task SendMessage(string roomId, string senderId, string content)
        {
            var timestamp = DateTime.UtcNow;
            // Server-side persist etme işlemi: message repo kullanılabilir (opsiyonel)
            await Clients.Group(roomId).SendAsync("ReceiveMessage", new
            {
                RoomId = roomId,
                SenderId = senderId,
                Content = content,
                SentAt = timestamp
            });
        }

        public async Task JoinRoom(string roomId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        }

        public async Task LeaveRoom(string roomId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        }

        public override async Task OnConnectedAsync()
        {
            // optionally map connectionid -> user
            await base.OnConnectedAsync();
        }
    }
}
