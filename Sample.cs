using System;using System.IO;using System.Windows;using System.Windows.Media;using System.Windows.Media.Imaging;
namespace Nami{
class Sample{
 [STAThread]public static void Main(string[] args){
 var atlas=new Atlas();var stage=new Stage(atlas){Character=CharacterId.Claude};stage.Skeleton.Claude=true;
 int cols=3;
 int side=520;
 for(int i=0;i<args.Length;i+=cols*2){
 var canvas=new DrawingVisual();
 RenderOptions.SetBitmapScalingMode(canvas,BitmapScalingMode.Fant);
 using(var d=canvas.RenderOpen()){
 d.DrawRectangle(Art.Ink("#DCE8F2"),null,new Rect(0,0,cols*side,2*side));
 d.DrawRectangle(Art.Ink("#243047"),null,new Rect(0,side,cols*side,side));
 for(int j=0;j<6&&i+j<args.Length;j++){
 string[] a=args[i+j].Split('_');Act act=(Act)Enum.Parse(typeof(Act),a[0]);double t=Double.Parse(a[1]);stage.Skeleton.Reset();
 double lx=a.Length>2?Double.Parse(a[2]):0,ly=a.Length>3?Double.Parse(a[3]):0;
 for(double tt=0;tt<t-.001;tt+=1/60.0)stage.Skeleton.Sample(Motion.Sample(act,tt,0,-1,0),tt,lx,ly,false);
 Pose pose=Motion.Sample(act,t,0,-1,0);
 stage.Paint(d,side*(j%3+.5),side*(j/3+1)-12,pose,t,lx,ly,"",0,false);
 }}
var b=new RenderTargetBitmap(cols*side,2*side,96,96,PixelFormats.Pbgra32);b.Render(canvas);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));using(var f=File.Create("sheet"+i+".png"))enc.Save(f);
}}}}
