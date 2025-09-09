using ConsoleHustle.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleHustle.Services
{
    public static class MultiCompanyOutreachService
    {
        public static void SendColdEmailsToAll()
        {
            var users = FileService.LoadUsers();
            var companyFiles = Directory.GetFiles(@"data/companies", "*.txt");

            foreach (var file in companyFiles)
            {
                string companyName = Path.GetFileNameWithoutExtension(file);
                var ceo = users.FirstOrDefault(u => 
                u.Role?.ToLower() == "ceo" && 
                u.Company?.ToLower() == companyName.ToLower());

                if (ceo == null)
                {
                    Console.WriteLine($"❌ No CEO found for company: {companyName}");
                    continue;
                }

                var campaign = CampaignService.GetCampaignByEmail(ceo.Email);
                if (campaign != null && campaign.Status == "Sent")
                {
                    Console.WriteLine($"📭 Already emailed: {ceo.Email} ({companyName})");
                    continue;
                }

                var content = CompanyService.LoadWebsiteText(file);
                // var pains = WebsitePainDetectorService.DetectPains(content);
                var pains = TechAuditService.AnalyzeWebsite(content);


                string tone = "Professional"; 
                string body = TemplateEngine.Generate(ceo.Name, pains, tone);

                var bot = new User { Name = "Auto Hustler", Email = "bot@automation.local", Role = "AI" };
                EmailService.SendEmail(bot, ceo, "Quick Suggestion for Your Website", body);
                CampaignService.UpdateCampaign(ceo.Email, "Sent");

                Console.WriteLine($"📤 Email sent to {ceo.Name} ({ceo.Email}) for {companyName}");
            }

            Console.WriteLine("\n✅ Outreach to all companies complete. Press any key...");
            Console.ReadKey();
        }
    }
}
