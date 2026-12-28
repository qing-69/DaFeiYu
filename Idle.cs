using System;
using System.Runtime.InteropServices;

namespace Nami
{
    // Read the age of the most recent input in this Windows session. No key
    // events, global hooks, window titles, device identifiers or input log.
    internal static class SessionIdle
    {
        [StructLayout(LayoutKind.Sequential)]
        struct LastInputInfo { public uint cbSize, dwTime; }

        [DllImport("user32.dll", ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GetLastInputInfo(ref LastInputInfo info);

        internal static uint Elapsed(uint now, uint last)
        {
            // Both readings use the low 32 bits of the boot clock. A signed
            // TickCount may be negative, and the DWORD wraps every ~49.7 days.
            uint age=unchecked(now-last);
            // Ignore a sample slightly ahead of the clock, e.g. from another
            // input source, instead of treating it as weeks of inactivity.
            return age>uint.MaxValue-10000U ? 0U : age;
        }

        internal static uint? Read()
        {
            var info=new LastInputInfo{cbSize=(uint)Marshal.SizeOf(typeof(LastInputInfo))};
            if(!GetLastInputInfo(ref info))return null;
            return Elapsed(unchecked((uint)Environment.TickCount),info.dwTime);
        }
    }

    internal sealed partial class Pet
    {
        readonly Func<uint?> readIdle;
        double nextIdleCheck,sealOffset;
        double automaticAfter;
        bool wakeTap;
        bool Resting {get{return action==Act.RestHug||action==Act.RestSleep||action==Act.RestSeal;}}
        bool StoneHeld {get{return action==Act.RestSeal&&Scene.Current.Action==Act.RestSeal&&Scene.Current.Phase>=SealTiming.Frozen;}}

        // Only a pet interaction moves this deadline. Finishing an animation
        // may reschedule a random action, but must not shorten the quiet time.
        void RecordInteraction()
        {
            automaticAfter=Now+45;
        }

        bool AutoPaused(double now)
        {
            return pressed||dragging||panel!=null||now<automaticAfter;
        }

        void CheckActivity(double now)
        {
            if(Settings.IdleMinutes<=0) {
                LeaveRest();
                return;
            }
            // An explicit sleep command keeps its click-to-wake semantics.
            if(now<nextIdleCheck||pressed||dragging||action==Act.Drag||action==Act.Sleep)return;
            nextIdleCheck=now+(Resting?.12:.70);
            uint? idle=readIdle();
            if(!idle.HasValue)return; // A failed read is not an input event.
            if(idle.Value<(uint)Settings.IdleMinutes*60000U) {
                LeaveRest();
                return;
            }
            if(Resting||AutoPaused(now))return;
            int choice=rng.Next(Settings.Claude?3:2);
            EnterRest(choice==0?Act.RestHug:choice==1?Act.RestSleep:Act.RestSeal);
        }

        void EnterRest(Act pose)
        {
            // Choose once per absence. Never dispatch another random action
            // until a later input. The current animation may itself be a nap.
            if(Resting)return;
            double t=Now-Start;
            bool holding=pose==Act.RestHug&&action==Act.Hug&&t>.75&&t<5.36;
            bool asleep=pose==Act.RestSleep&&action==Act.Nap&&t>1.9&&t<13.35;
            if(action==Act.Walk){Constrain(Here());Store();}
            Begin(pose);
            if(holding||asleep)Start-=3;
            Scene.Line="";
            Scene.OpacityLine=0;
            hoverStart=0;
            sleepPause=-1;
            nextIdleCheck=Now+.12;
        }

        void LeaveRest()
        {
            if(!Resting)return;
            double age=Now-Start;
            // If an input arrives during the approach, ease straight back
            // instead of finishing a lie-down just to make her stand again.
            Act exit;
            if(action==Act.RestSeal)exit=age>=SealTiming.Rise?Act.ReleaseSeal:Act.Idle;
            else if(action==Act.RestSleep)exit=age>=1.52?Act.Wake:Act.Idle;
            else exit=age>=.62?Act.ReleaseHug:Act.Idle;
            Begin(exit);
            if(exit==Act.ReleaseSeal) {
                sealOffset=SealTiming.ReleaseOffset(age);
                Start-=sealOffset;
            }
            Scene.Line="";
            Scene.OpacityLine=0;
            hoverStart=0;
            hovered=true;
            nextWalk=Now+15;
            nextIdleCheck=Now+.70;
            nextFrame=0;
            ScheduleBlink();
        }
    }
}
