using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using HtmlAgilityPack;
using MailKit.Security;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace SportsNotifier.Core;

public class Config
{
    public List<Sport> Sports { get; set; } = new();
    public EmailSettings Email { get; set; } = new();
    public int IntervalMinutes { get; set; } = 30;

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "appsettings.json");

    public static Config Load()
    {
        if (!File.Exists(FilePath))
        {
            var fresh = CreateDefault();
            fresh.Save();
            return fresh;
        }

        string json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<Config>(json) ?? new Config();
    }

    public static Config CreateDefault()
    {
        var config = new Config();
        config.Sports.Add(new Sport
        {
            Name = "Premier League",
            Url = "https://www.thesportsdb.com/api/v1/json/123/eventspastleague.php?id=4328",
            RegexPattern = Notifier.DefaultPattern
        });
        config.Sports.Add(new Sport
        {
            Name = "NBA",
            Url = "https://www.thesportsdb.com/api/v1/json/123/eventspastleague.php?id=4387",
            RegexPattern = Notifier.DefaultPattern
        });
        return config;
    }

    public void Save()
    {
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, Options));
    }
}

public class Sport
{
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public string RegexPattern { get; set; } = "";
}

public class EmailSettings
{
    public string From { get; set; } = "no-reply@myapp.com";
    public string To { get; set; } = "user@example.com";
    public string SmtpHost { get; set; } = "localhost";
    public int SmtpPort { get; set; } = 1025;
}

public static class Notifier
{
    public const string DefaultPattern =
        @"(?<home>[\p{L}.]+(?: [\p{L}.]+)?)\s+(?<hg>\d{1,3})\s*[-:]\s*(?<ag>\d{1,3})\s+(?<away>[\p{L}.]+(?: [\p{L}.]+)?)";

    private static readonly HttpClient Client = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
        return client;
    }

    public static async Task<List<string>> FetchResultsAsync(Sport sport)
    {
        string body = await Client.GetStringAsync(sport.Url);

        if (body.TrimStart().StartsWith('{'))
            return ParseApiJson(sport.Name, body);

        string text = HtmlToText(body);
        string pattern = string.IsNullOrWhiteSpace(sport.RegexPattern) ? DefaultPattern : sport.RegexPattern;
        return new List<string> { ParseResult(sport.Name, text, pattern) };
    }

    public static List<string> ParseApiJson(string name, string json)
    {
        var lines = new List<string>();
        using JsonDocument doc = JsonDocument.Parse(json);

        if (!doc.RootElement.TryGetProperty("events", out JsonElement events) ||
            events.ValueKind != JsonValueKind.Array)
        {
            lines.Add($"{name}: keine Spiele gefunden");
            return lines;
        }

        foreach (JsonElement ev in events.EnumerateArray())
        {
            string home = ReadText(ev, "strHomeTeam");
            string away = ReadText(ev, "strAwayTeam");
            string homeScore = ReadText(ev, "intHomeScore");
            string awayScore = ReadText(ev, "intAwayScore");
            string date = ReadText(ev, "dateEvent");

            if (homeScore.Length == 0 || awayScore.Length == 0)
                lines.Add($"{name}: {home} - {away} ({date}) noch nicht gespielt");
            else
                lines.Add($"{name}: {home} {homeScore} : {awayScore} {away} ({date})");
        }

        if (lines.Count == 0)
            lines.Add($"{name}: keine Spiele gefunden");

        return lines;
    }

    private static string ReadText(JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out JsonElement value))
            return "";

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString() ?? "",
            JsonValueKind.Number => value.GetRawText(),
            _ => ""
        };
    }

    public static string HtmlToText(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var unwanted = doc.DocumentNode.SelectNodes("//script|//style");
        if (unwanted != null)
        {
            foreach (HtmlNode node in unwanted.ToList())
                node.Remove();
        }

        var texts = doc.DocumentNode
            .DescendantsAndSelf()
            .Where(n => n.NodeType == HtmlNodeType.Text)
            .Select(n => n.InnerText);

        string text = WebUtility.HtmlDecode(string.Join(" ", texts));
        return Regex.Replace(text, @"\s+", " ").Trim();
    }

    public static string ParseResult(string name, string text, string pattern)
    {
        var match = Regex.Match(text, pattern, RegexOptions.None, TimeSpan.FromSeconds(2));
        if (!match.Success)
            return $"{name}: kein Resultat gefunden";

        if (match.Groups["home"].Success && match.Groups["away"].Success &&
            match.Groups["hg"].Success && match.Groups["ag"].Success)
        {
            return $"{name}: {match.Groups["home"].Value} {match.Groups["hg"].Value} : " +
                   $"{match.Groups["ag"].Value} {match.Groups["away"].Value}";
        }

        if (match.Groups.Count >= 3)
            return $"{name}: {match.Groups[1].Value} - {match.Groups[2].Value}";

        return $"{name}: {match.Value}";
    }

    public static async Task SendEmailAsync(EmailSettings settings, IEnumerable<string> lines)
    {
        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress("Notifier", settings.From));
        msg.To.Add(new MailboxAddress("User", settings.To));
        msg.Subject = $"Sportresultate - {DateTime.Now:yyyy-MM-dd}";
        msg.Body = new TextPart("plain") { Text = string.Join(Environment.NewLine, lines) };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(settings.SmtpHost, settings.SmtpPort, SecureSocketOptions.StartTlsWhenAvailable);
        await smtp.SendAsync(msg);
        await smtp.DisconnectAsync(true);
    }
}
