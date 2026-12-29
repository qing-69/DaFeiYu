using System;
using System.Windows;
using System.Windows.Media;

namespace Nami {
    // The hands are drawn by the parent, in the same space as this hatchling.
    internal sealed class DragonBaby {
        // Use the very same woven rosette from the adult's right horn for
        // both pins. The head turns separately from the chest.
        readonly Part knot;
        public DragonBaby(Atlas atlas) {
            knot=new Part(atlas.Dragons[0],"M337,293 Q336,282 348,276 Q351,264 362,264 Q371,264 376,274 Q390,276 391,290 Q392,297 386,302 Q388,318 374,322 L364,321 Q347,327 344,307 Q336,303 337,293Z");
        }
        void Pin(DrawingContext d,double x,double y,double size) {
            d.PushTransform(new TranslateTransform(x,y));
            d.PushTransform(new ScaleTransform(size,size));
            d.DrawEllipse(Shadow,null,new Point(0,3),34,34);
            d.PushTransform(new TranslateTransform(-364,-293));
            knot.Draw(d);
            d.Pop();d.Pop();d.Pop();
        }
        static Brush Bloom(string color) {
            var c=Art.Ink(color).Color;
            var fade=c;fade.A=0;
            var b=new RadialGradientBrush(c,fade);
            b.GradientStops.Add(new GradientStop(c,.32));b.Freeze();return b;
        }
        static readonly Brush Pearl=CatProps.Shade("#FFFFFF","#FFFCFD","#D5C9ED"),
            Face=CatProps.Shade("#EBE4FA","#FFFDFC","#FFF0EA"),
            Silk=CatProps.Shade("#FFFFFF","#F6F6FF","#C5B6DF"),
            Lilac=CatProps.Shade("#AC94CC","#D7C7F2","#FFF6FF"),
            Gold=CatProps.Shade("#FFF7D7","#F4CC7D","#C48B51"),
            Iris=CatProps.Shade("#412957","#9962D0","#F3C4FF"),
            Deep=Art.Ink("#40263F"),Pupil=Art.Ink("#582C79"),
            Gleam=Art.Ink("#FFE3FF"),Pink=Art.Ink("#F7B9C4"),
            Rose=Bloom("#FFFF999D"),Shadow=Bloom("#7A584078");
        static readonly Pen Outline=Art.Line(Art.Ink("#6C567A"),2.9),
            Detail=Art.Line(Art.Ink("#9A83B0"),1.8),
            Trim=Art.Line(Art.Ink("#AC775C"),1.7),
            Lash=Art.Line(Deep,4.2),Lip=Art.Line(Art.Ink("#71394E"),2.8);

        // Shapes on the left are reflected about the centre of the body.
        static readonly Geometry Wing=Art.Shape("M-41,24 C-69,13 -73,-13 -79,-24 Q-112,-6 -112,32 Q-101,17 -89,29 Q-83,17 -74,32 Q-64,25 -51,41Z"),
            Spar=Art.Shape("M-109,23 Q-105,1 -79,-18 Q-90,7 -89,28 M-79,-18 Q-70,10 -75,29"),
            Tail=Art.Shape("M26,37 C64,60 90,57 96,30 Q97,26 100,31 C114,69 66,83 23,66Z"),
            Mark=Art.Shape("M62,56 L73,50 83,55 74,62Z M84,47 L91,41 97,46 90,52Z"),
            Tummy=Art.Shape("M-19,9 C-48,30 -38,71 0,73 C38,71 48,30 19,9Z"),
            Ridges=Art.Shape("M-27,38 Q0,49 27,38 M-26,54 Q0,64 26,54"),
            Collar=Art.Shape("M-38,4 Q0,20 38,4 L35,14 Q0,32 -35,14Z"),
            Arm=Art.Shape("M-38,11 C-49,30 -31,46 -20,40 Q-12,38 -16,32 Q-10,26 -19,21 Q-20,9 -38,11Z"),
            Claws=Art.Shape("M-16,32 L-22,31 M-19,22 L-24,23"),
            Ear=Art.Shape("M-52,-49 Q-63,-60 -84,-54 Q-82,-28 -57,-25Z"),
            InnerEar=Art.Shape("M-57,-41 Q-64,-49 -77,-49 Q-72,-36 -58,-32Z"),
            Horn=Art.Shape("M-34,-65 C-29,-81 -57,-82 -50,-99 Q-68,-94 -68,-76 L-71,-73 Q-68,-58 -54,-53Z"),
            Bands=Art.Shape("M-65,-86 Q-59,-81 -49,-86 M-69,-73 Q-59,-68 -39,-76"),
            Base=Art.Shape("M-59,-55 Q-55,-70 -37,-72 L-34,-65 -55,-50Z"),
            Cheek=Art.Shape("M0,-77 C-38,-77 -62,-63 -65,-34 C-75,4 -29,11 0,11 C29,11 75,4 65,-34 C62,-63 38,-77 0,-77Z"),
            Bangs=Art.Shape("M-57,-42 Q-65,-36 -62,-23 Q-79,-59 -40,-73 Q-6,-89 29,-77 C66,-71 75,-48 64,-27 Q60,-51 36,-54 Q32,-45 15,-41 L22,-54 Q10,-39 -1,-38 L6,-47 Q-18,-38 -35,-54 Q-48,-41 -57,-42Z"),
            Fringe=Art.Shape("M2,-74 Q-10,-56 -1,-38 M-21,-69 Q-26,-59 -17,-49 M8,-75 Q27,-69 32,-55"),
            Sprout=Art.Shape("M-5,-78 Q-8,-98 19,-93 Q4,-90 1,-77Z"),
            Leaves=Art.Shape("M56,-54 Q39,-60 34,-75 Q47,-73 57,-62 Q49,-72 48,-81 Q60,-74 61,-59 L73,-42 Q61,-42 56,-54Z"),
            Smile=Art.Shape("M-10,-10 Q-6,-4 0,-10 Q6,-4 10,-10"),
            Happy=Art.Shape("M-13,2 Q-2,-10 12,1"),
            Brow=Art.Shape("M-18,-8 Q-5,-23 14,-9 Q1,-16 -13,-4Z"),
            Toe=Art.Shape("M-7,-9 Q-10,-6 -7,-4 M0,-13 Q-3,-10 0,-8 M7,-9 Q4,-6 7,-4");

        static void Eye(DrawingContext d,double x,double blink,double gaze) {
            d.PushTransform(new TranslateTransform(x,-27));
            if(blink<.99) {
                d.PushTransform(new ScaleTransform(1,1-blink,0,2));
                d.DrawEllipse(Brushes.White,null,new Point(0,0),16,15);
                d.PushTransform(new TranslateTransform(gaze,-1));
                d.DrawEllipse(Iris,Outline,new Point(0,0),12.8,14);
                d.DrawEllipse(Pupil,null,new Point(0,-2),5.2,9.5);
                d.DrawEllipse(Gleam,null,new Point(1,9),5,2.9);
                d.DrawEllipse(Brushes.White,null,new Point(-4.4,-6),4.7,4.7);
                d.DrawEllipse(Brushes.White,null,new Point(7,2),2.1,2.1);
                d.Pop();d.Pop();
            }
            if(x>0)d.PushTransform(new ScaleTransform(-1,1));
            if(blink>.5) {
                d.PushOpacity(Motion.Fade(blink,.5,.9));
                d.DrawGeometry(null,Lash,Happy);d.Pop();
            }
            if(blink<.94) {
                d.PushOpacity(1-Motion.Fade(blink,.48,.94));
                d.PushTransform(new TranslateTransform(0,blink*14));
                d.DrawGeometry(Deep,Lip,Brow);d.Pop();d.Pop();
            }
            if(x>0)d.Pop();
            d.Pop();
        }
        void Head(DrawingContext d,double t,double blink,double cuddle) {
            double tilt=Motion.Wave(t-.36,3.4);
            d.PushTransform(new TranslateTransform(1.4*tilt,2.6*cuddle-1.4*Motion.Wave(t,2.15)));
            d.PushTransform(new RotateTransform(-3.7*tilt+5*cuddle,0,-21));
            for(int i=0;i<2;i++) {
                if(i==1)d.PushTransform(new ScaleTransform(-1,1));
                d.PushTransform(new RotateTransform(4*Motion.Wave(t-.13*i,.98)+9*cuddle,-56,-39));
                d.DrawGeometry(Pearl,Outline,Ear);d.DrawGeometry(Pink,null,InnerEar);d.Pop();
                d.DrawGeometry(Pearl,Outline,Horn);d.DrawGeometry(null,Detail,Bands);
                d.DrawGeometry(Gold,Trim,Base);
                if(i==1)d.Pop();
            }
            d.DrawGeometry(Face,Outline,Cheek);
            d.DrawGeometry(Silk,Outline,Sprout);
            d.DrawGeometry(Silk,Detail,Bangs);d.DrawGeometry(null,Detail,Fringe);
            d.DrawGeometry(Gold,Trim,Leaves);
            Pin(d,56,-56,.62);
            for(int i=-1;i<=1;i+=2) {
                d.DrawEllipse(Rose,null,new Point(i*44,-12),15,9);
                Eye(d,i*29,blink,1.5*tilt);
            }
            d.DrawGeometry(null,Lip,Smile);
            d.Pop();d.Pop();
        }
        public void Draw(DrawingContext d,double time) {
            double cycle=time%6.6;
            double cuddle=Motion.Gate(cycle,2.48,2.86,3.83,4.27);
            double blink=Math.Max(cuddle,Motion.Blink(cycle-1.18)+Motion.Blink(cycle-5.18));
            double flutter=(1-.86*cuddle)*Motion.Wave(time,.78);
            d.PushTransform(new RotateTransform(7*Motion.Wave(time-.19,1.65),44,56));
            d.DrawGeometry(Pearl,Outline,Tail);d.DrawGeometry(Gold,Trim,Mark);d.Pop();
            for(int i=0;i<2;i++) {
                if(i==1)d.PushTransform(new ScaleTransform(-1,1));
                d.PushTransform(new RotateTransform(10*flutter-7*cuddle,-50,18));
                d.DrawGeometry(Lilac,Outline,Wing);d.DrawGeometry(null,Detail,Spar);d.Pop();
                if(i==1)d.Pop();
            }
            d.DrawEllipse(Silk,Outline,new Point(0,27),58,49);
            d.DrawGeometry(Pearl,Detail,Tummy);d.DrawGeometry(null,Detail,Ridges);
            d.DrawGeometry(Gold,Trim,Collar);
            Pin(d,0,26,.52);
            for(int i=0;i<2;i++) {
                if(i==1)d.PushTransform(new ScaleTransform(-1,1));
                d.PushTransform(new RotateTransform(-9*cuddle+2*flutter,-32,15));
                d.DrawGeometry(Pearl,Outline,Arm);d.DrawGeometry(null,Detail,Claws);d.Pop();
                d.PushTransform(new TranslateTransform(-33,63));
                d.PushTransform(new RotateTransform(-23+6*Motion.Wave(time+.28*i,1.38)));
                d.DrawEllipse(Pearl,Outline,new Point(0,0),17,20);
                d.DrawEllipse(Pink,null,new Point(0,4),8,6);
                d.DrawGeometry(null,Detail,Toe);d.Pop();d.Pop();
                if(i==1)d.Pop();
            }
            d.DrawEllipse(Shadow,null,new Point(0,9),52,11);
            Head(d,time,blink,cuddle);
        }
    }
}
