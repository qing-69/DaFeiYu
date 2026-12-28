using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    // Bake the stopped pose and the stone relief once. During the effect the
    // transition front moves between those two exactly registered surfaces.
    sealed class Petrify {
        const int N=544, Mid=272, Feet=520;
        static readonly Rect Frame=new Rect(-Mid,-Feet,N,N);
        readonly BitmapSource living,stone;
        readonly ImageBrush silhouette;
        static readonly Brush Marble=CatProps.Shade("#CCD2DC","#979EAF","#727B90"),
            Band=CatProps.Shade("#888FA1","#676E81","#424A61"),
            Top=CatProps.Shade("#B6BCCD","#F0F3F8","#C3CBD6"),
            Silver=Art.Ink("#F2F6FF"),Dark=Art.Ink("#43485B"),
            Chip=Art.Ink("#808A9E"),Amber=Art.Ink("#FFB658"),Light=Art.Ink("#FFF2C4");
        static readonly Pen Edge=Art.Line(Dark,2.2),Inlay=Art.Line(Silver,2.1),
            Ice=Art.Line(Art.Ink("#DAF2FBFF"),4),Sun=Art.Line(Light,5),
            Haze=Art.Line(Art.Ink("#65CEE6FF"),17),Shine=Art.Line(Art.Ink("#76FFBC5B"),19);
        static readonly Geometry TopPlane=Art.Shape("M-142,-25 L-106,-37 106,-37 142,-25 113,-17 -113,-17Z"),
            Cornice=Art.Shape("M-142,-25 L-113,-17 113,-17 142,-25 142,-17 114,-8 -114,-8 -142,-17Z"),
            Block=Art.Shape("M-134,-17 L-111,-10 111,-10 134,-17 134,2 111,9 -111,9 -134,2Z"),
            Base=Art.Shape("M-145,3 L-136,-3 -111,4 111,4 136,-3 145,3 145,8 115,16 -115,16 -145,8Z"),
            Engraving=Art.Shape("M-105,-3 H-47 M47,-3 H105 M-135,4 L-112,10 112,10 135,4"),
            Lock=Art.Shape("M-10,-8 V-14 A10,10 0 0 1 10,-14 V-8"),
            Shard=Art.Shape("M-7,-2 L-2,-8 6,-5 8,1 0,7 -6,4Z"),
            Facet=Art.Shape("M-7,-2 L-2,-8 6,-5 1,0Z"),
            Spark=Art.Shape("M0,-15 Q2,-2 11,0 Q2,2 0,15 Q-2,2 -11,0 Q-2,-2 0,-15Z");
        static readonly Geometry Faults=Art.Shape(
            "M-92,-495 L-85,-463 -63,-452 -71,-431 -47,-419 -42,-399 -24,-387 "+
            "M-71,-431 L-86,-428 -105,-409 -120,-414 M-47,-419 L-32,-432 -24,-431 "+
            "M153,-410 L136,-391 144,-378 128,-369 118,-339 104,-335 "+
            "M128,-369 L108,-374 96,-362 M-170,-270 L-137,-250 -142,-235 -122,-216 -129,-192 "+
            "M-142,-235 L-160,-229 -173,-207 M-106,-318 L-89,-308 -94,-292 -79,-283 "+
            "M187,-225 L159,-196 167,-185 143,-172 135,-146 120,-141 M143,-172 L126,-183 118,-178 "+
            "M-78,-38 L-64,-76 -70,-93 -40,-115 -43,-139 -28,-149 "+
            "M-40,-115 L-13,-102 -3,-112 14,-107 M58,-60 L73,-85 64,-106 76,-128 72,-151");
        public Petrify(ClaudePuppet puppet) {
            var rig=new Rig{Claude=true};
            rig.Sample(Motion.Sample(Act.Poke,2,0,0,0),2,0,0,true);
            var v=new DrawingVisual();
            RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.Fant);
            using(var d=v.RenderOpen()) {
                d.PushTransform(new TranslateTransform(Mid,Feet));
                puppet.Draw(d,rig);
                d.Pop();
            }
            var source=new RenderTargetBitmap(N,N,96,96,PixelFormats.Pbgra32);
            source.Render(v);source.Freeze();living=source;
            silhouette=new ImageBrush(living) {
                ViewportUnits=BrushMappingMode.Absolute,Viewport=Frame,Stretch=Stretch.Fill
            };
            silhouette.Freeze();
            var material=Carve(source);
            using(var d=v.RenderOpen()){
                d.PushTransform(new TranslateTransform(Mid,Feet));
                d.DrawImage(material,Frame);
                d.PushOpacityMask(silhouette);
                d.PushTransform(new TranslateTransform(1.5,2));
                d.DrawGeometry(null,Art.Line(Art.Ink("#D9FFFFFF"),2.4),Faults);
                d.Pop();
                d.DrawGeometry(null,Art.Line(Art.Ink("#BE3D4256"),2.7),Faults);
                d.Pop();d.Pop();
            }
            var cast=new RenderTargetBitmap(N,N,96,96,PixelFormats.Pbgra32);
            cast.Render(v);cast.Freeze();stone=cast;
        }

        // Summed areas approximate broad carved volumes and small bevels. The
        // fixed pores are anchored in the material, independent of frame rate.
        static double Box(int[] sums,int x,int y,int r) {
            int a=Math.Max(0,x-r),b=Math.Min(N,x+r+1);
            int c=Math.Max(0,y-r),e=Math.Min(N,y+r+1);
            int w=N+1;
            return (sums[e*w+b]-sums[c*w+b]-sums[e*w+a]+sums[c*w+a])/(double)((b-a)*(e-c));
        }
        static BitmapSource Carve(BitmapSource src) {
            byte[] pixels=new byte[4*N*N];
            src.CopyPixels(pixels,4*N,0);
            var sums=new int[(N+1)*(N+1)];
            for(int y=0;y<N;y++){
                int row=0;
                for(int x=0;x<N;x++) {
                    int j=4*(y*N+x);
                    row+=(pixels[j]*2+pixels[j+1]*5+pixels[j+2]*3+pixels[j+3]*3)/13;
                    sums[(y+1)*(N+1)+x+1]=sums[y*(N+1)+x+1]+row;
                }
            }
            var random=new Random(73);
            for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                int j=4*(y*N+x),alpha=pixels[j+3];
                if(alpha==0)continue;
                double value=(pixels[j]*2+pixels[j+1]*5+pixels[j+2]*3)*25.5/alpha;
                double slope=Box(sums,x+2,y+2,2)-Box(sums,x-2,y-2,2);
                double relief=Box(sums,x+8,y+10,12)-Box(sums,x-8,y-10,12);
                double pore=random.NextDouble();
                double noise=(random.NextDouble()-.5)*27+(pore<.024?-39:pore>.975?28:0);
                double stoneTone=49+.63*value+.32*slope+.24*relief+noise;
                stoneTone+=7*Math.Sin(.063*x+.014*y+2*Math.Sin(.056*y))+(Mid-x)*.066;
                int v=(int)Motion.Limit(stoneTone,45,237);
                pixels[j]=(byte)((v+14)*alpha/255);
                pixels[j+1]=(byte)((v+4)*alpha/255);
                pixels[j+2]=(byte)(v*alpha/255);
            }
            var b=BitmapSource.Create(N,N,96,96,PixelFormats.Pbgra32,null,pixels,4*N);
            b.Freeze();return b;
        }
        static void Pedestal(DrawingContext d,double height){
            if(height<.002)return;
            d.PushOpacity(Math.Min(1,height*3));
            d.PushTransform(new ScaleTransform(.62+.38*height,height));
            d.DrawGeometry(Marble,Edge,Block);
            d.DrawGeometry(Band,Edge,Base);
            d.DrawGeometry(Marble,Edge,Cornice);
            d.DrawGeometry(Top,Edge,TopPlane);
            d.DrawGeometry(null,Inlay,Engraving);
            d.DrawEllipse(Chip,null,new Point(0,-26),64,5);
            d.DrawRoundedRectangle(Band,Edge,new Rect(-32,-21,64,38),7,7);
            d.DrawRoundedRectangle(null,Inlay,new Rect(-28,-17,56,30),5,5);
            d.PushTransform(new TranslateTransform(0,4));
            d.PushTransform(new ScaleTransform(.72,.72));
            d.DrawGeometry(null,Ice,Lock);
            d.DrawRoundedRectangle(Silver,null,new Rect(-16,-10,32,20),4,4);
            d.DrawEllipse(Dark,null,new Point(0,-2),3.5,3.5);
            d.DrawLine(Edge,new Point(0,0),new Point(0,5));
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
        static double Ridge(double x,double y){
            return y+9*Math.Sin(.043*x+y*.027)+5*Math.Cos(.13*x-y*.023)+3*Math.Sin(.43*x);
        }
        void Sweep(DrawingContext d,double progress,bool release) {
            if(progress>=.999){d.DrawImage(stone,Frame);return;}
            d.DrawImage(living,Frame);
            if(progress<=.001)return;
            var part=new StreamGeometry();
            var edge=new StreamGeometry();
            double level=25-progress*554;
            using(var fill=part.Open())
            using(var line=edge.Open()) {
                fill.BeginFigure(new Point(-Mid,20),true,true);
                line.BeginFigure(new Point(-Mid,Ridge(-Mid,level)),false,false);
                for(int x=-Mid;x<=Mid;x+=4){
                    Point p=new Point(x,Ridge(x,level));
                    fill.LineTo(p,false,false);line.LineTo(p,true,true);
                }
                fill.LineTo(new Point(Mid,20),false,false);
            }
            part.Freeze();edge.Freeze();
            d.PushClip(part);d.DrawImage(stone,Frame);d.Pop();
            d.PushOpacityMask(silhouette);
            d.DrawGeometry(null,release?Shine:Haze,edge);
            d.DrawGeometry(null,release?Sun:Ice,edge);
            d.Pop();
        }
        public void Draw(DrawingContext d,double t,bool waking=false) {
            // Reverse both the pedestal and the stone front together, even
            // when the user comes back during the first second of standby.
            double phase=waking?SealTiming.ReversePhase(t):t;
            double rise=Motion.Gate(phase,SealTiming.Rise,.86,3.65,SealTiming.Lowered);
            double cast=Motion.Gate(phase,.49,SealTiming.Frozen,SealTiming.Release,3.94);
            Pedestal(d,rise);
            d.PushTransform(new TranslateTransform(0,-26*rise));
            Sweep(d,cast,t>=3.2);
            d.Pop();
        }
        public static void Release(DrawingContext d,double x,double y,double t,double offset) {
            // Each pair of flakes breaks free as the warm front reaches it.
            for(int i=0;i<22;i++) {
                double f=(i*13%23)/23.0;
                double birth=3.33+.49*f;
                // Don't shed chips from areas that hadn't turned to stone.
                if(birth<SealTiming.Release+offset)continue;
                double u=(t-birth)/.64;
                if(u<=0||u>=1)continue;
                int sign=(i%2==0?1:-1);
                double h=104+365*(1-f);
                double px=x+sign*(105+41*Math.Sin(f*3.14)+u*(66+i%4*18));
                double py=y-h-97*u+181*u*u;
                double k=Math.Sin(Math.PI*u);
                d.PushOpacity(Math.Min(1,2*k));
                d.PushTransform(new TranslateTransform(px,py));
                d.PushTransform(new RotateTransform(sign*(17*i+u*212)));
                double scale=(.69+.18*(i%4))*k;
                d.PushTransform(new ScaleTransform(scale,scale));
                if(i%3==0)d.DrawGeometry(i%2==0?Amber:Light,Inlay,Spark);
                else {
                    d.DrawGeometry(Chip,Edge,Shard);
                    d.DrawGeometry(Top,null,Facet);
                }
                d.Pop();d.Pop();d.Pop();d.Pop();
            }
        }
    }
}
