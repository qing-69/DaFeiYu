using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami
{
    // Textured cut-outs use the original artboard as their local bind space.
    // Bake the contour once, so frame updates submit a small texture and one joint matrix.
    sealed class Part
    {
        readonly BitmapSource texture;
        readonly Rect box;
        public Part(Atlas atlas,int cel,string shape):this(atlas.Frames[cel],shape) {}
        public Part(BitmapSource source,string shape) {
            Geometry region=Art.Shape(shape);
            Rect b=region.Bounds;
            int x=Math.Max(0,(int)Math.Floor(b.Left)-2),y=Math.Max(0,(int)Math.Floor(b.Top)-2);
            int w=Math.Min(source.PixelWidth-x,(int)Math.Ceiling(b.Right)-x+2),h=Math.Min(source.PixelHeight-y,(int)Math.Ceiling(b.Bottom)-y+2);
            box=new Rect(x,y,w,h);
            var v=new DrawingVisual();
            using(var d=v.RenderOpen()){
                d.PushTransform(new TranslateTransform(-x,-y));
                d.PushClip(region);
                d.DrawImage(source,new Rect(0,0,source.PixelWidth,source.PixelHeight));
                d.Pop();d.Pop();
            }
            var rt=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
            rt.Render(v);rt.Freeze();texture=rt;
        }
        public void Draw(DrawingContext d) {d.DrawImage(texture,box);}
        public void Rotate(DrawingContext d,double x,double y,double angle) {
            d.PushTransform(new RotateTransform(angle,x,y));Draw(d);d.Pop();
        }
    }
    sealed partial class Puppet
    {
        readonly Part head,antenna,ear,lockL,lockR,flow,tail,fin,blouse,skirt,leg,arm,palm,plush,back;
        readonly Face face;
        static readonly Brush Hair=Gradient("#243360","#415C94","#6D97D3");
        static readonly Brush Navy=Gradient("#172444","#324576","#293669");
        static readonly Brush Sleeve=Gradient("#243161","#35477E","#1D2954");
        static readonly Brush Ivory=Art.Ink("#FCF8F7");
        static readonly Brush Sock=Art.Ink("#F7DFD6");
        static readonly Brush Tail=Gradient("#2F4074","#394E85","#5B73AC");
        static readonly Pen Edge=Art.Line(Art.Ink("#1B2341"),1.5);
        static readonly Pen Soft=Art.Line(Art.Ink("#393557"),1.1);
        static readonly Geometry BackHair=Art.Shape("M162,166 Q260,86 358,166 L369,258 Q389,325 296,335 L206,336 Q124,330 162,166Z");
        static readonly Geometry Body=Art.Shape("M204,266 Q217,229 258,231 Q307,221 318,263 L297,312 217,312Z");
        static readonly Geometry Lace=Art.Shape("M204,318 Q187,308 189,339 L219,332 298,333 330,338 Q334,302 313,315 L290,309 220,309Z");
        static readonly Geometry TailRoot=Art.Shape("M279,396 Q302,422 328,434 Q364,438 391,398 Q371,403 345,379 L335,350Z");
        static readonly Geometry FootCap=Art.Shape("M217,409 L253,409 253,443 218,444Z");
        static readonly Geometry ArmBone=Art.Shape("M-12,-12 Q2,-23 15,-12 C22,3 18,28 17,42 Q4,60 -17,45 C-21,24 -21,-5 -12,-12Z");
        
        static Brush Gradient(string a,string b,string c){
            var g=new LinearGradientBrush();
            g.StartPoint=new Point(0,.2);g.EndPoint=new Point(.9,.8);
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(a),0));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(b),.56));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(c),1));
            g.Freeze();return g;
        }
        public Puppet(Atlas book) {
            face=new Face(book);
            china=MakeBowl(book);
            head=new Part(book,0,"M120,66 L167,65 193,48 210,37 228,33 239,36 244,37 248,46 251,49 256,42 259,34 288,23 391,49 410,145 388,157 372,157 365,166 361,163 360,202 Q356,218 342,223 Q329,229 311,229 Q309,236 300,240 Q260,256 218,241 Q207,237 201,229 Q171,229 158,209 L151,189 147,187 147,152 140,152 114,133Z");
            antenna=new Part(book,0,"M140,0 L272,0 266,32 259,37 Q257,49 248,54 Q250,39 238,37 Q201,29 156,60 L139,55 Z");
            ear=new Part(book,0,"M72,171 L142,141 145,152 Q149,147 155,149 L153,194 153,201 142,205 137,214 101,212 75,201Z");
            flow=new Part(book,2,"M266,164 L356,189 358,204 368,209 431,238 438,369 322,372 Q286,366 293,328 L285,310 269,302Z");
            lockL=new Part(book,0,"M166,212 Q188,212 198,227 C205,256 211,258 193,267 Q181,275 192,288 C163,294 165,269 174,262 Q164,264 170,251 C165,241 164,221 166,212Z");
            lockR=new Part(book,0,"M350,213 Q335,216 320,228 Q320,243 313,252 Q309,259 322,267 Q338,277 326,288 C346,292 355,275 344,263 C353,264 351,254 347,250 Q354,229 350,213Z");
            tail=new Part(book,0,"M304,431 Q353,424 379,396 L400,396 408,389 413,376 437,375 460,462 294,464Z");
            fin=new Part(book,0,"M375,363 L382,359 386,357 389,353 395,350 402,346 411,345 416,334 422,325 435,302 456,300 478,342 466,383 440,385 405,385 389,383Z");
            blouse=new Part(book,0,"M210,248 L237,252 258,254 285,251 311,246 313,262 304,289 298,306 294,318 228,316 224,306 214,291 208,267Z");
            skirt=new Part(book,6,"M99,387 L152,352 182,333 219,323 226,314 295,314 301,324 332,338 370,361 391,393 384,426 311,442 298,435 Q259,441 218,435 L182,440 120,433Z");
            leg=new Part(book,0,"M217,435 L219,435 Q232,437 252,435 L253,445 258,463 258,493 257,508 205,508Z");
            arm=new Part(book,0,"M196,291 Q213,289 214,311 L207,321 Q203,339 190,339 Q188,341 184,345 L180,353 172,353 Q158,365 151,361 L154,355 Q131,360 132,351 Q132,348 141,345 L155,336 155,329 160,322 165,321 Q163,310 171,307 Q187,298 196,291Z");
            palm=new Part(book,7,"M157,227 Q159,222 164,227 L177,242 Q180,234 186.7,235.6 L184.5,251 Q199,258 199,271 Q197,285 178,287 Q165,285 162,268 L163,266 155,264 144,265 Q141,259 154,256 L142,252 Q137,248 143,246 L155,248 145,240 Q143,232 151,235 L162,242Z");
            plush=new Part(book,10,"M176,322 Q183,280 224,278 Q259,275 280,310 Q295,337 307,329 Q301,316 311,305 Q320,308 322,319 Q337,313 344,320 Q343,335 320,338 Q317,351 301,361 L302,379 296,386 253,386 219,387 188,387 179,371 186,353 193,353 Q172,344 176,322Z");
            back=new Part(book,2,"M0,0 H512 V512 H0Z");
        }

        // Chain order: hip -> waist -> shoulder -> elbow -> wrist. Angles are local.
        void Limb(DrawingContext d,double upper,double bend,double hand,bool right,bool tip) {
            if(right)d.PushTransform(new ScaleTransform(-1,1,259.5,0));
            d.PushTransform(new RotateTransform(upper,211,267));
            if(!tip) {
                d.PushTransform(new TranslateTransform(211,267));
                d.PushTransform(new RotateTransform(20)); d.DrawGeometry(Sleeve,Edge,ArmBone); d.Pop();d.Pop();
            } else {
                d.DrawEllipse(Sleeve,Soft,new Point(196,305),17.8,16.7);
                d.PushTransform(new RotateTransform(bend,196,305));
                arm.Draw(d);
                if(hand>.01) {
                    // The fingers unfold from behind the frilled cuff.
                    d.PushTransform(new TranslateTransform(166,343));
                    d.PushTransform(new RotateTransform(-92));
                    d.PushTransform(new ScaleTransform(.85,.85*hand));
                    d.PushTransform(new TranslateTransform(-180,-272));palm.Draw(d);
                    d.Pop();d.Pop();d.Pop();d.Pop();
                }
                d.Pop();
            }
            d.Pop();
            if(right)d.Pop();
        }
        void Foot(DrawingContext d,bool right,double outAngle,double lift,double shift) {
            if(right)d.PushTransform(new ScaleTransform(-1,1,259.5,0));
            d.PushTransform(new TranslateTransform(shift,-lift));
            d.PushTransform(new RotateTransform(outAngle,235,420));
            d.DrawGeometry(Sock,Soft,FootCap);leg.Draw(d);
            d.Pop();d.Pop();if(right)d.Pop();
        }
        void Rear(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(r.Hips*.68,r.BodyY*.56));
            d.PushTransform(new RotateTransform(r.Tail,320,422));
            d.DrawEllipse(Tail,null,new Point(420,380),7,6);
            d.DrawGeometry(Tail,Edge,TailRoot);
            tail.Draw(d);fin.Rotate(d,420,381,r.Fin);
            d.Pop();d.Pop();
            d.PushTransform(new TranslateTransform(r.HeadX*.69,r.HeadY*.78));
            d.PushTransform(new RotateTransform(r.Roll*.78,260,191));
            d.DrawGeometry(Hair,null,BackHair);
            for(int i=0;i<2;i++) {
                if(i==0)d.PushTransform(new ScaleTransform(-1,1,259.5,0));
                d.PushTransform(new TranslateTransform(10,-13));
                flow.Rotate(d,326,182,i==1?r.HairR:r.HairL);
                d.Pop();if(i==0)d.Pop();
            }
            d.Pop();d.Pop();
        }
        void Head(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(r.HeadX,r.HeadY));
            d.PushTransform(new RotateTransform(r.Roll,260,195));
            d.DrawEllipse(Hair,null,new Point(357,184),13,24);ear.Rotate(d,149,172,r.EarL);
            d.PushTransform(new ScaleTransform(-1,1,256,0));
            ear.Rotate(d,149,172,r.EarR);
            d.Pop();
            lockL.Rotate(d,188,226,r.CurlL);
            lockR.Rotate(d,333,226,r.CurlR);
            head.Draw(d);
            antenna.Rotate(d,252,44,r.Tuft);
            face.Draw(d,r.GazeX,r.GazeY,r.LidL,r.LidR,r.Happy,r.Pout,r.Wow,r.Mouth,r.Blush);
            RiceGrain(d,r);
            d.Pop();d.Pop();
        }
        public void Draw(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(-260,-499));
            Rear(d,r);
            Foot(d,false,r.LegL,r.LiftL,r.SlideL);
            Foot(d,true,r.LegR,r.LiftR,r.SlideR);
            d.PushTransform(new TranslateTransform(r.Hips,r.BodyY*.58));
            d.PushTransform(new RotateTransform(r.Skirt,260,317));
            d.DrawGeometry(Ivory,Soft,Lace);
            d.PushTransform(new TranslateTransform(0,-6));skirt.Draw(d);d.Pop();d.Pop();d.Pop();
            d.PushTransform(new TranslateTransform(r.ChestX,r.BodyY)); 
            d.PushTransform(new RotateTransform(r.Lean,260,302));
            d.DrawGeometry(Navy,Edge,Body);
            var bowl=Carry(r);
            RiceArm(d,r,bowl,false,false);
            RiceArm(d,r,bowl,true,false);
            blouse.Draw(d);
            d.Pop();d.Pop();
            Head(d,r);
            d.PushTransform(new TranslateTransform(r.ChestX,r.BodyY));
            d.PushTransform(new RotateTransform(r.Lean,260,302));
            RiceArm(d,r,bowl,false,true);
            RiceArm(d,r,bowl,true,true);
            DrawRice(d,r,bowl);
            if(r.Bear>.006) {
                d.PushTransform(new TranslateTransform(11,11-47*r.Bear+r.Snuggle));
                d.PushTransform(new RotateTransform(r.HugRoll,245,333));
                d.PushOpacity(Math.Min(1,r.Bear*3));
                d.PushTransform(new ScaleTransform(.44+.56*r.Bear,.44+.56*r.Bear,248,350));
                plush.Draw(d);
                d.Pop();d.Pop();d.Pop();d.Pop();
            }
            d.Pop();d.Pop();d.Pop();
        }
        public void Back(DrawingContext d,Rig r) {
            d.PushTransform(new TranslateTransform(-249,-498));
            back.Rotate(d,249,493,r.Lean*.64);d.Pop();
        }
    }
}
