using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    // Face coordinates follow the standing front drawing in steps.png.
    // The two eyelid curves close towards one another over the original irises.
    internal sealed class Face {
        readonly BitmapSource[] eye = new BitmapSource[2];
        public Face(Atlas atlas) {
            for(int i=0;i<2;i++) {
                var iris=new CroppedBitmap(atlas.Frames[(int)Cel.Front],new Int32Rect(i==0?207:280,183,30,33));
                iris.Freeze();eye[i]=iris;
            }
        }

        static Color C(string c) {return (Color)ColorConverter.ConvertFromString(c);}
        static Brush Shade(string top,string bottom) {
            var b=new LinearGradientBrush(C(top),C(bottom),90);
            b.Freeze();return b;
        }
        static Brush Glow(string c) {
            Color end=C(c);end.A=0;
            var b=new RadialGradientBrush(C(c),end);b.Freeze();return b;
        }
        static readonly Brush skin=Shade("#FEEBE2","#FFE8DF"), cheek=Glow("#FFFCC0B4"),
            pink=Glow("#95FF807F"), under=Shade("#FDE8DE","#FDEBE2"),
            white=Shade("#C7BED4","#FFFCFD"), liner=Shade("#0C0C20","#291727"),
            fleck=Glow("#AD7195D1"), cavity=Shade("#DA776A","#FFAEA2"),
            tongue=Shade("#FFAC9F","#FFCCBE"), tooth=Art.Ink("#FFF6F0");
        static readonly Pen brow=Art.Line(Art.Ink("#B0CC8F82"),1.18),
            lip=Art.Line(Art.Ink("#B2645C"),1.16),rim=Art.Line(Art.Ink("#A7A35252"),.95),
            strokes=Art.Line(Art.Ink("#73E17272"),.98);
        static readonly Geometry left=Art.Shape("M 191.4,194 Q 195,185 198,178 L 198,183 L 205,169 223,170 Q 226,171 231,178 L 241,188 245,204 237,218 213,218 205,216 Q 194,210 191.4,194 Z");
        static readonly Geometry right=Art.Shape("M 275,184 Q 282,174 289,169 L 306,171 314,176 325.5,184 325,194 Q 324,208 313,216 L 299,219 279,218 274,207 Z");
        static readonly Geometry lower=Art.Shape("M 235,219 Q 258,214 282,219 L 282,235 Q 260,248 236,236Z");
        static readonly ScaleTransform mirror=new ScaleTransform(-1,1);
        static readonly TranslateTransform[] socket={new TranslateTransform(221.9,199),new TranslateTransform(294.95,199)};
        static double Mix(double x,double y,double p) { return x+(y-x)*p; }
        static double Unit(double p) {return Math.Min(1,Math.Max(0,p));}
        static Point P(double x,double y){return new Point(x,y);}
        static StreamGeometry Curve(Point p,Point a,Point b,Point q) {
            var g=new StreamGeometry();
            using(var s=g.Open()){s.BeginFigure(p,false,false);s.BezierTo(a,b,q,true,false);}
            g.Freeze();return g;
        }
        static StreamGeometry Lens(Point p,Point a,Point b,Point q,Point r,Point u) {
            var g=new StreamGeometry();
            using(var s=g.Open()) {
                s.BeginFigure(p,true,true);
                s.BezierTo(a,b,q,true,false);s.BezierTo(r,u,p,true,false);
            }
            g.Freeze();return g;
        }
        public void Draw(DrawingContext d,double lookX,double lookY,double lidL,double lidR,
            double happy,double pout,double surprise,double mouth,double blush) {
            happy=Unit(happy);pout=Unit(pout);surprise=Unit(surprise);
            lookX=Math.Min(1,Math.Max(-1,lookX));lookY=Math.Min(1,Math.Max(-1,lookY));
            d.DrawGeometry(skin,null,left);d.DrawGeometry(skin,null,right);
            d.DrawGeometry(under,null,lower);
            for(int i=0;i<2;i++) {
                d.PushTransform(socket[i]);
                if(i>0)d.PushTransform(mirror);
                DrawEye(d,i,i==0?lookX:-lookX,lookY,Unit(i==0?lidL:lidR),happy,pout,surprise,Unit(blush));
                if(i>0)d.Pop();
                d.Pop();
            }
            DrawMouth(d,Unit(mouth),happy,pout,surprise,lookX);
        }
        void DrawEye(DrawingContext d,int i,double x,double y,double close,double smile,double angry,double wow,double blush) {
            d.DrawEllipse(cheek,null,P(-5,20),23,12);
            if(blush>.005) {
                d.PushOpacity(blush);
                d.DrawEllipse(pink,null,P(-4,19),22,14);
                for(int k=-10;k<=4;k+=4)d.DrawLine(strokes,P(k-1.1,22),P(k+1,18));
                d.Pop();
            }
            // Canthi move less than the middle of either lid. The three independent
            // handles control the smile arc and the down-tilt of a frowning brow.
            double top=-14.1+angry*10+smile*1.9-wow*3.5+y*1.1;
            double outer=Mix(-2.7-6.7*angry-1.4*wow,7-smile,close);
            double inner=Mix(-9.5+7.7*angry-1.5*wow,5-1.5*smile,close);
            double arc=Mix(top,2-4*smile,close);

            var p=P(-22+3*close,outer);
            var q=P(15.1,inner);
            var a=P(-16.5,Mix(top+angry*4-6.7,arc-4+2*smile,close));
            var b=P(4.6,Mix(top-7.2+angry*4,arc-4,close));
            if(close<.995) {
                var u=P(Mix(-22,-16.5,close),Mix(19,arc-4+2*smile,close));
                var v=P(Mix(20,4.6,close),Mix(21-4*smile+wow*2,arc-4,close));
                var shape=Lens(p,a,b,q,v,u);
                d.PushClip(shape);
                d.DrawRectangle(white,null,new Rect(-29,-19,51,31));
                d.DrawRectangle(Brushes.White,null,new Rect(-29,11.9,51,8));
                double ix=x*4.85-.45,iy=y*2.95-.24;
                double pupil=1-.09*wow+.025*smile;
                double w=13.75*pupil,h=15.55*pupil;
                var mask=new EllipseGeometry(P(ix,iy),w,h);
                d.PushClip(mask);
                if(i==1)d.PushTransform(mirror);
                double center=i==0?ix:-ix;
                d.DrawImage(eye[i],new Rect(center-15*pupil,iy-16*pupil,30*pupil,33*pupil));
                d.DrawEllipse(Brushes.White,null,P(center-1.1-.76*x*(i==0?1:-1),iy-9.7-y*.55),2.6,2.64);
                d.DrawEllipse(tooth,null,P(center+6.5,iy+7),1.24,1.24);
                if(i==1)d.Pop();
                d.Pop();d.Pop();
            }
            double browY=Mix(-25.5-1.6*wow+1.8*angry,-9-2*smile,close);
            double innerBrow=7+(i==1?4:0)+4*close;
            d.DrawGeometry(null,brow,Curve(P(-5,browY+.4),P(.3,browY-1.6),P(innerBrow-4,browY+angry*3),P(innerBrow,browY+2+angry*8)));
            double thick=5.3-.55*close;
            var lash=new StreamGeometry();
            using(var s=lash.Open()) {
                s.BeginFigure(p,true,true);
                s.BezierTo(a,b,q,true,false);
                s.BezierTo(P(b.X+5,b.Y-thick-1.9),P(a.X-3.8,a.Y-thick-3.1),P(p.X-4,p.Y-3),true,false);
                s.QuadraticBezierTo(P(p.X-7,p.Y-3.4),P(p.X-8,p.Y-4.3),true,false);
                s.QuadraticBezierTo(P(p.X-7,p.Y-.6),P(p.X-3.6,p.Y),true,false);
                s.QuadraticBezierTo(P(p.X-3.2,p.Y+1.7),P(p.X+.8,p.Y+Mix(8.4,1.1,close)),true,false);
                s.QuadraticBezierTo(P(p.X-.3,p.Y+Mix(3.9,.4,close)),p,true,false);
            }
            lash.Freeze();d.DrawGeometry(liner,null,lash);
            double wingX=-17+1.5*close;
            double wingY=(p.Y*.421875+a.Y*.421875+b.Y*.140625+q.Y*.015625)-3.4;
            d.DrawGeometry(liner,null,Lens(P(wingX-4,wingY+2),P(wingX-6,wingY+.3),P(wingX-6,wingY-1),P(wingX-7,wingY-3.3),P(wingX-4,wingY-2),P(wingX-1,wingY-2)));
            d.DrawEllipse(fleck,null,P(-5.2,(p.Y+3*a.Y+3*b.Y+q.Y)*.125-2.9),5,1.6);
        }
        static void DrawMouth(DrawingContext d,double open,double happy,double pout,double wow,double lx) {
            double joy=happy*(1-pout);
            double width=Mix(Mix(10.2+open*2.85+joy,5.4,pout),9.2,wow);
            double x=259+lx*1.3,y=225.5-2.8*open+wow*3+2*pout;
            double curve=Mix(4.1+happy,1.4,pout)*(1-wow)-pout*3;
            double h=Mix(open*(1-pout),1,wow);
            double above=y+curve-5.9*h-8.9*wow;
            double below=y+curve+19.4*h-4*wow;
            Point l=P(x-width,y),r=P(x+width,y);
            var c1=P(x-width*.52-h*3,above);var c2=P(x+width*.52+h*3,above);
            if(h<.03) {
                d.DrawGeometry(null,lip,Curve(l,c1,c2,r));
            }
            else {
                var cut=Lens(l,c1,c2,r,P(x+width+2*h,below),P(x-width-2*h,below));
                d.PushClip(cut);
                d.DrawRectangle(cavity,null,new Rect(x-width-4,y-12,width*2+8,32));
                d.DrawEllipse(tongue,null,P(x,y+12*h+curve-1),width+1,10*h);
                if(wow<.6)d.DrawEllipse(tooth,null,P(x,above+1.1),8.7,h*2.8);
                d.Pop();
                d.DrawGeometry(null,rim,cut);
            }
            if(pout>.06) {
                d.PushOpacity(pout);
                d.DrawLine(lip,P(l.X-.35,l.Y-2.5),P(l.X+.4,l.Y+1.3));
                d.DrawLine(lip,P(r.X+.35,r.Y-2.5),P(r.X-.4,r.Y+1.3));
                d.Pop();
            }
        }
    }
}

