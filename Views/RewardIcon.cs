using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Item = XinTiao.SalarySession.Item;

namespace XinTiao
{
    // Share one frozen drawing per gift across the desktop, caption and journal.
    internal sealed partial class RewardIcon
    {
        private static readonly Dictionary<string, ImageSource> Cache = new Dictionary<string, ImageSource>();
        private readonly DrawingGroup _rim = new DrawingGroup(), _paint = new DrawingGroup();
        private static SolidColorBrush Solid(string hex)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#" + hex));
            b.Freeze();
            return b;
        }

        private static Brush Shade(string top, string middle, string bottom)
        {
            var b = new LinearGradientBrush(Solid(top).Color, Solid(bottom).Color, new Point(.32,0), new Point(.6,1));
            b.GradientStops.Add(new GradientStop(Solid(middle).Color, .62));
            b.Freeze();
            return b;
        }

        private static readonly Brush Ink = Solid("642E21"), Honey = Solid("B85D2E"), Tint = Solid("FF8A79"),
            Milk = Solid("FFF4D8"), White = Brushes.White, Cocoa = Shade("AB6140","84432B","59281E"),
            Cream = Shade("FFFFFF","FFF5DF","F7C898"), Red = Shade("FF9380","FA5346","BC2C26"),
            Rose = Shade("FFD5DB","FF93A6","E84E6E"), Peach = Shade("FFCE8F","FF9260","DF5430"),
            Gold = Shade("FFF191","FFBA3A","F4831E"), Caramel = Shade("FFE1A5","D78E50","A54928"),
            Leaf = Shade("DFF57C","96BF47","538439"), Jade = Shade("BCFFE0","69D6B9","369B88"),
            Sky = Shade("D4F8FF","84D6ED","538ACB"), Blue = Shade("AEC9FF","6D8AD7","454B96"),
            Plum = Shade("F6DEFF","C993EE","8D5CBF"), Glass = Shade("995561","603544","311A29");

        private static Pen Stroke(Brush b, double width)
        {
            return new Pen(b,width) { LineJoin=PenLineJoin.Round, StartLineCap=PenLineCap.Round, EndLineCap=PenLineCap.Round };
        }

        private void Shape(Geometry shape, Brush fill, double width, Brush line)
        {
            if (width > 0) _rim.Children.Add(new GeometryDrawing(White, Stroke(White,width + 6), shape));
            _paint.Children.Add(new GeometryDrawing(fill, width > 0 ? Stroke(line ?? Ink, width) : null, shape));
        }
        private void P(Brush fill, string d, double pen = 2.35, Brush outline = null)
        { Shape(Geometry.Parse(d), fill, pen, outline); }
        private void L(Brush ink, double width, string d)
        {
            var path = Geometry.Parse(d);
            _rim.Children.Add(new GeometryDrawing(null, Stroke(White,width + 5), path));
            _paint.Children.Add(new GeometryDrawing(null, Stroke(ink,width), path));
        }
        private void E(Brush b, double x, double y, double rx, double ry, double pen = 2.25)
        { Shape(new EllipseGeometry(new Point(x,y),rx,ry), b,pen,null); }
        private void R(Brush b, double x, double y, double w, double h, double radius, double pen = 2.25)
        { Shape(new RectangleGeometry(new Rect(x,y,w,h),radius,radius),b,pen,null); }
        private void Dot(Brush b, double x, double y, double r) { E(b,x,y,r,r,0); }
        private void Shine(string d) { L(White,2.6,d); }
        private void Heart(double x, double y, double size, Brush fill)
        {
            var g = Geometry.Parse("M0 8 C-2 6 -10 1 -10 -4 C-10 -10 -3 -11 0 -6 C4 -11 10 -10 10 -4 C10 1 2 7 0 8Z").Clone();
            g.Transform = new MatrixTransform(size/20,0,0,size/20,x,y);
            Shape(g,fill,0,null);
        }
        private void Flower(double x, double y, double radius, Brush petals)
        {
            for (int i=0;i<5;i++)
                E(petals,x+radius*.56*Math.Sin(1.257*i),y-radius*.56*Math.Cos(1.257*i),radius*.44,radius*.44,1.2);
            E(Gold,x,y,radius*.36,radius*.36,1);
            Dot(White,x-1,y-1,1);
        }
        private void Smile(double x, double y, double s = 1, bool happy = false)
        {
            for(int side=-1;side<=1;side+=2)
            {
                double eye=x+side*7*s;
                E(Tint, x+side*10.6*s,y+3.6*s,3.4*s,1.9*s,0);
                if (happy)
                {
                    var g = Geometry.Parse("M-2.5 1 Q0 -4 2.5 1").Clone();
                    g.Transform = new MatrixTransform(s,0,0,s,eye,y);
                    _paint.Children.Add(new GeometryDrawing(null,Stroke(Ink,2*s),g));
                }
                else
                {
                    E(Ink,eye,y,2.25*s,3*s,0);
                    Dot(White,eye-.6*s,y-1.25*s,.83*s);
                }
            }
            var mouth = Geometry.Parse("M-2.7 2 Q0 6.5 2.7 2").Clone();
            mouth.Transform = new MatrixTransform(s,0,0,s,x,y);
            _paint.Children.Add(new GeometryDrawing(null,Stroke(Ink,1.8*s),mouth));
        }

        private DrawingImage Finish()
        {
            var sticker = new DrawingGroup();
            sticker.Children.Add(_rim);
            sticker.Children.Add(_paint);
            var bounds = sticker.Bounds;
            double scale = 64 / Math.Max(bounds.Width,bounds.Height);
            sticker.Transform = new MatrixTransform(scale,0,0,scale,32-(bounds.X+bounds.Width/2)*scale,32-(bounds.Y+bounds.Height/2)*scale);
            var tile = new DrawingGroup();
            tile.Children.Add(new GeometryDrawing(Brushes.Transparent,null,new RectangleGeometry(new Rect(0,0,64,64))));
            tile.Children.Add(sticker);
            var icon = new DrawingImage(tile);
            icon.Freeze();
            return icon;
        }

        internal static ImageSource Get(string name)
        {
            ImageSource image;
            if (!Cache.TryGetValue(name,out image))
            {
                var gift = GiftBook.Find(name);
                if (gift != null)
                {
                    // WPF filters rotated bitmaps differently. Decode once at
                    // twice desktop size to keep thin strokes smooth in motion.
                    image = PoseArt.Load(gift.Art,"Gifts",120);
                }
                else
                {
                    var art = new RewardIcon();
                    art.Illustrate(name);
                    image = art.Finish();
                }
                Cache.Add(name,image);
            }
            return image;
        }

        internal static FrameworkElement Create(Item item)
        {
            var image = new Image { Source = Get(item.Name), Stretch=Stretch.Uniform, SnapsToDevicePixels=false };
            RenderOptions.SetBitmapScalingMode(image,BitmapScalingMode.HighQuality);
            return image;
        }
    }
}
