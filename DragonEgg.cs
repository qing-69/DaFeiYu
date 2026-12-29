using System;
using System.Windows;
using System.Windows.Media;

namespace Nami {
    // A pearl shell, gold lattice and an inset amethyst lit by the dragon.
    static class DragonEgg {
        internal struct Hold { public Point Left,Right; public Matrix Transform; }
        static Brush Radial(string center,string mid,string outer,double x,double y,double radius=.63) {
            var b=new RadialGradientBrush {GradientOrigin=new Point(x,y),RadiusX=radius,RadiusY=radius};
            b.GradientStops.Add(new GradientStop(Art.Ink(center).Color,0));
            b.GradientStops.Add(new GradientStop(Art.Ink(mid).Color,.58));
            b.GradientStops.Add(new GradientStop(Art.Ink(outer).Color,1));
            b.Freeze();return b;
        }
        static readonly Brush shell=Radial("#FFFFFF","#E5E5FF","#9A7BC9",.3,.26),
            shimmer=Radial("#FFFBE8","#FFE2A2","#00FFB960",.5,.5,.49),
            gem=Radial("#FFFFFD","#B897FA","#6D51B4",.3,.19),
            gold=CatProps.Shade("#F4C679","#FFF6D8","#DAA860"),
            skin=CatProps.Shade("#FFF5EE","#FFF4E7","#EDC4C1");
        static readonly Pen rim=Art.Line(Art.Ink("#665078"),2.6),trim=Art.Line(gold,3.7),
            stitch=Art.Line(Art.Ink("#AA79A7C4"),1.55),shine=Art.Line(Brushes.White,4),
            line=Art.Line(Art.Ink("#9B7589"),1.9),fold=Art.Line(Art.Ink("#D4A29C"),1.6);
        static readonly Geometry egg=Art.Shape("M0,-80 C33,-80 67,-16 67,15 C67,54 42,79 0,79 C-42,79 -67,54 -67,15 C-67,-16 -33,-80 0,-80Z"),
            bevel=Art.Shape("M-64,23 Q-37,54 0,40 Q38,55 64,23 Q52,78 0,78 Q-53,78 -64,23Z"),
            scales=Art.Shape("M-48,-36 Q-46,-27 -33,-26 Q-21,-30 -18,-41 Q0,-22 18,-41 Q22,-30 33,-26 Q47,-28 48,-36 M-34,-26 Q-33,-15 -20,-9 Q-5,-11 0,-30 Q5,-11 20,-9 Q33,-15 34,-26 M-39,48 Q-34,63 -20,62 Q-6,60 0,47 Q5,61 20,62 Q34,62 39,48"),
            wing=Art.Shape("M-4,19 Q-29,16 -53,-11 C-49,9 -39,14 -32,18 L-44,16 Q-34,31 -8,30Z"),
            mark=Art.Shape("M0,-21 Q4,8 29,14 Q7,18 0,51 Q-7,19 -29,14 Q-5,9 0,-21Z"),
            jewel=Art.Shape("M0,-7 L12,14 0,37 -12,14Z"),
            star=Art.Shape("M0,-12 Q2,-2 10,0 Q2,2 0,12 Q-2,2 -10,0 Q-2,-2 0,-12Z"),
            arc=Art.Shape("M-41,-37 Q-31,-57 -20,-60 M-49,-23 L-48,-26"),
            fingers=Art.Shape("M-76,18 Q-74,6 -62,3 L-45,0 Q-37,0 -40,6 Q-30,6 -34,13 Q-24,17 -33,23 Q-30,29 -41,33 Q-66,45 -76,28Z"),
            knuckles=Art.Shape("M-40,6 L-49,10 M-34,13 L-44,18 M-33,23 L-41,26");
        public static Hold Target(Rig r) {
            var m=Matrix.Identity;
            double s=.53+.47*r.Bear;
            m.Scale(s,s);m.Rotate(r.HugRoll*1.25);
            m.Translate(253+r.ChestX+1.5*r.HugRoll,552+89*(1-r.Bear)+r.Snuggle+r.BodyY-11*r.EggLight+7*r.Baby);
            return new Hold{Transform=m,Left=m.Transform(new Point(-68,19)),Right=m.Transform(new Point(68,19))};
        }
        static void DrawEgg(DrawingContext d,Rig r) {
            d.PushOpacity(.46*r.EggLight);
            d.DrawEllipse(shimmer,null,new Point(0,0),107,119);d.Pop();
            d.DrawGeometry(shell,rim,egg);
            d.PushOpacity(.38);d.DrawGeometry(gem,null,bevel);d.Pop();
            d.DrawGeometry(null,stitch,scales);
            d.DrawGeometry(null,shine,arc);
            for(int i=0;i<2;i++) {
                if(i==1)d.PushTransform(new ScaleTransform(-1,1));
                d.DrawGeometry(gold,stitch,wing);
                if(i==1)d.Pop();
            }
            d.DrawGeometry(gold,rim,mark);d.DrawGeometry(gem,trim,jewel);
            d.PushOpacity(r.EggLight);
            d.DrawEllipse(shimmer,null,new Point(0,14),40,47);
            d.PushTransform(new TranslateTransform(0,14));d.DrawGeometry(Brushes.White,null,star);d.Pop();
            for(int i=0;i<4;i++) {
                double t=(r.Phase*.57+.25*i)%1;
                double scale=(.62+.46*r.EggLight)*Math.Sin(t*Math.PI);
                d.PushTransform(new TranslateTransform((i%2==0?-1:1)*(59+14*t),-12-69*t));
                d.PushTransform(new ScaleTransform(scale,scale));
                d.DrawGeometry(Brushes.White,trim,star);d.Pop();d.Pop();
            }
            d.Pop();
        }
        public static void Draw(DrawingContext d,Rig r,Hold g,DragonBaby baby) {
            if(r.Bear<.03)return;
            d.PushTransform(new MatrixTransform(g.Transform));
            d.PushOpacity(Motion.Fade(r.Bear,.08,.53));
            // Both props share the same grip. The baby stays in her arms
            // while they lower, including when another gesture interrupts.
            double amount=Motion.Limit(r.Baby/r.Bear,0,1);
            if(amount<.999) {
                d.PushOpacity(1-amount);DrawEgg(d,r);d.Pop();
            }
            if(amount>.001) {
                d.PushOpacity(amount);baby.Draw(d,r.BabyTime);d.Pop();
            }
            d.PushOpacity(Motion.Fade(r.Bear,.4,.65));
            for(int i=0;i<2;i++) {
                if(i==1)d.PushTransform(new ScaleTransform(-1,1));
                d.DrawGeometry(skin,line,fingers);d.DrawGeometry(null,fold,knuckles);
                if(i==1)d.Pop();
            }
            d.Pop();d.Pop();d.Pop();
        }
    }
}
