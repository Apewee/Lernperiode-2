# Lernperiode-2
----

**16.10.2026**
Habe vs code mit vc cod**ium** ersezt weil ich meistens auf linux arbeite nacher auch noch kurzen number generator gemacht (ungefähr 20 minuten gebraucht bis es optimal ausgesehen hat)
Angefangen mit brainstorming für ein gutes projekt für diese Lernperidode

Lernpackete für nächstes mal:
- Complete Projekt idee mit genauen anweisungen erstellen und notieren
- Erste recherche zu dem Projekt erstellen und wie man es umsetzen kann

**22.10.2026**
Ich habe mich informiert was für eine App ich machen will und ich werde einen Sportresultats notifier machen , er soll das web nach bestimmten spielen suchen und diese mir automatisch via email schicken
Ich habe mich auch informiert wie ich das umsetzten soll und in der Dokumentation von c# webcrawlern nachgeschaut
Ich denke das dieses programm realistisch ist und das ich es schaffen sollte

**23.10.2026**
Ich habe herausgefunden wie man ? anstatt "if else if" benutzt.
Ich habe mich dazu informiert wie man Emails mit C# versendet und dabei die Ganze anleitung von https://dometrain.com/blog/sending-email-with-dotnet/ befolgt.

Lernpacket hausaufgabe:
- simples .NET script schreiben welche eine simple Email an eine bestimmte addresse schickt

**26.10.2026** (Uploaded am 30.10.2026 weil ich vergessen habe changes zu commiting)
Ich habe genau dieses script geschrieben welches eine simple email macht mit einer simplen nachricht man muss jedoch immer noch einen privaten email host server auf dem eigenen laptop einrichten welches ich am nächsten mache
(File name ist : SendEmail.cs)

**30.10.2026**
Ich habe angefangen den Sportresultats-Notifier umzusetzen. Zuerst habe ich einen einfachen HTTP-Request geschrieben, der eine Sportresultats-Seite holt und den HTML-Text ausgibt, damit ich sehe was ich bekomme.

Lernpackete für nächstesmal:
- HTML der Sportseite analysieren und das richtige Resultat finden
- Ergebnis aus dem HTML herausparsen

Lernpacket hausaufgabe:
- simples .NET script schreiben welches eine Sportseite per HTTP holt und den Text ausgibt
(File name ist : FetchSportsPage.cs)

**02.11.2026**
Ich habe mit Regex versucht das Resultat aus dem HTML herauszuholen. Funktioniert noch nicht perfekt aber ich verstehe jetzt wie man mit Regex Gruppen arbeitet.

Lernpackete für nächstesmal:
- Email mit dem geparsten Resultat versenden
- Fehlerbehandlung wenn die Seite nicht erreichbar ist

Lernpacket hausaufgabe:
- simples .NET script schreiben welches ein Resultat aus einem HTML-String parses
(File name ist : ParseResult.cs)

**05.11.2026**
Ich habe das Email-Script vom 26.10 erweitert, so dass jetzt ein Sportresultat in der Nachricht steht. Benutzt wieder MailKit und den lokalen SMTP-Server.

Lernpackete für nächstesmal:
- HTTP-Request, Parsen und Email in einem Programm verbinden

Lernpacket hausaufgabe:
- simples .NET script schreiben welche eine Email mit einem Sportresultat verschickt
(File name ist : SendResultEmail.cs)

**09.11.2026**
Ich habe alles zusammengefügt: Seite holen, Resultat parsen, Email versenden. Es ist noch sehr simpel und nicht robust aber der Notifier läuft einmal durch.

Lernpackete für nächstesmal:
- Regelmässig automatisch laufen lassen (Timer/Cron)
- Mehrere Spiele unterstützen

Lernpacket hausaufgabe:
- simples .NET script schreiben welches den kompletten Sportresultats-Notifier einmal durchlauft
(File name ist : SportsNotifier.cs)

**27.11.2026**
Ich habe das erste Arbeitspaket aus `Arbeitspakete.md` umgesetzt: Die Sportarten, URLs und Email-Adressen stehen jetzt in einer `appsettings.json` statt im Code. Der Notifier liest diese Datei beim Start mit `JsonSerializer` ein. Wenn ich ein neues Spiel hinzufügen will, muss ich nur die JSON-Datei ändern und nicht mehr das Programm neu kompilieren.

Lernpackete für nächstesmal:
- Resultate aus dem HTML lesen ohne Regex (HtmlAgilityPack)
- Config-Datei mit Spielplätzen füllen die wirklich funktionieren

Lernpacket hausaufgabe:
- simples .NET script schreiben welches Einstellungen aus einer JSON-Datei liest
(File name ist : SportsNotifierMitConfig.cs)

**04.12.2026**
Ich habe meinen Code analysieren lassen und dabei Fehler gefunden: Bei einigen Dateien fehlte `using MailKit.Security;` und die Regex hat HTML-Tags mitgelesen. Danach habe ich alles in eine Windows-Forms-App zusammengefasst. Sie ist im schwarz-weissen Stil gemacht und man kann Sportarten direkt im Fenster hinzufügen und speichern. Ausserdem gibt es jetzt einen Timer, der automatisch alle X Minuten Resultate holt und per Email schickt.

Lernpackete für nächstesmal:
- Eine echte Sportseite oder eine kostenlose Sport-API (z. B. TheSportsDB) finden und in der App eintragen
- Resultate mit HtmlAgilityPack aus dem HTML lesen statt mit Regex (AP2)
- Ein xUnit-Testprojekt erstellen und die Methode `ParseResult` mit 3 Beispielen testen (AP4)

Lernpacket hausaufgabe:
- simples .NET script schreiben welches den Notifier als Windows-Forms-App mit Timer umsetzt
(File name ist : SportsNotifierForms/SportsNotifierForms.cs)

Lernpacket hausaufgabe für nächstesmal:
- simples .NET script schreiben welches mit HtmlAgilityPack ein Resultat aus einem HTML-String liest
(File name ist : ParseMitHtmlAgilityPack.cs)

**11.12.2026**
Mit KI-Unterstützung habe ich heute die drei Lernpakete vom 04.12 umgesetzt. Als echte Datenquelle benutze ich jetzt die kostenlose API von TheSportsDB (Test-Key `123`), sie liefert JSON mit den letzten Spielen der Premier League und der NBA. Die App erkennt selber, ob eine URL JSON oder HTML zurückgibt. HTML wird jetzt mit HtmlAgilityPack in Text umgewandelt statt mit Regex. Damit ich die Logik testen kann, habe ich das Projekt aufgeteilt: `SportsNotifier.Core` (Logik), `SportsNotifierForms` (Fenster) und `SportsNotifier.Tests` (6 xUnit-Tests). Die Tests laufen auch auf Linux mit `dotnet test SportsNotifier.Tests`.

Lernpacket hausaufgabe:
- simples .NET script schreiben welches mit HtmlAgilityPack ein Resultat aus einem HTML-String liest
(File name ist : ParseMitHtmlAgilityPack.cs)

Arbeitspakete als Hausaufgabe bis 18.12 (6 AP, siehe `Arbeitspakete.md`):
- Verlauf: gesendete Resultate in einer Datei `verlauf.csv` speichern und beim Start wieder einlesen
- Nur neue Resultate per Email schicken (mit dem Verlauf vergleichen)
- Echte Email verschicken (SMTP mit Login), Passwort aus einer Umgebungsvariable statt aus der JSON-Datei
- Lieblingsteams als Liste in der App eintragen und nur deren Spiele anzeigen
- App auf Windows testen und einen Screenshot für das README machen
- Projektabschluss vorbereiten: Abschnitt `## fertiges Projekt` und Reflexion im README

---

## Projektstatus

Die folgenden Verbesserungen wurden vorgenommen:

### SportsNotifier.cs — Große Überarbeitung
- **Mehrere Spiele**: `SportConfig`-Record mit Name, URL, Regex-Muster; vorkonfiguriert: Football und Basketball (erweiterbar)
- **Fehlerbehandlung**: Try/catch pro Sport-Abruf — individuelle Fehler stürzen den ganzen Lauf nicht
- **Strukturiertes Ergebnis**: Ergebnisse in einem Dictionary gesammelt, bevor eine einzige Email versendet wird
- **Modulares Design**: `SendEmailAsync` als wiederverwendbare Methode extrahiert
- **Zeitstempel-Logging**: Start- und End-Zeitstempel in der Konsolenausgabe
- **Namespace**: `SportsNotifier` um die `Program`-Klasse

### Architektur
Der Notifier folgt nun einem sauberen Ablauf:
1. Über konfigurierte Sportarten iterieren (`SportConfig`-Records mit Name, URL, Regex-Muster)
2. Jede Seite per `HttpClient` laden
3. Ergebnisse mit individuellen Regex-Mustern parsen
4. Alle Ergebnisse sammeln und eine Email mit allen Ergebnissen senden
5. Fehlerbehandlung pro Sportart verhindert einen totalen Absturz

### SportsNotifierMitConfig.cs — Konfiguration ausgelagert (AP1)
- **appsettings.json**: Sportarten, URLs, Regex-Muster und Email-Einstellungen sind jetzt in einer Datei
- **JsonSerializer**: liest die Datei beim Start ein — neue Spiele ohne Neu-Kompilieren
- **Alte Datei bleibt**: `SportsNotifier.cs` bleibt als Referenz erhalten

### SportsNotifierForms — Windows-Forms-App mit Tests
```
SportsNotifier.Core/     Logik: Config, API/HTML holen, parsen, Email
SportsNotifierForms/     Fenster im Schwarz-Weiss-Stil (nur Windows)
SportsNotifier.Tests/    xUnit-Tests für die Logik
```
- **Starten (Windows):** `dotnet run --project SportsNotifierForms`
- **Tests (Windows/Linux):** `dotnet test SportsNotifier.Tests`
- **Datenquelle:** TheSportsDB-API, z. B. `https://www.thesportsdb.com/api/v1/json/123/eventspastleague.php?id=4328` (Premier League)
- **Config:** `appsettings.json` wird beim ersten Start neben der `.exe` angelegt

### Offene Punkte aus den Lernnotizen
- [x] Konfiguration auslagern (`appsettings.json`) — erledigt am 27.11.2026
- [x] Timer für regelmässige Ausführung hinzufügen — erledigt am 04.12.2026 (Windows-Forms-App)
- [x] Echte Datenquelle (TheSportsDB-API) — erledigt am 11.12.2026
- [x] HTML mit HtmlAgilityPack lesen statt Regex — erledigt am 11.12.2026
- [x] xUnit-Tests für den Parser — erledigt am 11.12.2026
- [ ] Verlauf in Datei speichern und nur neue Resultate mailen

Die individuellen Lerndateien (`FetchSportsPage.cs`, `ParseResult.cs`, `SendEmail.cs`, `SendResultEmail.cs`) bleiben als Referenz für den schrittweisen Lernweg erhalten.
