using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Drawing.Imaging;
namespace Nami {
    internal sealed partial class Pet {
        static int errors,total;
        static void Test(bool ok,string label) {
            total++;if(!ok){Console.WriteLine("FAIL: "+label);errors++;}
        }
        static void Image(FrameworkElement element,int width,int height,string filename) {
            element.Measure(new Size(width,height));element.Arrange(new Rect(0,0,width,height));element.UpdateLayout();
            var b=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
            b.Render(element);
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));
            using(var fs=File.Create(filename+".png"))enc.Save(fs);
        }
        static IEnumerable<Button> All(DependencyObject p) {
            int n=VisualTreeHelper.GetChildrenCount(p);
            for(int i=0;i<n;i++){
                var child=VisualTreeHelper.GetChild(p,i);
                if(child is Button)yield return (Button)child;
                else foreach(var sub in All(child))yield return sub;
            }
        }
        static void Click(Window m, string title) {
            var button=All(m).First(b=>AutomationProperties.GetName(b)==title);
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,button));
        }
        void GuiTest(){
            Console.WriteLine("Live test started");
            Test(tray!=null&&tray.Visible,"tray");
            Test(Title=="大肥鱼桌宠"&&tray.Text.StartsWith("大肥鱼桌宠"),"app and tray titles");
            Test(Scene.Line=="嗨，我是大肥鱼！","startup introduction");
            Test(IsVisible&&Scene.ActualHeight>0&&Scene.ActualWidth>0,"loaded");
            Test(Here().Contains(new Point(Left,Top)),"on screen");
            Start-=2.5;Step();Test(action==Act.Idle&&Scene.Line.Length>0,"first run instructions");
            Begin(Act.Nap);Start-=15.4;ShowPanel();System.Threading.Thread.Sleep(540);Step();
            Test(panel!=null&&action==Act.Nap,"nap paused");ClosePanel();
            Step();Test(action==Act.Nap,"nap resumed");
            Start-=.5;Step();Test(action==Act.Idle,"nap finished after resume");
            Begin(Act.Idle);pressedAt=new Point(Width/2,Unit*307);pressed=true;
            FinishDrag(false);Test(action==Act.Pat,"head tap");
            pressedAt=new Point(Width/2,Unit*410);pressed=true;FinishDrag(false);
            Test(action==Act.Poke,"face tap");
            pressedAt=new Point(Width/2+Unit*161,Unit*570);pressed=true;FinishDrag(false);
            Test(action==Act.Leap,"tail tap");
            pressed=twice=true;FinishDrag(false);twice=false;
            Test(action==Act.Dance,"double tap");
            pressed=dragging=true;FinishDrag(false);Test(action==Act.Drop,"drop after drag");
            DisplayTest("打招呼",Act.Greet);
            DisplayTest("鞠个躬",Act.Bow);
            DisplayTest("摸摸头",Act.Pat);
            DisplayTest("抱小鲸",Act.Hug);
            DisplayTest("转个圈",Act.Twirl);
            DisplayTest("跳支舞",Act.Dance);
            DisplayTest("打个盹",Act.Sleep);
            DisplayTest("叫醒她",Act.Wake);
            DisplayTest("去散步",Act.Walk);
            Start-=8;Step();Test(action==Act.Idle,"finish walk");
            ShowPanel();
            Test(Settings.IdleMinutes==5,"initial timeout");
            Click(panel,"电脑空闲 1 分钟后待机");
            Test(Settings.IdleMinutes==1&&State.Load(directory).IdleMinutes==1,"1 minute setting");
            Click(panel,"电脑空闲 10 分钟后待机");
            Test(Settings.IdleMinutes==10&&State.Load(directory).IdleMinutes==10,"10 minute setting");
            Click(panel,"电脑空闲 30 分钟后待机");
            Test(Settings.IdleMinutes==30&&State.Load(directory).IdleMinutes==30,"30 minute setting");
            Click(panel,"关闭自动待机");
            Test(Settings.IdleMinutes==0&&State.Load(directory).IdleMinutes==0,"turn off resting");
            Click(panel,"电脑空闲 5 分钟后待机");
            Test(Settings.IdleMinutes==5&&State.Load(directory).IdleMinutes==5,"5 minute setting");
            Click(panel,"小巧");Test(Settings.Size==0,"small");
            Click(panel,"大号");Test(Settings.Size==2,"large");
            Click(panel,"标准");Test(Settings.Size==1,"normal");
            Click(panel,"显示气泡");Test(!Settings.Bubbles,"no speech");
            Click(panel,"保持置顶");Test(!Topmost,"unpinned");
            Click(panel,"随机动作");Test(!Settings.Motion,"motion off");
            Click(panel,"自由散步"); Test(Settings.Wander,"wander on");
            guiRestTest();
            Click(panel,"收进托盘");Test(panel==null&&!IsVisible&&!tick.IsEnabled,"hide to tray");
            Reveal(true);
            Test(IsVisible&&tick.IsEnabled&&action==Act.Greet,"return to desktop");
            var test=State.Load(directory);Test(!test.Bubbles&&test.Wander&&!test.Pinned&&!test.Motion&&test.Size==1,"preferences");
            ShowPanel();Click(panel,"退出");Test(!IsVisible&&tray==null&&closing,"exit");
            Console.WriteLine("GUI assertions: "+total+"  failures: "+errors);
        }
        void DisplayTest(string title,Act a){
            ShowPanel();panel.UpdateLayout();
            Click(panel,title);
            Test(panel==null&&action==a,"action "+a);
        }
        static void Offline(Atlas atlas,Pet pet) {
            Test(pet.Title=="大肥鱼桌宠"&&pet.Settings.PetName=="大肥鱼","app and default character names");
            string legacyFolder=Path.Combine(pet.directory,"XiaolanPetLive");
            new State{PetName="旧昵称",Size=2,X=100,Y=55,Bubbles=false}.Save(legacyFolder);
            var s=State.Load(State.PrepareFolder(pet.directory));
            Test(s.PetName=="大肥鱼"&&s.Size==2&&s.X==100&&!s.Bubbles,"keep preferences and reset only name");
            Test(State.Load(legacyFolder).PetName=="旧昵称","preserve previous settings");
            s.PetName="新昵称";s.Save(State.PrepareFolder(pet.directory));
            Test(State.Load(State.PrepareFolder(pet.directory)).PetName=="新昵称","subsequent rename persists");
            Test(Touch(0,88)==Act.Pat&&Touch(-37,205)==Act.Poke&&Touch(146,379)==Act.Leap,"touch head/face/tail");
            Test(Touch(0,310)==Act.Hug&&Touch(-25,475)==Act.Dance,"dress/feet");
            var m=new Palette(pet);
            Image((FrameworkElement)m.Content,(int)m.Width,(int)m.Height,"palette");m.Close();
            var small=new Palette(pet);small.Fit(new Rect(0,0,720,410));
            Test(small.Height<=410.1&&small.Width<352,"short work area");
            Image((FrameworkElement)small.Content,(int)small.Width,(int)small.Height,"compact");small.Close();
            var stage=pet.Scene;
            for(int i=0;i<3;i++){
                stage.Current=new Pose(Cel.Front);
                stage.Time=3;stage.LookX=.4;stage.Line=pet.Settings.PetName+"来啦！";stage.OpacityLine=1;
                int height=new int[]{221,315,433}[i];
                Image(stage,(int)Math.Round(height*Stage.W/Stage.H),height,"stage"+i);
            }
            pet.StandbyTest();
            var seen=new HashSet<Act>();
            int actionCount=Enum.GetValues(typeof(Act)).Length;
            var control=new Rig();
            control.Sample(Motion.Sample(Act.Idle,0,0,0,0),0,0,0,false);
            control.Sample(Motion.Sample(Act.Idle,.02,.45,0,0),.02,1,.4,false);
            Test(control.GazeX>.18&&control.HeadX<control.GazeX*6,"eyes before head");
            Test(control.LidL>.4&&control.LidL<.55,"continuous lids");
            double peak=0;int changes=0;
            var rng=new Random(7);Act target=Act.Idle;
            for(int j=0;j<3600;j++){
                if(j%19==0){target=(Act)rng.Next(actionCount);changes++;}
                double old=control.Roll;
                control.Sample(Motion.Sample(target,(j%19)/60.0,0,1,13*Math.Sin(j*.09)),.036+j/60.0,Math.Cos(j*.04),Math.Sin(j*.06),false);
                peak=Math.Max(peak,Math.Abs(control.Roll-old));
                if(double.IsNaN(control.HairL+control.Wow+control.Mouth+control.Roll+control.Bed+control.Yaw))throw new Exception("NaN in spring test");
            }
            Console.WriteLine("Interrupts: "+changes+", maximum head turn per 1/60s: "+peak.ToString("F2")+" deg");
            Test(peak<4,"interrupt continuity");
            int samples=0, edges=0;
            var canvas=new DrawingVisual();
            for(int k=0;k<2;k++)
            foreach(Act a in Enum.GetValues(typeof(Act))) {
                double duration=Math.Min(18,Motion.Duration(a));
                double step=double.IsInfinity(Motion.Duration(a))?.26:.10;
                for(double t=.03;t<duration;t+=step){
                    Pose p=Motion.Sample(a,t,Motion.Blink(t-.32),k==0?-1:1,Math.Sin(t)*17);seen.Add(p.Action);
                    using(var d=canvas.RenderOpen()){
                        d.PushTransform(new ScaleTransform(.5,.5));
                        stage.Paint(d,328,714,p,t,k==0?-1:1,0,"点我互动，右键选动作",1,false);
                        d.Pop();
                    }
                    var rt=new RenderTargetBitmap(328,372,96,96,PixelFormats.Pbgra32);rt.Render(canvas);
                    byte[] px=new byte[328*372*4];rt.CopyPixels(px,328*4,0);
                    bool edge=false;int nonzero=0;
                    for(int y=0;y<372;y++)for(int x=0;x<328;x++) {
                        int alpha=px[4*(y*328+x)+3];
                        if(alpha>10){
                            nonzero++;
                            if(x==0||x==327||y==0||y==371)edge=true;
                        }
                    }
                    if(edge&&++edges<8)Console.WriteLine("Edge "+a+" t="+t);
                    Test(nonzero>16000&&nonzero<68000,"alpha "+a+" "+t.ToString("F2")+" "+nonzero);samples++;
                }
            }
            Console.WriteLine("Rendered "+samples+" samples, "+seen.Count+" action sequences, "+edges+" with clipped edges");
            Test(seen.Count==actionCount&&edges==0,"assets");
            if(File.Exists("大肥鱼桌宠-动作预览.gif")){
                using(var gif=System.Drawing.Image.FromFile("大肥鱼桌宠-动作预览.gif")){
                    int n=gif.GetFrameCount(FrameDimension.Time);Test(n==420,"GIF");
                    foreach(int f in new int[]{16,41,105,237,252,275,399}){
                        gif.SelectActiveFrame(FrameDimension.Time,f);
                        using(var b=new System.Drawing.Bitmap(gif))b.Save("gif"+f+".png",ImageFormat.Png);
                    }
                }
            }
            Console.WriteLine("Offline assertions: "+total+"  failures: "+errors);
        }
        [STAThread]static int Main(string[] args) {
            var app=new Application {ShutdownMode=ShutdownMode.OnExplicitShutdown};
            var atlas=new Atlas();
            var pet=new Pet(atlas,Path.Combine(Environment.CurrentDirectory,"test-"+Guid.NewGuid().ToString("N")),delegate{return testAge;});
            if(args.Length==0){Offline(atlas,pet);return errors;}
            app.MainWindow=pet;
            app.DispatcherUnhandledException+=delegate(object s,DispatcherUnhandledExceptionEventArgs e) {
                Console.WriteLine(e.Exception);e.Handled=true;errors+=1;app.Shutdown(2);
            };
            pet.ShowActivated=false;
            pet.ContentRendered+=delegate {
                var wait=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1.25)};
                int draws=0;EventHandler listener=delegate {draws++;};CompositionTarget.Rendering+=listener;
                var bench=System.Diagnostics.Stopwatch.StartNew();
                wait.Tick+=delegate {wait.Stop();CompositionTarget.Rendering-=listener;Console.WriteLine("Live render callbacks: "+draws+" in "+bench.ElapsedMilliseconds+"ms. Animation updates: "+pet.animatedFrames);Test(pet.animatedFrames>1,"actual frame updates");
                    try { pet.GuiTest(); }
                    catch(Exception e) { Console.WriteLine(e);errors++; }
                    finally{ app.Shutdown(); }
                }; wait.Start();
            };
            app.Run(pet);return errors;
        }
    }
}


