using ConsoleHustle.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ConsoleHustle.Services
{
    public static class FileService
    {
        private static string userPath = @"data/users.json";
        private static string scheduledEmailPath = @"data/scheduled_emails.json";

        public static List<User> LoadUsers()
        {
            if (!File.Exists(userPath)) return new List<User>();
            string json = File.ReadAllText(userPath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        public static void SaveUsers(List<User> users)
        {
            string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(userPath, json);
        }

        public static void SaveUser(User user)
        {
            var all = LoadUsers();
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].Email == user.Email)
                {
                    all[i] = user;
                    break;
                }
            }
            SaveUsers(all);
        }

        public static List<ScheduledEmail> LoadScheduledEmails()
        {
            if (!File.Exists(scheduledEmailPath)) return new List<ScheduledEmail>();
            string json = File.ReadAllText(scheduledEmailPath);
            return JsonSerializer.Deserialize<List<ScheduledEmail>>(json) ?? new List<ScheduledEmail>();
        }

        public static void SaveScheduledEmails(List<ScheduledEmail> emails)
        {
            string json = JsonSerializer.Serialize(emails, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(scheduledEmailPath, json);
        }
    }
}
