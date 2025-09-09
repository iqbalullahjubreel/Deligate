using ConsoleHustle.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ConsoleHustle.Services
{
    public static class CampaignService
    {
        private static readonly string campaignPath = @"data/campaigns.json";

        public static List<Campaign> LoadCampaigns()
        {
            if (!File.Exists(campaignPath)) return new List<Campaign>();
            string json = File.ReadAllText(campaignPath);
            return JsonSerializer.Deserialize<List<Campaign>>(json) ?? new List<Campaign>();
        }

        public static void SaveCampaigns(List<Campaign> campaigns)
        {
            string json = JsonSerializer.Serialize(campaigns, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(campaignPath, json);
        }

        public static Campaign GetCampaignByEmail(string email)
        {
            var campaigns = LoadCampaigns();
            return campaigns.FirstOrDefault(c => c.Email == email);
        }

        public static void UpdateCampaign(string email, string status)
        {
            var campaigns = LoadCampaigns();
            var campaign = campaigns.FirstOrDefault(c => c.Email == email);

            if (campaign == null)
            {
                campaign = new Campaign
                {
                    Email = email,
                    Status = status,
                    LastUpdated = DateTime.Now
                };
                campaigns.Add(campaign);
            }
            else
            {
                campaign.Status = status;
                campaign.LastUpdated = DateTime.Now;
            }

            SaveCampaigns(campaigns);
        }

        public static List<Campaign> GetFollowUpCandidates()
        {
            var campaigns = LoadCampaigns();
            return campaigns
                .Where(c => c.Status == "Sent" && (DateTime.Now - c.LastUpdated).TotalDays >= 3)
                .ToList();
        }
    }
}
