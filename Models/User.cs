using System.Collections.Generic;

namespace ConsoleHustle.Models
{
    public class User
    {
        public int Id { get; set;}
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Company { get; set; }
        public List<Message> Inbox { get; set; } = new List<Message>();
        public string Notes { get; set; } = "";
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
