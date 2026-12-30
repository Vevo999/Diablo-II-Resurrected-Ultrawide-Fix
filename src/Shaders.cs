// Edits two of the game's compiled pixel shaders in memory, starting from the player's own copies.
// The side-fade edit and the checksum follow Juan-Pablo-Barrientos/d2r-ultrawide (MIT). See THIRD-PARTY.md.
using System;
using System.Collections.Generic;
using System.Text;

public static class Shaders
{
    static uint U(byte[] b, int o) { return BitConverter.ToUInt32(b, o); }
    static void Put(byte[] b, int o, int v) { BitConverter.GetBytes(v).CopyTo(b, o); }
    static uint F(float f) { return BitConverter.ToUInt32(BitConverter.GetBytes(f), 0); }
    static void Fail(string what) { throw new UnsupportedGameException("shader layout not recognised: " + what); }

    // ---- DXBC checksum: an MD5 variant over everything after byte 20 ----
    static readonly int[] Shift = { 7, 12, 17, 22, 5, 9, 14, 20, 4, 11, 16, 23, 6, 10, 15, 21 };

    static void Block(uint[] st, byte[] b, int o)
    {
        uint a = st[0], bb = st[1], c = st[2], d = st[3];
        for (int i = 0; i < 64; i++)
        {
            uint f; int g, r = i / 16;
            if (r == 0) { f = (bb & c) | (~bb & d); g = i; }
            else if (r == 1) { f = (d & bb) | (~d & c); g = (5 * i + 1) % 16; }
            else if (r == 2) { f = bb ^ c ^ d; g = (3 * i + 5) % 16; }
            else { f = c ^ (bb | ~d); g = (7 * i) % 16; }
            uint k = (uint)(long)Math.Floor(Math.Abs(Math.Sin(i + 1)) * 4294967296.0); int s = Shift[r * 4 + i % 4];
            unchecked { uint t = a + f + k + U(b, o + 4 * g); a = d; d = c; c = bb; bb = bb + ((t << s) | (t >> (32 - s))); }
        }
        unchecked { st[0] += a; st[1] += bb; st[2] += c; st[3] += d; }
    }

    static byte[] Checksum(byte[] blob, int off, int size)
    {
        int p = off + 20, n = size - 20, full = n / 64, rem = n % 64, q = p + 64 * full;
        uint[] st = { 0x67452301, 0xefcdab89, 0x98badcfe, 0x10325476 };
        for (int i = 0; i < full; i++) Block(st, blob, p + 64 * i);
        uint bits = (uint)n * 8; byte[] b = new byte[64];
        if (rem >= 56)
        {
            Array.Copy(blob, q, b, 0, rem); b[rem] = 0x80; Block(st, b, 0);
            b = new byte[64]; BitConverter.GetBytes(bits).CopyTo(b, 0);
        }
        else { BitConverter.GetBytes(bits).CopyTo(b, 0); Array.Copy(blob, q, b, 4, rem); b[4 + rem] = 0x80; }
        BitConverter.GetBytes((bits >> 2) | 1).CopyTo(b, 60); Block(st, b, 0);
        byte[] r = new byte[16]; for (int i = 0; i < 4; i++) BitConverter.GetBytes(st[i]).CopyTo(r, 4 * i); return r;
    }

    static void CheckSum(byte[] b, int off, int size)
    {
        if (off < 0 || off + 32 > b.Length || Encoding.ASCII.GetString(b, off, 4) != "DXBC" || off + size > b.Length || U(b, off + 24) != size) Fail("container");
        byte[] c = Checksum(b, off, size); for (int i = 0; i < 16; i++) if (c[i] != b[off + 4 + i]) Fail("checksum");
    }

    static int Find(byte[] b, byte[] what, int from, int end)
    {
        for (int i = from; i + what.Length <= end; i++) { int j = 0; while (j < what.Length && b[i + j] == what[j]) j++; if (j == what.Length) return i; }
        return -1;
    }

    // Side fade (ps_create_vignette_p): the smoothstep constants -2 and 3 become 0, so the fade is never drawn.
    public static byte[] RemoveSideFade(byte[] original)
    {
        byte[] s = (byte[])original.Clone(); byte[] magic = Encoding.ASCII.GetBytes("DXBC");
        int o = Find(s, magic, 0, s.Length); if (o < 0 || Find(s, magic, o + 1, s.Length) >= 0) Fail("fade container");
        int size = (int)U(s, o + 24); CheckSum(s, o, size);
        byte[] constants = { 1, 0x40, 0, 0, 0, 0, 0, 0xC0, 1, 0x40, 0, 0, 0, 0, 0x40, 0x40 };
        int k = Find(s, constants, o, o + size); if (k < 0 || Find(s, constants, k + 1, o + size) >= 0) Fail("fade constants");
        for (int i = 4; i < 8; i++) { s[k + i] = 0; s[k + i + 8] = 0; }
        Checksum(s, o, size).CopyTo(s, o + 4);
        return s;
    }

    // Solid side bars (ps_ui_p): the game paints them with the plain-colour variant of this shader, the first one.
    // That variant gets one extra rule: skip pixels that are exactly black and fully opaque.
    const int Head = 284, RecordHead = 92;

    public static byte[] RemoveSideBars(byte[] original)
    {
        if (original.Length < Head + RecordHead || U(original, 24) != original.Length) Fail("bars header");
        var blobs = new List<byte[]>(); int p = Head;
        while (p < original.Length)
        {
            if (p + RecordHead > original.Length || U(original, 256 + 4 * blobs.Count) != p - Head) Fail("bars records");
            int n = (int)U(original, p + 84); CheckSum(original, p + RecordHead, n);
            byte[] b = new byte[n]; Array.Copy(original, p + RecordHead, b, 0, n); blobs.Add(b); p += RecordHead + n;
        }
        if (blobs.Count != 7 || p != original.Length) Fail("bars variants");
        byte[] same = Container(original, blobs); // rebuilding without changes must give the same file
        for (int i = 0; i < original.Length; i++) if (same.Length != original.Length || same[i] != original[i]) Fail("bars rebuild");
        blobs[0] = SkipSolidBlack(blobs[0]); Checksum(blobs[0], 0, blobs[0].Length).CopyTo(blobs[0], 4);
        return Container(original, blobs);
    }

    static byte[] SkipSolidBlack(byte[] d)
    {
        int chunks = (int)U(d, 28), so = (int)U(d, 32 + 4 * (chunks - 1));
        if (Encoding.ASCII.GetString(d, so, 4) != "SHEX") Fail("code position");
        int len = (int)U(d, so + 4), n = len / 4; if (so + 8 + len != d.Length) Fail("code size");
        uint[] t = new uint[n]; for (int i = 0; i < n; i++) t[i] = U(d, so + 8 + 4 * i);
        if (t[1] != n) Fail("code length");
        var o = new List<uint> { t[0], 0 }; int p = 2, returns = 0, outputs = 0; uint T = 0; bool temps = false;
        while (p < n)
        {
            uint op = t[p] & 0x7FF; int l = (int)((t[p] >> 24) & 0x7F); if (op == 53) l = (int)t[p + 1];
            if (l < 1 || p + l > n) Fail("instruction");
            uint[] ins = new uint[l]; Array.Copy(t, p, ins, 0, l);
            if (op == 104) { if (temps) Fail("temps"); temps = true; T = ins[1]; ins[1] = T + 2; }
            else if (op == 62)
            {
                if (p + l != n) Fail("return"); returns++; uint f = T, g = T + 1;
                o.AddRange(new uint[] { 52 | 7u << 24, 0x00100012, g, 0x0010000A, f, 0x0010001A, f });            // max g.x, f.x, f.y
                o.AddRange(new uint[] { 52 | 7u << 24, 0x00100012, g, 0x0010000A, g, 0x0010002A, f });            // max g.x, g.x, f.z
                o.AddRange(new uint[] { 29 | 7u << 24, 0x00100012, g, 0x00004001, F(0.001f), 0x0010000A, g });    // black?
                o.AddRange(new uint[] { 29 | 7u << 24, 0x00100022, g, 0x0010003A, f, 0x00004001, F(0.999f) });    // opaque?
                o.AddRange(new uint[] { 1 | 7u << 24, 0x00100012, g, 0x0010000A, g, 0x0010001A, g });             // both
                o.AddRange(new uint[] { 13 | 1u << 18 | 3u << 24, 0x0010000A, g });                               // discard
                o.AddRange(new uint[] { 54 | 5u << 24, 0x001020F2, 0, 0x00100E46, f });                           // output = f
            }
            else if (op == 63 || op == 5) Fail("conditional return");
            else if ((op < 88 || op > 106) && op != 53 && l > 1)
            {
                // Writes to the output go to the new temporary instead.
                int q = 1; uint x = ins[0]; while ((x & 0x80000000) != 0) { x = ins[q]; q++; }
                if (q < l && ((ins[q] >> 12) & 0xFF) == 2)
                {
                    uint a = ins[q]; if ((a & 0x80000000) != 0 || ((a >> 20) & 3) != 1 || ins[q + 1] != 0 || !temps) Fail("output");
                    ins[q] = a & ~(0xFFu << 12); ins[q + 1] = T; outputs++;
                }
            }
            o.AddRange(ins); p += l;
        }
        if (returns != 1 || outputs == 0) Fail("outputs");
        o[1] = (uint)o.Count; byte[] r = new byte[so + 8 + 4 * o.Count]; Array.Copy(d, 0, r, 0, so + 4);
        Put(r, so + 4, 4 * o.Count); for (int i = 0; i < o.Count; i++) BitConverter.GetBytes(o[i]).CopyTo(r, so + 8 + 4 * i);
        Put(r, 24, r.Length); return r;
    }

    static byte[] Container(byte[] original, List<byte[]> blobs)
    {
        byte[] h = new byte[Head]; Array.Copy(original, h, Head); int src = Head, rel = 0; var body = new List<byte>();
        for (int i = 0; i < blobs.Count; i++)
        {
            int size = blobs[i].Length; byte[] r = new byte[RecordHead + size];
            Array.Copy(original, src, r, 0, RecordHead); blobs[i].CopyTo(r, RecordHead);
            Put(h, 256 + 4 * i, rel); Put(r, 12, size + 56); Put(r, 24, size + 92); Put(r, 84, size);
            body.AddRange(r); rel += r.Length; src += RecordHead + (int)U(original, src + 84);
        }
        int total = Head + rel; Put(h, 24, total); Put(h, 224, total - 200); Put(h, 252, total - 228);
        body.InsertRange(0, h); return body.ToArray();
    }

    // The vignette mask (1024x576 RGBA) becomes plain white: no darkening at the screen edges.
    public static byte[] WhiteVignette(byte[] original)
    {
        byte[] t = (byte[])original.Clone();
        if (t.Length != 0x2C + 1024 * 576 * 4 || Encoding.ASCII.GetString(t, 0, 4) != "<DE(" || U(t, 8) != 1024 || U(t, 12) != 576) Fail("vignette texture");
        for (int i = 0x2C; i < t.Length; i++) t[i] = 0xFF;
        return t;
    }
}
