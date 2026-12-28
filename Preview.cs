using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Nami {
    internal class Preview {
        static Atlas atlas;
        static Stage stage;
        static byte[] Icon(int n) {
            var canvas=new DrawingVisual();
            RenderOptions.SetBitmapScalingMode(canvas,BitmapScalingMode.Fant);
            using(var d=canvas.RenderOpen()) {
                d.PushTransform(new ScaleTransform(n/320.0,n/320.0));
                d.PushClip(new EllipseGeometry(new Point(160,160),157,157));
                d.DrawRectangle(Art.Ink("#DDF6FF"),null,new Rect(0,0,320,320));
                d.DrawImage(atlas.Frames[(int)Cel.Front],new Rect(-143,-22,598,598));
                d.Pop();
                d.DrawEllipse(null,Art.Line(Brushes.White,6),new Point(160,160),156,156);
                d.Pop();
            }
            var b=new RenderTargetBitmap(n,n,96,96,PixelFormats.Pbgra32);b.Render(canvas);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(b));
            using(var m=new MemoryStream()) {encoder.Save(m);return m.ToArray();}
        }
        static void MakeIcon() {
            int[] sizes={16,24,32,48,64,128,256};
            using(var w=new BinaryWriter(File.Create("blue.ico"))) {
                w.Write((short)0);w.Write((short)1);w.Write((short)sizes.Length);
                int offset=6+16*sizes.Length;
                byte[][] pngs=new byte[sizes.Length][];
                for(int i=0;i<sizes.Length;i++) {
                    byte[] data=pngs[i]=Icon(sizes[i]);
                    w.Write((byte)sizes[i]);w.Write((byte)sizes[i]);w.Write((short)0);w.Write((short)1);w.Write((short)32);
                    w.Write(data.Length);w.Write(offset);offset+=data.Length;
                }
                foreach(var png in pngs)w.Write(png);
            }
        }

        // The cursor below belongs to the demonstration only. Gaze and gestures
        // use the same rig, motion curves and baked layers as the desktop program.
        static double Ease(double time,double a,double b){return Motion.Fade(time,a,b);}
        static readonly Geometry CursorShape=Art.Shape("M0,0 L1,22 7,16 13,26 17,24 11,14 20,14Z");
        static readonly Brush Cobalt=Art.Ink("#29476C");
        static readonly Pen Edge=Art.Line(Brushes.White,2);
        static readonly Pen Pulse=Art.Line(Art.Ink("#6597D1"),2.6);
        static void MouseDemo(DrawingContext d,Point cursor,double time) {
            double a=Motion.Gate(time,.16,.44,3.33,3.60);
            if(a<.002)return;
            d.PushTransform(new TranslateTransform(cursor.X,cursor.Y));
            d.PushOpacity(a);
            double click=Ease(time,3.12,3.52);
            if(click>0) {
                d.PushOpacity(1-click);
                d.DrawEllipse(null,Pulse,new Point(),click*28,click*28);d.Pop();
            }
            d.DrawGeometry(Cobalt,Edge,CursorShape);
            d.Pop();d.Pop();
        }
        static void Animation(double time,out Pose pose,out double x,out Point cursor,out double lx,out double ly,out string line,out double opacity) {
            x=260;line="";opacity=0;double t;Act act;
            double mx=122+258*Ease(time,.49,1.82)-117*Ease(time,2.32,3.10);
            double my=192-92*Ease(time,.58,1.72)+62*Ease(time,1.67,2.21)-52*Ease(time,2.42,3.08);
            cursor=new Point(mx,my);
            double track=Motion.Gate(time,.18,.56,3.0,3.52);
            lx=track*Motion.Limit((mx-x)/109,-1,1);
            ly=track*Motion.Limit((my-169)/77,-1,1);
            if(time<3.12){act=Act.Idle;t=time;}
            else if(time<5.6){act=Act.Pat;t=time-3.12;}
            else if(time<8.0){act=Act.Greet;t=time-5.60;line="嗨，我是大肥鱼！";opacity=Motion.Gate(t,.06,.31,1.72,2.14);}
            else if(time<11.75){act=Act.Walk;t=time-8;}
            else if(time<16.7){act=Act.Dance;t=time-11.75;}
            else{act=Act.Idle;t=time-16.70;}
            pose=Motion.Sample(act,t,Motion.Blink(time-.83)+Motion.Blink(time-2.65),-1,0);pose.Voice=opacity*Motion.Gate(t,.08,.25,1.17,1.34);
            if(act==Act.Walk) {
                double speed=1.875;
                if(t>speed){pose.Direction=1;t=2*speed-t;}
                // Center the out-and-back demonstration within the narrow preview.
                t=Math.Min(t,1.56);
                speed=1.56;
                double ramp=.37,rem=speed-t;
                double u=t<ramp?t*t/(2*ramp):rem<ramp?speed-ramp-rem*rem/(2*ramp):t-ramp*.5;
                x-=u*.47*222;
                pose.Stride=Motion.Limit(Math.Min(t,rem)/ramp,0,1);
                pose.Travel=pose.Direction>0?speed-ramp-u:u;
            }
        }
        static readonly Brush Sky=Art.Ink("#E3F1FD"), Water=Art.Ink("#C7E3FA"), White=Art.Ink("#F7FBFF"),Rim=Art.Ink("#F2F9FF");
        static readonly Geometry Sea=Art.Shape("M-1,268 Q69,244 160,272 T347,268 Q453,236 525,269 L525,365 -1,365Z");
        static readonly Geometry Beach=Art.Shape("M-1,287 Q95,266 192,293 Q320,320 413,283 Q475,263 525,280 L525,365 -1,365Z");
        static readonly Geometry Shine=Art.Shape("M 0,-12 Q1,-1 9,0 Q1,1 0,12 Q-1,1 -9,0 Q-1,-1 0,-12Z");
        static void DrawBackdrop(DrawingContext d) {
            d.DrawRectangle(Sky,null,new Rect(0,0,520,360));
            d.DrawGeometry(Water,null,Sea); d.DrawGeometry(Rim,null,Beach);
            double[] sx={73,444,121,408}; double[] sy={109,184,194,79};
            for(int j=0;j<4;j++) {
                d.PushTransform(new TranslateTransform(sx[j],sy[j]));d.DrawGeometry(White,null,Shine);d.Pop();
                d.DrawEllipse(White,null,new Point(sx[j]+13,sy[j]-11),2.5,2.5);
            }
            var pen=Art.Line(White,2.8);
            d.DrawEllipse(null,pen,new Point(57,222),12,12);
            d.DrawEllipse(null,pen,new Point(75,203),5,5);
            d.DrawEllipse(null,pen,new Point(456,113),9,9);
            d.DrawEllipse(null,pen,new Point(469,94),4,4);
        }
        static void Save(BitmapSource src,string name) {
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(src));
            using(var fs=File.Create(name+".png"))enc.Save(fs);
        }
        static void Render() {
            using(var cap=new Capture("大肥鱼桌宠-动作预览.gif",520,360,4)) {
                for(int i=0;i<420;i++) {
                    double time=.04*i;
                    Pose p;double x,lx,ly,opacity;Point cursor;string line;
                    Animation(time,out p,out x,out cursor,out lx,out ly,out line,out opacity);
                    var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.Fant);
                    using(var d=v.RenderOpen()) {
                        d.PushTransform(new ScaleTransform(2,2));DrawBackdrop(d);
                        d.PushTransform(new TranslateTransform(x,325));
                        d.PushTransform(new ScaleTransform(.47,.47));
                        stage.Paint(d,0,0,p,time,lx,ly,line,opacity,false);
                        d.Pop();d.Pop();MouseDemo(d,cursor,time);d.Pop();
                    }
                    var rt=new RenderTargetBitmap(1040,720,96,96,PixelFormats.Pbgra32);rt.Render(v);
                    var small=new TransformedBitmap(rt,new ScaleTransform(.5,.5));
                    if(i%21==0)Save(small,"demo"+i);
                    cap.AddFrame(small);
                }
            }
        }
        static void CenterText(DrawingContext d,string text,double size,Brush brush,double cx,double cy) {
            var label=Art.Text(text,size,brush);
            d.DrawText(label,new Point(cx-label.Width/2,cy-label.Height/2));
        }
        // Shortened illustration of two independent idle periods. The executable
        // renders only the one pose selected on entry.
        static void RenderStandby() {
            var bStage=new Stage(atlas);
            var rule=Art.Line(Art.Ink("#9CBEDD"),1.0);
            var accent=Art.Ink("#4A61A5");
            using(var capture=new Capture("大肥鱼桌宠-自动待机.gif",520,360,4)){
                for(int i=0;i<225;i++){
                    double seconds=i*.04;
                    var v=new DrawingVisual();
                    RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.Fant);
                    using(var d=v.RenderOpen()) {
                        d.PushTransform(new ScaleTransform(2,2));DrawBackdrop(d);
                        d.DrawLine(rule,new Point(260,100),new Point(260,286));
                        d.DrawRoundedRectangle(White,null,new Rect(90,16,340,40),20,20);
                        bool returned=seconds>=5.58;
                        CenterText(d,returned?"再次使用键鼠，恢复正常动作":"空闲 5 分钟后，随机选一种待机动作",16,Cobalt,260,35);
                        for(int side=0;side<2;side++) {
                            double cx=side==0?137:383;
                            Act a=Act.Idle;double t=seconds;
                            if(seconds>=.82&&!returned) {
                                a=side==0?Act.RestHug:Act.RestSleep;t=seconds-.82;
                            } else if(returned) {
                                a=side==0?Act.ReleaseHug:Act.Wake;
                                t=seconds-5.58;
                                if(t>Motion.Duration(a)){t-=Motion.Duration(a);a=Act.Idle;}
                            }
                            Pose p=Motion.Sample(a,t,Motion.Blink(seconds-.21)+Motion.Blink(seconds-8.39),0,0);
                            d.PushTransform(new TranslateTransform(cx,298)); d.PushTransform(new ScaleTransform(.426,.426));
                            (side==0?stage:bStage).Paint(d,0,0,p,seconds,0,0,"",0,false);
                            d.Pop();d.Pop();
                            CenterText(d,returned?(side==0?"放下小鲸鱼":"醒来伸懒腰"):(side==0?"抱小鲸":"打个盹"),14,accent,cx,328);
                        }
                        double pointer=Motion.Gate(seconds,5.42,5.81,6.60,7.02);
                        if(pointer>.01) {
                            d.PushOpacity(pointer);
                            d.PushTransform(new TranslateTransform(228+46*Ease(seconds,5.5,6.28),146-36*Ease(seconds,5.5,6.28)));
                            d.DrawGeometry(Cobalt,Edge,CursorShape);d.Pop();d.Pop();
                        }
                        d.Pop();
                    }
                    var rt=new RenderTargetBitmap(1040,720,96,96,PixelFormats.Pbgra32);rt.Render(v);
                    var small=new TransformedBitmap(rt,new ScaleTransform(.5,.5));
                    if(i==38||i==99||i==153||i==171||i==214)Save(small,"idle"+i);
                    capture.AddFrame(small);
                }
            }
        }
        // Render the pet itself through the same stage as the desktop window.
        // Only the backdrop and demonstration cursor are preview-only.
        static void CatBackdrop(DrawingContext d) {
            d.DrawRectangle(Art.Ink("#ECEBFF"),null,new Rect(0,0,480,400));
            var mist=Art.Ink("#DCDFFE");
            d.DrawGeometry(mist,null,Art.Shape("M0,289 Q73,264 165,302 T362,286 Q413,263 480,288 V400 H0Z"));
            d.DrawGeometry(Art.Ink("#F9F8FF"),null,Art.Shape("M0,319 Q72,293 185,321 Q269,344 355,317 Q430,293 480,316 V400 H0Z"));
            double[] xx={55,96,152,393,425,386,62,419},yy={129,86,62,83,146,209,239,269};
            for(int i=0;i<xx.Length;i++) {
                d.PushTransform(new TranslateTransform(xx[i],yy[i]));
                double k=i%2==0?1.15:.62;
                d.PushTransform(new ScaleTransform(k,k));
                d.DrawGeometry(i==1||i==5?Art.Ink("#FFCD80"):Brushes.White,null,Shine);
                d.DrawEllipse(Brushes.White,null,new Point(12,-9),2.6,2.6);
                d.Pop();d.Pop();
            }
        }
        static void CatCursor(DrawingContext d,double t,double x,double y) {
            double a=Motion.Gate(t,-.67,-.42,.16,.43);
            if(a<.001)return;
            double arrive=Motion.Fade(t,-.65,-.02);
            d.PushOpacity(a);
            d.PushTransform(new TranslateTransform(x+(1-arrive)*88,y+(1-arrive)*42));
            if(t>0){
                double k=Motion.Fade(t,0,.38);
                d.PushOpacity(1-k);
                d.DrawEllipse(null,Pulse,new Point(),29*k,29*k);d.Pop();
            }
            d.DrawGeometry(Cobalt,Edge,CursorShape);
            d.Pop();d.Pop();
        }
        static void RenderCat() {
            stage.Cat=true;
            using(var capture=new Capture("hajimi.gif",480,400,4)){
                for(int i=0;i<480;i++) {
                    double s=.04*i,t=s,alpha=0;
                    Act a=Act.Idle;string label="";
                    if(s<2.4){
                        a=Act.Greet;label="嗨，我是哈基米！";alpha=Motion.Gate(t,0,.24,1.88,2.34);
                    } else if(s>=2.76&&s<9.36){
                        a=Act.Hug;t=s-2.76;label="咔嚓！小鱼干真香～";alpha=Motion.Gate(t,.18,.42,2.77,3.14);
                    } else if(s>=9.92&&s<12.42){
                        a=Act.Poke;t=s-9.92;label="哈——！不许捏脸！";alpha=Motion.Gate(t,.1,.28,1.8,2.16);
                    } else if(s>=12.86&&s<16.56) {
                        a=Act.RestSleep;t=s-12.86;
                    } else if(s>=16.56&&s<19.01) {
                        a=Act.Wake;t=s-16.56;
                    }
                    var p=Motion.Sample(a,t,Motion.Blink(s-2.40)+Motion.Blink(s-7.35),-1,0);
                    if(a==Act.Greet)p.Voice=alpha*Motion.Gate(t,0,.1,1.54,1.72);
                    var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.Fant);
                    using(var d=v.RenderOpen()) {
                        d.PushTransform(new ScaleTransform(2,2));
                        CatBackdrop(d);
                        d.PushTransform(new TranslateTransform(240,365));
                        d.PushTransform(new ScaleTransform(.532,.532));
                        stage.Paint(d,0,0,p,s,0,0,label,alpha,false);
                        d.Pop();d.Pop();
                        CatCursor(d,s-2.76,246,299);
                        CatCursor(d,s-9.92,267,226);
                        d.Pop();
                    }
                    var rt=new RenderTargetBitmap(960,800,96,96,PixelFormats.Pbgra32);
                    rt.Render(v);
                    var small=new TransformedBitmap(rt,new ScaleTransform(.5,.5));
                    if(i==0||i==21||i==100||i==115||i==263||i==282||i==380||i==450)Save(small,"catPreview"+i);
                    capture.AddFrame(small);
                }
            }
        }
        [STAThread] static void Main(string[] args){
            atlas=new Atlas();stage=new Stage(atlas);
            if(args.Length>0&&args[0]=="cat"){RenderCat();return;}
            if(args.Length>0&&args[0]=="idle"){RenderStandby();return;}
            MakeIcon();
            if(args.Length==0) Render();
        }
    }
}
