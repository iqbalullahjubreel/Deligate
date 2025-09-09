using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleHustle.Services
{
    public static class TemplateEngine
    {
        public static string Generate(string ceoName, List<string> pains, string tone)
        {
            string intro, painBlock, pitch, outro;

            string painList = string.Join("\n", pains.Select(p => "- " + p.Trim()));

            switch (tone.ToLower())
            {
                case "friendly":
                    intro = $"Hey {ceoName},\n\nHope you're doing great! I checked out your site and saw a few little things that could make a big impact.";
                    pitch = "I’d love to help you polish it up — happy to chat anytime!";
                    outro = "\n\nCheers,\nYour Friendly Automation Bot";
                    break;

                case "professional":
                    intro = $"Dear {ceoName},\n\nI recently reviewed your company website and noticed some key areas for improvement.";
                    pitch = "These adjustments can enhance your brand perception and improve engagement. Would you be open to a quick call?";
                    outro = "\n\nBest regards,\nAutomation Outreach Engine";
                    break;

                case "direct":
                    intro = $"{ceoName},\n\nSaw a few gaps on your website.";
                    pitch = "They’re fixable — and worth fixing. Want the breakdown?";
                    outro = "\n\n- Bot";
                    break;

                default:
                    return "❌ Invalid tone selected.";
            }

            painBlock = "\n\nPain points:\n" + painList;

            return intro + painBlock + "\n\n" + pitch + outro;
        }
    }
}
