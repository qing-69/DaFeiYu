using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Effects;
using System.Windows.Automation;

namespace Nami
{
    internal sealed class Palette : Window {
        readonly Pet pet;
        readonly State opt;
        readonly StackPanel root=new StackPanel {Margin=new Thickness(16,13,16,11)};
        readonly Button[] sizes=new Button[3];
        readonly Button[] idleButtons=new Button[State.IdleChoices.Length];
        static readonly Brush Paper=Art.Ink("#FBFCFF"), Navy=Art.Ink("#203859"), Muted=Art.Ink("#566E8E"),
            Teal=Art.Ink("#2B6187"),Sea=Art.Ink("#425FAD"),Tint=Art.Ink("#EDF3FF"),
            Hover=Art.Ink("#DDEBFF"),Idle=Art.Ink("#C2D1E2"),Divider=Art.Ink("#E3ECF7"),Red=Art.Ink("#AF4762");
        static readonly ControlTemplate TemplateButton=MakeButtonTemplate();
        static ControlTemplate MakeButtonTemplate() {
            var frame=new FrameworkElementFactory(typeof(Border));frame.Name="box";
            frame.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(BackgroundProperty));
            frame.SetValue(Border.CornerRadiusProperty,new CornerRadius(10));
            var content=new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
            content.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);
            frame.AppendChild(content);
            var t=new ControlTemplate(typeof(Button)){ VisualTree=frame };
            var over=new Trigger{Property=Button.IsMouseOverProperty,Value=true};
            over.Setters.Add(new Setter(OpacityProperty,.79,"box"));
            over.Setters.Add(new Setter(Border.BorderBrushProperty,Art.Ink("#93B5EE"),"box"));
            over.Setters.Add(new Setter(Border.BorderThicknessProperty,new Thickness(1),"box"));
            t.Triggers.Add(over);
            var click=new Trigger{Property=Button.IsPressedProperty,Value=true};
            click.Setters.Add(new Setter(OpacityProperty,.52,"box"));t.Triggers.Add(click);
            return t;
        }
        static TextBlock Word(string s,double size,Brush b,bool bold) {
            return new TextBlock {Text=s,FontSize=size,Foreground=b,FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,
                VerticalAlignment=VerticalAlignment.Center, HorizontalAlignment=HorizontalAlignment.Center,
                TextTrimming=TextTrimming.CharacterEllipsis};
        }
        static Button Clicker(string name,object body,Brush bg,Action act) {
            Button b=new Button{Template=TemplateButton,Background=bg,Content=body,Cursor=Cursors.Hand,
                Padding=new Thickness(0),Margin=new Thickness(2)};
            AutomationProperties.SetName(b,name);
            b.Click+=delegate{act();};
            return b;
        }
        static void Add(Grid g,UIElement child,int col) {Grid.SetColumn(child,col);g.Children.Add(child);}
        static Grid Row(double h,params double[] sizes) {
            var g=new Grid{Height=h};
            foreach(double n in sizes)g.ColumnDefinitions.Add(new ColumnDefinition {Width=n==0?new GridLength(1,GridUnitType.Star):new GridLength(n)});
            return g;
        }
        void Rule() {
            root.Children.Add(new Border{Background=Divider,Height=1,Margin=new Thickness(3,8,3,8)});
        }
        void TopRow(){
            var row=Row(39,0,35);
            var name=Word(opt.PetName,19,Navy,true);
            name.MaxWidth=185;
            var stack=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(4,0,6,0)};
            stack.Children.Add(name);
            var pencil=new System.Windows.Shapes.Path{
                Data=Art.Shape("M2,12 L2.8,8.7 10.5,1 Q11.3,0.2 12.1,1 L13.1,2 Q13.9,2.8 13.1,3.6 L5.3,11.3 Z M9.4,2.2 L11.9,4.7"),
                Stroke=Muted,StrokeThickness=1.35,StrokeLineJoin=PenLineJoin.Round,VerticalAlignment=VerticalAlignment.Center,
                Margin=new Thickness(9,2,0,0)};
            stack.Children.Add(pencil);
            var edit=new TextBox{Text=opt.PetName,MaxLength=12,FontSize=15,Padding=new Thickness(6,2,6,2),
                VerticalContentAlignment=VerticalAlignment.Center,BorderBrush=Hover,Margin=new Thickness(2,3,8,3),
                Foreground=Navy,Visibility=Visibility.Collapsed};
            var rename=Clicker("改名字",stack,Brushes.Transparent,delegate{
                edit.Text=opt.PetName;edit.Visibility=Visibility.Visible;edit.Focus();edit.SelectAll();
            });
            rename.HorizontalAlignment=HorizontalAlignment.Left;
            rename.ToolTip="点名字修改昵称，按回车保存";
            edit.LostKeyboardFocus+=delegate {
                if(edit.Visibility!=Visibility.Visible)return;
                edit.Visibility=Visibility.Collapsed;
                if(!string.IsNullOrWhiteSpace(edit.Text)) {
                    name.Text=opt.PetName=edit.Text.Trim();
                    pet.UpdateOptions();
                }
            };
            edit.PreviewKeyDown+=delegate(object sender,KeyEventArgs e){
                if(e.Key==Key.Escape){edit.Text=opt.PetName;rename.Focus();e.Handled=true;}
                else if(e.Key==Key.Enter){rename.Focus();e.Handled=true;}
            };
            Add(row,rename,0);Add(row,edit,0);
            Add(row,Clicker("关闭菜单",Word("×",21,Muted,false),Tint,Close),1);
            root.Children.Add(row);
            var note=Word("摸摸头、戳戳脸，试试点一下尾巴",12.5,Muted,false);
            note.Margin=new Thickness(6,1,0,12);note.HorizontalAlignment=HorizontalAlignment.Left;root.Children.Add(note);
        }
        void Card(Panel grid,Cel id,string name,Act act) {
            var stack=new StackPanel{Orientation=Orientation.Vertical};
            var pic=new Image { Source=pet.Scene.Artbook.Frames[(int)id],Height=54,Width=54,Margin=new Thickness(0,1,0,2) };
            RenderOptions.SetBitmapScalingMode(pic,BitmapScalingMode.Fant);
            stack.Children.Add(pic);
            stack.Children.Add(Word(name,12,Navy,true));
            grid.Children.Add(Clicker(name,stack,Tint,delegate{pet.Request(act);}));
        }
        void Options(){
            var sizeRow=Row(36,78,0,0,0);
            var t=Word("大小",13,Navy,true);t.HorizontalAlignment=HorizontalAlignment.Left;t.Margin=new Thickness(6,0,0,0);Add(sizeRow,t,0);
            for(int i=0;i<3;i++) {
                int which=i;
                var s=new string[]{"小巧","标准","大号"}[i];
                sizes[i]=Clicker(s,Word(s,12,Navy,false),Tint,delegate{
                    pet.ResizePet(which);SizeState();});
                Add(sizeRow,sizes[i],i+1);
            }
            SizeState();root.Children.Add(sizeRow);
            var toggles=new UniformGrid{Columns=2,Rows=2,Height=73,Margin=new Thickness(0,6,0,0)};
            Toggle(toggles,"保持置顶",delegate{return opt.Pinned;},delegate{opt.Pinned=!opt.Pinned;});
            Toggle(toggles,"显示气泡",delegate{return opt.Bubbles;},delegate{opt.Bubbles=!opt.Bubbles;});
            Toggle(toggles,"随机动作",delegate{return opt.Motion;},delegate{opt.Motion=!opt.Motion;});
            Toggle(toggles,"自由散步",delegate{return opt.Wander;},delegate{opt.Wander=!opt.Wander;});
            root.Children.Add(toggles);
        }
        void IdleRow() {
            var row=Row(36,76,0,0,0,0,0);
            var label=Word("自动待机",13,Navy,true);
            label.HorizontalAlignment=HorizontalAlignment.Left;
            label.Margin=new Thickness(6,0,0,0);
            Add(row,label,0);
            for(int i=0;i<State.IdleChoices.Length;i++){
                int delay=State.IdleChoices[i];
                string text=delay==0?"关闭":delay+"分";
                string description=delay==0?"关闭自动待机":"电脑空闲 "+delay+" 分钟后待机";
                var button=Clicker(description,Word(text,12,Navy,false),Tint,delegate{
                    opt.IdleMinutes=delay;
                    pet.UpdateOptions();IdleState();
                });
                button.ToolTip=description;
                idleButtons[i]=button;
                Add(row,button,i+1);
            }
            root.Children.Add(row);
            var hint=Word("空闲时抱小鲸或打盹，动鼠标或按键唤醒",12,Muted,false);
            hint.HorizontalAlignment=HorizontalAlignment.Left;
            hint.Margin=new Thickness(6,5,0,2);
            root.Children.Add(hint);
            IdleState();
        }
        void IdleState() {
            for(int i=0;i<idleButtons.Length;i++){
                bool selected=State.IdleChoices[i]==opt.IdleMinutes;
                idleButtons[i].Background=selected?Sea:Tint;
                ((TextBlock)idleButtons[i].Content).Foreground=selected?Brushes.White:Navy;
            }
        }
        void SizeState() {
            for(int k=0;k<3;k++){
                bool current=k==opt.Size;
                sizes[k].Background=current?Sea:Tint;
                ((TextBlock)sizes[k].Content).Foreground=current?Brushes.White:Navy;
            }
        }
        void Toggle(Panel list,string title,Func<bool> get,Action adjust) {
            var row=Row(24,83,34);
            var label=Word(title,12.8,Navy,false);
            label.HorizontalAlignment=HorizontalAlignment.Left;Add(row,label,0);
            var dot=new Border{Background=Brushes.White,Width=13,Height=13,Margin=new Thickness(3,0,3,0),CornerRadius=new CornerRadius(7)};
            var track=new Border{Height=19,CornerRadius=new CornerRadius(10),Child=dot};Add(row,track,1);
            Action render=delegate{bool yes=get();track.Background=yes?Sea:Idle;dot.HorizontalAlignment=yes?HorizontalAlignment.Right:HorizontalAlignment.Left;};
            render();list.Children.Add(Clicker(title,row,Brushes.Transparent,delegate{adjust();render();pet.UpdateOptions();}));
        }
        public void Fit(Rect bounds) {
            double ratio=Math.Min(1,Math.Min(bounds.Width/Width,bounds.Height/Height));
            if(ratio>=1)return;
            var element=(FrameworkElement)Content;
            element.Width=Width;element.Height=Height;
            Content=null;
            Content=new Viewbox{Stretch=Stretch.Uniform,Child=element};
            Width*=ratio;Height*=ratio;
        }
        public Palette(Pet owner) {
            pet=owner;opt=pet.Settings;
            Title=opt.PetName+" · 动作";
            FontFamily=new FontFamily("Microsoft YaHei UI");FontSize=13;
            Width=352;Height=559;
            UseLayoutRounding=true;SnapsToDevicePixels=true;
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;
            ShowInTaskbar=false;Topmost=true;
            Background=Brushes.Transparent;WindowStartupLocation=WindowStartupLocation.Manual;
            var surface=new Border { CornerRadius=new CornerRadius(21),Margin=new Thickness(10),
                Background=Paper, BorderBrush=Art.Ink("#D2DFEF"),BorderThickness=new Thickness(1),Child=root,
                Effect=new DropShadowEffect { Color=Color.FromRgb(34,60,111), BlurRadius=14,ShadowDepth=3,Opacity=.20 }
            };
            Content=surface;TopRow();
            var cards=new UniformGrid{Columns=4,Rows=2,Height=173};
            Card(cards,Cel.Smile,"摸摸头",Act.Pat);
            Card(cards,Cel.Plush,"抱小鲸",Act.Hug);
            Card(cards,Cel.Dance,"跳支舞",Act.Dance);
            Card(cards,Cel.Back,"转个圈",Act.Twirl);
            Card(cards,Cel.Wink,"打招呼",Act.Greet);
            Card(cards,Cel.Skip,"去散步",Act.Walk);
            Card(cards,Cel.Bow,"鞠个躬",Act.Bow);
            if(pet.Sleeping) Card(cards,Cel.Stretch,"叫醒她",Act.Wake);
            else Card(cards,Cel.Sleep,"打个盹",Act.Sleep);
            root.Children.Add(cards);Rule();Options();Rule();IdleRow();Rule();
            var bottom=Row(39,0,92);
            string text=pet.IsVisible?"收进托盘":"回到桌面";
            Add(bottom,Clicker(text,Word(text,13,Teal,true),Tint,delegate{if(pet.IsVisible)pet.Tuck();else pet.Reveal(true);}),0);
            Add(bottom,Clicker("退出",Word("退出",13,Red,false),Brushes.Transparent,pet.Quit),1);
            root.Children.Add(bottom);
            Deactivated+=delegate {if(IsVisible&&!leaving)Close();};
            Closing+=delegate {leaving=true;};
            KeyDown+=delegate(object s,KeyEventArgs e){if(e.Key==Key.Escape)Close();};
        }
        bool leaving;
    }
}
