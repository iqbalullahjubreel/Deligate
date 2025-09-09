using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HtmlAgilityPack;

namespace ConsoleHustle.Services
{
    public static class TechAuditService
    {
        public static List<string> AnalyzeWebsite(string htmlPath)
        {
            var findings = new List<string>();

            if (!File.Exists(htmlPath))
            {
                findings.Add("❌ Website content file not found.");
                return findings;
            }

            string html = File.ReadAllText(htmlPath);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var title = doc.DocumentNode.SelectSingleNode("//title");
            if (title == null || string.IsNullOrWhiteSpace(title.InnerText))
                findings.Add("⚠️ Missing or empty <title> tag.");

            var metaDescription = doc.DocumentNode
                .SelectNodes("//meta")
                ?.FirstOrDefault(m => m.Attributes["name"]?.Value.ToLower() == "description");

            if (metaDescription == null)
                findings.Add("⚠️ Missing <meta name='description'> tag.");

            var h1 = doc.DocumentNode.SelectSingleNode("//h1");
            if (h1 == null)
                findings.Add("⚠️ No <h1> found — poor heading structure.");

            var links = doc.DocumentNode.SelectNodes("//a[@href]");
            if (links == null || links.Count < 5)
                findings.Add("⚠️ Very few navigation links found.");

            var images = doc.DocumentNode.SelectNodes("//img");
            if (images != null)
            {
                foreach (var img in images)
                {
                    if (img.Attributes["alt"] == null)
                    {
                        findings.Add("⚠️ Image without alt attribute found.");
                        break;
                    }
                }
            }

            if (!html.Contains("https://"))
                findings.Add("⚠️ No evidence of HTTPS in links.");

            if (html.Contains("jquery") || html.Contains("bootstrap.min.js"))
                findings.Add("ℹ️ Uses jQuery/bootstrap — possible legacy stack.");

            if (!findings.Any())
                findings.Add("✅ No major technical red flags found.");

            return findings;
        }
    }
}
