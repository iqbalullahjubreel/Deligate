using System.Collections.Generic;
using System.Linq;

namespace ConsoleHustle.Services
{
    public static class WebsitePainDetectorService
    {
        private static readonly List<string> techPainKeywords = new List<string>
        {
            "slow loading", "no call-to-action", "broken link", 
            "not mobile friendly", "outdated", "not responsive", 
            "missing ssl", "not secure", "poor layout", "cluttered", 
            "low conversion", "not ranking", "no meta", "pixelated"
        };

        public static List<string> DetectPains(string content)
        {
            var lines = content.Split('\n');
            return lines
                .Where(line => techPainKeywords.Any(keyword => line.ToLower().Contains(keyword)))
                .ToList();
        }
    }
}
