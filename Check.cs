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
using System.Windows.Input;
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
        static string Selector(CharacterId id) {
            return id==CharacterId.Dragon?"切换到鸡屁股":id==CharacterId.Claude?"切换到克劳德":
                id==CharacterId.Cat?"切换到哈基米":"切换到大肥鱼";
        }
        static string[] ActionLabels(CharacterId id) {
            bool cat=id==CharacterId.Cat,claude=id==CharacterId.Claude,dragon=id==CharacterId.Dragon;
            return new[]{"摸摸头",dragon?"抱龙蛋":claude?"看书":cat?"吃小鱼干":"抱小鲸",claude?"封号":cat?"哈气":"捏捏脸",
                "跳支舞","转个圈","打招呼","去散步",dragon?"没额度了":claude?"喝茶":cat?"鞠个躬":"吃白饭","打个盹"};
        }
        void SwitchTest(CharacterId id,string nickname) {
            ShowPanel();panel.UpdateLayout();
            double before=Now;
            Click(panel,Selector(id));
            Test(panel==null&&Settings.Character==id&&Scene.Character==id,"character switch and palette close "+id);
            Test(automaticAfter>=before+45&&automaticAfter<=Now+45,"character switch restarts quiet time "+id);
            Test(action==Act.Greet&&Settings.PetName==nickname&&Scene.Line.Contains(nickname),"greet "+nickname);
            var saved=State.Load(directory);
            Test(saved.Character==id&&saved.PetName==nickname,"saved character "+nickname);
        }
        void RenameTest(string nickname) {
            ShowPanel();panel.UpdateLayout();
            var rename=All(panel).First(b=>AutomationProperties.GetName(b)=="改名字");
            Click(panel,"改名字");
            var edit=((Grid)rename.Parent).Children.OfType<TextBox>().Single();
            Test(edit.Visibility==Visibility.Visible&&edit.Text==Settings.PetName,"open nickname editor");
            edit.Text=nickname;
            edit.RaiseEvent(new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice,Environment.TickCount,edit,rename){
                RoutedEvent=Keyboard.LostKeyboardFocusEvent});
            Test(edit.Visibility==Visibility.Collapsed&&Settings.PetName==nickname&&panel.Title.StartsWith(nickname)
                &&State.Load(directory).PetName==nickname,"rename through palette "+nickname);
            ClosePanel();
        }
        void GuiActions(CharacterId id) {
            bool cat=id==CharacterId.Cat,claude=id==CharacterId.Claude,dragon=id==CharacterId.Dragon;
            var labels=ActionLabels(id);
            ShowPanel();panel.UpdateLayout();
            var names=All(panel).Select(b=>AutomationProperties.GetName(b)).ToArray();
            foreach(CharacterId choice in Enum.GetValues(typeof(CharacterId)))
                Test(names.Contains(Selector(choice)),"character selector "+choice);
            Test(labels.All(label=>names.Contains(label))&&names.Contains("哈气")==cat&&
                names.Contains("捏捏脸")==(id==CharacterId.Fish||dragon)&&names.Contains("封号")==claude&&
                names.Contains("吃小鱼干")==cat&&names.Contains("抱小鲸")==(id==CharacterId.Fish)&&
                names.Contains("看书")==claude&&names.Contains("喝茶")==claude&&names.Contains("鞠个躬")==cat&&
                names.Contains("没额度了")==dragon&&
                names.Contains("抱龙蛋")==dragon&&names.Contains("吃白饭")==(id==CharacterId.Fish),
                "character-specific menu "+id);
            Test(panel.Title.StartsWith(Settings.PetName),"menu title with nickname");
            ClosePanel();
            Begin(Act.Idle);pressedAt=new Point(Width/2,Unit*307);pressed=true;
            FinishDrag(false);Test(action==Act.Pat,"head tap");
            if(dragon)Test(Scene.Line.Contains("害羞")||Scene.Line.Contains("脸"),"dragon shy head tap line");
            pressedAt=new Point(Width/2,Unit*410);pressed=true;FinishDrag(false);
            Test(action==Act.Poke&&Scene.Current.Action==Act.Poke,labels[2]+" cheek tap");
            Test(Scene.Line.StartsWith("哈")==cat&&Scene.Line.Contains("封号")==claude,"cheek line matches "+id);
            if(dragon) {
                Test(Scene.Line.Contains("火"),"dragon fire breath cheek line");
                Start-=1.1;Step();
                var response=new Rig{Dragon=true};
                response.Sample(Scene.Current,0,0,0,false);
                Test(response.Fire>.9,"a cheek tap starts a flame");
                pressedAt=new Point(Width/2,Unit*307);pressed=true;FinishDrag(false);
                response.Sample(Scene.Current,.02,0,0,false);
                Test(action==Act.Pat&&response.Fire==0,"a head tap immediately interrupts fire");
                Start-=1.2;Step();response.Sample(Scene.Current,1.22,0,0,false);
                Test(response.Shy>.98,"the head tap leads to folded hands");
            }
            if(claude) {
                Start-=2;Step();
                Test(action==Act.Poke&&Scene.Current.Phase>=2,"Claude reaches stone hold before interruption");
            }
            pressedAt=new Point(Width/2,Unit*525);pressed=true;FinishDrag(false);
            Test(action==Act.Hug&&Scene.Current.Action==Act.Hug,labels[1]+" dress tap");
            if(cat)Test(Scene.Line.Contains("小鱼干")||Scene.Line.Contains("喵"),"cat snack line");
            if(dragon) {
                Test(Scene.Line.Contains("龙蛋"),"dragon egg line");
                Start-=3;Step();
                Test(action==Act.Hug&&Scene.Current.Phase>=3,"dragon egg stays held until interrupted");
            }
            if(claude) {
                Test(Scene.Line.Contains("书")||Scene.Line.Contains("页"),"Claude reading line");
                pressedAt=new Point(Width/2+Unit*128,Unit*535);pressed=true;FinishDrag(false);
                Test(action==Act.Bow&&Scene.Current.Action==Act.Bow&&Scene.Line.Contains("茶"),"Claude tea tap and line");
                Start-=3;Step();Test(action==Act.Bow,"tea continues past normal bow duration");
                Start-=2;Step();Test(action==Act.Idle,"tea finishes");
            } else {
                pressedAt=new Point(Width/2+Unit*161,Unit*(cat||dragon?610:570));pressed=true;FinishDrag(false);
                Test(action==Act.Leap,"tail tap");
            }
            pressed=twice=true;FinishDrag(false);twice=false;
            Test(action==Act.Dance,"double tap");
            pressed=dragging=true;FinishDrag(false);Test(action==Act.Drop,"drop after drag");
            DisplayTest("打招呼",Act.Greet);
            Act expected=dragon?Act.Drool:id==CharacterId.Fish?Act.Rice:Act.Bow;
            Test(SignatureAction==expected,"special action in the random pool "+id);
            DisplayTest(labels[7],expected);
            if(dragon) {
                Test(Scene.Current.Action==Act.Drool&&Scene.Line.Length>0,"dragon drool menu action and line");
                Start-=2.3;Step();
                Test(action==Act.Drool&&Scene.Current.Phase>=2.3,"drool lasts beyond the old bow");
                Start-=2.7;Step();
                Test(action==Act.Idle&&Scene.Current.Action==Act.Idle,"dragon recovers automatically");
                DisplayTest(labels[7],Act.Drool);
                Start-=2.3;Step();
            }
            if(id==CharacterId.Fish) {
                Test(Scene.Current.Action==Act.Rice&&Scene.Line.Contains("饭"),"fish rice action and line");
                Start-=3.85;Step();Test(action==Act.Rice,"rice continues through the second bite");
                Start-=2.8;Step();Test(action==Act.Idle&&Scene.Current.Action==Act.Idle,"rice finishes automatically");
                DisplayTest(labels[7],Act.Rice);
                Start-=1.8;Step();
            }
            DisplayTest("摸摸头",Act.Pat);
            if(dragon)Test(Scene.Current.Action==Act.Pat,"pat interrupts drool");
            if(id==CharacterId.Fish)Test(Scene.Current.Action==Act.Pat&&!Scene.Line.Contains("饭"),"pat interrupts first bite");
            DisplayTest(labels[1],Act.Hug);
            if(dragon) {
                Start-=6.8;Step();
                Test(action==Act.Idle&&Scene.Current.Action==Act.Idle,"dragon puts the egg away automatically");
            }
            DisplayTest(labels[2],Act.Poke);
            if(claude) {
                Test(Scene.Current.Action==Act.Poke&&Scene.Line.Contains("封号"),"Claude menu reaction and line");
                Start-=3;Step();Test(action==Act.Poke,"Claude reaction outlasts regular cheek tap");
                Start-=1.9;Step();Test(action==Act.Idle&&Scene.Current.Action==Act.Idle,"Claude recovers automatically");
            }
            DisplayTest("转个圈",Act.Twirl);
            DisplayTest("跳支舞",Act.Dance);
            DisplayTest("打个盹",Act.Sleep);
            DisplayTest("叫醒她",Act.Wake);
            DisplayTest("去散步",Act.Walk);
            double dest=walkStart+walkDistance*speed,ground=Top;
            if(dragon) {
                Start=Now-walkTime*.5;Step();
                Test(Scene.Current.Flight.Lift>.99&&Scene.Current.Flight.Speed>0&&
                    (Left-walkStart)*speed>0&&(dest-Left)*speed>0&&Math.Abs(Top-ground)<1,
                    "dragon flies toward the target without moving the desktop baseline");
                Start=Now-walkTime+.49;Step();
                Test(action==Act.Walk&&Math.Abs(Left-dest)<1&&Scene.Current.Flight.Lift>0&&
                    Scene.Current.Flight.Lift<1,"dragon descends at the destination");
            }
            Start-=8;Step();Test(action==Act.Idle,"finish walk");
            if(dragon)Test(Math.Abs(Left-dest)<1&&Math.Abs(Top-ground)<1&&
                Math.Abs(State.Load(directory).X-Left)<1,"landing saves the new position");
        }
        void GuiTest(){
            Console.WriteLine("Live test started");
            Test(tray!=null&&tray.Visible,"tray");
            Test(Title=="大肥鱼桌宠"&&tray.Text.StartsWith("大肥鱼桌宠"),"app and tray titles");
            Test(Settings.Claude&&Scene.Claude&&Scene.Line=="嗨，我是克劳德！","startup introduction");
            Test(IsVisible&&Scene.ActualHeight>0&&Scene.ActualWidth>0,"loaded");
            Test(Here().Contains(new Point(Left,Top)),"on screen");
            Start-=2.5;Step();Test(action==Act.Idle&&Scene.Line.Length>0,"first run instructions");
            Begin(Act.Nap);Start-=15.4;ShowPanel();System.Threading.Thread.Sleep(540);Step();
            Test(panel!=null&&action==Act.Nap,"nap paused");ClosePanel();
            Step();Test(action==Act.Nap,"nap resumed");
            Start-=.5;Step();Test(action==Act.Idle,"nap finished after resume");
            GuiActions(CharacterId.Claude);
            RenameTest("小克");
            guiRestTest();
            SwitchTest(CharacterId.Cat,"哈基米");
            GuiActions(CharacterId.Cat);
            RenameTest("小米");
            SwitchTest(CharacterId.Fish,"大肥鱼");
            GuiActions(CharacterId.Fish);
            RenameTest("鱼丸");
            guiRestTest();
            SwitchTest(CharacterId.Dragon,"鸡屁股");
            GuiActions(CharacterId.Dragon);
            RenameTest("小白龙");
            guiRestTest();
            SwitchTest(CharacterId.Claude,"小克");
            SwitchTest(CharacterId.Cat,"小米");
            SwitchTest(CharacterId.Fish,"鱼丸");
            SwitchTest(CharacterId.Dragon,"小白龙");
            SwitchTest(CharacterId.Cat,"小米");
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
            test.Character=CharacterId.Claude;
            Test(test.PetName=="小克","Claude nickname after tray");
            test.Character=CharacterId.Dragon;
            Test(test.PetName=="小白龙","dragon nickname after tray");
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
            Test(pet.Title=="大肥鱼桌宠"&&initial.Claude&&!initial.Cat&&pet.Scene.Claude&&initial.PetName=="克劳德","app and default character names");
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

            // v2.2.1 saves both names and a Boolean selector, with no character attribute.
            foreach(bool cat in new[]{false,true}) {
                File.WriteAllText(file,"<pet name='鱼丸' catName='小米' cat='"+(cat?"true":"false")+
                    "' idleMinutes='10' size='2' x='-422' y='99' wander='true'/>");
                s=State.Load(folder);
                Test(s.Character==(cat?CharacterId.Cat:CharacterId.Fish)&&s.PetName==(cat?"小米":"鱼丸"),
                    "v2.2.1 preserves selection "+cat);
                s.Character=CharacterId.Claude;
                Test(s.Claude&&!s.Cat&&s.PetName=="克劳德","independent initial Claude name");
                s.PetName="  小克 & 茶  ";
                Test(s.Save(folder),"save three names");
                s=State.Load(folder);
                Test(s.Claude&&s.PetName=="小克 & 茶"&&s.IdleMinutes==10&&s.Size==2&&s.Wander&&s.X==-422&&s.Y==99,
                    "Claude selection and preferences survive restart");
                s.Cat=false;
                Test(s.Character==CharacterId.Fish&&s.PetName=="鱼丸","cat=false selects fish even from Claude");
                s.Cat=true;
                Test(!s.Claude&&s.PetName=="小米"&&s.Save(folder),"cat nickname on upgrade");
                s=State.Load(folder);
                s.Character=CharacterId.Claude;
                Test(s.PetName=="小克 & 茶","inactive Claude name survives save");
                s.PetName="坏\u0001名字";
                Test(s.PetName=="克劳德","invalid Claude nickname fallback");
            }
            // v2.3.5 has three independent names and keeps a legacy cat flag.
            foreach(var previous in new[]{CharacterId.Fish,CharacterId.Cat,CharacterId.Claude}) {
                File.WriteAllText(file,"<pet name='鱼丸' catName='小米' claudeName='小克' character='"+
                    previous.ToString().ToLowerInvariant()+"' cat='"+(previous==CharacterId.Cat?"true":"false")+
                    "' idleMinutes='1' pinned='false' bubbles='false' size='2' x='-512' y='60' wander='true'/>");
                s=State.Load(folder);
                Test(s.Character==previous&&!s.Dragon,"v2.3.5 preserves "+previous);
                s.Character=CharacterId.Dragon;
                Test(s.Dragon&&!s.Cat&&!s.Claude&&s.PetName=="鸡屁股","default independent dragon name");
                s.PetName="  白龙 & 月  ";
                Test(s.Save(folder),"save four names");
                s=State.Load(folder);
                Test(s.Dragon&&s.PetName=="白龙 & 月"&&s.IdleMinutes==1&&s.Size==2&&s.Wander&&
                    !s.Pinned&&!s.Bubbles&&s.X==-512&&s.Y==60,"dragon selection, nickname and preferences survive restart");
                s.Character=CharacterId.Fish;Test(s.PetName=="鱼丸","dragon keeps fish nickname");
                s.Character=CharacterId.Cat;Test(s.PetName=="小米","dragon keeps cat nickname");
                s.Character=CharacterId.Claude;Test(s.PetName=="小克","dragon keeps Claude nickname");
                Test(s.Save(folder),"save with inactive dragon");
                s=State.Load(folder);s.Character=CharacterId.Dragon;
                Test(s.PetName=="白龙 & 月","inactive dragon name survives save");
                s.PetName="坏\u0001名字";
                Test(s.PetName=="鸡屁股","invalid dragon nickname fallback");
            }
        }
        static string ShotPrefix(CharacterId id) {
            return id==CharacterId.Fish?"":id.ToString().ToLowerInvariant()+"-";
        }
        static Rect[] MenuShot(Pet pet,CharacterId id,bool compact) {
            pet.Scene.Character=pet.Settings.Character=id;
            string file=ShotPrefix(id)+(compact?"compact":"palette");
            var menu=new Palette(pet);
            Test(menu.Width==352&&menu.Height==647,file+" menu size");
            if(compact) {
                menu.Fit(new Rect(0,0,720,410));
                Test(menu.Height<=410.1&&menu.Width<352,file+" short work area");
            }
            var content=(FrameworkElement)menu.Content;
            Image(content,(int)menu.Width,(int)menu.Height,file);
            var buttons=All(content).ToArray();
            var choices=buttons.Where(b=>AutomationProperties.GetName(b).StartsWith("切换到")).ToArray();
            Test(choices.Select(b=>AutomationProperties.GetName(b)).SequenceEqual(
                new[]{"切换到大肥鱼","切换到哈基米","切换到克劳德","切换到鸡屁股"})
                &&choices.Max(b=>b.ActualWidth)-choices.Min(b=>b.ActualWidth)<=1.01,file+" four equal character slots");
            Test(choices.Select(b=>b.TransformToAncestor(content).Transform(new Point()).Y).Distinct().Count()==1,
                file+" all character choices on one row");
            var grid=buttons.Select(b=>b.Parent).OfType<UniformGrid>().FirstOrDefault(g=>g.Rows==3&&g.Columns==3);
            Test(grid!=null&&grid.Children.OfType<Button>().Select(b=>AutomationProperties.GetName(b)).SequenceEqual(ActionLabels(id)),
                file+" 3x3 action order");
            if(id==CharacterId.Claude&&grid!=null) {
                var hints=((StackPanel)grid.Parent).Children.OfType<TextBlock>().Select(t=>t.Text);
                Test(hints.Any(t=>t.Contains("看书")&&t.Contains("喝茶")&&t.Contains("封号"))&&hints.Any(t=>t.Contains("看书、打盹或封号")),
                    file+" Claude interaction and idle hints");
            }
            if(id==CharacterId.Dragon&&grid!=null) {
                var hints=((StackPanel)grid.Parent).Children.OfType<TextBlock>().Select(t=>t.Text);
                Test(hints.Any(t=>t.Contains("抱龙蛋")&&t.Contains("摸头害羞")&&t.Contains("捏脸喷火")&&t.Contains("尾巴"))&&
                     hints.Any(t=>t.Contains("彩蛋")&&t.Contains("唤醒")),file+" dragon interaction and idle hints");
            }
            // Include the Viewbox scale when comparing compact button positions.
            var bounds=new List<Rect>{new Rect(0,0,menu.Width,menu.Height)};
            foreach(var b in buttons)bounds.Add(b.TransformToAncestor(content).TransformBounds(new Rect(b.RenderSize)));
            Test(bounds.Skip(1).All(r=>r.Width>0&&r.Height>0&&bounds[0].Contains(r)),file+" all buttons fit");
            menu.Close();
            return bounds.ToArray();
        }
        static void CharacterShots(Pet pet,CharacterId id) {
            pet.Scene.Character=pet.Settings.Character=id;
            pet.Scene.Skeleton.Reset();
            string prefix=ShotPrefix(id);
            var stage=pet.Scene;
            for(int i=0;i<3;i++){
                stage.Current=new Pose(Cel.Front);
                stage.Time=3;stage.LookX=.4;stage.Line=pet.Settings.PetName+"来啦！";stage.OpacityLine=1;
                int height=new int[]{221,315,433}[i];
                Image(stage,(int)Math.Round(height*Stage.W/Stage.H),height,prefix+"stage"+i);
            }
            Action<Act,double,string> shot=delegate(Act act,double time,string name) {
                var sample=new Stage(stage.Artbook){Character=id,Time=time,Current=Motion.Sample(act,time,0,1,0)};
                Image(sample,(int)Stage.W,(int)Stage.H,prefix+name);
            };
            if(id==CharacterId.Fish) {
                shot(Act.Rice,1,"stage-rice");shot(Act.Rice,1.8,"stage-rice-bite");
            } else if(id==CharacterId.Cat) {
                shot(Act.Poke,.52,"hiss");shot(Act.Hug,1.16,"eat");
            } else if(id==CharacterId.Claude) {
                shot(Act.Poke,.6,"shock");shot(Act.Poke,2.4,"stone");
                shot(Act.Hug,1.65,"read");shot(Act.Hug,2.67,"page");
                shot(Act.Bow,2,"tea");shot(Act.Sleep,3,"sleep");
                SaucerTest(stage.Artbook);
                StoneTest(new Stage(stage.Artbook){Character=id});
            } else if(id==CharacterId.Dragon) {
                shot(Act.Hug,1.6,"egg");shot(Act.Nap,3,"nap");shot(Act.Drool,2.3,"drool");
                shot(Act.Pat,1.2,"shy");shot(Act.Poke,1.1,"fire");shot(Act.Baby,1.75,"baby");
                // Inspect the horn knot and both miniature copies at twice
                // render size, without enlarging a low-resolution screenshot.
                var detail=new Stage(stage.Artbook){Character=id,Time=1.75,Current=Motion.Sample(Act.Baby,1.75,0,0,0)};
                detail.RenderTransform=new TranslateTransform(-296,-406);
                var crop=new Canvas{Background=CatProps.Shade("#B6B0E7","#D7D9FB","#FCE7EC"),ClipToBounds=true};
                detail.Width=2*Stage.W;detail.Height=2*Stage.H;
                crop.Children.Add(detail);Image(crop,720,852,prefix+"pins");
                pet.DragonOddsTest();
            }
            pet.StandbyTest();
        }
        // Enumerate all equally likely pairs, including the unused second
        // roll when the first one has already selected the baby.
        sealed class PairRoll:Random {
            readonly int first,second,pool;
            int calls;
            public PairRoll(int a,int b,int n){first=a;second=b;pool=n;}
            public override int Next(int n) {
                bool gate=calls++==0;
                Test(n==(gate?5:pool)&&calls<=2,"dragon roll bounds");
                return gate?first:second;
            }
        }
        void DragonOddsTest() {
            foreach(bool rest in new[]{false,true}) {
                int pool=rest?3:8,babies=0,eggs=0,drools=0,naps=0;
                for(int i=0;i<5;i++)for(int j=0;j<pool;j++) {
                    Act pick=PickAutomatic(rest,new PairRoll(i,j,pool));
                    if(pick==(rest?Act.RestBaby:Act.Baby))babies++;
                    if(pick==(rest?Act.RestHug:Act.Hug))eggs++;
                    if(pick==(rest?Act.RestDrool:Act.Drool))drools++;
                    if(pick==(rest?Act.RestSleep:Act.Nap))naps++;
                }
                Test(babies==pool&&eggs==4&&drools==4&&naps==4,
                     "exact 20% dragon baby chance and remaining pool weights, standby="+rest);
            }
        }
        static void SaucerTest(Atlas atlas) {
            var rig=new Rig{Claude=true};
            rig.Sample(Motion.Sample(Act.Bow,2,0,1,0),2,0,0,false);
            var grip=ClaudeProps.Target(rig);
            var v=new DrawingVisual();
            using(var d=v.RenderOpen()) {
                d.PushTransform(new TranslateTransform(80-grip.At.X,36-grip.At.Y));
                new ClaudeProps(atlas).Draw(d,rig,grip);
                d.Pop();
            }
            var image=new RenderTargetBitmap(160,72,96,96,PixelFormats.Pbgra32);
            image.Render(v);
            // Inspect the uncovered center and the former dark strip on the lower right.
            foreach(var box in new[]{new Int32Rect(75,30,10,4),new Int32Rect(101,46,10,4)}) {
                var pixels=new byte[box.Width*box.Height*4];
                image.CopyPixels(box,pixels,box.Width*4,0);
                int light=0;
                for(int i=0;i<pixels.Length;i+=4)
                    if(pixels[i+3]>240&&pixels[i+2]>155)light++;
                Test(light>=32,"opaque warm porcelain under the lifted cup at "+box);
            }
        }
        static void DroolTest(CharacterId id,Rig rig) {
            rig.Reset();
            double duration=Motion.Duration(Act.Drool,rig.Claude);
            Test(duration==4.8,id+" drool duration");
            for(int i=0;i<=(int)Math.Round(duration*60);i++) {
                double t=i/60.0;
                rig.Sample(Motion.Sample(Act.Drool,t,0,1,0),t,0,0,false);
                if(!rig.Dragon)
                    Test(rig.Dazed==0&&rig.DripL==0&&rig.DripR==0,id+" has no dragon expression");
                else if(i==138)
                    Test(rig.Dazed>.75&&rig.DripL>.75&&rig.DripR>.75&&rig.Bear==0&&rig.EggLight==0,
                         "dragon shows blank eyes and two drops at 2.3 seconds");
            }
            Test(rig.Dazed<.02&&rig.DripL<.02&&rig.DripR<.02,id+" clears drool by the end");
            if(!rig.Dragon)return;
            rig.Reset();
            rig.Sample(Motion.Sample(Act.Drool,2.3,0,1,0),2.3,0,0,false);
            for(int i=1;i<=36;i++){
                double t=i/60.0;
                rig.Sample(Motion.Sample(Act.Pat,t,0,1,0),2.3+t,0,0,false);
            }
            Test(rig.Dazed<.02&&rig.DripL<.02&&rig.DripR<.02,"a pat clears the eyes and both drops within 0.6 s");
        }
        static void FlightTest(CharacterId id,Rig rig) {
            rig.Reset();
            if(!rig.Dragon) {
                var walk=Motion.Sample(Act.Walk,1,0,1,0);
                walk.Flight=DragonFlight.Sample(1,1.65);
                rig.Sample(walk,1,0,0,false);
                Test(rig.Y==0&&rig.Wing==0,id+" stays on foot");
                return;
            }
            foreach(double distance in new[]{.14,1.65,3.1})
            foreach(int dir in new[]{-1,1}) {
                rig.Reset();
                string label="dragon flight "+dir+" x "+distance;
                double end=DragonFlight.Duration(distance),last=0,low=180,high=-180;
                int frames=(int)Math.Ceiling(end*60);
                bool smooth=true,lifted=false,arrived=false;
                for(int i=0;i<=frames;i++) {
                    double t=i*end/frames;
                    var pose=Motion.Sample(Act.Walk,t,0,dir,0);
                    var f=pose.Flight=DragonFlight.Sample(t,distance);
                    rig.Sample(pose,t,0,0,false);
                    if(i==0)Test(f.Travel==0&&Math.Abs(rig.Y)<1,label+" starts grounded");
                    smooth&=f.Travel>=last-1e-8&&f.Travel<=last+end/frames+1e-8&&f.Travel<=distance+1e-8;
                    last=f.Travel;
                    if(rig.Y<-3&&last<1e-8)lifted=true;
                    if(rig.Y<-3&&last>distance-1e-8)arrived=true;
                    if(i==frames/2)Test(rig.Y<-30&&rig.Yaw*dir<-55,label+" faces destination in midair");
                    if(f.Speed>.95){low=Math.Min(low,rig.Wing);high=Math.Max(high,rig.Wing);}
                }
                Test(smooth&&lifted&&arrived&&Math.Abs(last-distance)<1e-8,label+" takes off before travel and arrives before landing");
                if(distance>1)Test(high-low>5,label+" flaps during cruise");
                Test(Math.Abs(rig.Y)<1&&Math.Abs(rig.Yaw)<3,label+" lands and faces forward");
            }
            rig.Reset();
            var flight=Motion.Sample(Act.Walk,1,0,1,0);
            flight.Flight=DragonFlight.Sample(1,1.65);
            rig.Sample(flight,1,0,0,false);
            for(int i=1;i<=36;i++)rig.Sample(Motion.Sample(Act.Idle,i/60.0,0,0,0),1+i/60.0,0,0,false);
            Test(Math.Abs(rig.Y)<1&&Math.Abs(rig.Yaw)<1,"interrupted flight returns to ground");
        }
        static void ReactionTest(CharacterId id) {
            bool cat=id==CharacterId.Cat,claude=id==CharacterId.Claude,dragon=id==CharacterId.Dragon;
            var rig=new Rig{Cat=cat,Claude=claude,Dragon=dragon};
            int hisses=0,bites=0,pages=0;
            rig.Sample(Motion.Sample(Act.Pat,1.2,0,1,0),1.2,0,0,false);
            Test(rig.Fire==0&&(dragon?rig.Shy>.98&&rig.Blush>.9&&rig.GazeX>.5&&rig.GazeY>.6&&
                rig.LidL<.25&&rig.Bear<.01:rig.Shy==0),id+" only the dragon looks down-right and folds hands on a pat");
            double pat=Motion.Duration(Act.Pat);
            rig.Sample(Motion.Sample(Act.Pat,pat,0,1,0),pat,0,0,false);
            Test(pat==2.48&&rig.Shy<.02,id+" hands released at end of pat");
            rig.Reset();
            double poke=Motion.Duration(Act.Poke,claude);
            Test(poke==(claude?4.8:2.5),id+" cheek duration");
            for(int i=0;i<=(int)Math.Round(poke*60);i++) {
                double t=i/60.0;
                double previous=rig.Growl;
                rig.Sample(Motion.Sample(Act.Poke,t,0,1,0),t,0,0,false);
                if(rig.Growl>.5&&previous<=.5)hisses++;
                if(i==34)Test(cat?rig.Paw>.9&&rig.Pout>.9&&rig.Mouth>.75:rig.Paw==0,"paws and angry face");
                if(i==66||i==96)Test(rig.Shy==0&&(dragon?rig.Fire>.5&&rig.Mouth>.5:rig.Fire==0),
                    id+" only the dragon breathes fire on a cheek tap at "+t);
                if(i==115)Test(id==CharacterId.Fish?Math.Abs(rig.Yaw)>150:Math.Abs(rig.Yaw)<1,id+" cheek reaction direction");
                if(claude&&i>=36&&i<=198)
                    Test(Math.Abs(rig.Yaw)<1&&rig.Pout<.1&&rig.Wow>.85&&rig.UpperL>30&&rig.UpperR>30,
                        "Claude startled, facing forward at "+t);
            }
            Test(hisses==(cat?2:0)&&rig.Paw<.02,"hiss bursts and release");
            Test(rig.Fire<.01,id+" fire stops at end of cheek gesture");
            if(dragon) {
                rig.Reset();
                rig.Sample(Motion.Sample(Act.Poke,1.1,0,1,0),1.1,0,0,false);
                for(int i=1;i<=18;i++)rig.Sample(Motion.Sample(Act.Pat,i/60.0,0,1,0),1.1+i/60.0,0,0,false);
                Test(rig.Fire<.01,"a pat interrupts fire breath");
            }
            if(claude)Test(rig.Wow<.05&&Math.Abs(rig.UpperL)<6&&Math.Abs(rig.UpperR)<6,"Claude lowers arms and relaxes");
            rig.Reset();
            for(int i=0;i<=396;i++) {
                double t=i/60.0;
                double previous=rig.Bite,previousPage=rig.Page;
                rig.Sample(Motion.Sample(Act.Hug,t,0,1,0),t,0,0,false);
                if(rig.Bite>.5&&previous<=.5)bites++;
                if(rig.Page>.5&&previousPage<=.5)pages++;
                if(i==270)Test(rig.Bear>.99&&(cat?rig.Snack>.75:rig.Snack==0)&&rig.Tea==0,id+" held prop");
                if(claude&&i==90)Test(rig.GazeY>.65&&rig.Bear>.99,"Claude looks down at the book");
                if(!dragon)Test(rig.EggLight==0&&rig.Wing==0,id+" never receives dragon-only motion");
                if(dragon&&i==90)Test(rig.Bear>.99&&rig.GazeY>.8&&rig.LidL<.1&&rig.LidR<.1&&
                    rig.EggLight>.1&&rig.EggLight<.4,"dragon looks at the faintly glowing egg");
                if(dragon&&i==180)Test(rig.Bear>.99&&rig.LidL>.95&&rig.LidR>.95&&rig.EggLight>.75,
                    "dragon closes both eyes and nuzzles the bright egg");
            }
            Test((cat?bites>=3:bites==0)&&rig.Bear<.02,id+" snack bites and prop release");
            Test(pages==(claude?2:0)&&rig.Page<.02,id+" page turns");
            if(dragon) {
                Test(rig.EggLight<.02&&rig.LidL<.05&&rig.LidR<.05,"egg fades out and dragon reopens her eyes");
                rig.Reset();
                rig.Sample(Motion.Sample(Act.Hug,3,0,1,0),3,0,0,false);
                double low=double.PositiveInfinity,high=double.NegativeInfinity;
                for(int i=1;i<=75;i++) {
                    double t=i/60.0;
                    rig.Sample(Motion.Sample(Act.Drag,t,0,1,0),3+t,0,0,false);
                    low=Math.Min(low,rig.Wing);high=Math.Max(high,rig.Wing);
                }
                Test(rig.EggLight<.02&&rig.Bear<.02,"dragging interrupts the egg and its glow");
                Test(high-low>18,"dragon beats wings during drag");
            }
            rig.Reset();
            double duration=Motion.Duration(Act.Bow,claude);
            Test(duration==(claude?4.9:2.1),id+" tea or bow duration");
            for(int i=0;i<=(int)Math.Round(duration*60);i++) {
                double t=i/60.0;
                rig.Sample(Motion.Sample(Act.Bow,t,0,1,0),t,0,0,false);
                if(i==54||i==228)Test((claude?rig.Tea>.95:rig.Tea==0)&&rig.Sip<.02,id+" cup at rest");
                if(i==120)Test((claude?rig.Tea>.99&&rig.Sip>.95&&rig.LidL>.90:rig.Tea==0&&rig.Sip==0)
                    &&rig.Bear==0,id+" sip only with Claude");
            }
            Test(rig.Tea<.02&&rig.Sip<.02,id+" tea put away");
            DroolTest(id,rig);
            FlightTest(id,rig);
            rig.Reset();
            bool fish=id==CharacterId.Fish;
            int lifts=0;
            duration=Motion.Duration(Act.Rice,claude);
            Test(duration==6.4,"rice duration");
            for(int i=0;i<=(int)Math.Round(duration*60);i++) {
                double t=i/60.0,previous=rig.RiceLift;
                rig.Sample(Motion.Sample(Act.Rice,t,0,1,0),t,0,0,false);
                if(previous<.75&&rig.RiceLift>=.75)lifts++;
                if(!fish)Test(rig.Rice==0&&rig.RiceLift==0,id+" never gets the rice bowl");
                else if(i>=60&&i<=324) {
                    Test(rig.Rice>.90&&rig.Bear==0&&rig.Tea==0,"fish holds only the rice bowl");
                    if(i==108||i==231)Test(rig.RiceLift>.85,"bowl reaches the mouth at "+t);
                    if(i==174)Test(rig.RiceLift<.20,"bowl lowered between bites");
                }
            }
            Test(lifts==(fish?2:0)&&rig.Rice<.02&&rig.RiceLift<.02,id+" two fish bites and bowl put away");
            if(fish) {
                rig.Reset();
                rig.Sample(Motion.Sample(Act.Rice,1.8,0,1,0),1.8,0,0,false);
                for(int i=1;i<=45;i++)rig.Sample(Motion.Sample(Act.Pat,i/60.0,0,1,0),1.8+i/60.0,0,0,false);
                Test(rig.Rice<.02&&rig.RiceLift<.02,"interrupted rice action clears the bowl");
            }
        }
        static void Offline(Atlas atlas,Pet pet) {
            SettingsTest(pet);
            Test(Touch(0,88)==Act.Pat&&Touch(-37,205)==Act.Poke&&Touch(146,379)==Act.Leap,"touch head/face/tail");
            Test(Touch(0,310)==Act.Hug&&Touch(-25,475)==Act.Dance,"dress/feet");
            Test(CatTouch(0,172)==Act.Pat&&CatTouch(-37,173)==Act.Poke&&CatTouch(37,269)==Act.Poke,"cat head and cheeks");
            Test(CatTouch(0,270)==Act.Hug&&CatTouch(0,419)==Act.Hug&&CatTouch(0,420)==Act.Dance,"cat dress and feet");
            Test(CatTouch(121,365)==Act.Leap&&CatTouch(120,365)==Act.Hug&&CatTouch(121,364)==Act.Hug,"cat tail boundary");
            Test(ClaudeTouch(0,155)==Act.Pat&&ClaudeTouch(-37,156)==Act.Poke&&ClaudeTouch(128,264)==Act.Poke,"Claude head and cheeks");
            Test(ClaudeTouch(0,265)==Act.Hug&&ClaudeTouch(100,320)==Act.Hug&&ClaudeTouch(101,320)==Act.Bow,
                "Claude reading and tea boundary");
            Test(ClaudeTouch(128,454)==Act.Bow&&ClaudeTouch(128,455)==Act.Dance&&ClaudeTouch(0,475)==Act.Dance,"Claude feet");
            Test(DragonTouch(0,166)==Act.Pat&&DragonTouch(-37,167)==Act.Poke&&DragonTouch(37,254)==Act.Poke,
                "dragon head and cheeks");
            Test(DragonTouch(0,255)==Act.Hug&&DragonTouch(0,453)==Act.Hug&&DragonTouch(0,454)==Act.Dance,
                "dragon egg and dance boundary");
            Test(DragonTouch(127,354)==Act.Leap&&DragonTouch(126,354)==Act.Hug&&DragonTouch(127,353)==Act.Hug&&
                DragonTouch(161,455)==Act.Leap,"dragon tail boundary");
            foreach(bool compact in new[]{false,true}) {
                var cat=MenuShot(pet,CharacterId.Cat,compact);
                var fish=MenuShot(pet,CharacterId.Fish,compact);
                var claude=MenuShot(pet,CharacterId.Claude,compact);
                var dragon=MenuShot(pet,CharacterId.Dragon,compact);
                Test(cat.SequenceEqual(fish)&&claude.SequenceEqual(fish)&&dragon.SequenceEqual(fish),
                    compact?"matching compact menus":"matching full menus");
            }
            foreach(CharacterId id in Enum.GetValues(typeof(CharacterId))) {
                CharacterShots(pet,id);
                ReactionTest(id);
            }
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
            foreach(CharacterId id in Enum.GetValues(typeof(CharacterId)))
                RenderActions(new Stage(atlas){Character=id},actionCount);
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
        // A single offline surface avoids retaining thousands of WPF render
        // targets while the action sweep runs without a dispatcher loop.
        static RenderTargetBitmap testSurface;
        static void RenderFramePixels(Stage stage,DrawingVisual canvas,byte[] px,Pose p,double time,double look,string line) {
            using(var d=canvas.RenderOpen()){
                d.PushTransform(new ScaleTransform(.5,.5));
                stage.Paint(d,Stage.W/2,Stage.Ground,p,time,look,0,line,1,false);
                d.Pop();
            }
            if(testSurface==null)testSurface=new RenderTargetBitmap(328,372,96,96,PixelFormats.Pbgra32);
            else testSurface.Clear();
            testSurface.Render(canvas);
            testSurface.CopyPixels(px,328*4,0);
        }
        static void StoneTest(Stage stage) {
            var canvas=new DrawingVisual();
            byte[] px=new byte[328*372*4],frozen=null;
            // Exclude the speech bubble. The entire statue must ignore eye tracking and blinks.
            foreach(double t in new[]{.6,1.65,1.85,2.4,3.1,4.25,4.8}) {
                var pose=Motion.Sample(Act.Poke,t,t==1.85?1:0,1,0);
                RenderFramePixels(stage,canvas,px,pose,17+t,t<1.8?-1:1,"");
                int solid=0,colour=0;
                for(int i=0;i<px.Length;i+=4)if(px[i+3]>220) {
                    solid++;
                    int b=px[i],g=px[i+1],r=px[i+2];
                    if(Math.Max(r,Math.Max(g,b))-Math.Min(r,Math.Min(g,b))>40)colour++;
                }
                if(t>=1.65&&t<=3.1) {
                    Test(solid>16000&&colour<solid*.01,"Claude gray stone at "+t);
                    if(frozen==null)frozen=(byte[])px.Clone();
                    else Test(frozen.SequenceEqual(px),"Claude stone stays pixel-identical at "+t);
                } else Test(colour>solid*.25,"Claude in full colour at "+t);
            }
            Test(double.IsPositiveInfinity(Motion.Duration(Act.RestSeal,true))&&
                 Math.Abs(Motion.Duration(Act.ReleaseSeal,true)-1.53)<.001,"only the standby statue has an unlimited hold");
            foreach(double t in new[]{1.54,4.81,7200,604800}) {
                var pose=Motion.Sample(Act.RestSeal,t,1,1,0);
                RenderFramePixels(stage,canvas,px,pose,40+t,-1,"");
                Test(pose.Action==Act.RestSeal&&frozen.SequenceEqual(px),"standby matches the stationary cheek-tap statue at "+t);
            }
            var release=Motion.Sample(Act.ReleaseSeal,0,0,1,0);
            RenderFramePixels(stage,canvas,px,release,604841,1,"");
            Test(release.Action==Act.ReleaseSeal&&Math.Abs(release.Phase-3.27)<.001&&frozen.SequenceEqual(px),
                 "wake starts from the held statue without replaying the surprise");
            var recovered=Motion.Sample(Act.ReleaseSeal,Motion.Duration(Act.ReleaseSeal,true),0,1,0);
            RenderFramePixels(stage,canvas,px,recovered,604842.53,1,"");
            Test(Math.Abs(recovered.Phase-4.8)<.001&&!frozen.SequenceEqual(px),"wake completes the original release animation");
        }
        static void RenderActions(Stage stage,int actionCount) {
            var seen=new HashSet<Act>();
            string pet=stage.Character.ToString();
            int samples=0, edges=0;
            var canvas=new DrawingVisual();
            byte[] px=new byte[328*372*4];
            for(int k=0;k<2;k++)
            foreach(Act a in Enum.GetValues(typeof(Act))) {
                bool flight=stage.Dragon&&a==Act.Walk;
                double raw=flight?DragonFlight.Duration(1.65):Motion.Duration(a,stage.Claude),duration=Math.Min(18,raw);
                double step=double.IsInfinity(raw)?.26:.10;
                if(stage.Cat||stage.Claude)step*=2;
                for(double t=.03;t<duration;t+=step){
                    Pose p=Motion.Sample(a,t,Motion.Blink(t-.32),k==0?-1:1,Math.Sin(t)*17);seen.Add(p.Action);
                    if(flight)p.Flight=DragonFlight.Sample(t,1.65);
                    RenderFramePixels(stage,canvas,px,p,t,k==0?-1:1,"点我互动，右键选动作");
                    bool edge=false;int nonzero=0,bottom=0;
                    for(int y=0;y<372;y++)for(int x=0;x<328;x++) {
                        int alpha=px[4*(y*328+x)+3];
                        if(alpha>10){
                            nonzero++;
                            if(flight&&alpha>100)bottom=y; // Ignore the translucent ground shadow.
                            if(x==0||x==327||y==0||y==371)edge=true;
                        }
                    }
                    if(edge&&++edges<8)Console.WriteLine(pet+" edge "+a+" t="+t);
                    if(stage.Dragon&&a==Act.Poke&&Math.Abs(t-1.1)<step*.5) {
                        // Hot orange pixels in the rendered breath, beyond the blush and gold trim.
                        int orange=0;
                        for(int i=0;i<px.Length;i+=4)
                            if(px[i+2]>210&&px[i+1]>55&&px[i+1]<215&&px[i]<90)orange++;
                        Test(orange>80&&!edge,"visible fire plume within the stage");
                    }
                    if(flight&&Math.Abs(t-duration*.5)<step*.5)
                        Test(bottom>0&&bottom<Stage.Ground*.5-10,"dragon shoes and hem clear the ground in flight");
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


