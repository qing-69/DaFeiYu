using System;
using System.Windows;
using System.Windows.Media;

namespace Nami {
    // Local origin is the lip opening, inside the head's transform. Each
    // layer follows the same centreline with a different tongue length.
    internal static class DragonFire {
        static Brush Gradient(string root,string tip,bool radial=false) {
            var a=Art.Ink(root).Color;var b=Art.Ink(tip).Color;
            Brush brush=radial?(Brush)new RadialGradientBrush(a,b):new LinearGradientBrush(a,b,0);
            brush.Freeze();return brush;
        }
        static readonly Brush flare=Gradient("#A0FFAF46","#00FF8019",true),
            halo=Gradient("#83FF8827","#00FF681D",true),
            shell=Gradient("#FFB229","#FF5234"),amber=Gradient("#FFF48A","#FFAB13"),
            core=Gradient("#FFFFF2","#FFF574"),spark=Art.Ink("#FFB12F");
        static readonly Pen rim=Art.Line(Art.Ink("#F25126"),2.4);
        static readonly Geometry ember=Art.Shape("M-11,0 Q-1,-1 2,-5 C12,-7 12,5 3,5 Q-2,4 -11,0Z"),
            star=Art.Shape("M-6,0 Q-1,-1 0,-9 Q1,-1 6,0 Q1,1 0,9 Q-1,1 -6,0Z");

        struct Jet {
            public double Time,Length,Width;
            Point P(double x,double y) {
                double along=x*Length;
                // The jet clears the cheek and curls upward as it cools.
                double centre=along*(.44-.00105*along);
                double ripple=Motion.Wave(Time-along/585,.39)+.38*Motion.Wave(Time-along/448,.23);
                double curl=Motion.Wave(Time-.0013*x+.002*y,.30);
                return new Point(along*(1+.038*curl),centre+y*Width+.039*along*ripple);
            }
            public StreamGeometry Shape() {
                var g=new StreamGeometry();
                using(var s=g.Open()) {
                    s.BeginFigure(P(-2,-4),true,true);
                    s.BezierTo(P(53,-9),P(64,-4),P(111,-31),true,false);
                    s.QuadraticBezierTo(P(107,-24),P(103,-18),true,false);
                    s.BezierTo(P(151,-22),P(153,-63),P(219,-65),true,false);
                    s.QuadraticBezierTo(P(203,-59),P(199,-47),true,false);
                    s.BezierTo(P(244,-47),P(260,-80),P(305,-70),true,false);
                    s.QuadraticBezierTo(P(278,-64),P(264,-25),true,false);
                    s.BezierTo(P(300,-3),P(310,-40),P(351,-29),true,false);
                    s.BezierTo(P(313,-17),P(326,38),P(264,40),true,false);
                    s.QuadraticBezierTo(P(284,55),P(301,53),true,false);
                    s.BezierTo(P(253,77),P(223,41),P(203,48),true,false);
                    s.QuadraticBezierTo(P(185,54),P(204,66),true,false);
                    s.BezierTo(P(158,65),P(151,31),P(103,29),true,false);
                    s.QuadraticBezierTo(P(120,28),P(125,19),true,false);
                    s.BezierTo(P(78,22),P(31,6),P(-2,4),true,false);
                }
                g.Freeze();return g;
            }
        }
        public static void Draw(DrawingContext d,double t,double fire) {
            double wave=Motion.Wave(t,.34),flicker=Motion.Wave(t-.12,.21);
            double progress=Motion.Fade(t,.46,.78),release=Motion.Fade(t,1.70,2.08);
            double reach=progress*(.93+.045*wave+.025*flicker);
            double girth=(.95+.075*flicker)*Math.Sqrt(fire*progress);
            d.PushOpacity(fire);
            d.DrawEllipse(flare,null,new Point(12,5),78,60);
            d.DrawEllipse(halo,null,new Point(190*reach,41*reach),193*reach,117*girth);
            d.Pop();

            // The last puff detaches and rises instead of shrinking back
            // through the mouth. The sparks below keep their own lifetimes.
            d.PushOpacity(Motion.Fade(t,.46,.54)*(1-Motion.Fade(t,1.78,2.03)));
            d.PushTransform(new TranslateTransform(174*release,release*(43-70*release)));
            var jet=new Jet{Time=t,Length=reach*(1-.58*release),Width=girth};
            d.DrawGeometry(shell,rim,jet.Shape());
            jet.Length*=.83+.035*flicker;jet.Width*=.71;
            d.DrawGeometry(amber,null,jet.Shape());
            jet.Length*=.79+.045*wave;jet.Width*=.60;
            d.DrawGeometry(core,null,jet.Shape());
            d.Pop();d.Pop();
            for(int i=0;i<26;i++) {
                double age=(t-.52-i*.049)/(.24+.04*(i%4));
                if(age<=0||age>=1)continue;
                double k=Math.Sin(Math.PI*age),side=(i%3==0?1:-1);
                double x=reach*(88+34*(i%5))+age*(125+8*(i%4));
                double y=42+side*(23+age*(58+16*(i%3)))-54*age*age;
                double size=(.73+.27*(i%3))*k;
                d.PushTransform(new TranslateTransform(x,y));
                d.PushTransform(new RotateTransform(side*27-44*age));
                d.PushTransform(new ScaleTransform(size,size));
                d.DrawGeometry(spark,i%3==1?null:rim,i%3==1?star:ember);
                d.DrawEllipse(Brushes.LightYellow,null,new Point(2,0),2.6,2.1);
                d.Pop();d.Pop();d.Pop();
            }
        }
    }
}
