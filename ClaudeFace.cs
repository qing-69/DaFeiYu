using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    internal sealed class ClaudeFace {
        // Work along the line joining the eyes. The head already leans a
        // little in the drawing, independently of the puppet's head roll.
        static readonly TranslateTransform origin=new TranslateTransform(240.5,400);
        static readonly RotateTransform tilt=new RotateTransform(-8.2), untilt=new RotateTransform(8.2);
        static readonly ScaleTransform mirror=new ScaleTransform(-1,1);
        static readonly TranslateTransform[] sockets={new TranslateTransform(-56,0),new TranslateTransform(56,0)};
        readonly BitmapSource[] irises=new BitmapSource[2];
        public ClaudeFace(Atlas atlas) {
            for(int i=0;i<2;i++) {
                var crop=new CroppedBitmap(atlas.Claudes[0],new Int32Rect(i==0?155:266,i==0?378:362,60,60));
                crop.Freeze();irises[i]=crop;
            }
        }

        static Color C(string value){return (Color)ColorConverter.ConvertFromString(value);}
        static Brush Shade(string top,string bottom) {
            var b=new LinearGradientBrush(C(top),C(bottom),90);b.Freeze();return b;
        }
        static Brush Glow(string color,double core=0) {
            var end=C(color);end.A=0;
            var b=new RadialGradientBrush(C(color),end);
            if(core>0)b.GradientStops.Add(new GradientStop(C(color),core));
            b.Freeze();return b;
        }
        static readonly Brush skin=Shade("#FDF0E5","#FCF2E8"),cheek=Glow("#FFF5D2BA"),
            flush=Glow("#C4FF8070"), fringe=Glow("#CF7954",.59),
            sclera=Shade("#C8ADA4","#FEFCF2"),liner=Shade("#211912","#67301D"),
            lashTip=Art.Ink("#281B14"),amber=Shade("#4E2318","#83483E"),
            blend=Shade("#83483E","#0083483E"),glint=Glow("#FFFFFCF5",.56),
            shine=Glow("#6449352B"), lipSkin=Art.Ink("#FCF2E8"),
            inside=Shade("#82392E","#DB7863"),tongue=Shade("#FD9A84","#FFB69B");
        static readonly Pen edge=Art.Line(Art.Ink("#9F652B1C"),1.55),
            crease=Art.Line(Art.Ink("#755C3D32"),1.2),
            strokes=Art.Line(Art.Ink("#90BB5640"),1.25),
            lip=Art.Line(Art.Ink("#8C4936"),1.85),
            rim=Art.Line(Art.Ink("#763629"),1.65);
        // Trace around the individual locks of hair and the lower corners of
        // the eyes. The rest of the painted face is always the original cel.
        static readonly Geometry[] skinPatch={
            Art.Shape("M-98,-10 Q-90,-20 -84,-33 L-49,-33 -46,-30 -41,-20 -38,-17 -28,-3 -30,20 Q-54,34 -87,21 Q-95,4 -98,-10Z"),
            Art.Shape("M24,-4 L29,-20 34,-36 78,-36 Q87,-29 96,-20 Q93,2 82,21 Q54,33 27,19Z")
        };
        static readonly Geometry hairEdge=Art.Shape(
            "M-82,-36 Q-89,-22 -98,-10 Q-96,0 -90,14 M86,-30 Q98,-22 95,-14 L89,9");
        static readonly Geometry browPatch=Art.Shape(
            "M-69,-57 L-67,-62 -55,-62 -54,-57Z M35,-59 L36,-66 59,-66 63,-59Z");
        static readonly Geometry browFringe=Art.Shape(
            "M-70,-56 L-67,-63 M-54,-64 L-53,-55 M35,-67 L34,-57 M58,-67 L64,-58");
        static readonly Geometry[] irisShape={
            Art.Shape("M-18,-14 C-15,-30 14,-30 19,-10 Q23,-1 17,17 Q13,22 -5,22 C-16,21 -24,2 -18,-14Z"),
            Art.Shape("M-23,-14 C-19,-30 13,-30 18,-12 Q24,2 15,19 Q10,22 -10,21 C-20,21 -27,1 -23,-14Z")
        };
        static double Mix(double a,double b,double t){return a+(b-a)*t;}
        static Point P(double x,double y){return new Point(x,y);}
        static StreamGeometry Curve(Point p,Point a,Point b,Point q) {
            var g=new StreamGeometry();
            using(var s=g.Open()){s.BeginFigure(p,false,false);s.BezierTo(a,b,q,true,false);}
            g.Freeze();return g;
        }
        static StreamGeometry Lens(Point p,Point a,Point b,Point q,Point v,Point u) {
            var g=new StreamGeometry();
            using(var s=g.Open()) {
                s.BeginFigure(p,true,true);
                s.BezierTo(a,b,q,true,false);
                s.BezierTo(v,u,p,true,false);
            }
            g.Freeze();return g;
        }
        public void Draw(DrawingContext d,Rig r) {
            double angry=r.Pout,joy=r.Happy*(1-angry)*(1-r.Bed),wow=r.Wow*(1-angry);
            d.PushTransform(origin);d.PushTransform(tilt);
            d.DrawEllipse(fringe,null,P(-96,-13),20,23);
            d.DrawEllipse(fringe,null,P(96,-15),22,21);
            for(int i=0;i<2;i++) {
                d.DrawGeometry(skin,null,skinPatch[i]);
                d.PushClip(skinPatch[i]);
                d.DrawEllipse(cheek,null,P(i==0?-65:63,30),35,22);
                d.Pop();
            }
            d.DrawGeometry(null,edge,hairEdge);
            if(angry>.01){
                d.PushOpacity(angry);
                d.DrawGeometry(skin,null,browPatch);
                d.DrawGeometry(null,edge,browFringe);
                d.Pop();
            }
            for(int i=0;i<2;i++) {
                d.PushTransform(sockets[i]);
                if(i==1)d.PushTransform(mirror);
                if(r.Blush>.01){
                    d.PushOpacity(r.Blush);
                    d.DrawEllipse(flush,null,P(-6,30),31,18);
                    for(int k=-16;k<=2;k+=6)d.DrawLine(strokes,P(k-1.5,33),P(k+1.5,27));
                    d.Pop();
                }
                double blink=Math.Max(r.Bed,i==0?r.LidL:r.LidR);
                Eye(d,i,r,blink,joy,angry,wow);
                if(i==1)d.Pop();
                d.Pop();
            }
            Mouth(d,r.Mouth*(1-r.Bed),joy,angry,wow,r.Tea*(.35+.65*r.Sip));
            d.Pop();d.Pop();
        }
        void Eye(DrawingContext d,int i,Rig r,double blink,double joy,double angry,double wow) {
            // The lower lid converges onto the upper cubic, with a different
            // arc for a smiling wink and for sleep.
            double lift=1.6*r.GazeY+2.2*r.Bear+joy*2-wow*4;
            double arc=7-18*joy+6*r.Bed;
            Point p=P(Mix(-34,-29,blink),Mix(-8-8*angry-2*wow,4+3*joy,blink));
            Point q=P(Mix(24,21,blink),Mix(-6+14*angry-2*wow,3+3*joy,blink));
            Point a=P(-27,Mix(-19-2*angry+lift,arc,blink));
            Point b=P(5,Mix(-24+22*angry+lift,arc-1,blink));
            if(blink<.995) {
                double bottom=31-7*joy-5*angry+wow*4;
                var mask=Lens(p,a,b,q,P(Mix(26,b.X,blink),Mix(bottom+1,b.Y,blink)),
                    P(Mix(-30,a.X,blink),Mix(bottom,a.Y,blink)));
                d.PushClip(mask);
                d.DrawRectangle(sclera,null,new Rect(-38,-20,68,28));
                d.DrawRectangle(Brushes.FloralWhite,null,new Rect(-38,7.8,68,20));
                // Move each iris independently under its own lid. Undo both
                // the face tilt and mirroring when sampling the source art.
                double dx=(i==0?1:-1)*7.4*r.GazeX+1.6*r.Bear;
                double dy=4.3*r.GazeY+1.7*r.Bear;
                double scale=1-.13*wow-.09*angry;
                d.PushTransform(new TranslateTransform(dx,dy));
                d.PushTransform(new ScaleTransform(scale,scale));
                d.PushClip(irisShape[i]);
                if(i==1)d.PushTransform(mirror);
                d.PushTransform(untilt);
                d.DrawImage(irises[i],new Rect(-30,-30,60,60));
                d.Pop();
                if(i==1)d.Pop();
                // The source iris disappears behind eyeliner at the top.
                // Fill this narrow band as it is exposed by a downward glance.
                d.DrawRectangle(amber,null,new Rect(-26,-28,52,14));
                d.DrawRectangle(blend,null,new Rect(-26,-14.1,52,5));
                d.DrawEllipse(glint,null,i==0?P(4.4,-9.4):P(-1.4,-12),3.7,4.3);
                d.Pop();d.Pop();d.Pop();d.Pop();
            }
            double weight=10.5-5*blink;
            double spread=1-blink;
            var lashes=new StreamGeometry();
            using(var s=lashes.Open()) {
                s.BeginFigure(p,true,true);
                s.BezierTo(a,b,q,true,false);
                s.BezierTo(P(b.X+3,b.Y-weight-2),P(a.X-6,a.Y-weight-4),P(p.X-9,p.Y-5),true,false);
                s.QuadraticBezierTo(P(p.X-12,p.Y-4),P(p.X-17,p.Y-5),true,false);
                s.QuadraticBezierTo(P(p.X-14,p.Y-3),P(p.X-9,p.Y-1),true,false);
                s.QuadraticBezierTo(P(p.X-2,p.Y+6*spread),P(p.X+5*spread,p.Y+14*spread),true,false);
                s.QuadraticBezierTo(P(p.X,p.Y+5*spread),p,true,false);
            }
            lashes.Freeze();
            d.DrawGeometry(liner,null,lashes);
            double y=.421875*(p.Y+a.Y)+.140625*b.Y+.015625*q.Y-weight*.8;
            d.DrawGeometry(lashTip,null,Lens(P(-22,y+3),P(-27,y+2),P(-29,y-1),P(-30,y-6),
                P(-26,y-2),P(-22,y-2)));
            double mid=(p.Y+3*a.Y+3*b.Y+q.Y)/8;
            d.DrawEllipse(shine,null,P(-6,mid-.45*weight),13,3);
            double fold=mid-weight-3-5*blink;
            d.DrawGeometry(null,crease,Curve(P(-18,fold+1),P(-8,fold-2),P(6,fold-1+angry*8),P(14,fold+3+angry*9)));
            if(angry>.01) {
                d.PushOpacity(angry);
                d.DrawGeometry(liner,null,Lens(P(-26,-40),P(-12,-39),P(7,-30),P(23,-17),
                    P(19,-28),P(-12,-45)));
                d.Pop();
            }
        }
        static void Mouth(DrawingContext d,double open,double joy,double angry,double wow,double tea) {
            double h=Math.Max(0,(open-.26)/.74);
            h=Mix(Mix(h,1,wow),open*.76,angry);
            double strength=Math.Min(1,Math.Max(0,5*h+6*(joy-.05)+angry*4+wow+tea*5));
            if(strength<.01)return;
            d.PushOpacity(strength);
            d.DrawEllipse(lipSkin,null,P(-3,45),8,5);
            double w=Mix(Mix(4+7*joy+4*h,8+5*h,angry),4,tea);
            double y=Mix(45-4*h-2*joy,44,tea);
            double top=Mix(Mix(-1.5+8*joy-6*h,-6-4*h,angry)-5*wow,-4,tea);
            double low=Mix(top+24*h,4,tea);
            Point l=P(-3-w,y),r=P(-3+w,y);
            Point a=P(l.X+.36*w,y+top),b=P(r.X-.36*w,y+top);
            if(low-top<.9) {
                d.DrawGeometry(null,lip,Curve(l,a,b,r));
            } else {
                var cut=Lens(l,a,b,r,P(r.X+2*h,y+low),P(l.X-2*h,y+low));
                d.PushClip(cut);
                d.DrawRectangle(inside,null,new Rect(-24,y-12,42,31));
                d.DrawEllipse(tongue,null,P(-3,y+.79*low),w*.87,9*h);
                d.Pop();
                d.DrawGeometry(null,rim,cut);
            }
            d.Pop();
        }
    }
}
