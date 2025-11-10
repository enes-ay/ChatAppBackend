using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Domain.Entities
{
    public class ChatRoom
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string RoomName { get; set; } = string.Empty;

        // Many-to-many handled via join table or explicit entity if needed. Simplified here:
        public ICollection<User> Participants { get; set; } = new List<User>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
