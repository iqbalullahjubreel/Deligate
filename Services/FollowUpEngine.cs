using ConsoleHustle.Models;
using System;
using System.Collections.Generic;

namespace ConsoleHustle.Services
{
    public static class FollowUpEngine
    {
        public static void RunFollowUp()
        {
            var campaigns = CampaignService.GetFollowUpCandidates();
            if (campaigns.Count == 0)
            {
                Console.WriteLine("\n✅ No follow-ups needed at this time.");
                Console.ReadKey();
                return;
            }

            var users = FileService.LoadUsers();

            foreach (var campaign in campaigns)
            {
                var ceo = users.Find(u => u.Email == campaign.Email);
                if (ceo == null) continue;

                var bot = new User { Name = "Auto Hustler", Email = "bot@automation.local", Role = "AI" };

                string followUpBody = GenerateFollowUpEmail(ceo.Name);
                EmailService.SendEmail(bot, ceo, "Just Following Up on My Last Email", followUpBody);

                CampaignService.UpdateCampaign(ceo.Email, "FollowUpSent");

                Console.WriteLine($"📤 Follow-up sent to {ceo.Name} ({ceo.Email})");
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private static string GenerateFollowUpEmail(string name)
        {
            return
$@"Hi {name},

Just wanted to follow up on the email I sent a few days ago. I shared some thoughts on ways your website could benefit from a few small but impactful changes.

If now’s not the right time, no worries. But if you're open to chatting, I'd love to share some specific ideas tailored to your business.

Looking forward to hearing from you!

Best,  
Your Friendly Automation Bot";
        }
    }
}
