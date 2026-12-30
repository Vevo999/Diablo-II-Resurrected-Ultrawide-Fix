// Enemy settings of the three levels. Only monstats.txt (and missiles.txt in Brutal) cells change:
// aidist = distance at which an enemy notices you, aidel = pause between decisions, aip1-aip8 = AI options.
// Life, damage, defence, movement speed, experience, drops and enemy counts are never touched.
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

public enum Level { Normal, Aggressive, Brutal }

public static class Enemies
{
    static readonly Encoding Bytes = Encoding.GetEncoding(28591); // one byte = one character

    static Dictionary<string, string> Rules(string text)
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string s in text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)) { string[] p = s.Trim().Split('='); d.Add(p[0], p[1]); }
        return d;
    }

    // Letter = what the aip column means for that AI, number = which column.
    // A = % to approach or attack, S = % of a special or spell, D = wait in frames, C = % to flee, circle or wander.
    static readonly Dictionary<string, string> Common = Rules(
        "Skeleton=A1 D2 A3;Zombie=A1;Bighead=C2 S3 S4;BloodHawk=S1 C2 A3;Fallen=A1 C2 A3;SandRaider=C2 A3 A4;" +
        "Wraith=A1 D2 A3;CorruptRogue=A1 D2 A3;Baboon=C2 A3;Goatman=A1 D2 A3;FallenShaman=S2;QuillRat=S2;" +
        "SandMaggot=A2 A4;ClawViper=S1 A3 D5;SandLeaper=S1 A2 A3 C4;PantherWoman=A1 A2 D4;Swarm=A1 D2 A3;" +
        "Scarab=A1 D3 S4 S5;Mummy=A2 A3 D5;GreaterMummy=S4;Vulture=A1 D2 C4 A5;Mosquito=A3;WillOWisp=S1 A2 A3;" +
        "Arach=C2 A3;ThornHulk=A1 C3 S4 D5;Vampire=A1 S2;BatDemon=C2 A3;Fetish=A1 D2 D3;CorruptArcher=A1 S2 D3 C4;" +
        "CorruptLancer=A1 S2 D3;SkeletonBow=S1 D2 A3;MaggotLarva=A1 D2 A3 D4;PinHead=A1 D2 A3 D4;" +
        "FlyingScimitar=A1 A2 D3 C4;ZakarumZealot=A1;ZakarumPriest=A1 S2 S3 S4;FrogDemon=A1 A2 C3 C4 S5 D7;" +
        "Tentacle=A1 D5;TentacleHead=A1 D5;SkeletonMage=S1 A3 C5 S6 C7 D8;FetishShaman=C4;VileDog=A1 D2;" +
        "FingerMage=D8;Regurgitator=A1 A3;DoomKnight=A1 D2 A3 D4;AbyssKnight=A3 D4 D6 A7 C8;OblivionKnight=D3 S5 A7;" +
        "QuillMother=A1 A2 D3 D4;HighPriest=A1 S2 D3 S5 C6 S7;Megademon=S1 S2 A3 A4 C5 D6;PantherJavelin=A1 S2 D5;" +
        "ReanimatedHorde=A1 D2 S4 A5 D7;SiegeBeast=A2 S3 D4 A6;Minion=A1 A3 D4;SuicideMinion=D2 A3;" +
        "Succubus=A1 A2 S3 D5 D6;SuccubusWitch=A1 A2 S3 D6;Overseer=D1 A6;FrozenHorror=A1 A2 S3 D4;" +
        "BloodLord=A1 A2 D4;DeathMauler=A1 A2 S4;ClawViperEx=S1 A3 A4 D5");

    // Brutal only. N = distance to notice, T = longest shooting distance, C = % to fall back to the group.
    static readonly Dictionary<string, string> Far = Rules("Zombie=N2;Mummy=N1;QuillRat=N1;Vampire=N3;FetishBlowgun=T1;PantherWoman=C5");

    // Brutal only, enemies that mainly attack from afar. R = % of the main shot, E = wait between shots, P = % to walk instead.
    static readonly Dictionary<string, string> Ranged = Rules(
        "SkeletonBow=R1 E2;SkeletonMage=R1 R6 P5 P7 E8;CorruptArcher=R2 E3 P4;PantherJavelin=R2 E5;QuillRat=R2;" +
        "FallenShaman=R2;GreaterMummy=R4;Bighead=R3 R4 P2;WillOWisp=R1;OblivionKnight=R5;ZakarumPriest=R3;ClawViperEx=R4 E5 E8");

    // Objects, traps and spawners keep their AI exactly as it is.
    static readonly Regex Skip = new Regex("^(Idle|MaggotEgg|EvilHole|FoulCrowNest|MinionSpawner|GenericSpawner|Sarcophagus|SiegeTower|TrappedSoul|Trap-.*|GargoyleTrap|Catapult|CatapultSpotter|ArcaneTower|DesertTurret|SandMaggotQueen|VileMother|InvisoSpawner|MosquitoNest|PutridDefiler)$", RegexOptions.IgnoreCase);
    // Bosses only decide faster.
    static readonly Regex Boss = new Regex("^(Andariel|Duriel|Mephisto|Diablo|Izual|Baal.*|Nihlathak|Summoner|Uber.*|Ancient|Colossal.*|ColBarb.*|BloodRaven|Griswold|Smith)$", RegexOptions.IgnoreCase);

    static int Pct(int v, int p) { return (v * p + 50) / 100; }

    static int CommonAggressive(char kind, int v)
    {
        if (v <= 0) return v;
        if (kind == 'S' && v < 30) return Math.Max(v + 1, Math.Min(45, Pct(v, 150)));
        if (kind == 'A' || kind == 'S') return v > 99 ? v : Math.Max(v, Math.Min(95, v + Pct(100 - v, 35)));
        if (kind == 'D') return Math.Min(v, Math.Max(3, Pct(v, 60)));
        return v > 100 ? v : Pct(v, 65);
    }

    static int CommonBrutal(char kind, int v)
    {
        if (v <= 0) return v;
        if (kind == 'D') return Math.Min(v, Math.Max(1, Pct(v, 35)));
        if (kind == 'C') return v > 100 ? v : Pct(v, 30);
        if (v > 99) return v;
        if (kind == 'S' && v < 30) return Math.Min(60, v * 2);
        if (kind == 'S') return Math.Max(CommonAggressive('S', v), Math.Min(90, v + Pct(100 - v, 50)));
        return Math.Max(v, Math.Min(97, v + Pct(100 - v, 65)));
    }

    static int FarBrutal(char kind, int v)
    {
        if (v <= 0) return v;
        if (kind == 'N') return Math.Max(v, Math.Min(54, v * 2));
        if (kind == 'T') return Math.Max(v, Math.Min(45, v * 2));
        return CommonBrutal(kind, v);
    }

    static int RangedBrutal(char kind, int v, int common)
    {
        if (v <= 0) return v;
        if (kind == 'E') return Math.Min(v, Math.Max(1, Pct(v, 25)));
        if (v > 100) return v;
        if (kind == 'P') return Pct(v, 20);
        return Math.Max(common, Math.Min(95, v + Pct(100 - v, 75)));
    }

    class Table
    {
        public string[] Header; public List<string[]> Rows = new List<string[]>(); readonly string name;
        public Table(byte[] data, string name)
        {
            this.name = name; string[] lines = Bytes.GetString(data).Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Length < 3 || lines[lines.Length - 1] != "") throw new UnsupportedGameException("unexpected table: " + name);
            Header = lines[0].Split('\t');
            for (int i = 1; i < lines.Length - 1; i++)
            {
                string[] r = lines[i].Split('\t'); if (r.Length != Header.Length) throw new UnsupportedGameException("unexpected row in " + name); Rows.Add(r);
            }
        }
        public int Col(string c) { int i = Array.IndexOf(Header, c); if (i < 0) throw new UnsupportedGameException("column " + c + " missing in " + name); return i; }
        public byte[] Save()
        {
            var s = new StringBuilder(string.Join("\t", Header)); foreach (string[] r in Rows) s.Append("\r\n").Append(string.Join("\t", r));
            return Bytes.GetBytes(s.Append("\r\n").ToString());
        }
    }

    delegate int Change(char kind, int value, int column);

    static void Apply(Table t, string[] row, Dictionary<string, string> rules, string ai, string suffix, Change change)
    {
        string list; if (!rules.TryGetValue(ai, out list)) return;
        foreach (string r in list.Split(' '))
        {
            int c = t.Col("aip" + r[1] + suffix); if (row[c] != "") row[c] = change(r[0], int.Parse(row[c]), c).ToString();
        }
    }

    public static byte[] Monsters(byte[] data, string name, Level level, int notice)
    {
        var t = new Table(data, name); string[] suffixes = { "", "(N)", "(H)" };
        int enabled = t.Col("enabled"), npc = t.Col("npc"), align = t.Col("Align"), killable = t.Col("killable"), aiCol = t.Col("AI"), skill2 = t.Col("Skill2");
        foreach (string[] row in t.Rows)
        {
            if (row[enabled] != "1" || row[npc] == "1" || row[killable] != "1" || (row[align] != "" && row[align] != "0")) continue;
            string ai = row[aiCol];
            foreach (string s in suffixes)
            {
                int c = t.Col("aidist" + s); if ((row[c] == "" ? 0 : int.Parse(row[c])) < notice) row[c] = notice.ToString();
            }
            if (level == Level.Normal || Skip.IsMatch(ai)) continue;
            bool brutal = level == Level.Brutal;
            foreach (string s in suffixes)
            {
                int c = t.Col("aidel" + s);
                if (row[c] != "")
                {
                    int x = int.Parse(row[c]), y = Math.Min(x, Math.Max(5, Pct(x, 40)));
                    if (brutal) y = Math.Min(x, Boss.IsMatch(ai) ? 5 : 3);
                    row[c] = y.ToString();
                }
                string[] before = (string[])row.Clone();
                if (brutal) Apply(t, row, Far, ai, s, (k, v, i) => FarBrutal(k, v));
                Apply(t, row, Common, ai, s, (k, v, i) => brutal ? CommonBrutal(k, v) : CommonAggressive(k, v));
                if (!brutal) continue;
                // The fire shaman's fireball now reaches about 25, so it looks for a target up to 20 away.
                if (ai == "FallenShaman" && (row[skill2] == "ShamanFire" || row[skill2] == "ShamanFireEx"))
                {
                    c = t.Col("aip5" + s); int x; if (int.TryParse(row[c], out x) && x > 0 && x < 20) row[c] = "20";
                }
                Apply(t, row, Ranged, ai, s, (k, v, i) => RangedBrutal(k, int.Parse(before[i]), v));
            }
        }
        return t.Save();
    }

    // Projectiles used only by the enemies above. Range is how long they fly: it doubles, up to a reach of about 55.
    static HashSet<string> Projectiles()
    {
        var h = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 1; i <= 6; i++) { h.Add("bighead" + i); h.Add("cr_arrow" + i); h.Add("spike" + i); }
        for (int i = 1; i <= 8; i++) h.Add("skbowarrow" + i);
        foreach (string s in "skmage2 skmage3 skmage4 skmagecold skmagefire skmageltng shafire1 undeadmissile1 willowisplightningbolt willowisplightningbolt2".Split(' ')) h.Add(s);
        return h;
    }

    public static byte[] Missiles(byte[] data, string name)
    {
        var t = new Table(data, name); int vel = t.Col("Vel"), range = t.Col("Range"), seen = 0; HashSet<string> wanted = Projectiles();
        foreach (string[] row in t.Rows)
        {
            if (!wanted.Contains(row[0])) continue; seen++;
            int r = int.Parse(row[range]); row[range] = Math.Max(r, Math.Min(r * 2, 1375 / int.Parse(row[vel]))).ToString();
        }
        if (seen != wanted.Count) throw new UnsupportedGameException("projectiles found: " + seen + " of " + wanted.Count);
        return t.Save();
    }
}
