using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Shape=System.Windows.Shapes.Path;

namespace Altonis {
public partial class Guardian {
 // Release status belongs to the mod. The separate server panel checks this installation.
 FrameworkElement Feature(string name,bool live,int index){
  var status=T(live?"( Live )":"Coming Soon. . .",14,live?"#72EBD5":Gold,true);
  var row=Row(Gap(Crystal(live,index),-4,0,7),T(name,16,"#EDF4FC"),Gap(status,12));
  row.Height=29;
  return row;
 }
 static Shape Facet(string path,string color){
  return new Shape{Data=Geometry.Parse(path),Fill=B(color),Stretch=Stretch.None};
 }
 static Canvas CutGem(string[] palette){
  var gem=new Canvas{Width=28,Height=28};
  string[] cuts={
   "M14,2 L7,11 11,10 Z","M14,2 L11,10 17,9 Z","M14,2 L17,9 21,11 Z",
   "M7,11 L11,10 10,18 Z","M11,10 L17,9 14,17 10,18 Z",
   "M17,9 L21,11 18,18 14,17 Z","M10,18 L14,17 14,26 Z",
   "M14,17 L18,18 14,26 Z","M11,10 L14,17 10,18 Z","M17,9 L18,18 14,17 Z"
  };
  for(int i=0;i<cuts.Length;i++)gem.Children.Add(Facet(cuts[i],palette[i]));
  return gem;
 }
 static void Breathe(Animatable obj,DependencyProperty property,double from,double to,double seconds,double delay){
  obj.BeginAnimation(property,Pulse(from,to,seconds,delay));
 }
 static DoubleAnimation Pulse(double from,double to,double seconds,double delay){
  return new DoubleAnimation(from,to,TimeSpan.FromSeconds(seconds)){
   BeginTime=TimeSpan.FromSeconds(delay),AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,
   EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut}
  };
 }
 FrameworkElement Crystal(bool live,int index,bool gold=false){
  var root=new Canvas{Width=28,Height=28,IsHitTestVisible=false,SnapsToDevicePixels=false,UseLayoutRounding=false};
  var lift=new TranslateTransform();root.RenderTransform=lift;
  var glow=new System.Windows.Shapes.Ellipse{
   Width=live?42:26,Height=live?38:22,Opacity=live?.8:.45,
   Fill=new RadialGradientBrush(C(live?"#B32DFFF5":"#CCFFAE38"),C(live?"#0000C6FF":"#00FBB656"))
  };
  Canvas.SetLeft(glow,14-glow.Width/2);Canvas.SetTop(glow,(live?14:19)-glow.Height/2);
  root.Children.Add(glow);
  const string silhouette="M14,2 L7,11 10,18 14,26 18,18 21,11 Z";
  if(!live)root.Children.Add(CutGem(new[]{"#A8ADBB","#5C6578","#787D8E","#586273","#313C50","#222C40","#596075","#202C3C","#747A8A","#40495D"}));
  var light=CutGem(live
   ?new[]{"#B7FFFE","#54FFFD","#2AB3F9","#66E4FF","#1CE3EA","#019CC5","#80FFF3","#00B4CA","#E5FFFF","#00C3CB"}
   :new[]{"#FFF7CA","#FFF1AE","#FBD674","#F3AF42","#FFC652","#DB8D23","#FFF9C5","#FFC348","#FFE693","#F8AC3F"});
  root.Children.Add(light);
  var rim=Facet(silhouette,Clear);rim.Stroke=B(live?"#BBEFFFFF":"#B7E5CCA2");rim.StrokeThickness=.75;rim.StrokeLineJoin=PenLineJoin.Round;
  root.Children.Add(rim);
  if(!live&&!gold){
   // The amber charge rises only into the lower facets, even at its brightest.
   var surface=new TranslateTransform(0,15);
   light.Clip=new RectangleGeometry(new Rect(0,0,28,28)){Transform=surface};
   var edge=Facet("M9,0 L19,0 14,1.1 Z","#FFF1BB");edge.RenderTransform=surface;root.Children.Add(edge);
   if(Motion)Breathe(surface,TranslateTransform.YProperty,16.5,13.7,2.45,0);
  }else{
   var star=Facet("M19,3 L19.8,7.2 24,8 19.8,8.8 19,13 18.2,8.8 14,8 18.2,7.2 Z","#FFFFFF");
   star.Opacity=.84;root.Children.Add(star);
   if(Motion)star.BeginAnimation(OpacityProperty,Pulse(.07,1,.95+index*.19,index*.43));
  }
  if(Motion){
   Breathe(lift,TranslateTransform.YProperty,1,-1,1.7+index*.21,index*.37);
   glow.BeginAnimation(OpacityProperty,Pulse(live?.48:.25,live?1:.64,1.45+index*.17,index*.2));
  }
  return root;
 }
}
}
