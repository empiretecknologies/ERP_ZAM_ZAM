using Empire_ERP.Models;
using System.Text.RegularExpressions;

namespace Empire_ERP.Helpers
{
    public static class AboutUsContentHelper
    {
        public static AboutUsContent Load(string webRootPath)
        {
            var content = new AboutUsContent();
            try
            {
                var path = Path.Combine(webRootPath, "Client", "Dashboard.txt");
                if (!File.Exists(path))
                {
                    return content;
                }

                var text = File.ReadAllText(path);
                var sections = ParseSections(text);

                if (sections.TryGetValue("Hero", out var hero))
                {
                    content.HeroKicker = Get(hero, "Kicker");
                    content.HeroTitle = Get(hero, "Title");
                    content.HeroTagline = Get(hero, "Tagline");
                    var chips = Get(hero, "Chips");
                    if (!string.IsNullOrWhiteSpace(chips))
                    {
                        content.Chips = chips.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                    }
                }

                if (sections.TryGetValue("WhoWeAre", out var whoWeAre))
                {
                    content.WhoWeAreTitle = Get(whoWeAre, "Title");
                    content.WhoWeAreParagraph1 = Get(whoWeAre, "Paragraph1");
                    content.WhoWeAreParagraph2 = Get(whoWeAre, "Paragraph2");
                }

                if (sections.TryGetValue("Services", out var services))
                {
                    content.ServicesTitle = Get(services, "Title");
                    content.Services = ParseServices(services);
                }

                if (sections.TryGetValue("Contact", out var contact))
                {
                    content.ContactTitle = Get(contact, "Title");
                    content.AddressLabel = Get(contact, "AddressLabel");
                    content.Address = Get(contact, "Address");
                    content.PhoneLabel = Get(contact, "PhoneLabel");
                    content.Phone = Get(contact, "Phone");
                    content.PhoneFaxLabel = Get(contact, "PhoneFaxLabel");
                    content.PhoneFax = Get(contact, "PhoneFax");
                    content.EmailLabel = Get(contact, "EmailLabel");
                    content.Email = Get(contact, "Email");
                }
            }
            catch
            {
                // Return empty content if file cannot be read/parsed.
            }

            return content;
        }

        private static Dictionary<string, Dictionary<string, string>> ParseSections(string text)
        {
            var sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            string? currentSection = null;

            foreach (var rawLine in text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None))
            {
                var line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith(";"))
                {
                    continue;
                }

                if (line.StartsWith("[") && line.EndsWith("]") && line.Length > 2)
                {
                    currentSection = line.Substring(1, line.Length - 2).Trim();
                    if (!sections.ContainsKey(currentSection))
                    {
                        sections[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    }
                    continue;
                }

                if (currentSection == null)
                {
                    continue;
                }

                var eq = line.IndexOf('=');
                if (eq <= 0)
                {
                    continue;
                }

                var key = line.Substring(0, eq).Trim();
                var value = line.Substring(eq + 1).Trim();
                sections[currentSection][key] = value;
            }

            return sections;
        }

        private static List<AboutUsServiceItem> ParseServices(Dictionary<string, string> services)
        {
            var items = new List<AboutUsServiceItem>();
            var numbers = new SortedSet<int>();
            var serviceKeyRegex = new Regex(@"^Service(\d+)\.(Title|Icon|Description)$", RegexOptions.IgnoreCase);

            foreach (var key in services.Keys)
            {
                var match = serviceKeyRegex.Match(key);
                if (match.Success && int.TryParse(match.Groups[1].Value, out var n))
                {
                    numbers.Add(n);
                }
            }

            foreach (var n in numbers)
            {
                items.Add(new AboutUsServiceItem
                {
                    Title = Get(services, $"Service{n}.Title"),
                    Icon = Get(services, $"Service{n}.Icon"),
                    Description = Get(services, $"Service{n}.Description")
                });
            }

            return items;
        }

        private static string Get(Dictionary<string, string> section, string key)
        {
            return section.TryGetValue(key, out var value) ? value : string.Empty;
        }
    }
}
