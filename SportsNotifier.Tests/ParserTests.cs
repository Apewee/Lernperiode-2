using SportsNotifier.Core;
using Xunit;

namespace SportsNotifier.Tests;

public class ParserTests
{
    [Fact]
    public void ParseResult_FindetTeamsUndTore()
    {
        string result = Notifier.ParseResult("Test", "FC Basel 2 - 1 FC Zürich", Notifier.DefaultPattern);

        Assert.Equal("Test: FC Basel 2 : 1 FC Zürich", result);
    }

    [Fact]
    public void ParseResult_OhneResultat_GibtHinweis()
    {
        string result = Notifier.ParseResult("Test", "Heute kein Spiel", Notifier.DefaultPattern);

        Assert.Equal("Test: kein Resultat gefunden", result);
    }

    [Fact]
    public void HtmlToText_EntferntTagsUndScripts()
    {
        string html = "<div>FC A</div><script>var x = '9 - 9';</script><span>2 - 1</span>";

        string text = Notifier.HtmlToText(html);

        Assert.Equal("FC A 2 - 1", text);
    }

    [Fact]
    public void ParseApiJson_GespieltesSpiel()
    {
        string json = """
        {"events":[{"strHomeTeam":"Tottenham Hotspur","strAwayTeam":"Arsenal","intHomeScore":"1","intAwayScore":"1","dateEvent":"2026-12-06"}]}
        """;

        List<string> lines = Notifier.ParseApiJson("EPL", json);

        Assert.Single(lines);
        Assert.Equal("EPL: Tottenham Hotspur 1 : 1 Arsenal (2026-12-06)", lines[0]);
    }

    [Fact]
    public void ParseApiJson_NochNichtGespielt()
    {
        string json = """
        {"events":[{"strHomeTeam":"A","strAwayTeam":"B","intHomeScore":null,"intAwayScore":null,"dateEvent":"2026-12-20"}]}
        """;

        List<string> lines = Notifier.ParseApiJson("EPL", json);

        Assert.Equal("EPL: A - B (2026-12-20) noch nicht gespielt", lines[0]);
    }

    [Fact]
    public void ParseApiJson_KeineEvents()
    {
        List<string> lines = Notifier.ParseApiJson("EPL", """{"events":null}""");

        Assert.Equal("EPL: keine Spiele gefunden", lines[0]);
    }
}
