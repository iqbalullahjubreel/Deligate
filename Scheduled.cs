using ConsoleHustle.Models;
using ConsoleHustle.Services;
using System;
using System.Collections.Generic;
using System.Text.Json;

public class Scheduled
{
    public static void SendColdEmail()
    {
        string sitePath = @"data/companies/zoomauto.txt";
        var content = CompanyService.LoadWebsiteText(sitePath);
        var pains = TechAuditService.AnalyzeWebsite(content);
        var users = FileService.LoadUsers();
        var ceo = CompanyService.GetCEO(users);

        if (ceo == null)
        {
            Console.WriteLine("❌ CEO not found.");
            Console.ReadKey();
            return;
        }

        var campaign = CampaignService.GetCampaignByEmail(ceo.Email);
        if (campaign != null && campaign.Status == "Sent")
        {
            Console.WriteLine("📭 Cold email already sent. Awaiting reply.");
            Console.ReadKey();
            return;
        }

        Console.Write("\nChoose tone (Friendly, Professional, Direct): ");
        string tone = Console.ReadLine();

        string body = TemplateEngine.Generate(ceo.Name, pains, tone);
        if (body.StartsWith("❌"))
        {
            Console.WriteLine(body);
            Console.ReadKey();
            return;
        }

        var bot = new User { Name = "Auto Hustler", Email = "bot@automation.local", Role = "AI" };
        EmailService.SendEmail(bot, ceo, "Quick Suggestion for Your Website", body);

        CampaignService.UpdateCampaign(ceo.Email, "Sent");

        Console.WriteLine($"\n📤 Cold email sent to {ceo.Name} ({ceo.Email})");
        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    public static void ViewInbox()
    {
        var ceo = CompanyService.GetCEO(FileService.LoadUsers());
        if (ceo == null)
        {
            Console.WriteLine("❌ CEO not found.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"\n📥 {ceo.Name}'s Inbox:");
        if (ceo.Inbox.Count == 0)
        {
            Console.WriteLine("No messages yet.");
        }
        else
        {
            for (int i = 0; i < ceo.Inbox.Count; i++)
            {
                var msg = ceo.Inbox[i];
                Console.WriteLine($"\n📨 Message #{i + 1}");
                Console.WriteLine($"From: {msg.From}");
                Console.WriteLine($"Subject: {msg.Subject}");
                Console.WriteLine($"Sent At: {msg.SentAt}");
                Console.WriteLine($"Body:\n{msg.Body}");
                Console.WriteLine($"Replied: {(msg.IsReplied ? "✅ Yes" : "❌ No")}");
            }
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    public static void ReplyAsCEO()
    {
        var users = FileService.LoadUsers();
        var ceo = CompanyService.GetCEO(users);
        if (ceo == null || ceo.Inbox.Count == 0)
        {
            Console.WriteLine("❌ No messages to reply to.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("\n📨 Choose message to reply to:");
        for (int i = 0; i < ceo.Inbox.Count; i++)
        {
            var msg = ceo.Inbox[i];
            Console.WriteLine($"[{i + 1}] {msg.Subject} - From: {msg.From} - Replied: {(msg.IsReplied ? "✅" : "❌")}");
        }

        Console.Write("\nEnter message number: ");
        if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= ceo.Inbox.Count)
        {
            var message = ceo.Inbox[choice - 1];
            if (message.IsReplied)
            {
                Console.WriteLine("⚠️ Already replied.");
            }
            else
            {
                Console.Write("Type your reply: ");
                string reply = Console.ReadLine();

                var replyMsg = new Message
                {
                    From = ceo.Email,
                    To = message.From,
                    Subject = "RE: " + message.Subject,
                    Body = reply,
                    SentAt = DateTime.Now,
                    IsReplied = true
                };

                message.IsReplied = true;
                ceo.Inbox[choice - 1] = message;

                EmailService.LogEmail(replyMsg);
                FileService.SaveUser(ceo);
                CampaignService.UpdateCampaign(ceo.Email, "Replied");
                Console.WriteLine("✅ Reply sent successfully!");
            }
        }
        else
        {
            Console.WriteLine("❌ Invalid choice.");
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    public static void ViewCampaignStats()
    {
        var campaigns = CampaignService.LoadCampaigns();

        Console.WriteLine("\n📊 Campaign Summary");
        Console.WriteLine("------------------------");
        if (campaigns.Count == 0)
        {
            Console.WriteLine("No campaigns yet.");
        }
        else
        {
            int sent = campaigns.Count(c => c.Status == "Sent");
            int replied = campaigns.Count(c => c.Status == "Replied");
            int followUps = campaigns.Count(c => c.Status == "FollowUpSent");

            Console.WriteLine($"Total Campaigns: {campaigns.Count}");
            Console.WriteLine($"Cold Emails Sent: {sent}");
            Console.WriteLine($"Replies Received: {replied}");
            Console.WriteLine($"Follow-Ups Sent: {followUps}");
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    public static void ManageLeadNotes()
    {
        var users = FileService.LoadUsers();
        var ceo = CompanyService.GetCEO(users);
        if (ceo == null)
        {
            Console.WriteLine("❌ CEO not found.");
            Console.ReadKey();
            return;
        }

        var campaign = CampaignService.GetCampaignByEmail(ceo.Email);
        if (campaign == null)
        {
            Console.WriteLine("❌ No campaign found for this CEO.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"\n🗒 Current Notes for {ceo.Name}:");
        Console.WriteLine(string.IsNullOrWhiteSpace(campaign.Notes) ? "(None yet)" : campaign.Notes);

        Console.Write("\nWould you like to add or edit notes? (Y/N): ");
        var input = Console.ReadLine()?.Trim().ToLower();
        if (input == "y")
        {
            Console.Write("\nType new notes (will overwrite existing):\n> ");
            string newNotes = Console.ReadLine();
            campaign.Notes = newNotes;

            // Save
            var all = CampaignService.LoadCampaigns();
            var index = all.FindIndex(c => c.Email == campaign.Email);
            if (index != -1) all[index] = campaign;
            CampaignService.SaveCampaigns(all);

            Console.WriteLine("✅ Notes updated.");
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    public static void ShowStartupSummary()
    {
        Console.WriteLine("📊 Daily Outreach Summary");
        Console.WriteLine("----------------------------");

        var campaigns = CampaignService.LoadCampaigns();
        var users = FileService.LoadUsers();
        var botEmail = "bot@automation.local";
        var allEmails = File.Exists(@"data/emails.json")
            ? JsonSerializer.Deserialize<List<Message>>(File.ReadAllText(@"data/emails.json")) ?? new List<Message>()
            : new List<Message>();

        var inbox = allEmails.Where(m => m.To == botEmail).ToList();
        var sent = allEmails.Where(m => m.From == botEmail).ToList();
        var unreplied = inbox.Where(m => !m.IsReplied).ToList();
        var lastSent = sent.OrderByDescending(m => m.SentAt).FirstOrDefault();

        Console.WriteLine($"🧠 Total Campaigns: {campaigns.Count}");
        Console.WriteLine($"📤 Emails Sent: {sent.Count}");
        Console.WriteLine($"📥 Replies Received: {inbox.Count}");
        Console.WriteLine($"🔁 Unreplied: {unreplied.Count}");
        Console.WriteLine($"⏱️ Last Sent: {(lastSent != null ? lastSent.SentAt.ToString("g") : "N/A")}");

        var dueFollowups = CampaignService.GetFollowUpCandidates();
        Console.WriteLine($"🕓 Follow-ups due: {dueFollowups.Count}");

        if (users.Count == 0)
            Console.WriteLine("⚠️ No leads found. Load your users.");
        if (campaigns.Count == 0)
            Console.WriteLine("⚠️ No campaign activity yet.");
        if (unreplied.Count >= 10)
            Console.WriteLine("⚠️ Inbox has many unreplied messages. Time to follow up!");

        Console.WriteLine("\n🔄 Press any key to launch dashboard...");
        Console.ReadKey();
    }

    public static void ViewUnrepliedMessages()
    {
        var ceo = CompanyService.GetCEO(FileService.LoadUsers());
        if (ceo == null)
        {
            Console.WriteLine("❌ CEO not found.");
            Console.ReadKey();
            return;
        }

        var unrepliedMessages = ceo.Inbox.Where(m => !m.IsReplied).ToList();

        Console.WriteLine($"\n📥 Unreplied Messages for {ceo.Name}:");

        if (unrepliedMessages.Count == 0)
        {
            Console.WriteLine("✅ No unreplied messages.");
        }
        else
        {
            for (int i = 0; i < unrepliedMessages.Count; i++)
            {
                var msg = unrepliedMessages[i];
                Console.WriteLine($"\n📨 Message #{i + 1}");
                Console.WriteLine($"From: {msg.From}");
                Console.WriteLine($"Subject: {msg.Subject}");
                Console.WriteLine($"Sent At: {msg.SentAt}");
                Console.WriteLine($"Body:\n{msg.Body}");
            }
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }
    public static void ManageCeoNotes()
    {
        var users = FileService.LoadUsers();
        var ceo = CompanyService.GetCEO(users);

        if (ceo == null)
        {
            Console.WriteLine("❌ CEO not found.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"\n🗒️ Notes for {ceo.Name}:");
        Console.WriteLine(string.IsNullOrWhiteSpace(ceo.Notes) ? "No notes yet." : ceo.Notes);

        Console.Write("\nDo you want to [A]dd or [U]pdate notes? (y/n): ");
        var input = Console.ReadLine().Trim().ToLower();

        if (input == "y" || input == "a" || input == "u")
        {
            Console.Write("Type your notes: ");
            string newNotes = Console.ReadLine();

            ceo.Notes = newNotes;
            FileService.SaveUser(ceo);

            Console.WriteLine("✅ Notes saved.");
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    public static void ViewOutboxInbox()
    {
        string emailPath = @"data/emails.json";
        if (!File.Exists(emailPath))
        {
            Console.WriteLine("📭 No emails found.");
            Console.ReadKey();
            return;
        }

        var allEmails = JsonSerializer.Deserialize<List<Message>>(File.ReadAllText(emailPath));
        if (allEmails == null || allEmails.Count == 0)
        {
            Console.WriteLine("📭 No emails found.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("\n📨 Email Timeline (Sent & Received):");
        Console.WriteLine("-------------------------------------");

        var timeline = allEmails
            .Where(m => m.From == "bot@automation.local" || m.To == "bot@automation.local")
            .OrderByDescending(m => m.SentAt)
            .ToList();

        foreach (var msg in timeline)
        {
            Console.WriteLine($"\n📧 {(msg.From == "bot@automation.local" ? "[SENT]" : "[RECEIVED]")}");
            Console.WriteLine($"To: {msg.To}");
            Console.WriteLine($"From: {msg.From}");
            Console.WriteLine($"Subject: {msg.Subject}");
            Console.WriteLine($"Date: {msg.SentAt}");
            Console.WriteLine($"Body:\n{msg.Body}");
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

     public static void ScheduleEmail()
    {
        Console.Write("\nEnter CEO email: ");
        string to = Console.ReadLine();

        Console.Write("Subject: ");
        string subject = Console.ReadLine();

        Console.Write("Body:\n");
        string body = Console.ReadLine();

        Console.Write("Enter send date (yyyy-MM-dd): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
        {
            Console.WriteLine("❌ Invalid date.");
            Console.ReadKey();
            return;
        }

        var email = new ScheduledEmail
        {
            To = to,
            Subject = subject,
            Body = body,
            ScheduledDate = date.Date
        };

        var all = FileService.LoadScheduledEmails();
        all.Add(email);
        FileService.SaveScheduledEmails(all);

        Console.WriteLine("✅ Email scheduled successfully!");
        Console.ReadKey();
    }

}