using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Automation;
using Path=System.IO.Path;
using J=System.Collections.Generic.Dictionary<string,object>;
namespace Altonis {
public partial class Guardian:Window {
 const string Ink="#0A1320", PanelBg="#101E2C", Edge="#283C4F", White="#EDF4FA", Muted="#A2B6C8", Gold="#F3CC82", Aqua="#65DBDC", Green="#76DFC2", Red="#FF9E96", Clear="#00000000";
 static string Base=AppDomain.CurrentDomain.BaseDirectory;
 static string Asset(string n)=>Path.Combine(Base,"assets",n);
 static readonly Dictionary<string,Brush> colors=new Dictionary<string,Brush>();
 static Brush B(string hex){if(!colors.ContainsKey(hex)){var b=(Brush)new BrushConverter().ConvertFromString(hex);b.Freeze();colors.Add(hex,b);}return colors[hex];}
 static Color C(string hex)=>((SolidColorBrush)B(hex)).Color;
 static Thickness M(double x,double y=0,double z=0,double w=0)=>new Thickness(x,y,z,w);
 static T Gap<T>(T item,double l=0,double t=0,double r=0,double b=0) where T:FrameworkElement{item.Margin=M(l,t,r,b);return item;}
 static TextBlock T(string s,double size=14,string color=White,bool bold=false,bool serif=false){
  return new TextBlock{Text=s,FontSize=size,Foreground=B(color),FontFamily=new FontFamily(serif?"Georgia":"Segoe UI"),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap};
 }
 static TextBlock Line(string s,double size=14,string c=White,bool bold=false){
  var t=T(s,size,c,bold);t.TextWrapping=TextWrapping.NoWrap;t.TextTrimming=TextTrimming.CharacterEllipsis;t.ToolTip=s;return t;
 }
 static StackPanel Stack(params UIElement[] a){var p=new StackPanel();foreach(var x in a)if(x!=null)p.Children.Add(x);return p;}
 static StackPanel Row(params UIElement[] a){var p=Stack(a);p.Orientation=Orientation.Horizontal;p.VerticalAlignment=VerticalAlignment.Center;return p;}
 static Grid Col(string widths,params UIElement[] a){
  var g=new Grid();foreach(var w in widths.Split(' '))g.ColumnDefinitions.Add(new ColumnDefinition{Width=(GridLength)new GridLengthConverter().ConvertFromInvariantString(w)});
  for(int i=0;i<a.Length;i++)if(a[i]!=null){Grid.SetColumn(a[i],i);g.Children.Add(a[i]);}return g;
 }
 static Border Box(UIElement child,string bg=PanelBg,double pad=20,double rad=12,string edge=Edge){
  return new Border{Child=child,Background=B(bg),CornerRadius=new CornerRadius(rad),Padding=new Thickness(pad),BorderBrush=B(edge),BorderThickness=new Thickness(edge==Clear?0:1)};
 }
 static Border Rule()=>Gap(new Border{Height=1,Background=B(Edge)},0,13,0,13);
 static readonly Dictionary<string,string> paths=new Dictionary<string,string>{
 {"\uE8B7","M2,6 Q2,4 4,4 H9 L12,7 H20 Q22,7 22,9 V18 Q22,20 20,20 H4 Q2,20 2,18 Z M2,10 H22"},
 {"\uE72C","M20,9 A8.5,8.5 0 1 0 20,15 M20,3 V9 H14"},
 {"archive","M3,4 H21 V8 H3 Z M5,8 V20 H19 V8 M10,12 H14"},
 {"layers","M12,3 L22,8 12,13 2,8 Z M2,12 L12,17 22,12 M2,16 L12,21 22,16"},
 {"skill","M5,19 L17,7 20,6 21,2 16,3 5,15 M3,13 L11,21 M3,21 L7,17"},
 {"shop","M3,10 H21 L19,21 H5 Z M8,10 V8 A4,4 0 0 1 16,8 V10 M8,14 H8.01 M16,14 H16.01"},
 {"shield","M12,2 L21,6 V11 Q20,18 12,22 Q4,18 3,11 V6 Z M8,11 L11,14 16,9"},
 {"server","M3,4 H21 V10 H3 Z M3,14 H21 V20 H3 Z M6,7 H7 M6,17 H7"},
 {"clock","M12,3 A9,9 0 1 1 11.99,3 M12,7 V12 L16,14"},
 {"history","M3,11 A9,9 0 1 1 5,18 M3,5 V11 H9 M12,7 V12 L16,14"},
 {"home","M3,10 L12,3 21,10 V21 H15 V14 H9 V21 H3 Z"},
 {"plus","M12,3 V21 M3,12 H21"},
 {"check","M4,12 L10,18 20,6"},
 {"arrow","M3,12 H21 M15,6 L21,12 15,18"},
 {"up","M12,20 V4 M5,11 L12,4 19,11 M3,20 H21"},
 {"gem","M12,1 L19,8 17,17 12,23 5,16 5,8 Z M12,1 L10,9 12,23 M5,8 L10,9 19,8 12,23"},
 {"book","M12,6 Q6,3 2,5 V19 Q7,17 12,20 Q17,17 22,19 V5 Q18,3 12,6 V20"},
 {"save","M12,2 V15 M7,10 L12,15 17,10 M3,15 V21 H21 V15"},
 {"playpatch","M12,2 L20,7 20,17 12,22 4,17 4,7 Z M8,12 L11,15 16,9"},
 {"dot","M12,3 A9,9 0 1 1 11.99,3 M12,8 V12 M12,16 V16.1"}
 };
 static FrameworkElement I(string id,double size=18,string c=White){
  if(paths.ContainsKey(id)){
   var canvas=new Canvas{Width=24,Height=24};canvas.Children.Add(new System.Windows.Shapes.Path{Data=Geometry.Parse(paths[id]),Stroke=B(c),StrokeThickness=1.7,StrokeLineJoin=PenLineJoin.Round,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round});
   return new Viewbox{Child=canvas,Width=size,Height=size,VerticalAlignment=VerticalAlignment.Center};
  }
  var t=T(id,size,c);t.FontFamily=new FontFamily("Segoe MDL2 Assets");t.TextWrapping=TextWrapping.NoWrap;return t;
 }
 static FrameworkElement Mark(string icon,string color=Aqua,double size=40){
  var b=Box(I(icon,size*.53,color),"#142C3A",0,9,"#264355");b.Width=b.Height=size;b.VerticalAlignment=VerticalAlignment.Center;return b;
 }
 static Button Btn(string label,string icon,Action fn,string style="normal",string tip=null){
  bool accent=style=="gold",plain=style=="plain",danger=style=="danger";
  string fg=accent?"#201A10":danger?Red:White;
  var b=new Button{Content=Row(icon==null?null:Gap(I(icon,18,fg),0,0,label==""?0:9),label==""?null:Line(label,14,fg,true)),VerticalAlignment=VerticalAlignment.Center};
  if(accent){b.Background=new LinearGradientBrush(C("#FFE4A6"),C("#E9B969"),90);b.BorderBrush=B("#FFE2A3");}
  if(plain){b.Background=B(Clear);b.BorderBrush=B(Clear);b.Padding=M(10,9,10,9);}
  if(danger){b.Background=B("#35202A");b.BorderBrush=B("#874348");}
  if(tip!=null)b.ToolTip=tip;
  AutomationProperties.SetName(b,label==""?tip??icon:label);
  b.Click+=(s,e)=>fn();return b;
 }
 static Button IconBtn(string icon,string tip,Action f)=>Btn("",icon,f,"plain",tip);
 static TextBlock Eyebrow(string text,string color=Gold)=>T(string.Join(" ",text.ToUpperInvariant().ToCharArray()),10.5,color,true);
 static FrameworkElement Heading(string title,string sub,UIElement action=null)=>Gap(Col("* Auto",Stack(T(title,30,White,false,true),Gap(T(sub,14,Muted),0,6,18)),action),0,0,0,22);
 static FrameworkElement Section(string title,string icon,UIElement action=null)=>Col("* Auto",Row(Gap(I(icon,21,Gold),0,0,10),T(title,19,White,true)),action);
 static FrameworkElement Chip(string label,string c=Aqua){
  var dot=new Ellipse{Fill=B(c),Width=7,Height=7};
  var b=Box(Row(Gap(dot,0,0,7),Line(label,12,c,true)),"#101F2D",0,16,"#324753");b.Padding=M(11,5,11,5);b.VerticalAlignment=VerticalAlignment.Center;b.HorizontalAlignment=HorizontalAlignment.Left;return b;
 }
 static BitmapImage Pic(string n,int width=0){
  var p=new BitmapImage();p.BeginInit();p.CacheOption=BitmapCacheOption.OnLoad;p.UriSource=new Uri(Asset(n));if(width>0)p.DecodePixelWidth=width;p.EndInit();p.Freeze();return p;
 }
 static Image Art(string n,int size)=>new Image{Source=Pic(n,size*2),Width=size,Height=size,Stretch=Stretch.Uniform};
 static string Size(long n){string[] units={"B","KB","MB","GB","TB"};double v=n;int i=0;while(v>=1024&&i<4){v/=1024;i++;}return v.ToString(i==0?"0":"0.#")+" "+units[i];}
 static string S(J o,string k,string fallback=""){object v;return o!=null&&o.TryGetValue(k,out v)&&v!=null?Convert.ToString(v):fallback;}
 static bool Yes(J o,string k)=>S(o,k).Equals("True",StringComparison.OrdinalIgnoreCase);
 static long N(J o,string k){long n;return long.TryParse(S(o,k),out n)?n:0;}
 static J Obj(J o,string k)=>o!=null&&o.ContainsKey(k)?o[k] as J??new J():new J();
 static object[] Arr(J o,string k)=>o!=null&&o.ContainsKey(k)&&o[k] is System.Collections.IEnumerable seq&&!(o[k] is string)?seq.Cast<object>().ToArray():Array.Empty<object>();
 static J[] Rows(J o,string k)=>Arr(o,k).OfType<J>().ToArray();
 static string Date(string s){DateTimeOffset t;return DateTimeOffset.TryParse(s,out t)?t.LocalDateTime.ToString("MMM d, yyyy   ·   h:mm tt"):s;}
 static string NameOf(J x)=>string.IsNullOrWhiteSpace(S(x,"label"))?"Server backup":S(x,"label");
 static FrameworkElement Fact(string icon,string key,string value,string color=White){
  return Gap(Col("26 * 1.25*",I(icon,16,Muted),Line(key,13,Muted),Right(Line(value,13,color,true))),0,7,0,7);
 }
 static TEl Right<TEl>(TEl x) where TEl:FrameworkElement{x.HorizontalAlignment=HorizontalAlignment.Right;return x;}
 static TextBox Input(string text,string name){var box=new TextBox{Text=text};AutomationProperties.SetName(box,name);return box;}
}
}
