using System.Collections.Generic;

namespace ConsoleHustle.Models
{
    public class Company
    {
        public string Name { get; set; }
        public string WebsitePath { get; set; }
        public List<User> Members { get; set; } = new List<User>();
    }
}
