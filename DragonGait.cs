using System;
using System.Windows;
using System.Windows.Media;

namespace Nami {
    // Side and rear bind coordinates are local to their panels on the turnaround.
    internal sealed class DragonGait {
        const double Scale=.78;
        readonly Part profile,eye,crest,locks,wing,insideLock,scales,wisp,charm,tail,gown,shoulder,sleeve,shoe;
        readonly Part rear,rearCrest,rearHair,rearTail,rearWing,innerBell,outerBell,rearShoes;

        static Brush Gradient(string start,string end) {
            var b=new LinearGradientBrush((Color)ColorConverter.ConvertFromString(start),
                (Color)ColorConverter.ConvertFromString(end),90);
            b.Freeze();return b;
        }
        const string Eye="M70,390 Q75,368 96,372 L117,377 131,387 121,395 111,407 102,419 91,422 Q80,423 79,398Z";
        const string Sole="M110,736 L119,728 128,730 156,731 162,734 Q172,757 165,766 Q161,770 146,768 Q103,775 96,763 Q92,752 105,747Z";
        static readonly Brush Face=Gradient("#FFF9F4","#FDEBE5"),Hair=Gradient("#F0EBF8","#C2B7DC"),
            Lining=Gradient("#D3C9E7","#F5F1FA"),Gown=Gradient("#FFFEFF","#EFE8F7"),
            Skin=Gradient("#D9BEC1","#FFF2E9"),Shade=Art.Ink("#432C244B");
        static readonly Pen Lash=Art.Line(Art.Ink("#542D40"),4.1),
            Seam=Art.Line(Art.Ink("#9787A3"),1.3),Gold=Art.Line(Art.Ink("#D6BF99"),1.4),
            Outline=Art.Line(Art.Ink("#705968"),41),Near=Art.Line(Skin,37),
            Far=Art.Line(Gradient("#BA9DA5","#EBCFCD"),37);
        static readonly Geometry Socket=Art.Shape(Eye),Lid=Art.Shape("M78,397 Q92,411 116,398 L119,395 M112,400 L117,401"),
            Heel=Art.Shape(Sole),
            Roots=Art.Shape("M103,431 L178,333 286,343 309,398 327,480 336,566 Q333,615 234,619 L204,659 164,622 132,588 107,537Z"),
            Curl=Art.Shape("M179,467 Q202,526 253,538 Q286,555 257,586 Q296,574 322,548 Q329,581 294,608 L214,609 161,543Z"),
            WingRoot=Art.Shape("M181,464 Q198,483 264,449 L316,497 Q349,531 348,577 Q311,620 235,604 L190,582Z"),
            Dress=Art.Shape("M119,495 Q132,478 158,489 C157,555 177,616 216,667 Q168,656 141,623 L115,574Z"),
            Pleat=Art.Shape("M139,531 Q142,614 182,657 M147,536 Q164,623 197,663"),
            Yoke=Art.Shape("M119,497 Q128,466 155,476 L164,524 145,537 130,516Z"),
            RearSock=Art.Shape("M212,722 H252 V758 H212Z M270,722 H310 V758 H270Z"),
            RearRoots=Art.Shape("M129,370 H391 L399,542 365,663 310,687 167,684 106,623 108,530Z"),
            Train=Art.Shape("M195,528 H331 L375,683 405,754 360,752 304,742 271,685 225,611Z");

        public DragonGait(Atlas a) {
            var s=a.Dragons[2];
            crest=new Part(s,"M59,169 L131,169 134,194 115,193 125,206 Q109,211 84,232 L72,231 60,218Z");
            profile=new Part(s,"M0,130 H353 V336 L308,336 287,358 Q265,353 239,351 L238,350 Q256,368 296,361 Q280,387 222,374 Q253,428 287,413 Q267,437 220,429 L195,405 193,422 180,432 162,456 170,436 Q151,469 108,481 L124,458 109,466 111,460 Q54,466 32,441 L0,438 V253 L79,230 Q103,214 132,209 L113,195 132,195 130,174 50,162Z");
            eye=new Part(s,Eye);
            locks=new Part(s,"M85,448 L180,367 251,337 278,311 302,294 350,331 400,414 400,637 370,637 Q346,626 324,621 Q304,640 273,620 Q225,631 241,595 L219,579 232,572 217,568 190,547 171,527 166,517 163,493 152,470 129,470 88,510 83,533 71,588 50,591 14,535 75,476 80,466 82,455Z M211,489 Q236,493 251,458 L250,445 267,454 Q353,500 349,580 Q338,546 303,531 Q284,521 284,541 L292,554 293,602 275,602 276,556 275,542 261,545 Q251,520 230,530 L213,499Z");
            insideLock=new Part(a.Dragons[1],"M198,576 Q223,592 244,594 Q208,616 255,644 Q237,676 219,655 L189,642 178,645 Q152,614 198,576Z");
            scales=new Part(s,"M230,636 Q278,639 323,632 Q341,647 342,672 Q289,689 224,669Z");
            wisp=new Part(a.Dragons[1],"M223,507 Q219,561 274,542 Q292,525 298,498 Q302,587 241,619 Q219,627 200,608 Q242,614 263,574 Q208,577 223,507Z");
            wing=new Part(s,"M209,488 Q235,495 252,459 L248,439 266,450 Q361,501 350,590 Q344,547 308,531 Q289,523 285,546 L280,540 Q272,517 258,547 Q250,527 228,530 L210,504Z");
            charm=new Part(s,"M285,539 L294,551 289,560 289,567 294,604 275,604 279,566 277,555 276,549Z");
            tail=new Part(s,"M194,601 L221,586 236,593 Q230,626 269,622 Q296,641 326,622 Q367,620 400,656 V771 H331 L291,743 Q322,741 321,713 Q314,692 258,690 L217,684 194,646Z");
            gown=new Part(s,"M43,740 L25,640 72,584 82,537 Q74,503 123,479 L138,474 126,498 134,520 130,543 Q126,597 149,626 C169,653 179,653 202,645 Q208,652 233,670 L243,679 264,695 291,707 265,726 251,727 290,745 309,760 309,776 184,777 167,751 160,730 134,731 116,724 108,739Z");
            shoulder=new Part(s,"M126,502 Q146,455 162,475 Q168,483 167,500 L163,508 Q152,493 134,519Z");
            sleeve=new Part(s,"M135,514 Q152,485 165,496 L170,515 177,530 Q181,547 202,557 L229,576 Q212,590 183,578 L198,593 190,604 176,604 161,599 150,607 149,590 142,603 Q124,557 135,533Z");
            shoe=new Part(s,"M102,739 L116,725 132,730 159,730 166,741 173,761 165,776 91,778 90,750 100,746Z");

            var b=a.Dragons[1];
            rearCrest=new Part(b,"M249,166 H326 V209 L309,214 299,206 282,198 246,195Z");
            rearShoes=new Part(b,"M207,742 Q233,752 253,749 L255,776 H207Z M268,750 L293,747 313,751 316,778 268,777Z");
            rear=new Part(b,"M76,138 H271 L236,198 Q268,199 309,207 L325,196 329,138 H447 V387 L466,431 464,466 429,451 399,436 390,462 355,503 400,525 430,550 429,584 461,596 487,607 501,778 431,768 409,749 408,738 414,688 384,625 345,605 296,586 272,579 Q265,608 239,616 Q246,637 268,653 L310,673 342,705 361,739 327,758 287,749 254,752 221,748 209,743 199,776 30,782 27,618 87,594 108,570 101,550 136,511 107,479 105,450 119,437 48,472 51,417 90,397Z");
            rearHair=new Part(b,"M208,365 Q221,418 295,457 Q335,502 270,534 Q292,513 242,476 Q220,454 208,365Z");
            rearTail=new Part(b,"M283,558 Q299,575 337,575 L386,602 Q422,626 436,689 Q453,763 368,773 L330,769 312,747 Q356,759 362,733 C368,684 280,674 238,618 Q288,601 283,558Z");
            // The far wingtip falls off the right edge of the original sheet.
            // Both shoulders use the complete left membrane and two free tassels.
            rearWing=new Part(b,"M20,541 Q37,475 121,435 L115,458 Q136,494 176,491 L150,510 144,527 Q127,523 111,542 Q100,509 77,527 L72,525 Q46,500 24,543Z");
            outerBell=new Part(b,"M25,535 L33,552 29,567 36,607 H13 L17,570 16,553Z");
            innerBell=new Part(b,"M75,521 L83,538 81,552 86,588 H64 L69,550 67,536Z");
        }

        // Tuck both feet behind the skirt with a little separation in depth.
        // The ankles trail the body together, never alternating like a step.
        void Foot(DrawingContext d,double lift,double lag,bool far) {
            var mat=Matrix.Identity;
            mat.RotateAt(-lift*((far?9:16)+2*lag),139,744);
            mat.Translate((far?-11:0)+lift*((far?7:22)+3*lag),-lift*(far?4:7));
            var ankle=mat.Transform(new Point(142,743));
            var knee=new Point(132+9*lift,678);
            d.DrawLine(Outline,knee,ankle);
            d.DrawLine(far?Far:Near,knee,ankle);
            d.PushTransform(new MatrixTransform(mat));
            shoe.Draw(d);
            if(far)d.DrawGeometry(Shade,null,Heel);
            d.Pop();
        }
        void Head(DrawingContext d,double t,double swing,double beat,double air,double turnBlink) {
            d.PushTransform(new RotateTransform(-1.62*swing-.8*beat,142,450));
            crest.Rotate(d,84,228,2.6*air+2.25*beat);
            profile.Draw(d);
            double blink=Math.Max(turnBlink,Motion.Blink(t%3.25-1.15));
            if(blink>.001) {
                d.DrawGeometry(Face,null,Socket);
                if(blink<.99) {
                    d.PushTransform(new ScaleTransform(1,1-blink,118,404));
                    eye.Draw(d);d.Pop();
                }
                if(blink>.6) {
                    d.PushOpacity(Motion.Fade(blink,.6,.95));
                    d.DrawGeometry(null,Lash,Lid);d.Pop();
                }
            }
            d.Pop();
        }
        public void Draw(DrawingContext d,double t,double lift,double flap,double turnBlink=0) {
            double air=Math.Sin(t*3.4),lag=Motion.Wave(t-.09,.9);
            double beat=lift*Motion.Wave(t-.08,.54),sway=lift*lag;
            d.PushTransform(new ScaleTransform(Scale,Scale));
            d.PushTransform(new TranslateTransform(-140,-770));
            tail.Rotate(d,229,644,-10*lift-3*air-3.5*sway-1.4*beat);
            d.DrawGeometry(Hair,null,Roots);
            d.DrawGeometry(Lining,null,Curl);
            // Continue the scales and curls under the wing as it lifts.
            d.PushTransform(new TranslateTransform(0,-24));
            d.PushTransform(new ScaleTransform(1.01,1.32,278,633));
            scales.Draw(d);d.Pop();d.Pop();
            d.DrawGeometry(Hair,null,WingRoot);
            d.PushTransform(new TranslateTransform(45,10));
            wisp.Draw(d);d.Pop();
            d.PushTransform(new TranslateTransform(-49,-20));
            wisp.Draw(d);d.Pop();
            d.PushTransform(new TranslateTransform(6,-4));
            insideLock.Rotate(d,191,580,-1.44*air-2*beat);
            d.Pop();
            locks.Rotate(d,262,359,-1.42*air-1.2*beat-2.7*lift);
            // Rotate around the shoulder, then counter-rotate the pendant so
            // gravity keeps the tassel down while the air sweeps it aft.
            double angle=1.6*air*(1-lift)-flap;
            d.PushTransform(new RotateTransform(angle,204,494));
            // In profile the extended wing clears the pale hair silhouette.
            double reach=1+.16*lift+.002*flap,fold=1-.002*flap;
            d.PushTransform(new ScaleTransform(reach,fold,204,494));
            wing.Draw(d);
            d.PushTransform(new ScaleTransform(1/reach,1/fold,285,544));
            charm.Rotate(d,285,544,-angle-11*lift+4*beat+3*sway);
            d.Pop();d.Pop();d.Pop();
            d.PushTransform(new TranslateTransform(-29,0));
            d.PushTransform(new ScaleTransform(-1,1,148,0));
            sleeve.Rotate(d,148,509,7*lift-3*sway);
            d.Pop();d.Pop();
            Foot(d,lift,lag,true);
            Foot(d,lift,lag,false);
            d.PushTransform(new RotateTransform(.77*sway+.32*beat,156,558));
            d.DrawGeometry(Gown,Seam,Dress);
            d.DrawGeometry(null,Gold,Pleat);
            d.DrawGeometry(Skin,null,Yoke);
            gown.Rotate(d,138,534,-2*lift+.8*beat);
            sleeve.Rotate(d,148,509,-12*lift-3*sway-1.6*beat);
            shoulder.Draw(d);
            Head(d,t,sway,beat,air,turnBlink);
            d.Pop();d.Pop();d.Pop();
        }
        void Wing(DrawingContext d,bool right,double flap,double trail) {
            if(right)d.PushTransform(new ScaleTransform(-1,1,260,0));
            d.PushTransform(new RotateTransform(flap,161,498));
            rearWing.Draw(d);
            innerBell.Rotate(d,75,526,-flap+.68*trail);
            outerBell.Rotate(d,25,541,-flap+trail);
            d.Pop();
            if(right)d.Pop();
        }
        public void Back(DrawingContext d,Rig r) {
            d.PushTransform(new ScaleTransform(Scale,Scale));
            d.PushTransform(new TranslateTransform(-260,-771));
            d.DrawGeometry(Skin,null,RearSock);
            rearShoes.Draw(d);
            d.PushTransform(new TranslateTransform(.57*r.Hips,.42*r.BodyY));
            d.PushTransform(new RotateTransform(.62*r.Lean+.21*r.Roll,260,728));
            d.DrawGeometry(Hair,null,RearRoots);
            d.DrawGeometry(Lining,null,Train);
            rearCrest.Rotate(d,307,212,r.Tuft);
            rear.Draw(d);
            double tailAngle=Motion.Limit(.78*r.Tail+.59*r.Fin-3.2,-13,3);
            rearTail.Rotate(d,270,594,tailAngle);
            rearHair.Rotate(d,220,427,.36*r.CurlR);
            Wing(d,false,1.3+.77*r.EarL+.36*r.HairL,r.CurlL);
            Wing(d,true,1.3+.77*r.EarR+.36*r.HairR,r.CurlR);
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
    }
}
