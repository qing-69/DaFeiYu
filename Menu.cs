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
        string HugLabel { get { return opt.Dragon?"抱龙蛋":opt.Claude?"看书":opt.Cat?"吃小鱼干":"抱小鲸"; } }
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
                    opt.PetName=edit.Text;
                    name.Text=opt.PetName;
                    Title=opt.PetName+" · 动作";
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
            var note=Word(opt.Dragon?"点裙子抱龙蛋，摸头害羞，捏脸喷火，点尾巴惊跳":
                opt.Claude?"点裙子看书，点右手喝茶，捏脸触发「封号」":
                opt.Cat?"点裙子吃小鱼干，捏脸看她举爪哈气":"点裙子抱小鲸，捏脸看她鼓腮转身",12.5,Muted,false);
            note.Margin=new Thickness(6,1,0,7);note.HorizontalAlignment=HorizontalAlignment.Left;root.Children.Add(note);
        }
        Button Character(CharacterId id) {
            bool selected=opt.Character==id;
            var row=Row(36,26,40);
            string label;
            ImageSource portrait;
            Rect crop;
            switch(id) {
                case CharacterId.Cat:
                    label=State.DefaultCatName;portrait=pet.Scene.Artbook.Cats[0];
                    crop=new Rect(.104,.178,.792,.528);break;
                case CharacterId.Claude:
                    label=State.DefaultClaudeName;portrait=pet.Scene.Artbook.Claudes[0];
                    crop=new Rect(.083,.20,.80,.515);break;
                case CharacterId.Dragon:
                    label=State.DefaultDragonName;portrait=pet.Scene.Artbook.Dragons[0];
                    crop=new Rect(.138,.171,.692,.456);break;
                default:
                    label=State.DefaultName;portrait=pet.Scene.Artbook.Frames[(int)Cel.Smile];
                    crop=new Rect(.12,0,.76,.60);break;
            }
            var brush=new ImageBrush(portrait) {
                Viewbox=crop,
                ViewboxUnits=BrushMappingMode.RelativeToBoundingBox,
                Stretch=Stretch.UniformToFill,AlignmentY=AlignmentY.Top
            };
            var avatar=new System.Windows.Shapes.Ellipse{Width=24,Height=24,Fill=brush};
            RenderOptions.SetBitmapScalingMode(avatar,BitmapScalingMode.Fant);
            Add(row,avatar,0);
            Add(row,Word(label,12,selected?Brushes.White:Navy,true),1);
            // Overlay the selection mark so all four names have the same room.
            if(selected)Add(row,new Border{
                Width=11,Height=11,CornerRadius=new CornerRadius(6),Background=Brushes.White,
                HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Bottom,
                Margin=new Thickness(0,0,0,2),
                Child=new System.Windows.Shapes.Path{
                    Data=Art.Shape("M2.5,5.5 L4.5,7.5 8.5,3.5"),Stroke=Sea,StrokeThickness=1.5,
                    StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,
                    StrokeLineJoin=PenLineJoin.Round}},0);
            var button=Clicker("切换到"+label,row,selected?Sea:Tint,delegate{pet.ChangeCharacter(id);});
            button.ToolTip=selected?"当前角色："+label:"切换到"+label;
            return button;
        }
        FrameworkElement ActionIcon(Act act,Cel fishPose) {
            var panel=new Grid{Width=70,Height=44};
            ImageSource portrait=act==Act.Rice?pet.Scene.RicePortrait():opt.Dragon?pet.Scene.DragonPortrait(act):
                opt.Claude?pet.Scene.ClaudePortrait(act):
                opt.Cat?pet.Scene.CatPortrait(act):pet.Scene.Artbook.Frames[(int)fishPose];
            panel.Children.Add(new Image{Source=portrait,Width=44,Height=44});
            // Each button has a small action symbol next to the character.
            string symbol;
            Brush ink=Sea;
            switch(act) {
                case Act.Pat: symbol="M8,14 C5,11 1,9 1,5 A3.6,3.6 0 0 1 8,4 A3.6,3.6 0 0 1 15,5 C15,9 11,11 8,14 Z";ink=Red;break;
                case Act.Hug:
                    symbol=opt.Dragon?"M8,1 C5,1 2,7 2,10 C2,17 14,17 14,10 C14,7 11,1 8,1 Z M5,9 L8,6 11,9 8,12 Z":
                        opt.Claude?"M8,4 Q5,1 1,2 V13 Q5,12 8,15 Q11,12 15,13 V2 Q11,1 8,4 V15":
                        "M1,8 Q6,0 12,8 Q6,16 1,8 Z M12,8 L15,5 15,11 Z M5,7.5 L5,8";
                    ink=opt.Dragon?Sea:Teal;break;
                case Act.Poke:
                    symbol=opt.Dragon?"M8,1 C9,5 3,6 5,9 Q6,7 8,7 C8,9 12,9 11,5 C17,12 12,15 8,15 C4,15 0,12 3,7 Q3,9 4,9 C2,5 7,5 8,1 Z M7,15 Q5,13 8,10 Q11,13 9,15":
                        opt.Claude?"M4,7 V5 A4,4 0 0 1 12,5 V7 M2,7 H14 V15 H2 Z M8,10 V12":
                        "M2,6 Q6,6 6,2 M10,2 Q10,6 14,6 M2,10 Q6,10 6,14 M10,14 Q10,10 14,10";
                    ink=opt.Dragon?Art.Ink("#DF5325"):opt.Claude?Navy:Red;break;
                case Act.Dance: symbol="M5,12 V4 L14,2 V10 M5,12 A2,2 0 1 1 4.9,11.8 M14,10 A2,2 0 1 1 13.9,9.8";break;
                case Act.Twirl: symbol="M2,8 A6,6 0 1 1 5,13 M2,4 V8 H6";break;
                case Act.Greet: symbol="M7,1 Q7,7 1,7 Q7,7 7,14 Q7,7 13,7 Q7,7 7,1 Z M12,11 V15 M10,13 H14";break;
                case Act.Walk: symbol="M2,4 H10 L7,1 M10,4 L7,7 M6,12 H14 L11,9 M14,12 L11,15";ink=Teal;break;
                case Act.Drool:
                    symbol="M5,1 Q1,7 1,10 A4,4 0 0 0 9,10 Q9,7 5,1Z M12.5,4 Q10,8 10,10 A2.5,2.5 0 0 0 15,10 Q15,8 12.5,4Z M3.5,10 L4,11";
                    ink=Teal;break;
                case Act.Rice:
                    symbol="M1,7 H15 Q14,13 8,13 Q2,13 1,7 Z M2,7 Q1,3 5,3 Q8,-1 11,3 Q15,3 14,7 M5,15 H11";
                    ink=Teal;break;
                case Act.Bow:
                    symbol=opt.Claude?"M1,6 H12 V9 Q12,14 6.5,14 Q1,14 1,9 Z M12,7 C17,6 17,11 12,11 M4,3 V1 M9,3 V1":
                        "M2,3 Q8,3 8,10 V13 M4,9 L8,13 12,9";break;
                case Act.Wake: symbol="M11,8 A3,3 0 1 1 11,7.9 M8,1 V2 M8,14 V15 M1,8 H2 M14,8 H15 M3,3 L4,4 M12,12 L13,13 M3,13 L4,12 M12,4 L13,3";break;
                default: symbol="M8,1 A6.5,6.5 0 1 0 15,9 Q7,10 8,1 Z";break;
            }
            var icon=new System.Windows.Shapes.Path{
                Data=Art.Shape(symbol),Width=13,Height=13,Stroke=ink,StrokeThickness=1.45,
                StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,
                Stretch=Stretch.Uniform,StrokeLineJoin=PenLineJoin.Round
            };
            panel.Children.Add(new Border{Width=19,Height=19,CornerRadius=new CornerRadius(10),
                Background=Brushes.White,Child=icon,VerticalAlignment=VerticalAlignment.Bottom,
                HorizontalAlignment=HorizontalAlignment.Right});
            return panel;
        }
        void Card(Panel grid,Cel fishPose,string name,Act act) {
            var stack=new StackPanel{Orientation=Orientation.Vertical};
            var pic=ActionIcon(act,fishPose);
            pic.Margin=new Thickness(0,1,0,2);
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
            var hint=Word(opt.Dragon?"空闲时有机会触发彩蛋，动鼠标或按键唤醒":
                opt.Claude?"空闲时看书、打盹或封号，动鼠标或按键唤醒":
                "空闲时"+HugLabel+"或打盹，动鼠标或按键唤醒",12,Muted,false);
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
            Width=352;Height=647;
            UseLayoutRounding=true;SnapsToDevicePixels=true;
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;
            ShowInTaskbar=false;Topmost=true;
            Background=Brushes.Transparent;WindowStartupLocation=WindowStartupLocation.Manual;
            var surface=new Border { CornerRadius=new CornerRadius(21),Margin=new Thickness(10),
                Background=Paper, BorderBrush=Art.Ink("#D2DFEF"),BorderThickness=new Thickness(1),Child=root,
                Effect=new DropShadowEffect { Color=Color.FromRgb(34,60,111), BlurRadius=14,ShadowDepth=3,Opacity=.20 }
            };
            Content=surface;TopRow();
            var characters=Row(46,0,0,0,0);
            characters.Margin=new Thickness(0,0,0,7);
            Add(characters,Character(CharacterId.Fish),0);
            Add(characters,Character(CharacterId.Cat),1);
            Add(characters,Character(CharacterId.Claude),2);
            Add(characters,Character(CharacterId.Dragon),3);
            root.Children.Add(characters);
            // All characters share the same action slots.
            var cards=new UniformGrid{Columns=3,Rows=3,Height=213};
            Card(cards,Cel.Smile,"摸摸头",Act.Pat);
            Card(cards,Cel.Plush,HugLabel,Act.Hug);
            Card(cards,Cel.Pout,opt.Claude?"封号":opt.Cat?"哈气":"捏捏脸",Act.Poke);
            Card(cards,Cel.Dance,"跳支舞",Act.Dance);
            Card(cards,Cel.Back,"转个圈",Act.Twirl);
            Card(cards,Cel.Wink,"打招呼",Act.Greet);
            Card(cards,Cel.Skip,"去散步",Act.Walk);
            Card(cards,Cel.Bow,opt.Dragon?"没额度了":opt.Claude?"喝茶":opt.Cat?"鞠个躬":"吃白饭",pet.SignatureAction);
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
