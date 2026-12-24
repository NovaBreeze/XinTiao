using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusArt
    {
        // The head (including bun and both curls) and legs come from the same
        // B drawing as the static poses. Every path is in its own PNG's pixels.
        private const string Hem="V680H279L272 665Q194 682 116 665L109 680H0Z";
        private const string Upper="M0 464L89 464L105 428L137 413L194 405L239 409L272 420L288 456L304 464H500";
        private static class Layers
        {
            internal static readonly BitmapSource Bag=PoseArt.Load("JK-Idle","Campus");
            internal static readonly Drawing Legs=FX.Art(dc=>
                Cut(dc,Model.Value,Shoes,Unit,Unit*1.038,-513.5*Unit,Foot-Sole*Unit*1.038));
            internal static readonly Drawing Head=FX.Art(dc=>Cut(dc,Model.Value,Front,1,1,-520,-Chin));
            internal static readonly Drawing Skirt=FX.Art(dc=>Cut(dc,Bag,
                "M0 624L95 577L124 548L157 531H233L268 551L306 594L375 636"+Hem,1,1,-194,0));
            internal static readonly Drawing Idle=Top("M0 350H375V628");
            internal static Drawing Top(string mask)
            {
                return FX.Art(dc=>{
                    dc.PushTransform(new TranslateTransform(-194,0));
                    dc.PushClip(Geometry.Parse(mask+"L300 600L259 557H128L94 580L0 626Z"));
                    Cut(dc,Bag,Upper+Hem,1,1,0,0);
                    dc.Pop();
                    dc.Pop();
                });
            }
        }

        // The forearm is a separate front layer so the fingertips pass in
        // front of the curl. The overlapping sleeve stays fixed at the elbow.
        private static class Gestures
        {
            private static readonly BitmapSource Sheet=PoseArt.Load("JK-Gestures","Campus");
            internal static readonly Drawing Wave=FX.Art(dc=>{
                dc.DrawDrawing(Layers.Top("M0 511L71 511L84 516L97 517L138 501H259L289 515L305 512L380 515V628"));
                Cut(dc,Sheet,"M140 431L207 399L226 369L268 292L311 210L361 135H812V430L769 433L723 469L666 458L639 461L652 536L590 539L563 463L480 448L400 456L360 540L299 540L313 459L268 469L209 451L168 478Z",
                    .427,.381,-480*.427,410-160*.381);
            });
            internal static readonly Drawing Arm=FX.Art(dc=>Cut(dc,Sheet,
                "M90 162H301L285 254L259 293L292 346L303 383L281 410L219 400L194 387H90Z",1,1,-259,-347));
            internal static readonly Drawing Heart=FX.Art(dc=>{
                dc.DrawDrawing(Layers.Top("M0 510L100 510L146 517L198 518L253 518L292 511L380 507V628"));
                Cut(dc,Sheet,"M1028 127H1570V434L1510 444L1434 456L1403 441L1342 452L1300 483L1256 455L1192 450L1157 466L1095 457L1035 433Z",
                    .416,.385,-1297*.416,410-160*.385);
            });
        }

        private static class Expression
        {
            // Twelve eyelid positions each for blinking and smiling. The
            // open frame always uses the untouched eyes on the B portrait.
            internal static readonly BitmapSource[] Lids=LoadLids();
            private static BitmapSource[] LoadLids()
            {
                var sheet=PoseArt.Load("JK-Lids","Campus");
                var frames=new BitmapSource[24];
                for(int i=0;i<frames.Length;i++)
                {
                    frames[i]=new CroppedBitmap(sheet,new Int32Rect(i%4*240,i/4*88,240,88));
                    frames[i].Freeze();
                }
                return frames;
            }

            internal static readonly Drawing Blush=FX.Art(dc=>{
                var rose=new RadialGradientBrush(Color.FromArgb(69,255,92,112),Color.FromArgb(0,255,92,112));
                foreach(double x in new[]{394.0,650.0}) dc.DrawEllipse(rose,null,new Point(x-520,779-Chin),92,46.92);
            });
        }

        internal static void BackpackBody(DrawingContext dc,Pose pose,double drift)
        {
            dc.DrawDrawing(Layers.Legs);
            dc.PushTransform(Idle.Props);
            dc.DrawDrawing(pose==Pose.Greet ? Gestures.Wave : pose==Pose.Heart ? Gestures.Heart : Layers.Idle);
            dc.PushTransform(new RotateTransform(drift*180/Math.PI,0,527));
            dc.DrawDrawing(Layers.Skirt);
            dc.Pop();
            dc.Pop();
        }

        internal static void Face(DrawingContext dc,double tilt,double bob,double closed,bool smile,double blush)
        {
            double s=Unit*HeadRatio, a=s*Math.Cos(tilt), b=s*Math.Sin(tilt);
            dc.PushTransform(new MatrixTransform(a,b,-b,a,Idle.Props.Matrix.M11,Neck+bob));
            dc.DrawDrawing(Layers.Head);
            if(closed>=.052)
            {
                int index=(smile?12:0)+(int)Math.Round(closed*12)-1;
                dc.DrawImage(Expression.Lids[index],new Rect(281-520,604-Chin,480,176));
            }
            if(blush>0) FX.Put(dc,Expression.Blush,0,0,1,0,blush);
            dc.Pop();
        }

        internal static void WaveHand(DrawingContext dc,double angle)
        {
            dc.PushTransform(Idle.Props);
            dc.PushTransform(new MatrixTransform(.427,0,0,.381,(259-480)*.427,410+(347-160)*.381));
            FX.Put(dc,Gestures.Arm,0,0,1,angle);
            dc.Pop();
            dc.Pop();
        }
    }

    internal sealed partial class CampusAct
    {
        private static double Breath(double age) { return .5-.5*Math.Cos(Tau*age/3.9); }

        private static double Blink(double t)
        {
            return LayeredPose.Ease(t/.068)*(1-LayeredPose.Ease((t-.107)/.096));
        }

        private void PaintBackpack(DrawingContext dc,double age)
        {
            // Keep the same pointer area as the previous single bitmap, even
            // between the clipped layers and above the crown at the bun.
            dc.DrawRectangle(Brushes.Transparent,null,CampusArt.Canvas);
            double cycle=age/3.9%1;
            CampusArt.BackpackBody(dc,PoseId,.007*Math.Sin(cycle*Tau-.45));
            dc.PushTransform(_art.Props);
            Bracelet(dc,PoseId==Pose.Idle?cycle:Clamp(age/2.35));
            Bag(dc,cycle);
            dc.Pop();

            bool smile=PoseId==Pose.Heart;
            double tilt,closed;
            if(smile)
            {
                tilt=.024*Bell(age/2.38);
                closed=LayeredPose.Ease((age-.35)/.105)*(1-LayeredPose.Ease((age-1.19)/.14));
            }
            else if(PoseId==Pose.Greet)
            {
                tilt=-.024*Bell(age/2.24);
                closed=Blink(age-1.28);
            }
            else
            {
                double t=age%8.9;
                tilt=.004*Math.Sin(Tau*cycle);
                closed=Math.Max(Blink(t-1.34),Math.Max(Blink(t-5.61),Blink(t-5.95)));
            }
            CampusArt.Face(dc,tilt,-1.35*Breath(age),closed,smile,smile?Bell(age/2.4):0);
            if(PoseId==Pose.Greet)
            {
                double u=Progress(age);
                CampusArt.WaveHand(dc,(-.09+.228*Math.Sin(Tau*(2.18*u-.092)))*Span(u,.125,.78));
            }
        }
    }
}
