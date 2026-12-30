// Builds one mod folder (<game>\mods\<name>) from the player's own game files.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public static class ModBuilder
{
    // Raise this when the generated files change, so installed mods are rebuilt.
    public const string Version = "1.0.1";
    // The game build the mod was made for and tested with: Steam 3.4.95041.
    public const string KnownBuild = "dcdf5a6b329dd2dc41357f3a03d5d824";
    const string Marker = "ultrawide-fix.txt";
    const string Excel = "data/global/excel/", Layouts = "data/global/ui/layouts/";
    static readonly Encoding Bytes = Encoding.GetEncoding(28591);

    public static string Name(bool wide32, Level level) { return "uwfix" + (wide32 ? "32" : "21") + level.ToString().ToLowerInvariant(); }

    static string ModFolder(string game, string name) { return Path.Combine(Path.Combine(game, "mods"), name); }

    public static bool IsCurrent(string game, bool wide32, Level level)
    {
        string n = Name(wide32, level), m = Path.Combine(ModFolder(game, n), Marker);
        try { return File.Exists(m) && File.ReadAllText(m).Trim() == Stamp(GameStorage.ReadBuildKey(game)); }
        catch (IOException) { return false; }
    }

    static string Stamp(string build) { return "Ultrawide Fix " + Version + " / " + build; }

    static string Edit(string text, string file, params string[] pairs)
    {
        for (int i = 0; i < pairs.Length; i += 2)
        {
            int p = text.IndexOf(pairs[i], StringComparison.Ordinal);
            if (p < 0 || text.IndexOf(pairs[i], p + 1, StringComparison.Ordinal) >= 0) throw new UnsupportedGameException("layout changed: " + file);
            text = text.Substring(0, p) + pairs[i + 1] + text.Substring(p + pairs[i].Length);
        }
        return text;
    }

    // Two near-black strips over the ends of the menu scenery, which the game never expected to be seen.
    // They can't be pure black: the shader edit would skip them.
    static string MenuStrips(int inner)
    {
        string t = ""; int w = 3840 - inner;
        foreach (string side in new[] { "Esq|-3840", "Dir|" + inner })
        {
            string[] s = side.Split('|');
            t += "\"type\": \"RectangleWidget\", \"name\": \"UltrawideMenu" + s[0] + "\", \"fields\": { \"anchor\": { \"x\": 0.5 }, \"rect\": { \"x\": " + s[1]
               + ", \"y\": 0, \"width\": " + w + ", \"height\": 2160 }, \"color\": [ 0.03, 0.03, 0.03, 1.0 ] } }, { ";
        }
        return t;
    }

    // Loading covers: the game's are pure black, so the shader edit would skip them and show the scene half loaded.
    // This near-black one is drawn together with each original and is wide enough for 32:9.
    const string NearBlack = "\"color\": [ 0.03, 0.03, 0.03, 1.0 ]";
    const string Cover = "\"type\": \"RectangleWidget\", \"name\": \"UltrawideCobertura\", \"fields\": { \"anchor\": { \"x\": 0.5 }, \"rect\": { \"x\": -3900, \"y\": -60, \"width\": 7800, \"height\": 2280 }, " + NearBlack + " } }";

    // Everything the mod contains, as path -> bytes.
    public static Dictionary<string, byte[]> Generate(GameStorage game, bool wide32, Level level)
    {
        var o = new Dictionary<string, byte[]>(); int h = wide32 ? 1920 : 2280, notice = wide32 ? 60 : level == Level.Brutal ? 54 : 44;
        foreach (string p in new[] { Excel + "monstats.txt", Excel + "base/monstats.txt" }) o[p] = Enemies.Monsters(game.Read(p), p, level, notice);
        if (level == Level.Brutal)
            foreach (string p in new[] { Excel + "missiles.txt", Excel + "base/missiles.txt" }) o[p] = Enemies.Missiles(game.Read(p), p);

        string f = "data/hd/shaders/ps_create_vignette_p.bin"; o[f] = Shaders.RemoveSideFade(game.Read(f));
        f = "data/hd/shaders/ps_ui_p.bin"; o[f] = Shaders.RemoveSideBars(game.Read(f));
        f = "data/hd/global/textures/vignette/vignette.texture"; o[f] = Shaders.WhiteVignette(game.Read(f));

        // Side panels (inventory, character, skills...): anchored to the centre, h units to each side.
        Layout(o, game, "_profilehd.json",
            "\"LeftPanelAnchor\": { \"x\": 0.0,", "\"LeftPanelAnchor\": { \"x\": 0.5,",
            "\"RightPanelAnchor\": { \"x\": 1.0,", "\"RightPanelAnchor\": { \"x\": 0.5,",
            "\"LeftPanelRect\": { \"x\": 236,", "\"LeftPanelRect\": { \"x\": " + (236 - h) + ",",
            "\"RightPanelRect\": { \"x\": -1394,", "\"RightPanelRect\": { \"x\": " + (h - 1394) + ",",
            "\"LeftSideRect\": { }", "\"LeftSideRect\": { \"x\": " + -h + " }",
            "\"LeftSideCatcherRect\": { \"x\": 0,", "\"LeftSideCatcherRect\": { \"x\": " + -h + ",",
            "\"RightSideRect\": { \"x\": -732 }", "\"RightSideRect\": { \"x\": " + (h - 732) + " }",
            "\"RightSideCatcherRect\": { \"x\": -732,", "\"RightSideCatcherRect\": { \"x\": " + (h - 732) + ",");
        Layout(o, game, "_profilelv.json",
            "\"LeftPanelRect\": { \"x\": 0,", "\"LeftPanelRect\": { \"x\": " + -h + ",",
            "\"RightPanelRect\":  { \"x\": -1346,", "\"RightPanelRect\":  { \"x\": " + (h - 1346) + ",",
            "\"LeftSideRect\": { \"y\": 1744,", "\"LeftSideRect\": { \"x\": " + -h + ", \"y\": 1744,",
            "\"LeftSideCatcherRect\": { \"x\": 0,", "\"LeftSideCatcherRect\": { \"x\": " + -h + ",",
            "\"RightSideRect\": { \"x\": -1348,", "\"RightSideRect\": { \"x\": " + (h - 1348) + ",",
            "\"RightSideCatcherRect\": { \"x\": -1348,", "\"RightSideCatcherRect\": { \"x\": " + (h - 1348) + ",");
        Layout(o, game, "panelborderspanelhd.json",
            "\"anchor\": { \"x\": 0.0 }", "\"anchor\": { \"x\": 0.5 }",
            "\"anchor\": { \"x\": 1.0 }", "\"anchor\": { \"x\": 0.5 }");
        Layout(o, game, "advancedstatspanelhd.json",
            "\"rect\": { \"x\": 1398, \"y\": -651 }", "\"rect\": { \"x\": " + (1398 - h) + ", \"y\": -651 }");

        // Menus: the online choices move out of view, because the mod is for offline play. Sign-in and account screens are not touched.
        Layout(o, game, "characterselectpanelhd.json",
            "\"rect\": { \"x\": 145, \"y\": 29 }", "\"rect\": { \"x\": -8690, \"y\": 29 }",
            "\"tabPadding\": { \"x\": -1, \"y\": 0 }", "\"tabPadding\": { \"x\": 8668, \"y\": 0 }");
        var menu = new List<string> {
            "\"onlinePlayButtonPosition\": { \"x\": -624, \"y\": 1865 }", "\"onlinePlayButtonPosition\": { \"x\": -624, \"y\": 9865 }",
            "\"rect\": { \"x\": -47, \"y\": 8 }", "\"rect\": { \"x\": -47, \"y\": 9008 }",
            "\"rect\": { \"x\": 17, \"y\": 1865 }", "\"rect\": { \"x\": 17, \"y\": 9865 }" };
        string camera = "\"type\": \"Camera3DWidget\", \"name\": \"Act1Camera\",";
        if (!wide32) { menu.Add(camera); menu.Add(MenuStrips(2280) + camera); }
        Layout(o, game, "mainmenupanelhd.json", menu.ToArray());

        string catcher = "\"type\": \"ClickCatcherWidget\", \"name\": \"catcher\",", loading = "\"type\": \"ClickCatcherWidget\", \"name\": \"LoadingClickCatcher\",", glow = "\"type\": \"AnimatedImageWidget\", \"name\": \"FullGlow\",";
        Layout(o, game, "charactercreatepanelhd.json",
            "\"anchor\": { \"x\": -0.5 },", "\"anchor\": { \"x\": -0.5 }, " + NearBlack + ",",
            catcher, Cover + ", { " + catcher);
        Layout(o, game, "mainmenuloadingpanelhd.json",
            "\"fitToScreen\": true,", "\"fitToScreen\": true, " + NearBlack + ",",
            loading, Cover + ", { " + loading);
        Layout(o, game, "loadscreenpanelhd.json",
            "\"fitToScreen\": true,", "\"fitToScreen\": true, " + NearBlack + ",",
            "\"name\": \"LoadBackground\",", "\"name\": \"LoadBackground\", \"children\": [ { " + Cover + " ],");
        Layout(o, game, "titlescreenpanelhd.json",
            "\"name\": \"LoadingScreen\",\r\n            \"fields\": {", "\"name\": \"LoadingScreen\",\r\n            \"fields\": { " + NearBlack + ",",
            glow, Cover + ", { " + glow);

        // Saves go to their own folder, so the characters of the unmodified game are never opened by the mod.
        o["modinfo.json"] = Encoding.ASCII.GetBytes("{\"name\":\"" + Name(wide32, level) + "\",\"savepath\":\"ultrawide/\"}");
        return o;
    }

    static void Layout(Dictionary<string, byte[]> o, GameStorage game, string file, params string[] pairs)
    {
        o[Layouts + file] = Bytes.GetBytes(Edit(Bytes.GetString(game.Read(Layouts + file)), file, pairs));
    }

    public static void Write(Dictionary<string, byte[]> files, string mpqFolder)
    {
        foreach (var f in files)
        {
            string p = Path.Combine(mpqFolder, f.Key.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(p)); File.WriteAllBytes(p, f.Value);
        }
    }

    public static void Install(string game, bool wide32, Level level)
    {
        string name = Name(wide32, level), folder = ModFolder(game, name), marker = Path.Combine(folder, Marker);
        var storage = new GameStorage(game); var files = Generate(storage, wide32, level); // nothing is written if any check fails
        if (File.Exists(marker)) File.Delete(marker);
        Write(files, Path.Combine(folder, name + ".mpq"));
        File.WriteAllText(marker, Stamp(storage.BuildKey));
    }

    // Removes only the folders this program creates. Saves are somewhere else and stay.
    public static int Uninstall(string game)
    {
        int n = 0;
        foreach (bool w in new[] { false, true })
            foreach (Level l in new[] { Level.Normal, Level.Aggressive, Level.Brutal })
            {
                string f = ModFolder(game, Name(w, l)); if (Directory.Exists(f)) { Directory.Delete(f, true); n++; }
            }
        return n;
    }
}
