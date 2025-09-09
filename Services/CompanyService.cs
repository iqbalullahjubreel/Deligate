using ConsoleHustle.Models;
using System.Collections.Generic;
using System.IO;

namespace ConsoleHustle.Services
{
    public static class CompanyService
    {
        public static string LoadWebsiteText(string path)
        {
            return File.Exists(path) ? File.ReadAllText(path) : "";
        }

        public static User GetCEO(List<User> users)
        {
            return users.Find(u => u.Role.ToLower() == "ceo");
        }
    }
}
