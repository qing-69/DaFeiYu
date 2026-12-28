using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    sealed partial class Puppet {
        // These coordinates are in the same chest space as the sleeves.
        // The origin of the bowl is the centre of the rim.
        struct BowlPose {
            public Point At;
            public double Scale,Roll,Reach,Opacity,Height;
            public Point Wrist(bool right) {
                double x=(right?72:-72)*Scale,y=35*Scale;
                double theta=Roll*Math.PI/180;
                return new Point(At.X+x*Math.Cos(theta)-y*Math.Sin(theta),
                                 At.Y+x*Math.Sin(theta)+y*Math.Cos(theta));
            }
        }
        static BowlPose Carry(Rig r) {
            var g=new BowlPose();
            if(r.Rice<.002)return g;
            g.Reach=Motion.Fade(r.Rice,0,.48);
            g.Opacity=Motion.Fade(r.Rice,.41,.67);
            g.Scale=.76+.24*Motion.Fade(r.Rice,.25,.94);
            g.Roll=.25*r.Roll+1.5*Math.Sin(3*r.Phase)*r.RiceLift;
            g.Height=1-.43*r.RiceEaten;
            // Convert the animated lip position from head to chest coordinates.
            var mouth=new Point(259,228);
            mouth=new RotateTransform(r.Roll,260,195).Transform(mouth);
            mouth.Offset(r.HeadX-r.ChestX,r.HeadY-r.BodyY);
            mouth=new RotateTransform(-r.Lean,260,302).Transform(mouth);
            double low=316+39*(1-r.Rice)+.9*r.Snuggle+2*r.RiceChew;
            double high=mouth.Y+45*g.Height-6;
            g.At=new Point(259.5+(mouth.X-259.5)*r.RiceLift,low+(high-low)*r.RiceLift);
            return g;
        }

        // Reuse the very same whale and droplets on the apron under the skirt
        // cut-out in Puppet. Only the blue ink is transferred to the porcelain.
        static BitmapSource ApronWhale(Atlas atlas) {
            const int w=32,h=27;
            var pixels=new byte[w*h*4];
            atlas.Frames[(int)Cel.Smile].CopyPixels(new Int32Rect(269,361,w,h),pixels,w*4,0);
            for(int j=0;j<pixels.Length;j+=4) {
                int red=pixels[j+2];
                int a=(int)Motion.Limit((238-red)*255/166.0,0,255);
                // The apron seam crosses the far lower right of the rectangle.
                if(j/4%w+j/(4*w)>46)a=0;
                pixels[j]=(byte)(132*a/255);
                pixels[j+1]=(byte)(72*a/255);
                pixels[j+2]=(byte)(48*a/255);
                pixels[j+3]=(byte)a;
            }
            var stamp=BitmapSource.Create(w,h,96,96,PixelFormats.Pbgra32,null,pixels,w*4);
            stamp.Freeze();
            return stamp;
        }
        readonly Drawing china;
        static readonly Brush riceSkin=CatProps.Shade("#FFFDF8","#FFEDE3","#F4B7A4");
        static readonly Pen chinaEdge=Art.Line(Art.Ink("#364467"),2.5),
            handEdge=Art.Line(Art.Ink("#824E4A"),1.9),
            fingerFold=Art.Line(Art.Ink("#DB9283"),1.5),
            wisp=Art.Line(Art.Ink("#D4FFFFFF"),3.8),
            wispShade=Art.Line(Art.Ink("#507E9AB5"),5.6);
        static readonly Geometry steamCurl=Art.Shape("M0,0 C-12,-13 12,-20 1,-34"),
            fingers=Art.Shape("M-79,29 Q-76,21 -69,18 Q-63,8 -57,11 Q-53,14 -57,22 L-43,25 C-35,27 -36,33 -42,34 C-33,36 -35,43 -43,43 Q-39,49 -48,51 Q-65,56 -76,45 Q-83,39 -79,29Z"),
            creases=Art.Shape("M-42,34 L-54,32 M-43,43 L-55,41"),
            cuffClip=Art.Shape("M130,270 H234 V366 H193 L154,335 H130Z");
        static Drawing MakeBowl(Atlas atlas) {
            var bowl=new DrawingGroup();
            var porcelain=Gradient("#D3E2F2","#FFFFFF","#BDCDE8");
            var foot=Art.Shape("M-27,56 L-26,69 Q0,76 26,69 L27,56Z");
            var shell=Art.Shape("M-75,0 C-69,84 69,84 75,0 Q0,28 -75,0Z");
            using(var d=bowl.Open()) {
                d.DrawGeometry(porcelain,chinaEdge,foot);
                d.DrawGeometry(null,Art.Line(Art.Ink("#88AACF"),2.5),Art.Shape("M-25,65 Q0,71 25,65"));
                d.DrawGeometry(porcelain,chinaEdge,shell);
                d.DrawGeometry(Art.Ink("#D1FFFFFF"),null,
                    Art.Shape("M-70,5 Q-57,58 -3,58 Q34,56 54,30 Q9,42 -24,26 Q-52,21 -70,5Z"));
                d.DrawGeometry(null,Art.Line(Art.Ink("#F6FBFF"),4),Art.Shape("M-73,2 Q0,31 73,2"));
                d.DrawGeometry(null,Art.Line(Art.Ink("#769DC7"),1.8),Art.Shape("M-71,7 Q0,35 71,7"));
                d.DrawImage(ApronWhale(atlas),new Rect(-23,19,46,39));
            }
            bowl.Freeze();return bowl;
        }
        static readonly Drawing steamedRice=MakeRice();
        static Drawing MakeRice() {
            var pile=new DrawingGroup();
            var outline=Art.Shape("M-70,1 Q-72,-9 -63,-12 Q-65,-20 -56,-22 Q-55,-29 -47,-27 Q-46,-35 -36,-33 Q-33,-41 -24,-38 Q-18,-45 -11,-41 Q-6,-49 1,-44 Q10,-49 15,-41 Q25,-46 30,-37 Q40,-39 44,-31 Q53,-34 55,-24 Q64,-23 63,-15 Q71,-11 70,1 Q0,29 -70,1Z");
            using(var d=pile.Open()) {
                d.DrawGeometry(CatProps.Shade("#FFFFFC","#FFFDF3","#E2E5F4"),
                    Art.Line(Art.Ink("#717791"),2),outline);
                d.PushClip(outline);
                var grain=Art.Shape("M-5,0 C-6,-4 4,-5 5,-1 Q6,3 1,3 Q-4,4 -5,0Z");
                var shadow=Art.Shape("M-5,0 Q-4,4 2,3");
                var crease=Art.Line(Art.Ink("#B9BCC2D8"),1.35);
                var random=new Random(37);
                for(int y=-38;y<=10;y+=9)for(int x=-66;x<=66;x+=13) {
                    double px=x+random.Next(-3,4),py=y+random.Next(-2,3);
                    d.PushTransform(new TranslateTransform(px,py));
                    d.PushTransform(new RotateTransform(random.Next(-65,66)));
                    d.DrawGeometry(Brushes.White,null,grain);
                    if(random.Next(5)!=0)d.DrawGeometry(null,crease,shadow);
                    d.Pop();d.Pop();
                }
                d.Pop();
            }
            pile.Freeze();return pile;
        }

        // Track both wrists from the same rim, rotating and foreshortening
        // the existing textured sleeves as the elbows swing out.
        void RiceArm(DrawingContext d,Rig r,BowlPose g,bool right,bool tip) {
            double upper=right?r.UpperR:r.UpperL, bend=right?r.ElbowR:r.ElbowL;
            if(g.Reach<.001) {
                Limb(d,upper,bend,right?r.HandR:r.HandL,right,tip);
                return;
            }
            Point target=g.Wrist(right);
            if(right){target.X=519-target.X;d.PushTransform(new ScaleTransform(-1,1,259.5,0));}
            var shoulder=new Point(211,267);
            var baseTurn=new RotateTransform(upper,211,267);
            var elbow=baseTurn.Transform(new Point(196,305));
            var wrist=baseTurn.Transform(new RotateTransform(bend,196,305).Transform(new Point(166,343)));
            elbow+=g.Reach*(new Point(176-20*r.RiceLift,306+11*r.RiceLift)-elbow);
            wrist+=g.Reach*(target-wrist);
            if(!tip) {
                Vector bone=elbow-shoulder;
                d.PushTransform(new TranslateTransform(211,267));
                d.PushTransform(new RotateTransform(Math.Atan2(-bone.X,bone.Y)*180/Math.PI));
                d.PushTransform(new ScaleTransform(1,bone.Length/41));
                d.DrawGeometry(Sleeve,Edge,ArmBone);
                d.Pop();d.Pop();d.Pop();
            } else {
                Vector fore=wrist-elbow;
                d.DrawEllipse(Sleeve,Soft,elbow,17.8,16.7);
                d.PushTransform(new TranslateTransform(elbow.X,elbow.Y));
                d.PushTransform(new RotateTransform(Math.Atan2(fore.Y,fore.X)*180/Math.PI));
                d.PushTransform(new ScaleTransform(Math.Max(.38,fore.Length/48.4),1));
                d.PushTransform(new RotateTransform(-128.29));
                d.PushTransform(new TranslateTransform(-196,-305));
                if(g.Opacity>.02)d.PushClip(cuffClip);
                arm.Draw(d);
                if(g.Opacity>.02)d.Pop();
                d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
            }
            if(right)d.Pop();
        }
        void DrawRice(DrawingContext d,Rig r,BowlPose g) {
            if(g.Opacity<.001)return;
            d.PushTransform(new TranslateTransform(g.At.X,g.At.Y));
            d.PushTransform(new RotateTransform(g.Roll));
            d.PushTransform(new ScaleTransform(g.Scale,g.Scale));
            d.PushOpacity(g.Opacity);
            double steam=(1-r.RiceLift)*g.Opacity;
            for(int i=0;i<2;i++) {
                double t=(r.Phase*.81+i*.56)%1;
                d.PushOpacity(.78*steam*Math.Sin(t*Math.PI));
                d.PushTransform(new TranslateTransform((i==0?-48:46)+5*Math.Sin(7*t),-33-22*t));
                d.DrawGeometry(null,wispShade,steamCurl);
                d.DrawGeometry(null,wisp,steamCurl);
                d.Pop();d.Pop();
            }
            d.DrawEllipse(Ivory,chinaEdge,new Point(),75,14);
            d.PushTransform(new ScaleTransform(1,g.Height));
            d.DrawDrawing(steamedRice);
            d.Pop();
            d.DrawDrawing(china);
            d.Pop();
            // Only the bowl fades in. Turn the palms inwards as the cuffs meet
            // its sides; never show both the open hand and the grip at once.
            if(g.Opacity>.02)for(int side=0;side<2;side++) {
                if(side==1)d.PushTransform(new ScaleTransform(-1,1));
                d.PushTransform(new RotateTransform(82*(1-g.Opacity),-72,35));
                d.DrawGeometry(riceSkin,handEdge,fingers);
                d.DrawGeometry(null,fingerFold,creases);
                d.Pop();
                if(side==1)d.Pop();
            }
            d.Pop();d.Pop();d.Pop();
        }
        static void RiceGrain(DrawingContext d,Rig r) {
            if(r.Rice<.01)return;
            double alpha=Motion.Gate(r.Phase,1.86,2.08,4.81,5.05)*r.Rice;
            if(alpha<.001)return;
            d.PushOpacity(alpha);
            d.PushTransform(new TranslateTransform(281,228-2*r.RiceChew));
            d.PushTransform(new RotateTransform(-38));
            d.DrawEllipse(Brushes.White,grainEdge,new Point(),5,3.3);
            d.Pop();d.Pop();d.Pop();
        }
        static readonly Pen grainEdge=Art.Line(Art.Ink("#BD9693"),1.3);
    }
}
