using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace XinTiao
{
    // Companion panel badges.
    internal static class DailyArt
    {
        private static readonly Dictionary<DailyAction,DrawingImage> Cache = new Dictionary<DailyAction,DrawingImage>();
        private static readonly Brush Ink=Fill("783624"), Gold=Fill("FFBE45"), Red=Fill("F67357"), Milk=Fill("FFF6DC");
        private static readonly Brush Pink=Fill("FF937E"), Aqua=Fill("7CD5E8");
        private static Brush Fill(string rgb)
        {
            var b=new SolidColorBrush((Color)ColorConverter.ConvertFromString("#"+rgb));
            b.Freeze(); return b;
        }

        private static Pen Stroke(Brush color,double w)
        {
            return new Pen(color,w) { StartLineCap=PenLineCap.Round, EndLineCap=PenLineCap.Round, LineJoin=PenLineJoin.Round };
        }

        private static void Line(DrawingContext dc, Brush color, double width, string path)
        { dc.DrawGeometry(null,Stroke(color,width),Geometry.Parse(path)); }

        private static void Shape(DrawingContext dc, Brush fill, string path)
        {
            var shape=Geometry.Parse(path);
            dc.DrawGeometry(null,Stroke(Brushes.White,7),shape);
            dc.DrawGeometry(fill,Stroke(Ink,2.1),shape);
        }

        private static void Face(DrawingContext dc, bool sleepy)
        {
            for (int i=-1;i<=1;i+=2)
            {
                dc.DrawEllipse(Pink,null,new Point(32+12*i,38),3.6,2.1);
                if (!sleepy) dc.DrawEllipse(Ink,null,new Point(32+8*i,33),1.9,2.9);
            }
            if(sleepy) Line(dc,Ink,2,"M19 33Q23 38 27 33M37 33Q41 38 45 33");
            Line(dc,Ink,1.9,"M29 37Q32 41 35 37");
        }

        internal static DrawingImage Icon(DailyAction action)
        {
            DrawingImage result;
            if(Cache.TryGetValue(action,out result)) return result;
            var g=new DrawingGroup();
            using(var dc=g.Open())
            {
                dc.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,64,64));
                switch(action)
                {
                    case DailyAction.Morning:
                        for(int i=0;i<8;i++)
                        {
                            dc.PushTransform(new RotateTransform(i*45,32,32));
                            Line(dc,Brushes.White,9,"M32 5V11");
                            Line(dc,Red,4.2,"M32 5V11"); dc.Pop();
                        }
                        dc.DrawEllipse(new LinearGradientBrush(Colors.Khaki,Colors.Orange,90),Stroke(Ink,2.4),new Point(32,32),18,18);
                        Line(dc,Brushes.White,2.4,"M20 27Q23 21 29 20");
                        Face(dc,false); break;
                    case DailyAction.Evening:
                        Shape(dc,new LinearGradientBrush(Colors.LemonChiffon,Colors.Orange,75),
                            "M34 7C-4 9 1 58 33 57Q53 56 57 37C38 48 17 24 34 7Z");
                        Line(dc,Brushes.White,2.6,"M14 26Q16 18 23 15");
                        Line(dc,Ink,2.2,"M17 33Q22 38 26 33");
                        dc.DrawEllipse(Pink,null,new Point(20,40),4,2);
                        Shape(dc,Gold,"M47 6Q49 16 57 18Q49 20 47 29Q45 20 37 18Q45 16 47 6Z"); break;
                    case DailyAction.Water:
                        Shape(dc,Milk,"M10 12H54L50 52Q50 59 43 59H21Q14 59 14 52Z");
                        dc.DrawGeometry(Aqua,null,Geometry.Parse("M14 25C26 18 33 31 50 23L47 51Q47 56 42 56H22Q17 56 17 51Z"));
                        Line(dc,Brushes.White,3,"M19 22L20 32"); Face(dc,false); break;
                    case DailyAction.Stretch:
                        Line(dc,Ink,4,"M21 50L16 57M43 50L48 57");
                        Shape(dc,Red,"M7 20Q4 6 20 7L23 11L10 23Z M57 20Q60 6 44 7L41 11L54 23Z");
                        dc.DrawEllipse(Red,Stroke(Ink,2.4),new Point(32,34),22,22);
                        dc.DrawEllipse(Milk,Stroke(Ink,1.5),new Point(32,34),17,17);
                        Line(dc,Ink,3,"M32 22V34L41 39"); dc.DrawEllipse(Gold,null,new Point(32,34),3.2,3.2); break;
                    case DailyAction.EyeRest:
                        Shape(dc,Milk,"M4 34Q30 -4 60 34Q33 70 4 34Z");
                        dc.DrawEllipse(Fill("7CC9AA"),Stroke(Ink,2),new Point(32,34),13,13);
                        dc.DrawEllipse(Ink,null,new Point(32,34),7,8);
                        dc.DrawEllipse(Brushes.White,null,new Point(29,30),3.5,3.5);
                        Shape(dc,Gold,"M48 5Q50 15 58 16Q50 17 48 26Q46 17 38 16Q46 15 48 5Z"); break;
                    case DailyAction.Nap:
                        Shape(dc,new LinearGradientBrush(Colors.White,Colors.LightBlue,90),
                            "M15 52C0 52 1 30 14 29Q19 8 38 20Q52 15 52 31C64 34 60 52 49 52Z");
                        Face(dc,true); Line(dc,Ink,2.6,"M44 5H54L44 14H55"); break;
                }
            }
            result=new DrawingImage(g);
            result.Freeze();
            Cache.Add(action,result);
            return result;
        }
    }
}
