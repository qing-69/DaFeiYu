using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Forms=System.Windows.Forms;
using Pt=System.Windows.Point;
[assembly: AssemblyTitle("大肥鱼桌宠")]
[assembly: AssemblyDescription("大肥鱼桌宠")]
[assembly: AssemblyProduct("大肥鱼桌宠")]
[assembly: AssemblyVersion("2.4.5.0")]

namespace Nami {
    static class Entry {
#if !TEST
        [STAThread] public static void Main() {
            bool first;
            using (var signal=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\Nami_DaFeiYuPet_6542A8",out first)) {
                if(!first){signal.Set();return;}
                var app=new Application {ShutdownMode=ShutdownMode.OnMainWindowClose};
                var live=State.PrepareFolder(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
                var pet=new Pet(new Atlas(),live);
                app.MainWindow=pet;
                var listener=ThreadPool.RegisterWaitForSingleObject(signal,delegate(object state,bool timeout) {
                    if(!app.Dispatcher.HasShutdownStarted)
                        app.Dispatcher.BeginInvoke((Action)delegate {pet.Reveal(true);});
                },null,-1,false);
                try {app.Run(pet);}finally {listener.Unregister(null);}
            }
        }
#endif
    }
    internal sealed partial class Pet:Window {
        internal readonly State Settings;
        internal readonly Stage Scene;
        readonly string directory;
        readonly DispatcherTimer tick=new DispatcherTimer(DispatcherPriority.Render);
        readonly Stopwatch clock=Stopwatch.StartNew();
        readonly Random rng=new Random();
        double Now {get{return clock.Elapsed.TotalSeconds;}}
        double Start, nextAuto, nextWalk, blinkStart, blinkEnd, last, lastLayout, said, visibleFor;
        double sleepPause=-1;
        double lastFrame=-1, nextFrame;
#if TEST
        int animatedFrames;
#endif
        bool hooked;
        double walkDistance, travel, stride;
        void RenderFrame(object sender,EventArgs args) {
            double n=Now;
            if((action==Act.Idle&&!Settings.Motion&&Scene.Line.Length==0)||!IsVisible)return;
            if(StoneHeld&&n<nextIdleCheck)return;
            // Schedule against a running deadline instead of skipping the next
            // display tick when the last frame arrived a millisecond late.
            double period=(Sleeping||Resting)&&n-Start>2.7?1.0/30:1.0/60;
            if(n+.0015<nextFrame)return;
            nextFrame=nextFrame<=n-period?n+period:nextFrame+period;
            Step();
#if TEST
            animatedFrames++;
#endif
        }
        void Clock(bool run) {
            if(run==hooked)return;
            hooked=run;
            if(run){nextFrame=0;CompositionTarget.Rendering+=RenderFrame;tick.Start(); }
            else {CompositionTarget.Rendering-=RenderFrame;tick.Stop();}
        }
        double dx=1,dy=1, speed, walkTime, walkStart, lastCursor, swing, swingSpeed;
        double Unit {get{return Width/Stage.W;}}
        bool pressed,dragging,twice,closing,hovered;
        double hoverStart;
        Pt down,pressedAt,origin;
        Act action;
        internal bool Sleeping { get {return action==Act.Sleep||action==Act.Nap||action==Act.RestSleep;} }
        internal Act SignatureAction {
            get {return Settings.Dragon?Act.Drool:Settings.Character==CharacterId.Fish?Act.Rice:Act.Bow;}
        }
        Palette panel;
        Forms.NotifyIcon tray;
        System.Drawing.Icon trayIcon;
        internal Pet(Atlas atlas,string folder,Func<uint?> idleReader=null) {
            readIdle=idleReader??SessionIdle.Read;
            directory=folder;Settings=State.Load(folder);
            Title="大肥鱼桌宠";
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
            AllowsTransparency=true;Background=Brushes.Transparent;
            WindowStartupLocation=WindowStartupLocation.Manual;
            Topmost=Settings.Pinned;ShowInTaskbar=false;ShowActivated=false;
            Scene=new Stage(atlas){Character=Settings.Character};
            Content=Scene;
            Scene.Cursor=Cursors.Hand;
            SourceInitialized+=delegate {
                var matrix=PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice;
                dx=matrix.M11;dy=matrix.M22;
                Place(true);
            };
            Loaded+=delegate {
                if(tray!=null)return;
                CreateTray();
                Begin(Act.Greet);
                if(Settings.PetName.Length<=6) Say("嗨，我是"+Settings.PetName+"！",3.2);
                last=Now;nextWalk=Now+15;
                ScheduleBlink();
                tick.Tick+=Tick;
                tick.Interval=TimeSpan.FromMilliseconds(95);Clock(true);
                Step();
            };
            Closed+=delegate{
                closing=true;Clock(false);Store();ClosePanel();
                if(tray!=null){tray.Visible=false;tray.Dispose();tray=null;}
                if(trayIcon!=null)trayIcon.Dispose();
            };
            MouseLeftButtonDown+=Down;
            MouseLeftButtonUp+=Up;
            MouseMove+=MovePet;
            MouseLeave+=delegate {RecordInteraction();};
            LostMouseCapture+=delegate {if(pressed)FinishDrag(true);};
            MouseRightButtonUp+=delegate(object s,MouseButtonEventArgs e){
                if(!pressed)ShowPanel(); e.Handled=true;
            };
            MouseWheel+=delegate(object s,MouseWheelEventArgs e){
                RecordInteraction();
                LeaveRest();
                if(!pressed)ResizePet(Settings.Size+(e.Delta>0?1:-1));
                e.Handled=true;
            };
            PreviewKeyDown+=delegate(object s,KeyEventArgs e){
                if(e.Key!=Key.Escape)return;
                RecordInteraction();
                if(pressed)FinishDrag(true);
                else if(Resting)LeaveRest();
                else if(Sleeping)Begin(Act.Wake);
                else Begin(Act.Idle);
            };
            SetDimensions();
            Left=0;Top=0;
        }
        void CreateTray() {
            trayIcon=System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
            tray=new Forms.NotifyIcon {Icon=trayIcon,Text="大肥鱼桌宠 · 单击召回，右键菜单",Visible=true};
            tray.MouseClick+=delegate(object sender,Forms.MouseEventArgs e) {
                Dispatcher.BeginInvoke((Action)delegate {
                    if(closing)return;
                    if(e.Button==Forms.MouseButtons.Right)ShowPanel();
                    else if(e.Button==Forms.MouseButtons.Left) Reveal(true);
                });
            };
        }
        void SetDimensions() {
            double size=new double[]{146,208,286}[Settings.Size]/492;
            Width=Stage.W*size;Height=Stage.H*size;
        }
        Pt Pointer() { var p=Forms.Cursor.Position;return new Pt(p.X/dx,p.Y/dy); }
        Rect Working(Pt p) {
            var b=Forms.Screen.FromPoint(new System.Drawing.Point((int)Math.Round(p.X*dx),(int)Math.Round(p.Y*dy))).WorkingArea;
            return new Rect(b.Left/dx,b.Top/dy,b.Width/dx,b.Height/dy);
        }
        Rect Here() {return Working(new Pt(Left+Width*.5,Top+Height*.61));}
        void Constrain(Rect b) {
            Left=Motion.Limit(Left,b.Left,Math.Max(b.Left,b.Right-Width));
            Top=Motion.Limit(Top,b.Top,Math.Max(b.Top,b.Bottom-Height));
        }
        void Place(bool restore) {
            if(restore&&!double.IsNaN(Settings.X)&&!double.IsNaN(Settings.Y)) {
                Left=Settings.X;Top=Settings.Y;
                Constrain(Here());
            } else {
                Rect b=Working(Pointer());
                Left=b.Right-Width-14;Top=b.Bottom-Height-8;Constrain(b);
            }
        }
        void Store() {
            Settings.X=Left;Settings.Y=Top;
            Settings.Save(directory);
        }
        internal void ResizePet(int size) {
            size=Math.Max(0,Math.Min(2,size));
            if(size==Settings.Size)return;
            if(action==Act.Walk)Begin(Act.Idle);
            double mid=Left+Width*.5,foot=Top+Height;
            Settings.Size=size;SetDimensions();
            Left=mid-Width*.5;Top=foot-Height;Constrain(Here());Store();
        }
        internal void UpdateOptions() {
            LeaveRest();
            Topmost=Settings.Pinned;
            if(!Settings.Bubbles)Scene.Line="";
            if(!Settings.Motion&&action==Act.Nap) Begin(Act.Wake);
            if(!Settings.Wander&&action==Act.Walk)Begin(Act.Idle);
            Store();Scene.InvalidateVisual();
        }
        internal void Reveal(bool call) {
            if(closing)return;
            RecordInteraction();
            ClosePanel();
            if(!IsVisible)Show();
            if(call) {
                LeaveRest();
                nextIdleCheck=Now+.7;
                var b=Working(Pointer());
                if(!b.Contains(new Pt(Left+Width/2,Top+Height/2))) Place(false);
                else Constrain(b);
                if(!Topmost){Topmost=true;Topmost=false;}
                Begin(Act.Greet);
            }
            Clock(true);
        }
        internal void Tuck() {
            ClosePanel();Store();Clock(false);Hide();
        }
        internal void Quit(){ClosePanel(); Close();}
        internal void ChangeCharacter(CharacterId character) {
            RecordInteraction();
            ClosePanel();
            if(!IsVisible)Reveal(false);
            LeaveRest();
            Settings.Character=Scene.Character=character;
            Scene.Skeleton.Reset();
            Scene.LookX=Scene.LookY=0;
            Store();
            Begin(Act.Greet);
            if(Settings.PetName.Length<=6)Say("嗨，我是"+Settings.PetName+"！",3.2);
            nextWalk=Now+15;
            Step();
        }
        internal void Request(Act a) {
            RecordInteraction();
            ClosePanel();
            if(!IsVisible)Reveal(false);
            if(a==Act.Walk)Walk();
            else Begin(a);
            Step();
        }
        void ClosePanel() {
            var temp=panel;panel=null;
            if(temp!=null) temp.Close();
        }
        void ShowPanel() {
            if(closing)return;
            LeaveRest();
            if(panel!=null){panel.Activate();return;}
            if(action==Act.Walk) {Begin(Act.Idle);Store();}
            var menu=new Palette(this);
            panel=menu;
            sleepPause=action==Act.Nap?Now:-1;
            Pt pt=Pointer();
            var b=IsVisible?Here():Working(pt);
            menu.Fit(b);
            bool onLeft=IsVisible&&Left-menu.Width+24>=b.Left;
            double x=IsVisible ? (onLeft?Left-menu.Width+24:Left+Width-24) : pt.X-menu.Width;
            double y=IsVisible ? Top+Height-menu.Height+8 : pt.Y-menu.Height;
            menu.Left=Motion.Limit(x,b.Left,Math.Max(b.Left,b.Right-menu.Width));
            menu.Top=Motion.Limit(y,b.Top,Math.Max(b.Top,b.Bottom-menu.Height));
            menu.Closed+=delegate{
                if(action==Act.Nap&&sleepPause>=0)Start+=Now-sleepPause;
                sleepPause=-1;
                if(panel==menu)panel=null;
                RecordInteraction();
            };
            menu.Show();menu.Activate();
        }
        void ScheduleBlink() {
            blinkStart=Now+2.1+rng.NextDouble()*3.3;
            blinkEnd=blinkStart+.249;
        }
        void Say(string line,double seconds) {
            Scene.Line=Settings.Bubbles?line:"";said=Now;visibleFor=seconds;
        }
        string Pick(params string[] words) {return words[rng.Next(words.Length)];}
        void Begin(Act a) {
            action=a;Start=Now;
            nextAuto=Start+10+rng.NextDouble()*16;
            if(a!=Act.Idle)Scene.Line="";
            if(a!=Act.Idle)hovered=true;
            switch(a){
                case Act.Greet:
                    string name=Settings.PetName.Length<=6?Settings.PetName:"我";
                    Say(Pick(name+"来啦！","今天也陪着你～","嗨，见到你真好！"),2.55);break;
                case Act.Pat:
                    Say(Settings.Dragon?Pick("唔……会害羞的。","脸、脸有点烫……"):Pick("再摸一下嘛～","好喜欢！","嘿嘿，好舒服～"),1.86);break;
                case Act.Poke:
                    if(Settings.Dragon)Say(Pick("再捏就喷火啦！","小火龙，出击！"),1.92);
                    else if(Settings.Claude)Say("欸？我被封号了？！",1.53);
                    else Say(Settings.Cat?Pick("哈——！不许捏脸！","哈——！爪子警告！"):Pick("脸要被戳圆啦！","哼，转过去了！","不许捏脸啦！"),1.92);
                    break;
                case Act.Leap:Say(Settings.Claude?"呀，吓了一跳！":Pick("呀！尾巴好痒！","哇，吓我一跳！"),1.54);break;
                case Act.Hug:Say(Settings.Dragon?Pick("嘘，龙蛋在发光。","龙蛋暖乎乎的～"):Settings.Claude?Pick("一起看会儿书吧。","这一页很有意思。"):Settings.Cat?Pick("咔嚓！小鱼干真香～","喵呜，再来一条！"):Pick("小鲸鱼也想抱抱。","分你一半温暖～"),2.1);break;
                case Act.Dance:Say("一起跳支舞吧！",1.64);break;
                case Act.Sleep:Say("晚安，点我就能醒。",2.62);break;
                case Act.Wake:Say("睡饱啦～",1.9);break;
                case Act.Walk:Say(Settings.Dragon?"扇扇翅膀，出发！":Settings.Claude?"去窗边走走吧。":Settings.Cat?"出去溜达一下喵～":"去吹吹海风～",1.8);break;
                case Act.Drag:Say("起飞了！",1.2);break;
                case Act.Bow:Say(Settings.Claude?Pick("茶泡好了，歇一会儿吧。","这杯茶真香。"):"辛苦啦！",1.66);break;
                case Act.Rice:Say(Pick("开饭啦！","白米饭，香喷喷～"),1.38);break;
                case Act.Drool:Say(Pick("好香啊……","吸溜……什么好吃的？"),1.85);break;
            }
        }
        void Walk() {
            var b=Here();
            double left=Left-b.Left,right=b.Right-Width-Left;
            int dir=left<100?1:right<100?-1:rng.Next(2)==0?-1:1;
            if(Settings.Dragon&&left<100&&right<100)dir=right>=left?1:-1;
            double distance=Math.Min(dir==1?right:left,(350+340*rng.NextDouble())*Unit);
            if(distance<22){Begin(Act.Twirl);return;}
            speed=dir*(Settings.Dragon?DragonFlight.CruiseSpeed:222)*Unit;
            walkDistance=distance/Math.Abs(speed);
            walkTime=Settings.Dragon?DragonFlight.Duration(walkDistance):walkDistance+Math.Min(.36,walkDistance*.78);
            walkStart=Left;travel=stride=0;
            Begin(Act.Walk);
            nextWalk=Now+walkTime+25+rng.NextDouble()*35;
        }
        void Automatic(double now) {
            if(action!=Act.Idle||IsMouseOver||AutoPaused(now))return;
            if(Settings.Wander&&now>=nextWalk){Walk();return;}
            if(Settings.Motion&&now>=nextAuto) {
                Begin(PickAutomatic(false,rng));
                Scene.Line="";
            }
        }
        // Integrate a trapezoidal velocity profile; the animated heel phase
        // is derived from actual distance, including acceleration and braking.
        void WalkAt(double t) {
            t=Motion.Limit(t,0,walkTime);
            double ramp=Math.Max(.001,walkTime-walkDistance);
            double left=walkTime-t;
            stride=Math.Min(1,Math.Min(t,left)/ramp);
            travel=t<ramp?t*t/(2*ramp):left<ramp?walkDistance-left*left/(2*ramp):t-ramp*.5;
            Left=walkStart+speed*travel;
        }
        void Tick(object sender,EventArgs e){
            if(Now-lastFrame>.085)Step();
        }
        void Step() {
            double now=Now,dt=Motion.Limit(now-last,.001,.09);lastFrame=last=now;
            if(now-lastLayout>4&&!pressed) {lastLayout=now;Constrain(Here());}
            CheckActivity(now);
            // A frozen statue has no animated layers. Keep polling Windows
            // for new input without invalidating the same drawing each tick.
            if(StoneHeld)return;
            bool holdingNap=panel!=null&&action==Act.Nap&&sleepPause>=0;
            double elapsed=(holdingNap?sleepPause:now)-Start;
            var flight=new DragonFlight();
            if(action==Act.Walk) {
                if(Settings.Dragon) {
                    flight=DragonFlight.Sample(elapsed,walkDistance);
                    Left=walkStart+speed*flight.Travel;
                } else WalkAt(elapsed);
                if(elapsed>=walkTime){Constrain(Here());Store();Begin(Act.Idle);}
            } else if(elapsed>=Motion.Duration(action,Settings.Claude)) Begin(Act.Idle);
            Automatic(now);elapsed=Math.Max(0,(holdingNap?sleepPause:now)-Start);
            if(now>blinkEnd)ScheduleBlink();
            bool idle=action==Act.Idle;
            if(idle&&Settings.Motion) {
                var pt=Pointer();
                double x=pt.X-(Left+Width/2), y=pt.Y-(Top+Height*.55);
                double f=1-Math.Exp(-dt*26);
                double near=Motion.Limit(2.2-Math.Sqrt(x*x+y*y)/320,0,1);
                Scene.LookX+=(near*Motion.Limit(x/90,-1,1)-Scene.LookX)*f;
                Scene.LookY+=(near*Motion.Limit(y/75,-1,1)-Scene.LookY)*f;
                if(!IsMouseOver){hovered=false;hoverStart=0;}
                else if(!hovered&&!pressed&&panel==null&&y<-34*Unit&&y>-206*Unit) {
                    if(hoverStart==0)hoverStart=now;
                    else if(now-hoverStart>.76) {RecordInteraction();Begin(Act.Pat);elapsed=0;idle=false;}
                } else hoverStart=0;
            } else {Scene.LookX*=Math.Exp(-dt*8);Scene.LookY*=Math.Exp(-dt*8);
                if(!Settings.Motion)Scene.LookX=Scene.LookY=0;}
            if(dragging) {
                double velocity=(Pointer().X-lastCursor)/dt;lastCursor=Pointer().X;
                double goal=Motion.Limit(-velocity*.014,-14,14);
                double delta=dt/4;
                for(int n=0;n<4;n++) {
                    swingSpeed+=(140*(goal-swing)-15*swingSpeed)*delta;
                    swing=Motion.Limit(swing+delta*swingSpeed,-17,17);
                }
            }
            if(Scene.Line.Length>0) {
                double time=now-said;
                Scene.OpacityLine=Motion.Limit(Math.Min(time/.14,(visibleFor-time)/.22),0,1);
                if(time>=visibleFor)Scene.Line="";
            }
            Scene.Time=now;Scene.Still=idle&&!Settings.Motion;
            double lids=Settings.Motion?Motion.Blink(now-blinkStart):0;
            Pose sampled=Motion.Sample(action,elapsed,lids,speed,swing);
            if(action==Act.ReleaseSeal)sampled.SealOffset=sealOffset;
            if(action==Act.ReleaseBaby||action==Act.ReleaseDrool)sampled.HoldAge=holdAge;
            if(action==Act.Walk){
                if(Settings.Dragon)sampled.Flight=flight;
                else {sampled.Travel=travel;sampled.Stride=stride;}
            }
            if(Scene.Line.Length>0&&!Sleeping)
                sampled.Voice=Scene.OpacityLine*Motion.Gate(now-said,.02,.12,Math.Min(1.3,visibleFor*.6),Math.Min(1.67,visibleFor*.9));
            Scene.Current=sampled;
            Scene.InvalidateVisual();
            // The slow watchdog also covers low refresh remote desktops.
            double interval=Scene.Still&&Scene.Line.Length==0?420:96;
            if(Math.Abs(tick.Interval.TotalMilliseconds-interval)>1)tick.Interval=TimeSpan.FromMilliseconds(interval);
        }
        void Down(object sender,MouseButtonEventArgs e) {
            ClosePanel();if(pressed)return;
            wakeTap=Resting;
            LeaveRest();
            if(action==Act.Walk){Begin(Act.Idle);Store();}
            origin=new Pt(Left,Top);down=Pointer();pressedAt=e.GetPosition(Scene);
            if(Settings.Dragon&&Scene.Current.Action==Act.Walk)pressedAt.Y-=Scene.Skeleton.Y*Unit;
            pressed=true;twice=e.ClickCount%2==0;
            Mouse.Capture(Scene,CaptureMode.Element);e.Handled=true;
        }
        void MovePet(object sender,MouseEventArgs e) {
            if(!pressed){RecordInteraction();return;}
            if(e.LeftButton!=MouseButtonState.Pressed){ FinishDrag(true);return;}
            var pt=Pointer();var delta=pt-down;
            if(!dragging&&delta.Length<5)return;
            if(!dragging) {
                dragging=true;swing=swingSpeed=0;lastCursor=pt.X;Begin(Act.Drag);
            }
            Left=origin.X+delta.X;Top=origin.Y+delta.Y;
            Constrain(Working(pt));
        }
        void Up(object sender,MouseButtonEventArgs e){
            if(pressed)FinishDrag(false); e.Handled=true;
        }
        internal static Act Touch(double x,double y) {
            if(x>=111&&y>=285)return Act.Leap;
            if(y<=162)return Act.Pat;
            if(y<254)return Act.Poke;
            if(y>=418)return Act.Dance;
            return Act.Hug;
        }
        internal static Act CatTouch(double x,double y) {
            if(x>120&&y>=365)return Act.Leap;
            if(y<=172)return Act.Pat;
            if(y<270)return Act.Poke;
            if(y>=420)return Act.Dance;
            return Act.Hug;
        }
        internal static Act ClaudeTouch(double x,double y) {
            if(y<=155)return Act.Pat;
            if(y<265)return Act.Poke;
            if(y>=455)return Act.Dance;
            return x>100?Act.Bow:Act.Hug;
        }
        internal static Act DragonTouch(double x,double y) {
            if(x>126&&y>=354)return Act.Leap;
            if(y<=166)return Act.Pat;
            if(y<255)return Act.Poke;
            return y>=454?Act.Dance:Act.Hug;
        }
        void FinishDrag(bool cancel) {
            RecordInteraction();
            pressed=false;
            if(Scene.IsMouseCaptured)Scene.ReleaseMouseCapture();
            if(dragging) {
                dragging=false;
                Store();Begin(Act.Drop);
            } else if(!cancel&&!wakeTap) {
                if(Sleeping) Begin(Act.Wake);
                else if(twice)Begin(Act.Dance);
                else {
                    double x=pressedAt.X/Unit-Stage.W*.5,y=pressedAt.Y/Unit-(Stage.Ground-499);
                    Begin(Settings.Dragon?DragonTouch(x,y):Settings.Claude?ClaudeTouch(x,y):Settings.Cat?CatTouch(x,y):Touch(x,y));
                }
            }
            wakeTap=false;
            Step();
        }
    }
}
