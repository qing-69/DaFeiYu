using System;
namespace Nami
{
    // World coordinates are cel pixels, rotation values are degrees. Each channel
    // retains its own velocity across gestures, even if a click interrupts a pose.
    sealed class Rig {
        public bool Cat,Claude,Dragon;
        public double Wing,Glide,EggLight,Dazed,DripL,DripR,Shy,Baby,BabyTime,Fire;
        public double Tea,Sip,Page,TurnPage;
        public double Rice,RiceLift,RiceEaten,RiceChew;
        public double Bite, Snack, Growl, Phase, Paw, Twitch;
        public double Hips,ChestX,BodyY,HeadX,HeadY,Roll,HairR,HairL,Tail,Fin,EarL,EarR,CurlL,CurlR,Tuft,Lean,Skirt;
        public double LegL,LegR,LiftL,LiftR,SlideL,SlideR,UpperL,UpperR,ElbowL,ElbowR,HandL,HandR;
        public double GazeX,GazeY,LidL,LidR,Happy,Pout,Wow,Mouth,Blush;
        public double Bear,Snuggle,HugRoll,X,Y,Yaw,Bed,Effect,TurnBank;
        readonly double[] values=new double[61],velocities=new double[61];
        double last=-5,dt;
        static double Fade(double t,double a,double b){return Motion.Fade(t,a,b);}
        static double K(double t,double a,double b,double c,double d){return Motion.Gate(t,a,b,c,d);}
        static double W(double t,double period){return Motion.Wave(t,period);}
        static double Clamp(double x){return Motion.Limit(x,0,1);}
        // Exact damped oscillator for a constant goal over a display tick.
        double Joint(int i,double target,double freq,double drag) {
            if(dt<0){velocities[i]=0;return values[i]=target;}
            double omega=6.28318530718*freq,decay=drag*omega;
            double k=omega*Math.Sqrt(1-drag*drag);
            double x=values[i]-target,v=velocities[i];
            double e=Math.Exp(-dt*decay),c=Math.Cos(dt*k),s=Math.Sin(dt*k)/k;
            velocities[i]=e*(v*c-(decay*v+omega*omega*x)*s);
            return values[i]=target+e*(x*c+(v+decay*x)*s);
        }
        public void Reset(){last=-5;}
        public void Sample(Pose p,double clock,double lookX,double lookY,bool still) {
            dt=clock-last;last=clock;
            if(dt<0||dt>.30||still)dt=-1;
            double t=p.Phase, time=still?0:clock;
            double air=still?0:Math.Sin(time*1.94+.18*Math.Sin(time*1.94)+.18*Math.Sin(time*.8));
            double sway=still?0:W(time,5.4)+.25*W(time,3.23);
            double flow=still?0:W(time,2.78)+.28*W(time,1.5);
            if(Claude&&p.IsSeal) {
                double live=1-K(t,.02,.18,4.02,4.62);
                air*=live;sway*=live;flow*=live;
                p.Blink*=live;p.Voice=0;
            }
            double breath=air*2.9;
            double upperL=2.7*air+1.6*sway,upperR=2.7*air-1.6*sway;
            double armL=1.8*flow,armR=-1.8*flow,openL=0,openR=0;
            double kickL=0,kickR=0,liftL=0,liftR=0;
            double x=0,y=0,weight=3.7*sway,head=1.7*sway,lean=1.0*sway,bend=0,nod=0;
            double closeL=0,closeR=0,blush=.1,happy=.04,pout=0,wow=0;
            double mouth=still?.32:.23+.12*air+.10*W(time,6.2);
            double wag=0,ear=0,prop=0,yaw=0,bed=0,bank=0,look=1,sweep=0;
            double a,b,c,h,u;
            double bite=0,snack=0,claws=0,tea=0,sip=0,page=0,turnPage=0;
            double rice=0,lift=0,eaten=0,chewRice=0,glow=0;
            double dazed=0,dripL=0,dripR=0,wingBeat=0,glide=0,shy=0,baby=0;
            Phase=t;Growl=Fire=0;
            Twitch=Cat&&!still?Motion.Arc(time%5.6,2.09,.23,10)-Motion.Arc(time%5.6,2.34,.16,4):0;
            switch(p.Action){
                case Act.Greet:
                    a=K(t,.02,.39,1.51,1.98);b=K(t,.29,.5,1.24,1.64);c=K(t,1.56,1.91,1.94,2.32);
                    upperL+=a*(46+6*W(t,.73));armL+=a*(56+19*W(t-.09,.49));openL=a;
                    upperR+=a*18; armR+=a*3;
                    closeL=c;closeR=Math.Max(c,b);
                    happy=a;head+=a*(6.6+2.2*W(t,.91));lean+=3.4*a;
                    weight+=a*5;kickL=a*23;liftL=a*17;blush+=a*.43;
                    y-=Motion.Arc(t,.18,.47,22);bend+=c*6;nod+=c*10;
                    mouth+=a*.55; wag=5*a;look=1-.74*a;break;
                case Act.Pat:
                    if(Dragon) {
                        // A quick blink, then an averted glance. The hands and
                        // blush follow, and the eyes return before the hands.
                        p.Blink=0;p.Voice=0;
                        a=K(t,.09,.38,1.72,2.18);
                        b=K(t,.03,.12,.15,.30);
                        shy=K(t,.14,.75,1.79,2.36);
                        lookX=(1-a)*lookX+a*(.84+.05*W(t,1.52));
                        lookY=(1-a)*lookY+.88*a;
                        closeL=closeR=.87*b+.11*a;
                        blush+=.94*K(t,.09,.54,1.84,2.38);
                        head+=a*(4.4+.9*W(t,2));nod=6*a-4*b;bend=4*shy;
                        weight+=3*a;lean+=1.5*a;ear-=7*shy;
                        happy=.05+.34*a;mouth=.14+.38*b;
                        wag+=5*shy*W(t,1.4);
                        break;
                    }
                    a=K(t,.015,.37,1.97,2.40);b=K(t,.17,.4,1.88,2.22);
                    h=W(t-.25,1.22);
                    happy=a;closeL=closeR=b;blush=.92*a;mouth=.16+a*(.5+.25*W(t,.60));
                    weight+=4*h*a;head+=a*(8.1*h-2.8);nod=a*(3.4+4.5*W(t,.61));
                    upperL+=a*(10+6*h);upperR+=a*(10-6*h);
                    armL+=a*(143-7*h);armR+=a*(143+7*h);
                    ear=-6*a;wag=a*9*W(t,.65);look=1-a;
                    break;
                case Act.RestSeal:case Act.ReleaseSeal:
                case Act.Poke:
                    if(!Claude&&p.Action!=Act.Poke)break;
                    if(Dragon) {
                        // Puff the cheeks before opening the mouth. The first
                        // burst pushes her shoulders back, then the wings settle.
                        p.Blink=0;p.Voice=0;
                        a=K(t,.02,.29,.39,.56);
                        b=K(t,.37,.57,1.72,2.04);
                        c=K(t,1.90,2.04,2.09,2.35);
                        double kick=K(t,.45,.57,.61,.86);
                        Fire=K(t,.46,.70,1.70,2.08);
                        h=b*W(t-.1,.35);
                        lookX=.84*b;lookY=.29*b;
                        closeL=closeR=.85*K(t,.02,.11,.16,.29)+.18*b+.9*c;
                        pout=.89*a+.55*b;blush+=.74*a+.46*b;
                        mouth=.07+.93*b;happy=.05+.41*c;
                        head+=-6*a+5*b-3*kick+.8*h-2*c;
                        nod+=-7*a+3*b-3*kick+6*c;
                        bend+=-4*a+2*b+7*c;
                        weight+=-4*a-6*b-5*kick;
                        lean+=-3*a-2*b-4*kick+.6*h;
                        upperL+=-16*a+25*b+8*kick;upperR+=-16*a+12*b+6*kick;
                        armL+=-13*a+14*b;armR+=-13*a+5*b;
                        wingBeat=8*a+14*b+4*h;
                        wag+=4*a+7*b*W(t,.64);ear-=8*c;
                        break;
                    }
                    if(Claude) {
                        // Recoil, freeze mid-gesture, then catch her balance.
                        a=K(t,.02,.21,4.02,4.57);
                        b=K(t,0,.076,.085,.185);
                        c=K(t,4.01,4.13,4.19,4.43);
                        look=1-a;head+=a*5-6*b-8*c;
                        upperL+=a*54;upperR+=a*42;armL+=a*39;armR+=a*27;
                        nod-=7*a+5*b-16*c;bend+=8*b+10*c;
                        closeL=closeR=Math.Max(b,c);wow=a*(1-c);happy=c;
                        blush=.36*a;mouth=.22+.71*a;
                        y=-Motion.Arc(t,.075,.288,27)-Motion.Arc(t,4.19,.34,14);
                        break;
                    }
                    if(Cat) {
                        // A sharp recoil followed by two forward hisses. Hold eye
                        // contact, then let the paws drop and the ears spring back.
                        a=K(t,.09,.36,1.81,2.28);
                        b=K(t,.01,.095,.11,.23);
                        c=K(t,.28,.46,.65,.98)+K(t,1.00,1.17,1.38,1.72);
                        Growl=c;claws=K(t,.08,.41,1.79,2.31);
                        head+=-4*b+a*(-3.2+3*W(t,1.21))+1.9*W(t,.15)*c;
                        x+=a*2*W(t,.16)*c;
                        closeL=closeR=b*.83;
                        look=1-a;weight-=2*a;
                        nod+=-11*b+4*a+6*c;bend+=-5*b+3*a;
                        pout=a;blush=.77*a;ear=-13*a-4*c;
                        mouth=.08+.48*a+.44*c;wag=-18*a+6*a*W(t,.39);
                        break;
                    }
                    a=K(t,.07,.38,1.67,2.09);b=K(t,.03,.16,.18,.45);
                    head-=a*7;look=1-a;closeL=b*.69;closeR=b*.52;
                    lookX=-.76*a+lookX*look;look=1;
                    weight-=a*6;lean-=a*2.7;x=4*Math.Sin(29*t)*Math.Exp(-5*t);
                    upperL-=a*19;upperR-=a*19;armL-=a*45;armR-=a*45;
                    pout=a;blush=.7*a;wow=b;mouth=0;ear=11*a;wag=a*7*W(t,.45);
                    yaw=180*K(t,1.31,1.77,1.98,2.45);
                    break;
                case Act.Leap:
                    a=K(t,.13,.34,.68,1.06);b=K(t,0,.13,.14,.26);c=K(t,.79,.93,.95,1.28);
                    y=-Motion.Arc(t,.15,.73,104)-Motion.Arc(t,.88,.27,13);
                    upperL+=a*89;upperR+=a*89;armL+=a*7;armR+=a*7;openL=openR=a;
                    kickL=a*28;kickR=a*15;liftL=a*23;liftR=a*11;
                    bend=10*(b+c);nod+=9*(b+c)-a*5;
                    closeL=closeR=b+c*.9;wow=a;head-=a*5;wag=-12*a;ear=9*a;look=1-a;
                    break;
                case Act.Baby:case Act.RestBaby:case Act.ReleaseBaby:
                    if(!Dragon)break;
                    // Follow the baby's own clock through a long hold and
                    // the release, so both faces lean in at the same time.
                    BabyTime=t+p.HoldAge;
                    u=p.Action==Act.RestBaby?Math.Min(t,3):p.Action==Act.ReleaseBaby?t+5.36:t;
                    prop=baby=a=K(u,.06,.85,5.68,6.42);
                    b=K(BabyTime%6.6,2.36,2.85,3.79,4.35)*a;
                    h=W(BabyTime,3.4);
                    lookX=(1-a)*lookX+.24*h*a;lookY=(1-a)*lookY+.88*a;
                    closeL=closeR=b;happy=.06+.54*a+.4*b;blush=.1+.59*a+.29*b;
                    head+=a*4.4*h-6*b;weight+=a*4.5*h;
                    nod=4*a+4*b;bend=2*a;mouth*=1-.76*a;
                    ear=6*b;wag+=6*a*W(BabyTime,2.6);break;
                case Act.Hug:case Act.RestHug:case Act.ReleaseHug:
                    if(Dragon) {
                        // Rock the egg, look down when it glows and nuzzle it.
                        bool keep=p.Action==Act.RestHug;
                        u=keep?Math.Min(t,3):p.Action==Act.ReleaseHug?t+5.36:t;
                        prop=a=K(u,.07,.85,5.68,6.42);
                        h=keep?time:t;
                        double rock=W(h,3.26),nuzzle=K(keep?t%5.8:u,1.79,2.34,3.76,4.53);
                        glow=a*(.22+.67*nuzzle+.11*W(h,.98));
                        lookX=(1-a)*lookX+.32*rock*a;lookY=(1-a)*lookY+.88*a;
                        closeL=closeR=nuzzle;happy=a*(.38+.62*nuzzle);
                        blush=.8*a;head+=a*(4.4*rock-6*nuzzle);weight+=a*4.2*rock;
                        nod=a*(5+5*nuzzle);bend=3*a;mouth*=1-.82*a;
                        wag+=5*a*W(h,2.36);ear=4*nuzzle;break;
                    }
                    if(Claude) {
                        // Scan each line from left to right, then look toward the
                        // raised leaf. Long idle sessions turn a page periodically.
                        bool rest=p.Action==Act.RestHug,release=p.Action==Act.ReleaseHug;
                        u=rest?Math.Min(t,3):release?t+5.36:t;
                        prop=a=K(u,.05,.78,5.65,6.43);
                        double leaf=rest?(t+.4)%5.1-.4:t<3.85?t:t-2.3;
                        if(!release) {
                            page=K(leaf,2.26,3.02,3.42,3.46);
                            turnPage=K(leaf,2.02,2.44,3.03,3.38);
                        }
                        double line=(t+.08)%1.12;
                        double scan=-.67+1.30*K(line,0,.86,.91,1.12);
                        lookX=(1-a)*lookX+a*(scan*(1-turnPage)+turnPage*(.69-1.25*page));
                        lookY=(1-a)*lookY+a*(.86-.17*turnPage);
                        head+=a*(5.1+1.32*W(t,4.61));nod+=a*(6+1.5*W(t,2.57));
                        bend=a*2.6;weight+=2.4*a*W(t,3.11);blush=.18*a;
                        mouth=.06;happy=.13*a;closeL=closeR=.83*K(leaf,3,3.09,3.12,3.25)*a;
                        p.Voice=0;break;
                    }
                    if(Cat) {
                        // Keep a quiet nibbling loop for standby, but take a
                        // finite number of bites during a direct interaction.
                        u=p.Action==Act.ReleaseHug?t+5.36:t;
                        double reach=p.Action==Act.RestHug?Math.Min(t,3):u;
                        prop=a=K(reach,.06,.77,5.68,6.4);
                        double cycle=(u-.72)/1.36;
                        double chew=cycle-Math.Floor(cycle);
                        double eating=Fade(u,.68,.94)*(p.Action==Act.RestHug?1:1-Fade(u,5.43,5.84));
                        bite=eating*K(chew,0,.26,.39,.65);
                        snack=p.Action==Act.RestHug?.22-.19*W(u,5.44):Fade(u,1.12,5.46);
                        closeL=closeR=eating*(.96*K(chew,.21,.36,.55,.77));
                        mouth=.16+.81*bite+.22*(1+W(u,.32))*eating*(1-bite);
                        happy=a;blush=.73*a;
                        head+=a*(3.7*W(u,2.72)-1.7);bend+=a*4;
                        nod+=7*a+6*bite+1.7*W(u,.34)*a;
                        weight+=a*3*W(u,3.1);
                        wag+=a*(6*W(u,.83)-6);ear=6*bite;look-=a;
                        break;
                    }
                    // Keep the plush held as long as the session stays idle. Only
                    // the arm envelope is held; breathing, hair and head keep moving.
                    u=p.Action==Act.RestHug?Math.Min(t,3):p.Action==Act.ReleaseHug?t+5.36:t;
                    a=K(u,.08,.63,5.86,6.43);prop=K(u,.16,.70,5.76,6.31);
                    closeL=closeR=K(u,.36,.76,5.39,5.92);happy=a;
                    h=p.Action==Act.Hug?4*W(t,2.87):2.55*W(time,5.8)+.44*air;
                    bend=a*5;nod=a*5;blush=a*.72;head+=a*(-5.4+h);weight+=a*h;
                    upperL-=a*11;upperR-=a*11;armL-=a*107;armR-=a*107;
                    if(p.Action==Act.Hug)mouth+=.2*a;else mouth*=1-.92*a;
                    look-=a;break;
                case Act.Drool:case Act.RestDrool:case Act.ReleaseDrool:
                    if(!Dragon)break;
                    // Hold the expression, not the breathing or the beads.
                    // The recovery starts only on input in the standby path.
                    double drift=t+p.HoldAge;
                    if(p.Action==Act.RestDrool)t=Math.Min(t,Motion.DroolRecovery);
                    if(p.Action==Act.ReleaseDrool)t+=Motion.DroolRecovery;
                    // The look changes under two directed blinks. Let the
                    // shoulders sag and the head drift before a quick gulp.
                    p.Blink=0;p.Voice=0;
                    a=K(t,.20,.78,3.64,4.08);
                    b=K(t,.02,.15,.20,.35);
                    c=K(t,3.59,3.80,3.90,4.16);
                    double recover=K(t,3.90,4.12,4.20,4.55);
                    dazed=K(t,.28,.41,3.81,3.94);
                    closeL=closeR=K(t,.15,.27,.40,.55)+K(t,3.62,3.78,3.93,4.10);
                    dripL=K(t,.73,1.50,3.58,3.81)*(.92+.08*W(drift-.16,1.24));
                    dripR=K(t,1.01,1.82,3.53,3.76)*(.93+.07*W(drift-.41,1.07));
                    if(p.Action==Act.ReleaseDrool) {
                        dripL*=Fade(p.HoldAge,.73,1.50);
                        dripR*=Fade(p.HoldAge,1.01,1.82);
                    }
                    look=1-a;lookY=-.8*b;
                    mouth=.16+.49*b+.58*recover;happy=.04+.52*recover;
                    blush=.10+.83*a+.56*c+.56*recover;
                    h=W(drift-.13,2.7);
                    head+=a*(-3.2+4.6*h)+4*b+5*c-4.8*recover;
                    nod+=-6*b+a*(5+2.2*W(drift,1.48))+7*c-6*recover;
                    weight+=a*(4.8*h-2);lean+=a*(1.6*h-1.5);
                    bend+=a*6+3*c-2*recover;
                    upperL+=13*b-a*(16+4*h)+29*recover;
                    upperR+=13*b-a*(18-4*h)+26*recover;
                    armL-=a*29-9*c;armR-=a*23-9*c;
                    ear+=8*b-20*a+15*recover;wag+=a*(4*W(drift,1.27)-4)+9*recover;
                    y-=Motion.Arc(t,3.91,.35,13);
                    break;
                case Act.Rice:
                    if(Cat||Claude||Dragon)break;
                    // Bring the bowl to the lips twice, leaving time to chew
                    // and look back at the rice between the two mouthfuls.
                    a=rice=K(t,.04,.75,5.53,6.28);
                    b=lift=K(t,1.04,1.70,1.99,2.51)+K(t,3.17,3.76,4.05,4.59);
                    eaten=.47*Fade(t,1.78,2.05)+.53*Fade(t,3.84,4.12);
                    double chewing=K(t,1.96,2.18,2.96,3.16)+K(t,4.02,4.24,4.92,5.10);
                    chewRice=chewing*(.5+.5*W(t-.02,.35));
                    c=K(t,1.49,1.75,2.19,2.57)+K(t,3.59,3.80,4.33,4.69);
                    double pleased=K(t,4.89,5.18,5.59,6.09);
                    double open=K(t,1.24,1.63,1.78,1.94)+K(t,3.31,3.68,3.84,4.01);
                    lookX*=1-a;lookY=lookY*(1-a)+a*(.83-.52*b);
                    happy=.32*a+.57*c+pleased;
                    closeL=closeR=c+pleased;
                    mouth=mouth*(1-a)+a*(.08+.85*open+.19*chewRice)+.65*pleased;
                    blush+=.36*a+.38*c+.28*chewing+.43*pleased;
                    nod+=a*(2+7*b+3*chewRice-6*pleased);
                    head+=a*(2.7*W(t,3.97)+3.5*pleased);
                    weight+=3*a*W(t,3.97);bend+=a*(2+2*b);
                    ear+=6*c-6*pleased;wag+=a*(6*W(t,.97)+8*pleased);
                    y-=Motion.Arc(t,5.02,.46,11);
                    p.Voice=0;break;
                case Act.Bow:
                    if(Claude) {
                        // One hand keeps the saucer level while the other lifts,
                        // tilts, and returns the cup. Pause for a contented blink.
                        a=tea=K(t,.06,.66,4.11,4.78);
                        b=sip=K(t,.98,1.84,2.64,3.52);
                        c=K(t,1.55,1.97,2.87,3.43);
                        head+=a*3.7+b*2.2;weight-=a*3;
                        bend+=3*a;nod+=a*5+b*3-c*8;
                        closeL=closeR=c;blush=.54*a;happy=.62*a;
                        lookX=lookX*(1-a)+.28*a;lookY=lookY*(1-a)+.87*a;
                        mouth=.05+.35*K(t,3.10,3.5,3.8,4.20);
                        p.Voice=0;break;
                    }
                    a=K(t,.085,.66,1.15,1.91);b=K(t,.16,.62,1.29,1.99);
                    bend=9*a;nod=12*b;closeL=closeR=b;happy=a;mouth=.18*(1-a);
                    armL-=24*a;armR-=24*a;upperL+=12*a;upperR+=12*a;
                    ear=-7*a;wag=11*a;look-=a;break;
                case Act.Twirl:
                    a=K(t,0,.42,1.3,1.73);yaw=360*Fade(t,.18,1.50);bank=7*Math.Sin(yaw*Math.PI/180);
                    y=-Motion.Arc(t,.26,1.22,38);
                    upperL+=a*49;upperR+=a*49;openL=openR=a;
                    head+=9*a;kickL=a*32;liftL=a*21;closeL=closeR=K(t,.99,1.45,1.7,1.99);happy=a;
                    break;
                case Act.Peek:
                    yaw=180*Fade(t,.14,.73)+180*Fade(t,2.33,2.96);
                    lean+=2.7*W(t,1.55);break;
                case Act.Dance:
                    a=K(t,.02,.37,3.40,3.81);u=(t-.16)/1.04;
                    double beat=Math.Sin(2*Math.PI*u),left=Math.Max(0,beat)*a,right=Math.Max(0,-beat)*a;
                    h=beat*beat*a; y=-31*h; weight-=12*beat*a;
                    upperL+=a*(46+36*beat);upperR+=a*(46-36*beat);
                    armL+=a*(3+9*beat);armR+=a*(3-9*beat);openL=openR=a;
                    kickL=32*left;kickR=32*right;liftL=23*left;liftR=23*right;
                    lean+=5.3*a*beat;head+=a*10*beat;
                    happy=a;blush=.57*a;mouth=.4+.38*a;
                    closeL=.98*left*left;closeR=.98*right*right;
                    wag=8*beat*a;ear=6*h;look-=a;
                    yaw=360*Fade(t,3.29,4.30);b=K(t,4.19,4.46,4.61,4.91);
                    closeL+=b;closeR+=b;nod+=12*b;bend+=5*b;happy+=b;
                    break;
                case Act.Sleep:case Act.Nap:case Act.RestSleep:
                    a=Fade(t,.19,1.23);b=K(t,.25,.54,.93,1.59);bed=Fade(t,1.20,1.79);
                    closeL=closeR=a;mouth=b;wow=b*.48;look=1-a;
                    upperL+=b*9;armL+=b*160;head-=a*14;nod+=a*13;bend=a*10;
                    break;
                case Act.Wake:
                    bed=1-Fade(t,.08,.68);a=K(t,.58,1.17,1.54,2.19);
                    closeL=closeR=1-Fade(t,1.54,2.18);wow=a*.52;happy=a*.62;
                    head-=9*bed;upperL+=a*92;upperR+=a*92;openL=openR=a;armL+=a*13;armR+=a*13;
                    nod-=a*4;bend-=2*a;mouth+=a*.63;look-=a;break;
                case Act.Walk:
                    if(!Dragon) {
                        yaw=(p.Direction>0?-90:90)*Fade(p.Stride,0,.65);
                        break;
                    }
                    // The downstroke leads the body's rise. Keep time running
                    // during both stationary parts, independently of travel.
                    var flight=p.Flight;
                    double dir=p.Direction>0?1:-1;
                    glide=flight.Lift;
                    wingBeat=flight.Spread*(14+11*W(t-.01,.54));
                    y=-glide*(56+3.5*W(t-.375,.54)+1.7*W(t,1.61));
                    yaw=-90*dir*flight.Turn;
                    bank=dir*flight.Speed*(3.3+.48*W(t-.12,.54));
                    bend=7*flight.Settle;nod=5*flight.Settle-3*glide;
                    // Blink on the turn so the front and profile eyes meet closed.
                    closeL=closeR=Math.Max(.23*flight.Settle,K(flight.Turn,.01,.29,.73,.99));
                    liftL=liftR=4*glide;kickL=kickR=6*glide;
                    upperL+=13*glide;upperR+=13*glide;
                    wag=glide*(6+3*W(t-.07,.85));look=1-flight.Turn;
                    break;
                case Act.Drag:
                    a=1-Fade(t,.59,1.04);y=-20+4*W(t,1.58);bank=p.Swing;
                    upperL+=a*61+13;upperR+=a*61+13;openL=openR=a;
                    wow=.31+.69*a;mouth=.56;head-=4;wag+=p.Swing*.53;
                    kickL+=15-5*W(t,.79);kickR+=15+5*W(t,.79);look=0;break;
                case Act.Drop:
                    y=t<.18?-20+20*t*t/.0324:-Motion.Arc(t,.18,.27,12);
                    b=K(t,.12,.27,.31,.79);
                    bend=b*10;nod=b*7;closeL=closeR=b;happy=b;ear=8*b;break;
                case Act.Sway:
                    a=K(t,.14,.63,1.93,2.59);
                    head+=a*10;lean+=a*2.5;blush=.7*a;
                    upperL-=a*11;upperR-=a*11;armL-=a*72;armR-=a*72;
                    happy=a*.58;closeL=closeR=K(t,1.47,1.75,2.03,2.32);mouth+=.17*a;break;
            }
            // Eyes dart first. The skull follows, then the long curls and ear tips.
            GazeX=Joint(0,lookX*look,9,.84);GazeY=Joint(1,lookY*look,9,.84);
            double follow=Joint(2,GazeX,2.32,.78),pitch=Joint(3,GazeY,2.5,.87);
            X=Joint(4,x,9,.9);Y=Joint(5,y,13,.88);
            Hips=Joint(6,weight,5,.85);Lean=Joint(7,lean+.9*follow,4,.78);
            ChestX=Hips+Lean*.47;BodyY=Joint(8,bend-breath,5,.83);
            HeadX=Joint(9,ChestX+7.3*follow+Lean*.32,3.7,.82);
            HeadY=Joint(10,BodyY+nod+pitch*4.8,3.6,.83);
            Roll=Joint(11,head+4.7*follow,3.0,.79);
            UpperL=Joint(12,upperL,5.2,.83);UpperR=Joint(13,upperR,5.2,.83);
            ElbowL=Joint(14,armL,5.9,.88);ElbowR=Joint(15,armR,5.9,.88);
            HandL=Clamp(Joint(16,openL,5.8,.88));HandR=Clamp(Joint(17,openR,5.8,.88));
            LegL=Joint(18,kickL,6,.83); LegR=Joint(19,kickR,6,.83);
            LiftL=Joint(20,liftL,6,.84);LiftR=Joint(21,liftR,6,.84);
            SlideL=SlideR=0;
            sweep=Motion.Limit(.019*velocities[11]+.011*velocities[9]+.008*velocities[5],-8,8);
            double trailing=Joint(22,-Roll*.43+flow*3.45-sweep+bank*.32,1.6,.51);
            HairL=-trailing+1.83*air;HairR=trailing+1.83*air;
            CurlL=Joint(23,-Roll*.51-sweep*1.17+3.8*flow,2.4,.52);CurlR=CurlL-1.8*air;
            Tuft=Joint(24,3.7*flow+2*air+sweep*1.4+1.05*follow,2.3,.39);
            Tail=Joint(25,flow*6+wag+.25*Lean-1.6*air,2.4,.61);
            Fin=Joint(26,4.2*air-2.3*flow-velocities[25]*.064,2.7,.55);
            Skirt=Joint(27,1.13*Lean-sweep*.36+flow*.79,2.3,.63);
            EarL=Joint(28,ear+.9*air+3*flow+sweep,3.4,.55);EarR=Joint(29,ear+1.6*air+2*flow-sweep,3.3,.54);
            Pout=Clamp(Joint(30,pout,6,.85));Happy=Clamp(Joint(31,happy,6,.9));Wow=Clamp(Joint(32,wow,6,.85));
            Blush=Clamp(Joint(33,blush,3.8,.88));
            if(Cat&&(p.Action==Act.Hug||p.Action==Act.RestHug||p.Action==Act.ReleaseHug||p.Action==Act.Poke))p.Voice=0;
            Tea=Clamp(Joint(45,tea,5.4,.89));Sip=Clamp(Joint(46,sip,5.4,.87));
            Page=Clamp(Joint(47,page,9,.92));TurnPage=Clamp(Joint(48,turnPage,6,.89));
            Rice=Clamp(Joint(49,rice,5.6,.92));RiceLift=Clamp(Joint(50,lift,5.6,.91));
            RiceEaten=Clamp(Joint(51,eaten,7,.95));RiceChew=Clamp(Joint(52,chewRice,7,.83));
            Bite=Clamp(Joint(42,bite,6,.85));
            Snack=Clamp(Joint(43,snack,5,.92));
            Paw=Clamp(Joint(44,claws,5.2,.81));
            double syllable=Clamp(.5+.29*W(time,.23)+.28*W(time,.356))*.81;
            Mouth=Clamp(Joint(34,mouth*(1-.7*p.Voice)+syllable*p.Voice,7,.88));
            LidL=Clamp(Math.Max(p.Blink,Joint(35,closeL,8,.82)));LidR=Clamp(Math.Max(p.Blink,Joint(36,closeR,8,.82)));
            Bear=Clamp(Joint(37,prop,5,.88));Snuggle=2*air+HeadY*.15;HugRoll=Roll*.47;
            Bed=Clamp(Joint(38,bed,6,.96));TurnBank=Joint(39,bank,4.5,.72);
            if(dt>=0)yaw+=360*Math.Round((values[40]-yaw)/360);
            Yaw=Joint(40,yaw,7.6,.93);
            Effect=Clamp(Joint(41,p.Effect==Fx.None?0:1,6,.91));
            if(Dragon) {
                double flying=p.Action==Act.Drag?1:p.Action==Act.Leap?K(t,.06,.22,.79,1.08):0;
                Wing=Joint(53,2.7*air+2*flow+flying*(11+14*W(t,.34))+.38*ear+happy*4+wingBeat,5,.71);
                Glide=Clamp(Joint(58,glide,6,.84));
                Shy=Clamp(Joint(59,shy,5.4,.88));
                Baby=Clamp(Joint(60,baby,5,.88));
                EggLight=Clamp(Joint(54,glow,4.6,.84));
                Dazed=Clamp(Joint(55,dazed,11,.92));
                DripL=Clamp(Joint(56,dripL,6.2,.86));
                DripR=Clamp(Joint(57,dripR,6.2,.86));
            } else Wing=Glide=EggLight=Dazed=DripL=DripR=Shy=Baby=0;
        }
    }
}
