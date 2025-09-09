using ConsoleHustle.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleHustle.Services
{
    public static class TimelineService
    {
        public static DateTime CurrentDate { get; private set; } = DateTime.Today;

        public static void AdvanceDay()
        {
            CurrentDate = CurrentDate.AddDays(1);
            Console.WriteLine($"\n📅 New day: {CurrentDate.ToShortDateString()}");

            ProcessColdEmails();
            ProcessFollowUps();
            ProcessAutoReplies();
            SendScheduledEmails();

            Console.WriteLine("✅ Timeline simulation complete. Press any key to return...");
            Console.ReadKey();
        }

        private static void ProcessColdEmails()
        {
            var users = FileService.LoadUsers();
            var ceo = CompanyService.GetCEO(users);
            if (ceo == null) return;

            var campaign = CampaignService.GetCampaignByEmail(ceo.Email);
            if (campaign == null)
            {
                var content = CompanyService.LoadWebsiteText(@"data/companies/zoomauto.txt");
                var pains = WebsitePainDetectorService.DetectPains(content);

                Console.Write("Auto Tone (Friendly, Professional, Direct): ");
                string tone = Console.ReadLine();
                string body = TemplateEngine.Generate(ceo.Name, pains, tone);

                var bot = new User { Name = "Auto Hustler", Email = "bot@automation.local", Role = "AI" };
                EmailService.SendEmail(bot, ceo, "Quick Suggestion for Your Website", body);
                CampaignService.UpdateCampaign(ceo.Email, "Sent");

                Console.WriteLine("📤 Cold email auto-sent.");
            }
        }

        private static void ProcessFollowUps()
        {
            var ceo = CompanyService.GetCEO(FileService.LoadUsers());
            if (ceo == null) return;

            foreach (var msg in ceo.Inbox)
            {
                if (msg.Subject.Contains("Quick Suggestion") && !msg.IsReplied)
                {
                    if ((TimelineService.CurrentDate - msg.SentAt.Date).TotalDays >= 2)
                    {
                        var followUp = new Message
                        {
                            From = "bot@automation.local",
                            To = ceo.Email,
                            Subject = "Following up on my last email",
                            Body = $"Hi {ceo.Name},\n\nJust wanted to follow up on the email I sent earlier. Would love to hear your thoughts!\n\n– Your Automation Bot",
                            SentAt = DateTime.Now,
                            IsReplied = false
                        };

                        ceo.Inbox.Add(followUp);
                        EmailService.LogEmail(followUp);
                        FileService.SaveUser(ceo);

                        Console.WriteLine("🔁 Follow-up email sent.");
                    }
                }
            }
        }

        private static void ProcessAutoReplies()
        {
            AutoResponderService.SimulateReplies();
        }
        
        private static void SendScheduledEmails()
        {
            var scheduled = FileService.LoadScheduledEmails();
            if (scheduled.Count == 0) return;

            var todayEmails = scheduled.Where(e => e.ScheduledDate == CurrentDate).ToList();
            if (todayEmails.Count == 0) return;

            var users = FileService.LoadUsers();
            var bot = new User { Name = "Auto Hustler", Email = "bot@automation.local", Role = "AI" };

            foreach (var email in todayEmails)
            {
                var recipient = users.FirstOrDefault(u => u.Email == email.To);
                if (recipient == null) continue;

                EmailService.SendEmail(bot, recipient, email.Subject, email.Body);
                CampaignService.UpdateCampaign(email.To, "Sent");

                Console.WriteLine($"📤 Scheduled email sent to {recipient.Name} ({recipient.Email})");
            }

            // Remove sent ones
            var remaining = scheduled.Where(e => e.ScheduledDate > CurrentDate).ToList();
            FileService.SaveScheduledEmails(remaining);
        }

    }
}
