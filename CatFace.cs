using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    // Coordinates are in the reference front view. Keep the two original
    // irises separate so they can move behind the animated lashes.
    internal sealed class CatFace {
        readonly BitmapSource[] iris = new BitmapSource[2];
        public CatFace(Atlas atlas) {
            for(int i=0;i<2;i++) {
                var crop=new CroppedBitmap(atlas.Cats[0],new Int32Rect(i==0?197:301,414,42,43));
                crop.Freeze();iris[i]=crop;
            }
        }
        static Color C(string value){return (Color)ColorConverter.ConvertFromString(value);}
        static Brush Gradient(string top,string bottom) {
            var b=new LinearGradientBrush(C(top),C(bottom),90);
            b.Freeze();return b;
        }
        static Brush Glow(string tint) {
            Color color=C(tint);color.A=0;
            var b=new RadialGradientBrush(C(tint),color);
            b.Freeze();return b;
        }
        static readonly Brush skin=Gradient("#FFFAF1","#FFF7F1"), white=Gradient("#D7C9D1","#FFFEFC"),
            cheek=Glow("#FFFFCDC3"),flush=Glow("#B2FF737B"),glint=Glow("#998678C9"),
            ink=Gradient("#1B132D","#531B21"),tooth=Art.Ink("#FFFDF4"),
            fringe=Glow("#FF9CA4EB"), hair=Art.Ink("#939BE5"),
            cavity=Gradient("#C3584B","#FFB09C"),roar=Gradient("#6D1C34","#D95461"),
            tongue=Gradient("#FF8F8D","#FFB7AA"),pupil=Art.Ink("#A31A0D27"),
            soft=Art.Ink("#94FFEAE0");
        static readonly Pen brow=Art.Line(Art.Ink("#585D3838"),1.15),
            edge=Art.Line(Art.Ink("#85433968"),1.4),
            firm=Art.Line(Art.Ink("#FF4B2233"),3.9),
            whisker=Art.Line(Art.Ink("#78DD6165"),1.2),
            rim=Art.Line(Art.Ink("#B996484A"),1.25),lip=Art.Line(Art.Ink("#994545"),1.78),
            growl=Art.Line(Art.Ink("#652133"),2.4);
        static readonly Geometry patch=Art.Shape(
            "M176,422 L189,404 192,403 197,405 200,407 203,399 228,399 236,412 242,423 "+
            "L255,443 280,443 295,425 303,413 310,399 335,399 338,406 346,402 359,416 362,421 "+
            "Q359,456 335,469 L348,470 Q337,489 290,492 L250,492 Q205,489 191,470 L203,469 Q181,457 176,422Z");
        static readonly Geometry fringeLines=Art.Shape(
            "M176,422 Q187,410 195,394 Q195,403 200,407 M339,406 Q342,402 341,394 Q349,408 362,421 "+
            "M183,447 Q191,464 203,469 L192,470 M354,449 Q346,463 335,469 L347,470");
        static readonly TranslateTransform[] sockets={new TranslateTransform(218,435),new TranslateTransform(321.5,435)};
        static readonly ScaleTransform mirror=new ScaleTransform(-1,1);
        static double L(double a,double b,double t){return a+(b-a)*t;}
        static Point P(double x,double y){return new Point(x,y);}
        static StreamGeometry Curve(Point p,Point a,Point b,Point q) {
            var g=new StreamGeometry();
            using(var s=g.Open()) {s.BeginFigure(p,false,false);s.BezierTo(a,b,q,true,false);}
            g.Freeze();return g;
        }
        public void Draw(DrawingContext d,Rig r) {
            double hiss=r.Pout,eat=r.Bear,sleep=r.Bed,joy=r.Happy*(1-hiss)*(1-sleep),wow=r.Wow*(1-hiss);
            d.DrawEllipse(hair,null,P(176,426),4,2.9);
            d.DrawEllipse(fringe,null,P(176,426),9,8);
            d.DrawEllipse(hair,null,P(362,425),5.5,3.2);
            d.DrawEllipse(fringe,null,P(362,425),9,8);
            d.DrawGeometry(skin,null,patch);
            d.DrawGeometry(null,edge,fringeLines);
            for(int i=0;i<2;i++) {
                d.PushTransform(sockets[i]);
                if(i==1)d.PushTransform(mirror);
                double close=Math.Max(sleep,i==0?r.LidL:r.LidR);
                Eye(d,i,(i==0?1:-1)*r.GazeX,r.GazeY,close,joy,hiss,wow,r.Blush,eat,sleep);
                if(i==1)d.Pop();
                d.Pop();
            }
            Mouth(d,r.Mouth*(1-sleep),joy,hiss,wow,eat);
        }
        void Eye(DrawingContext d,int i,double x,double y,double close,double joy,double hiss,double wow,double blush,double eat,double sleep) {
            d.DrawEllipse(cheek,null,P(-6,29),29,17);
            if(blush>.01){
                d.PushOpacity(blush);
                d.DrawEllipse(flush,null,P(-7,29),27,17);
                for(int k=-16;k<=1;k+=6)d.DrawLine(whisker,P(k-1.6,32),P(k+1.8,26));
                d.Pop();
            }
            // Make a smiling blink arc up, a sleepy blink arc down. Both
            // eyelids converge on this same curve at the end of the blink.
            double arc=-3-8*joy+13*sleep;
            Point p=P(L(-29-2*hiss,-26,close),L(-6-10*hiss-2*wow,6-4*sleep,close));
            Point q=P(L(22,19,close),L(-11+15*hiss-2*wow,4-2*sleep,close));
            double lift=-2.7*wow+joy*2+y*1.1;
            Point a=P(-22,L(-24+11*hiss+lift,arc,close));
            Point b=P(6,L(-27+19*hiss+lift,arc-2,close));
            if(close<.998) {
                double lower=30-4*joy-7*hiss+2*wow;
                var mask=new StreamGeometry();
                using(var s=mask.Open()) {
                    s.BeginFigure(p,true,true);s.BezierTo(a,b,q,true,false);
                    s.BezierTo(P(L(21,b.X,close),L(lower,b.Y,close)),
                        P(L(-27,a.X,close),L(lower,a.Y,close)),p,true,false);
                }
                mask.Freeze();d.PushClip(mask);
                d.DrawRectangle(white,null,new Rect(-33,-26,60,45));
                d.DrawRectangle(Brushes.White,null,new Rect(-33,18.9,60,9));
                if(i==1)d.PushTransform(mirror);
                double dir=i==0?1:-1;
                double cx=dir*(6.2*x+eat*2.5+hiss*1.5),cy=3.6*y+eat*3.0+1.5*hiss;
                double size=1-.05*wow-.17*hiss;
                d.PushClip(new EllipseGeometry(P(cx,cy),19.8*size,21.4*size));
                d.DrawImage(iris[i],new Rect(cx-21*size,cy-21*size,42*size,43*size));
                if(hiss>.01) {
                    d.PushOpacity(hiss);
                    d.DrawEllipse(pupil,null,P(cx,cy+3),2.7,10.5);
                    d.Pop();
                }
                d.DrawEllipse(Brushes.White,null,P(cx+dir*1.8*size,cy-11*size+5.5*hiss),3.5-hiss,3.8-hiss);
                d.DrawEllipse(soft,null,P(cx+9*size,cy+10*size),1.85,1.75);
                d.Pop();
                if(i==1)d.Pop();
                d.Pop();
            }
            double slope=L(-33-3*wow+3*joy,arc-13-6*sleep,close);
            var arch=Curve(P(-13,slope+1-2*hiss),P(-5,slope-2+3*hiss),
                P(6,slope+1+10*hiss),P(16,slope+6+15*hiss));
            if(sleep<.99 && close>.1) {
                d.PushOpacity(close*(1-sleep));
                d.DrawGeometry(null,brow,arch);
                d.Pop();
            }
            if(hiss>.005){d.PushOpacity(hiss);d.DrawGeometry(null,firm,arch);d.Pop();}
            double weight=8-2*close+hiss;
            var lashes=new StreamGeometry();
            using(var s=lashes.Open()) {
                s.BeginFigure(p,true,true);
                s.BezierTo(a,b,q,true,false);
                s.BezierTo(P(b.X+3,b.Y-weight-3),P(a.X-6,a.Y-weight-5),P(p.X-3,p.Y-5),true,false);
                s.QuadraticBezierTo(P(p.X-9,p.Y-2),P(p.X-13,p.Y-4),true,false);
                s.QuadraticBezierTo(P(p.X-9,p.Y),P(p.X-6,p.Y+1),true,false);
                s.LineTo(P(p.X+4*(1-close),p.Y+13*(1-close)),true,false);
                s.QuadraticBezierTo(P(p.X,p.Y+4*(1-close)),p,true,false);
            }
            lashes.Freeze();d.DrawGeometry(ink,null,lashes);
            double wing=.421875*(p.Y+a.Y)+.140625*b.Y+.015625*q.Y-4;
            var spike=new StreamGeometry();
            using(var s=spike.Open()) {
                s.BeginFigure(P(-23,wing+2),true,true);
                s.QuadraticBezierTo(P(-27,wing-1),P(-30,wing-9),true,false);
                s.QuadraticBezierTo(P(-24,wing-4),P(-16,wing-4),true,false);
            }
            spike.Freeze();d.DrawGeometry(ink,null,spike);
            d.DrawEllipse(glint,null,P(-8,(p.Y+3*a.Y+3*b.Y+q.Y)/8-3.5),7,2);
        }
        static void Mouth(DrawingContext d,double open,double joy,double hiss,double wow,double eat) {
            double h=L(L(open,1,wow),.86+.14*open,hiss);
            double w=L(L(L(12+4*h+joy,9+8*h,eat),10,wow),23,hiss);
            double y=L(470-4*h,471,hiss);
            double peak=L(5-7*h,-15,hiss)-5*wow;
            double lower=peak+29*h+11*hiss+5*wow;
            d.PushTransform(new TranslateTransform(270,y));
            if(h<.07) {
                d.DrawGeometry(null,lip,Curve(P(-w,0),P(-.5*w,peak),P(.5*w,peak),P(w,0)));
            } else {
                var cut=new StreamGeometry();
                using(var s=cut.Open()){
                    s.BeginFigure(P(-w,0),true,true);
                    s.BezierTo(P(-w*.54,peak),P(w*.54,peak),P(w,0),true,false);
                    s.BezierTo(P(w+3*h+8*hiss,lower),P(-w-3*h-8*hiss,lower),P(-w,0),true,false);
                }
                cut.Freeze();d.PushClip(cut);
                d.DrawRectangle(cavity,null,new Rect(-29,-15,58,49));
                if(hiss>.01){d.PushOpacity(hiss);d.DrawRectangle(roar,null,new Rect(-29,-15,58,49));d.Pop();}
                d.DrawEllipse(tongue,null,P(0,lower*.76),w*.91,h*13+hiss);
                d.DrawEllipse(tooth,null,P(0,.75*peak),w*.62,h*2.65*(1-hiss));
                if(hiss>.01){
                    d.PushOpacity(hiss);
                    for(int j=0;j<2;j++) {
                        if(j==1)d.PushTransform(mirror);
                        var toothShape=new StreamGeometry();
                        using(var s=toothShape.Open()) {
                            s.BeginFigure(P(-w+1,-14),true,true);
                            s.QuadraticBezierTo(P(-w+3,1),P(-w+7,6*hiss),true,false);
                            s.QuadraticBezierTo(P(-w+11,1),P(-w+14,-14),true,false);
                        }
                        toothShape.Freeze();d.DrawGeometry(tooth,null,toothShape);
                        if(j==1)d.Pop();
                    }
                    d.Pop();
                }
                d.Pop();d.DrawGeometry(null,rim,cut);
                if(hiss>.01){d.PushOpacity(hiss);d.DrawGeometry(null,growl,cut);d.Pop();}
            }
            d.Pop();
        }
    }
}

