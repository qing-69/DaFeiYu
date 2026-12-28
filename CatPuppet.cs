using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    // Joints are located in the original turnaround coordinate system.
    sealed class CatPuppet {
        readonly Part facePlate, ear, tuft, curl, locks, legL, legR, belt, dress, torso,
            sleeve, fingers, shoulder, tail;
        readonly CatFace face;
        readonly BitmapSource cushion;
        static readonly Brush earBase=CatProps.Shade("#5470CC","#637CD8","#6D7BCA");
        static readonly Brush hair=CatProps.Shade("#475DA8","#6269C4","#BC8BEA");
        static readonly Brush dressBlue=CatProps.Shade("#474686","#292666","#4B478C");
        static readonly Brush skin=CatProps.Shade("#F1B8B2","#FFF1EA","#FFFCFA");
        static readonly Brush tailBlue=CatProps.Shade("#424286","#5B7AC1","#91A6F3");
        static readonly Pen lockEdge=Art.Line(Art.Ink("#7063AE"),1.3);
        static readonly Pen armEdge=Art.Line(Art.Ink("#4D385B"),30);
        static readonly Pen armCore=Art.Line(Art.Ink("#FDE8E1"),27);
        static readonly Pen line=Art.Line(Art.Ink("#4A3E63"),1.6);
        static readonly Geometry tailRoot=Art.Shape("M275,635 Q330,628 423,655 L416,704 Q349,720 275,676Z");
        static readonly Geometry roots=Art.Shape("M129,416 L403,398 Q431,540 391,595 C345,628 380,691 399,696 Q349,702 333,673 Q335,699 367,705 Q331,731 285,680 Q257,731 211,675 Q201,710 168,707 Q189,696 177,674 Q158,702 116,688 C170,658 119,569 129,416Z");
        static readonly Geometry waist=Art.Shape("M231,489 L304,490 Q321,526 303,579 L269,597 235,579 Q214,530 231,489Z");
        static readonly Geometry neck=Art.Shape("M251,466 L284,465 284,513 250,514Z");
        static readonly Geometry thigh=Art.Shape("M204,635 L258,635 254,692 208,692Z");
        public CatPuppet(Atlas a) {
            var f=a.Cats[0];
            face=new CatFace(a);
            cushion=a.Cats[3];
            // Hairline lies in front of the ear hinges. The two curls lag behind
            // head rotation and the ribbon ends are attached to the hips.
            ear=new Part(f,"M97,200 L157,207 208,247 211,266 Q191,285 153,321 L130,338 114,308 109,293Z");
            tuft=new Part(f,"M236,171 H339 V235 L305,224 267,231 268,251 Q245,244 245,230Z");
            facePlate=new Part(f,"M57,302 L110,296 125,327 146,289 152,313 Q188,248 245,233 L256,236 265,233 279,226 313,231 330,248 Q363,263 377,295 L379,283 409,321 429,291 481,295 476,413 445,410 451,434 431,421 421,434 412,430 403,454 389,473 Q369,485 349,483 Q325,502 269,501 Q210,499 193,484 Q162,485 147,465 L131,439 118,427 103,447 89,436 99,410 63,414Z");
            curl=new Part(f,"M149,454 Q161,479 188,482 C210,513 193,539 166,532 Q155,526 169,526 C200,525 168,502 163,505 Q139,489 149,454Z");
            locks=new Part(a.Cats[1],"M55,417 L87,399 103,435 121,411 139,350 245,409 243,546 Q149,603 201,629 Q190,638 158,626 L142,639 Q138,626 128,654 L101,681 Q100,695 91,696 L92,674 4,719 3,464Z");
            tail=new Part(a.Cats[2],"M213,672 Q230,666 243,649 Q260,653 272,650 L301,653 Q330,657 342,681 L367,694 365,797 228,792 227,745 Q267,740 231,714 L211,692Z");
            legL=new Part(f,"M203,657 Q222,674 261,675 L255,711 263,729 265,795 H181 L180,723 204,709Z");
            legR=new Part(f,"M280,675 Q307,673 334,662 L330,706 355,725 354,794 274,794 275,730 284,709Z");
            belt=new Part(f,"M229,593 L250,603 166,678 129,738 154,754 123,782 101,754 119,726 101,691 Q151,645 229,593Z");
            dress=new Part(f,"M234,577 Q267,610 302,577 L311,596 373,645 Q350,674 286,675 Q257,682 214,667 Q184,665 170,646 L226,606Z");
            torso=new Part(f,"M239,501 L268,498 299,500 Q319,548 310,579 L299,595 268,606 229,589 222,565Z");
            shoulder=new Part(f,"M226,504 L242,505 220,561 196,551 186,544 Q196,534 204,527Z");
            sleeve=new Part(f,"M125,582 Q153,571 182,547 L191,536 222,558 Q218,595 180,630 L165,623 145,603 136,607 Q123,595 125,582Z");
            fingers=new Part(f,"M143,601 Q152,615 165,623 L149,637 144,636 142,631 Q126,644 120,633 Q119,622 143,601Z");
        }
        static void Flip(DrawingContext d) {d.PushTransform(new ScaleTransform(-1,1,269.5,0));}
        void Behind(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(r.Hips,r.BodyY*.42));
            d.PushTransform(new RotateTransform(.86*r.Tail+.29*r.Fin,331,670));
            d.DrawGeometry(tailBlue,line,tailRoot);
            d.PushTransform(new TranslateTransform(154,-4));
            tail.Draw(d);d.Pop();d.Pop();d.Pop();
            d.PushTransform(new TranslateTransform(.86*r.HeadX,.69*r.HeadY));
            d.PushTransform(new RotateTransform(.48*r.Roll,270,411));
            d.DrawGeometry(hair,lockEdge,roots);
            d.DrawEllipse(hair,null,new Point(198,591),70,57);
            d.DrawEllipse(hair,null,new Point(344,591),70,57);
            for(int k=0;k<2;k++) {
                if(k==1)Flip(d);
                d.PushTransform(new TranslateTransform(1,0));
                locks.Rotate(d,145,400,.68*(k==0?r.HairL:r.HairR));
                d.Pop();
                if(k==1)d.Pop();
            }
            d.Pop();d.Pop();
        }
        void Head(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(r.HeadX,r.HeadY));
            d.PushTransform(new RotateTransform(r.Roll,270,425));
            d.PushTransform(new ScaleTransform(1+.039*r.Growl,1+.04*r.Growl,270,434));
            for(int k=0;k<2;k++) {
                if(k==1)Flip(d);
                d.DrawEllipse(hair,null,new Point(166,303),46,37);
                double tilt=k==0?r.EarL*.79+r.Twitch:r.EarR*.84;
                d.DrawEllipse(earBase,null,new Point(180,286),34,32);
                d.PushTransform(new TranslateTransform(tilt<0?-tilt*.72:0,0));
                ear.Rotate(d,153,306,tilt);
                d.Pop();
                curl.Rotate(d,164,473,k==0?r.CurlL:-r.CurlR);
                if(k==1)d.Pop();
            }
            facePlate.Draw(d);
            tuft.Rotate(d,259,242,r.Tuft*1.6);
            face.Draw(d,r);
            d.Pop();d.Pop();d.Pop();
        }
        void Foot(DrawingContext d,bool right,double angle,double lift) {
            d.PushTransform(new TranslateTransform(0,-lift));
            d.PushTransform(new RotateTransform(right?-angle:angle,right?306:231,656));
            if(right)Flip(d);
            d.DrawGeometry(skin,line,thigh);
            if(right)d.Pop();
            (right?legR:legL).Draw(d);
            d.Pop();d.Pop();
        }
        void Costume(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(r.Hips,.56*r.BodyY));
            d.PushTransform(new RotateTransform(r.Skirt*.73,269,598));
            belt.Rotate(d,233,604,.65*r.HairL);
            Flip(d);belt.Rotate(d,233,604,.65*r.HairR);d.Pop();
            d.DrawEllipse(dressBlue,line,new Point(269,617),51,20);
            dress.Draw(d);d.Pop();d.Pop();
            d.PushTransform(new TranslateTransform(r.ChestX,r.BodyY));
            d.PushTransform(new RotateTransform(r.Lean,270,591));
            d.DrawGeometry(dressBlue,null,waist);
            d.DrawGeometry(skin,line,neck);
            torso.Draw(d);
            d.Pop();d.Pop();
        }
        struct Limb {
            public Point Elbow,Hand;
            public double Upper,Fore,Scale;
        }
        static Point Rotate(double x,double y,double degrees) {
            double a=Math.PI*degrees/180.0;
            return new Point(x*Math.Cos(a)-y*Math.Sin(a),x*Math.Sin(a)+y*Math.Cos(a));
        }
        // Two-link inverse kinematics keeps fingers on the snack even as the
        // head and chest move independently. Operate in left-arm space.
        static Limb Solve(Rig r,bool right,Point fish) {
            double sign=right?-1:1;
            double upper=(right?r.UpperR:r.UpperL)*.84;
            double bend=(right?r.ElbowR:r.ElbowL)*.90;
            double sx=218+sign*r.ChestX, sy=525+r.BodyY-sign*r.Lean*.8;
            Point a=Rotate(-19,31,upper),b=Rotate(-47,56,upper+bend);
            var elbow=new Point(sx+a.X,sy+a.Y);
            double hx=elbow.X+b.X,hy=elbow.Y+b.Y;
            double eat=r.Bear, hiss=r.Paw, w=Math.Max(1,eat+hiss);
            eat/=w;hiss/=w;
            double tx=(right?539-fish.X:fish.X)-39+8*r.Snack;
            double ty=fish.Y+29+(right?1:-1)*r.HugRoll*.62;
            double wave=Motion.Wave(r.Phase+(right?.06:0),.24);
            double clawX=158+sign*r.HeadX-9*r.Growl+4*wave;
            double clawY=487+r.HeadY-13*r.Growl+3*wave-sign*r.Roll*1.45;
            double mix=eat+hiss;
            if(mix>.001) {
                // Approach in an arc instead of moving through the torso.
                hx=hx*(1-mix)+tx*eat+clawX*hiss-26*Math.Sin(mix*Math.PI);
                hy=hy*(1-mix)+ty*eat+clawY*hiss;
                double x=hx-sx,y=hy-sy,dist=Math.Max(.01,Math.Sqrt(x*x+y*y));
                double fore=Math.Max(57,Math.Min(75,dist+29));
                double proj=Motion.Limit((dist*dist+39*39-fore*fore)/(2*dist),-39,39);
                double off=Math.Sqrt(Math.Max(0,39*39-proj*proj));
                // Hinge to the outside and below, even when reaching up.
                double ex=sx-36+3*x/60,ey=sy+19;
                if(hy>sy+18) {
                    double f=Motion.Fade(hy-sy,18,70);
                    ex+=(sx+(proj*x-off*y)/dist-ex)*f;
                    ey+=(sy+(proj*y+off*x)/dist-ey)*f;
                }
                elbow.X+=(ex-elbow.X)*mix;elbow.Y+=(ey-elbow.Y)*mix;
                upper=Math.Atan2(elbow.Y-sy,elbow.X-sx)*180/Math.PI-121.5;
            }
            double dx=hx-elbow.X,dy=hy-elbow.Y;
            return new Limb{Elbow=elbow,Hand=new Point(hx,hy),Upper=upper,
                Fore=Math.Atan2(dy,dx)*180/Math.PI-130,Scale=Math.Sqrt(dx*dx+dy*dy)/73.1};
        }
        void Arm(DrawingContext d,Limb l,bool right,Rig r,bool fore) {
            if(right)Flip(d);
            if(!fore) {
                var pin=new Point(225+(right?-r.ChestX:r.ChestX),525+r.BodyY);
                d.DrawLine(armEdge,pin,l.Elbow);
                d.DrawLine(armCore,pin,l.Elbow);
                d.PushTransform(new TranslateTransform(l.Elbow.X-199,l.Elbow.Y-556));
                shoulder.Rotate(d,199,556,l.Upper);d.Pop();
            } else {
                double claw=r.Paw,snack=r.Bear;
                d.DrawEllipse(dressBlue,line,l.Elbow,17,17);
                d.PushTransform(new TranslateTransform(l.Elbow.X,l.Elbow.Y));
                d.PushTransform(new RotateTransform(l.Fore+40));
                d.PushTransform(new ScaleTransform(1,l.Scale));
                d.PushTransform(new RotateTransform(-40));
                d.PushTransform(new TranslateTransform(-199,-556));
                if(claw+snack<.54) {
                    d.PushOpacity(1-Motion.Fade(claw+snack,.22,.54));fingers.Draw(d);d.Pop();
                }
                sleeve.Draw(d);d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
                if(claw>.1)CatProps.Claw(d,l.Hand,claw,r.Growl,right);
            }
            if(right)d.Pop();
        }
        public void Draw(DrawingContext d,Rig r) {
            d.PushTransform(new ScaleTransform(.82,.82));
            d.PushTransform(new TranslateTransform(-269.5,-786));
            Behind(d,r);
            Foot(d,false,r.LegL,r.LiftL);Foot(d,true,r.LegR,r.LiftR);
            var snack=new Point(270+r.HeadX,571+r.HeadY-61*r.Bear-17*r.Bite+r.Snuggle);
            Limb left=Solve(r,false,snack),right=Solve(r,true,snack);
            Arm(d,left,false,r,false);Arm(d,right,true,r,false);
            Costume(d,r);
            Head(d,r);
            Arm(d,left,false,r,true);Arm(d,right,true,r,true);
            if(r.Pout>.05) {
                d.PushTransform(new TranslateTransform(r.HeadX,r.HeadY));
                d.PushTransform(new RotateTransform(r.Roll,270,425));
                CatProps.Hiss(d,r);
                d.Pop();d.Pop();
            }
            if(r.Bear>.045)CatProps.Snack(d,r,snack,left.Hand,new Point(539-right.Hand.X,right.Hand.Y));
            d.Pop();d.Pop();
        }
        public void Rest(DrawingContext d,double t) {
            double breath=Motion.Wave(t,4.77)+.14*Motion.Wave(t+.45,2.385);
            d.PushTransform(new ScaleTransform(1-.004*breath,1+.012*breath));
            d.DrawImage(cushion,new Rect(-284,-364,568,378.67));
            d.Pop();
        }
    }
}
