// Read-only access to the files inside the game's own data archives (Steam layout).
// Nothing here writes to the game folder.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

public class UnsupportedGameException : Exception
{
    public UnsupportedGameException(string detail) : base(detail) { }
}

public class GameStorage
{
    struct Span { public byte[] Key; public int Size; }

    readonly string dataFolder;
    readonly Dictionary<string, List<Span>> files = new Dictionary<string, List<Span>>(StringComparer.Ordinal);

    // Identifies the installed game build. It changes when the game is updated.
    public string BuildKey { get; private set; }

    public static string ReadBuildKey(string gameFolder)
    {
        foreach (string line in File.ReadAllLines(ConfigPath(gameFolder)))
            if (line.StartsWith("vfs-root = ", StringComparison.Ordinal)) return line.Substring(11).Split(' ')[0];
        throw new UnsupportedGameException("vfs-root not found in .build.config");
    }

    static string ConfigPath(string gameFolder)
    {
        string p = Path.Combine(Path.Combine(gameFolder, "data"), ".build.config");
        if (!File.Exists(p)) throw new UnsupportedGameException("data\\.build.config not found (this mod reads the Steam version only)");
        return p;
    }

    public GameStorage(string gameFolder)
    {
        dataFolder = Path.Combine(gameFolder, "data");
        BuildKey = ReadBuildKey(gameFolder);
        var keys = new Dictionary<string, string>(); var sizes = new Dictionary<string, int>();
        foreach (string line in File.ReadAllLines(ConfigPath(gameFolder)))
        {
            int eq = line.IndexOf(" = ", StringComparison.Ordinal);
            if (eq < 0 || !line.StartsWith("vfs-", StringComparison.Ordinal)) continue;
            string name = line.Substring(0, eq); string[] v = line.Substring(eq + 3).Split(' ');
            if (v.Length < 2) continue;
            if (name.EndsWith("-size", StringComparison.Ordinal)) sizes[name.Substring(0, name.Length - 5)] = int.Parse(v[1]);
            else if (v[1].Length == 32) keys[name] = v[1];
        }
        foreach (var k in keys)
        {
            int size; if (!sizes.TryGetValue(k.Key, out size)) continue;
            byte[] table = Decode(ReadRaw(FromHex(k.Value), size), k.Key);
            if (table.Length > 46 && Encoding.ASCII.GetString(table, 0, 4) == "TVFS") ReadTable(table);
        }
        if (files.Count == 0) throw new UnsupportedGameException("no file table found");
    }

    public byte[] Read(string path)
    {
        List<Span> spans;
        if (!files.TryGetValue(path, out spans)) throw new UnsupportedGameException("file not found in the game: " + path);
        var all = new MemoryStream();
        foreach (Span s in spans) { byte[] b = Decode(ReadRaw(s.Key, s.Size), path); all.Write(b, 0, b.Length); }
        return all.ToArray();
    }

    // The key holds the location: byte 9 = group, byte 10 = archive number, last five bytes = offset.
    byte[] ReadRaw(byte[] key, int size)
    {
        long offset = 0; for (int i = 11; i < 16; i++) offset = offset << 8 | key[i];
        string archive = Path.Combine(dataFolder, key[9].ToString("00") + "-" + ((int)key[10]).ToString("x8") + ".data");
        if (!File.Exists(archive)) throw new UnsupportedGameException("archive missing: " + Path.GetFileName(archive));
        using (var f = new FileStream(archive, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            if (offset + size > f.Length) throw new UnsupportedGameException("unexpected location in " + Path.GetFileName(archive));
            f.Seek(offset, SeekOrigin.Begin);
            byte[] b = new byte[size]; int p = 0;
            while (p < size) { int r = f.Read(b, p, size - p); if (r <= 0) throw new EndOfStreamException(archive); p += r; }
            return b;
        }
    }

    static byte[] Decode(byte[] b, string name)
    {
        if (b.Length < 9) throw new UnsupportedGameException("block too small: " + name);
        if (Encoding.ASCII.GetString(b, 0, 4) != "BLTE") return Inflate(b, 0, b.Length);
        int header = (int)U32(b, 4); var o = new MemoryStream();
        if (header == 0) { Chunk(b, 8, b.Length - 8, o, name); return o.ToArray(); }
        int count = b[9] << 16 | b[10] << 8 | b[11], pos = header;
        using (MD5 md5 = MD5.Create())
            for (int i = 0; i < count; i++)
            {
                int size = (int)U32(b, 12 + 24 * i); byte[] sum = md5.ComputeHash(b, pos, size);
                for (int j = 0; j < 16; j++) if (sum[j] != b[20 + 24 * i + j]) throw new UnsupportedGameException("damaged block: " + name);
                Chunk(b, pos, size, o, name); pos += size;
            }
        return o.ToArray();
    }

    static void Chunk(byte[] b, int pos, int size, Stream o, string name)
    {
        if (b[pos] == 'N') { o.Write(b, pos + 1, size - 1); return; }
        if (b[pos] != 'Z') throw new UnsupportedGameException("unknown block type: " + name);
        byte[] d = Inflate(b, pos + 1, size - 1); o.Write(d, 0, d.Length);
    }

    static byte[] Inflate(byte[] b, int pos, int size)
    {
        var o = new MemoryStream();
        using (var d = new DeflateStream(new MemoryStream(b, pos + 2, size - 2), CompressionMode.Decompress)) d.CopyTo(o);
        return o.ToArray();
    }

    static uint U32(byte[] b, int p) { return (uint)(b[p] << 24 | b[p + 1] << 16 | b[p + 2] << 8 | b[p + 3]); }

    static byte[] FromHex(string s)
    {
        byte[] b = new byte[s.Length / 2];
        for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(s.Substring(2 * i, 2), 16);
        return b;
    }

    // ---- TVFS path table ----
    byte[] t; int keySize, vfs, table, refSize;

    void ReadTable(byte[] data)
    {
        t = data; keySize = t[6];
        if (keySize != 16) throw new UnsupportedGameException("unexpected key size");
        int paths = (int)U32(t, 12), pathsSize = (int)U32(t, 16); vfs = (int)U32(t, 20); table = (int)U32(t, 28);
        uint n = U32(t, 32); refSize = n <= 0xFF ? 1 : n <= 0xFFFF ? 2 : n <= 0xFFFFFF ? 3 : 4;
        Walk(paths, paths + pathsSize, "");
        t = null;
    }

    void Walk(int p, int end, string prefix)
    {
        string name = prefix;
        while (p < end)
        {
            if (t[p] == 0) { name += "/"; p++; }
            if (p < end && t[p] != 0xFF)
            {
                int n = t[p]; name += Encoding.UTF8.GetString(t, p + 1, n); p += 1 + n;
                if (p < end && t[p] != 0xFF) { name += "/"; if (t[p] == 0) p++; }
            }
            if (p < end && t[p] == 0xFF)
            {
                uint v = U32(t, p + 1); p += 5;
                if (v >> 31 != 0) { int e = p + (int)(v & 0x7FFFFFFF) - 4; Walk(p, e, name); p = e; }
                else files[name] = Spans((int)v);
                name = prefix;
            }
        }
    }

    List<Span> Spans(int node)
    {
        int p = vfs + node, count = t[p++]; var r = new List<Span>();
        for (int i = 0; i < count; i++)
        {
            int e = 0; for (int j = 0; j < refSize; j++) e = e << 8 | t[p + 8 + j];
            p += 8 + refSize; e += table;
            var s = new Span { Key = new byte[16], Size = (int)U32(t, e + keySize) };
            Array.Copy(t, e, s.Key, 0, 16); r.Add(s);
        }
        return r;
    }
}
