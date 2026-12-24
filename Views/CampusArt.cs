using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace XinTiao
{
    // Coordinates from the approved B preview. Only the natural crown to
    // sole distance participates in fitting. The bun lives above that frame.
    internal sealed partial class CampusArt
    {
        private const double Chin=881, Sole=1472, HeadRatio=.89;
        private const double Head=(Chin-336)*HeadRatio, Body=Sole-Chin;
        private const double Stature=663.76, Unit=Stature/(Body+Head);
        internal const double Foot=886;
        private const double Neck=Foot-Body*Unit;
        // Match the two dresses' painted interval [18,891] on a 918px canvas.
        internal const double Height=Stature*918/873, Bottom=Foot+Stature*27/873;
        internal const int Width=544, FullHeight=870;
        internal static readonly Rect Frame=new Rect(-220,Bottom-Height,440,Height);
        internal static readonly Rect Canvas=new Rect(-Width/2,Bottom-FullHeight,Width,FullHeight);
        private static readonly Lazy<BitmapSource> Model=new Lazy<BitmapSource>(()=>PoseArt.Load("JK-B","Campus"));
        private const string Shoes="M371 1210H664L633 1258L635 1278L676 1510H358L387 1272Z";
        private const string Front="M0 0H1027V956H701L678 896L663 875L636 887L602 886L574 884Q521 886 469 884L433 886L407 888L385 878L356 902L340 954H0Z";

        internal readonly Point Eyes;
        internal readonly MatrixTransform Props;
        private readonly Lazy<BitmapSource> _image;
        internal BitmapSource Image { get { return _image.Value; } }

        // Body sprites have the scale of the approved backpack. Symmetric side
        // trimming keeps x=0 at the centre. All crops end 26 px below the sole.
        internal static Rect Placement(BitmapSource image)
        {
            return new Rect(-image.PixelWidth*.5,Foot+26-image.PixelHeight,image.PixelWidth,image.PixelHeight);
        }

        internal static BitmapSource Load(string key)
        {
            return PoseArt.Load(key,"Campus/Uniform");
        }

        internal static MatrixTransform Stage(double sx,double sy,double dx,double dy)
        {
            var result=new MatrixTransform(sx,0,0,sy,dx,dy);
            result.Freeze();
            return result;
        }

        private CampusArt(string name,double eyeX,double eyeY,MatrixTransform props=null)
        {
            Eyes=new Point(eyeX,eyeY);
            Props=props;
            _image=new Lazy<BitmapSource>(()=>Load("JK-"+name));
        }

        // Idle, greeting, heart and wardrobe still use the original layered model.
        private CampusArt()
        {
            double sx=Unit*1.594, sy=Unit*393/(673-410);
            double hs=Unit*HeadRatio, hx=sx-520*hs, hy=Neck-Chin*hs;
            Eyes=new Point(hx+522*hs,hy+710*hs);
            Props=Stage(sx,sy,0,Neck-410*sy);
            _image=new Lazy<BitmapSource>(delegate {
                var art=new DrawingVisual();
                RenderOptions.SetBitmapScalingMode(art,BitmapScalingMode.HighQuality);
                using(var dc=art.RenderOpen())
                {
                    dc.PushTransform(new TranslateTransform(-Canvas.X,-Canvas.Y));
                    dc.DrawDrawing(Layers.Legs);
                    Cut(dc,Layers.Bag,Upper+Hem,sx,sy,-194*sx,Props.Matrix.OffsetY);
                    Cut(dc,Model.Value,Front,hs,hs,hx,hy);
                    dc.Pop();
                }
                var image=new RenderTargetBitmap(Width,FullHeight,96,96,PixelFormats.Pbgra32);
                image.Render(art);
                image.Freeze();
                return image;
            });
        }

        private static void Cut(DrawingContext dc,BitmapSource source,string mask,double sx,double sy,double x,double y)
        {
            dc.PushTransform(new MatrixTransform(sx,0,0,sy,x,y));
            dc.PushClip(Geometry.Parse(mask));
            dc.DrawImage(source,new Rect(0,0,source.PixelWidth,source.PixelHeight));
            dc.Pop();
            dc.Pop();
        }

        internal static readonly CampusArt Idle=new CampusArt();
        // The effects are authored in the original prop coordinates. Only these
        // registrations change, never the model scale or the animation clock.
        internal static readonly CampusArt Work=new CampusArt("Work",1,432,Stage(0.93453,0.93237,0,116.79288));
        internal static readonly CampusArt Watch=new CampusArt("Watch",-2,432.4,Stage(0.79644,0.76704,31.92,175.09401));
        internal static readonly CampusArt Seedling=new CampusArt("Seedling",0,439.9,Stage(0.98326,0.95067,-19,125.06128));
        internal static readonly CampusArt Grade=new CampusArt("Grade",-1,434.7,Stage(0.98326,0.93599,0,133.9424));
        internal static readonly CampusArt Soda=new CampusArt("Soda",2,442,Stage(0.98326,0.96582,0,118.86522));
        internal static readonly CampusArt Badminton=new CampusArt("Badminton",2,429.6,Stage(0.98326,0.95067,-12,124.06128));
        internal static readonly CampusArt Taiyaki=new CampusArt("Taiyaki",1,436.1,Stage(0.98326,0.95819,0,119.00355));
        internal static readonly CampusArt Stand=new CampusArt("Stand",1.1,427.6);
        internal static readonly CampusArt Rest=new CampusArt("Rest",0,439.4);
    }
}
