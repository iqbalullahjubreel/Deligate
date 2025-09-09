using ConsoleHustle.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleHustle.Services
{
    public static class AutoResponderService
    {
        private static readonly Random _random = new Random();

        private static readonly List<string> responses = new List<string>
        {
            "Thanks for reaching out. I’m open to a quick chat — what do you have in mind?",
            "Not interested at the moment, but appreciate you reaching out.",
            "Sounds interesting. Can you share more details?",
            "We're already working on similar improvements. Good luck!",
            "Let’s schedule something next week. I’m available Tuesday afternoon."
        };

        public static void SimulateReplies()
        {
            var users = FileService.LoadUsers();
            var ceo = CompanyService.GetCEO(users);
            if (ceo == null || ceo.Inbox.Count == 0)
            {
                Console.WriteLine("❌ No CEO or no inbox to simulate.");
                Console.ReadKey();
                return;
            }

            var unrepliedMessages = ceo.Inbox
                .Where(m => m.From == "bot@automation.local" && !m.IsReplied)
                .ToList();

            if (unrepliedMessages.Count == 0)
            {
                Console.WriteLine("✅ No messages to auto-reply to.");
                Console.ReadKey();
                return;
            }

            foreach (var msg in unrepliedMessages)
            {
                string replyText = PickRandomResponse();

                var reply = new Message
                {
                    From = ceo.Email,
                    To = msg.From,
                    Subject = "RE: " + msg.Subject,
                    Body = replyText,
                    SentAt = DateTime.Now,
                    IsReplied = true
                };

                msg.IsReplied = true;

                EmailService.LogEmail(reply);
                CampaignService.UpdateCampaign(ceo.Email, "Replied");

                Console.WriteLine($"🤖 Simulated reply to: {msg.Subject}");
                Console.WriteLine($"   → {replyText}\n");
            }

            // Save updated inbox
            FileService.SaveUser(ceo);

            Console.WriteLine("✅ Simulation complete. Press any key to return.");
            Console.ReadKey();
        }

        private static string PickRandomResponse()
        {
            int index = _random.Next(responses.Count);
            return responses[index];
        }
    }
}
