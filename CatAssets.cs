using System;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Nami {
    sealed partial class Atlas {
        public readonly BitmapSource[] Cats=new BitmapSource[4];
        const int CW=540, CH=810;
        static BitmapSource ReadTexture(string file) {
            using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(file)){
                var b=BitmapDecoder.Create(s,BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.OnLoad).Frames[0];
                return new FormatConvertedBitmap(b,PixelFormats.Bgra32,null,0);
            }
        }
        static BitmapSource Premultiply(byte[] data,int width,int height) {
            for(int p=0;p<data.Length;p+=4) {
                int alpha=data[p+3];
                if(alpha==255)continue;
                for(int c=0;c<3;c++)data[p+c]=(byte)((data[p+c]*alpha+127)/255);
            }
            var b=BitmapSource.Create(width,height,96,96,PixelFormats.Pbgra32,null,data,width*4);
            b.Freeze();return b;
        }
        // Keep the supplied turnaround intact. Resolve its matte in texture space,
        // retaining enclosed whites in the ears, eyes, sleeves and dress.
        static BitmapSource View(BitmapSource src,int offset,int width,int view) {
            var data=new byte[CW*CH*4];
            src.CopyPixels(new Int32Rect(offset,0,width,CH),data,CW*4,0);
            int[] q=new int[CW*CH];
            bool[] clear=new bool[q.Length];
            int count=0;
            for(int y=0;y<CH;y++)for(int x=0;x<CW;x++){
                int id=y*CW+x;
                bool shoes=view==0?(x>=200&&x<260||x>=278&&x<337):
                    view==1?(x>=180&&x<241||x>=260&&x<=320):x>=86&&x<=182;
                if(x==0||y==0||x>=width-1||y>=787||y>=775&&!shoes){
                    clear[id]=true;q[count++]=id;
                }
            }
            int[] deltas={-CW,CW,-1,1};
            for(int i=0;i<count;i++){
                foreach(int d in deltas) {
                    int k=q[i]+d;
                    if(k<0||k>=clear.Length||clear[k])continue;
                    int j=k*4;
                    if(data[j+2]<201||data[j+1]<200||data[j]<202)continue;
                    clear[k]=true;q[count++]=k;
                }
            }
            for(int y=0;y<CH;y++)for(int x=0;x<CW;x++){
                int id=y*CW+x,j=id*4;
                if(clear[id]){data[j+3]=0;continue;}
                int light=Math.Min(data[j],Math.Min(data[j+1],data[j+2]));
                // Small enclosed background gaps between curls and behind shoes.
                bool gap=view==0?((x<119||x>421)&&y>410&&y<675||y>680&&x>256&&x<281):
                    view==1?((x<117||x>406)&&y>410&&y<677||y>722&&x>238&&x<259):
                    (x>309&&y>475||y>670&&x>232&&x<257||y<252&&x<145);
                if(gap&&light>210){data[j+3]=0;continue;}
                if(light<=105)continue;
                if(clear[id+1]||clear[id-1]||clear[id+CW]||clear[id-CW]){
                    int alpha=Math.Max(0,(202-light)*255/97);
                    data[j+3]=(byte)alpha;
                    for(int c=0;c<3;c++)data[j+c]=(byte)Math.Max(0,Math.Min(255,255-(255-data[j+c])*255/Math.Max(1,alpha)));
                }
            }
            return Premultiply(data,CW,CH);
        }
        void LoadCat() {
            BitmapSource original=ReadTexture("hajimi.jpg");
            Cats[0]=View(original,0,531,0);
            Cats[1]=View(original,910,530,1);
            Cats[2]=View(original,530,387,2);
            Cats[3]=NapTexture("catnap.png");
        }
        static BitmapSource NapTexture(string file) {
            var nap=ReadTexture(file);
            int w=nap.PixelWidth,h=nap.PixelHeight;
            var pixels=new byte[4*w*h];nap.CopyPixels(pixels,w*4,0);
            for(int k=3;k<pixels.Length;k+=4)pixels[k]=(byte)Math.Max(0,Math.Min(255,(pixels[k]-45)*255/180));
            return Premultiply(pixels,w,h);
        }
    }
}
