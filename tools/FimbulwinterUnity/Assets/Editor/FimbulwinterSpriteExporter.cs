using System;
using System.IO;
using UnityEngine;

public static class FimbulwinterSpriteExporter
{
    private enum Style { Ground, Hover, Wings }
    private const int FrameCount = 9;
    private static readonly Color32 Ice = new(105, 210, 255, 220);
    private static readonly Color32 WhiteIce = new(215, 245, 255, 240);

    // Run the Editor in batch mode with -fimbulwinterRoot and -fimbulwinterOutput.
    public static void Export()
    {
        string root = Option("-fimbulwinterRoot");
        string output = Option("-fimbulwinterOutput");
        string enemies = Path.Combine(root, "Content", "NPCs", "Fimbulwinter");
        string bosses = Path.Combine(root, "Content", "NPCs", "Bosses");
        Directory.CreateDirectory(output);

        ExportPoseStyle(enemies, output, "Draugr", Style.Ground);
        ExportPoseStyle(enemies, output, "BerserkerDoInverno", Style.Ground);
        ExportPoseStyle(enemies, output, "FeiticeiraDoInverno", Style.Hover);
        ExportPoseStyle(enemies, output, "WyvernCongelada", Style.Wings);

        PixelFrame[] wolf = ReadStrip(Path.Combine(enemies, "LoboDeNiflheim.png"), 7);
        Save(output, "LoboDeNiflheim", new[] { wolf[0], wolf[1], wolf[2], wolf[3], wolf[4],
            wolf[5], wolf[6], Warp(wolf[6], -2, 0, .97f), Warp(wolf[5], 1, 0, 1.01f) });
        PixelFrame[] archer = ReadStrip(Path.Combine(enemies, "ArqueiroDoInverno.png"), 8);
        Save(output, "ArqueiroDoInverno", new[] { archer[0], archer[1], archer[2], archer[3],
            Warp(archer[2], 2, 0, 1.02f, -3, 1), archer[4], archer[7], archer[6], archer[5] });

        ExportJotunn(bosses, enemies, output);
        ExportHrodgar(bosses, enemies, output);
        PixelFrame[] spirit = ReadStrip(Path.Combine(bosses, "FenrirLoboEspiritual_Sheet.png"), 8, true);
        Save(output, "FenrirLoboEspiritual", new[] { spirit[0], spirit[0], spirit[2], spirit[4], spirit[6],
            Warp(spirit[1], -3, 0, 1.07f), Warp(spirit[3], 5, 0, .91f),
            Warp(spirit[4], 3, -1, .95f), Warp(spirit[6], -1, 0, 1f) });

        Debug.Log("Fimbulwinter: nove folhas exportadas pelo Editor da Unity.");
    }

    private static void ExportPoseStyle(string input, string output, string name, Style style)
    {
        PixelFrame[] source = ReadStrip(Path.Combine(input, name + ".png"), 4);
        PixelFrame rest = source[0];
        PixelFrame[] frames = new PixelFrame[FrameCount];
        frames[0] = rest;
        for (int i = 0; i < 4; i++) {
            int phase = i % 2 == 0 ? 1 : -1;
            bool pass = i >= 2;
            frames[i + 1] = style switch {
                Style.Ground => Warp(rest, pass ? -1 : 1, 0, 1f, phase * (pass ? 3 : 5), pass ? 2 : 1),
                Style.Wings => Warp(source[i], 0, pass ? -2 : 0, 1f, wingBeat: phase * (pass ? 8 : 5)),
                _ => Warp(source[i], i - 1, phase * (pass ? 2 : 1), 1f, cloth: phase * (pass ? 4 : 2))
            };
        }

        if (style == Style.Ground) {
            frames[5] = Warp(rest, -6, 0, .91f, weaponLift: 5);
            frames[6] = Warp(rest, 8, 0, .94f, weaponLift: name == "Draugr" ? 2 : -7);
            frames[7] = Warp(rest, 5, 0, .93f, weaponLift: -3);
            frames[8] = Warp(rest, -2, 0, .98f);
            Slash(frames[6], heavy: name == "BerserkerDoInverno");
            Slash(frames[7], heavy: name == "BerserkerDoInverno", fade: true);
        } else {
            bool wings = style == Style.Wings;
            frames[5] = Warp(source[1], -5, 0, 1.04f, wingBeat: wings ? 8 : 0, cloth: wings ? 0 : -5, weaponLift: 3);
            frames[6] = Warp(rest, 7, -2, .94f, wingBeat: wings ? -7 : 0, cloth: wings ? 0 : 5, weaponLift: 1);
            frames[7] = Warp(source[2], 2, -1, .97f, wingBeat: wings ? -4 : 0, cloth: wings ? 0 : 3);
            frames[8] = Warp(source[3], -2, 0, 1.02f, wingBeat: wings ? 4 : 0, cloth: wings ? 0 : -2);
            Spark(frames[5], wings, false);
            Spark(frames[6], wings, true);
        }
        Save(output, name, frames);
    }

    private static void ExportJotunn(string bosses, string enemies, string output)
    {
        PixelFrame rest = ReadStrip(Path.Combine(enemies, "JotunnAncestral.png"), 4)[0];
        PixelFrame source = Read(Path.Combine(bosses, "GiganteNordico.png"));
        int[] poses = { 4, 5, 6, 7, 12, 14, 15, 0 };
        var frames = new PixelFrame[FrameCount];
        frames[0] = rest;
        for (int i = 0; i < poses.Length; i++) {
            PixelFrame cell = GridCell(source, poses[i], 6, 348, 258);
            frames[i + 1] = FitIcy(cell, rest.Width, rest.Height, .65f, 140, 249);
        }
        Save(output, "JotunnAncestral", frames);
    }

    private static void ExportHrodgar(string bosses, string enemies, string output)
    {
        PixelFrame rest = ReadStrip(Path.Combine(enemies, "Hrodgar.png"), 4)[0];
        PixelFrame idle = Read(Path.Combine(bosses, "LichArcano.png"));
        PixelFrame cast = Read(Path.Combine(bosses, "LichArcano_Cast.png"));
        PixelFrame slam = Read(Path.Combine(bosses, "LichArcano_Slam.png"));
        var frames = new PixelFrame[FrameCount];
        frames[0] = rest;
        for (int i = 0; i < 4; i++)
            frames[i + 1] = FitIcy(GridCell(idle, 4 + i * 7, 19, 206, 280),
                rest.Width, rest.Height, .51f, 102, 270);
        frames[5] = FitIcy(GridCell(cast, 9, 16, 250, 280), rest.Width, rest.Height, .51f, 124, 270);
        frames[6] = FitIcy(GridCell(cast, 19, 16, 250, 280), rest.Width, rest.Height, .51f, 124, 270);
        frames[7] = FitIcy(GridCell(slam, 20, 21, 190, 288), rest.Width, rest.Height, .51f, 94, 270);
        frames[8] = FitIcy(GridCell(cast, 31, 16, 250, 280), rest.Width, rest.Height, .51f, 124, 270);
        Save(output, "Hrodgar", frames);
    }

    private static PixelFrame Warp(PixelFrame source, float lean, float bob, float heightScale,
        float legStride = 0, float footLift = 0, float wingBeat = 0, float cloth = 0, float weaponLift = 0)
    {
        RectInt bounds = source.Bounds();
        var result = new PixelFrame(source.Width, source.Height);
        float center = bounds.center.x;
        float widthScale = Mathf.Abs(lean) >= 5f ? .94f : 1f;
        for (int y = 0; y < result.Height; y++) {
            float vertical = Mathf.InverseLerp(bounds.yMin, bounds.yMax, y);
            float leg = 1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.06f, .37f, vertical));
            float lowerCloth = 1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.12f, .70f, vertical));
            float wings = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.43f, .95f, vertical));
            for (int x = 0; x < result.Width; x++) {
                float side = Mathf.SmoothStep(-1, 1, Mathf.InverseLerp(center - 4, center + 4, x));
                float lift = legStride * side >= 0 ? footLift * leg : 0;
                float exposedWing = 1f - .7f * Mathf.InverseLerp(.67f, .95f, (x - bounds.xMin) / bounds.width);
                float weapon = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.62f, .93f, (x - bounds.xMin) / bounds.width));
                float shift = lean * vertical + side * leg * legStride + cloth * lowerCloth;
                int sx = Mathf.RoundToInt(center + (x - center - shift) / widthScale);
                int sy = Mathf.RoundToInt(bounds.yMin + (y - bounds.yMin - bob - lift -
                    wingBeat * wings * exposedWing - weaponLift * weapon * (1 - leg)) / heightScale);
                result.Set(x, y, source.Get(sx, sy));
            }
        }
        return result;
    }

    private static void Slash(PixelFrame frame, bool heavy, bool fade = false)
    {
        RectInt b = frame.Bounds();
        int anchorX = Mathf.Min(b.xMax - 3, frame.Width - 5);
        int anchorY = b.yMin + Mathf.RoundToInt(b.height * (heavy ? .51f : .42f));
        Color32 color = fade ? new Color32(81, 169, 228, 112) : Ice;
        for (int i = 0; i < (heavy ? 14 : 10); i++) {
            int x = anchorX - 9 + i;
            int y = anchorY + Mathf.RoundToInt(i * .53f + Mathf.Sin(i * .23f) * 4f) - (fade ? 3 : 0);
            frame.Set(x, y, color);
            if (!fade && i >= 3)
                frame.Set(x, y + 1, i >= 6 ? WhiteIce : Ice);
        }
    }

    private static void Spark(PixelFrame frame, bool wings, bool bright)
    {
        RectInt b = frame.Bounds();
        int x = Mathf.Min(b.xMax - (wings ? 7 : 9), frame.Width - 7);
        int y = b.yMin + Mathf.RoundToInt(b.height * (wings ? .38f : .84f));
        int size = bright ? 5 : 3;
        for (int i = -size; i <= size; i++) {
            frame.Set(x + i, y, Ice);
            frame.Set(x, y + i, Ice);
            if (bright && i % 2 == 0)
                frame.Set(x + i, y + i / 2, WhiteIce);
        }
    }

    private static PixelFrame FitIcy(PixelFrame source, int width, int height, float scale, int pivot, int baselineFromTop)
    {
        var result = new PixelFrame(width, height);
        int ground = 4;
        int anchor = source.Height - baselineFromTop;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++) {
                int sx = Mathf.FloorToInt(pivot + (x + .5f - width * .46f) / scale);
                int sy = Mathf.FloorToInt(anchor + (y + .5f - ground) / scale);
                Color32 original = source.Get(sx, sy);
                if (original.a < 128) continue;
                float gray = (.299f * original.r + .587f * original.g + .114f * original.b) / 255f;
                Color tint = Color.Lerp(new Color32(17, 32, 64, 255), new Color32(178, 246, 255, 255), gray);
                Color32 resultColor = Color.Lerp(original, tint, .72f);
                resultColor.a = original.a;
                result.Set(x, y, resultColor);
            }
        return result;
    }

    private static PixelFrame GridCell(PixelFrame atlas, int index, int columns, int width, int height) =>
        atlas.Crop(index % columns * width, atlas.Height - (index / columns + 1) * height, width, height);

    private static PixelFrame[] ReadStrip(string path, int count, bool horizontal = false)
    {
        PixelFrame source = Read(path);
        int width = horizontal ? source.Width / count : source.Width;
        int height = horizontal ? source.Height : source.Height / count;
        if (width * (horizontal ? count : 1) != source.Width || height * (horizontal ? 1 : count) != source.Height)
            throw new InvalidDataException(path);
        var frames = new PixelFrame[count];
        for (int i = 0; i < count; i++)
            frames[i] = source.Crop(horizontal ? i * width : 0, horizontal ? 0 : source.Height - (i + 1) * height, width, height);
        return frames;
    }

    private static PixelFrame Read(string path)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        try {
            if (!texture.LoadImage(File.ReadAllBytes(path)))
                throw new InvalidDataException(path);
            return new PixelFrame(texture.width, texture.height, texture.GetPixels32());
        } finally {
            UnityEngine.Object.DestroyImmediate(texture);
        }
    }

    private static void Save(string output, string name, PixelFrame[] frames)
    {
        int width = frames[0].Width;
        int height = frames[0].Height;
        var pixels = new Color32[width * height * FrameCount];
        if (frames.Length != FrameCount)
            throw new InvalidDataException(name);
        for (int i = 0; i < frames.Length; i++) {
            if (frames[i].Bounds().width == 0)
                throw new InvalidDataException($"{name}, quadro vazio {i}.");
            Array.Copy(frames[i].Pixels, 0, pixels, (FrameCount - i - 1) * width * height, width * height);
        }
        var texture = new Texture2D(width, height * FrameCount, TextureFormat.RGBA32, false) {
            filterMode = FilterMode.Point
        };
        try {
            texture.SetPixels32(pixels);
            texture.Apply(updateMipmaps: false);
            File.WriteAllBytes(Path.Combine(output, name + ".png"), texture.EncodeToPNG());
        } finally {
            UnityEngine.Object.DestroyImmediate(texture);
        }
    }

    private static string Option(string name)
    {
        string[] arguments = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(arguments, name);
        if (index < 0 || index + 1 >= arguments.Length)
            throw new ArgumentException($"Informe {name}.");
        return Path.GetFullPath(arguments[index + 1]);
    }

    private sealed class PixelFrame
    {
        internal readonly int Width, Height;
        internal readonly Color32[] Pixels;

        internal PixelFrame(int width, int height, Color32[] pixels = null)
        {
            Width = width;
            Height = height;
            Pixels = pixels ?? new Color32[width * height];
        }

        internal Color32 Get(int x, int y) => (uint)x < Width && (uint)y < Height
            ? Pixels[y * Width + x] : default;

        internal void Set(int x, int y, Color32 value)
        {
            if ((uint)x < Width && (uint)y < Height)
                Pixels[y * Width + x] = value;
        }

        internal PixelFrame Crop(int left, int bottom, int width, int height)
        {
            var result = new PixelFrame(width, height);
            for (int y = 0; y < height; y++)
                Array.Copy(Pixels, (bottom + y) * Width + left, result.Pixels, y * width, width);
            return result;
        }

        internal RectInt Bounds()
        {
            int minX = Width, minY = Height, maxX = 0, maxY = 0;
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    if (Pixels[y * Width + x].a > 0) {
                        minX = Math.Min(minX, x);
                        maxX = Math.Max(maxX, x + 1);
                        minY = Math.Min(minY, y);
                        maxY = Math.Max(maxY, y + 1);
                    }
            return minX < maxX ? new RectInt(minX, minY, maxX - minX, maxY - minY) : new RectInt();
        }
    }
}
