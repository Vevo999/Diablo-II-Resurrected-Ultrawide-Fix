// Window that prepares the ultrawide mod and starts Diablo II: Resurrected with it, through Steam.
// It does not change D2R.exe or any original file, does not read the game's memory, does not use the network
// and does not ask for administrator rights.
//
// Command line, for checking without touching the game:
//   D2R-Ultrawide.exe /generate <game folder> <21|32> <normal|aggressive|brutal> <output folder>
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("D2R Ultrawide Fix")]
[assembly: AssemblyDescription("Unofficial ultrawide mod for offline play")]
[assembly: AssemblyVersion("1.0.1.0")]

public static class Pc
{
    const string AppId = "2536520", GameFolderName = "Diablo II Resurrected";
    static readonly string Settings = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "D2R-Ultrawide"), "game-folder.txt");

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
        public short dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra; public int dmFields;
        public int dmPositionX, dmPositionY, dmDisplayOrientation, dmDisplayFixedOutput;
        public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
        public short dmLogPixels; public int dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags, dmDisplayFrequency;
        public int dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
    }
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern bool EnumDisplaySettings(string device, int mode, ref DEVMODE dm);

    // Physical resolution of the main monitor, whatever the Windows scaling is.
    public static bool ReadScreen(out int w, out int h)
    {
        w = h = 0;
        try
        {
            DEVMODE m = new DEVMODE(); m.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
            if (!EnumDisplaySettings(Screen.PrimaryScreen.DeviceName, -1, ref m)) return false;
            w = m.dmPelsWidth; h = m.dmPelsHeight; return h > 0;
        }
        catch (Exception) { return false; }
    }

    public static bool GameRunning()
    {
        Process[] p = Process.GetProcessesByName("D2R"); foreach (Process x in p) x.Dispose(); return p.Length > 0;
    }

    public static string SteamExe()
    {
        using (RegistryKey k = Registry.CurrentUser.OpenSubKey("Software\\Valve\\Steam"))
        {
            string s = k == null ? null : k.GetValue("SteamExe") as string;
            return string.IsNullOrEmpty(s) || !File.Exists(s) ? null : s.Replace('/', '\\');
        }
    }

    public static bool IsGame(string f) { return !string.IsNullOrEmpty(f) && File.Exists(Path.Combine(f, "D2R.exe")); }

    // Order: folder chosen before, this program's folder and the one above, then every Steam library.
    public static string FindGame()
    {
        try { if (File.Exists(Settings)) { string s = File.ReadAllText(Settings).Trim(); if (IsGame(s)) return s; } } catch (Exception) { }
        string here = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        if (IsGame(here)) return here;
        string up = Path.GetDirectoryName(here); if (IsGame(up)) return up;
        try
        {
            string steam = SteamExe(); if (steam == null) return null;
            foreach (string lib in Libraries(Path.GetDirectoryName(steam)))
            {
                string g = Path.Combine(lib, "steamapps\\common\\" + GameFolderName); if (IsGame(g)) return g;
            }
        }
        catch (Exception) { }
        return null;
    }

    static IEnumerable<string> Libraries(string steam)
    {
        yield return steam;
        string vdf = Path.Combine(steam, "steamapps\\libraryfolders.vdf");
        if (File.Exists(vdf)) foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\"")) yield return m.Groups[1].Value.Replace("\\\\", "\\");
    }

    public static void Remember(string game)
    {
        try { Directory.CreateDirectory(Path.GetDirectoryName(Settings)); File.WriteAllText(Settings, game); } catch (Exception) { }
    }

    public static void Start(string steam, string mod)
    {
        var i = new ProcessStartInfo(steam, "-applaunch " + AppId + " -mod " + mod + " -txt"); i.UseShellExecute = false; using (Process.Start(i)) { }
    }
}

public class MainWindow : Form
{
    string game = Pc.FindGame();
    int format = 0, level = 2; // Automatic and Brutal are always selected when the window opens
    int w, h; bool screenOk;
    Label status;

    public MainWindow()
    {
        Text = "D2R Ultrawide Fix";
        Font = new Font("Segoe UI", 10f);
        AutoScaleDimensions = new SizeF(96f, 96f); AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(540, 392);
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; StartPosition = FormStartPosition.CenterScreen;
        try { Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location); } catch (Exception) { }
        screenOk = Pc.ReadScreen(out w, out h);
        Fill();
    }

    bool Wide32 { get { return format == 2 || (format == 0 && screenOk && (double)w / h >= 3.0); } }

    float scale = 1f;
    protected override void ScaleControl(SizeF factor, BoundsSpecified specified) { scale *= factor.Width; base.ScaleControl(factor, specified); }
    void Place(Control c, int x, int y, int width, int height)
    {
        c.SetBounds((int)(x * scale), (int)(y * scale), (int)(width * scale), (int)(height * scale)); Controls.Add(c);
    }
    Label Line(string t, int x, int y, int width, int height) { var l = new Label(); l.Text = t; l.AutoEllipsis = true; Place(l, x, y, width, height); return l; }
    Button Push(string t, int x, int y, int width, EventHandler click) { var b = new Button(); b.Text = t; b.Click += click; Place(b, x, y, width, 36); return b; }

    void Fill()
    {
        SuspendLayout(); while (Controls.Count > 0) Controls[0].Dispose();
        Line(Texts.Screen + (screenOk ? w + "x" + h : Texts.ScreenUnknown), 20, 16, 380, 24);
        var lang = new LinkLabel(); lang.Text = Texts.Language; Place(lang, 446, 16, 80, 24);
        lang.LinkClicked += delegate { Texts.Portuguese = !Texts.Portuguese; BeginInvoke((MethodInvoker)Fill); };

        Line(Texts.Format, 20, 53, 100, 24);
        var f = new ComboBox(); f.DropDownStyle = ComboBoxStyle.DropDownList;
        f.Items.AddRange(new object[] { Texts.Auto + (screenOk ? " (" + ((double)w / h >= 3.0 ? "32:9" : "21:9") + ")" : ""), "21:9", "32:9" });
        f.SelectedIndex = format; f.SelectedIndexChanged += delegate { format = f.SelectedIndex; }; Place(f, 120, 50, 240, 28);

        Line(Texts.Enemies, 20, 93, 100, 24);
        var e = new ComboBox(); e.DropDownStyle = ComboBoxStyle.DropDownList; e.Items.AddRange(Texts.Levels); e.SelectedIndex = level; Place(e, 120, 90, 240, 28);
        Label note = Line(Texts.LevelNotes[level], 120, 124, 400, 44); note.ForeColor = SystemColors.GrayText;
        e.SelectedIndexChanged += delegate { level = e.SelectedIndex; note.Text = Texts.LevelNotes[level]; };

        Line(Texts.Game + (game ?? Texts.GameMissing), 20, 170, 360, 44);
        Push(Texts.Choose, 390, 172, 130, delegate { Choose(); });

        Label warn = Line(Texts.Warning, 20, 222, 500, 48); warn.ForeColor = Color.Firebrick; warn.Font = new Font(Font, FontStyle.Bold);
        status = Line(screenOk && (double)w / h < 2.0 ? Texts.NotWide : "", 20, 278, 500, 44);

        Push(Texts.Remove, 20, 338, 130, delegate { Remove(); });
        Button play = Push(Texts.Play, 306, 338, 104, delegate { Play(); });
        Button close = Push(Texts.Close, 416, 338, 104, delegate { Close(); });
        CancelButton = close; ActiveControl = play; ResumeLayout();
    }

    void Choose()
    {
        using (var d = new FolderBrowserDialog())
        {
            d.Description = Texts.ChooseHelp; d.ShowNewFolderButton = false; if (game != null) d.SelectedPath = game;
            if (d.ShowDialog(this) != DialogResult.OK) return;
            if (!Pc.IsGame(d.SelectedPath)) { Say(Texts.WrongFolder); return; }
            game = d.SelectedPath; Pc.Remember(game); Fill();
        }
    }

    bool Ready()
    {
        if (game == null) { Say(Texts.Game + Texts.GameMissing); return false; }
        if (Pc.GameRunning()) { Say(Texts.Running); return false; }
        return true;
    }

    void Play()
    {
        if (!Ready()) return;
        string steam = Pc.SteamExe(); if (steam == null) { Say(Texts.NoSteam); return; }
        try
        {
            if (!ModBuilder.IsCurrent(game, Wide32, (Level)level))
            {
                status.Text = Texts.Building; Cursor = Cursors.WaitCursor; Refresh();
                try { ModBuilder.Install(game, Wide32, (Level)level); } finally { Cursor = Cursors.Default; status.Text = ""; }
                if (GameStorage.ReadBuildKey(game) != ModBuilder.KnownBuild
                    && MessageBox.Show(this, Texts.OtherBuild, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            }
            Pc.Start(steam, ModBuilder.Name(Wide32, (Level)level)); Close();
        }
        catch (UnsupportedGameException x) { Say(Texts.Unsupported + "\r\n\r\n" + x.Message); }
        catch (UnauthorizedAccessException) { Say(Texts.NoAccess); }
        catch (Exception x) { Say(Texts.Failed + "\r\n\r\n" + x.Message); }
    }

    void Remove()
    {
        if (!Ready() || MessageBox.Show(this, Texts.RemoveAsk, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { ModBuilder.Uninstall(game); Say(Texts.Removed); }
        catch (Exception x) { Say(Texts.Failed + "\r\n\r\n" + x.Message); }
    }

    void Say(string t) { MessageBox.Show(this, t, Text, MessageBoxButtons.OK, MessageBoxIcon.Information); }
}

public static class Program
{
    [STAThread]
    public static int Main(string[] a)
    {
        if (a.Length > 0 && a[0] == "/generate") return Generate(a);
        Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new MainWindow()); return 0;
    }

    static int Generate(string[] a)
    {
        Level l; if (a.Length != 5 || (a[2] != "21" && a[2] != "32") || !Enum.TryParse(a[3], true, out l)) return 2;
        Directory.CreateDirectory(a[4]);
        try
        {
            var files = ModBuilder.Generate(new GameStorage(a[1]), a[2] == "32", l); ModBuilder.Write(files, a[4]); return 0;
        }
        catch (Exception x) { File.WriteAllText(Path.Combine(a[4], "error.txt"), x.ToString()); return 1; }
    }
}
