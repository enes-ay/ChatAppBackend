using ChatApp.Domain.Entities;
using ChatApp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ChatController(AppDbContext db) => _db = db;

        [HttpGet("rooms")]
        public async Task<IActionResult> GetRooms()
        {
            var rooms = await _db.ChatRooms
                .Select(r => new {
                    r.Id,
                    r.RoomName,
                    ParticipantCount = r.Participants.Count,
                    r.CreatedAt
                })
                .ToListAsync();

            return Ok(rooms);
        }

        [HttpGet("rooms/{roomId}/messages")]
        public async Task<IActionResult> GetMessages(Guid roomId)
        {
            var messages = await _db.Messages
                .Where(m => m.ChatRoomId == roomId)
                .OrderBy(m => m.SentAt)
                .Select(m => new {
                    m.Id,
                    m.ChatRoomId,
                    m.SenderId,
                    m.Content,
                    m.SentAt,
                    m.IsRead
                })
                .ToListAsync();

            return Ok(messages);
        }

        [HttpPost("rooms/{roomId}/messages")]
        public async Task<IActionResult> SendMessage(Guid roomId, [FromBody] SendMessageRequest req)
        {
            var msg = new Message
            {
                ChatRoomId = roomId,
                SenderId = req.SenderId,
                Content = req.Content,
                SentAt = DateTime.UtcNow
            };

            _db.Messages.Add(msg);
            await _db.SaveChangesAsync();

            // optionally notify via SignalR (get IHubContext<ChatHub> via DI)
            return Ok(new { messageId = msg.Id });
        }

        public class SendMessageRequest
        {
            public Guid SenderId { get; set; }
            public string Content { get; set; } = string.Empty;
        }
    }
}
