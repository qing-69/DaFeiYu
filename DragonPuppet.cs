using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    // Coordinates in the front panel of the supplied turnaround. The wings
    // hinge behind the shoulders and each tassel has its own hanging pivot.
    sealed class DragonPuppet {
        readonly Part head,crest,earring,lockL,lockR,flow,locks,tail,wing,bell,outerBell;
        readonly Part top,gown,leg,arm,cuff,hand,sleeve;
        readonly DragonFace face;
        readonly DragonBaby baby;
        readonly BitmapSource nap;
        static readonly Brush hair=CatProps.Shade("#E8E2F4","#C4B7DC","#E5DDF2"),
            silk=CatProps.Shade("#FFFEFF","#FAF7FF","#CEC2E8"),
            lining=CatProps.Shade("#C3B5E1","#D5CBED","#F8F5FC"),
            skin=CatProps.Shade("#FFF4ED","#FFF2EC","#F7DCD9");
        static readonly Pen seam=Art.Line(Art.Ink("#99839B"),1.5),
            edge=Art.Line(Art.Ink("#907B8A"),37),inner=Art.Line(silk,34);
        static readonly Geometry roots=Art.Shape("M137,370 Q255,320 368,370 C349,486 411,540 366,603 Q343,652 268,651 Q145,649 125,584 Q108,527 137,370Z"),
            tailRoot=Art.Shape("M330,578 Q386,579 436,588 Q481,599 488,639 Q460,630 430,655 L355,650Z"),
            shoulder=Art.Shape("M199,494 Q209,463 234,460 L244,430 279,430 282,459 Q302,458 315,486 L298,514 210,515Z"),
            torso=Art.Shape("M218,487 Q265,460 292,487 L303,546 275,575 219,563 212,529Z"),
            petticoat=Art.Shape("M218,545 L296,544 C337,592 374,641 424,724 Q293,750 87,725 Q159,626 218,545Z"),
            skirt=Art.Shape("M218,547 L294,547 Q314,603 347,674 L318,663 288,570 230,567 193,676 158,676Z"),
            ankle=Art.Shape("M202,712 H245 V750 H204Z"),
            underSleeve=Art.Shape("M151,544 Q195,542 192,562 Q160,640 115,659 Q150,607 142,567Z");

        public DragonPuppet(Atlas a) {
            var f=a.Dragons[0];
            face=new DragonFace(a);baby=new DragonBaby(a);nap=a.Dragons[3];
            // Fringe, horns and knot move with the skull. Isolate the long
            // forelocks so they trail the roll without stretching the eyes.
            head=new Part(f,"M40,131 H185 L197,212 Q244,190 279,204 L257,133 H465 V398 L421,416 448,435 425,427 Q397,420 383,389 L373,384 362,408 Q348,447 311,452 Q322,447 326,431 Q299,449 250,451 Q199,451 185,435 L199,454 Q154,456 136,427 L119,398 110,429 109,408 90,422 67,407Z");
            crest=new Part(f,"M194,213 Q220,165 264,179 L276,194 Q243,174 218,205 L214,220Z");
            earring=new Part(f,"M367,343 L381,348 387,395 383,398 384,437 371,438 370,399 374,394 368,394Z");
            lockL=new Part(f,"M170,447 L193,443 Q204,474 184,490 Q158,505 165,526 L143,540 Q117,536 128,513 C145,482 188,494 170,447Z");
            lockR=new Part(f,"M320,443 L339,434 Q333,468 356,485 Q391,518 360,538 L351,529 Q363,507 330,496 Q299,484 320,443Z");
            tail=new Part(f,"M418,583 C443,612 428,637 401,635 L395,657 Q453,666 456,692 L445,712 432,715 446,741 519,746 519,607 471,605 461,584Z");
            // The back of the hair supplies uninterrupted strands behind the raised arms.
            flow=new Part(a.Dragons[1],"M152,322 H300 L305,492 Q304,514 270,536 L279,557 C282,598 252,621 199,610 Q219,605 222,587 Q165,583 152,551 Q164,582 198,578 Q162,630 121,639 C171,582 134,533 177,502 Q136,539 150,550 Q128,519 184,476 Q159,503 125,476 Q117,466 117,450 Q164,420 152,322Z");
            locks=new Part(f,"M56,611 L96,577 104,583 114,588 119,586 126,595 146,580 Q145,631 103,666 L38,674 38,631Z");
            wing=new Part(f,"M7,546 Q9,488 92,443 L106,435 Q104,463 130,475 L157,485 174,484 158,491 Q124,498 123,518 Q104,517 91,535 Q70,500 62,521 Q34,497 7,546Z");
            bell=new Part(f,"M56,517 L64,516 71,531 68,586 50,586 51,537Z");
            outerBell=new Part(f,"M488,532 L498,527 510,551 509,607 485,605Z");
            top=new Part(f,"M192,496 Q209,458 232,460 L236,456 242,442 276,442 280,457 303,465 318,482 303,501 296,521 303,552 254,589 213,551 216,527 206,505Z");
            gown=new Part(f,"M36,747 L53,720 Q65,711 74,709 L59,696 Q79,665 139,635 L160,630 193,611 205,563 217,538 244,542 299,535 310,549 327,612 381,642 415,657 441,671 458,696 438,713 461,754 405,777 342,765 301,748 312,727 Q282,727 249,733 L206,725 200,746 154,773 60,773Z");
            leg=new Part(f,"M201,728 Q224,724 244,729 L250,751 246,777 197,777Z");
            arm=new Part(f,"M175,521 Q193,511 199,484 L207,488 216,507 202,539 197,552Z");
            cuff=new Part(f,"M115,553 L145,541 Q153,529 168,526 Q187,501 201,540 L192,574 178,590 Q159,618 148,623 Q162,583 145,574 Q137,556 116,561Z");
            sleeve=new Part(f,"M157,535 Q178,510 194,523 Q208,558 174,615 Q144,650 92,663 Q132,627 145,583Z");
            hand=new Part(f,"M114,561 Q136,551 148,577 Q133,593 125,593 L125,585 Q95,587 96,564Z");
        }

        static void Flip(DrawingContext d) {d.PushTransform(new ScaleTransform(-1,1,253,0));}
        void HairAndTail(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(.75*r.Hips,.47*r.BodyY));
            d.PushTransform(new RotateTransform(-2+.64*r.Tail+.36*r.Fin,365,627));
            d.DrawGeometry(silk,seam,tailRoot);tail.Draw(d);
            d.Pop();d.Pop();
            d.PushTransform(new TranslateTransform(.67*r.HeadX,.77*r.HeadY));
            d.PushTransform(new RotateTransform(.42*r.Roll,252,391));
            d.DrawGeometry(hair,null,roots);
            for(int i=0;i<2;i++){
                if(i==1)Flip(d);
                double lag=i==0?r.HairL:-r.HairR;
                d.PushTransform(new RotateTransform(lag*.73,140,438));
                locks.Draw(d);
                d.PushTransform(new TranslateTransform(-23,-21));
                d.PushTransform(new ScaleTransform(.85,1.105));
                flow.Rotate(d,235,428,.31*lag);
                d.Pop();d.Pop();d.Pop();
                if(i==1)d.Pop();
            }
            d.Pop();d.Pop();
        }
        void Wing(DrawingContext d,Rig r,bool right) {
            double lag=right?-r.CurlR:r.CurlL;
            double flap=r.Wing+.22*lag;
            d.PushTransform(new TranslateTransform(.67*r.ChestX,.6*r.BodyY));
            if(right)Flip(d);
            d.PushTransform(new RotateTransform(flap,169,489));
            d.PushTransform(new ScaleTransform(1,1+.003*flap,169,489));
            wing.Draw(d);
            bell.Rotate(d,61,519,.95*lag-.85*flap);
            if(right) {
                Flip(d);
                outerBell.Rotate(d,496,534,flap-1.2*lag);
                d.Pop();
            }
            d.Pop();d.Pop();
            if(right)d.Pop();
            d.Pop();
        }
        void Head(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(r.HeadX,r.HeadY));
            d.PushTransform(new RotateTransform(r.Roll,251,401));
            lockL.Rotate(d,184,450,.73*r.CurlL);
            lockR.Rotate(d,324,448,.73*r.CurlR);
            head.Draw(d);
            crest.Rotate(d,209,214,1.13*r.Tuft);
            earring.Rotate(d,373,344,1.12*r.CurlR-.43*r.Roll);
            face.Draw(d,r);
            d.Pop();d.Pop();
        }
        void Foot(DrawingContext d,bool right,double kick,double lift) {
            if(right)Flip(d);
            d.PushTransform(new TranslateTransform(0,-lift));
            d.PushTransform(new RotateTransform(1.46*kick,224,709));
            d.DrawGeometry(skin,seam,ankle);
            leg.Draw(d);d.Pop();d.Pop();
            if(right)d.Pop();
        }
        void Dress(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(r.ChestX,r.BodyY));
            d.PushTransform(new RotateTransform(r.Lean,254,523));
            d.DrawGeometry(skin,seam,shoulder);
            d.DrawGeometry(silk,seam,torso);
            top.Draw(d);
            d.Pop();d.Pop();
            d.PushTransform(new TranslateTransform(r.Hips,.51*r.BodyY));
            d.PushTransform(new RotateTransform(.54*r.Skirt,253,551));
            d.DrawGeometry(lining,seam,petticoat);
            d.DrawGeometry(silk,null,skirt);
            gown.Draw(d);
            d.Pop();d.Pop();
        }

        static Point Rotate(Point p,double x,double y,double angle) {
            double a=angle*Math.PI/180;
            return new Point(p.X+x*Math.Cos(a)-y*Math.Sin(a),p.Y+x*Math.Sin(a)+y*Math.Cos(a));
        }
        static Point Mix(Point p,Point q,double f){return new Point(p.X+(q.X-p.X)*f,p.Y+(q.Y-p.Y)*f);}
        // A relaxed palm seen from above. Its fingers bend around the hand
        // underneath instead of turning the outward-facing palm upside down.
        static readonly Geometry palm=Art.Shape("M-5,-10 Q4,-15 14,-12 Q20,-17 28,-15 L36,-12 Q42,-8 36,-5 L46,-1 Q52,3 47,7 Q51,14 42,15 Q43,21 33,21 Q24,23 14,17 L-4,10 Q-9,0 -5,-10Z"),
            fingers=Art.Shape("M36,-5 L28,-7 M47,7 L35,3 M42,15 L31,11");
        static readonly Pen handRim=Art.Line(Art.Ink("#987481"),2.1),creases=Art.Line(Art.Ink("#D39B96"),1.65);
        static readonly Brush warmSkin=CatProps.Shade("#FFF8F0","#FFEEE3","#F2CCC9");
        // Work in the mirrored left arm frame. Grip targets are in the egg's
        // local frame and follow it even while it rocks or is being put away.
        void Sleeve(DrawingContext d,Rig r,bool right,DragonEgg.Hold hold,bool front) {
            if(right)Flip(d);
            double side=right?-1:1,upper=(right?r.UpperR:r.UpperL)*.95;
            double fore=upper+(right?r.ElbowR:r.ElbowL)*.92;
            var shoulderPt=new Point(208+side*r.ChestX,487+r.BodyY-side*r.Lean);
            var elbow=Rotate(shoulderPt,-27,49,upper);
            var wrist=Rotate(elbow,-40,37,fore);
            double shy=0;
            if(r.Shy>.001) {
                // Bring the lower hand in first, then rest the other over it.
                // Sweep the forearm in an arc, preserving its length as it
                // passes under the elbow on both the approach and the return.
                shy=Motion.Fade(r.Shy,right?.08:0,right?1:.92)*(1-r.Bear);
                var aim=new Point(224+side*r.ChestX,570+r.BodyY+(right?-9:9)+1.2*Motion.Wave(r.Phase,1.3));
                var joint=new Point(176+side*r.ChestX,541+r.BodyY);
                double bend=Math.Atan2(aim.Y-joint.Y,aim.X-joint.X)*180/Math.PI-137.25;
                elbow=Mix(elbow,joint,shy);
                var arc=Rotate(elbow,-40,37,fore+(bend-fore)*shy);
                wrist=Mix(arc,aim,shy*shy);
            }
            if(r.Bear>.001) {
                var target=right?new Point(506-hold.Right.X,hold.Right.Y):hold.Left;
                elbow=Mix(elbow,new Point(155+side*r.ChestX,550+r.BodyY),r.Bear);
                wrist=Mix(wrist,target,Motion.Fade(r.Bear,.04,.81));
                wrist.Y+=15*Math.Sin(Math.PI*r.Bear);
            }
            if(!front) {
                d.DrawLine(edge,shoulderPt,elbow);d.DrawLine(inner,shoulderPt,elbow);
                d.PushTransform(new TranslateTransform(shoulderPt.X-208,shoulderPt.Y-487));
                arm.Rotate(d,208,487,upper+r.Bear*15);d.Pop();
            } else {
                double dx=wrist.X-elbow.X,dy=wrist.Y-elbow.Y;
                double angle=Math.Atan2(dy,dx)*180/Math.PI-137.25;
                if(angle<-180)angle+=360;
                // The hanging silk lags behind the forearm. Keep it pointing
                // towards the ground even with a lifted hand.
                d.PushTransform(new TranslateTransform(elbow.X-181,elbow.Y-536));
                d.PushTransform(new RotateTransform(.035*angle+.17*r.CurlL,181,536));
                d.PushTransform(new ScaleTransform(1-.0016*Math.Abs(angle),1-.0012*Math.Abs(angle),181,536));
                d.DrawGeometry(silk,seam,underSleeve);sleeve.Draw(d);
                d.Pop();d.Pop();d.Pop();
                d.DrawLine(edge,elbow,wrist);d.DrawLine(inner,elbow,wrist);
                d.PushTransform(new TranslateTransform(elbow.X,elbow.Y));
                d.PushTransform(new RotateTransform(angle));
                double stretch=Math.Max(.37,Math.Sqrt(dx*dx+dy*dy)/54.5);
                d.PushTransform(new RotateTransform(137.25));d.PushTransform(new ScaleTransform(stretch,1));
                d.PushTransform(new RotateTransform(-137.25));d.PushTransform(new TranslateTransform(-181,-536));
                cuff.Draw(d);
                d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
                if(r.Bear<.66) {
                    double fold=Motion.Fade(shy,.32,.55);
                    d.PushOpacity(1-Motion.Fade(r.Bear,.43,.66));
                    double turn=angle+.50*(right?r.CurlR:r.CurlL)*(1-shy)-48*shy;
                    if(fold<1) {
                        if(fold>0)d.PushOpacity(1-fold);
                        d.PushTransform(new TranslateTransform(wrist.X-141,wrist.Y-573));
                        hand.Rotate(d,141,573,turn);d.Pop();
                        if(fold>0)d.Pop();
                    }
                    if(fold>0) {
                        double settle=Motion.Fade(shy,.46,1);
                        d.PushOpacity(fold);
                        d.PushTransform(new TranslateTransform(wrist.X,wrist.Y));
                        d.PushTransform(new RotateTransform((176+turn)*(1-settle)+settle*(right?9:-8)));
                        d.DrawGeometry(warmSkin,handRim,palm);
                        d.DrawGeometry(null,creases,fingers);
                        d.Pop();d.Pop();d.Pop();
                    }
                    d.Pop();
                }
            }
            if(right)d.Pop();
        }

        public void Draw(DrawingContext d,Rig r) {
            d.PushTransform(new ScaleTransform(.78,.78));
            d.PushTransform(new TranslateTransform(-252,-774));
            HairAndTail(d,r);Wing(d,r,false);Wing(d,r,true);
            Foot(d,false,r.LegL,r.LiftL);Foot(d,true,r.LegR,r.LiftR);
            var hold=DragonEgg.Target(r);
            Sleeve(d,r,false,hold,false);Sleeve(d,r,true,hold,false);
            Dress(d,r);Head(d,r);
            Sleeve(d,r,false,hold,true);Sleeve(d,r,true,hold,true);
            DragonEgg.Draw(d,r,hold,baby);
            d.Pop();d.Pop();
        }
        public void Rest(DrawingContext d,double t) {
            double breath=Motion.Wave(t,4.02)+.16*Motion.Wave(t+.16,2.01);
            d.PushTransform(new ScaleTransform(1-.004*breath,1+.013*breath));
            d.DrawImage(nap,new Rect(-261,-341,522,348));
            d.Pop();
        }
    }
}
