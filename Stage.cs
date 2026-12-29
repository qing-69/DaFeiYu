using System;
using System.IO;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami
{
    internal static class Art {
        public static readonly Typeface Type = new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Medium,FontStretches.Normal);
        public static SolidColorBrush Ink(string color) {
            var b=new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)); b.Freeze();return b;
        }
        public static Pen Line(Brush b,double w) {
            var p=new Pen(b,w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};p.Freeze();return p;
        }
        public static Geometry Shape(string value) {var g=Geometry.Parse(value);g.Freeze();return g;}
        public static FormattedText Text(string text, double size, Brush color) {
            return new FormattedText(text,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,Type,size,color,1.0);
        }
    }

    internal sealed partial class Atlas
    {
        public readonly BitmapSource[] Frames = new BitmapSource[18];
        // The anchor is below the centre of the torso in each cel.
        public static readonly double[] FootX = {260,260,249,229,218,225, 258,249,245,258,246,244, 263,248,244,262,244,258};
        public static readonly double[] FootY = {499,499,498,495,495,495, 497,499,498,474,485,442, 498,486,498,499,502,499};
        public static readonly double[] Height = {492,492,491,488,488,488, 490,492,490,467,453,342, 489,460,494,490,493,480};
        public Atlas() {
            Load("steps.png",0); Load("moods.png",6); Load("extras.png",12); LoadCat(); LoadClaude(); LoadDragon();
        }
        void Load(string name,int first) {
            using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)) {
                BitmapSource sheet=new PngBitmapDecoder(s,BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.OnLoad).Frames[0];
                if(sheet.Format!=PixelFormats.Bgra32) sheet=new FormatConvertedBitmap(sheet,PixelFormats.Bgra32,null,0);
                var pixels=new byte[512*512*4];
                for(int i=0;i<6;i++) {
                    sheet.CopyPixels(new Int32Rect((i%3)*512,(i/3)*512,512,512),pixels,2048,0);
                    // Discard very faint alpha noise for click-through, then premultiply for WPF.
                    int lo=first==0?91:31,hi=first==0?205:225;
                    for(int j=0;j<pixels.Length;j+=4) {
                        int a=pixels[j+3];
                        a=a<=lo?0:a>=hi?255:(a-lo)*255/(hi-lo);
                        if(a==255) pixels[j+3]=255;
                        else {
                            pixels[j+3]=(byte)a;
                            for(int k=0;k<3;k++)pixels[j+k]=(byte)((pixels[j+k]*a+127)/255);
                        }
                    }
                    var frame=BitmapSource.Create(512,512,96,96,PixelFormats.Pbgra32,null,pixels,2048);
                    frame.Freeze();Frames[first+i]=frame;
                }
            }
        }
    }

    internal sealed class Stage : FrameworkElement
    {
        public const double W=656,H=744, Ground=714;
        public readonly Atlas Artbook;
        public Pose Current;
        public double Time,LookX,LookY;
        public string Line="";
        public double OpacityLine;
        public bool Still;
        static readonly Rect Full=new Rect(0,0,512,512);
        static readonly Brush Shadow=Art.Ink("#19224470"), Shadow2=Art.Ink("#18203B72"),
            Navy=Art.Ink("#233D69"),Heart=Art.Ink("#FF809D"),Pearl=Art.Ink("#FCFEFF"),
            Gold=Art.Ink("#FFCA58"),Blue=Art.Ink("#61BDF4"), Violet=Art.Ink("#947EE3"), 
            Foam=Art.Ink("#62CBF2FF"),Deep=Art.Ink("#4876BC"),Rose=Art.Ink("#F56979");
        static readonly Pen Glint=Art.Line(Pearl,3.0),Inner=Art.Line(Blue,3.5),
            Out=Art.Line(Pearl,11),LineP=Art.Line(Rose,6),GoldLine=Art.Line(Gold,7);
        static readonly Geometry HeartGeo=Art.Shape("M 0,12 C -6,6 -18,-2 -12,-10 -8,-15 -2,-13 0,-8 3,-14 9,-14 12,-10 18,-2 6,6 0,12 Z");
        static readonly Geometry StarGeo=Art.Shape("M0,-17 Q3,-2 13,0 Q3,2 0,17 Q-3,2 -13,0 Q-3,-2 0,-17Z");
        static readonly Geometry NGeo=Art.Shape("M -2,6 L -2,-12 L 12,-16 L 12,-9 L 2,-6 L 2,8 C 1,15 -13,16 -13,9 C -13,5 -7,3 -2,6Z");
        static readonly Geometry Grump=Art.Shape("M -19,-5 Q-5,-4 -5,-19 M 6,-19 Q 4,-4 19,-5 M 19,5 Q5,4 6,19 M -5,19 Q-4,5 -19,5");
        static readonly Geometry Wow=Art.Shape("M -15,-8 L-24,-30 M 2,-9 L7,-34 M 17,-2 L35,-21");
        static readonly Geometry Tip=Art.Shape("M-14,-2 Q-8,2 0,11 Q8,2 14,-2Z");
        static readonly Geometry Zed=Art.Shape("M -10,-10 L 10,-10 L -10,10 L 10,10");
        static readonly Pen Zline=Art.Line(Deep,5);

        static readonly Brush ThinShadow=Art.Ink("#1D284574");
        static readonly Pen BubbleRim=Art.Line(Art.Ink("#CFDCED"),2);
        readonly CatPuppet catBody;
        readonly CatGait catGait;
        readonly ClaudePuppet claudeBody;
        readonly ClaudeGait claudeGait;
        readonly DragonPuppet dragonBody;
        readonly DragonGait dragonGait;
        readonly Lazy<Petrify> statue;
        public CharacterId Character;
        public bool Cat {
            get {return Character==CharacterId.Cat;}
            set {Character=value?CharacterId.Cat:CharacterId.Fish;}
        }
        public bool Claude {get{return Character==CharacterId.Claude;}}
        public bool Dragon {get{return Character==CharacterId.Dragon;}}
        readonly Puppet body;
        readonly Gait gait;
        readonly Repose rest;
        public readonly Rig Skeleton=new Rig();
        public Stage(Atlas atlas) {
            dragonBody=new DragonPuppet(atlas);dragonGait=new DragonGait(atlas);
            claudeBody=new ClaudePuppet(atlas);claudeGait=new ClaudeGait(atlas);
            statue=new Lazy<Petrify>(()=>new Petrify(claudeBody));
            Artbook=atlas;catBody=new CatPuppet(atlas);catGait=new CatGait(atlas);body=new Puppet(atlas);gait=new Gait(atlas);rest=new Repose(atlas);
            RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
            Focusable=false;
        }
        readonly System.Collections.Generic.Dictionary<Act,ImageSource> portraits=new System.Collections.Generic.Dictionary<Act,ImageSource>();
        readonly System.Collections.Generic.Dictionary<Act,ImageSource> claudePortraits=new System.Collections.Generic.Dictionary<Act,ImageSource>();
        readonly System.Collections.Generic.Dictionary<Act,ImageSource> dragonPortraits=new System.Collections.Generic.Dictionary<Act,ImageSource>();
        public ImageSource CatPortrait(Act act) {return Portrait(act,CharacterId.Cat);}
        public ImageSource ClaudePortrait(Act act) {return Portrait(act,CharacterId.Claude);}
        public ImageSource DragonPortrait(Act act) {return Portrait(act,CharacterId.Dragon);}
        public ImageSource RicePortrait() {return Portrait(Act.Rice,CharacterId.Fish);}
        ImageSource Portrait(Act act,CharacterId id) {
            bool claude=id==CharacterId.Claude,dragon=id==CharacterId.Dragon;
            var cache=dragon?dragonPortraits:claude?claudePortraits:portraits;
            ImageSource cached;
            if(cache.TryGetValue(act,out cached))return cached;
            var still=new Rig{Cat=id==CharacterId.Cat,Claude=claude,Dragon=dragon};
            double t=act==Act.Poke?.6:act==Act.Hug?1.9:act==Act.Dance?.43:act==Act.Wake?1.37:.99;
            if(claude&&act==Act.Bow)t=1.95;
            if(dragon&&act==Act.Drool)t=2.3;
            if(dragon&&(act==Act.Pat||act==Act.Poke))t=1.18;
            still.Sample(Motion.Sample(act,t,0,-1,0),t,0,0,false);
            var v=new DrawingVisual();
            RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.Fant);
            using(var d=v.RenderOpen()){
                if(dragon&&act==Act.Poke) {
                    d.PushTransform(new TranslateTransform(70,154));
                    d.PushTransform(new ScaleTransform(.30,.30));
                } else if(dragon&&act==Act.Drool) {
                    // Make the expression legible even in a 44 px menu tile.
                    d.PushTransform(new TranslateTransform(84,273));
                    d.PushTransform(new ScaleTransform(.60,.60));
                } else {
                    d.PushTransform(new TranslateTransform(84,act==Act.Sleep?137:claude&&act==Act.Poke?161:165));
                    d.PushTransform(new ScaleTransform(.31,.31));
                }
                if(act==Act.Rice)body.Draw(d,still);
                else if(dragon) {
                    if(act==Act.Walk) {
                        d.DrawEllipse(Shadow,null,new Point(0,-4),103,10);
                        d.PushTransform(new TranslateTransform(-31,-47));
                        d.PushTransform(new ScaleTransform(.95,.95));
                        dragonGait.Draw(d,.72,1,24);
                        d.Pop();d.Pop();
                    }
                    else if(act==Act.Twirl)dragonGait.Back(d,still);
                    else if(act==Act.Sleep)dragonBody.Rest(d,t);
                    else dragonBody.Draw(d,still);
                }
                else if(claude){
                    if(act==Act.Poke) {
                        d.PushTransform(new ScaleTransform(.95,.95));
                        statue.Value.Draw(d,2);
                        d.Pop();
                    }
                    else if(act==Act.Walk)claudeGait.Draw(d,.19,1);
                    else if(act==Act.Twirl)claudeGait.Back(d,still);
                    else if(act==Act.Sleep)claudeBody.Rest(d,t);
                    else claudeBody.Draw(d,still);
                }
                else if(act==Act.Walk)catGait.Draw(d,.19,1);
                else if(act==Act.Twirl)catGait.Back(d,still);
                else if(act==Act.Sleep)catBody.Rest(d,t);
                else catBody.Draw(d,still);
                d.Pop();d.Pop();
            }
            var icon=new RenderTargetBitmap(168,168,96,96,PixelFormats.Pbgra32);
            icon.Render(v);icon.Freeze();
            return cache[act]=icon;
        }
        protected override void OnRender(DrawingContext d) {
            base.OnRender(d);
            d.PushTransform(new ScaleTransform(ActualWidth/W,ActualHeight/H));
            Paint(d,W/2,Ground,Current,Time,LookX,LookY,Line,OpacityLine,Still);
            d.Pop();
        }
        void Angle(DrawingContext d,Pose p,double yaw,int side) {
            int index=((side%4)+4)%4;
            double a=(yaw-90*side)*Math.PI/180.0;
            d.PushTransform(new ScaleTransform(.40+.60*Math.Cos(a),1));
            d.PushTransform(new TranslateTransform(-19*Math.Sin(a),0));
            if(index==0) {
                if(Dragon)dragonBody.Draw(d,Skeleton);else if(Claude)claudeBody.Draw(d,Skeleton);else if(Cat)catBody.Draw(d,Skeleton);else body.Draw(d,Skeleton);
            } else if(index==2) {
                if(Dragon)dragonGait.Back(d,Skeleton);else if(Claude)claudeGait.Back(d,Skeleton);else if(Cat)catGait.Back(d,Skeleton);else body.Back(d,Skeleton);
            }
            else {
                if(index==3)d.PushTransform(new ScaleTransform(-1,1));
                if(Dragon)dragonGait.Draw(d,p.Phase,Skeleton.Glide,p.Action==Act.Walk?Skeleton.Wing:0,
                    p.Action==Act.Walk?Skeleton.LidL:0);
                else if(Claude)claudeGait.Draw(d,p.Travel,p.Action==Act.Walk?p.Stride:0);
                else if(Cat)catGait.Draw(d,p.Travel,p.Action==Act.Walk?p.Stride:0);
                else gait.Draw(d,p.Travel,p.Action==Act.Walk?p.Stride:0);
                if(index==3)d.Pop();
            }
            d.Pop();d.Pop();
        }
        public void Paint(DrawingContext d,double x,double y,Pose p,double time,double lx,double ly,string text,double opacity,bool still) {
            var r=Skeleton;
            r.Cat=Cat;r.Claude=Claude;r.Dragon=Dragon;
            bool seal=Claude&&p.IsSeal;
            if(Dragon&&(p.Action==Act.Poke||p.Action==Act.Pat))p.Effect=Fx.None;
            if(seal)p.Effect=p.Phase>.09&&p.Phase<.45?Fx.Surprise:Fx.None;
            if(Claude&&(p.Action==Act.Hug||p.Action==Act.RestHug||p.Action==Act.Bow))p.Effect=Fx.None;
            r.Sample(p,time,lx,ly,still);
            bool locked=seal&&p.Phase>=.44&&p.Phase<4.02;
            double h=492-150*r.Bed;
            double k=locked?1:1+Math.Min(0,r.Y)/210;
            double radius=(124+51*r.Bed)*k;
            double offset=locked?0:r.X;
            if(r.Glide>0)d.PushOpacity(1-.36*r.Glide);
            d.DrawEllipse(Shadow,null,new Point(x+offset*.54,y+1),radius,12*k);
            d.DrawEllipse(Shadow2,null,new Point(x+offset*.52,y+1),radius*.78,7*k);
            if(r.Glide>0)d.Pop();
            d.PushTransform(new TranslateTransform(x+offset,y+(locked?0:r.Y)));
            if(locked)statue.Value.Draw(d,p.Phase,p.Action==Act.ReleaseSeal);
            else if(r.Bed<.999) {
                double turn=r.Yaw/90;
                int side=(int)Math.Floor(turn);
                double mix=Motion.Fade(turn-side,.39,.61);
                double veil=1-Motion.Fade(r.Bed,.29,.68);
                // The dragon's train sits at ground level on both sides.
                // Leave space for the outer hem while she curls up.
                d.PushTransform(new TranslateTransform(0,r.Bed*(Dragon?-9:38)));
                d.PushTransform(new RotateTransform(r.TurnBank-(Dragon?8:12)*r.Bed,0,-244));
                if(mix<.999) {
                    d.PushOpacity(veil*(1-mix));Angle(d,p,r.Yaw,side);d.Pop();
                }
                if(mix>.001) {
                    d.PushOpacity(veil*mix);Angle(d,p,r.Yaw,side+1);d.Pop();
                }
                d.Pop();d.Pop();
            }
            if(!locked&&r.Bed>.001) {
                d.PushOpacity(Motion.Fade(r.Bed,.23,.61));
                d.PushTransform(new TranslateTransform(0,-28*(1-r.Bed)));
                if(Dragon)dragonBody.Rest(d,time);else if(Claude)claudeBody.Rest(d,time);else if(Cat)catBody.Rest(d,time);else rest.Draw(d,time);d.Pop();d.Pop();
            }
            d.Pop();
            if(seal&&p.Phase>=SealTiming.Release)Petrify.Release(d,x,y,p.Phase,p.SealOffset);
            if(p.Effect!=Fx.None) {
                d.PushOpacity(r.Effect);
                Effects(d,p,x+r.X,y+r.Y,h);
                d.Pop();
            }
            if(!string.IsNullOrWhiteSpace(text)&&opacity>.001)
                Dialog(d,x,y+Math.Min(-552,r.Y-h-33),text,opacity);
        }
        static void Dialog(DrawingContext d,double x,double y,string text,double a) {
            var label=Art.Text(text,31.5,Navy);
            label.MaxTextWidth=500; label.TextAlignment=TextAlignment.Center;
            double width=Math.Min(546,label.Width+72),height=label.Height+38;
            d.PushOpacity(Motion.Limit(a,0,1)); d.PushTransform(new TranslateTransform(x,y+(1-a)*9));
            d.DrawRoundedRectangle(ThinShadow,null,new Rect(-width/2,-height+6,width,height),27,27);
            d.DrawRoundedRectangle(Pearl,BubbleRim,new Rect(-width/2,-height,width,height),27,27);
            d.DrawGeometry(Pearl,null,Tip);
            d.DrawText(label,new Point(-label.MaxTextWidth/2,-height+17));
            d.Pop();d.Pop();
        }
        static void Effects(DrawingContext d,Pose p,double x,double y,double h) {
            double t=p.Phase;
            if(p.Effect==Fx.Anger||p.Effect==Fx.Surprise) {
                bool anger=p.Effect==Fx.Anger;
                d.PushTransform(new TranslateTransform(x+157,y-h+72));
                d.PushTransform(new RotateTransform(anger?9*Math.Cos(t*14):18));
                var geo=anger?Grump:Wow;
                d.DrawGeometry(null,Out,geo);d.DrawGeometry(null,anger?LineP:GoldLine,geo);
                d.Pop();d.Pop();return;
            }
            bool z=p.Effect==Fx.Zzz;
            int count=z?3:p.Effect==Fx.Bubbles?9:p.Effect==Fx.Stars?7:5;
            for(int j=0;j<count;j++) {
                double phase=(t/(z?2.9:1.34)+(j*1.0/count))%1;
                double side=j%2==0?1:-1;
                double vx=z?-172-phase*69+8*Math.Sin(phase*8):side*(174+(j*39)%78+phase*30);
                double vy=z?-h+39-phase*130:-h+257-((j*73)%156)-phase*198;
                if(p.Effect==Fx.Bubbles)vy+=105;
                double k=(z?.65+.75*phase:.66+.14*(j%5))*(.60+.48*Math.Sin(phase*Math.PI));
                double opacity=Math.Min(1,Math.Sin(phase*Math.PI)*2);
                d.PushOpacity(opacity);
                d.PushTransform(new TranslateTransform(x+vx,y+vy));
                d.PushTransform(new ScaleTransform(k,k));
                d.PushTransform(new RotateTransform(z?-9:side*(11+9*Math.Sin(phase*6))));
                switch(p.Effect) {
                    case Fx.Hearts:d.DrawGeometry(j%3==0?Rose:Heart,Glint,HeartGeo);break;
                    case Fx.Stars:d.DrawGeometry(j%2==0?Gold:Blue,Glint,StarGeo);break;
                    case Fx.Notes:d.DrawGeometry(j%2==0?Violet:Blue,Glint,NGeo);break;
                    case Fx.Bubbles:
                        d.DrawEllipse(Foam,Inner,new Point(),12,12);
                        d.DrawEllipse(Pearl,null,new Point(-4,-5),3,3);
                        break;
                    case Fx.Zzz:d.DrawGeometry(null,Out,Zed);d.DrawGeometry(null,Zline,Zed);break;
                }
                d.Pop();d.Pop();d.Pop();d.Pop();
            }
        }
    }
}
