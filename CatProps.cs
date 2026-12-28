using System;
using System.Windows;
using System.Windows.Media;
namespace Nami {
    // Hands, dried fish and puffs share the same bind space as the face.
    static class CatProps {
        public static Brush Shade(string a,string b,string c){
            var g=new LinearGradientBrush {StartPoint=new Point(.3,0),EndPoint=new Point(.57,1)};
            g.GradientStops.Add(new GradientStop(Art.Ink(a).Color,0));
            g.GradientStops.Add(new GradientStop(Art.Ink(b).Color,.55));
            g.GradientStops.Add(new GradientStop(Art.Ink(c).Color,1));
            g.Freeze();return g;
        }
        static readonly Brush Skin=Shade("#FFFEF7","#FFF1E5","#F4C3C5"),
            Pink=Shade("#F89AAA","#FFC3C6","#FFA0AF"),
            Golden=Shade("#C56C34","#F7A642","#FFF2A3"),
            Toast=Shade("#9C4537","#E98432","#FFDB72"),
            Glaze=Art.Ink("#FFF1A3"),Umber=Art.Ink("#713532"),White=Art.Ink("#FFFDFC");
        static readonly Pen Contour=Art.Line(Art.Ink("#66445B"),2.5),Fold=Art.Line(Art.Ink("#C98580"),1.7),
            Fin=Art.Line(Art.Ink("#AC562E"),2.6),Crust=Art.Line(Umber,3),
            Foam=Art.Line(Art.Ink("#987E9CCE"),2.1),Dash=Art.Line(White,4);
        static readonly Geometry Paw=Art.Shape("M-14,6 Q-30,-6 -27,-25 Q-25,-40 -17,-35 Q-19,-50 -9,-49 Q-4,-48 -3,-40 Q2,-57 10,-49 Q15,-44 12,-35 Q23,-47 28,-37 Q30,-31 22,-21 Q34,-18 26,-7 Q23,-2 16,6 Q3,11 -14,6Z"),
            Lines=Art.Shape("M-17,-35 L-15,-30 M-3,-40 L-3,-35 M12,-35 L11,-32 M22,-21 Q16,-22 14,-15"),
            Grip=Art.Shape("M-14,6 Q-23,-11 -13,-23 Q-2,-34 9,-31 Q20,-37 22,-30 Q24,-26 20,-24 Q29,-25 27,-19 Q26,-15 21,-15 Q28,-13 23,-7 Q18,-2 10,0 Q-1,11 -14,6Z"),
            Dent=Art.Shape("M20,-24 L13,-23 M21,-15 L15,-14"),
            Pad=Art.Shape("M-12,-11 Q-4,-23 1,-20 Q12,-14 10,-8 Q10,-5 1,-7 Q-14,-2 -12,-11Z"),
            Body=Art.Shape("M-70,-2 C-50,-35 -14,-32 40,-8 Q59,-27 76,-23 Q72,-8 62,0 Q73,9 76,23 Q55,26 39,9 C-9,32 -51,33 -70,3Z"),
            Dorsal=Art.Shape("M-32,-22 Q-19,-34 -6,-33 L6,-21 M-21,23 Q-8,35 3,33 L12,20"),
            Scales=Art.Shape("M-31,-19 Q-23,-3 -30,17 M-15,-15 L-22,1 M3,-12 L-5,5 M21,-8 L14,6 M50,-4 L65,-14 M50,5 L64,14"),
            Shine=Art.Shape("M-56,9 Q-41,21 -9,16 Q-42,28 -56,9"),
            Air=Art.Shape("M-30,0 Q-12,-3 -10,-9 C-7,-23 8,-20 11,-12 C26,-17 32,6 17,8 C17,22 -4,21 -8,12 Q-10,6 -30,0Z"),
            Breath=Art.Shape("M-18,-8 L-30,-15 M-20,9 L-34,15 M-23,0 L-42,0");
        public static void Claw(DrawingContext d,Point at,double amount,double pulse,bool right) {
            double k=Motion.Fade(amount,.14,.81);
            if(k<.01)return;
            d.PushTransform(new TranslateTransform(at.X,at.Y));
            d.PushTransform(new RotateTransform(-16+11*pulse+(right?-3:2)));
            d.PushTransform(new ScaleTransform(k*(1+.10*pulse),k*(1+.10*pulse)));
            d.DrawGeometry(Skin,Contour,Paw);
            d.DrawGeometry(null,Fold,Lines);
            d.DrawGeometry(Pink,null,Pad);
            d.DrawEllipse(Pink,null,new Point(-18,-23),3.5,4.7);
            d.DrawEllipse(Pink,null,new Point(-7,-30),3.7,5.6);
            d.DrawEllipse(Pink,null,new Point(5,-31),3.8,5.4);
            d.DrawEllipse(Pink,null,new Point(16,-26),3.6,4.6);
            d.Pop();d.Pop();d.Pop();
        }
        static void Hold(DrawingContext d,Point at,bool right,double amount) {
            double s=Motion.Fade(amount,.30,.61)*.89;
            if(s<.004)return;
            d.PushTransform(new TranslateTransform(at.X,at.Y));
            d.PushTransform(new ScaleTransform(right?-s:s,s));
            d.DrawGeometry(Skin,Contour,Grip);d.DrawGeometry(null,Fold,Dent);
            d.Pop();d.Pop();
        }
        public static void Snack(DrawingContext d,Rig r,Point at,Point left,Point right) {
            double k=Motion.Fade(r.Bear,.60,.91)*(1-.31*r.Snack);
            d.PushTransform(new TranslateTransform(at.X,at.Y));
            d.PushTransform(new RotateTransform(r.HugRoll+3*Motion.Wave(r.Phase,1.36)));
            d.PushTransform(new ScaleTransform(k,k));
            d.DrawGeometry(Toast,Crust,Dorsal);
            d.DrawGeometry(Golden,Crust,Body);
            d.DrawGeometry(null,Fin,Scales);
            d.DrawGeometry(Glaze,null,Shine);
            d.DrawEllipse(White,null,new Point(-46,-6),8,8);
            d.DrawEllipse(Umber,null,new Point(-46,-6),5.8,5.8);
            d.DrawEllipse(White,null,new Point(-47,-8),1.7,1.7);
            d.Pop();d.Pop();d.Pop();
            Hold(d,left,false,r.Bear);Hold(d,right,true,r.Bear);
            // Toasted crumbs spring away from the top edge of the snack.
            double bite=(r.Phase-1.19)/1.36;
            double t=(bite-Math.Floor(bite))*2.25;
            if(t<1&&bite>=0&&r.Bear>.86) {
                d.PushOpacity((1-t)*r.Bear);
                for(int j=0;j<6;j++){
                    double x=(j%2==0?-1:1)*(10+t*(47+j*6));
                    double y=-18-52*t*(1-t)+t*t*(14+11*j);
                    d.DrawEllipse(j%2==0?Glaze:Golden,Fin,new Point(at.X+x,at.Y+y),2.8,2.3);
                }
                d.Pop();
            }
        }
        public static void Hiss(DrawingContext d,Rig r) {
            for(int i=0;i<2;i++) {
                double t=(r.Phase-(i==0?.36:1.06))/.63;
                if(t<=0||t>=1)continue;
                double k=Math.Sin(t*Math.PI);
                for(int j=0;j<2;j++) {
                    int sign=j==0?1:-1;
                    d.PushTransform(new TranslateTransform(270+sign*(30+98*t),481+81*t+12*Math.Sin(4*t)));
                    d.PushTransform(new ScaleTransform(sign*(.63+.78*t),.72+.76*t));
                    d.PushTransform(new RotateTransform(33));
                    d.PushOpacity(.96*Math.Min(1,k*1.8));
                    d.DrawGeometry(White,Foam,Air);
                    d.DrawGeometry(null,Dash,Breath);
                    d.Pop();d.Pop();d.Pop();d.Pop();
                }
            }
        }
    }
}
