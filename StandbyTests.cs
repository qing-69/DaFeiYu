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
        void InteractionTest() {
            // Make both schedules overdue, even if the pet was just walking.
            Settings.Wander=Settings.Motion=true;
            Settings.IdleMinutes=5;
            testAge=0;
            double tap=Now;
            pressed=true;pressedAt=new Point(Width/2,Unit*307);
            FinishDrag(false);
            Test(action==Act.Pat&&automaticAfter>=tap+45&&automaticAfter<=Now+45,
                 "a tap starts 45 seconds of quiet time");
            double deadline=automaticAfter;
            nextWalk=0;Start-=3;Step();
            Test(action==Act.Idle&&automaticAfter==deadline,"no walk on the last frame of a pat");
            nextAuto=0;
            Automatic(deadline-.001);
            Test(action==Act.Idle,"walk blocked at 44.999 seconds");
            Automatic(deadline);
            Test(action==Act.Walk,"overdue walk allowed at 45 seconds");

            // A second interaction 40 seconds later must reset the full window.
            automaticAfter-=40;
            double originalEnd=automaticAfter;
            pressed=dragging=true;Begin(Act.Drag);
            double drop=Now;
            FinishDrag(false);
            Test(action==Act.Drop&&automaticAfter>=drop+45&&automaticAfter<=Now+45,
                 "releasing a drag restarts quiet time");
            Settings.Wander=false;
            Begin(Act.Idle);nextAuto=0;
            Automatic(originalEnd);
            Test(action==Act.Idle,"previous deadline is no longer valid");
            Automatic(automaticAfter-.001);
            Test(action==Act.Idle,"random action blocked at 44.999 seconds");
            Automatic(automaticAfter);
            Test(action!=Act.Idle&&action!=Act.Walk,"random actions resume at 45 seconds");

            Begin(Act.Idle);
            PollAt(300000);
            Test(!Resting,"even a stale idle reading cannot interrupt an interaction");
            nextIdleCheck=0;
            CheckActivity(automaticAfter-.001);
            Test(!Resting,"long standby is blocked at 44.999 seconds for "+Settings.Character);
            automaticAfter=0;
            PollAt(300000);
            Test(Resting,"standby is still available after quiet time");
            RecordInteraction();PollAt(0);
            Test(!Resting,"quiet time never delays wake-up");
            automaticAfter=0;
        }
        void guiRestTest() {
            Test(SessionIdle.Read().HasValue,"Windows session input clock available");
            var id=Settings.Character;
            ShowPanel();
            automaticAfter=0;
            PollAt(300000);
            Test(!Resting,"a long-open menu blocks standby");
            double closed=Now;
            ClosePanel();
            Test(automaticAfter>=closed+45,"menu dismissal restarts quiet time");
            Request(Act.Walk);
            Test(action==Act.Walk,"manual walk remains available during quiet time");
            automaticAfter-=300; // Advance the pet clock along with the simulated absence.
            PollAt(300000);
            Test(Resting,"rest interrupts walk in a live window");
            Test(Scene.Character==id&&(action==Act.RestHug||action==Act.RestSleep||
                 (id==CharacterId.Dragon&&(action==Act.RestBaby||action==Act.RestDrool))||
                 (id==CharacterId.Claude&&action==Act.RestSeal)),"rest uses active character "+id);
            Act selection=action;
            double x=Left;
            Start-=7200;
            PollAt(7500000);
            Test(Left==x&&action==selection&&Scene.Current.Action==selection,"two hour hold");
            PollAt(1);
            Test(!Resting&&!Sleeping&&nextWalk>Now,"input outside pet resumes normal schedule");
            Test(Settings.Character==id&&Scene.Character==id&&State.Load(directory).Character==id,"rest and wake preserve selection "+id);
            if(id==CharacterId.Claude) {
                Begin(Act.Idle);EnterRest(Act.RestSeal);Start-=7200;PollAt(7500000);
                Test(Resting&&Scene.Current.Action==Act.RestSeal&&Scene.Line=="","Claude holds a silent statue in a live window");
                ShowPanel();
                Test(panel!=null&&action==Act.ReleaseSeal&&!Resting&&Scene.Line=="","right click unseals and opens the menu");
                ClosePanel();Start-=2;PollAt(1);
                Test(action==Act.Idle,"Claude resumes after opening the menu");
            }
            if(id==CharacterId.Dragon) {
                foreach(Act pose in new[]{Act.RestBaby,Act.RestDrool}) {
                    Begin(Act.Idle);EnterRest(pose);Start-=7200;PollAt(7500000);
                    ShowPanel();
                    Test(panel!=null&&!Resting&&action==ExpectedRelease(pose),"right click interrupts "+pose);
                    ClosePanel();Start-=2;PollAt(1);
                    Test(action==Act.Idle,"normal activity after "+pose);
                }
            }
            Begin(Act.Idle);
            ShowPanel();
        }
        static Act ExpectedRelease(Act pose) {
            switch(pose) {
                case Act.RestHug:return Act.ReleaseHug;
                case Act.RestSleep:return Act.Wake;
                case Act.RestSeal:return Act.ReleaseSeal;
                case Act.RestBaby:return Act.ReleaseBaby;
                case Act.RestDrool:return Act.ReleaseDrool;
                default:throw new ArgumentOutOfRangeException("pose");
            }
        }
        void AutomaticBabyTest() {
            Settings.Motion=true;Settings.Wander=false;
            int babies=0;
            for(int i=0;i<160;i++) {
                Begin(Act.Idle);nextAuto=0;
                Automatic(Now);
                Test(!Resting&&action!=Act.Idle&&Scene.Line==""&&!double.IsInfinity(Motion.Duration(action,Settings.Claude)),
                     "regular automatic action stays silent and finite");
                if(action!=Act.Baby)continue;
                babies++;
                Start-=Motion.Duration(Act.Baby)+.1;PollAt(0);
                Test(action==Act.Idle,"the random baby hug ends without a wake event");
            }
            Test((babies>0)==Settings.Dragon,"only the dragon can randomly cuddle the baby");
        }
        void DragonHoldTest(Act pose) {
            bool baby=pose==Act.RestBaby;
            Begin(baby?Act.Baby:Act.Drool);Start-=2.5;PollAt(0);
            EnterRest(pose);PollAt(300000);
            var rig=new Rig{Dragon=true};
            rig.Sample(Scene.Current,0,0,0,false);
            Test(action==pose&&(baby?rig.Baby>.9&&rig.Bear>.9:rig.Dazed>.9&&rig.DripR>.75),
                "standby continues the matching animation without replaying the entrance "+pose);
            for(int i=0;i<150;i++) {
                double t=86401+i/30.0;
                rig.Sample(Motion.Sample(pose,t,0,0,0),t,.8,-.3,false);
                Test(baby?rig.Baby>.98&&rig.Bear>.98&&rig.EggLight==0&&rig.Dazed<.01:
                    rig.Dazed>.98&&rig.DripL>.75&&rig.DripR>.75&&rig.Bear<.01&&rig.Baby<.01,
                    "unbroken hold after one day "+pose);
            }
            Start-=86400;PollAt(0);
            Act release=ExpectedRelease(pose);
            Test(action==release&&!Resting&&Scene.Current.HoldAge>=86400,"input releases "+pose);
            for(int i=0;i<=60;i++) {
                double t=i/30.0;
                Act act=t<Motion.Duration(release)?release:Act.Idle;
                var sample=Motion.Sample(act,t,0,0,0);
                if(act==release)sample.HoldAge=86406;
                rig.Sample(sample,86406+t,0,0,false);
                if(i==0)Test(baby?rig.Baby>.98&&rig.BabyTime==86406:rig.DripL>.75&&rig.DripR>.75,
                    "the release begins at the held pose "+pose);
            }
            Test(rig.Bear<.01&&rig.Baby<.01&&rig.Dazed<.01&&rig.DripL<.01&&rig.DripR<.01,"wake clears "+pose);
            Begin(Act.Idle);EnterRest(pose);PollAt(0);
            Test(action==Act.Idle,"immediate input cancels "+pose);
            EnterRest(pose);Start-=12;Settings.IdleMinutes=0;PollAt(600000);
            Test(action==release&&!Resting,"disabling standby ends "+pose);
            Settings.IdleMinutes=5;
        }
        void StandbyTest() {
            var id=Settings.Character;
            string pet=id.ToString().ToLowerInvariant();
            Test(id==Scene.Character,pet+" selected for standby");
            Test(SessionIdle.Read().HasValue,"native session query");
            Test(SessionIdle.Elapsed(19U,uint.MaxValue-30U)==50,"49 day rollover");
            Test(SessionIdle.Elapsed(0x80000010U,0x7ffffff0U)==32,"signed boundary");
            Test(SessionIdle.Elapsed(50,54)==0,"future tick");
            Test(SessionIdle.Elapsed(0x90001234U,0x90000000U)==4660,"negative TickCount");
            InteractionTest();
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
                Test(saved.Character==id&&saved.PetName==Settings.PetName,"timeout change preserves "+pet);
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
            Test(action==Act.Idle,pet+" manual prop action ends");
            Begin(Act.Nap);Start-=18;PollAt(0);
            Test(action==Act.Idle,"regular short nap has an end");
            AutomaticBabyTest();
            int hugs=0,naps=0,seals=0,babies=0,drools=0;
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
                if(chosen==Act.RestSeal)seals++;
                if(chosen==Act.RestBaby)babies++;
                if(chosen==Act.RestDrool)drools++;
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
                    var bones=new Rig{Cat=Settings.Cat,Claude=Settings.Claude,Dragon=Settings.Dragon};
                    bones.Sample(Scene.Current,seconds,.7,-.8,false);
                    if(chosen==Act.RestSeal) {
                        Test(Settings.Claude&&bones.Bed<.05&&bones.Bear<.05&&bones.Wow>.85&&
                             (seconds<2||Math.Abs(Scene.Current.Phase-1.54)<.001),"Claude stays petrified until input");
                    } else if(chosen==Act.RestBaby) {
                        Test(Settings.Dragon&&bones.Dazed<.01&&(seconds<2||bones.Baby>.95&&bones.Bear>.95),"baby remains in arms");
                    } else if(chosen==Act.RestDrool) {
                        Test(Settings.Dragon&&bones.Dazed>.95&&bones.Bear<.01&&
                            (seconds<2||bones.DripL>.75&&bones.DripR>.75),"blank eyes and both drops persist");
                    } else Test(bones.Tea==0&&(chosen==Act.RestHug?bones.Bear>.99&&bones.Bed<.05:
                         seconds<2||bones.Bed>.99&&bones.Bear<.05),pet+" rendered pose persists");
                    if(Settings.Dragon)
                        Test(chosen==Act.RestHug?bones.EggLight>.1&&bones.GazeY>.8:bones.EggLight==0,
                             "only the resting egg glows after "+seconds+" seconds");
                }
                PollAt(3);
                Test(action==ExpectedRelease(chosen),"correct exit");
                Test(Scene.Line.Length==0&&nextWalk>Now&&nextAuto>Now,"quiet return and no catch-up");
                Start-=3;PollAt(100);
                Test(action==Act.Idle&&!Resting,"back to normal");
            }
            string held=Settings.Dragon?" egg hugs, ":Settings.Claude?" reads, ":Settings.Cat?" snacks, ":" hugs, ";
            Console.WriteLine(pet+" 128 separate idle periods: "+hugs+held+naps+" naps, "+seals+" seals, "+babies+" baby hugs, "+drools+" drools");
            Test(hugs>0&&naps>0&&(seals>0)==Settings.Claude&&(babies>0)==Settings.Dragon&&
                 (drools>0)==Settings.Dragon&&hugs+naps+seals+babies+drools==128,pet+" all and only its idle actions reached");
            if(Settings.Dragon) {
                DragonHoldTest(Act.RestBaby);
                DragonHoldTest(Act.RestDrool);
            }
            if(Settings.Claude) {
                Begin(Act.Idle);EnterRest(Act.RestSeal);PollAt(0);
                Test(action==Act.Idle,"immediate input cancels statue entry");
                EnterRest(Act.RestSeal);Start-=.90;PollAt(0);
                Test(action==Act.ReleaseSeal&&!Resting&&Scene.Current.Phase>SealTiming.Release&&
                     Scene.Current.Phase<SealTiming.Lowered,"input during petrification skips the full hold");
                Test(Scene.Current.SealOffset>0&&Math.Abs(SealTiming.ReversePhase(Scene.Current.Phase)-.90)<.06,
                     "the release front resumes at the point of interruption");
                Start-=2;PollAt(10);
                Test(action==Act.Idle,"early statue release finishes");
                EnterRest(Act.RestSeal);Start-=3600;PollAt(null);
                Test(Resting&&action==Act.RestSeal,"unknown input age does not unseal");
                Settings.IdleMinutes=0;PollAt(3900000);
                Test(action==Act.ReleaseSeal&&!Resting,"disabling standby unseals Claude");
                Settings.IdleMinutes=5;
            }
            foreach(Act pose in new[]{Act.RestHug,Act.RestSleep}) {
                // Match the current active pose, then let the idle timeout take over.
                Begin(pose==Act.RestHug?Act.Hug:Act.Nap);
                Start-=3;PollAt(0);
                EnterRest(pose);PollAt(300000);
                Test(action==pose&&Now-Start>=3&&Scene.Line.Length==0,pet+" continues a matching action");
                Start-=3600;PollAt(3900000);
                Test(Scene.Character==id&&Settings.Character==id&&Scene.Current.Action==pose&&Resting,pet+" keeps the selected pose");
                PollAt(0);
                Test(action==(pose==Act.RestHug?Act.ReleaseHug:Act.Wake),pet+" releases the pose after input");
                Begin(Act.Idle);EnterRest(pose);
                PollAt(0);
                Test(action==Act.Idle,"early return during entry");
                EnterRest(pose);Start-=10;
                Settings.IdleMinutes=0;PollAt(600000);
                Test(!Resting,"disabling exits current automatic pose");
                Settings.IdleMinutes=5;
                var r=new Rig{Cat=Settings.Cat,Claude=Settings.Claude,Dragon=Settings.Dragon};
                double min=1000,max=-1000,maxBite=0,minBite=1,minPage=1,maxPage=0,minGlow=1,maxGlow=0;
                for(int i=0;i<300;i++){
                    double t=86401+i/30.0;
                    r.Sample(Motion.Sample(pose,t,0,0,0),t,0,0,false);
                    double v=r.HeadY;
                    min=Math.Min(min,v);max=Math.Max(max,v);
                    minBite=Math.Min(minBite,r.Bite);maxBite=Math.Max(maxBite,r.Bite);
                    minPage=Math.Min(minPage,r.Page);maxPage=Math.Max(maxPage,r.Page);
                    minGlow=Math.Min(minGlow,r.EggLight);maxGlow=Math.Max(maxGlow,r.EggLight);
                    Test(pose==Act.RestHug?r.Bear>.995:r.Bed>.995,"constant hold envelope");
                }
                Test(max-min>2,"motion alive during long holds");
                Test(Settings.Cat&&pose==Act.RestHug?maxBite-minBite>.8:maxBite==0,"only a resting cat nibbles");
                Test(Settings.Claude&&pose==Act.RestHug?maxPage-minPage>.8:maxPage==0,
                    "only Claude turns pages while reading, even after a day of standby");
                Test(Settings.Dragon&&pose==Act.RestHug?maxGlow-minGlow>.75:maxGlow==0,
                    "only the dragon's egg continues to pulse after a day of standby");
                if(Settings.Dragon&&pose==Act.RestHug) {
                    for(int i=0;i<=35;i++) {
                        double t=i/30.0;
                        r.Sample(Motion.Sample(Act.ReleaseHug,t,0,0,0),86411+t,0,0,false);
                    }
                    Test(r.Bear<.02&&r.EggLight<.02,"dragon puts away the egg and glow on wake-up");
                }
            }
            Begin(Act.Idle);testAge=0;Settings.Motion=true;Settings.Wander=false;Settings.Bubbles=true;
        }
    }
}
