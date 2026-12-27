using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami
{
    // Export only. The preview is fully composited on opaque pixels by WPF.
    internal sealed class Capture : IDisposable
    {
        readonly string path;
        readonly int width, height, delay;
        List<int[]> frames = new List<int[]>();

        public Capture(string filename, int width, int height, int delayCentiseconds)
        {
            if (width < 1 || width > 65535 || height < 1 || height > 65535 ||
                delayCentiseconds < 1 || delayCentiseconds > 65535) throw new ArgumentOutOfRangeException();
            path = filename;
            this.width = width;
            this.height = height;
            delay = delayCentiseconds;
        }

        public void AddFrame(BitmapSource source)
        {
            if (frames == null) throw new ObjectDisposedException("Capture");
            if (source.PixelWidth != width || source.PixelHeight != height)
                throw new ArgumentException("Each frame must match the canvas size.");
            if (source.Format != PixelFormats.Pbgra32 && source.Format != PixelFormats.Bgra32 &&
                source.Format != PixelFormats.Bgr32)
                source = new FormatConvertedBitmap(source, PixelFormats.Bgr32, null, 0);
            var pixels = new int[checked(width * height)];
            source.CopyPixels(pixels, width * 4, 0);
            frames.Add(pixels);
        }

        // Split the color range with the highest weighted squared error.
        // A shared adaptive palette keeps stationary areas pixel-identical across frames.
        sealed class Box
        {
            public readonly List<int> Colors = new List<int>();
            public int Mean, Axis, Cut;
            public double Error;
            public void Measure(Dictionary<int, int> counts)
            {
                Error = 0;
                Mean = 0;
                if (Colors.Count == 1) { Mean = Colors[0]; return; }
                for (int shift = 0; shift <= 16; shift += 8)
                {
                    long n = 0, s = 0, ss = 0;
                    foreach (int rgb in Colors)
                    {
                        int value = (rgb >> shift) & 255;
                        long weight = counts[rgb];
                        n += weight;
                        s += weight * value;
                        ss += weight * value * value;
                    }
                    Mean |= (int)((s + n / 2) / n) << shift;
                    double err = (ss - (double)s * s / n) * (shift == 8 ? 4 : shift == 16 ? 3 : 2);
                    if (err > Error) { Error = err; Axis = shift; Cut = (int)(s / n); }
                }
            }
        }

        int[] Colors()
        {
            var counts = new Dictionary<int, int>();
            int stride = width * height < 20000 ? 1 : 7;
            int offset = 0;
            foreach (int[] pixels in frames)
            {
                for (int i = offset % stride; i < pixels.Length; i += stride)
                {
                    int rgb = pixels[i] & 0xffffff, count;
                    counts.TryGetValue(rgb, out count);
                    counts[rgb] = count + 1;
                }
                ++offset;
            }
            var first = new Box();
            first.Colors.AddRange(counts.Keys);
            first.Measure(counts);
            var boxes = new List<Box> {first};
            while (boxes.Count < 255)
            {
                Box next = null;
                foreach (Box b in boxes)
                    if (b.Error > 0 && (next == null || b.Error > next.Error)) next = b;
                if (next == null) break;
                var left = new Box();
                var right = new Box();
                foreach (int c in next.Colors)
                    (((c >> next.Axis) & 255) <= next.Cut ? left : right).Colors.Add(c);
                left.Measure(counts);
                right.Measure(counts);
                boxes.Remove(next);
                boxes.Add(left);
                boxes.Add(right);
            }
            int[] palette = new int[boxes.Count + 1];
            for (int i = 0; i < boxes.Count; ++i) palette[i + 1] = boxes[i].Mean;
            return palette;
        }

        static byte Nearest(int rgb, int[] palette)
        {
            int smallest = int.MaxValue, index = 1;
            for (int i = 1; i < palette.Length; ++i)
            {
                int r = (palette[i] >> 16) - (rgb >> 16);
                int g = ((palette[i] >> 8) & 255) - ((rgb >> 8) & 255);
                int b = (palette[i] & 255) - (rgb & 255);
                int d = 3 * r * r + 4 * g * g + 2 * b * b;
                if (d < smallest) { smallest = d; index = i; }
                if (d == 0) break;
            }
            return (byte)index;
        }

        public void Dispose()
        {
            if (frames == null) return;
            try
            {
                if (frames.Count == 0) return;
                var palette = Colors();
                var map = new byte[1 << 24];
                var last = new byte[width * height];
                var changes = new byte[last.Length];
                using (var w = new BinaryWriter(File.Create(path)))
                {
                    w.Write(Encoding.ASCII.GetBytes("GIF89a"));
                    w.Write((ushort)width);
                    w.Write((ushort)height);
                    w.Write(new byte[] {0xf7, 0, 0});
                    for (int i = 0; i < 256; ++i)
                    {
                        int c = i < palette.Length ? palette[i] : 0;
                        w.Write((byte)(c >> 16));
                        w.Write((byte)(c >> 8));
                        w.Write((byte)c);
                    }
                    w.Write(new byte[] {0x21, 0xff, 11});
                    w.Write(Encoding.ASCII.GetBytes("NETSCAPE2.0"));
                    w.Write(new byte[] {3, 1, 0, 0, 0});
                    foreach (int[] pixels in frames)
                    {
                        int xmin = width, ymin = height, xmax = -1, ymax = -1;
                        for (int i = 0; i < last.Length; ++i)
                        {
                            int rgb = pixels[i] & 0xffffff;
                            byte c = map[rgb];
                            if (c == 0) map[rgb] = c = Nearest(rgb, palette);
                            if (last[i] == c) { changes[i] = 0; continue; }
                            last[i] = changes[i] = c;
                            int x = i % width, y = i / width;
                            if (x < xmin) xmin = x;
                            if (x > xmax) xmax = x;
                            if (y < ymin) ymin = y;
                            if (y > ymax) ymax = y;
                        }
                        if (xmax < 0) xmin = xmax = ymin = ymax = 0;
                        // Keep preceding frame on canvas. Index zero denotes unchanged pixels.
                        w.Write(new byte[] {0x21, 0xf9, 4, 5});
                        w.Write((ushort)delay);
                        w.Write(new byte[] {0, 0, 0x2c});
                        w.Write((ushort)xmin);
                        w.Write((ushort)ymin);
                        w.Write((ushort)(xmax - xmin + 1));
                        w.Write((ushort)(ymax - ymin + 1));
                        w.Write(new byte[] {0, 8});
                        var lzw = new Lzw(w);
                        for (int y = ymin; y <= ymax; ++y)
                            for (int x = xmin; x <= xmax; ++x) lzw.Add(changes[y * width + x]);
                        lzw.Finish();
                    }
                    w.Write((byte)0x3b);
                }
            }
            finally { frames = null; }
        }

        sealed class Lzw
        {
            readonly BinaryWriter output;
            readonly Dictionary<int, int> codes = new Dictionary<int, int>(4096);
            readonly byte[] block = new byte[255];
            int prefix = -1, next = 258, size = 9, bits, pending, count;
            public Lzw(BinaryWriter w) { output = w; Emit(256); }
            void Flush()
            {
                output.Write((byte)count);
                output.Write(block, 0, count);
                count = 0;
            }
            void Emit(int code)
            {
                pending |= code << bits;
                bits += size;
                while (bits >= 8)
                {
                    block[count++] = (byte)pending;
                    if (count == 255) Flush();
                    pending >>= 8;
                    bits -= 8;
                }
                if (next == (1 << size) && size < 12) ++size;
            }
            public void Add(byte c)
            {
                if (prefix < 0) { prefix = c; return; }
                int key = (prefix << 8) | c, code;
                if (codes.TryGetValue(key, out code)) { prefix = code; return; }
                Emit(prefix);
                if (next < 4096) codes.Add(key, next++);
                else { Emit(256); codes.Clear(); size = 9; next = 258; }
                prefix = c;
            }
            public void Finish()
            {
                Emit(prefix);
                Emit(257);
                if (bits > 0) block[count++] = (byte)pending;
                if (count > 0) Flush();
                output.Write((byte)0);
            }
        }
    }
}
