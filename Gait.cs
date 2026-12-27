using System;
using System.Windows;
using System.Windows.Media;

namespace Nami {
    // Layered profile registered to the passing pose of the walk.
    // Units are cel pixels. Time advances with the distance covered on the floor.
    internal sealed class Gait {
        const double Cycle=.84, Contact=.54, Velocity=222, BaseX=218;
        const double Pi=Math.PI;
        readonly ImageSource hair,tail,head,tuft,body,hem,sleeve,hand,shoe,eye;
        static readonly Rect Sheet = new Rect(0,0,512,512);
        static Brush Shade(string a,string b,double angle) {
            var fill=new LinearGradientBrush((Color)ColorConverter.ConvertFromString(a),(Color)ColorConverter.ConvertFromString(b),angle);
            fill.Freeze();return fill;
        }
        static readonly Brush limb=Shade("#EFAFA2","#FFECE3",90),further=Shade("#DA9F9D","#F7D4CF",90);
        static readonly Brush shade=Art.Ink("#26213674"), fringe=Art.Ink("#F5F1F9"),
            blue=Shade("#26315A","#415388",24), cloth=Shade("#212A52","#344879",72),
            neck=Art.Ink("#2A335D"), hairBase=Shade("#2D3C6D","#4867A1",90);
        static readonly Pen outline=Art.Line(Art.Ink("#392637"),38),frontLeg=Art.Line(limb,35),
            backLeg=Art.Line(further,35), stitch=Art.Line(Art.Ink("#BD947C"),1.2);
        static readonly Geometry hairUnder=Art.Shape("M221,225 L255,198 359,179 345,230 321,298 Q310,339 325,353 Q303,352 296,340 L251,320 Z");
        static readonly Geometry shell=Art.Shape("M198,312 L244,311 C248,331 256,349 243,359 L237,373 218,379 193,360Z");
        static readonly Geometry collar=Art.Shape("M206,287 Q212,270 227,265 Q242,262 247,289 L249,312 Q224,314 200,312Z");
        static readonly Geometry band=Art.Shape("M186,310 Q221,313 248,307 L248,313 Q218,316 185,315Z");
        static readonly Geometry seam=Art.Shape("M191,344 Q201,332 201,318 M224,371 L229,367 M225,365 L230,372");
        static readonly Geometry apron=Art.Shape("M183,337 Q192,325 194,315 L203,315 Q207,321 204,323 Q207,328 202,330 Q203,335 199,336 Q198,341 190,343Z");
        static readonly Geometry pleat=Art.Shape("M219,314 C214,337 218,354 207,371 Q228,350 219,314 M233,316 Q234,342 247,355 Q242,340 233,316");
        static readonly Geometry bodice=Art.Shape("M209,273 L223,260 236,264 Q228,274 227,296 L208,296 Z");
        static readonly Geometry shoeShade=Art.Shape("M199,438 L237,438 Q235,448 242,462 Q246,469 242,491 L196,494 Q180,493 183,475 Q185,467 199,461Z");
        static readonly Geometry armShade=Art.Shape("M219,262 Q238,250 242,270 L251,320 L238,352 206,352 201,317 Z");
        static readonly Geometry forearmShadow=Art.Shape("M207,337 L241,338 238,367 Q232,377 218,375 L213,365 205,363 Z");
        static ImageSource Mask(ImageSource src,string path,double x) {
            var clip=new DrawingGroup{ ClipGeometry=Art.Shape(path) };
            using(var d=clip.Open()) {
                d.DrawImage(src,new Rect(x,0,512,512));
            }
            clip.Freeze();
            var group=new DrawingGroup();
            using(var d=group.Open()){
                // Register layers to one coordinate system, even when a cut occupies only a few pixels.
                d.DrawRectangle(Brushes.Transparent,null,Sheet);d.DrawDrawing(clip);
            }
            group.Freeze();
            var image=new DrawingImage(group);image.Freeze();return image;
        }
        public Gait(Atlas atlas){
            ImageSource src=atlas.Frames[(int)Cel.Pass];
            hair=Mask(src,"M244,217 L270,192 283,206 310,207 340,207 352,201 355,190 361,183 382,198 446,226 446,296 419,296 408,317 387,339 351,357 324,359 299,335 289,334 293,320 277,316 272,290 251,294 258,276 258,258 247,244 Z",0);
            tail=Mask(src,"M289,401 L325,379 354,380 372,376 374,344 406,342 412,319 425,314 428,296 469,290 470,447 315,448 290,414 Z",0);
            head=Mask(src,"M112,160 L112,65 167,59 195,35 207,28 214,31 217,40 216,51 226,46 231,31 241,11 372,29 371,191 354,184 355,199 333,207 302,207 279,198 266,190 Q264,220 239,242 Q215,251 216,264 Q232,276 215,285 Q207,289 200,286 Q216,280 200,270 L196,264 209,241 170,242 151,238Z",0);
            tuft=Mask(src,"M118,2 L234,2 231,32 Q229,45 217,51 L219,37 Q217,28 207,28 L163,49 135,64Z",0);
            body=Mask(src,"M143,246 L163,230 198,234 248,245 Q268,250 249,294 L256,294 Q279,280 276,310 L292,321 288,328 272,329 225,325 175,322 159,302Z",0);
            hem=Mask(src,"M131,385 L168,315 203,311 235,311 Q265,310 337,373 L340,375 335,381 325,390 316,393 310,398 303,400 292,403 286,405 279,406 274,410 263,413 255,414 250,416 245,418 232,420 224,421 214,424 205,423 193,426 166,425 132,427 119,409Z",0);
            sleeve=Mask(src,"M215,265 Q222,249 235,256 Q245,262 245,284 L249,312 Q257,325 247,335 L242,350 Q226,341 208,347 L202,335 205,330 Q196,323 203,311 L210,291 211,280Z",0);
            hand=Mask(src,"M211,344 Q227,341 239,349 L239,359 Q238,374 234,373 Q228,382 222,378 Q213,380 212,361 Q201,368 203,360Z",0);
            shoe=Mask(src,"M200,437 Q219,440 235,436 L237,441 240,447 236,451 240,460 248,465 246,498 181,499 177,467 197,460 199,451 196,441Z",0);
            eye=Mask(atlas.Frames[(int)Cel.Step],"M164,183 Q167,155 188,164 L207,189 Q188,213 162,207Z",-13);
        }
        static double Ease(double u) { u=Math.Max(0,Math.Min(1,u));return u*u*(3-2*u); }
        static void Arm(DrawingContext d,ImageSource upper,ImageSource lower,double angle,double bend,bool far) {
            d.PushTransform(new RotateTransform(angle,228,265));
            d.PushTransform(new RotateTransform(bend,224,342));
            d.DrawImage(lower,Sheet);
            if(far)d.DrawGeometry(shade,null,forearmShadow);
            d.Pop();
            d.DrawImage(upper,Sheet);
            if(far)d.DrawGeometry(shade,null,armShade);
            d.Pop();
        }
        // A planted sole advances exactly as far as the moving window. The
        // recovery curve matches both position and velocity at heel strike.
        void Leg(DrawingContext d,double phase,double amount,double bob,bool far) {
            double length=Cycle*Velocity*Contact;
            double x,turn,lift=0,pivot;
            if(phase<Contact) {
                double q=phase/Contact;
                x=(q-.5)*length;
                turn=11*(1-Ease(q/.19))-25*Ease((q-.71)/.29);
                pivot=q<.45 ? 240 : 184;
            } else {
                double q=(phase-Contact)/(1-Contact);
                x=.5*length+Cycle*Velocity*((1-Contact)*q-Ease(q));
                turn=-25-16*Math.Sin(Pi*q)+36*Ease(q);
                pivot=184+56*Ease(q);
                double h=Math.Sin(Pi*q);
                lift=31*h*h;
            }
            x=amount*x+(far?6:-6)*(1-amount);
            turn*=amount;lift*=amount;
            var matrix=Matrix.Identity;
            matrix.RotateAt(turn,pivot,494);matrix.Translate(x,-lift);
            var ankle=matrix.Transform(new Point(BaseX,456));
            Point hip=new Point(226,365+bob);
            Vector axis=ankle-hip;
            double dist=Math.Max(axis.Length,1);
            Vector lateral=new Vector(-axis.Y,axis.X)/dist;
            double curvature=Math.Sqrt(Math.Max(0,57*57-.25*dist*dist));
            Point knee=hip+axis*.5+lateral*(curvature*.77);
            var leg=new StreamGeometry();
            using(var c=leg.Open()){c.BeginFigure(hip,false,false);c.LineTo(knee,true,true);c.LineTo(ankle,true,true);}
            leg.Freeze();d.DrawGeometry(null,outline,leg);d.DrawGeometry(null,far?backLeg:frontLeg,leg);
            d.PushTransform(new MatrixTransform(matrix));d.DrawImage(shoe,Sheet);
            if(far)d.DrawGeometry(shade,null,shoeShade);
            d.Pop();
        }
        public void Draw(DrawingContext d,double t,double amount) {
            double f=t/Cycle;f-=Math.Floor(f);
            double a=2*Pi*f, s=amount;
            double bob=s*(1.1+4.4*Math.Cos(2*a-.39)), breeze=Math.Sin(3.9*t);
            double swing=s*Math.Cos(a-.17);
            double trailing=s*Math.Sin(a-.3);
            d.PushTransform(new TranslateTransform(-BaseX,-495));
            // Tail and rear hair swing about independent roots, behind the limbs.
            d.PushTransform(new TranslateTransform(0,bob));
            d.PushTransform(new RotateTransform(3.6*breeze+s*5.3*Math.Sin(a-.71),296,385));
            d.DrawImage(tail,Sheet);d.Pop();
            d.DrawEllipse(hairBase,null,new Point(297,209),60,52);
            d.DrawGeometry(hairBase,null,hairUnder);
            d.PushTransform(new RotateTransform(-2.3*breeze-s*4.2*Math.Sin(2*a-.7),360,187));
            d.DrawImage(hair,Sheet);d.Pop();
            d.PushTransform(new TranslateTransform(-27,-3));
            Arm(d,sleeve,hand,6+29*swing,8*trailing,true);d.Pop();d.Pop();
            Leg(d,(f+.5)%1,s,bob,true);
            Leg(d,f,s,bob,false);
            d.PushTransform(new TranslateTransform(0,bob));
            d.PushTransform(new RotateTransform(.7+1.3*trailing,222,297));
            d.DrawEllipse(neck,null,new Point(217,261),30,24);
            d.DrawImage(body,Sheet);d.DrawGeometry(blue,null,collar);d.DrawGeometry(fringe,null,bodice);d.DrawGeometry(fringe,null,band);
            d.PushTransform(new RotateTransform(1.7*s*Math.Sin(2*a-.98),219,314));
            d.DrawImage(hem,Sheet);d.DrawGeometry(cloth,null,shell);d.DrawGeometry(shade,null,pleat);d.DrawGeometry(fringe,null,apron);d.DrawGeometry(null,stitch,seam);
            d.Pop();
            Arm(d,sleeve,hand,2-32*swing,-9*trailing,false);
            d.PushTransform(new RotateTransform(-1.1*trailing-.9*Math.Sin(2*a+.1)*s,223,242));
            d.DrawEllipse(fringe,null,new Point(222,42),11,12);d.DrawImage(head,Sheet);
            // Eyelid slit closes over the open eye without changing the face.
            double b=t%3.05;
            double openness=1-Ease((b-1.55)/.082)+Ease((b-1.66)/.12);
            if(openness>0){
                double bottom=169+42*openness;
                d.PushClip(new RectangleGeometry(new Rect(150,153,67,bottom-153)));
                if(openness<1)d.PushOpacity(openness);
                d.DrawImage(eye,Sheet);
                if(openness<1)d.Pop();
                d.Pop();
            }
            d.PushTransform(new RotateTransform(2.3*breeze+s*4.1*Math.Sin(2*a-.87),223,39));
            d.DrawImage(tuft,Sheet);d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
        }
    }
}
