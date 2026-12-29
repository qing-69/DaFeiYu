using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    internal sealed class DragonFace {
        // The two eyes in the turnaround are at (207,396) and (303,384).
        // Animate in their shared tilted frame, then undo the tilt and mirror
        // for the iris textures so the reflections stay on the painted side.
        static readonly TranslateTransform origin=new TranslateTransform(255,390);
        static readonly RotateTransform tilt=new RotateTransform(-7.125),reverse=new RotateTransform(7.125);
        static readonly TranslateTransform[] sockets={new TranslateTransform(-48.37,0),new TranslateTransform(48.37,0)};
        static readonly ScaleTransform mirror=new ScaleTransform(-1,1);
        readonly BitmapSource[] iris=new BitmapSource[2];
        public DragonFace(Atlas atlas) {
            for(int i=0;i<2;i++) {
                var crop=new CroppedBitmap(atlas.Dragons[0],new Int32Rect(183+i*96,372-i*12,48,48));
                crop.Freeze();iris[i]=crop;
            }
        }

        static Color ColorOf(string hex){return (Color)ColorConverter.ConvertFromString(hex);}
        static Brush Gradient(string top,string bottom) {
            var brush=new LinearGradientBrush(ColorOf(top),ColorOf(bottom),90);
            brush.Freeze();return brush;
        }
        static Brush Bloom(string hex,double core=0) {
            var c=ColorOf(hex);var clear=c;clear.A=0;
            var brush=new RadialGradientBrush(c,clear);
            if(core>0)brush.GradientStops.Add(new GradientStop(c,core));
            brush.Freeze();return brush;
        }
        static readonly Brush skin=Gradient("#FCF5F1","#FDF9F2"),fringe=Bloom("#FCF9FD",.63),
            cheek=Bloom("#FFF7DFD6",.37),flush=Bloom("#CAFF8788"),eyeWhite=Gradient("#CCBCCD","#FFFDFE"),
            liner=Gradient("#352841","#64323B"),sheen=Bloom("#736D6184"),
            violet=Gradient("#453054","#8163A5"),blend=Gradient("#8163A5","#008163A5"),
            pupil=Art.Ink("#A64C2E6E"),glint=Bloom("#FFFFFFFF",.62),glow=Bloom("#A5F9C4FF"),
            lipSkin=Bloom("#FDF8F2",.64),cavity=Gradient("#813D53","#E17E86"),tongue=Gradient("#F48D91","#FFB9A7");
        static readonly Pen edge=Art.Line(Art.Ink("#88847077"),1.35),crease=Art.Line(Art.Ink("#7479585C"),1.3),
            stripe=Art.Line(Art.Ink("#98D35E71"),1.15),lip=Art.Line(Art.Ink("#8F5456"),1.8),
            plump=Art.Line(Art.Ink("#ADBA6868"),1.55);
        // Retain the forehead, bangs, jaw and original painted shading.
        static readonly Geometry skinPatch=Art.Shape(
            "M168,384 Q176,373 182,357 L187,374 191,365 212,363 Q223,382 236,390 L231,411 Q199,420 179,412 Q171,398 168,384Z "+
            "M274,382 Q280,370 282,356 L306,350 Q323,359 335,360 Q337,388 323,403 Q292,407 277,398Z");
        static readonly Geometry hairLine=Art.Shape(
            "M169,385 Q176,373 183,355 Q184,368 186,375 L189,362 M210,361 Q218,380 235,389 M169,383 Q171,399 179,412 "+
            "M274,382 Q280,370 282,353 M307,349 Q323,359 335,360 Q337,388 323,403");
        static readonly Geometry puff=Art.Shape("M-17,14 Q-27,23 -17,31");
        static readonly Geometry irisMask=Art.Shape("M-17,-11 C-11,-26 12,-26 17,-10 Q21,3 13,12 Q7,17 -4,16 Q-13,15 -17,6 Q-20,-2 -17,-11Z");
        static readonly Geometry fang=Art.Shape("M-10,-6 L-5,-6 Q-5,1 -7,4 Q-10,1 -10,-6Z");
        static readonly Brush vacant=Gradient("#E8DFE5","#FFFBF8"),warmth=Bloom("#70FFAD95",.24),
            lipTint=Bloom("#FDE4D9",.48),
            lowerLash=Gradient("#623A46","#AE7A79"),water=Gradient("#DEF9FF","#67CBEC");
        static readonly Pen dewEdge=Art.Line(Art.Ink("#5488A9"),1.3),
            dewLight=Art.Line(Art.Ink("#EEFFFFFF"),1.75),smallLip=Art.Line(Art.Ink("#BA7375"),1.45);
        // Outer corner at left. Mirroring gives the two white ovals the
        // slight inward tilt of the reference, even as the head rocks.
        static readonly Geometry blankEye=Art.Shape("M-27,0 C-27,-8 -4,-12 13,-12 Q25,-12 25,-3 C26,8 8,13 -10,13 Q-26,13 -27,0Z"),
            blankRim=Art.Shape("M-30,-4 C-24,-12 1,-16 14,-15 Q28,-15 28,-4 C29,10 8,15 -10,15 Q-27,15 -30,-4Z"),
            blankLash=Art.Shape("M-36,-7 L-30,-6 -32,-11 -26,-8 Q-9,-16 11,-16 Q24,-17 27,-8 Q21,-12 9,-10 Q-20,-7 -24,0 L-26,6 Q-31,2 -36,-7Z"),
            blankFold=Art.Shape("M-22,-14 Q-10,-20 8,-19"),
            poutLip=Art.Shape("M-9,1 Q-1,-9 8,1"),
            bead=Art.Shape("M1,-1 C-3,-3 -11,-2 -10,3 Q-8,6 -8,11 C-8,18 1,18 1,11 Q-1,4 1,-1Z"),
            reflection=Art.Shape("M-7,2 Q-5,1 -4,1 M-5,9 L-5,11");
        static Point P(double x,double y){return new Point(x,y);}
        static double Mix(double a,double b,double t){return a+(b-a)*t;}
        static StreamGeometry Curve(Point p,Point a,Point b,Point q) {
            var g=new StreamGeometry();
            using(var s=g.Open()) {s.BeginFigure(p,false,false);s.BezierTo(a,b,q,true,false);}
            g.Freeze();return g;
        }
        static StreamGeometry Lens(Point p,Point a,Point b,Point q,Point v,Point u) {
            var g=new StreamGeometry();
            using(var s=g.Open()) {
                s.BeginFigure(p,true,true);
                s.BezierTo(a,b,q,true,false);s.BezierTo(v,u,p,true,false);
            }
            g.Freeze();return g;
        }
        public void Draw(DrawingContext d,Rig r) {
            double pout=r.Pout,joy=r.Happy*(1-pout)*(1-r.Bed),wow=r.Wow*(1-pout);
            d.DrawEllipse(fringe,null,P(166,393),14,12);
            d.DrawEllipse(fringe,null,P(340,371),14,12);
            d.DrawGeometry(skin,null,skinPatch);
            d.DrawEllipse(cheek,null,P(199,420),25,23);
            d.DrawEllipse(cheek,null,P(306,406),25,22);
            d.DrawGeometry(null,edge,hairLine);
            d.PushTransform(origin);d.PushTransform(tilt);
            if(r.Dazed>.001) {
                d.PushOpacity(r.Dazed);
                d.DrawEllipse(warmth,null,P(0,16),84,40);
                d.DrawEllipse(glint,null,P(1,15),2.1,1.6);
                d.Pop();
            }
            for(int i=0;i<2;i++) {
                d.PushTransform(sockets[i]);
                if(i==1)d.PushTransform(mirror);
                if(r.Blush>.01) {
                    d.PushOpacity(r.Blush*(1-.54*r.Dazed));
                    d.DrawEllipse(flush,null,P(-5,23),27+4*pout,17+3*pout);
                    for(int x=-12;x<=0;x+=6)d.DrawLine(stripe,P(x-1,26),P(x+2,21));
                    d.Pop();
                }
                if(pout>.01) {
                    d.PushOpacity(pout);
                    d.DrawGeometry(null,plump,puff);
                    d.Pop();
                }
                double closed=Math.Max(r.Bed,i==0?r.LidL:r.LidR);
                // Keep a solid lash on a closed lid, even through the gulp.
                double blank=r.Dazed*(1-Motion.Fade(closed,.72,.94));
                if(blank<.999) {
                    if(blank>.001)d.PushOpacity(1-blank);
                    Eye(d,i,r,closed,joy,pout,wow);
                    if(blank>.001)d.Pop();
                }
                if(blank>.001) {
                    d.PushOpacity(blank);
                    d.PushTransform(new ScaleTransform(i==0?1:.93,1-.88*closed,0,1));
                    d.DrawGeometry(lowerLash,null,blankRim);
                    d.DrawGeometry(vacant,null,blankEye);
                    d.DrawGeometry(liner,null,blankLash);
                    d.DrawGeometry(null,crease,blankFold);
                    d.Pop();d.Pop();
                }
                if(i==1)d.Pop();
                d.Pop();
            }
            if(r.Dazed<.999) {
                if(r.Dazed>.001)d.PushOpacity(1-r.Dazed);
                Mouth(d,r.Mouth*(1-r.Bed),joy,pout*(1-r.Fire),wow);
                if(r.Dazed>.001)d.Pop();
            }
            if(r.Dazed>.001) {
                d.PushOpacity(r.Dazed);
                d.PushTransform(new TranslateTransform(-2,32));
                d.DrawEllipse(lipTint,null,P(0,4),15,10);
                d.DrawGeometry(null,smallLip,poutLip);
                // Each bead grows from a separate lip corner. Only the base
                // follows the tilted face, the hanging tip tracks gravity.
                Drop(d,-8,r.DripL,r.Roll,r.CurlL);
                Drop(d,8,r.DripR,r.Roll,r.CurlR);
                d.Pop();d.Pop();
            }
            if(r.Fire>0) {
                // Same head, tilt and lip coordinates as the mouth above.
                d.PushTransform(new TranslateTransform(-1,35));
                DragonFire.Draw(d,r.Phase,r.Fire);
                d.Pop();
            }
            d.Pop();d.Pop();
        }
        static void Drop(DrawingContext d,double x,double amount,double roll,double lag) {
            if(amount<.01)return;
            d.PushTransform(new TranslateTransform(x,1));
            d.PushTransform(new RotateTransform(7.125-roll+.50*lag));
            d.PushTransform(new ScaleTransform((x<0?1.1:-1.1)*Math.Sqrt(amount),1.12*amount));
            d.DrawGeometry(water,dewEdge,bead);
            d.DrawGeometry(null,dewLight,reflection);
            d.Pop();d.Pop();d.Pop();
        }
        void Eye(DrawingContext d,int i,Rig r,double closed,double joy,double pout,double wow) {
            double lift=1.5*r.GazeY+1.4*r.Bear+joy-6*wow;
            double arc=8-21*joy+5*r.Bed;
            Point p=P(Mix(-28,-26,closed),Mix(-3-8*pout-3*wow,3+2*joy,closed));
            Point q=P(Mix(21+5*i,19,closed),Mix(-3-2*i+13*pout-2*wow,2+2*joy,closed));
            Point a=P(-19,Mix(-12-3*pout+lift,arc,closed));
            Point b=P(8+i*3,Mix(-16-i*2+17*pout+lift,arc-1,closed));
            if(closed<.999) {
                double bottom=23-4*joy-3*pout+3*wow;
                var mask=Lens(p,a,b,q,P(Mix(q.X+1,b.X,closed),Mix(bottom,b.Y,closed)),
                    P(Mix(-26,a.X,closed),Mix(bottom,a.Y,closed)));
                d.PushClip(mask);
                d.DrawRectangle(eyeWhite,null,new Rect(-30,-18,60,28));
                d.DrawRectangle(Brushes.White,null,new Rect(-30,9.8,60,16));
                double x=(i==0?1:-1)*6.2*r.GazeX+1.5*r.Bear;
                double y=3.9*r.GazeY+2*r.Bear-.9*wow;
                double size=1-.14*wow-.11*pout;
                d.PushTransform(new TranslateTransform(x,y));
                d.PushTransform(new ScaleTransform(size,size));
                d.PushClip(irisMask);
                if(i==1)d.PushTransform(mirror);
                d.PushTransform(reverse);
                d.DrawImage(iris[i],new Rect(-24,-24,48,48));
                d.Pop();
                if(i==1)d.Pop();
                d.DrawRectangle(violet,null,new Rect(-23,-24,46,16));
                d.DrawRectangle(blend,null,new Rect(-23,-8.2,46,4));
                d.DrawEllipse(glow,null,P(1,11),18,11);
                // A narrowing vertical pupil accentuates the dragon's glare.
                if(pout>.01){
                    d.PushOpacity(pout);d.DrawEllipse(pupil,null,P(3,1),2,8);d.Pop();
                }
                d.DrawEllipse(glint,null,P(i==0?3:0,-7+6*pout),4,4.3);
                d.DrawEllipse(glint,null,P(-12,6),1.6,1.4);
                d.Pop();d.Pop();d.Pop();d.Pop();
            }
            double weight=8.4-3.3*closed,spread=1-closed;
            var lashes=new StreamGeometry();
            using(var s=lashes.Open()) {
                s.BeginFigure(p,true,true);s.BezierTo(a,b,q,true,false);
                s.BezierTo(P(b.X+2,b.Y-weight-3),P(a.X-6,a.Y-weight-4),P(p.X-4,p.Y-5),true,false);
                s.QuadraticBezierTo(P(p.X-11,p.Y-5),P(p.X-16,p.Y-3),true,false);
                s.QuadraticBezierTo(P(p.X-10,p.Y-1),P(p.X-7,p.Y+1),true,false);
                s.QuadraticBezierTo(P(p.X-6,p.Y+5*spread),P(p.X+3,p.Y+11*spread),true,false);
                s.QuadraticBezierTo(P(p.X,p.Y+5*spread),p,true,false);
            }
            lashes.Freeze();d.DrawGeometry(liner,null,lashes);
            double wing=.421875*(p.Y+a.Y)+.140625*b.Y+.015625*q.Y-4;
            d.DrawGeometry(liner,null,Lens(P(-19,wing+2),P(-25,wing+1),P(-27,wing-2),P(-29,wing-8),
                P(-24,wing-5),P(-20,wing-3)));
            double mid=(p.Y+3*a.Y+3*b.Y+q.Y)/8;
            d.DrawEllipse(sheen,null,P(-6,mid-.47*weight),11,3);
            double fold=mid-weight-3-5*closed;
            d.DrawGeometry(null,crease,Curve(P(-18,fold+1),P(-9,fold-2),P(5,fold-1+pout*8),P(14,fold+3+pout*9)));
            if(pout>.01){
                d.PushOpacity(pout);
                d.DrawGeometry(liner,null,Lens(P(-20,-36),P(-12,-35),P(5,-28),P(18,-16),P(14,-27),P(-10,-41)));
                d.Pop();
            }
        }
        static void Mouth(DrawingContext d,double open,double joy,double pout,double wow) {
            double h=Mix(Math.Max(0,(open-.34)/.66),1,wow)*(1-pout);
            double strength=Math.Min(1,Math.Max(.48,6*h+5*(joy-.05)+pout*3+wow));
            d.PushOpacity(strength);
            d.PushTransform(new TranslateTransform(-3,36));
            d.DrawEllipse(lipSkin,null,P(0,0),11,7);
            double w=Mix(Mix(4+7*joy+4*h,7,wow),8,pout);
            double y=2*pout-3*h-1.5*joy;
            double top=Mix(-2+8*joy-6*h-4*wow,-7,pout);
            Point l=P(-w,y),r=P(w,y);
            Point a=P(-.57*w,y+top),b=P(.57*w,y+top);
            if(h<.045) {
                d.DrawGeometry(null,lip,Curve(l,a,b,r));
            } else {
                double low=top+24*h;
                var cut=Lens(l,a,b,r,P(w+2*h,y+low),P(-w-2*h,y+low));
                d.PushClip(cut);
                d.DrawRectangle(cavity,null,new Rect(-20,-15,40,34));
                d.DrawEllipse(tongue,null,P(0,y+low*.77),w*.92,h*10);
                if(joy>.45&&h>.4) {
                    d.PushOpacity(Motion.Fade(joy,.45,.85)*Motion.Fade(h,.4,.65));
                    d.DrawGeometry(Brushes.White,null,fang);d.Pop();
                }
                d.Pop();
                d.DrawGeometry(null,lip,cut);
            }
            d.Pop();d.Pop();
        }
    }
}
