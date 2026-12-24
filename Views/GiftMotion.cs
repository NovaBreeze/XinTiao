using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class RewardAct
    {
        // The anchor is measured on the square sticker, in hundredths. Effects
        // travel with the gift, never with a hand, eye, or other part of the cel.
        internal sealed class GiftMotion
        {
            internal enum Drift { Beat, Hop, Bob, Sway, Peek, Float, Tick, Fly, Wobble }
            internal enum Accent
            {
                Hearts, Steam, Cloud, Leaf, Paw, Bubbles, Honey, Petal, Trail, Daisy, Sleep, Music,
                Drops, Snow, Wind, Rain, Splash, Popcorn, Flash, Firework, Orbit, Stars, Lamp,
                Letter, Sunset, Firefly, Rainbow, Drizzle, Fountain, Compass, Sand, Maple, Globe, Album
            }

            internal readonly Pose Pose;
            internal readonly Accent Effect;
            private readonly Drift _drift;
            private readonly double _x, _y;
            internal Drift Movement { get { return _drift; } }
            internal Point Anchor { get { return new Point(_x, _y); } }

            private GiftMotion(Pose pose, Drift drift, Accent effect, double x, double y)
            {
                Pose=pose; _drift=drift; Effect=effect; _x=x; _y=y;
            }

            internal static GiftMotion For(string art)
            {
                switch (art)
                {
                    case "01": return new GiftMotion(Pose.Shy, Drift.Beat, Accent.Hearts, 48, 31); // 爱心吐司
                    case "02": return new GiftMotion(Pose.Peace, Drift.Hop, Accent.Steam, 43, 29); // 小熊煎蛋
                    case "03": return new GiftMotion(Pose.Butterfly, Drift.Bob, Accent.Cloud, 55, 16); // 云朵牛奶
                    case "04": return new GiftMotion(Pose.Shy, Drift.Sway, Accent.Hearts, 52, 49); // 挨在一起的樱桃
                    case "05": return new GiftMotion(Pose.Blossom, Drift.Peek, Accent.Leaf, 61, 18); // 给你剥的橘子
                    case "06": return new GiftMotion(Pose.Peace, Drift.Hop, Accent.Paw, 52, 41); // 兔耳苹果
                    case "07": return new GiftMotion(Pose.Shy, Drift.Float, Accent.Steam, 38, 11); // 猫咪拿铁
                    case "08": return new GiftMotion(Pose.Butterfly, Drift.Sway, Accent.Bubbles, 58, 25); // 桃子咕嘟水
                    case "09": return new GiftMotion(Pose.Butterfly, Drift.Hop, Accent.Honey, 68, 42); // 叠叠松饼
                    case "10": return new GiftMotion(Pose.Shy, Drift.Peek, Accent.Petal, 62, 20); // 雏菊悄悄话
                    case "11": return new GiftMotion(Pose.Peace, Drift.Beat, Accent.Paw, 52, 40); // 猫爪便签
                    case "12": return new GiftMotion(Pose.Butterfly, Drift.Fly, Accent.Trail, 19, 64); // 飞到你那边
                    case "13": return new GiftMotion(Pose.Butterfly, Drift.Tick, Accent.Leaf, 68, 17); // 发芽铅笔
                    case "14": return new GiftMotion(Pose.Blossom, Drift.Sway, Accent.Daisy, 48, 38); // 第一朵小花
                    case "15": return new GiftMotion(Pose.Peace, Drift.Wobble, Accent.Honey, 66, 75); // 瓢虫卷笔刀
                    case "16": return new GiftMotion(Pose.Shy, Drift.Float, Accent.Sleep, 35, 28); // 趴趴小助理
                    case "17": return new GiftMotion(Pose.Blossom, Drift.Wobble, Accent.Petal, 72, 27); // 春日胶带
                    case "18": return new GiftMotion(Pose.Peace, Drift.Sway, Accent.Music, 65, 38); // 小小传声筒
                    case "19": return new GiftMotion(Pose.Shy, Drift.Peek, Accent.Hearts, 35, 53); // 爱心便当
                    case "20": return new GiftMotion(Pose.Butterfly, Drift.Hop, Accent.Leaf, 72, 28); // 多做的三明治
                    case "21": return new GiftMotion(Pose.Blossom, Drift.Hop, Accent.Paw, 37, 40); // 出逃的饭团
                    case "22": return new GiftMotion(Pose.Peace, Drift.Sway, Accent.Drops, 55, 28); // 西瓜最甜的一口
                    case "23": return new GiftMotion(Pose.Shy, Drift.Wobble, Accent.Snow, 55, 30); // 草莓双子冰棒
                    case "24": return new GiftMotion(Pose.Butterfly, Drift.Bob, Accent.Bubbles, 34, 23); // 小鸭柠檬茶
                    case "25": return new GiftMotion(Pose.Blossom, Drift.Sway, Accent.Wind, 51, 41); // 口袋里的风车
                    case "26": return new GiftMotion(Pose.Shy, Drift.Float, Accent.Daisy, 62, 18); // 三叶草花冠
                    case "27": return new GiftMotion(Pose.Butterfly, Drift.Sway, Accent.Petal, 78, 29); // 藏花的野餐篮
                    case "28": return new GiftMotion(Pose.Shy, Drift.Sway, Accent.Rain, 47, 12); // 两个人的晴雨伞
                    case "29": return new GiftMotion(Pose.Blossom, Drift.Hop, Accent.Splash, 59, 80); // 踩水小黄靴
                    case "30": return new GiftMotion(Pose.Butterfly, Drift.Peek, Accent.Drops, 45, 30); // 雨后信使
                    case "31": return new GiftMotion(Pose.Blossom, Drift.Bob, Accent.Popcorn, 46, 24); // 末排爆米花
                    case "32": return new GiftMotion(Pose.Shy, Drift.Sway, Accent.Music, 36, 32); // 听一首老歌
                    case "33": return new GiftMotion(Pose.Peace, Drift.Tick, Accent.Flash, 76, 14); // 把你拍进黄昏
                    case "34": return new GiftMotion(Pose.Butterfly, Drift.Hop, Accent.Splash, 53, 48); // 捞一尾月光
                    case "35": return new GiftMotion(Pose.Blossom, Drift.Float, Accent.Firework, 30, 27); // 分你一朵烟花
                    case "36": return new GiftMotion(Pose.Peace, Drift.Bob, Accent.Orbit, 50, 44); // 再坐一圈吧
                    case "37": return new GiftMotion(Pose.Shy, Drift.Beat, Accent.Steam, 48, 16); // 小熊热水袋
                    case "38": return new GiftMotion(Pose.Blossom, Drift.Sway, Accent.Hearts, 47, 51); // 牵手手套
                    case "39": return new GiftMotion(Pose.Peace, Drift.Hop, Accent.Sleep, 56, 30); // 兔兔棉拖
                    case "40": return new GiftMotion(Pose.Butterfly, Drift.Float, Accent.Stars, 50, 45); // 一碗小星星
                    case "41": return new GiftMotion(Pose.Shy, Drift.Wobble, Accent.Honey, 52, 14); // 半夜的布丁
                    case "42": return new GiftMotion(Pose.Butterfly, Drift.Peek, Accent.Steam, 13, 30); // 会打哈欠的茶壶
                    case "43": return new GiftMotion(Pose.Shy, Drift.Bob, Accent.Sleep, 41, 36); // 陪你读到这页
                    case "44": return new GiftMotion(Pose.Butterfly, Drift.Float, Accent.Lamp, 49, 55); // 床头的小蘑菇
                    case "45": return new GiftMotion(Pose.Shy, Drift.Beat, Accent.Paw, 58, 39); // 替我抱抱你
                    case "46": return new GiftMotion(Pose.Blossom, Drift.Float, Accent.Hearts, 50, 48); // 同一根红线
                    case "47": return new GiftMotion(Pose.Butterfly, Drift.Float, Accent.Leaf, 62, 15); // 四叶草口袋
                    case "48": return new GiftMotion(Pose.Peace, Drift.Beat, Accent.Flash, 52, 54); // 两半拼起来
                    case "49": return new GiftMotion(Pose.Peace, Drift.Tick, Accent.Music, 42, 49); // 给你的那首歌
                    case "50": return new GiftMotion(Pose.Butterfly, Drift.Tick, Accent.Music, 19, 37); // 心跳发条鸟
                    case "51": return new GiftMotion(Pose.Blossom, Drift.Peek, Accent.Petal, 61, 19); // 不会谢的花
                    case "52": return new GiftMotion(Pose.Shy, Drift.Hop, Accent.Letter, 28, 40); // 小小邮局
                    case "53": return new GiftMotion(Pose.Peace, Drift.Sway, Accent.Stars, 62, 64); // 两把回家钥匙
                    case "54": return new GiftMotion(Pose.Shy, Drift.Peek, Accent.Letter, 48, 51); // 舍不得丢的铁盒
                    case "55": return new GiftMotion(Pose.Butterfly, Drift.Bob, Accent.Sunset, 47, 59); // 晚霞瓶
                    case "56": return new GiftMotion(Pose.Shy, Drift.Float, Accent.Firefly, 48, 49); // 萤火小夜灯
                    case "57": return new GiftMotion(Pose.Shy, Drift.Bob, Accent.Sleep, 32, 42); // 盖好被子的月亮
                    case "58": return new GiftMotion(Pose.Peace, Drift.Sway, Accent.Orbit, 46, 38); // 行星八音盒
                    case "59": return new GiftMotion(Pose.Blossom, Drift.Tick, Accent.Rainbow, 42, 41); // 彩虹裁缝
                    case "60": return new GiftMotion(Pose.Butterfly, Drift.Bob, Accent.Drizzle, 48, 42); // 下雨的茶杯
                    case "61": return new GiftMotion(Pose.Shy, Drift.Fly, Accent.Letter, 67, 54); // 云朵邮差
                    case "62": return new GiftMotion(Pose.Butterfly, Drift.Sway, Accent.Wind, 48, 56); // 顺风玻璃铃
                    case "63": return new GiftMotion(Pose.Blossom, Drift.Bob, Accent.Fountain, 34, 28); // 鲸鱼的梦
                    case "64": return new GiftMotion(Pose.Shy, Drift.Beat, Accent.Lamp, 51, 56); // 深海的月光
                    case "65": return new GiftMotion(Pose.Butterfly, Drift.Float, Accent.Bubbles, 51, 20); // 泡泡水母
                    case "66": return new GiftMotion(Pose.Peace, Drift.Tick, Accent.Compass, 54, 56); // 会找你的罗盘
                    case "67": return new GiftMotion(Pose.Blossom, Drift.Peek, Accent.Trail, 49, 22); // 流星荷包
                    case "68": return new GiftMotion(Pose.Butterfly, Drift.Float, Accent.Sand, 51, 52); // 借来的一分钟
                    case "69": return new GiftMotion(Pose.Peace, Drift.Sway, Accent.Rainbow, 56, 28); // 星星糖葫芦
                    case "70": return new GiftMotion(Pose.Shy, Drift.Fly, Accent.Cloud, 31, 21); // 夜班小列车
                    case "71": return new GiftMotion(Pose.Blossom, Drift.Hop, Accent.Petal, 73, 68); // 靠窗的两张车票
                    case "72": return new GiftMotion(Pose.Butterfly, Drift.Sway, Accent.Daisy, 46, 51); // 夹住春天的书签
                    case "73": return new GiftMotion(Pose.Peace, Drift.Bob, Accent.Splash, 35, 80); // 写给夏天的帆船
                    case "74": return new GiftMotion(Pose.Shy, Drift.Float, Accent.Music, 56, 57); // 听海的贝壳
                    case "75": return new GiftMotion(Pose.Butterfly, Drift.Float, Accent.Maple, 70, 66); // 没拍到我们的合照
                    case "76": return new GiftMotion(Pose.Shy, Drift.Hop, Accent.Steam, 54, 23); // 两人份烤栗子
                    case "77": return new GiftMotion(Pose.Blossom, Drift.Sway, Accent.Snow, 36, 38); // 半截红围巾
                    case "78": return new GiftMotion(Pose.Shy, Drift.Float, Accent.Globe, 50, 48); // 初雪那晚的小屋
                    case "79": return new GiftMotion(Pose.Butterfly, Drift.Peek, Accent.Album, 66, 51); // 下次也坐靠窗吧
                    default: throw new ArgumentException("Unmapped gift: "+art);
                }
            }

            internal void Move(double t, ref Point p, ref double angle, ref double scale)
            {
                double a=Math.Max(0,t-.4);
                double phase=a%1.76;
                switch (_drift)
                {
                    case Drift.Beat:
                        scale*=1+.066*Pulse(phase,0,.18,.43)+.04*Pulse(phase,.44,.60,.86);
                        break;
                    case Drift.Hop:
                        p.Y-=10*Pulse(phase,.06,.30,.56)+4*Pulse(phase,.56,.70,.84);
                        break;
                    case Drift.Bob:
                        angle+=4*Math.Sin(a*3.1);
                        p.X+=3*Math.Sin(a*2.6);
                        break;
                    case Drift.Sway: angle+=7*Math.Sin(a*3.7); break;
                    case Drift.Peek:
                        angle+=6*Pulse(phase,0,.27,.60)-4*Pulse(phase,.62,.87,1.32);
                        p.Y-=5*Pulse(phase,0,.4,1.42);
                        break;
                    case Drift.Float: p.Y-=5*(1-Math.Cos(a*2.6)); break;
                    case Drift.Tick: angle+=4*Math.Sin(10*a)*Pulse(phase,0,.13,.99); break;
                    case Drift.Fly:
                        p.X-=9*Math.Sin(a*2.1);
                        p.Y-=23*Rise(a,0,1.4)+4*Math.Sin(3*a);
                        angle+=5*Math.Sin(a*3);
                        break;
                    case Drift.Wobble:
                        scale*=1+.045*Math.Sin(10*a)*Pulse(phase,0,.18,1.32);
                        angle+=4*Math.Sin(6*a);
                        break;
                }
            }

            private static readonly Drawing Leaf=FX.Sticker("M-9 10Q-16-11 12-12Q14 12-9 10M-11 12L4-4","ABD974","52924E");
            private static readonly Drawing Maple=FX.Sticker("M0-15L5-5L12-9L10 0L16 2L5 9L6 13L0 10L-6 13L-5 9L-16 2L-10 0L-12-9L-5-5ZM0 10L0 16","FF9964","BC5539");
            private static readonly Drawing Drop=FX.Sticker("M0-14Q16 7 0 11Q-16 7 0-14Z","93DDF9","528CB4");
            private static readonly Drawing Puff=FX.Sticker("M-10 7C-19 6-18-5-10-6Q-4-21 6-9C20-12 22 8 11 7Z","FFF8EA","E4B895");
            private static readonly Drawing Zed=FX.Sticker("M-10-12H10V-7L-3 6H10V12H-10V6L3-7H-10Z","AAA8EB","6B6EAB");
            private static readonly Drawing Mail=FX.Sticker("M-15-10H15V10H-15ZM-15-10L0 2L15-10","FFE3D3","DB7770");
            private static readonly Drawing Flake=FX.Sticker("M0-14V14M-12-7L12 7M-12 7L12-7","FFFFFF","83C6EF",3.2);
            private static readonly Drawing Seed=FX.Sticker("M-10 8C-21 1-15-9-8-7C-5-19 9-15 8-8C19-10 19 4 11 6Q4 16-2 8Z","FFDE86","E59942");
            private static readonly Drawing Print=FX.Sticker("M-9 5Q0-11 9 5C15 16 8 13 0 12C-9 14-15 14-9 5ZM-13-3a3 4 0 1 0 6 0a3 4 0 1 0-6 0M-3-9a3 4 0 1 0 6 0a3 4 0 1 0-6 0M7-3a3 4 0 1 0 6 0a3 4 0 1 0-6 0","FFBDA5","D27855");
            private static readonly Drawing Daisy=FX.Art(dc=>{
                var border=FX.Stroke(FX.ColorBrush("EAA175"),1.6);
                for(int i=0;i<5;i++)
                    dc.DrawEllipse(Brushes.White,border,new Point(8*Math.Sin(i*1.2566),8*Math.Cos(i*1.2566)),6,6);
                dc.DrawEllipse(Brushes.Gold,border,new Point(),5,5);
            });
            private static readonly Drawing Wind=FX.Art(dc=>{
                var curl=Geometry.Parse("M-17 1H5C19 1 12-15 5-8M-10 7H3Q10 7 6 12");
                dc.DrawGeometry(null,FX.Stroke(Brushes.White,7),curl);
                dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("6BBEBF"),2.6),curl);
            });
            private static readonly Drawing[] ColorStars={FX.Heart,FX.Gold,Leaf,FX.Blue,Zed};
            internal bool Falling
            {
                get { return Effect==Accent.Petal || Effect==Accent.Maple || Effect==Accent.Snow ||
                    Effect==Accent.Leaf || Effect==Accent.Rain || Effect==Accent.Drizzle; }
            }

            internal Drawing Mark(int i)
            {
                switch (Effect)
                {
                    case Accent.Hearts: case Accent.Album: return i%2==0 ? FX.Heart : FX.Gold;
                    case Accent.Leaf: return Leaf;
                    case Accent.Daisy: return Daisy;
                    case Accent.Petal: return Petal;
                    case Accent.Maple: return Maple;
                    case Accent.Paw: return Print;
                    case Accent.Music: return i%2==0 ? Note : MintNote;
                    case Accent.Bubbles: case Accent.Splash: case Accent.Fountain: return i%2==0 ? Bubble : FX.Blue;
                    case Accent.Drops: case Accent.Rain: case Accent.Drizzle: return Drop;
                    case Accent.Cloud: return Puff;
                    case Accent.Letter: return i%2==0 ? Mail : FX.Heart;
                    case Accent.Sleep: return i%2==0 ? Zed : FX.Gold;
                    case Accent.Snow: return Flake;
                    case Accent.Wind: return Wind;
                    case Accent.Popcorn: return Seed;
                    case Accent.Rainbow: return ColorStars[i%ColorStars.Length];
                    case Accent.Orbit: case Accent.Trail: case Accent.Globe: return i%2==0 ? FX.Blue : FX.Gold;
                    default: return i%2==0 ? FX.Gold : FX.Shine;
                }
            }

            // A complete cycle fits inside even the four-second rewards. Use
            // elapsed time for both the live desktop and journal replays.
            internal void Detail(DrawingContext dc, double t)
            {
                double a=t-.39;
                if (a<=0) return;
                dc.PushTransform(new MatrixTransform(.64,0,0,.64,-32+_x*.64,-32+_y*.64));
                double wave=.5-.5*Math.Cos(a*4.2);
                double phase=a%1.66;
                double flash=Pulse(phase,.08,.34,.86);
                int side=Pose==Pose.Peace?1:-1;
                switch(Effect)
                {
                    case Accent.Sunset:
                        FX.Put(dc,FX.Glow,0,1,31,0,.48*wave);
                        for(int i=0;i<3;i++)
                            FX.Put(dc,FX.Shine,12*Math.Sin(a*3+i*2),10+i*5,.41+.18*Math.Sin(a*6+i),0,.87);
                        break;
                    case Accent.Lamp:
                        FX.Put(dc,FX.Glow,0,0,32+7*wave,0,.35+.5*wave);
                        FX.Put(dc,FX.Shine,8,-6,.82*flash);
                        break;
                    case Accent.Firefly:
                        for(int i=0;i<3;i++)
                        {
                            double x=Math.Sin(3*a+i*2.1)*18, y=Math.Cos(4*a+i*2.1)*12;
                            FX.Put(dc,FX.Glow,x,y,12+6*wave);
                            dc.DrawEllipse(Brushes.LemonChiffon,null,new Point(x,y),3,3);
                        }
                        break;
                    case Accent.Globe:
                        FX.Put(dc,FX.Glow,1,1,19,0,.3+.55*wave);
                        for(int i=0;i<14;i++)
                        {
                            double p=(a*.51+i*.382)%1;
                            double x=(i%5-2)*11+3*Math.Sin(a*3+i);
                            double r=(i%3==0?2.1:1.4)*Math.Sin(Math.PI*p);
                            dc.DrawEllipse(Brushes.White,null,new Point(x,-31+47*p),r,r);
                        }
                        break;
                    case Accent.Album:
                        FX.Put(dc,FX.Glow,0,0,26,0,.62*wave);
                        FX.Put(dc,FX.Shine,10,-8,flash);
                        for(int i=0;i<3;i++)
                        {
                            double p=(a*.58+i/3.0)%1;
                            FX.Put(dc,Petal,-27+15*Math.Cos(p*4+i),-65*p,.54*Math.Sin(Math.PI*p),5*p+i);
                        }
                        break;
                    case Accent.Firework:
                        for(int k=0;k<2;k++)
                        {
                            double p=((a+.83*k)%1.66)/1.66;
                            double r=12+36*p;
                            FX.Put(dc,FX.Glow,40*k,7*k,28,0,.85*(1-p));
                            for(int i=0;i<7;i++)
                            {
                                double f=i*Math.PI*2/7;
                                FX.Put(dc,k==0?FX.Gold:FX.Heart,40*k+r*Math.Cos(f),7*k+r*Math.Sin(f),
                                    .43*Math.Sin(p*Math.PI),f);
                            }
                        }
                        break;
                    case Accent.Orbit: case Accent.Compass:
                        double spin=a*3.2;
                        FX.Put(dc,FX.Glow,0,0,23,0,.32*wave);
                        for(int i=0;i<2;i++)
                        {
                            double f=spin+i*Math.PI;
                            FX.Put(dc,i==0?FX.Gold:FX.Shine,31*Math.Cos(f),
                                (Effect==Accent.Compass?29:16)*Math.Sin(f)-7*Math.Cos(f),.54+.15*Math.Cos(f));
                        }
                        break;
                    case Accent.Sand:
                        for(int i=0;i<4;i++)
                        {
                            double p=(a*1.36+i*.25)%1;
                            FX.Put(dc,FX.Gold,p*7*Math.Sin(i*4),-3+27*p,.36*Math.Sin(Math.PI*p));
                        }
                        FX.Put(dc,FX.Shine,15,-26,.73*flash);
                        break;
                    case Accent.Drizzle: case Accent.Rain:
                        for(int i=0;i<3;i++)
                        {
                            double p=(a*1.4+i*.4)%1;
                            double y=Effect==Accent.Rain ? -38+39*p : -5+20*p;
                            FX.Put(dc,Drop,(i-1)*18-3*p,y,.44*Math.Sin(p*Math.PI));
                        }
                        break;
                    case Accent.Rainbow:
                        for(int i=0;i<5;i++)
                        {
                            double f=(i-2)*.55;
                            FX.Put(dc,ColorStars[i],42*Math.Sin(f),-36*Math.Cos(f)-wave*6,
                                .45+.23*Math.Sin(a*5-i),f/3);
                        }
                        break;
                    case Accent.Flash: case Accent.Honey: case Accent.Stars:
                        FX.Put(dc,FX.Glow,0,0,Effect==Accent.Flash ? 47 : 22,0,flash*.89);
                        FX.Put(dc,FX.Shine,0,0,flash*(Effect==Accent.Flash?1.65:.92),.36*a);
                        FX.Put(dc,FX.Gold,side*25,-17,.62*Pulse(phase,.48,.73,1.16));
                        break;
                    default:
                        for(int i=0;i<3;i++)
                        {
                            double p=(a-i*.38)/1.52;
                            if (p<=0) continue;
                            p-=Math.Floor(p);
                            double k=Math.Sin(p*Math.PI);
                            double x=(i-1)*14+6*Math.Sin(5*p+i)+side*p*8, y=-6-56*p;
                            double size=.54, tilt=.2*Math.Sin(i+6*p);
                            Drawing mark=Mark(i);
                            switch(Effect)
                            {
                                case Accent.Steam: mark=Steam; size=.66; break;
                                case Accent.Wind: x=side*40*p; y=-22-24*p; size=.67; break;
                                case Accent.Sleep: mark=Zed; x=side*p*26; size=.32+.46*p; break;
                                case Accent.Trail: x=side*(13+30*p); y=28*p; break;
                                case Accent.Splash: case Accent.Popcorn: case Accent.Fountain:
                                    x=(i-1)*(10+34*p); y=-52*k+9*p;
                                    if(Effect==Accent.Splash) mark=Drop;
                                    break;
                                case Accent.Cloud: x=side*p*39; size=.72; break;
                                case Accent.Leaf: case Accent.Maple: case Accent.Petal: case Accent.Snow:
                                    x+=side*23; y=62*p-48; tilt=3.4*p; break;
                            }
                            FX.Put(dc,mark,x,y,size*k,tilt,k);
                        }
                        break;
                }
                dc.Pop();
            }
        }
    }
}
