using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using J=System.Collections.Generic.Dictionary<string,object>;
namespace Altonis {
public partial class Guardian {
 string ActiveWorld=>S(Patch,"world");
 static readonly string[] PackNames={"Base","Wings opening","Wings finale","Adoulin opening","Adoulin finale","Reisenjima"};
 int WorldIndex=>int.TryParse(ActiveWorld,out var number)&&number>=0&&number<PackNames.Length?number:-1;
 bool LastWorld=>WorldIndex==5;
 string NextPack=>PackNames[Math.Min(PackNames.Length-1,Math.Max(0,WorldIndex+1))];
 string WorldName=>WorldIndex>=0?PackNames[WorldIndex]:Status=="blocked"?"Check Patch":"Install Base";
 void OpenWorld(int pack){
  var file=Path.Combine(Base,"guides","world",pack==1?"index.html":pack+".html");
  if(!File.Exists(file)){Tell("Guide unavailable","Restore the World guide from this release.");return;}
  Open(file);
 }
 J Evidence=>Obj(Patch,"milestone");
 string RunId=>S(Evidence,"run");
 bool Verified=>Yes(Evidence,"verified");
 bool Earned=>Yes(Evidence,"earned");
 bool spoilers;
 J WorldArgs()=>new J{{"partial",false},{"version",Version},{"world",ActiveWorld},{"run",RunId}};
 void AdvanceWorld(){
  if(!Ready()||Status!="current"||WorldIndex<0||LastWorld||!Verified)return;
  var args=WorldArgs();args["advance"]=WorldIndex+1;
  Dialog("Open "+NextPack+" for this world?",Stack(Notice("Everyone enters "+NextPack+" on the next server start."),
   Gap(T("Earlier gear stays available. Players still earn the new pieces. Squad auto-equip follows the active world."),0,15),
   Gap(T("Altonis will verify a backup, check the character again and install the next pack. You can return to Base with Clear milestones.",14,Muted),0,12),
   Gap(T(Store,13,Gold),0,16)),"Back up and advance",()=>Change("apply","Opening "+NextPack,args),true);
 }
 void ResetWorld(bool fresh,int target=0){
  if(!Ready()||Status!="current"||RunId=="")return;
  string mode=target==4?"reisenjima":target==3?"adfinale":target==2?"adoulin":target==1?"finale":fresh?"fresh":"clear";var args=WorldArgs();args["advance"]=mode;args["confirmReset"]=mode;
  Dialog(target>0?"Return to "+PackNames[target]+"?":fresh?"Start a new journey?":"Clear world milestones?",Stack(
   Notice("This affects everyone on this server. Close Forever first."),
   Gap(T("Return to "+PackNames[target]+". Lock the later equipment for players and Squad. Characters keep their items and original mission progress."),0,14),
   Gap(T(fresh?"Only characters created after this reset can earn the milestone. Existing characters can still play.":target==4?"Use !reisenjima reprise at Holla, then record a fresh arrival.":target==3?"Visit Brenton in Adoulin and use !finale reprise to re-earn the Finale milestone.":"Previously qualifying characters need a new qualifying story completion. A one-time ending may require another character. Characters excluded by an earlier new journey stay excluded.",14,Gold),0,14),
   Gap(T("Altonis verifies a recovery backup before making changes. Restoring it also rewinds later saves. Restart Forever after the reset.",14,Muted),0,14)),
   fresh?"Back up and start over":"Back up and clear",()=>Change("apply","Returning to "+PackNames[target],args),true);
 }
 FrameworkElement Checklist(bool ready){
  var c=Stack(Section(LastWorld?"Reisenjima active":NextPack+" milestone","clock"),Gap(T("One adventurer must meet every requirement. Squad members do not count.",14,Muted),0,10),
    Gap(Btn(spoilers?"Hide story names":"Show story names","book",()=>{spoilers=!spoilers;Paint();},"plain"),0,6));
  var labels=spoilers?new[]{"One job at level 75","Dawn","The Empress Crowned","Rhapsody in Crimson","The Battle of Xarcabard","A Token of Troth","Glimmer of Portent","Undying Light","First Reisenjima arrival"}:new[]{"One job at level 75","Promathia ending","Aht Urhgan ending","Rhapsodies key item","Crystal War milestone","Wings story ending","Adoulin Opening ending","Adoulin Finale ending","Reisenjima arrival"};
  var rows=Rows(Evidence,"rows");
  if(rows.Length==0)c.Children.Add(T("Use !world in game or verify with Forever closed to see character progress.",14,Muted));
  if(ready&&!LastWorld){
   var verify=Btn("Verify milestone","\uE72C",()=>{if(Ready())Change("milestone","Verifying milestone",WorldArgs());});
   verify.IsEnabled=!busy;c.Children.Add(Gap(verify,0,14));
  }
  c.Children.Add(Gap(T("Close the game, Forever server and launcher before verifying or changing the world. Restart after applying.",13,Muted),0,12));
  foreach(var r in rows){
   int needed=WorldIndex>=4?9:Math.Max(4,4+WorldIndex);
   long bits=N(r,"bits"),block=N(r,"block");int count=0;
   for(int i=0;i<needed;i++)if((bits&(1<<i))!=0)count++;
   c.Children.Add(Rule());
   c.Children.Add(Col("* Auto",T(S(r,"name"),16,White,true),T(count+" / "+needed,15,Gold,true)));
   if(block!=0)c.Children.Add(T(block==2?"Earlier journey · excluded":"Cleared · needs a new completion",13,Gold));
   for(int i=0;i<needed;i++){
    bool ok=(bits&(1<<i))!=0;
    c.Children.Add(Gap(T((ok?"✓   ":"○   ")+labels[i],14,ok?Aqua:Muted),0,5));
   }
   long when=N(r,"earned");if(when==0&&Verified&&count==needed&&block==0)when=N(Evidence,"checked");
   if(when>0)c.Children.Add(Gap(T((N(r,"earned")>0?"Earned ":"Checked ")+new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds(when).ToLocalTime().ToString("g"),13,Muted),0,7));
  }
  if(ready){
   if(LastWorld)c.Children.Add(Gap(Btn("Clear Reisenjima only","clock",()=>ResetWorld(false,4),"plain"),0,10));
   if(WorldIndex>=4)c.Children.Add(Gap(Btn("Return to Adoulin Opening","clock",()=>ResetWorld(false,3),"plain"),0,10));
   if(WorldIndex>=3)c.Children.Add(Gap(Btn("Return to Wings Finale","clock",()=>ResetWorld(false,2),"plain"),0,10));
   if(WorldIndex>=1)c.Children.Add(Gap(Btn("Return to Wings opening","clock",()=>ResetWorld(false,1),"plain"),0,10));
   c.Children.Add(Rule());c.Children.Add(T("Return to Base",16,White,true));
   c.Children.Add(Gap(T("Both options keep saves and inventory. Review who can qualify before confirming.",13,Muted),0,7));
   c.Children.Add(Gap(Btn("Clear milestones","clock",()=>ResetWorld(false),"plain"),0,8));
   c.Children.Add(Btn("Start a new journey","clock",()=>ResetWorld(true),"plain"));
  }
  return Box(c);
 }
 FrameworkElement WorldPage(){
  bool installed=WorldIndex>=0,ready=installed&&Status=="current"&&RunId!="";
  string tagI=Verified?"Verified":Earned?"Earned":"Locked";
  var next=Btn(!ready?"Review patch":LastWorld?"Browse Reisenjima":Verified?"Advance world":"Advance locked",LastWorld?"book":"layers",()=>{
    if(!ready)Go("Patch");else if(LastWorld)OpenWorld(5);else AdvanceWorld();
  },"gold");
  next.IsEnabled=!busy&&(!ready||LastWorld||Verified);
  string hint=!ready?"Apply 4.4.5 in Patch. Existing worlds keep their active pack.":LastWorld?"Use !reisenjima for the trials, the Moogli report and reward orders.":Verified?NextPack+" is verified. Advance when your party is ready.":Earned?"Congratulations! Close Forever and verify your milestone to enable Advance.":NextPack+" is locked. Check progress with !world in game. You can preview every pack.";
  string jobs=!ready?"Apply 4.4.5 to enable the Job Point tiers for your current world."
    :LastWorld?"Rank 20 and full Job Mastery at 2,100 JP spent."
    :WorldIndex>=4?"Job Breaker available · Rank 15 and Gifts through 1,200 JP spent."
    :WorldIndex==3?"Job Breaker available · Rank 10 and Gifts through 550 JP spent."
    :WorldIndex==2?"Bank 10 Merits for Job Breaker in Adoulin Opening."
    :"Earn Merits at level 75. Job Breaker opens in Adoulin Opening.";
  var banner=Box(Stack(Col("* Auto",Stack(Eyebrow("Current world"),Gap(T(WorldName,31,White,false,true),0,5)),next),
    Gap(T(hint,14,Muted),0,9),Gap(T("All expansions stay enabled. The active pack controls equipment for everyone, including squads.",13,Aqua),0,6),Gap(T(jobs,13,Gold),0,8)),"#172C3F",21);
  var list=Stack();
  string[] notes={"Classic level 75 equipment, GEO and RUN rewards, and Mandau for Dancer.",
    (N(Patch,"count")>0?N(Patch,"count")+" pieces. ":"")+"Relic +2 for all 22 jobs, early Abyssea sets and more.",
    "702 pieces including Empyrean armor, legendary upgrades and Shinryu rewards.",(N(Patch,"openingCount")>0?N(Patch,"openingCount")+" pieces. ":"")+"Coalition, Reive and introductory Adoulin gear.",
    (N(Patch,"finaleCount")>0?N(Patch,"finaleCount")+" pieces. ":"")+"Delve, Alluvion Skirmish, Vagary, earned +2 reforges and a choice of ending ring.",(N(Patch,"reisenjimaCount")>0?N(Patch,"reisenjimaCount")+" pieces. ":"")+"Grove and summit hunts, earned +3 and +4 reforges, Aeonics and full Job Mastery."};
  for(int i=0;i<6;i++){
   int p=i;bool open=i<=WorldIndex;
   bool pending=i==WorldIndex+1&&!LastWorld;
   string tag=open?(i==WorldIndex?"Current":"Open"):i==0?"Start here":pending?tagI:"Locked";
   var browse=Btn(i==0?"Equipment":"View gear","book",()=>{if(p==0)OpenGuide("GEAR-75.html");else OpenWorld(p);},"plain");
   var gem=Crystal(open,i,pending&&Verified);if(!open&&(!pending||(!Verified&&!Earned)))gem.Opacity=.38;
   list.Children.Add(Gap(Box(Col("42 * Auto",gem,Stack(Row(T((i==0?"":new[]{"","I","II","III","IV","V"}[i]+"   ")+PackNames[i],17,White,true),Gap(Chip(tag,open?Aqua:pending?Gold:Muted),12)),Gap(T(notes[i],13,Muted),0,4,8)),browse),open?"#122D35":PanelBg,15,10,open?"#347278":Edge),0,0,0,10));
  }
  list.Children.Add(Box(Stack(T("Relic armor +2",15,White,true),Gap(T("In Wings, trade Moogli in Selbina a Relic piece and 50 Dynamis coins, or its +1 and 30 coins. Use one kind of single coin. The trade consumes both.",14,Muted),0,8))));
  var notesPanel=Checklist(ready);
  notesPanel.VerticalAlignment=VerticalAlignment.Top;
  return Page(Heading("World progression","Level 75    ·    Browse any pack without changing your save",Row(Btn("World route","book",()=>OpenGuide("WORLD-ROUTE-75.html")),Gap(Btn("Battle guide","book",()=>OpenWorld(7)),8),Gap(Btn("Armor paths","book",()=>OpenWorld(6)),8),Gap(Btn("Job Points","book",()=>OpenGuide("CAPACITY-75.html")),8))),banner,Gap(Col("1.9* 18 *",list,null,notesPanel),0,18));
 }
}
}
