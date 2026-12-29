using System;
namespace Nami
{
    internal enum Cel {
        Front, Blink, Back, Step, Pass, Skip, Smile, Wink, Pout, Jump, Plush,
        Sleep, Yawn, Doze, Stretch, Shy, Dance, Bow
    }
    internal enum Act {
        Idle, Greet, Pat, Poke, Leap, Hug, Twirl, Dance, Bow, Sleep, Wake, Walk,
        Drag, Drop, Peek, Nap, Sway, RestHug, RestSleep, ReleaseHug, RestSeal, ReleaseSeal, Rice, Drool,
        Baby, RestBaby, ReleaseBaby, RestDrool, ReleaseDrool
    }
    internal enum Fx { None, Hearts, Stars, Bubbles, Anger, Notes, Zzz, Surprise }
    internal struct Pose {
        public Act Action;
        public Fx Effect;
        public double Phase, Blink, Direction, Swing, Travel, Stride, Voice, SealOffset, HoldAge;
        public DragonFlight Flight;
        public bool IsSeal {get{return Action==Act.Poke||Action==Act.RestSeal||Action==Act.ReleaseSeal;}}
        public Pose(Cel cel):this() { Blink=cel==Cel.Blink?1:0; }
    }
    // Travel is expressed in seconds at cruise speed. Lift and landing are
    // stationary, even on a short hop constrained by the edge of the screen.
    internal struct DragonFlight {
        public const double CruiseSpeed=222;
        const double Launch=.48, Ramp=.44, Landing=.76;
        public double Travel,Speed,Lift,Turn,Spread,Settle;
        public static double Duration(double distanceTime) {
            return Launch+Math.Max(Ramp,distanceTime)+Ramp+Landing;
        }
        public static DragonFlight Sample(double t,double distanceTime) {
            double span=Math.Max(Ramp,distanceTime)+Ramp;
            double u=Motion.Limit(t-Launch,0,span);
            double remaining=span-u, peak=Math.Min(1,distanceTime/Ramp);
            double q=Math.Min(1,Math.Min(u,remaining)/Ramp);
            // Integral of smoothstep, mirrored for the braking ramp.
            double edge=Ramp*q*q*q*(1-.5*q);
            double travel=u<Ramp?peak*edge:remaining<Ramp?distanceTime-peak*edge:peak*(u-.5*Ramp);
            double land=t-Launch-span;
            return new DragonFlight {
                Travel=travel,Speed=peak*Motion.Smooth(q),
                Lift=Motion.Fade(t,.12,.54)*(1-Motion.Fade(land,0,.48)),
                Turn=Motion.Fade(t,.21,.52)*(1-Motion.Fade(land,-.05,.28)),
                Spread=Motion.Fade(t,0,.16)*(1-Motion.Fade(land,.32,.66)),
                Settle=Motion.Gate(t,0,.1,.11,.25)+Motion.Gate(land,.37,.5,.51,.71)
            };
        }
    }
    // All three paths use the same timeline. Automatic standby can stop
    // indefinitely, or reverse the partly formed statue on an early input.
    internal static class SealTiming {
        public const double Rise=.46, Frozen=1.54, Release=3.27, Lowered=4, End=4.8;
        public static double ReleaseOffset(double age) {
            return Motion.Limit((Frozen-age)/(Frozen-Rise),0,1)*(Lowered-Release);
        }
        public static double ReversePhase(double phase) {
            return Frozen-(phase-Release)*(Frozen-Rise)/(Lowered-Release);
        }
    }
    internal static class Motion {
        public const double DroolRecovery=3.44;
        public static double Limit(double n,double a,double b){return Math.Max(a,Math.Min(b,n));}
        public static double Smooth(double v){v=Limit(v,0,1);return v*v*(3-2*v);}
        public static double Fade(double t,double a,double b){return Smooth((t-a)/(b-a));}
        public static double Gate(double t,double a,double b,double c,double d){return Fade(t,a,b)*(1-Fade(t,c,d));}
        public static double Wave(double t,double period){return Math.Sin(t*2*Math.PI/period);}
        public static double Arc(double t,double start,double duration,double height){
            double q=Limit((t-start)/duration,0,1);return 4*q*(1-q)*height;
        }
        public static double Duration(Act a,bool claude=false) {
            switch(a) {
              case Act.Pat:return 2.48;
              case Act.Greet:return 2.36;
              case Act.Poke:return claude?SealTiming.End:2.5;
              case Act.Leap:return 1.73;
              case Act.Baby:case Act.Hug:return 6.6;
              case Act.Rice:return 6.4;
              case Act.Drool:return 4.8;
              case Act.Dance:return 4.95;
              case Act.Twirl:return 2.04;
              case Act.RestBaby:case Act.RestDrool:case Act.RestHug:case Act.RestSleep:case Act.RestSeal:
              case Act.Sleep:case Act.Drag:case Act.Idle:return double.PositiveInfinity;
              case Act.ReleaseDrool:return 4.8-DroolRecovery;
              case Act.ReleaseBaby:case Act.ReleaseHug:return 1.17;
              case Act.ReleaseSeal:return SealTiming.End-SealTiming.Release;
              case Act.Wake:return 2.45;
              case Act.Drop:return 1.04;
              case Act.Peek:return 3.1;
              case Act.Nap:return 15.8;
              case Act.Bow:return claude?4.9:2.1;
              case Act.Sway:return 2.73;
              default:return 3;
            }
        }
        public static double Blink(double t) {return Gate(t,0,.078,.107,.246);}
        public static Pose Sample(Act a,double t,double blink,double direction,double swing) {
            if(a==Act.Nap&&t>=13.35)return Sample(Act.Wake,t-13.35,0,0,0);
            if(a==Act.RestSeal)t=Math.Min(t,SealTiming.Frozen);
            if(a==Act.ReleaseSeal)t+=SealTiming.Release;
            Pose p=new Pose{Action=a,Phase=t,Blink=blink,Direction=direction,Swing=swing,Stride=1,Travel=t};
            switch(a) {
             case Act.Greet:if(t>.25&&t<1.65)p.Effect=Fx.Stars;break;
             case Act.Pat:if(t>.23&&t<2.2)p.Effect=Fx.Hearts;break;
             case Act.Rice:if(t>4.8&&t<5.8)p.Effect=Fx.Hearts;break;
             case Act.Poke:if(t>.24&&t<1.32)p.Effect=Fx.Anger;break;
             case Act.Leap:if(t>.15&&t<1.44)p.Effect=t<.73?Fx.Surprise:Fx.Bubbles;break;
             case Act.Hug:case Act.RestHug:if(t>.7&&t<2.8)p.Effect=Fx.Hearts;break;
             case Act.Twirl:case Act.Bow:if(t>.2&&t<1.77)p.Effect=Fx.Stars;break;
             case Act.Dance:if(t>.14&&t<4.64)p.Effect=t<3.52?Fx.Notes:Fx.Stars;break;
             case Act.RestSleep:case Act.Nap:case Act.Sleep:if(t>1.66)p.Effect=Fx.Zzz;break;
             case Act.Wake:if(t>1.20&&t<2.08)p.Effect=Fx.Bubbles;break;
             case Act.Drag:if(t<.64)p.Effect=Fx.Surprise;break;
             case Act.Drop:if(t<.67)p.Effect=Fx.Bubbles;break;
             case Act.Sway:if(t>1.66&&t<2.32)p.Effect=Fx.Hearts;break;
            }
            return p;
        }
    }
}
