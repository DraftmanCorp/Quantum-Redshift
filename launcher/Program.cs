using System.Diagnostics;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace QRLauncher;

internal sealed class LauncherConfig
{
    public string Lang { get; set; } = "it";
    public string SourcePath { get; set; } = "";
    public string GithubRepo { get; set; } = "TGP482/QuantumRedshift-XBERecomp";
    public string DisplayMode { get; set; } = "borderless";
    public string Resolution { get; set; } = "0x0";
    public string Renderer { get; set; } = "d3d12";
    public bool UnlockFps { get; set; } = false;
    public int FpsCap { get; set; } = 60;
    public bool Vsync { get; set; } = true;
    public int RenderPercent { get; set; } = 100;
    public int Aniso { get; set; } = 0;
    public bool Hdr { get; set; } = true;
    public bool CustomTextures { get; set; } = true;
    public int Antialias { get; set; } = 0;
    public string ShaderQuality { get; set; } = "high";
    public bool UseCustomSaves { get; set; } = false;
    public string SavesDir { get; set; } = "";
    public int GameLanguage { get; set; } = 1;
    public bool CopyAssets { get; set; } = false;
    public bool OverlayEnabled { get; set; } = true;
    public int OverlayKey { get; set; } = 115;
    public int OverlayPad1 { get; set; } = 1;
    public int OverlayPad2 { get; set; } = 2;
}

internal sealed class LauncherSettings
{
    public string Tag { get; set; } = "";
    public string Url { get; set; } = "";
}

internal static class Program
{
    public const string LauncherVersion = "0.1.0";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private const string GameExe = "QuantumRedshift.exe";
    private const string CodeDll = "QuantumRedshift.dll";

    private readonly string _dir = AppContext.BaseDirectory;
    private readonly string _configPath;
    private LauncherConfig _cfg = new();
    private string _releaseUrl = "";

    private readonly ComboBox _cbLang = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly Panel _top = new() { Dock = DockStyle.Top, Height = 40 };
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };

    // game tab
    private readonly Label _lblSource = new(), _lblSrcStatus = new(), _lblCode = new(), _lblMsg = new();
    private readonly TextBox _txtSource = new() { ReadOnly = true, Width = 520 };
    private readonly Button _btnPickIso = new(), _btnPickFolder = new(), _btnPlay = new(), _btnRecompile = new(), _btnShortcut = new();
    private readonly RadioButton _rbUseSource = new(), _rbCopyAssets = new();
    private readonly CheckBox _chkOverlay = new();
    private readonly Label _lblOverlayKey = new(), _lblOverlayPads = new(), _lblOverlayHint = new(), _lblOverlayMsg = new();
    private readonly Button _btnOverlayKey = new() { Size = new Size(170, 30), TabStop = true };
    private readonly ComboBox _cbOverlayPad1 = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly ComboBox _cbOverlayPad2 = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private bool _captureKey;
    private bool _loading;

    // graphics tab
    private readonly Label _lblDisplayMode = new(), _lblRes = new(), _lblRenderer = new(), _lblFps = new(), _lblFpsCap = new(),
        _lblRenderScale = new(), _lblAniso = new(), _lblAA = new(), _lblShader = new(), _lblExtraNote = new(), _lblGfxMsg = new();
    private readonly ComboBox _cbDisplayMode = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly ComboBox _cbResolution = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly ComboBox _cbRenderer = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly ComboBox _cbFpsCap = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly ComboBox _cbRenderPercent = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly ComboBox _cbAniso = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly ComboBox _cbAA = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly ComboBox _cbShader = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly CheckBox _chkUnlockFps = new(), _chkVsync = new(), _chkHdr = new(), _chkCustomTex = new();
    private readonly Button _btnApply = new();

    // saves tab
    private readonly Label _lblSaveLoc = new(), _lblSavesHint = new(), _lblGameLang = new(), _lblLauncherLang = new(), _lblSavesMsg = new();
    private readonly RadioButton _rbDefault = new(), _rbCustom = new();
    private readonly TextBox _txtSavesDir = new() { Width = 420 };
    private readonly Button _btnBrowseSaves = new(), _btnApplySaves = new();
    private readonly ComboBox _cbGameLang = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };

    // about tab
    private readonly Label _lblVersion = new(), _lblRepo = new(), _lblCredits = new(), _lblUpdate = new();
    private readonly TextBox _txtRepo = new() { Width = 320 };
    private readonly Button _btnCheckUpdates = new(), _btnOpenRelease = new() { Enabled = false };

    public MainForm()
    {
        _configPath = Path.Combine(_dir, "launcher_settings.json");
        LoadConfig();

        Text = Strings.T("appTitle");
        Width = 860;
        Height = 640;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 560);
        Font = new Font("Segoe UI", 9.5f);
        KeyPreview = true;
        string icon = Path.Combine(_dir, "assets", "icon.ico");
        if (File.Exists(icon)) { try { Icon = new Icon(icon); } catch { } }

        // language selector top right
        _cbLang.Items.AddRange(new object[] { "Italiano", "English", "Français", "Deutsch", "Español" });
        _cbLang.SelectedIndex = Math.Max(0, Array.IndexOf(Strings.Codes, _cfg.Lang));
        Strings.Set(Strings.Codes[_cbLang.SelectedIndex]);
        _cbLang.SelectedIndexChanged += (_, _) =>
        {
            Strings.Set(Strings.Codes[_cbLang.SelectedIndex]);
            _cfg.Lang = Strings.Code;
            RefreshTexts();
        };

        _lblLauncherLang.Location = new Point(0, 10);
        _top.Controls.Add(_lblLauncherLang);
        _cbLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _top.Controls.Add(_cbLang);

        _tabs.TabPages.Add(BuildGameTab());
        _tabs.TabPages.Add(BuildGraphicsTab());
        _tabs.TabPages.Add(BuildSavesTab());
        _tabs.TabPages.Add(BuildAboutTab());

        Controls.Add(_tabs);
        Controls.Add(_top);

        LoadFromConfig();
        RefreshTexts();
        Resize += (_, _) => PlaceLangControls();
        RefreshSourceStatus();
        RefreshCodeStatus();
    }

    // ---------- helpers ----------

    private static Label Lbl(Control parent, int x, int y, int w = 260) => new() { Location = new Point(x, y), AutoSize = false, Width = w, Height = 24, TextAlign = ContentAlignment.MiddleLeft };

    private TabPage Page(string key)
    {
        return new TabPage(key) { Padding = new Padding(12), Tag = key };
    }

    private TabPage BuildGameTab()
    {
        var p = Page("tabGame");
        _lblSource.Location = new Point(16, 16); _lblSource.AutoSize = true; _lblSource.Tag = "lblSource";
        _txtSource.Location = new Point(16, 44);
        _btnPickIso.Location = new Point(16, 80); _btnPickIso.Size = new Size(140, 30); _btnPickIso.Tag = "btnPickIso";
        _btnPickFolder.Location = new Point(164, 80); _btnPickFolder.Size = new Size(140, 30); _btnPickFolder.Tag = "btnPickFolder";
        _rbUseSource.Location = new Point(16, 122); _rbUseSource.AutoSize = true; _rbUseSource.Tag = "rbUseSource";
        _rbCopyAssets.Location = new Point(16, 148); _rbCopyAssets.AutoSize = true; _rbCopyAssets.Tag = "rbCopyAssets";
        _lblSrcStatus.Location = new Point(16, 182); _lblSrcStatus.AutoSize = true;
        _lblCode.Location = new Point(16, 220); _lblCode.AutoSize = true;
        _lblMsg.Location = new Point(16, 248); _lblMsg.AutoSize = true; _lblMsg.ForeColor = Color.DimGray;
        _btnPlay.Location = new Point(16, 288); _btnPlay.Size = new Size(170, 40); _btnPlay.Tag = "btnPlay";
        _btnRecompile.Location = new Point(196, 288); _btnRecompile.Size = new Size(190, 40); _btnRecompile.Tag = "btnRecompile";
        _btnShortcut.Location = new Point(396, 288); _btnShortcut.Size = new Size(290, 40); _btnShortcut.Tag = "btnShortcut";
        _chkOverlay.Location = new Point(16, 352); _chkOverlay.AutoSize = true; _chkOverlay.Tag = "chkOverlay";
        _lblOverlayKey.Location = new Point(16, 396); _lblOverlayKey.AutoSize = true; _lblOverlayKey.Tag = "lblOverlayKey";
        _btnOverlayKey.Location = new Point(270, 391);
        _lblOverlayPads.Location = new Point(16, 440); _lblOverlayPads.AutoSize = true; _lblOverlayPads.Tag = "lblOverlayPads";
        _cbOverlayPad1.Location = new Point(270, 436);
        var plus = new Label { Text = "+", Location = new Point(386, 440), AutoSize = true };
        _cbOverlayPad2.Location = new Point(406, 436);
        _lblOverlayHint.Location = new Point(16, 478); _lblOverlayHint.AutoSize = true; _lblOverlayHint.ForeColor = Color.DimGray; _lblOverlayHint.Tag = "overlayHint";
        _lblOverlayMsg.Location = new Point(16, 504); _lblOverlayMsg.AutoSize = true; _lblOverlayMsg.ForeColor = Color.DarkGreen;
        p.Controls.AddRange(new Control[] { _lblSource, _txtSource, _btnPickIso, _btnPickFolder, _rbUseSource, _rbCopyAssets, _lblSrcStatus,
            _lblCode, _lblMsg, _btnPlay, _btnRecompile, _btnShortcut, _chkOverlay, _lblOverlayKey, _btnOverlayKey, _lblOverlayPads,
            _cbOverlayPad1, plus, _cbOverlayPad2, _lblOverlayHint, _lblOverlayMsg });

        string[] pads = { "none", "L3", "R3", "Start", "Back", "A", "B", "X", "Y", "LT", "RT", "LB", "RB", "D-Pad ↑", "D-Pad ↓", "D-Pad ←", "D-Pad →" };
        _cbOverlayPad1.Items.AddRange(pads);
        _cbOverlayPad2.Items.AddRange(pads);
        _chkOverlay.CheckedChanged += (_, _) => { if (_loading) return; UpdateOverlayControls(); SaveOverlay(); _lblOverlayMsg.Text = Strings.T("applied"); };
        _btnOverlayKey.Click += (_, _) => { _captureKey = true; _btnOverlayKey.Text = Strings.T("pressKey"); _btnOverlayKey.Focus(); };
        _cbOverlayPad1.SelectedIndexChanged += (_, _) => { if (_loading) return; SaveOverlay(); _lblOverlayMsg.Text = Strings.T("applied"); };
        _cbOverlayPad2.SelectedIndexChanged += (_, _) => { if (_loading) return; SaveOverlay(); _lblOverlayMsg.Text = Strings.T("applied"); };

        _btnPickIso.Click += (_, _) => PickIso();
        _btnPickFolder.Click += (_, _) => PickFolder();
        _btnPlay.Click += (_, _) => Play(false);
        _btnRecompile.Click += (_, _) => Play(true);
        _btnShortcut.Click += (_, _) => CreateShortcut();
        _rbUseSource.CheckedChanged += (_, _) => { if (_rbUseSource.Checked) AssetsModeChanged(); };
        _rbCopyAssets.CheckedChanged += (_, _) => { if (_rbCopyAssets.Checked) AssetsModeChanged(); };
        return p;
    }

    private TabPage BuildGraphicsTab()
    {
        var p = Page("tabGraphics");
        int y = 14, lx = 16, cx = 270;
        void Row(Label lbl, Control c, string key)
        {
            lbl.Location = new Point(lx, y); lbl.AutoSize = true; lbl.Tag = key;
            c.Location = new Point(cx, y - 3);
            p.Controls.Add(lbl); p.Controls.Add(c);
            y += 34;
        }
        Row(_lblDisplayMode, _cbDisplayMode, "lblDisplayMode");
        Row(_lblRes, _cbResolution, "lblResolution");
        Row(_lblRenderer, _cbRenderer, "lblRenderer");
        Row(_lblFps, _chkUnlockFps, "chkUnlockFps");
        _lblFpsCap.Location = new Point(cx + 230, y - 34); _lblFpsCap.AutoSize = true; _lblFpsCap.Tag = "lblFps";
        _cbFpsCap.Location = new Point(cx + 280, y - 37);
        p.Controls.Add(_lblFpsCap); p.Controls.Add(_cbFpsCap);
        Row(_lblRenderScale, _cbRenderPercent, "lblRenderScale");
        Row(_lblAniso, _cbAniso, "lblAniso");
        Row(_lblAA, _cbAA, "lblAntialias");
        Row(_lblShader, _cbShader, "lblShader");
        var vs = Lbl(p, lx, y, 10); _chkVsync.Location = new Point(cx, y - 3); _chkVsync.AutoSize = true; _chkVsync.Tag = "chkVsync";
        p.Controls.Add(_chkVsync); y += 32;

        _chkHdr.Location = new Point(cx, y - 3); _chkHdr.AutoSize = true; _chkHdr.Tag = "chkHdr"; p.Controls.Add(_chkHdr); y += 32;
        _chkCustomTex.Location = new Point(cx, y - 3); _chkCustomTex.AutoSize = true; _chkCustomTex.Tag = "chkCustomTex"; _chkCustomTex.Enabled = false; p.Controls.Add(_chkCustomTex); y += 36;

        _lblExtraNote.Location = new Point(lx, y); _lblExtraNote.AutoSize = true; _lblExtraNote.ForeColor = Color.DimGray; _lblExtraNote.Tag = "lblExtraNote";
        p.Controls.Add(_lblExtraNote); y += 28;
        _btnApply.Location = new Point(lx, y); _btnApply.Size = new Size(180, 36); _btnApply.Tag = "btnApply";
        _lblGfxMsg.Location = new Point(lx + 196, y + 4); _lblGfxMsg.AutoSize = true; _lblGfxMsg.ForeColor = Color.DarkGreen;
        p.Controls.Add(_btnApply); p.Controls.Add(_lblGfxMsg);

        _cbDisplayMode.Items.AddRange(new object[] { "windowed", "borderless", "fullscreen" });
        _cbResolution.Items.AddRange(new object[] { "0x0", "1280x720", "1600x900", "1920x1080", "2560x1440", "3440x1440", "3840x2160" });
        _cbRenderer.Items.AddRange(new object[] { "d3d12", "d3d11", "vulkan" });
        _cbFpsCap.Items.AddRange(new object[] { 30, 60, 90, 120, 144, 240, 360 });
        _cbRenderPercent.Items.AddRange(new object[] { 50, 75, 100, 125, 150, 200 });
        _cbAniso.Items.AddRange(new object[] { 0, 2, 4, 8, 16 });
        _cbAA.Items.AddRange(new object[] { 0, 2, 4, 8 });
        _cbShader.Items.AddRange(new object[] { "low", "medium", "high" });
        _chkUnlockFps.CheckedChanged += (_, _) => _cbFpsCap.Enabled = !_chkUnlockFps.Checked;
        _btnApply.Click += (_, _) => { SaveGraphics(); _lblGfxMsg.Text = Strings.T("applied"); };
        return p;
    }

    private TabPage BuildSavesTab()
    {
        var p = Page("tabSaves");
        int lx = 16, y = 16;
        _lblSaveLoc.Location = new Point(lx, y); _lblSaveLoc.AutoSize = true; _lblSaveLoc.Tag = "lblSaveLoc"; y += 28;
        _rbDefault.Location = new Point(lx, y); _rbDefault.AutoSize = true; _rbDefault.Tag = "rbDefault"; y += 26;
        _rbCustom.Location = new Point(lx, y); _rbCustom.AutoSize = true; _rbCustom.Tag = "rbCustom";
        _txtSavesDir.Location = new Point(lx + 170, y - 3);
        _btnBrowseSaves.Location = new Point(lx + 600, y - 4); _btnBrowseSaves.Size = new Size(100, 28); _btnBrowseSaves.Tag = "btnBrowse"; y += 34;
        _lblSavesHint.Location = new Point(lx, y); _lblSavesHint.AutoSize = true; _lblSavesHint.ForeColor = Color.DimGray; _lblSavesHint.Tag = "savesHint"; y += 40;
        _lblGameLang.Location = new Point(lx, y); _lblGameLang.AutoSize = true; _lblGameLang.Tag = "lblGameLang";
        _cbGameLang.Location = new Point(lx + 170, y - 3); y += 44;
        _btnApplySaves.Location = new Point(lx, y); _btnApplySaves.Size = new Size(180, 36); _btnApplySaves.Tag = "btnApply";
        _lblSavesMsg.Location = new Point(lx + 196, y + 4); _lblSavesMsg.AutoSize = true; _lblSavesMsg.ForeColor = Color.DarkGreen;
        p.Controls.AddRange(new Control[] { _lblSaveLoc, _rbDefault, _rbCustom, _txtSavesDir, _btnBrowseSaves, _lblSavesHint,
            _lblGameLang, _cbGameLang, _btnApplySaves, _lblSavesMsg });

        _cbGameLang.Items.AddRange(new object[] { "en", "fr", "de", "es", "it", "ja" });
        _rbCustom.CheckedChanged += (_, _) => { _txtSavesDir.Enabled = _rbCustom.Checked; _btnBrowseSaves.Enabled = _rbCustom.Checked; };
        _btnBrowseSaves.Click += (_, _) =>
        {
            using var dlg = new FolderBrowserDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK) { _txtSavesDir.Text = dlg.SelectedPath; _rbCustom.Checked = true; }
        };
        _btnApplySaves.Click += (_, _) => { SaveSavesAndLanguage(); _lblSavesMsg.Text = Strings.T("applied"); };
        return p;
    }

    private TabPage BuildAboutTab()
    {
        var p = Page("tabAbout");
        _lblVersion.Location = new Point(16, 16); _lblVersion.AutoSize = true;
        _lblRepo.Location = new Point(16, 56); _lblRepo.AutoSize = true; _lblRepo.Tag = "lblRepo";
        _txtRepo.Location = new Point(16, 84);
        _btnCheckUpdates.Location = new Point(16, 120); _btnCheckUpdates.Size = new Size(190, 32); _btnCheckUpdates.Tag = "btnCheckUpdates";
        _btnOpenRelease.Location = new Point(214, 120); _btnOpenRelease.Size = new Size(180, 32); _btnOpenRelease.Tag = "updOpen";
        _lblUpdate.Location = new Point(16, 164); _lblUpdate.AutoSize = true;
        _lblCredits.Location = new Point(16, 208); _lblCredits.AutoSize = true; _lblCredits.Tag = "lblCredits";
        p.Controls.AddRange(new Control[] { _lblVersion, _lblRepo, _txtRepo, _btnCheckUpdates, _btnOpenRelease, _lblUpdate, _lblCredits });

        _btnCheckUpdates.Click += async (_, _) => await CheckUpdates();
        _btnOpenRelease.Click += (_, _) => { if (_releaseUrl.Length > 0) OpenUrl(_releaseUrl); };
        return p;
    }

    private void RefreshTexts()
    {
        Text = Strings.T("appTitle");
        foreach (TabPage tp in _tabs.TabPages)
            if (tp.Tag is string k) tp.Text = Strings.T(k);
        foreach (Control c in AllControls(this))
        {
            if (c.Tag is not string key) continue;
            string t = Strings.T(key);
            if (c is Label l) l.Text = t;
            else if (c is Button b) b.Text = t;
            else if (c is CheckBox chk) chk.Text = t;
            else if (c is RadioButton rb) rb.Text = t;
        }
        _lblLauncherLang.Text = Strings.T("lblLauncherLang");
        PlaceLangControls();
        // labels that follow combos
        _lblFpsCap.Text = Strings.T("lblFps");
        // localized names in combos
        FillLocalizedCombos();
        RefreshGameInfoTexts();
    }

    private void PlaceLangControls()
    {
        _cbLang.Location = new Point(Math.Max(0, _top.ClientSize.Width - _cbLang.Width - 10), 9);
        _lblLauncherLang.AutoSize = true;
        _lblLauncherLang.Location = new Point(Math.Max(0, _cbLang.Left - _lblLauncherLang.Width - 8), 10);
    }

    private static IEnumerable<Control> AllControls(Control root)
    {
        foreach (Control c in root.Controls)
        {
            yield return c;
            foreach (Control d in AllControls(c)) yield return d;
        }
    }

    private void FillLocalizedCombos()
    {
        for (int i = 0; i < _cbDisplayMode.Items.Count; i++)
            _cbDisplayMode.Items[i] = i == 0 ? Strings.T("modeWindowed") : i == 1 ? Strings.T("modeBorderless") : Strings.T("modeFullscreen");
        _cbResolution.Items[0] = Strings.T("resDesktop");
        _cbAniso.Items[0] = Strings.T("anisoOff");
        _cbAA.Items[0] = Strings.T("aaOff");
        _cbShader.Items[0] = Strings.T("shLow"); _cbShader.Items[1] = Strings.T("shMedium"); _cbShader.Items[2] = Strings.T("shHigh");
        string[] gk = { "langEn", "langFr", "langDe", "langEs", "langIt", "langJa" };
        for (int i = 0; i < _cbGameLang.Items.Count && i < gk.Length; i++) _cbGameLang.Items[i] = Strings.T(gk[i]);
        _cbOverlayPad1.Items[0] = Strings.T("noKey");
        _cbOverlayPad2.Items[0] = Strings.T("noKey");
    }

    private static string KeyName(int vk)
    {
        if (vk == 0) return Strings.T("noKey");
        var k = (Keys)vk;
        if (k >= Keys.D0 && k <= Keys.D9) return ((char)('0' + (k - Keys.D0))).ToString();
        if (k >= Keys.NumPad0 && k <= Keys.NumPad9) return "Num " + (k - Keys.NumPad0);
        return k switch
        {
            Keys.Return => "Enter", Keys.Escape => "Esc", Keys.Space => "Space", Keys.Back => "Backspace",
            Keys.ControlKey => "Ctrl", Keys.ShiftKey => "Shift", Keys.Menu => "Alt",
            Keys.Up => "Up", Keys.Down => "Down", Keys.Left => "Left", Keys.Right => "Right",
            _ => k.ToString(),
        };
    }

    private void OnOverlayKeyDown(KeyEventArgs e)
    {
        if (!_captureKey) return;
        e.Handled = true;
        e.SuppressKeyPress = true;
        // a modifier alone is not a key to use; wait for the next one
        if (e.KeyCode is Keys.ShiftKey or Keys.ControlKey or Keys.Menu or Keys.LWin or Keys.RWin) return;
        _cfg.OverlayKey = e.KeyCode is Keys.Back or Keys.Delete ? 0 : e.KeyValue;
        _captureKey = false;
        _btnOverlayKey.Text = KeyName(_cfg.OverlayKey);
        SaveOverlay();
        _lblOverlayMsg.Text = Strings.T("applied");
    }

    private void UpdateOverlayControls()
    {
        _btnOverlayKey.Enabled = true;
        _cbOverlayPad1.Enabled = true;
        _cbOverlayPad2.Enabled = true;
    }

    // overlay options are runtime settings: written to settings.toml at once
    private void SaveOverlay()
    {
        _cfg.OverlayEnabled = _chkOverlay.Checked;
        _cfg.OverlayPad1 = Math.Max(0, _cbOverlayPad1.SelectedIndex);
        _cfg.OverlayPad2 = Math.Max(0, _cbOverlayPad2.SelectedIndex);
        var upd = new Dictionary<string, string>
        {
            ["perf_overlay"] = _cfg.OverlayEnabled ? "true" : "false",
            ["overlay_key"] = _cfg.OverlayKey.ToString(),
            ["overlay_pad1"] = _cfg.OverlayPad1.ToString(),
            ["overlay_pad2"] = _cfg.OverlayPad2.ToString(),
        };
        try { WriteSettingsKeys(upd); SaveConfig(); } catch (Exception ex) { MessageBox.Show(this, ex.Message, Strings.T("errTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void RefreshGameInfoTexts()
    {
        if (!_captureKey) _btnOverlayKey.Text = KeyName(_cfg.OverlayKey);
        _lblVersion.Text = Strings.F("lblVersion", Program.LauncherVersion);
        if (_txtSource.Text.Length == 0) _lblSrcStatus.Text = Strings.T("srcNone");
        if (_lblCode.Tag is string ck) _lblCode.Text = Strings.T("lblCode") + " " + Strings.T(ck);
    }

    // the key to capture arrives here whatever control has the focus
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (_captureKey) { OnOverlayKeyDown(e); return; }
        base.OnKeyDown(e);
    }

    // ---------- config ----------

    private void LoadConfig()
    {
        try
        {
            if (File.Exists(_configPath))
                _cfg = JsonSerializer.Deserialize<LauncherConfig>(File.ReadAllText(_configPath)) ?? new LauncherConfig();
        }
        catch { _cfg = new LauncherConfig(); }
    }

    private void SaveConfig()
    {
        try
        {
            var opt = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_configPath, JsonSerializer.Serialize(_cfg, opt));
        }
        catch { }
    }

    private void LoadFromConfig()
    {
        _txtSource.Text = _cfg.SourcePath;
        _txtRepo.Text = _cfg.GithubRepo;
        _cbDisplayMode.SelectedIndex = Math.Max(0, Array.IndexOf(new[] { "windowed", "borderless", "fullscreen" }, _cfg.DisplayMode));
        _cbResolution.SelectedIndex = Math.Max(0, _cbResolution.Items.IndexOf(_cfg.Resolution));
        _cbRenderer.SelectedIndex = Math.Max(0, Array.IndexOf(new[] { "d3d12", "d3d11", "vulkan" }, _cfg.Renderer));
        _chkUnlockFps.Checked = _cfg.UnlockFps;
        _cbFpsCap.SelectedItem = _cfgp(_cbFpsCap, _cfg.FpsCap);
        _cbFpsCap.Enabled = !_cfg.UnlockFps;
        _chkVsync.Checked = _cfg.Vsync;
        _cbRenderPercent.SelectedIndex = Math.Max(0, _cbRenderPercent.Items.IndexOf(_cfg.RenderPercent));
        _cbAniso.SelectedIndex = Math.Max(0, _cbAniso.Items.IndexOf(_cfg.Aniso));
        _chkHdr.Checked = _cfg.Hdr;
        _chkCustomTex.Checked = _cfg.CustomTextures;
        _cbAA.SelectedIndex = Math.Max(0, _cbAA.Items.IndexOf(_cfg.Antialias));
        _cbShader.SelectedIndex = Math.Max(0, Array.IndexOf(new[] { "low", "medium", "high" }, _cfg.ShaderQuality));
        _rbDefault.Checked = !_cfg.UseCustomSaves;
        _rbCustom.Checked = _cfg.UseCustomSaves;
        _txtSavesDir.Text = _cfg.SavesDir;
        _txtSavesDir.Enabled = _cfg.UseCustomSaves;
        _btnBrowseSaves.Enabled = _cfg.UseCustomSaves;
        int langIdx = _cfg.GameLanguage switch { 1 => 0, 4 => 1, 3 => 2, 5 => 3, 6 => 4, 2 => 5, _ => 0 };
        _cbGameLang.SelectedIndex = langIdx;
        _loading = true;
        _rbCopyAssets.Checked = _cfg.CopyAssets;
        _rbUseSource.Checked = !_cfg.CopyAssets;
        _chkOverlay.Checked = _cfg.OverlayEnabled;
        _btnOverlayKey.Text = KeyName(_cfg.OverlayKey);
        _cbOverlayPad1.SelectedIndex = Math.Clamp(_cfg.OverlayPad1, 0, 16);
        _cbOverlayPad2.SelectedIndex = Math.Clamp(_cfg.OverlayPad2, 0, 16);
        UpdateOverlayControls();
        _loading = false;
    }

    private static object _cfgp(ComboBox cb, int v)
    {
        foreach (object o in cb.Items) if (o is int i && i == v) return o;
        return 60;
    }

    // ---------- settings.toml ----------

    private string SettingsPath => Path.Combine(_dir, "settings.toml");

    private void WriteSettingsKeys(Dictionary<string, string> updates)
    {
        var lines = File.Exists(SettingsPath) ? new List<string>(File.ReadAllLines(SettingsPath)) : new List<string>();
        foreach (var kv in updates)
        {
            string prefix = kv.Key + " ";
            int idx = lines.FindIndex(l => l.TrimStart().StartsWith(prefix) && l.TrimStart().IndexOf('=') > 0 &&
                                           l.TrimStart()[..l.TrimStart().IndexOf('=')].Trim() == kv.Key);
            string line = kv.Key + " = " + kv.Value;
            if (idx >= 0) lines[idx] = line; else lines.Add(line);
        }
        File.WriteAllText(SettingsPath, string.Join("\n", lines) + "\n");
    }

    private static string TomlStr(string s) => "\"" + s.Replace("\\", "/").Replace("\"", "\\\"") + "\"";

    private void SaveGraphics()
    {
        _cfg.DisplayMode = _cbDisplayMode.SelectedIndex switch { 0 => "windowed", 1 => "borderless", _ => "fullscreen" };
        _cfg.Resolution = _cbResolution.SelectedItem?.ToString() ?? "0x0";
        _cfg.Renderer = _cbRenderer.SelectedItem?.ToString() ?? "d3d12";
        _cfg.UnlockFps = _chkUnlockFps.Checked;
        _cfg.FpsCap = _cbFpsCap.SelectedItem is int f ? f : 60;
        _cfg.Vsync = _chkVsync.Checked;
        _cfg.RenderPercent = _cbRenderPercent.SelectedItem is int rp ? rp : 100;
        _cfg.Aniso = _cbAniso.SelectedItem is int an ? an : 0;
        _cfg.Hdr = _chkHdr.Checked;
        _cfg.CustomTextures = _chkCustomTex.Checked;
        _cfg.Antialias = _cbAA.SelectedItem is int aa ? aa : 0;
        _cfg.ShaderQuality = _cbShader.SelectedItem?.ToString() ?? "high";
        var w = _cfg.Resolution.Split('x');
        uint.TryParse(w[0], out uint rw); uint.TryParse(w.ElementAtOrDefault(1), out uint rh);
        var upd = new Dictionary<string, string>
        {
            ["display_mode"] = TomlStr(_cfg.DisplayMode),
            ["width"] = rw.ToString(),
            ["height"] = rh.ToString(),
            ["renderer"] = TomlStr(_cfg.Renderer),
            ["fps_cap"] = _cfg.UnlockFps ? "0" : _cfg.FpsCap.ToString(),
            ["vsync"] = _cfg.Vsync ? "true" : "false",
            ["render_percent"] = _cfg.RenderPercent.ToString(),
            ["anisotropic_filtering"] = _cfg.Aniso.ToString(),
            ["hdr_output"] = _cfg.Hdr ? "true" : "false",
            ["custom_textures"] = _cfg.CustomTextures ? "true" : "false",
        };
        try { WriteSettingsKeys(upd); SaveConfig(); } catch (Exception ex) { MessageBox.Show(this, ex.Message, Strings.T("errTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void SaveSavesAndLanguage()
    {
        _cfg.UseCustomSaves = _rbCustom.Checked;
        _cfg.SavesDir = _txtSavesDir.Text.Trim();
        _cfg.GameLanguage = _cbGameLang.SelectedIndex switch { 0 => 1, 1 => 4, 2 => 3, 3 => 5, 4 => 6, 5 => 2, _ => 1 };
        var upd = new Dictionary<string, string>
        {
            ["language"] = _cfg.GameLanguage.ToString(),
            ["saves_dir"] = _cfg.UseCustomSaves ? TomlStr(_cfg.SavesDir) : "\"\"",
        };
        try { WriteSettingsKeys(upd); SaveConfig(); } catch (Exception ex) { MessageBox.Show(this, ex.Message, Strings.T("errTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    // ---------- game source ----------

    private void PickIso()
    {
        using var dlg = new OpenFileDialog { Filter = "Immagine disco (*.iso)|*.iso|Tutti i file|*.*" };
        if (dlg.ShowDialog(this) == DialogResult.OK) SetSource(dlg.FileName);
    }

    private void PickFolder()
    {
        using var dlg = new FolderBrowserDialog();
        if (dlg.ShowDialog(this) == DialogResult.OK) SetSource(dlg.SelectedPath);
    }

    private void SetSource(string path)
    {
        _txtSource.Text = path;
        _cfg.SourcePath = path;
        SaveConfig();
        Cursor = Cursors.WaitCursor;
        try
        {
            if (PrepareSource(path, out string msg)) _cfg.SourcePath = path;
            _lblMsg.Text = msg;
        }
        finally { Cursor = Cursors.Default; }
        RefreshSourceStatus();
    }

    private void AssetsModeChanged()
    {
        if (_loading) return;
        _cfg.CopyAssets = _rbCopyAssets.Checked;
        SaveConfig();
        if (_txtSource.Text.Length == 0) return;
        Cursor = Cursors.WaitCursor;
        try
        {
            PrepareSource(_txtSource.Text, out string msg);
            _lblMsg.Text = msg;
        }
        finally { Cursor = Cursors.Default; }
        RefreshSourceStatus();
    }

    private bool PrepareSource(string path, out string msg)
    {
        string assets = Path.Combine(_dir, "assets");
        try
        {
            if (Directory.Exists(path))
            {
                if (!File.Exists(Path.Combine(path, "default.xbe")))
                {
                    msg = Strings.T("srcBad"); return false;
                }
                EnsureAssetsForFolder(assets, path, _cfg.CopyAssets);
                msg = _cfg.CopyAssets ? Strings.T("assetsCopied") : Strings.F("srcFolderOk");
                return true;
            }
            if (File.Exists(path) && Path.GetExtension(path).Equals(".iso", StringComparison.OrdinalIgnoreCase))
            {
                EnsureAssetsForIso(assets, path, _cfg.CopyAssets, out msg);
                return true;
            }
            msg = Strings.T("srcBad");
            return false;
        }
        catch (Exception ex) { msg = ex.Message; return false; }
    }

    // the runtime reads the game source from settings.toml (assets_dir); empty is the assets folder beside it
    private void SetAssetsDir(string value)
    {
        WriteSettingsKeys(new Dictionary<string, string> { ["assets_dir"] = value.Length == 0 ? "\"\"" : TomlStr(value) });
    }

    private static bool IsJunction(string dir) => Directory.Exists(dir) && (File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0;

    // removes the game files from assets, keeping the launcher's icon.ico; an old junction is removed, not its target
    private static void RemoveAssetsGame(string assets)
    {
        if (!Directory.Exists(assets)) return;
        if (IsJunction(assets)) { Directory.Delete(assets, false); return; }
        foreach (var e in Directory.GetFileSystemEntries(assets))
        {
            if (string.Equals(Path.GetFileName(e), "icon.ico", StringComparison.OrdinalIgnoreCase)) continue;
            if (Directory.Exists(e) && (File.GetAttributes(e) & FileAttributes.ReparsePoint) != 0) Directory.Delete(e, false);
            else if (File.Exists(e)) File.Delete(e);
            else Directory.Delete(e, true);
        }
    }

    private static void CopyDir(string src, string dst)
    {
        Directory.CreateDirectory(dst);
        foreach (var f in Directory.GetFiles(src)) File.Copy(f, Path.Combine(dst, Path.GetFileName(f)), true);
        foreach (var d in Directory.GetDirectories(src))
        {
            if ((File.GetAttributes(d) & FileAttributes.ReparsePoint) != 0) continue;
            CopyDir(d, Path.Combine(dst, Path.GetFileName(d)));
        }
    }

    private static string MarkerPath(string assets) => Path.Combine(assets, ".qr_source");

    private static bool MarkerMatches(string assets, string source)
    {
        try { return File.Exists(MarkerPath(assets)) && File.ReadAllText(MarkerPath(assets)).Trim() == source; } catch { return false; }
    }

    private void EnsureAssetsForFolder(string assets, string folder, bool copy)
    {
        if (!copy)
        {
            // the game reads the folder where it is: no link and no copy in assets
            RemoveAssetsGame(assets);
            SetAssetsDir(folder);
            return;
        }
        // copy the folder into assets (about 4 GB)
        if (!(MarkerMatches(assets, folder) && File.Exists(Path.Combine(assets, "default.xbe"))))
        {
            RemoveAssetsGame(assets);
            CopyDir(folder, assets);
            File.WriteAllText(MarkerPath(assets), folder);
        }
        SetAssetsDir("");
    }

    private void EnsureAssetsForIso(string assets, string iso, bool copy, out string msg)
    {
        string name = Path.GetFileName(iso);
        if (!copy)
        {
            // the game reads the ISO where it is: no link and no copy in assets
            RemoveAssetsGame(assets);
            SetAssetsDir(iso);
            msg = Strings.F("srcIsoOk", name);
            return;
        }
        string target = Path.Combine(assets, name);
        if (!(MarkerMatches(assets, iso) && File.Exists(target)))
        {
            RemoveAssetsGame(assets);
            Directory.CreateDirectory(assets);
            File.Copy(iso, target, true);
            File.WriteAllText(MarkerPath(assets), iso);
        }
        SetAssetsDir("");
        msg = Strings.T("assetsCopied");
    }

    private void RefreshSourceStatus()
    {
        string path = _txtSource.Text;
        if (path.Length == 0) { _lblSrcStatus.Text = Strings.T("srcNone"); return; }
        if (Directory.Exists(path)) _lblSrcStatus.Text = File.Exists(Path.Combine(path, "default.xbe")) ? Strings.T("srcFolderOk") : Strings.T("srcBad");
        else if (File.Exists(path)) _lblSrcStatus.Text = Strings.F("srcIsoOk", Path.GetFileName(path));
        else _lblSrcStatus.Text = Strings.T("srcBad");
    }

    private void RefreshCodeStatus()
    {
        bool ready = File.Exists(Path.Combine(_dir, CodeDll));
        _lblCode.Tag = ready ? "codeReady" : "codeMissing";
        _lblCode.Text = Strings.T("lblCode") + " " + Strings.T((string)_lblCode.Tag);
        // play and the shortcut need the game code compiled first
        _btnPlay.Enabled = ready;
        _btnShortcut.Enabled = ready;
    }

    // ---------- actions ----------

    private void Play(bool forceRecompile)
    {
        string exe = Path.Combine(_dir, GameExe);
        if (!File.Exists(exe)) { MessageBox.Show(this, Strings.T("missingExe"), Strings.T("errTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
        if (_txtSource.Text.Length == 0) { MessageBox.Show(this, Strings.T("playNeedSource"), Strings.T("infoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (!PrepareSource(_txtSource.Text, out _)) { MessageBox.Show(this, _lblSrcStatus.Text, Strings.T("errTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
        SaveGraphics();
        SaveSavesAndLanguage();
        SaveOverlay();
        if (forceRecompile)
        {
            try { if (File.Exists(Path.Combine(_dir, CodeDll))) File.Delete(Path.Combine(_dir, CodeDll)); } catch { }
            try { string work = Path.Combine(_dir, "compiler", "work", "QuantumRedshift"); if (Directory.Exists(work)) Directory.Delete(work, true); } catch { }
        }
        try
        {
            var psi = new ProcessStartInfo(exe) { WorkingDirectory = _dir, UseShellExecute = false };
            // recompile only builds the game code, then the window closes without starting the game
            if (forceRecompile) psi.Environment["QR_BUILD_ONLY"] = "1";
            else psi.Environment["QR_AUTOSTART"] = "1";
            if (forceRecompile)
            {
                // when the build window closes, the buttons follow whether the code is ready
                var p = Process.Start(psi);
                if (p != null)
                {
                    p.EnableRaisingEvents = true;
                    p.Exited += (_, _) => { try { BeginInvoke(RefreshCodeStatus); } catch { } };
                }
            }
            else Process.Start(psi);
            _lblMsg.Text = forceRecompile ? Strings.T("buildStarted") : Strings.F("prepDone", Path.GetFileName(_txtSource.Text));
            if (!forceRecompile) Close();
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, Strings.T("errTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void CreateShortcut()
    {
        try
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string target = Path.Combine(_dir, GameExe);
            if (!File.Exists(target)) { MessageBox.Show(this, Strings.T("missingExe"), Strings.T("errTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            string lnk = Path.Combine(desktop, "Quantum Redshift.lnk");
            Type? t = Type.GetTypeFromProgID("WScript.Shell");
            if (t == null) throw new InvalidOperationException("WScript.Shell not available");
            dynamic wsh = Activator.CreateInstance(t)!;
            dynamic sc = wsh.CreateShortcut(lnk);
            string icon = Path.Combine(_dir, "assets", "icon.ico");
            sc.TargetPath = target;
            sc.WorkingDirectory = _dir;
            sc.IconLocation = (File.Exists(icon) ? icon : target) + ",0";
            sc.Description = "Quantum Redshift";
            sc.Save();
            _lblMsg.Text = Strings.T("shortcutDone");
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, Strings.T("errTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private async Task CheckUpdates()
    {
        string repo = _txtRepo.Text.Trim().Trim('/');
        if (repo.Length == 0) return;
        _cfg.GithubRepo = repo; SaveConfig();
        _btnCheckUpdates.Enabled = false;
        _lblUpdate.Text = Strings.T("updChecking");
        try
        {
            using var http = new HttpClient();
            http.DefaultRequestHeaders.UserAgent.ParseAdd("QuantumRedCompShifht/" + Program.LauncherVersion);
            string json = await http.GetStringAsync($"https://api.github.com/repos/{repo}/releases/latest");
            var rel = JsonSerializer.Deserialize<LauncherSettings>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            string tag = (rel?.Tag?.Trim() ?? "");
            string norm = tag.TrimStart('v', 'V');
            Version.TryParse(norm, out Version? latest);
            Version.TryParse(Program.LauncherVersion, out Version? current);
            if (latest != null && current != null && latest > current)
            {
                _releaseUrl = rel?.Url ?? "";
                _lblUpdate.Text = Strings.F("updFound", tag);
                _btnOpenRelease.Enabled = _releaseUrl.Length > 0;
            }
            else
            {
                _lblUpdate.Text = Strings.T("updLatest");
                _releaseUrl = rel?.Url ?? "";
                _btnOpenRelease.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            _lblUpdate.Text = Strings.F("updError", ex.Message);
        }
        finally { _btnCheckUpdates.Enabled = true; }
    }

    private static void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        SaveConfig();
        base.OnFormClosed(e);
    }
}
