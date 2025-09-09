using System;

namespace ConsoleHustle.Models
{
    public class ScheduledEmail
    {
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime ScheduledDate { get; set; }
    }
}
