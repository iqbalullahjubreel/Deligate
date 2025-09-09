using ConsoleHustle.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ConsoleHustle.Services
{
    public static class EmailService
    {
        public static void SendEmail(User fromUser, User toUser, string subject, string body)
        {
            var msg = new Message
            {
                From = fromUser.Email,
                To = toUser.Email,
                Subject = subject,
                Body = body,
                SentAt = DateTime.Now
            };

            toUser.Inbox.Add(msg);
            FileService.SaveUser(toUser);
            LogEmail(msg);
        }

        public static void LogEmail(Message msg)
        {
            string emailPath = @"data/emails.json";
            List<Message> allEmails = File.Exists(emailPath)
                ? JsonSerializer.Deserialize<List<Message>>(File.ReadAllText(emailPath)) ?? new List<Message>()
                : new List<Message>();

            allEmails.Add(msg);
            string json = JsonSerializer.Serialize(allEmails, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(emailPath, json);
        }

        // public static string GenerateColdEmail(string ceoName, List<string> pains)
        // {
        //     string intro = $"Hi {ceoName},\n\nI was reviewing your company's website and noticed a few areas where small improvements could really level up your online presence.";
        //     string painList = string.Join("\n", pains.Select(p => "- " + p.Trim()));
        //     string pitch = $"\n\nThese small tweaks can boost user trust and make your brand shine even more. If you’re open to a quick chat, I’d love to offer suggestions.";
        //     string outro = "\n\nBest regards,\nYour Friendly Automation Bot";

        //     return intro + "\n\nPain points:\n" + painList + pitch + outro;
        // }
    }
}
