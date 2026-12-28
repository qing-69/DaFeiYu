using System;
using System.Windows;
using System.Windows.Media;

namespace Nami {
    // Profile and rear poses share the same floor registration as the frontal rig.
    internal sealed class CatGait {
        const double Scale=488.0/598, Period=.76, Contact=.535, Speed=222/Scale;
        readonly Part head,tuft,eye,hair,tail,body,sleeve,boot,rear,backLeg,backTuft,backTail;
        static Brush Blend(string top,string bottom) {
            var b=new LinearGradientBrush((Color)ColorConverter.ConvertFromString(top),
                (Color)ColorConverter.ConvertFromString(bottom),90);
            b.Freeze();return b;
        }
        static readonly Brush Skin=Blend("#EFB2A9","#FFF5EC"),Shade=Art.Ink("#37241956"),
            Ivory=Blend("#D7CFE8","#FFFAFA"), Hair=Blend("#455AAB","#4D559E"), Blue=Art.Ink("#576DC7"),
            Ribbon=Blend("#29284F","#565297"), Shoulder=Art.Ink("#39396E"),
            Gold=Art.Ink("#BA986F"), Blush=Blend("#FFF9F1","#FFE9DE"),
            Fold=Art.Ink("#37211D4D");
        static readonly Pen Rim=Art.Line(Art.Ink("#503344"),54),Near=Art.Line(Skin,50),
            Far=Art.Line(Blend("#CA8992","#F9DDD1"),50),Lash=Art.Line(Art.Ink("#431F32"),5),
            Seam=Art.Line(Gold,1.6),Trim=Art.Line(Art.Ink("#766887"),1.3);
        static readonly Geometry BootShadow=Art.Shape("M105,713 Q132,715 172,708 L181,742 178,782 91,782 89,765 Q89,752 108,746Z");
        static readonly Geometry EyeSocket=Art.Shape("M59,403 Q76,394 92,402 L116,422 Q106,467 64,456 Q58,430 59,403Z");
        static readonly Geometry Lid=Art.Shape("M61,431 Q82,445 102,431 L108,428");
        static readonly Geometry Underskirt=Art.Shape("M104,563 L143,510 175,562 Q210,606 245,632 Q158,684 103,627Z");
        static readonly Geometry Pleat=Art.Shape("M113,585 Q139,623 145,644 M134,574 Q157,623 173,638 M108,610 Q151,663 222,626");
        static readonly Geometry Crease=Art.Shape("M117,575 Q133,608 143,644 L129,636Z M135,573 Q155,610 178,641 L160,643Z");
        static readonly Geometry Folds=Art.Shape("M76,652 Q145,648 199,642 L186,662 Q177,676 163,671 Q149,675 137,674 Q125,680 111,674 Q92,681 81,673Z");
        static readonly Geometry Lock=Art.Shape("M149,374 L283,372 277,544 270,649 235,647 146,578 127,496Z");
        static readonly Geometry BackFill=Art.Shape("M177,620 L259,557 349,631 313,664 205,665Z");
        static readonly Geometry BackFrill=Art.Shape("M176,642 Q255,662 332,640 L330,663 Q253,681 178,665Z");
        static readonly Geometry BackSock=Art.Shape("M187,706 L230,708 239,747 185,747Z");
        public CatGait(Atlas a) {
            var s=a.Cats[2];
            head=new Part(s,"M0,164 L53,169 58,233 85,254 99,248 124,244 136,239 148,214 158,177 376,177 364,444 317,466 Q241,462 201,408 L210,444 194,432 188,446 172,471 155,485 144,497 Q123,504 119,525 Q99,525 99,507 L93,510 87,526 61,531 0,502Z");
            tuft=new Part(s,"M48,185 L142,169 153,207 142,225 Q125,232 93,247 L82,255 52,245Z");
            eye=new Part(s,"M59,403 Q76,394 92,402 L116,422 Q106,467 64,456 Q58,430 59,403Z");
            hair=new Part(s,"M133,450 L230,357 314,393 330,398 353,432 390,474 386,695 337,679 314,660 252,650 249,640 203,599 181,558 168,523 153,492Z");
            tail=new Part(s,"M163,671 Q220,663 244,649 L255,649 Q326,647 344,684 L370,703 375,799 204,799 187,753 159,707Z");
            body=new Part(s,"M19,691 L43,619 57,530 104,510 123,493 114,536 125,555 110,626 140,655 179,651 181,633 201,621 192,585 209,581 202,597 252,639 237,654 192,671 171,670 141,670 116,674 99,670 95,675 97,708 16,724Z");
            sleeve=new Part(s,"M115,525 Q135,489 165,511 L173,526 172,534 176,548 201,622 Q195,629 178,631 L177,646 Q146,663 139,643 Q126,649 130,632 L109,626 113,606 124,554 115,543Z");
            boot=new Part(s,"M104,713 Q137,716 169,708 L177,715 174,726 185,743 188,793 77,795 78,747 108,736 103,719Z");
            var b=a.Cats[1];
            rear=new Part(b,"M0,169 L188,172 203,237 234,236 257,238 266,236 275,229 287,168 536,170 537,801 382,798 363,686 329,676 291,666 275,650 271,565 221,602 197,642 190,683 209,719 237,741 243,790 0,795Z");
            backLeg=new Part(b,"M183,671 L197,670 202,695 220,732 239,745 241,791 162,791 164,709 182,704Z");
            backTuft=new Part(b,"M192,168 L285,170 294,223 279,236 268,247 259,249 266,232 263,220 233,208 199,236Z");
            backTail=new Part(b,"M269,566 Q249,595 224,604 Q190,631 198,682 Q213,741 280,753 Q325,764 314,782 Q365,768 361,715 Q355,683 314,680 Q266,675 269,629Z");
        }
        // During contact the planted foot moves at the exact desktop scroll rate.
        // The swing phase keeps the endpoint velocities continuous at both ends.
        void Step(DrawingContext d,double phase,double amount,double down,bool far) {
            double distance=Period*Speed, length=distance*Contact;
            double x,heel,raise=0,pivot;
            if (phase<Contact) {
                double q=phase/Contact;
                x=(q-.5)*length;
                heel=10*(1-Motion.Smooth(q/.18))-22*Motion.Smooth((q-.65)/.35);
                pivot=q<.43?174:91;
            } else {
                double q=(phase-Contact)/(1-Contact), smooth=Motion.Smooth(q);
                double arc=Math.Sin(Math.PI*q);
                x=.5*length+distance*((1-Contact)*q-smooth);
                heel=-22-14*arc+32*smooth;
                raise=29*arc*arc;
                pivot=91+83*smooth;
            }
            var mat=Matrix.Identity;
            mat.RotateAt(heel*amount,pivot,785);
            mat.Translate(amount*x+(far?-9:0)*(1-amount),-raise*amount);
            var ankle=mat.Transform(new Point(138,734));
            var hip=new Point(131,628+down);
            var knee=new Point(.48*ankle.X+.52*hip.X-6-.39*raise*amount,
                .54*ankle.Y+.46*hip.Y);
            var leg=new StreamGeometry();
            using (var path=leg.Open()) {
                path.BeginFigure(hip,false,false);
                path.QuadraticBezierTo(knee,ankle,true,true);
            }
            leg.Freeze();
            d.DrawGeometry(null,Rim,leg);d.DrawGeometry(null,far?Far:Near,leg);
            d.PushTransform(new MatrixTransform(mat));
            boot.Draw(d);
            if(far)d.DrawGeometry(Shade,null,BootShadow);
            d.Pop();
        }
        public void Draw(DrawingContext d,double t,double amount) {
            double f=t/Period; f-=Math.Floor(f);
            double a=f*2*Math.PI,s=amount,bob=s*(1+5*Math.Cos(2*a-.25));
            double sway=s*Math.Sin(a-.12),swing=s*Math.Cos(a-.18);
            double ripple=Math.Sin(4*t), beat=s*Math.Sin(2*a-.51);
            d.PushTransform(new ScaleTransform(Scale,Scale));
            d.PushTransform(new TranslateTransform(-135,-785));
            d.PushTransform(new TranslateTransform(0,bob));
            tail.Rotate(d,185,655,-6-4.5*ripple-5.8*sway);
            d.DrawGeometry(Hair,null,Lock);
            hair.Rotate(d,292,422,-1.7*ripple-3.4*beat);
            d.PushTransform(new TranslateTransform(-39,1));
            sleeve.Rotate(d,145,524,7+29*swing);d.Pop();d.Pop();
            Step(d,(f+.5)%1,s,bob,true);
            Step(d,f,s,bob,false);
            d.PushTransform(new TranslateTransform(0,bob));
            d.PushTransform(new RotateTransform(.9*sway+.4*beat,141,570));
            d.DrawEllipse(Shoulder,null,new Point(133,523),33,30);
            d.DrawGeometry(Ivory,Trim,Folds);
            d.DrawGeometry(Ribbon,null,Underskirt);
            d.DrawGeometry(Fold,null,Crease);
            d.DrawGeometry(null,Seam,Pleat);
            body.Rotate(d,130,560,1.6*beat);
            sleeve.Rotate(d,145,524,1-30*swing);
            d.PushTransform(new RotateTransform(-1.7*sway-.94*beat,138,473));
            d.DrawEllipse(Blue,null,new Point(261,408),60,34);
            head.Draw(d);
            double blink=Motion.Gate(t%2.84,1.03,1.12,1.15,1.28);
            if(blink>.001) {
                d.DrawGeometry(Blush,null,EyeSocket);
                if(blink<.99) {
                    d.PushTransform(new ScaleTransform(1,1-blink,83,436));
                    eye.Draw(d);d.Pop();
                }
                if(blink>.65) {
                    d.PushOpacity(Motion.Fade(blink,.65,.95));
                    d.DrawGeometry(null,Lash,Lid);d.Pop();
                }
            }
            tuft.Rotate(d,84,251,1.7*ripple+2.2*beat);
            d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
        }
        public void Back(DrawingContext d,Rig r) {
            d.PushTransform(new ScaleTransform(Scale,Scale));
            d.PushTransform(new TranslateTransform(-259,-785));
            d.PushTransform(new RotateTransform(.65*r.Lean+.38*r.Roll,259,785));
            d.PushTransform(new ScaleTransform(-1,1,251.5,0));
            d.DrawEllipse(Skin,null,new Point(211,690),21,33);
            d.DrawGeometry(Ivory,null,BackSock);backLeg.Draw(d);d.Pop();
            d.DrawEllipse(Skin,null,new Point(211,690),21,33);
            d.DrawGeometry(Ribbon,null,BackFill);d.DrawGeometry(Ivory,null,BackFrill);
            d.DrawGeometry(Ivory,null,BackSock);
            rear.Draw(d);
            backTuft.Rotate(d,266,239,r.Tuft);
            backTail.Rotate(d,260,594,.93*r.Tail+.5*r.Fin-2);
            d.Pop();d.Pop();d.Pop();
        }
    }
}
