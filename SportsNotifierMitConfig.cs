// SportsNotifierMitConfig.cs
// Wie SportsNotifier.cs, aber Sportarten, URLs und Email-Einstellungen
// kommen aus appsettings.json statt aus dem Code.
// So kann man neue Spiele hinzufuegen, ohne das Programm neu zu kompilieren.

using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

// 1. Config aus der Datei lesen
string json = File.ReadAllText("appsettings.json");
Config config = JsonSerializer.Deserialize<Config>(json)!;

Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm}] SportsNotifier gestartet");

// 2. Sportarten aus der Config holen und Resultate sammeln
var results = new Dictionary<string, string>();
using var client = new HttpClient();

foreach (var sport in config.Sports)
{
    try
    {
        Console.WriteLine($"Hole Daten von {sport.Name}...");
        string html = await client.GetStringAsync(sport.Url);

        var match = Regex.Match(html, sport.RegexPattern);
        string result = match.Success
            ? $"{sport.Name}: {match.Groups[1].Value} - {match.Groups[2].Value}"
            : $"{sport.Name}: Kein Resultat gefunden";

        results[sport.Name] = result;
        Console.WriteLine(result);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Fehler bei {sport.Name}: {ex.Message}");
        results[sport.Name] = $"{sport.Name}: Fehler - {ex.Message}";
    }
}

// 3. Alle Resultate in einer Email versenden (Adressen ebenfalls aus Config)
var msg = new MimeMessage();
msg.From.Add(new MailboxAddress("Notifier", config.Email.From));
msg.To.Add(new MailboxAddress("User", config.Email.To));
msg.Subject = $"Sportresultate - {DateTime.Now:yyyy-MM-dd}";

var bb = new BodyBuilder();
bb.TextBody = string.Join(Environment.NewLine, results.Values);
msg.Body = bb.ToMessageBody();

using var smtp = new SmtpClient();
await smtp.ConnectAsync(config.Email.SmtpHost, config.Email.SmtpPort, SecureSocketOptions.StartTlsWhenAvailable);
await smtp.SendAsync(msg);
await smtp.DisconnectAsync(true);

Console.WriteLine("Resultat-Email gesendet.");
Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm}] SportsNotifier fertig");

// Einfache Klassen fuer die JSON-Datei (muessen den Schluesseln entsprechen)
class Config
{
    public List<Sport> Sports { get; set; } = new();
    public EmailSettings Email { get; set; } = new();
}

class Sport
{
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public string RegexPattern { get; set; } = "";
}

class EmailSettings
{
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public string SmtpHost { get; set; } = "localhost";
    public int SmtpPort { get; set; } = 1025;
}
