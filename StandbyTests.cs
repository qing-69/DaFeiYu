using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Nami {
    // Linked only into check.exe. Intervals are supplied directly so no test
    // has to inject global keystrokes or move the user's mouse.
    internal sealed partial class Pet {
        static uint? testAge=0;
        void PollAt(uint? age) {
            testAge=age;
            nextIdleCheck=0;
            Step();
        }
        void guiRestTest() {
            Test(SessionIdle.Read().HasValue,"Windows session input clock available");
            bool cat=Settings.Cat;
            ClosePanel();
            Begin(Act.Walk);
            PollAt(300000);
            Test(Resting,"rest interrupts walk in a live window");
            Test(Scene.Cat==cat&&(action==Act.RestHug||action==Act.RestSleep),"rest uses active character");
            Act selection=action;
            double x=Left;
            Start-=7200;
            PollAt(7500000);
            Test(Left==x&&action==selection&&Scene.Current.Action==selection,"two hour hold");
            PollAt(1);
            Test(!Resting&&!Sleeping&&nextWalk>Now,"input outside pet resumes normal schedule");
            Test(Settings.Cat==cat&&Scene.Cat==cat&&State.Load(directory).Cat==cat,"rest and wake preserve selection");
            Begin(Act.Idle);
            ShowPanel();
        }
        void StandbyTest() {
            string pet=Settings.Cat?"cat":"fish";
            Test(Settings.Cat==Scene.Cat,pet+" selected for standby");
            Test(SessionIdle.Read().HasValue,"native session query");
            Test(SessionIdle.Elapsed(19U,uint.MaxValue-30U)==50,"49 day rollover");
            Test(SessionIdle.Elapsed(0x80000010U,0x7ffffff0U)==32,"signed boundary");
            Test(SessionIdle.Elapsed(50,54)==0,"future tick");
            Test(SessionIdle.Elapsed(0x90001234U,0x90000000U)==4660,"negative TickCount");
            var folder=Path.Combine(directory,"config-"+pet);
            Directory.CreateDirectory(folder);
            string file=Path.Combine(folder,"settings.xml");
            File.WriteAllText(file,"<pet name='大肥鱼' size='0' wander='true' bubbles='false'/>");
            var legacy=State.Load(folder);
            Test(legacy.IdleMinutes==5&&legacy.Size==0&&legacy.Wander&&!legacy.Bubbles,"old preferences upgraded");
            foreach(string text in new[]{"", "-1", "2", "31", "not a number", "99000000000000"}) {
                File.WriteAllText(file,"<pet idleMinutes='"+text+"'/>");
                Test(State.Load(folder).IdleMinutes==5,"invalid timeout "+text);
            }
            foreach(int minutes in State.IdleChoices) {
                Settings.IdleMinutes=minutes;
                Test(Settings.Save(folder)&&State.Load(folder).IdleMinutes==minutes,"timeout round trip");
                var saved=State.Load(folder);
                Test(saved.Cat==Settings.Cat&&saved.PetName==Settings.PetName,"timeout change preserves "+pet);
                Begin(Act.Idle);
                if(minutes==0) {
                    PollAt(86400000);
                    Test(!Resting,"disabled");
                    continue;
                }
                uint limit=(uint)minutes*60000U;
                PollAt(limit-1);Test(!Resting,"just before timeout");
                PollAt(limit);Test(Resting,"exact timeout");
                PollAt(0);Test(!Resting,"first input");
            }
            Settings.IdleMinutes=5;
            Settings.Motion=false;
            Settings.Wander=true;
            Settings.Bubbles=false;
            Begin(Act.Idle);
            for(int i=0;i<100;i++) {
                nextWalk=Now+100;
                Start-=300;
                PollAt((uint)(i*912%4000));
                Test(action==Act.Idle,"using other apps never counts as idle");
            }
            pressed=true;
            PollAt(400000);
            Test(!Resting,"mouse held");
            pressed=false;
            dragging=true;Begin(Act.Drag);PollAt(400000);
            Test(action==Act.Drag,"drag not interrupted");
            dragging=false;
            Begin(Act.Sleep);Start-=7200;PollAt(7500000);PollAt(0);
            Test(action==Act.Sleep,"manual sleep stays manual");
            Begin(Act.Hug);Start-=7;nextWalk=Now+100;PollAt(0);
            Test(action==Act.Idle,Settings.Cat?"eating has an end":"regular hug has an end");
            Begin(Act.Nap);Start-=18;PollAt(0);
            Test(action==Act.Idle,"regular short nap has an end");
            int hugs=0,naps=0;
            for(int i=0;i<128;i++) {
                Settings.Motion=i%2==0;
                Settings.Wander=true;
                Begin(i%3==0?Act.Walk:Act.Idle);
                nextWalk=nextAuto=0;
                double x=Left,y=Top;
                PollAt(300000);
                Act chosen=action;
                if(chosen==Act.RestHug)hugs++;
                if(chosen==Act.RestSleep)naps++;
                Test(Resting&&Scene.Line==""&&action==Scene.Current.Action,"idle wins over random actions");
                double began=Start;
                PollAt(null);
                Test(action==chosen&&Start==began,"unknown input age leaves pose unchanged");
                foreach(uint seconds in new uint[]{1,7,17,120,21600,86400,604800}) {
                    Start=began-seconds;
                    nextWalk=nextAuto=0;
                    PollAt(300000+1000*seconds);
                    Test(action==chosen&&Scene.Current.Action==chosen&&Start==began-seconds,"no re-roll or restart");
                    Test(Left==x&&Top==y,"walking paused");
                    var bones=new Rig{Cat=Settings.Cat};
                    bones.Sample(Scene.Current,seconds,.7,-.8,false);
                    Test(chosen==Act.RestHug?bones.Bear>.99&&bones.Bed<.05:
                         seconds<2||bones.Bed>.99&&bones.Bear<.05,"rendered pose persists");
                }
                PollAt(3);
                Test(action==(chosen==Act.RestSleep?Act.Wake:Act.ReleaseHug),"correct exit");
                Test(Scene.Line.Length==0&&nextWalk>Now&&nextAuto>Now,"quiet return and no catch-up");
                Start-=3;PollAt(100);
                Test(action==Act.Idle&&!Resting,"back to normal");
            }
            Console.WriteLine(pet+" 128 separate idle periods: "+hugs+(Settings.Cat?" snacks, ":" hugs, ")+naps+" naps");
            Test(hugs>0&&naps>0&&hugs+naps==128,"both actions reached");
            foreach(Act pose in new[]{Act.RestHug,Act.RestSleep}) {
                // Match the current active pose, then let the idle timeout take over.
                Begin(pose==Act.RestHug?Act.Hug:Act.Nap);
                Start-=3;PollAt(0);
                EnterRest(pose);PollAt(300000);
                Test(action==pose&&Now-Start>=3&&Scene.Line.Length==0,pet+" continues a matching action");
                Start-=3600;PollAt(3900000);
                Test(Scene.Cat==Settings.Cat&&Scene.Current.Action==pose&&Resting,pet+" keeps the selected pose");
                PollAt(0);
                Test(action==(pose==Act.RestHug?Act.ReleaseHug:Act.Wake),pet+" releases the pose after input");
                Begin(Act.Idle);EnterRest(pose);
                PollAt(0);
                Test(action==Act.Idle,"early return during entry");
                EnterRest(pose);Start-=10;
                Settings.IdleMinutes=0;PollAt(600000);
                Test(!Resting,"disabling exits current automatic pose");
                Settings.IdleMinutes=5;
                var r=new Rig{Cat=Settings.Cat};
                double min=1000,max=-1000,maxBite=0,minBite=1;
                for(int i=0;i<300;i++){
                    double t=86401+i/30.0;
                    r.Sample(Motion.Sample(pose,t,0,0,0),t,0,0,false);
                    double v=r.HeadY;
                    min=Math.Min(min,v);max=Math.Max(max,v);
                    minBite=Math.Min(minBite,r.Bite);maxBite=Math.Max(maxBite,r.Bite);
                    Test(pose==Act.RestHug?r.Bear>.995:r.Bed>.995,"constant hold envelope");
                }
                Test(max-min>2,"motion alive during long holds");
                Test(Settings.Cat&&pose==Act.RestHug?maxBite-minBite>.8:maxBite==0,"only a resting cat nibbles");
            }
            Begin(Act.Idle);testAge=0;Settings.Motion=true;Settings.Wander=false;Settings.Bubbles=true;
        }
    }
}
