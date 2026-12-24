using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32.SafeHandles;

namespace XinTiao
{
    // Each cursor is a real, per-window Windows cursor. The tip stays on the
    // pointer even when the wrist rocks. No visual is added to the hit-test tree.
    internal sealed class PetCursors : IDisposable
    {
        internal const int Pointing = 0, Palm = 1, Beats = 12;
        internal readonly int Size;
        private readonly Cursor[] _cache = new Cursor[2 + Beats];

        internal PetCursors(int size) { Size = size; }

        internal Cursor Get(int frame)
        {
            if (_cache[frame] != null) return _cache[frame];
            Point hotspot;
            var bitmap = Draw(frame, Size, out hotspot);
            try { return _cache[frame] = MakeCursor(bitmap, hotspot); }
            catch (Win32Exception) { return _cache[frame] = Cursors.Hand; }
        }

        public void Dispose()
        {
            foreach (var cursor in _cache)
                if (cursor != null && cursor != Cursors.Hand) cursor.Dispose();
        }

        private static readonly Brush Ink = ColorBrush("#713927");
        private static readonly Brush Cream = ColorBrush("#FFF7E9");
        private static readonly Brush Peach = ColorBrush("#FFD6B2");
        private static readonly Brush Berry = ColorBrush("#E74D47");
        private static readonly Brush Rim = ColorBrush("#FFFDF7");

        private static Brush ColorBrush(string hex)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            b.Freeze();
            return b;
        }

        private static Pen Line(Brush brush, double width)
        {
            return new Pen(brush,width) { StartLineCap=PenLineCap.Round, EndLineCap=PenLineCap.Round,
                                           LineJoin=PenLineJoin.Round };
        }

        private static void Sticker(DrawingContext dc, Geometry shape, Brush fill)
        {
            dc.DrawGeometry(fill, Line(Rim,6), shape);
            dc.DrawGeometry(fill, Line(Ink,2.8), shape);
        }

        private static void Heart(DrawingContext dc, double x, double y, double scale, bool floating)
        {
            dc.PushTransform(new TranslateTransform(x,y));
            dc.PushTransform(new ScaleTransform(scale,scale));
            var heart=Geometry.Parse("M0,6 C-1,5 -9,1 -7,-4 Q-5,-9 0,-5 Q5,-9 7,-4 C9,1 1,5 0,6 Z");
            if (floating) Sticker(dc,heart,Berry);
            else dc.DrawGeometry(Berry,null,heart);
            dc.DrawEllipse(Rim,null,new Point(-3.5,-3.4),1.45,1.1);
            dc.Pop(); dc.Pop();
        }

        private static void Cuff(DrawingContext dc, double x, double y, double angle, bool outline = false)
        {
            dc.PushTransform(new TranslateTransform(x,y));
            dc.PushTransform(new RotateTransform(angle));
            var band = new RectangleGeometry(new Rect(-14,-5.5,28,11),3.6,3.6);
            if (outline)
            {
                dc.DrawGeometry(Rim,Line(Rim,6),band);
                dc.Pop(); dc.Pop();
                return;
            }
            dc.DrawGeometry(Berry,null,band);
            dc.PushClip(band);
            var stripe=Line(ColorBrush("#85FFF1CD"),4);
            for (int i=-8; i<=8; i+=8) dc.DrawLine(stripe,new Point(i,-6),new Point(i,6));
            dc.DrawLine(stripe,new Point(-14,-1),new Point(14,-1));
            dc.Pop();
            dc.DrawGeometry(null,Line(Ink,2.7),band);
            dc.Pop(); dc.Pop();
        }

        private static void PointHand(DrawingContext dc)
        {
            var hand=Geometry.Parse("M22,48 C19,43 12,40 6,33 C1,27 7,22 12,26 L18,31 L12,11 C10,4 19,1 22,9 L26,22 "+
                "C26,16 34,16 36,22 C38,18 45,19 46,25 C50,21 56,25 55,32 Q55,41 49,48 L49,54 Q49,57 46,57 L25,59 Q22,59 22,56 Z");
            Sticker(dc,hand,Cream);
            dc.DrawGeometry(Peach,null,Geometry.Parse("M7,30 Q16,39 27,42 Q44,47 53,30 Q54,39 47,48 L24,50 C21,42 12,38 7,30 Z"));
            dc.DrawGeometry(null,Line(Ink,2.4),Geometry.Parse("M26,22 L27,26 M36,22 L36.6,26 M46,25 L46,28"));
            dc.DrawGeometry(null,Line(Brushes.White,2.5),Geometry.Parse("M15.5,11 Q15,8 17.5,8 L18,8"));
            Heart(dc,34.5,36,.94,false);
            Cuff(dc,35.5,52,-5);
        }

        private static void PatHand(DrawingContext dc, double t)
        {
            // Rotate about the resting fingertip. A short press, then a softer recoil.
            double press = Math.Sin(2 * Math.PI * t) * (1-t);
            dc.PushTransform(new RotateTransform(13*press,11,48));
            var hand=Geometry.Parse("M46,26 C38,22 32,19 24,21 L14,24 Q9,25 10,31 Q4,34 7,39 Q3,45 10,47 Q11,54 18,49 "+
                "L26,44 L32,43 L27,47 C21,52 27,58 33,55 L43,50 Q48,47 50,43 L48,42 L53,25 Z");
            Cuff(dc,50.5,34,103,true);
            Sticker(dc,hand,Cream);
            dc.DrawGeometry(Peach,null,Geometry.Parse("M12,46 L25,40 Q39,40 47,33 L46,45 L32,53 Q28,55 27,51 L36,42 Q32,39 25,43 L16,49 Q13,50 12,46 Z"));
            dc.DrawGeometry(null,Line(Ink,2.35),Geometry.Parse("M10,31 L19,27.5 L23,27 M7,39 Q14,33 23,32 M10,47 Q16,41 24,38 M32,43 L35,42"));
            dc.DrawGeometry(null,Line(Brushes.White,2.5),Geometry.Parse("M26,24 Q30,23 34,25"));
            Heart(dc,34,32,.85,false);
            Cuff(dc,50.5,34,103);
            dc.Pop();
            if (t<=0) return;
            double strength = Math.Min(1,Math.Sin(Math.PI*t)*1.65);
            Heart(dc,17+3*t,16-8*t,.94*strength,true);
            dc.PushTransform(new TranslateTransform(34+3*t,14-6*t));
            dc.PushTransform(new ScaleTransform(strength,strength));
            dc.DrawGeometry(ColorBrush("#FFD258"),Line(Ink,1.5),Geometry.Parse("M0,-6 Q1,-1 5,0 Q1,1 0,6 Q-1,1 -5,0 Q-1,-1 0,-6 Z"));
            dc.Pop(); dc.Pop();
        }

        internal static RenderTargetBitmap Draw(int frame, int size, out Point hotspot)
        {
            var visual = new DrawingVisual();
            double k = size/64.0;
            hotspot = frame == Pointing ? new Point(16*k,5*k) : new Point(11*k,48*k);
            using (DrawingContext dc = visual.RenderOpen())
            {
                dc.PushTransform(new ScaleTransform(k,k));
                if (frame == Pointing) PointHand(dc);
                else PatHand(dc,(frame-1.0)/(Beats+1));
                dc.Pop();
            }
            var image = new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);
            image.Render(visual);
            image.Freeze();
            return image;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct IconInfo
        {
            public int IsIcon, X, Y;
            public IntPtr Mask, Color;
        }

        [DllImport("gdi32.dll",SetLastError=true)]
        private static extern IntPtr CreateBitmap(int w, int h, uint planes, uint bits, byte[] data);
        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr bitmap);
        [DllImport("user32.dll",SetLastError=true)]
        private static extern IntPtr CreateIconIndirect(ref IconInfo info);
        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr handle);

        private sealed class CursorHandle : SafeHandleZeroOrMinusOneIsInvalid
        {
            internal CursorHandle(IntPtr value) : base(true) { SetHandle(value); }
            protected override bool ReleaseHandle() { return DestroyIcon(handle); }
        }

        private static Cursor MakeCursor(BitmapSource bitmap, Point hotspot)
        {
            int n = bitmap.PixelWidth;
            var pixels = new byte[n*n*4];
            // CreateIconIndirect premultiplies the color bitmap. Pass straight
            // alpha so the light sticker edge doesn't acquire a dark fringe.
            new FormatConvertedBitmap(bitmap,PixelFormats.Bgra32,null,0).CopyPixels(pixels,n*4,0);
            var info = new IconInfo { X=(int)Math.Round(hotspot.X), Y=(int)Math.Round(hotspot.Y) };
            try
            {
                info.Color = CreateBitmap(n,n,1,32,pixels);
                if (info.Color == IntPtr.Zero) throw new Win32Exception();
                info.Mask = CreateBitmap(n,n,1,1,new byte[((n+15)/16)*2*n]);
                if (info.Mask == IntPtr.Zero) throw new Win32Exception();
                IntPtr handle = CreateIconIndirect(ref info);
                if (handle == IntPtr.Zero) throw new Win32Exception();
                return CursorInteropHelper.Create(new CursorHandle(handle));
            }
            finally
            {
                if (info.Mask != IntPtr.Zero) DeleteObject(info.Mask);
                if (info.Color != IntPtr.Zero) DeleteObject(info.Color);
            }
        }
    }
}
