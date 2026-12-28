using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    // All front joints and prop targets use the supplied 510 x 790 bind space.
    sealed class ClaudePuppet {
        readonly Part head,lockL,lockR,earring,trail,bow,backLock,
            skirt,leg,blouse,upper,forearm,hand,diary;
        readonly ClaudeFace face;
        readonly ClaudeProps props;
        readonly BitmapSource nap;
        static readonly Brush hair=CatProps.Shade("#A84E32","#B05139","#D86D42"),
            silk=CatProps.Shade("#FFFDFA","#FDF1DD","#CC9980"),
            velvet=CatProps.Shade("#543C34","#6C4030","#382B27");
        static readonly Pen ink=Art.Line(Art.Ink("#582E24"),1.55),
            armRim=Art.Line(Art.Ink("#734231"),39),
            armFill=Art.Line(silk,36);
        static readonly Geometry innerLock=Art.Shape("M304,430 Q360,401 414,458 C447,510 433,648 379,655 Q352,673 385,683 Q330,685 316,631Z");
        static readonly Geometry roots=Art.Shape("M120,390 Q267,314 370,403 L442,556 Q430,662 354,662 L152,662 Q66,630 120,390Z");
        static readonly Geometry chest=Art.Shape("M218,463 L278,457 305,523 281,554 208,554 185,523Z");
        static readonly Geometry waist=Art.Shape("M202,526 L297,531 317,582 178,582Z");
        static readonly Geometry boot=Art.Shape("M188,706 H234 L231,741 H191Z");
        public ClaudePuppet(Atlas a){
            var f=a.Claudes[0];
            face=new ClaudeFace(a);props=new ClaudeProps(a);
            nap=a.Claudes[3];
            head=new Part(f,"M30,149 H423 L417,290 388,307 373,352 379,385 Q388,412 361,423 L345,416 327,440 Q297,468 231,471 Q161,474 157,445 L166,445 Q127,442 116,412 Q133,448 161,462 Q141,462 103,449 L96,435 80,468 35,463Z");
            lockL=new Part(f,"M140,440 Q157,451 166,451 C158,481 154,518 178,518 L168,518 180,533 Q148,531 143,503 Q134,479 140,440Z");
            lockR=new Part(f,"M328,420 L352,395 Q356,451 334,486 C324,512 296,539 326,557 L317,555 322,564 C282,549 323,487 328,457Z");
            earring=new Part(f,"M357,420 L365,420 371,450 366,473 359,467 354,436Z");
            trail=new Part(f,"M382,315 L411,314 446,380 443,431 438,463 411,458 407,445 382,448Z");
            bow=new Part(f,"M319,262 L348,212 374,203 405,220 463,309 463,384 437,384 414,350 410,384 385,391 378,354 365,348 364,314 336,299Z");
            // Back hair fills in the area revealed when the sleeves are raised.
            backLock=new Part(a.Claudes[2],"M221,466 L268,473 277,439 309,438 322,391 328,361 352,355 384,381 433,392 438,741 336,736 297,720 308,700 294,680 292,660 272,637 244,610 248,558 233,545 238,530Z");
            skirt=new Part(f,"M80,689 L96,665 107,664 106,650 115,625 163,588 202,535 291,534 314,569 387,648 381,662 398,667 407,692 Q386,730 248,727 Q117,731 77,692Z");
            leg=new Part(f,"M184,721 L237,723 239,772 175,772Z");
            blouse=new Part(f,"M196,491 L223,476 231,462 269,459 278,474 297,483 303,553 273,567 213,558 198,539Z");
            upper=new Part(f,"M167,509 L185,495 205,483 196,532 175,549 169,537Z");
            forearm=new Part(f,"M104,541 L120,540 Q121,521 148,519 L164,524 175,531 182,544 172,550 152,580 146,578 142,591 125,584 124,578Z");
            hand=new Part(f,"M112,551 Q115,568 129,578 Q95,599 83,582 L88,568 Q73,562 94,556Z");
            diary=new Part(f,"M146,599 L172,549 200,559 176,615Z");
        }
        static void Flip(DrawingContext d){d.PushTransform(new ScaleTransform(-1,1,249,0));}
        void Hair(DrawingContext d,Rig r){
            d.PushTransform(new TranslateTransform(.70*r.HeadX,.74*r.HeadY));
            d.PushTransform(new RotateTransform(.55*r.Roll,249,399));
            d.DrawGeometry(hair,null,roots);
            for(int i=0;i<2;i++){
                if(i==1)Flip(d);
                double angle=(i==0?r.HairL:r.HairR)*.73;
                d.DrawGeometry(hair,ink,innerLock);
                d.PushTransform(new TranslateTransform(72,-27));
                backLock.Rotate(d,295,431,angle);
                d.Pop();
                if(i==1)d.Pop();
            }
            d.Pop();d.Pop();
        }
        void Head(DrawingContext d,Rig r){
            d.PushTransform(new TranslateTransform(r.HeadX,r.HeadY));
            d.PushTransform(new RotateTransform(r.Roll,242,407));
            lockL.Rotate(d,149,449,r.CurlL*.77);
            lockR.Rotate(d,343,435,r.CurlR*.72);
            head.Draw(d);
            earring.Rotate(d,361,420,1.9*r.CurlR);
            trail.Rotate(d,392,320,.88*r.Tuft);
            bow.Rotate(d,365,266,.18*r.Tuft);
            face.Draw(d,r);
            d.Pop();d.Pop();
        }
        void Foot(DrawingContext d,bool right,double kick,double lift){
            if(right)Flip(d);
            d.PushTransform(new TranslateTransform(0,-.92*lift));
            d.PushTransform(new RotateTransform(1.46*kick,217,700));
            d.DrawGeometry(silk,ink,boot);leg.Draw(d);
            d.Pop();d.Pop();
            if(right)d.Pop();
        }
        static Point Rotate(Point pivot,double dx,double dy,double degrees){
            double t=Math.PI*degrees/180.0;
            return new Point(pivot.X+dx*Math.Cos(t)-dy*Math.Sin(t),pivot.Y+dy*Math.Cos(t)+dx*Math.Sin(t));
        }
        static Point Mix(Point p,Point q,double a){
            return new Point(p.X+(q.X-p.X)*a,p.Y+(q.Y-p.Y)*a);
        }
        struct Joint {public Point Shoulder,Elbow,Wrist; public double Grip;}
        static Joint Arm(Rig r,bool right,ClaudeProps.Grip g) {
            double sign=right?-1:1;
            var a=new Joint{Shoulder=new Point(198+sign*r.ChestX,501+r.BodyY-sign*.88*r.Lean)};
            double top=(right?r.UpperR:r.UpperL)*.94;
            double fore=top+(right?r.ElbowR:r.ElbowL)*.86;
            a.Elbow=Rotate(a.Shoulder,-31,33,top);
            a.Wrist=Rotate(a.Elbow,-43,30,fore);
            a.Grip=Math.Max(r.Bear,r.Tea);
            if(a.Grip>.001){
                Point target=right?new Point(498-g.Right.X,g.Right.Y):g.Left;
                double fx=r.Bear>=r.Tea?178:right?142:150;
                double fy=r.Bear>=r.Tea?576-(right?21*r.TurnPage:0):right?557-38*r.Sip:548;
                a.Elbow=Mix(a.Elbow,new Point(fx+sign*r.ChestX,fy+r.BodyY),a.Grip);
                a.Wrist=Mix(a.Wrist,target,Motion.Fade(a.Grip,.18,.66));
                a.Wrist.Y+=11*Math.Sin(Motion.Fade(a.Grip,.12,.68)*Math.PI);
            }
            return a;
        }
        void Sleeve(DrawingContext d,Joint a,bool right,bool front) {
            if(right)Flip(d);
            if(!front) {
                d.DrawLine(armRim,a.Shoulder,a.Elbow);
                d.DrawLine(armFill,a.Shoulder,a.Elbow);
                double angle=Math.Atan2(a.Elbow.Y-a.Shoulder.Y,a.Elbow.X-a.Shoulder.X)*180/Math.PI;
                d.PushTransform(new TranslateTransform(a.Shoulder.X-198,a.Shoulder.Y-501));
                upper.Rotate(d,198,501,angle-133.2);d.Pop();
            }else{
                double x=a.Wrist.X-a.Elbow.X,y=a.Wrist.Y-a.Elbow.Y;
                double length=Math.Sqrt(x*x+y*y);
                d.DrawEllipse(silk,null,a.Elbow,17.8,17.8);
                d.PushTransform(new TranslateTransform(a.Elbow.X,a.Elbow.Y));
                d.PushTransform(new RotateTransform(Math.Atan2(y,x)*180/Math.PI));
                d.PushTransform(new ScaleTransform(Math.Max(.28,length/52.4),1));
                d.PushTransform(new RotateTransform(-145.1));
                d.PushTransform(new TranslateTransform(-167,-534));
                if(a.Grip<.65) {
                    d.PushOpacity(1-Motion.Fade(a.Grip,.43,.65));
                    hand.Draw(d);d.Pop();
                }
                forearm.Draw(d);
                d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
            }
            if(right)d.Pop();
        }
        public void Draw(DrawingContext d,Rig r){
            d.PushTransform(new ScaleTransform(.82,.82));
            d.PushTransform(new TranslateTransform(-249,-763));
            Hair(d,r);
            Foot(d,false,r.LegL,r.LiftL);Foot(d,true,r.LegR,r.LiftR);
            var g=ClaudeProps.Target(r);
            var left=Arm(r,false,g);var right=Arm(r,true,g);
            Sleeve(d,left,false,false);Sleeve(d,right,true,false);
            d.PushTransform(new TranslateTransform(r.ChestX,r.BodyY));
            d.PushTransform(new RotateTransform(r.Lean,248,542));
            d.DrawGeometry(silk,null,chest);d.DrawGeometry(velvet,null,waist);blouse.Draw(d);
            d.Pop();d.Pop();
            d.PushTransform(new TranslateTransform(r.Hips,.56*r.BodyY));
            d.PushTransform(new RotateTransform(.59*r.Skirt,249,547));
            skirt.Draw(d);diary.Rotate(d,189,556,.45*r.HairL+.29*r.Skirt);
            d.Pop();d.Pop();
            Head(d,r);
            Sleeve(d,left,false,true);Sleeve(d,right,true,true);
            props.Draw(d,r,g);
            d.Pop();d.Pop();
        }
        public void Rest(DrawingContext d,double t){
            double breath=Motion.Wave(t,4.36)+.14*Motion.Wave(t+.4,2.18);
            d.PushTransform(new ScaleTransform(1-.0035*breath,1+.012*breath));
            d.DrawImage(nap,new Rect(-280,-358,560,373.33));
            d.Pop();
        }
    }
}
