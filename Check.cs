using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
        void SwitchTest(bool cat,string nickname) {
            ShowPanel();panel.UpdateLayout();
            Click(panel,cat?"切换到哈基米":"切换到大肥鱼");
            Test(panel==null&&Settings.Cat==cat&&Scene.Cat==cat,"character switch and palette close");
            Test(action==Act.Greet&&Settings.PetName==nickname&&Scene.Line.Contains(nickname),"greet "+nickname);
            var saved=State.Load(directory);
            Test(saved.Cat==cat&&saved.PetName==nickname,"saved character "+nickname);
        }
        void GuiActions(bool cat) {
            ShowPanel();panel.UpdateLayout();
            var names=All(panel).Select(b=>AutomationProperties.GetName(b)).ToArray();
            Test(names.Contains("切换到哈基米")&&names.Contains("切换到大肥鱼"),"character selector");
            Test(names.Contains("哈气")==cat&&names.Contains("捏捏脸")!=cat&&
                names.Contains("吃小鱼干")==cat&&names.Contains("抱小鲸")!=cat,"character-specific menu");
            Test(panel.Title.StartsWith(Settings.PetName),"menu title with nickname");
            ClosePanel();
            Begin(Act.Idle);pressedAt=new Point(Width/2,Unit*307);pressed=true;
            FinishDrag(false);Test(action==Act.Pat,"head tap");
            pressedAt=new Point(Width/2,Unit*410);pressed=true;FinishDrag(false);
            Test(action==Act.Poke&&Scene.Current.Action==Act.Poke,cat?"cat cheek hiss":"fish face tap");
            Test(Scene.Line.StartsWith("哈")==cat,"cheek line matches character");
            pressedAt=new Point(Width/2,Unit*525);pressed=true;FinishDrag(false);
            Test(action==Act.Hug&&Scene.Current.Action==Act.Hug,cat?"eat dried fish":"hug whale");
            if(cat)Test(Scene.Line.Contains("小鱼干")||Scene.Line.Contains("喵"),"cat snack line");
            pressedAt=new Point(Width/2+Unit*161,Unit*(cat?610:570));pressed=true;FinishDrag(false);
            Test(action==Act.Leap,"tail tap");
            pressed=twice=true;FinishDrag(false);twice=false;
            Test(action==Act.Dance,"double tap");
            pressed=dragging=true;FinishDrag(false);Test(action==Act.Drop,"drop after drag");
            DisplayTest("打招呼",Act.Greet);
            DisplayTest("鞠个躬",Act.Bow);
            DisplayTest("摸摸头",Act.Pat);
            DisplayTest(cat?"吃小鱼干":"抱小鲸",Act.Hug);
            DisplayTest(cat?"哈气":"捏捏脸",Act.Poke);
            DisplayTest("转个圈",Act.Twirl);
            DisplayTest("跳支舞",Act.Dance);
            DisplayTest("打个盹",Act.Sleep);
            DisplayTest("叫醒她",Act.Wake);
            DisplayTest("去散步",Act.Walk);
            Start-=8;Step();Test(action==Act.Idle,"finish walk");
        }
        void GuiTest(){
            Console.WriteLine("Live test started");
            Test(tray!=null&&tray.Visible,"tray");
            Test(Title=="大肥鱼桌宠"&&tray.Text.StartsWith("大肥鱼桌宠"),"app and tray titles");
            Test(Settings.Cat&&Scene.Cat&&Scene.Line=="嗨，我是哈基米！","startup introduction");
            Test(IsVisible&&Scene.ActualHeight>0&&Scene.ActualWidth>0,"loaded");
            Test(Here().Contains(new Point(Left,Top)),"on screen");
            Start-=2.5;Step();Test(action==Act.Idle&&Scene.Line.Length>0,"first run instructions");
            Begin(Act.Nap);Start-=15.4;ShowPanel();System.Threading.Thread.Sleep(540);Step();
            Test(panel!=null&&action==Act.Nap,"nap paused");ClosePanel();
            Step();Test(action==Act.Nap,"nap resumed");
            Start-=.5;Step();Test(action==Act.Idle,"nap finished after resume");
            GuiActions(true);
            Settings.PetName="小米";UpdateOptions();
            SwitchTest(false,"大肥鱼");
            GuiActions(false);
            Settings.PetName="鱼丸";UpdateOptions();
            guiRestTest();
            SwitchTest(true,"小米");
            SwitchTest(false,"鱼丸");
            SwitchTest(true,"小米");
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
            Test(test.Cat&&test.PetName=="小米","cat nickname after tray");
            test.Cat=false;
            Test(test.PetName=="鱼丸","fish nickname after tray");
            ShowPanel();Click(panel,"退出");Test(!IsVisible&&tray==null&&closing,"exit");
            Console.WriteLine("GUI assertions: "+total+"  failures: "+errors);
        }
        void DisplayTest(string title,Act a){
            ShowPanel();panel.UpdateLayout();
            Click(panel,title);
            Test(panel==null&&action==a,"action "+a);
        }
        static void SettingsTest(Pet pet) {
            var initial=pet.Settings;
            Test(pet.Title=="大肥鱼桌宠"&&initial.Cat&&pet.Scene.Cat&&initial.PetName=="哈基米","app and default character names");
            Test(initial.Motion&&initial.Bubbles&&initial.Pinned&&!initial.Wander&&initial.IdleMinutes==5&&initial.Size==1,"default options");
            string legacyFolder=Path.Combine(pet.directory,"XiaolanPetLive");
            new State{Cat=false,PetName="旧昵称",Size=2,X=100,Y=55,Bubbles=false}.Save(legacyFolder);
            var s=State.Load(State.PrepareFolder(pet.directory));
            Test(s.PetName=="大肥鱼"&&s.Size==2&&s.X==100&&!s.Bubbles,"keep preferences and reset only name");
            Test(State.Load(legacyFolder).PetName=="旧昵称","preserve previous settings");
            s.PetName="新昵称";s.Save(State.PrepareFolder(pet.directory));
            Test(State.Load(State.PrepareFolder(pet.directory)).PetName=="新昵称","subsequent rename persists");

            // An actual v2.1 file has only one nickname, which belongs to the fish.
            string folder=State.PrepareFolder(pet.directory);
            string file=Path.Combine(folder,"settings.xml");
            File.WriteAllText(file,"<pet name='胖头鱼' idleMinutes='30' pinned='false' motion='false' size='0' x='-350' y='89'/>");
            s=State.Load(folder);
            Test(s.Cat&&s.PetName=="哈基米","v2.1 upgrade starts as cat");
            Test(s.IdleMinutes==30&&!s.Pinned&&!s.Motion&&s.Size==0&&s.X==-350&&s.Y==89,"upgrade keeps settings");
            s.PetName=" 小咪 ";
            s.Cat=false;
            Test(s.PetName=="胖头鱼","previous fish nickname preserved");
            s.PetName="小鱼 & 小虾";
            Test(s.Save(folder),"save both nicknames");
            s=State.Load(folder);
            Test(!s.Cat&&s.PetName=="小鱼 & 小虾"&&s.IdleMinutes==30,"remember fish and escape XML");
            s.Cat=true;
            Test(s.PetName=="小咪"&&s.Save(folder),"independent cat name");
            s=State.Load(folder);
            Test(s.Cat&&s.PetName=="小咪","remember cat");
            s.PetName="坏\u0001名字";
            Test(s.PetName=="哈基米","invalid cat nickname fallback");
            s.Cat=false;s.PetName="   ";
            Test(s.PetName=="大肥鱼","empty fish nickname fallback");
            File.WriteAllText(file,"<pet cat='invalid' catName='   ' name=' '/>");
            s=State.Load(folder);
            Test(s.Cat&&s.PetName=="哈基米","invalid selection and empty name");
            s.Cat=false;
            Test(s.PetName=="大肥鱼","empty previous name");
        }
        static Rect[] MenuShot(Pet pet,bool cat,bool compact) {
            pet.Scene.Cat=pet.Settings.Cat=cat;
            string file=(cat?"cat-":"")+(compact?"compact":"palette");
            var menu=new Palette(pet);
            Test(menu.Width==352&&menu.Height==647,file+" menu size");
            if(compact) {
                menu.Fit(new Rect(0,0,720,410));
                Test(menu.Height<=410.1&&menu.Width<352,file+" short work area");
            }
            var content=(FrameworkElement)menu.Content;
            Image(content,(int)menu.Width,(int)menu.Height,file);
            var buttons=All(content).ToArray();
            var grid=buttons.Select(b=>b.Parent).OfType<UniformGrid>().FirstOrDefault(g=>g.Rows==3&&g.Columns==3);
            var labels=new[]{"摸摸头",cat?"吃小鱼干":"抱小鲸",cat?"哈气":"捏捏脸",
                "跳支舞","转个圈","打招呼","去散步","鞠个躬","打个盹"};
            Test(grid!=null&&grid.Children.OfType<Button>().Select(b=>AutomationProperties.GetName(b)).SequenceEqual(labels),
                file+" 3x3 action order");
            // Include the Viewbox scale when comparing compact button positions.
            var bounds=new List<Rect>{new Rect(0,0,menu.Width,menu.Height)};
            foreach(var b in buttons)bounds.Add(b.TransformToAncestor(content).TransformBounds(new Rect(b.RenderSize)));
            menu.Close();
            return bounds.ToArray();
        }
        static void CharacterShots(Pet pet,bool cat) {
            pet.Scene.Cat=pet.Settings.Cat=cat;
            pet.Scene.Skeleton.Reset();
            string prefix=cat?"cat-":"";
            var stage=pet.Scene;
            for(int i=0;i<3;i++){
                stage.Current=new Pose(Cel.Front);
                stage.Time=3;stage.LookX=.4;stage.Line=pet.Settings.PetName+"来啦！";stage.OpacityLine=1;
                int height=new int[]{221,315,433}[i];
                Image(stage,(int)Math.Round(height*Stage.W/Stage.H),height,prefix+"stage"+i);
            }
            if(cat)foreach(Act act in new[]{Act.Poke,Act.Hug}) {
                double time=act==Act.Poke?.52:1.16;
                var sample=new Stage(stage.Artbook){Cat=true,Time=time,Current=Motion.Sample(act,time,0,1,0)};
                Image(sample,(int)Stage.W,(int)Stage.H,act==Act.Poke?"cat-hiss":"cat-eat");
            }
            pet.StandbyTest();
        }
        static void ReactionTest(bool cat) {
            var rig=new Rig{Cat=cat};
            int hisses=0,bites=0;
            for(int i=0;i<=150;i++) {
                double t=i/60.0;
                double previous=rig.Growl;
                rig.Sample(Motion.Sample(Act.Poke,t,0,1,0),t,0,0,false);
                if(rig.Growl>.5&&previous<=.5)hisses++;
                if(i==34)Test(cat?rig.Paw>.9&&rig.Pout>.9&&rig.Mouth>.75:rig.Paw==0,"paws and angry face");
                if(i==115)Test(cat?Math.Abs(rig.Yaw)<1:Math.Abs(rig.Yaw)>150,"cat faces forward, fish turns away");
            }
            Test(hisses==(cat?2:0)&&rig.Paw<.02,"hiss bursts and release");
            rig.Reset();
            for(int i=0;i<=396;i++) {
                double t=i/60.0;
                double previous=rig.Bite;
                rig.Sample(Motion.Sample(Act.Hug,t,0,1,0),t,0,0,false);
                if(rig.Bite>.5&&previous<=.5)bites++;
                if(i==270)Test(rig.Bear>.99&&(cat?rig.Snack>.75:rig.Snack==0),"cat eats snack, fish keeps whale");
            }
            Test((cat?bites>=3:bites==0)&&rig.Bear<.02,"snack bites and prop release");
        }
        static void Offline(Atlas atlas,Pet pet) {
            SettingsTest(pet);
            Test(Touch(0,88)==Act.Pat&&Touch(-37,205)==Act.Poke&&Touch(146,379)==Act.Leap,"touch head/face/tail");
            Test(Touch(0,310)==Act.Hug&&Touch(-25,475)==Act.Dance,"dress/feet");
            Test(CatTouch(0,172)==Act.Pat&&CatTouch(-37,173)==Act.Poke&&CatTouch(37,269)==Act.Poke,"cat head and cheeks");
            Test(CatTouch(0,270)==Act.Hug&&CatTouch(0,419)==Act.Hug&&CatTouch(0,420)==Act.Dance,"cat dress and feet");
            Test(CatTouch(121,365)==Act.Leap&&CatTouch(120,365)==Act.Hug&&CatTouch(121,364)==Act.Hug,"cat tail boundary");
            foreach(bool compact in new[]{false,true}) {
                var cat=MenuShot(pet,true,compact);
                var fish=MenuShot(pet,false,compact);
                Test(cat.SequenceEqual(fish),compact?"matching compact menus":"matching full menus");
            }
            CharacterShots(pet,true);
            CharacterShots(pet,false);
            ReactionTest(true);
            ReactionTest(false);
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
            RenderActions(new Stage(atlas),actionCount);
            RenderActions(new Stage(atlas){Cat=true},actionCount);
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
        static void RenderActions(Stage stage,int actionCount) {
            var seen=new HashSet<Act>();
            string pet=stage.Cat?"cat":"fish";
            int samples=0, edges=0;
            var canvas=new DrawingVisual();
            for(int k=0;k<2;k++)
            foreach(Act a in Enum.GetValues(typeof(Act))) {
                double duration=Math.Min(18,Motion.Duration(a));
                double step=double.IsInfinity(Motion.Duration(a))?.26:.10;
                if(stage.Cat)step*=2;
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
                    if(edge&&++edges<8)Console.WriteLine(pet+" edge "+a+" t="+t);
                    Test(nonzero>(stage.Cat?10000:16000)&&nonzero<68000,pet+" alpha "+a+" "+t.ToString("F2")+" "+nonzero);samples++;
                }
            }
            Console.WriteLine(pet+" rendered "+samples+" samples, "+seen.Count+" action sequences, "+edges+" with clipped edges");
            Test(seen.Count==actionCount&&edges==0,pet+" assets");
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


