using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using SportsNotifier.Core;

namespace SportsNotifierApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
    }
}

public class MainForm : Form
{
    private static readonly Color Ink = Color.White;
    private static readonly Color Paper = Color.Black;
    private static readonly Color Dust = Color.FromArgb(70, 70, 70);
    private static readonly Font Mono = new("Courier New", 10F, FontStyle.Bold);
    private static readonly Font MonoBig = new("Courier New", 12F, FontStyle.Bold);

    private Config _config;
    private readonly List<string> _lastResults = new();
    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly History _history = new();
    private bool _busy;

    private readonly ListBox _lstSports = new();
    private readonly TextBox _txtName = new();
    private readonly TextBox _txtUrl = new();
    private readonly TextBox _txtRegex = new();
    private readonly TextBox _txtLog = new();
    private readonly TextBox _txtTeams = new();
    private readonly CheckBox _chkAuto = new();
    private readonly NumericUpDown _numInterval = new();
    private readonly Label _lblStatus = new();
    private readonly Button _btnAdd;
    private readonly Button _btnRemove;
    private readonly Button _btnSave;
    private readonly Button _btnFetch;
    private readonly Button _btnMail;

    public MainForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Text = "Sports Notifier";
        BackColor = Paper;
        ForeColor = Ink;
        Font = Mono;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(920, 715);

        var header = new Label
        {
            Location = new Point(20, 10),
            Size = new Size(880, 90),
            Font = MonoBig,
            ForeColor = Ink,
            BackColor = Paper,
            TextAlign = ContentAlignment.MiddleCenter,
            Text = BuildBanner()
        };
        Controls.Add(header);

        var sportsPanel = new RusticPanel("SPORTARTEN") { Location = new Point(20, 110), Size = new Size(420, 400), Font = Mono };

        Style(_lstSports);
        _lstSports.BorderStyle = BorderStyle.FixedSingle;
        _lstSports.Location = new Point(15, 30);
        _lstSports.Size = new Size(390, 150);
        _lstSports.SelectedIndexChanged += (s, e) => ShowSelectedSport();
        sportsPanel.Controls.Add(_lstSports);

        sportsPanel.Controls.Add(MakeLabel("NAME", 15, 190));
        sportsPanel.Controls.Add(MakeTextBox(_txtName, 15, 210));
        sportsPanel.Controls.Add(MakeLabel("URL", 15, 240));
        sportsPanel.Controls.Add(MakeTextBox(_txtUrl, 15, 260));
        sportsPanel.Controls.Add(MakeLabel("REGEX (nur HTML, leer = Standard)", 15, 290));
        sportsPanel.Controls.Add(MakeTextBox(_txtRegex, 15, 310));

        _btnAdd = MakeButton("[ SETZEN ]", 15, 348, 120, (s, e) => AddOrUpdateSport());
        _btnRemove = MakeButton("[ WEG ]", 143, 348, 120, (s, e) => RemoveSport());
        _btnSave = MakeButton("[ SPEICHERN ]", 271, 348, 134, (s, e) => SaveConfig());
        sportsPanel.Controls.AddRange(new Control[] { _btnAdd, _btnRemove, _btnSave });
        Controls.Add(sportsPanel);

        var logPanel = new RusticPanel("PROTOKOLL") { Location = new Point(460, 110), Size = new Size(440, 400), Font = Mono };
        Style(_txtLog);
        _txtLog.Multiline = true;
        _txtLog.ReadOnly = true;
        _txtLog.ScrollBars = ScrollBars.Vertical;
        _txtLog.BorderStyle = BorderStyle.None;
        _txtLog.Location = new Point(15, 30);
        _txtLog.Size = new Size(410, 355);
        logPanel.Controls.Add(_txtLog);
        Controls.Add(logPanel);

        var teamsPanel = new RusticPanel("LIEBLINGSTEAMS (mit Komma, leer = alle)") { Location = new Point(20, 525), Size = new Size(880, 80), Font = Mono };
        Style(_txtTeams);
        _txtTeams.BorderStyle = BorderStyle.FixedSingle;
        _txtTeams.Location = new Point(15, 38);
        _txtTeams.Width = 680;
        teamsPanel.Controls.Add(_txtTeams);
        teamsPanel.Controls.Add(MakeButton("[ UEBERNEHMEN ]", 710, 31, 155, (s, e) => ApplyTeams()));
        Controls.Add(teamsPanel);

        var controlPanel = new RusticPanel("STEUERUNG") { Location = new Point(20, 615), Size = new Size(880, 85), Font = Mono };

        _btnFetch = MakeButton("[ RESULTATE HOLEN ]", 15, 30, 210, async (s, e) => await FetchAllAsync());
        _btnMail = MakeButton("[ E-MAIL SENDEN ]", 235, 30, 190, async (s, e) => await SendMailAsync());
        controlPanel.Controls.Add(_btnFetch);
        controlPanel.Controls.Add(_btnMail);

        Style(_chkAuto);
        _chkAuto.Appearance = System.Windows.Forms.Appearance.Button;
        _chkAuto.FlatStyle = FlatStyle.Flat;
        _chkAuto.FlatAppearance.BorderColor = Ink;
        _chkAuto.FlatAppearance.BorderSize = 2;
        _chkAuto.FlatAppearance.CheckedBackColor = Dust;
        _chkAuto.FlatAppearance.MouseOverBackColor = Dust;
        _chkAuto.TextAlign = ContentAlignment.MiddleCenter;
        _chkAuto.Text = "[ AUTO: AUS ]";
        _chkAuto.Location = new Point(445, 30);
        _chkAuto.Size = new Size(150, 34);
        _chkAuto.CheckedChanged += (s, e) => ToggleAuto();
        controlPanel.Controls.Add(_chkAuto);

        Style(_numInterval);
        _numInterval.BorderStyle = BorderStyle.FixedSingle;
        _numInterval.Minimum = 1;
        _numInterval.Maximum = 1440;
        _numInterval.Location = new Point(605, 36);
        _numInterval.Size = new Size(65, 24);
        _numInterval.ValueChanged += (s, e) => UpdateInterval();
        controlPanel.Controls.Add(_numInterval);
        controlPanel.Controls.Add(MakeLabel("MIN", 675, 39));

        Style(_lblStatus);
        _lblStatus.AutoSize = true;
        _lblStatus.Location = new Point(725, 39);
        _lblStatus.Text = "BEREIT.";
        controlPanel.Controls.Add(_lblStatus);
        Controls.Add(controlPanel);

        ResumeLayout(false);

        _config = LoadConfig();
        _txtTeams.Text = string.Join(", ", _config.FavoriteTeams);
        LoadHistory();
        _numInterval.Value = Math.Clamp(_config.IntervalMinutes, 1, 1440);
        _timer.Tick += async (s, e) => await AutoRunAsync();
        RefreshList();
    }

    private Config LoadConfig()
    {
        try
        {
            var config = Config.Load();
            Log($"Konfiguration geladen: {config.Sports.Count} Sportart(en).");
            if (config.Sports.Any(s => s.Url.Contains("example.com")))
                Log("! Hinweis: example.com-URLs sind Platzhalter, echte Seite eintragen.");
            return config;
        }
        catch (Exception ex)
        {
            Log($"! appsettings.json kaputt: {ex.Message}");
            return new Config();
        }
    }

    private void LoadHistory()
    {
        try
        {
            _history.Load();
            Log($"Verlauf geladen: {_history.Entries.Count} Resultat(e) schon gesendet.");
        }
        catch (Exception ex)
        {
            Log($"! verlauf.csv konnte nicht gelesen werden: {ex.Message}");
        }
    }

    private void ApplyTeams()
    {
        _config.FavoriteTeams = Notifier.ParseTeams(_txtTeams.Text);
        _txtTeams.Text = string.Join(", ", _config.FavoriteTeams);
        Log(_config.FavoriteTeams.Count == 0
            ? "~ Keine Lieblingsteams: alle Spiele werden angezeigt."
            : $"~ Lieblingsteams: {string.Join(", ", _config.FavoriteTeams)}");
    }

    private async Task FetchAllAsync()
    {
        if (_busy) return;
        if (_config.Sports.Count == 0)
        {
            Log("! Keine Sportarten eingetragen.");
            return;
        }

        SetBusy(true, "HOLE DATEN ...");
        _lastResults.Clear();
        Log("---------- Resultate holen ----------");
        try
        {
            foreach (var sport in _config.Sports)
            {
                List<string> lines;
                try
                {
                    lines = Notifier.FilterByTeams(await Notifier.FetchResultsAsync(sport), _config.FavoriteTeams);
                    if (lines.Count == 0)
                        lines.Add($"{sport.Name}: keine Spiele der Lieblingsteams");
                }
                catch (Exception ex)
                {
                    lines = new List<string> { $"{sport.Name}: FEHLER - {ex.Message}" };
                }
                foreach (string line in lines)
                {
                    _lastResults.Add(line);
                    Log(line);
                }
            }
        }
        finally
        {
            SetBusy(false, "BEREIT.");
        }
    }

    private async Task SendMailAsync()
    {
        if (_busy) return;
        if (_lastResults.Count == 0)
        {
            Log("! Zuerst Resultate holen.");
            return;
        }

        List<string> newResults = _history.FilterNew(_lastResults);
        if (newResults.Count == 0)
        {
            Log("= Keine neuen Resultate, keine E-Mail gesendet.");
            return;
        }

        SetBusy(true, "SENDE ...");
        try
        {
            await Notifier.SendEmailAsync(_config.Email, newResults);
            _history.Add(newResults);
            Log($"@ {newResults.Count} neue(s) Resultat(e) an {_config.Email.To} gesendet.");
        }
        catch (Exception ex)
        {
            Log($"! E-Mail-Fehler: {ex.Message}");
            Log($"  (laeuft ein SMTP-Server auf {_config.Email.SmtpHost}:{_config.Email.SmtpPort}?)");
        }
        finally
        {
            SetBusy(false, "BEREIT.");
        }
    }

    private async Task AutoRunAsync()
    {
        if (_busy) return;
        Log("~ automatischer Durchlauf");
        await FetchAllAsync();
        await SendMailAsync();
    }

    private void ToggleAuto()
    {
        _chkAuto.Text = _chkAuto.Checked ? "[ AUTO: AN ]" : "[ AUTO: AUS ]";
        UpdateInterval();
        _timer.Enabled = _chkAuto.Checked;
        Log(_chkAuto.Checked
            ? $"~ Automatik an: alle {_numInterval.Value} Minuten."
            : "~ Automatik aus.");
    }

    private void UpdateInterval()
    {
        int minutes = (int)_numInterval.Value;
        _timer.Interval = minutes * 60_000;
        if (_config != null)
            _config.IntervalMinutes = minutes;
    }

    private void AddOrUpdateSport()
    {
        string name = _txtName.Text.Trim();
        string url = _txtUrl.Text.Trim();
        string pattern = _txtRegex.Text.Trim();

        if (name.Length == 0)
        {
            Log("! Name fehlt.");
            return;
        }
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            Log("! URL ungueltig (muss mit http:// oder https:// beginnen).");
            return;
        }
        if (pattern.Length == 0)
            pattern = Notifier.DefaultPattern;
        try
        {
            _ = new Regex(pattern);
        }
        catch (ArgumentException ex)
        {
            Log($"! Regex ungueltig: {ex.Message}");
            return;
        }

        var sport = new Sport { Name = name, Url = url, RegexPattern = pattern };
        int index = _config.Sports.FindIndex(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            _config.Sports[index] = sport;
            Log($"~ {name} aktualisiert.");
        }
        else
        {
            _config.Sports.Add(sport);
            Log($"+ {name} hinzugefuegt.");
        }
        RefreshList();
    }

    private void RemoveSport()
    {
        int i = _lstSports.SelectedIndex;
        if (i < 0)
        {
            Log("! Zuerst eine Sportart auswaehlen.");
            return;
        }
        string name = _config.Sports[i].Name;
        _config.Sports.RemoveAt(i);
        Log($"- {name} entfernt.");
        RefreshList();
    }

    private void SaveConfig()
    {
        try
        {
            _config.Save();
            Log($"# Gespeichert: {Config.FilePath}");
        }
        catch (Exception ex)
        {
            Log($"! Speichern fehlgeschlagen: {ex.Message}");
        }
    }

    private void RefreshList()
    {
        _lstSports.Items.Clear();
        foreach (var sport in _config.Sports)
            _lstSports.Items.Add($"> {sport.Name}");
    }

    private void ShowSelectedSport()
    {
        int i = _lstSports.SelectedIndex;
        if (i < 0 || i >= _config.Sports.Count) return;
        var sport = _config.Sports[i];
        _txtName.Text = sport.Name;
        _txtUrl.Text = sport.Url;
        _txtRegex.Text = sport.RegexPattern;
    }

    private void SetBusy(bool busy, string status)
    {
        _busy = busy;
        _btnFetch.Enabled = !busy;
        _btnMail.Enabled = !busy;
        _lblStatus.Text = status;
    }

    private void Log(string text)
    {
        _txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
    }

    private static string BuildBanner()
    {
        const int width = 56;
        string line = "+" + new string('=', width) + "+";
        string Center(string s) => "|" + s.PadLeft((width + s.Length) / 2).PadRight(width) + "|";
        return string.Join(Environment.NewLine,
            line,
            Center("S P O R T S   -   N O T I F I E R"),
            Center("resultate . regex . e-mail . anno 2026"),
            line);
    }

    private static T Style<T>(T control) where T : Control
    {
        control.BackColor = Paper;
        control.ForeColor = Ink;
        control.Font = Mono;
        return control;
    }

    private static Label MakeLabel(string text, int x, int y)
    {
        var label = Style(new Label());
        label.Text = text;
        label.AutoSize = true;
        label.Location = new Point(x, y);
        return label;
    }

    private static TextBox MakeTextBox(TextBox box, int x, int y)
    {
        Style(box);
        box.BorderStyle = BorderStyle.FixedSingle;
        box.Location = new Point(x, y);
        box.Width = 390;
        return box;
    }

    private static Button MakeButton(string text, int x, int y, int width, EventHandler onClick)
    {
        var button = Style(new Button());
        button.Text = text;
        button.Location = new Point(x, y);
        button.Size = new Size(width, 34);
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
        button.FlatAppearance.BorderColor = Ink;
        button.FlatAppearance.BorderSize = 2;
        button.FlatAppearance.MouseOverBackColor = Dust;
        button.FlatAppearance.MouseDownBackColor = Color.Gray;
        button.Click += onClick;
        return button;
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try
        {
            int on = 1;
            DwmSetWindowAttribute(Handle, 20, ref on, sizeof(int));
        }
        catch
        {
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Dispose();
        base.OnFormClosed(e);
    }
}

public class RusticPanel : Panel
{
    private readonly string _title;

    public RusticPanel(string title)
    {
        _title = title;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.Black;
        ForeColor = Color.White;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var outer = new Rectangle(1, 10, Width - 3, Height - 12);
        using (var thick = new Pen(Color.White, 2))
            e.Graphics.DrawRectangle(thick, outer);
        using (var thin = new Pen(Color.White, 1))
            e.Graphics.DrawRectangle(thin, Rectangle.Inflate(outer, -5, -5));

        if (_title.Length > 0)
        {
            string text = $" {_title} ";
            Size size = TextRenderer.MeasureText(text, Font);
            var box = new Rectangle(18, 0, size.Width, size.Height);
            e.Graphics.FillRectangle(Brushes.Black, box);
            TextRenderer.DrawText(e.Graphics, text, Font, box.Location, Color.White);
        }
    }
}
