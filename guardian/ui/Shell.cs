using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shell;
using System.Windows.Input;
using System.Windows.Threading;
using J=System.Collections.Generic.Dictionary<string,object>;
namespace Altonis {
public partial class Guardian {
 Grid shell=new Grid(), top, shade=new Grid(), main=new Grid();
 ContentControl body=new ContentControl(), strip=new ContentControl();
 ScrollViewer scroll; string page="Overview"; FrameworkElement hero; Border[] tabs;
 Button refresh, maximize;
 readonly string[] pages={"Overview","Backups","Patch","World","History"};
 string Root=>prefs.root??"";string Store=>prefs.store??"";
 J state=new J();J Patch=>Obj(state,"patch");J[] Items=>Rows(state,"items");
 bool Valid=>Yes(state,"valid");bool Running=>Arr(state,"running").Length>0;
 string Status=>S(Patch,"status","blocked");
 string Version=>S(Patch,"version","");
 bool CanWrite=>Valid&&!Running&&S(state,"storeError")==""&&!busy;
 string PatchName=>Status=="current"?"Installed":Status=="ready"?"Ready to apply":Status=="partial"?"Review required":Valid?"Needs attention":"Select installation";
 string PatchColor=>Status=="current"?Green:Status=="ready"?Aqua:Gold;
 string ApplyName=>Status=="current"?"Reapply patch":Status=="ready"?"Apply patch":"Review patch";
 string BusyReason=>!Valid?S(Patch,"message","Choose your game folder in Settings."):Running?"Close the game, launcher and database before making changes. Detected "+string.Join(", ",Arr(state,"running").Select(Convert.ToString))+".":S(state,"storeError");
 void Layout(){
  Title=Product;Width=1120;Height=790;MinWidth=880;MinHeight=640;
  WindowStartupLocation=WindowStartupLocation.CenterScreen;Background=B(Ink);Foreground=B(White);FontFamily=new FontFamily("Segoe UI");FontSize=14;
  Icon=Pic("crystal.png",64);UseLayoutRounding=true;SnapsToDevicePixels=true;
  TextOptions.SetTextFormattingMode(this,TextFormattingMode.Display);
  WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.CanResize;
  WindowChrome.SetWindowChrome(this,new WindowChrome{CaptionHeight=62,ResizeBorderThickness=new Thickness(6),CornerRadius=new CornerRadius(0),GlassFrameThickness=new Thickness(0),UseAeroCaptionButtons=false});
  shell.RowDefinitions.Add(new RowDefinition{Height=new GridLength(68)});
  shell.RowDefinitions.Add(new RowDefinition());
  shell.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  shell.RowDefinitions.Add(new RowDefinition{Height=new GridLength(78)});
  shell.Background=B(Ink);Content=shell;
  var brand=Row(Art("crystal.png",42),Gap(T(Product,19,"#F5D9A5",false,true),10));
  var nav=new StackPanel{Orientation=Orientation.Horizontal};tabs=new Border[pages.Length];string[] icons={"home","archive","layers","gem","history"};
  for(int i=0;i<pages.Length;i++){int k=i;var btn=Btn(pages[i],icons[i],()=>Go(pages[k]),"plain");btn.Padding=M(13,12,13,12);
   tabs[i]=new Border{Child=btn,BorderThickness=M(0,0,0,2),Margin=M(2,2,2,0)};nav.Children.Add(tabs[i]);}
  WindowChrome.SetIsHitTestVisibleInChrome(nav,true);
  refresh=IconBtn("\uE72C","Refresh server status",()=>Scan(true));
  maximize=IconBtn("\uE922","Maximize or restore",ToggleSize);
  var controls=Row(refresh,IconBtn("\uE713","Settings",()=>Go("Settings")),Gap(new Border{Background=B(Edge),Width=1,Height=22},9,0,9),
    IconBtn("\uE921","Minimize to tray",HideToTray),maximize,IconBtn("\uE8BB","Close to tray. Use Exit in the tray menu to quit.",HideToTray));
  WindowChrome.SetIsHitTestVisibleInChrome(controls,true);
  top=Col("Auto * Auto",Gap(brand,20,0,22),nav,Gap(controls,0,0,12));
  shell.Children.Add(new Border{Child=top,Background=B("#0C1724"),BorderBrush=B(Edge),BorderThickness=M(0,0,0,1)});
  scroll=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,PanningMode=PanningMode.VerticalOnly};
  main.Children.Add(scroll);Grid.SetRow(main,1);shell.Children.Add(main);Grid.SetRow(strip,2);shell.Children.Add(strip);
  var player=Player();Grid.SetRow(player,3);shell.Children.Add(player);
  Grid.SetRowSpan(shade,4);shade.Visibility=Visibility.Collapsed;shade.Background=B("#C0020912");shell.Children.Add(shade);
  StateChanged+=(s,e)=>{if(WindowState==WindowState.Minimized&&!testing)HideToTray();shell.Margin=new Thickness(WindowState==WindowState.Maximized?8:0);};
  shell.SizeChanged+=(s,e)=>{
   if(hero!=null)hero.Height=BannerHeight();
   double pad=shell.ActualWidth<1000?3:10;brand.Visibility=shell.ActualWidth<995?Visibility.Collapsed:Visibility.Visible;
   foreach(var tab in tabs)((Button)tab.Child).Padding=M(pad,12,pad,12);
  };
  PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape&&shade.IsVisible){Dismiss();e.Handled=true;}else if(e.Key==Key.F5&&!busy&&!shade.IsVisible){Scan(true);e.Handled=true;}};
  Paint();
 }
 void ToggleSize(){WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;}
 void Go(string p){if(shade.Visibility==Visibility.Visible)return;page=p;Paint(true);scroll.ScrollToTop();}
 void Paint(bool animate=false){
  if(tabs==null)return;
  for(int i=0;i<pages.Length;i++){bool active=pages[i]==page;tabs[i].BorderBrush=B(active?Gold:Clear);tabs[i].Opacity=active?1:.73;}
  refresh.IsEnabled=!busy;
  hero=null;
  FrameworkElement view=page=="Overview"?Home():page=="Backups"?Backups():page=="Patch"?PatchPage():page=="World"?WorldPage():page=="History"?History():Settings();
  body.Content=view;
  if(animate&&Motion){
   view.BeginAnimation(OpacityProperty,new DoubleAnimation(.35,1,TimeSpan.FromMilliseconds(240)));
   var y=new TranslateTransform();view.RenderTransform=y;y.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(9,0,TimeSpan.FromMilliseconds(260)){EasingFunction=new QuadraticEase()});
  }
 }
 bool Motion=>!prefs.still&&SystemParameters.ClientAreaAnimation;
 FrameworkElement Home(){
  var banner=new Grid{Height=BannerHeight(),ClipToBounds=true,Background=B("#10273B")};hero=banner;
  var art=new Border{Background=new ImageBrush(harbor){Viewbox=new Rect(0,.085,1,.675),ViewboxUnits=BrushMappingMode.RelativeToBoundingBox,Viewport=new Rect(.19,0,.81,1),ViewportUnits=BrushMappingMode.RelativeToBoundingBox,Stretch=Stretch.Fill},RenderTransformOrigin=new Point(.78,.5)};
  var scale=new ScaleTransform(1.025,1.025);art.RenderTransform=scale;
  if(Motion){foreach(var dp in new[]{ScaleTransform.ScaleXProperty,ScaleTransform.ScaleYProperty})scale.BeginAnimation(dp,new DoubleAnimation(1.01,1.065,TimeSpan.FromSeconds(24)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,EasingFunction=new SineEase()});}
  banner.Children.Add(art);
  var shadeBrush=new LinearGradientBrush{StartPoint=new Point(0,0),EndPoint=new Point(1,0)};
  foreach(var s in new[]{new GradientStop(C("#FF081321"),.21),new GradientStop(C("#E9081524"),.35),new GradientStop(C("#24081929"),.59),new GradientStop(C("#00091623"),.76)})shadeBrush.GradientStops.Add(s);
  banner.Children.Add(new Border{Background=shadeBrush});
  banner.Children.Add(new Border{Background=new LinearGradientBrush(C("#00081120"),C("#AE091422"),90),Height=68,VerticalAlignment=VerticalAlignment.Bottom});
  if(Motion)banner.Children.Add(new Sparks());
  var title=T("Vana’diel",49,"#FFF1D8",false,true);
  var tag=Row(new Border{Width=23,Height=1,Background=B(Gold)},Gap(Eyebrow("Final Fantasy XI"),12));
  var apply=Btn(ApplyName,"layers",()=>{if(Status=="ready"||Status=="current")PlanApply();else Go("Patch");},"gold");
  var save=Btn("Back up server","archive",PlanBackup);
  save.Background=B("#E2102030");save.BorderBrush=B("#758795");
  apply.IsEnabled=save.IsEnabled=!busy;
  var actions=Row(apply,Gap(save,12));
  var features=Stack(Feature("Kingdom of Altonis",false,0),
                     Feature("Level 99 Rebalanced for 1–75",true,1),
                     Feature("All Expansions",true,2));
  var words=Stack(tag,Gap(title,0,2),Gap(features,0,5),Gap(actions,0,18));
  words.VerticalAlignment=VerticalAlignment.Center;words.HorizontalAlignment=HorizontalAlignment.Left;banner.Children.Add(Gap(words,44,0,0,4));
  var status=Box(Stack(Section("Server status","server",IconBtn("\uE713","Game and backup paths",()=>Go("Settings"))),
    Gap(Fact("gem","Forever version",Version==""?"Not detected":Version.Replace("XI: Forever Offline server ","")),0,6),
    Fact("layers","Altonis patch 4.4.5",busy&&operation=="scan"?"Checking…":PatchName,PatchColor),
    Fact("gem","World progression",WorldName,Aqua),
    Fact("clock","Game and launcher",!Valid?"Not checked":Running?"In use":"Closed",Running?Gold:Valid?Green:Muted),
    Rule(),Col("* Auto",Line(Valid?Root:"Choose your Forever installation",12,Muted),IconBtn("\uE8B7","Open game folder",()=>OpenFolder(Root)))));
  status.MinHeight=234;
  var recent=Stack(Section("Recent backups","archive",Btn("View all","arrow",()=>Go("Backups"),"plain")));
  if(Items.Length==0){
   var empty=Stack(Mark("archive",Aqua,44),Gap(T("No backups in this folder",16,White,true),0,12),Gap(T("Create one here, or choose an existing folder in Settings.",13,Muted),0,5));
   foreach(FrameworkElement child in empty.Children)child.HorizontalAlignment=HorizontalAlignment.Center;
   recent.Children.Add(Gap(empty,6,28,6));
  }else foreach(var x in Items.Take(3)){
   var b=Btn("",null,()=>{selected=S(x,"id");Go("Backups");},"plain",NameOf(x));b.HorizontalContentAlignment=HorizontalAlignment.Stretch;b.Padding=M(5,6,5,6);
   b.Content=Col("Auto * Auto",Gap(I("clock",18,Aqua),0,0,12),Stack(Line(NameOf(x),14,White,true),Line(Date(S(x,"created")),12,Muted)),Line(Size(N(x,"archive_bytes")),13,Muted));
   recent.Children.Add(b);
  }
  var guide=new WrapPanel{VerticalAlignment=VerticalAlignment.Center};
  guide.Children.Add(Gap(Eyebrow("Field guides",Muted),0,0,12));
  guide.Children.Add(Btn("World route","book",()=>OpenGuide("WORLD-ROUTE-75.html"),"plain"));
  guide.Children.Add(Btn("Equipment","shield",()=>OpenGuide("GEAR-75.html"),"plain"));
  guide.Children.Add(Btn("Weapon skills","skill",()=>OpenGuide("WEAPON-SKILLS-75.html"),"plain"));
  guide.Children.Add(Btn("Skill caps","book",()=>OpenGuide("SKILL-CAPS-75.html"),"plain"));
  guide.Children.Add(Btn("Job guide","book",()=>OpenGuide("JOBS-75.html"),"plain"));
  guide.Children.Add(Btn("Job Points","book",()=>OpenGuide("CAPACITY-75.html"),"plain"));
  guide.Children.Add(Btn("Moogli","shop",()=>OpenGuide("MOOGLI-75.html"),"plain"));
  guide.Children.Add(Btn("Wings story","book",()=>OpenGuide("WINGS-STORY-75.html"),"plain"));
  guide.Children.Add(Btn("Mod help","\uE897",()=>OpenGuide("HELP.html"),"plain"));
  var content=Stack(Col("* 18 *",status,null,Box(recent)),Gap(guide,0,10));
  if(!busy&&(!Valid||S(state,"storeError")!=""||Status=="partial"||Status=="blocked"))content.Children.Insert(0,Gap(Notice(S(state,"storeError")!=""?S(state,"storeError"):S(Patch,"message","Choose your game folder in Settings.")),0,0,0,14));
  var pending=Items.FirstOrDefault(x=>Yes(x,"recovery_required"));
  if(pending!=null)content.Children.Insert(0,Gap(Btn("Recovery pending. Keep Forever closed and resume from Backups.","history",()=>{selected=S(pending,"id");filter="";Go("Backups");},"danger"),0,0,0,14));
  return Stack(banner,Gap(content,32,23,32,15));
 }
 double BannerHeight()=>Math.Max(278,Math.Min(470,Math.Min((shell.ActualWidth>0?shell.ActualWidth:Width)*.29,(shell.ActualHeight>0?shell.ActualHeight:Height)-490)));
 sealed class Sparks:FrameworkElement {
  readonly Random rng=new Random(75);readonly double[,] stars=new double[66,4];readonly DispatcherTimer timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(40)};
  readonly System.Diagnostics.Stopwatch watch=System.Diagnostics.Stopwatch.StartNew();
  public Sparks(){
   IsHitTestVisible=false;for(int i=0;i<66;i++)for(int k=0;k<4;k++)stars[i,k]=rng.NextDouble();
   timer.Tick+=(s,e)=>InvalidateVisual();Loaded+=(s,e)=>timer.Start();Unloaded+=(s,e)=>timer.Stop();IsVisibleChanged+=(s,e)=>{if(IsVisible)timer.Start();else timer.Stop();};
  }
  protected override void OnRender(DrawingContext dc){
   double t=watch.Elapsed.TotalSeconds;
   double pulse=.5+.5*Math.Sin(1.6*t),spark=Math.Pow(.5+.5*Math.Cos(1.18*t),14);
   var center=new Point(ActualWidth*.780,ActualHeight*.485);
   var glow=new RadialGradientBrush(C("#9C7BFFFF"),C("#0008C8FF"));
   dc.PushOpacity(.18+.37*pulse);dc.DrawEllipse(glow,null,center,101,126);dc.Pop();
   dc.PushOpacity(.16+.8*spark);
   dc.DrawEllipse(glow,null,center,68,24);
   dc.DrawEllipse(B("#E1FFFF"),null,center,2+spark*3,2+spark*3);
   dc.DrawLine(new Pen(B("#B3FFFFFF"),1),new Point(center.X-37*spark,center.Y),new Point(center.X+37*spark,center.Y));
   dc.DrawLine(new Pen(B("#DCFFFFFF"),1),new Point(center.X,center.Y-18*spark),new Point(center.X,center.Y+18*spark));dc.Pop();
   double trail=(t+3)%15;
   if(trail<1.6){
    double x=ActualWidth*(.72-.18*trail),y=ActualHeight*(.02+.16*trail);
    dc.PushOpacity(.8*Math.Sin(Math.PI*trail/1.6));
    var tail=new LinearGradientBrush(C("#E5FFFF"),C("#00A9FFFF"),new Point(0,1),new Point(1,0));
    dc.DrawLine(new Pen(tail,1.4),new Point(x,y),new Point(x+90,y-22));
    dc.DrawEllipse(B("#FFFFFF"),null,new Point(x,y),1.7,1.7);dc.Pop();
   }
   for(int i=0;i<66;i++){double z=stars[i,2],x=ActualWidth*(.36+.64*stars[i,0])+9*Math.Sin(t*.31+i),y=ActualHeight*(1-((stars[i,1]+t*(.009+z*.022))%1)),r=.65+z*1.45;
    dc.PushOpacity((.36+.29*Math.Sin(t*(1+z)+i))*Math.Min(1,Math.Min(y,ActualHeight-y)/24));
    dc.DrawEllipse(B(i%3==0?"#67FFCE71":"#4961EAFF"),null,new Point(x,y),r*2.5,r*2.5);
    dc.DrawEllipse(B(i%3==0?"#FFE298":"#B2FFFF"),null,new Point(x,y),r,r);dc.Pop();
   }
  }
 }
}
}
