using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Nami {
    sealed partial class Atlas {
        public readonly BitmapSource[] Claudes=new BitmapSource[4];
        public readonly BitmapSource Cup=ReadTexture("cup.jpg"), Book=ReadTexture("book.jpg");
        // Work in the native turnaround space. White accents inside the outlines
        // remain solid. Only exposed paper and gaps between locks are keyed out.
        static BitmapSource ClaudeView(BitmapSource sheet,int offset,int width,int view) {
            const int w=510,h=790;
            var data=new byte[w*h*4];
            sheet.CopyPixels(new Int32Rect(offset,0,width,h),data,4*w,0);
            int[] q=new int[w*h];
            bool[] clear=new bool[q.Length];
            int count=0;
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                int i=y*w+x;
                bool gap=view==0?(x<101&&y<545||x>446&&y<635||x>414&&y>463&&y<694||x<76&&y>532&&y<684):
                    view==1?(x<73&&y>459&&y<645||x>431&&y<648||x>=406&&y>=389&&y<450):(x>346&&y>314||x<59&&y<330||x<84&&y>475&&y<516);
                int p=i*4;
                if(y==0||x==0||x>=width||y>=765||(gap&&data[p]>222&&data[p+1]>220&&data[p+2]>220)){
                    clear[i]=true;q[count++]=i;
                }
            }
            int[] steps={-1,1,-w,w};
            for(int i=0;i<count;i++)foreach(int step in steps) {
                int n=q[i]+step;
                if(n<0||n>=clear.Length||clear[n])continue;
                int p=n*4;
                if(data[p]<196||data[p+1]<191||data[p+2]<199)continue;
                clear[n]=true;q[count++]=n;
            }
            for(int i=0;i<clear.Length;i++){
                int p=i*4;
                if(clear[i]){data[p+3]=0;continue;}
                if(!clear[i+1]&&!clear[i-1]&&!clear[i+w]&&!clear[i-w])continue;
                int v=Math.Min(data[p],Math.Min(data[p+1],data[p+2]));
                if(v<86)continue;
                int a=Math.Max(0,Math.Min(255,(207-v)*255/121));
                data[p+3]=(byte)a;
                for(int j=0;j<3;j++)data[p+j]=(byte)Math.Max(0,255-(255-data[p+j])*255/Math.Max(1,a));
            }
            return Premultiply(data,w,h);
        }
        void LoadClaude() {
            var original=ReadTexture("claude.jpg");
            Claudes[0]=ClaudeView(original,0,504,0);
            Claudes[1]=ClaudeView(original,930,453,1);
            Claudes[2]=ClaudeView(original,500,430,2);
            Claudes[3]=NapTexture("claudenap.png");
        }
    }
}


