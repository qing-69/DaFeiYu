using System;
using System.Windows;
using System.Windows.Media;
namespace Nami {
    sealed class ClaudeProps {
        readonly Part cover,cord,cup;
        static readonly Brush leather=CatProps.Shade("#895338","#532D24","#3E231E"),
            gilt=CatProps.Shade("#D37E32","#FFCD7E","#B45E28"),
            paper=CatProps.Shade("#FFFDEF","#FFF0CF","#F4CA8B"),
            pink=CatProps.Shade("#FFFDF5","#FFEFE0","#F6C2A7"),
            shade=Art.Ink("#37864B2F"),steam=Art.Ink("#EDFDFBF9");
        static readonly Pen pageRule=Art.Line(Art.Ink("#A3C68855"),1.55);
        static readonly Pen rim=Art.Line(Art.Ink("#46261D"),2.8),gold=Art.Line(gilt,1.9),
            pageEdge=Art.Line(Art.Ink("#A16839"),1.55),handEdge=Art.Line(Art.Ink("#713F31"),2.25),
            fold=Art.Line(Art.Ink("#D89074"),1.5),vapor=Art.Line(steam,4.2),
            vaporShade=Art.Line(Art.Ink("#35B8744C"),6.5);
        static readonly Geometry leftPages=Art.Shape("M-99,-50 Q-36,-78 0,-36 L0,64 -99,48Z"),
            pageLines=Art.Shape("M-94,-49 Q-39,-70 -1,-35 M-92,-47 Q-44,-65 -3,-34"),
            flap=Art.Shape("M-107,-51 L-2,-36 -2,68 -107,51Z"),
            foil=Art.Shape("M-100,-43 L-10,-30 -10,60 -100,45Z"),
            finger=Art.Shape("M-10,-13 Q-9,-22 -4,-23 Q0,-24 2,-17 L8,-19 Q18,-22 17,-14 Q26,-12 20,-5 Q27,-2 18,4 Q19,10 9,13 Q-3,18 -11,11 Q-19,2 -10,-13Z"),
            creases=Art.Shape("M17,-14 L8,-11 M20,-5 L10,-3 M18,4 L10,6"),
            mist=Art.Shape("M0,0 C-16,-18 20,-22 0,-46"),
            handle=Art.Shape("M-14,-4 C-15,-11 -3,-18 5,-15 Q16,-13 16,-2 Q17,10 5,11 Q-3,17 -12,10 Q-18,4 -14,-4Z"),
            knuckle=Art.Shape("M-13,-3 Q-8,-4 -3,-6 M-13,4 L-3,1"),
            palm=Art.Shape("M-15,0 Q-12,-13 -3,-13 L22,-10 Q30,-5 22,-2 Q30,1 19,6 L8,12 Q-10,20 -15,0Z");
        // The whole dish is visible during a sip. Draw it independently of
        // the cup photograph so the orange blossoms continue around the well.
        static readonly Drawing saucer=MakeSaucer();
        static Drawing MakeSaucer() {
            var dish=new DrawingGroup();
            var center=new Point(190,223);
            var glaze=CatProps.Shade("#EAC6B2","#FFFAEE","#FFF2D9");
            var edge=Art.Line(Art.Ink("#71412F"),4.2);
            var glint=Art.Line(Art.Ink("#FFFFFC"),4);
            var flower=CatProps.Shade("#EC9854","#E47C3D","#C65126");
            var petal=Art.Shape("M0,-2 C-4,-4 -13,-16 -5,-23 Q-2,-25 0,-22 Q7,-25 8,-18 Q9,-9 0,-2Z");
            var leaves=Art.Shape("M-14,-18 Q-33,-17 -35,-6 Q-21,-7 -14,-18Z M-14,16 Q-18,31 -36,28 Q-27,18 -14,16Z M14,14 Q30,11 33,22 Q20,23 14,14Z");
            using(var d=dish.Open()) {
                // Curved underlip, fine gilding, and a recessed seat for the foot.
                d.DrawGeometry(CatProps.Shade("#FFF0D9","#E2AC85","#F8DBBF"),edge,
                    Art.Shape("M26,223 C26,316 354,316 354,223Z"));
                d.DrawEllipse(glaze,edge,center,164,61);
                d.DrawEllipse(null,Art.Line(gilt,3.8),center,153,54);
                d.DrawEllipse(CatProps.Shade("#E5BC9F","#FCEADA","#FFFCF1"),
                    Art.Line(Art.Ink("#E4AC7B"),2.3),new Point(190,228),78,28);
                d.DrawEllipse(glaze,glint,new Point(190,231),63,20);
                for(int side=-1;side<=1;side+=2) {
                    d.PushTransform(new TranslateTransform(190+side*111,227));
                    d.PushTransform(new ScaleTransform(side,.77));
                    d.DrawGeometry(gilt,null,leaves);
                    for(int i=0;i<5;i++) {
                        d.PushTransform(new RotateTransform(14+72*i));
                        d.DrawGeometry(flower,null,petal);
                        d.Pop();
                    }
                    d.DrawEllipse(Art.Ink("#FFDB83"),null,new Point(),5,5);
                    d.Pop();d.Pop();
                }
                d.DrawGeometry(null,glint,Art.Shape("M72,190 Q96,179 137,174 M161,172 L173,171 M247,269 Q273,266 287,260"));
            }
            dish.Freeze();
            return dish;
        }
        public ClaudeProps(Atlas a) {
            cover=new Part(a.Book,"M91,43 L284,2 375,261 163,312Z");
            cord=new Part(a.Book,"M66,138 L77,175 111,318 51,346 24,161Z");
            cup=new Part(a.Cup,"F0 M60,84 C49,23 306,10 307,74 L305,100 C349,48 417,119 282,196 L266,207 Q257,223 239,231 C244,265 123,265 133,231 Q83,217 60,84Z M311,128 C321,76 383,116 298,172 L283,172 295,132 Q304,135 311,128Z");
        }
        public struct Grip {
            public Point Left,Right,At,Rim;
            public double Scale,Tilt,Roll,Open;
        }
        static Point Offset(Point p,double angle,double x,double y) {
            double a=angle*Math.PI/180;
            return new Point(p.X+x*Math.Cos(a)-y*Math.Sin(a),p.Y+x*Math.Sin(a)+y*Math.Cos(a));
        }
        public static Grip Target(Rig r) {
            Grip g=new Grip();
            if(r.Bear>=r.Tea) {
                g.At=new Point(249+r.ChestX,575-41*r.Bear+r.BodyY+1.7*r.Snuggle);
                g.Roll=r.Roll*.38-3*r.TurnPage;
                g.Scale=.85+.15*Motion.Fade(r.Bear,.35,.87);
                g.Open=.43+.57*Motion.Fade(r.Bear,.57,1);
                double x=(61+30*g.Open)*g.Scale;
                g.Left=Offset(g.At,g.Roll,-x,14*g.Scale);
                g.Right=Offset(g.At,g.Roll,x-25*r.TurnPage,g.Scale*14-43*r.TurnPage);
            }else{
                g.At=new Point(243+r.ChestX,589+r.BodyY-32*r.Tea+1.4*r.Snuggle);
                g.Scale=.80+.20*Motion.Fade(r.Tea,.33,.86);
                g.Tilt=-13*r.Sip;
                Point lip=Offset(new Point(243+r.HeadX,398+r.HeadY),r.Roll,0,47);
                g.Rim=new Point(g.At.X+(lip.X+6-g.At.X)*r.Sip,
                    g.At.Y-66*g.Scale+(lip.Y+5-g.At.Y+66*g.Scale)*r.Sip);
                g.Left=Offset(g.At,0,-36*g.Scale,25*g.Scale);
                g.Right=Offset(g.Rim,g.Tilt,56*g.Scale,26*g.Scale);
            }
            return g;
        }
        static void Hand(DrawingContext d,Point at,Geometry fingers,double k,bool mirror) {
            d.PushTransform(new TranslateTransform(at.X,at.Y));
            d.PushTransform(new ScaleTransform(mirror?-k:k,k));
            d.DrawGeometry(pink,handEdge,fingers);
            if(fingers==finger)d.DrawGeometry(null,fold,creases);
            if(fingers==handle)d.DrawGeometry(null,fold,knuckle);
            d.Pop();d.Pop();
        }
        void Book(DrawingContext d,Rig r,Grip g){
            d.PushTransform(new TranslateTransform(g.At.X,g.At.Y));
            d.PushTransform(new RotateTransform(g.Roll));
            d.PushTransform(new ScaleTransform(g.Scale,g.Scale));
            d.PushTransform(new ScaleTransform(g.Open,1));
            for(int i=0;i<2;i++) {
                if(i==1)d.PushTransform(new ScaleTransform(-1,1));
                d.DrawGeometry(paper,pageEdge,leftPages);
                d.DrawGeometry(null,gold,pageLines);
                if(i==1)d.Pop();
            }
            // A single leaf bends out above the binding. Its leading edge travels
            // across the spine while the reader's hand and eyes follow it.
            if(r.Page>.002&&r.Page<.999&&r.TurnPage>.1) {
                double k=r.Page,raise=Math.Sin(Math.PI*k);
                double edge=94*Math.Cos(k*Math.PI);
                Point tip=new Point(edge,-51-28*raise);
                var leaf=new StreamGeometry();
                using(var c=leaf.Open()){
                    c.BeginFigure(new Point(0,-36),true,true);
                    c.QuadraticBezierTo(new Point(.39*edge+23*raise,-75-24*raise),tip,true,false);
                    c.LineTo(new Point(edge*.76,21),true,false);
                    c.LineTo(new Point(0,57),true,false);
                }
                leaf.Freeze();d.DrawGeometry(paper,pageEdge,leaf);
                d.PushClip(leaf);
                for(int j=0;j<4;j++) {
                    double y=tip.Y+6+j*4;
                    d.DrawLine(pageRule,new Point(edge*.17,y+2),new Point(edge*.88,y));
                }
                d.Pop();
            }
            for(int i=0;i<2;i++) {
                if(i==1)d.PushTransform(new ScaleTransform(-1,1));
                d.DrawGeometry(leather,rim,flap);
                // Rectify the photographed cover, then hinge it toward the reader.
                d.PushClip(flap);
                d.PushTransform(new TranslateTransform(-108,-51));
                d.PushTransform(new MatrixTransform(.482,.142,-.15,.36,0,0));
                d.PushTransform(new TranslateTransform(-91,-43));
                cover.Draw(d);d.Pop();d.Pop();d.Pop();d.Pop();
                d.DrawGeometry(null,gold,foil);
                if(i==1)d.Pop();
            }
            d.DrawRoundedRectangle(leather,rim,new Rect(-7,-38,14,108),5,5);
            for(int i=0;i<3;i++)d.DrawLine(gold,new Point(-6,-29+44*i),new Point(6,-29+44*i));
            d.Pop();
            d.PushTransform(new TranslateTransform(-12,55));
            d.PushTransform(new RotateTransform(5*r.Snuggle-r.HugRoll));
            d.PushTransform(new ScaleTransform(.33,.33));
            d.PushTransform(new TranslateTransform(-66,-141));
            cord.Draw(d);
            d.Pop();d.Pop();d.Pop();d.Pop();
            d.Pop();d.Pop();d.Pop();
            double hands=Motion.Fade(r.Bear,.33,.64);
            Hand(d,g.Left,finger,hands,false);Hand(d,g.Right,finger,hands,true);
        }
        void Tea(DrawingContext d,Rig r,Grip g) {
            double k=.425*g.Scale;
            d.PushTransform(new TranslateTransform(g.At.X,g.At.Y));
            d.PushTransform(new ScaleTransform(k,k));
            d.PushTransform(new TranslateTransform(-190,-236));
            d.DrawDrawing(saucer);
            d.PushOpacity(1-r.Sip);
            d.DrawEllipse(shade,null,new Point(193,238),66,21);
            d.Pop();
            d.Pop();d.Pop();d.Pop();
            d.PushTransform(new TranslateTransform(g.Rim.X,g.Rim.Y));
            d.PushTransform(new RotateTransform(g.Tilt));
            d.PushTransform(new ScaleTransform(k,k));
            d.PushTransform(new TranslateTransform(-184,-80));
            cup.Draw(d);
            d.Pop();d.Pop();d.Pop();d.Pop();
            double hands=Motion.Fade(r.Tea,.33,.63);
            Hand(d,g.Left,palm,hands,false);Hand(d,g.Right,handle,hands,false);
            for(int i=0;i<3;i++){
                double t=(r.Phase*.86+i/3.0)%1;
                double alpha=g.Scale*Math.Sin(Math.PI*t)*(.88-.61*r.Sip);
                d.PushOpacity(alpha);
                d.PushTransform(new TranslateTransform(g.Rim.X-36+i*19-15*t+4*Math.Sin(7*t),g.Rim.Y-3-t*32));
                d.PushTransform(new ScaleTransform(.74,.52+.48*t));
                d.DrawGeometry(null,vaporShade,mist);d.DrawGeometry(null,vapor,mist);
                d.Pop();d.Pop();d.Pop();
            }
        }
        public void Draw(DrawingContext d,Rig r,Grip g) {
            double opacity=Motion.Fade(Math.Max(r.Bear,r.Tea),.45,.76);
            if(opacity<.001)return;
            d.PushOpacity(opacity);
            if(r.Bear>=r.Tea)Book(d,r,g);else Tea(d,r,g);
            d.Pop();
        }
    }
}
