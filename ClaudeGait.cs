using System;
using System.Windows;
using System.Windows.Media;

namespace Nami {
    // The profile and rear drawings share a baseline. Their pivots are in the
    // coordinates of the turnaround, before conversion to the stage scale.
    internal sealed class ClaudeGait {
        const double Scale=488.0/594, Cycle=.80, Contact=.55, Distance=222*Cycle/Scale;
        readonly Part head,eye,flow,lining,farFlow,coat,pleat,cape,sleeve,cuff,shoe;
        readonly Part rear,rearCurl,rearShoes;
        static Brush Gradient(string top,string bottom) {
            var b=new LinearGradientBrush((Color)ColorConverter.ConvertFromString(top),
                (Color)ColorConverter.ConvertFromString(bottom),90);
            b.Freeze();return b;
        }
        const string Socket="M87,393 Q91,368 110,369 L119,362 124,368 Q134,376 150,382 L148,392 144,401 139,414 130,426 Q111,431 97,424 L94,400Z";
        static readonly Brush Face=Gradient("#F8E9DE","#FBEFE1"),Iris=Art.Ink("#482623"),
            Hair=Gradient("#8D3A2C","#C45F43"),Silk=Gradient("#E6CBBE","#FFFBF1"),
            Satin=Gradient("#C7AC9B","#FFFCF3"),Copper=Gradient("#BF704D","#D5865E"),
            Shade=Art.Ink("#343B1D1A"),Sash=Gradient("#392A25","#48372F"),
            SleeveShade=Gradient("#766C4B42","#1AA06752"),
            Stocking=Gradient("#BB9080","#F9E8D8"),FarStocking=Gradient("#956D61","#DEC8BA");
        static readonly Pen Lash=Art.Line(Iris,4.4),Seam=Art.Line(Art.Ink("#835440"),1.5),
            Trim=Art.Line(Art.Ink("#CF9D69"),1.6),
            Rim=Art.Line(Art.Ink("#4C3027"),41),NearLeg=Art.Line(Stocking,37),FarLeg=Art.Line(FarStocking,37);
        static readonly Geometry Blink=Art.Shape(Socket),
            Lid=Art.Shape("M93,403 Q111,416 136,404 L141,399 M132,405 L139,405"),
            Fringe=Art.Shape("M145,379 Q157,377 157,384 Q154,390 149,395Z"),
            UnderHair=Art.Shape("M110,444 L187,352 297,316 345,345 347,409 315,461 339,621 Q356,674 326,698 L298,704 234,614 177,553 76,637 56,660 81,589 89,537 118,475Z"),
            Shoulder=Art.Shape("M156,532 Q188,494 221,523 Q209,544 211,559 L178,570 159,561Z"),
            Belt=Art.Shape("M150,553 Q179,568 211,549 L215,562 Q180,577 154,570Z"),
            Drape=Art.Shape("M160,568 L211,559 Q216,587 249,618 L244,628 178,609Z"),
            ShoeShade=Art.Shape("M155,726 L201,725 Q204,737 199,760 L189,760 Q168,766 146,762 Q141,753 151,747Z"),
            BackSock=Art.Shape("M206,702 L252,702 251,741 210,740Z M277,702 L324,702 321,740 278,741Z");

        public ClaudeGait(Atlas a) {
            var s=a.Claudes[2];
            head=new Part(s,"M1,145 H368 V344 L358,342 Q356,377 361,414 L345,404 310,385 Q307,430 324,457 L291,431 295,455 282,446 Q274,465 279,492 L256,483 239,463 229,469 216,451 209,481 194,477 187,468 152,455 150,470 Q122,475 98,474 L1,473Z");
            eye=new Part(s,Socket);
            farFlow=new Part(s,"M22,566 L83,463 113,448 147,460 135,490 106,514 97,535 105,540 100,562 89,594 52,665 23,657Z M57,574 Q51,596 60,612 Q33,602 57,574 M63,588 Q68,596 75,600 Q70,611 64,604Z");
            flow=new Part(s,"M193,461 Q217,454 229,439 L229,459 247,460 247,475 278,474 277,442 301,436 309,393 318,371 315,339 332,317 359,341 427,379 426,741 284,739 294,709 310,700 295,674 293,665 Q274,638 244,608 Q257,585 248,566 Q241,552 241,541 Q234,511 198,480Z");
            // Continue the inner waves behind the arm and long skirt. The extra
            // overlap is exposed as the outer locks trail each step.
            lining=new Part(s,"M211,462 L228,462 238,479 280,479 338,466 375,542 362,663 Q354,686 328,693 L308,670 251,602 254,556 227,500Z");
            coat=new Part(s,"M103,474 Q142,469 161,457 L185,438 192,455 188,468 195,471 191,478 Q208,492 212,502 L229,521 229,533 Q197,502 166,548 L173,558 170,570 189,581 181,590 Q208,613 226,616 L242,616 246,613 295,665 282,667 308,700 290,713 241,730 211,732 210,726 196,728 183,724 169,727 162,725 146,729 136,728 115,731 34,725 39,672 51,662 57,659 88,591 84,580 95,564 92,547 105,537 102,532 108,518 114,503 136,486 139,474Z");
            pleat=new Part(s,"M176,610 L238,610 246,624 179,625Z");
            cape=new Part(s,"M157,543 Q171,487 198,486 Q219,500 228,521 L229,531 Q214,517 194,524 Q179,530 165,549 L159,556Z");
            sleeve=new Part(s,"M166,542 Q183,522 208,520 Q220,519 225,533 Q246,544 231,561 L204,583 Q178,583 172,567 L169,552Z");
            cuff=new Part(s,"M189,595 Q186,571 203,561 Q221,547 236,560 Q253,565 241,581 Q253,605 231,609 L222,608 213,600 209,607 204,605 202,596Z");
            shoe=new Part(s,"M154,728 L172,724 185,728 201,725 204,735 202,750 199,763 184,763 178,766 143,766 Q142,754 151,746Z");

            var b=a.Claudes[1];
            // Rebuild the cropped outer curl from the unobstructed left side.
            // The cut runs behind the right sleeve and along the skirt edge.
            rearCurl=new Part(b,"M0,476 H62 L91,469 104,483 118,486 128,510 140,525 154,546 153,584 131,609 116,627 111,644 126,665 105,691 0,701Z");
            rear=new Part(b,"M0,145 H460 V476 L435,488 Q423,502 406,521 L396,535 389,561 390,583 418,612 429,635 423,654 435,689 451,720 389,736 324,729 306,727 287,729 254,733 228,728 205,730 109,740 0,701Z");
            rearShoes=new Part(b,"M205,725 Q235,729 256,730 L258,771 203,771Z M275,730 Q296,728 324,725 L325,771 274,771Z");
        }

        // Contact follows the desktop velocity exactly. The return arc matches
        // it at both ends, rolling the sole from the toes back onto the heel.
        void Foot(DrawingContext d,double phase,double weight,double bob,bool far) {
            double x,roll,pivot,lift=0;
            if(phase<Contact) {
                double q=phase/Contact;
                x=(phase-.5*Contact)*Distance;
                roll=10*(1-Motion.Smooth(q/.19))-19*Motion.Smooth((q-.66)/.34);
                pivot=q<.4?194:153;
            } else {
                double q=(phase-Contact)/(1-Contact),u=Motion.Smooth(q);
                double h=Math.Sin(Math.PI*q);
                x=(.5*Contact+(1-Contact)*q-u)*Distance;
                roll=-19+29*u-14*h*h*(1-u);
                lift=17*h*h;
                pivot=153+41*u;
            }
            var m=Matrix.Identity;
            m.RotateAt(roll*weight,pivot,764);
            m.Translate(x*weight-(far?17:0)*(1-weight),-lift*weight);
            var ankle=m.Transform(new Point(178,738));
            var knee=new Point(172+.34*x*weight,685+bob);
            d.DrawLine(Rim,knee,ankle);d.DrawLine(far?FarLeg:NearLeg,knee,ankle);
            d.PushTransform(new MatrixTransform(m));
            shoe.Draw(d);
            if(far)d.DrawGeometry(Shade,null,ShoeShade);
            d.Pop();
        }
        void Arm(DrawingContext d,double swing,double bend,bool far) {
            if(far) {
                d.PushTransform(new TranslateTransform(-62,-2));
                d.PushTransform(new ScaleTransform(-1,1,192,0));
            }
            d.PushTransform(new RotateTransform(swing,192,530));
            sleeve.Draw(d);
            cuff.Rotate(d,212,567,bend);
            d.Pop();
            if(far){d.Pop();d.Pop();}
        }
        public void Draw(DrawingContext d,double t,double amount) {
            double f=t/Cycle;f-=Math.Floor(f);
            double a=f*2*Math.PI,s=amount,swing=s*Math.Cos(a-.12),sway=s*Math.Sin(a-.23);
            double bob=s*(1+5.3*Math.Cos(2*a-.47)),beat=s*Math.Sin(2*a-.64),breeze=Math.Sin(3.7*t);
            d.PushTransform(new ScaleTransform(Scale,Scale));
            d.PushTransform(new TranslateTransform(-175,-764));
            d.PushTransform(new TranslateTransform(0,bob));
            d.DrawGeometry(Hair,null,UnderHair);
            d.PushTransform(new ScaleTransform(1.51,1.08,357,520));
            lining.Draw(d);d.Pop();
            farFlow.Rotate(d,120,468,.86*breeze-1.25*beat+.7*sway);
            flow.Rotate(d,328,355,-1.65*s-1.06*breeze-1.65*beat);
            Arm(d,7-30*swing,5*sway,true);
            d.Pop();
            Foot(d,(f+.5)%1,s,bob,true);
            Foot(d,f,s,bob,false);
            d.PushTransform(new TranslateTransform(0,bob));
            d.PushTransform(new RotateTransform(.9*sway+.8*beat,170,564));
            d.DrawGeometry(Silk,Seam,Shoulder);
            d.DrawGeometry(Satin,Seam,Drape);
            // Continue the fabric beneath the moving hand using the adjacent fold.
            d.PushClip(Drape);
            d.PushTransform(new TranslateTransform(205,593));
            d.PushTransform(new MatrixTransform(1.18,0,2.27,3.2,0,0));
            d.PushTransform(new TranslateTransform(-205,-616));
            pleat.Draw(d);d.Pop();d.Pop();d.Pop();d.Pop();
            d.DrawGeometry(SleeveShade,null,Drape);
            d.DrawGeometry(Sash,Trim,Belt);
            coat.Draw(d);
            Arm(d,14*s-30*swing,6*sway,false);
            cape.Draw(d);
            d.PushTransform(new RotateTransform(-1.36*sway-.88*beat,173,453));
            head.Draw(d);
            double blink=Motion.Blink(t%3.24-1.09);
            if(blink>.001) {
                d.DrawGeometry(Copper,null,Fringe);
                d.DrawGeometry(Face,null,Blink);
                if(blink<.99) {
                    d.PushTransform(new ScaleTransform(1,1-blink,114,409));
                    eye.Draw(d);d.Pop();
                }
                if(blink>.60) {
                    d.PushOpacity(Motion.Fade(blink,.60,.92));
                    d.DrawGeometry(null,Lash,Lid);d.Pop();
                }
            }
            d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
        }
        public void Back(DrawingContext d,Rig r) {
            d.PushTransform(new ScaleTransform(Scale,Scale));
            d.PushTransform(new TranslateTransform(-265,-763));
            d.DrawGeometry(Stocking,null,BackSock);
            rearShoes.Draw(d);
            d.PushTransform(new TranslateTransform(.43*r.Hips,.48*r.BodyY));
            d.PushTransform(new RotateTransform(.66*r.Lean+.31*r.Roll,265,728));
            d.PushTransform(new ScaleTransform(-1,1.115,265,636));
            rearCurl.Rotate(d,110,476,.31*r.HairR);
            d.Pop();
            rear.Draw(d);
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
    }
}
