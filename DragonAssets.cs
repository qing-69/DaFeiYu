using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Nami {
    sealed partial class Atlas {
        public readonly BitmapSource[] Dragons=new BitmapSource[4];

        // The white hair, horns and silk have the same highlights as the paper.
        // Flood only from the outer border and enclosed gaps in the turnaround.
        static BitmapSource DragonView(BitmapSource sheet,int offset,int width,int[] gaps) {
            const int w=520,h=790;
            var pixels=new byte[w*h*4];
            sheet.CopyPixels(new Int32Rect(offset,0,width,h),pixels,w*4,0);
            var queue=new int[w*h];
            var clear=new bool[w*h];
            int count=0;
            for(int y=0;y<h;y++) for(int x=0;x<w;x++) {
                if(y>0&&y<776&&x>0&&x<width-1)continue;
                int id=y*w+x;
                clear[id]=true;queue[count++]=id;
            }
            for(int i=0;i<gaps.Length;i+=2) {
                int id=gaps[i+1]*w+gaps[i];
                if(!clear[id]) {clear[id]=true;queue[count++]=id;}
            }
            int[] deltas={-1,1,-w,w};
            for(int k=0;k<count;k++) foreach(int delta in deltas) {
                int i=queue[k]+delta;
                if(i<0||i>=clear.Length||clear[i])continue;
                int p=4*i;
                int shade=i/w>=746?178:229;
                if(pixels[p]<shade||pixels[p+1]<shade||pixels[p+2]<shade)continue;
                clear[i]=true;queue[count++]=i;
            }
            for(int i=0;i<clear.Length;i++) {
                int p=i*4;
                if(clear[i]) {pixels[p+3]=0;continue;}
                if(!clear[i-1]&&!clear[i+1]&&!clear[i-w]&&!clear[i+w])continue;
                int v=Math.Min(pixels[p],Math.Min(pixels[p+1],pixels[p+2]));
                int alpha=Math.Max(0,Math.Min(255,(230-v)*255/136));
                pixels[p+3]=(byte)alpha;
                for(int j=0;j<3;j++)
                    pixels[p+j]=(byte)Math.Max(0,255-(255-pixels[p+j])*255/Math.Max(1,alpha));
            }
            return Premultiply(pixels,w,h);
        }
        void LoadDragon() {
            var sheet=ReadTexture("dragon.jpg");
            Dragons[0]=DragonView(sheet,0,520,new int[]{238,194,404,326,415,396,91,371,444,447,406,620});
            Dragons[1]=DragonView(sheet,920,520,new int[]{278,195,110,324,406,374,90,437,431,445});
            Dragons[2]=DragonView(sheet,520,400,new int[]{110,206,349,442,364,511,360,616,298,716});
            Dragons[3]=NapTexture("dragonnap.png");
        }
    }
}
