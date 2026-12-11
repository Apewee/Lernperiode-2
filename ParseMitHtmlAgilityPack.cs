// ParseMitHtmlAgilityPack.cs
// Wie ParseResult.cs, aber mit HtmlAgilityPack statt Regex.
// Starten (.NET 10): dotnet run ParseMitHtmlAgilityPack.cs

#:package HtmlAgilityPack@1.11.71

using HtmlAgilityPack;

string html = """
<div class="result"><span class="home">FC A</span><span class="score">2 - 1</span><span class="away">FC B</span></div>
<div class="result"><span class="home">FC C</span><span class="score">0 - 3</span><span class="away">FC D</span></div>
""";

var doc = new HtmlDocument();
doc.LoadHtml(html);

var results = doc.DocumentNode.SelectNodes("//div[@class='result']");
if (results == null)
{
    Console.WriteLine("Kein Resultat gefunden.");
    return;
}

foreach (var result in results)
{
    string home = result.SelectSingleNode(".//span[@class='home']")?.InnerText.Trim() ?? "?";
    string score = result.SelectSingleNode(".//span[@class='score']")?.InnerText.Trim() ?? "?";
    string away = result.SelectSingleNode(".//span[@class='away']")?.InnerText.Trim() ?? "?";

    Console.WriteLine($"Heim: {home}  Resultat: {score}  Gast: {away}");
}
