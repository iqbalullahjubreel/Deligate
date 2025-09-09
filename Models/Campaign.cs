using System;

namespace ConsoleHustle.Models
{
    public class Campaign
    {
        public string Email { get; set; }
        public string Status { get; set; } 
        public DateTime LastUpdated { get; set; }
        public string Notes { get; set; } = "";
    }
}
