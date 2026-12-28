'use strict';
const $=id=>document.getElementById(id);
const {jobs,items,world=false,pack='',root='./',defaultJob='',contentChoices=[],contentLabel='',state=null,stateLabel=''}=
 window.altonisEquipment || window.altonisEraGear;
const weaponPaths=pack==='weapons';
const armorPaths=pack==='armor';
const browsingState=state!==null;
const stockBrowse=pack==='all'||weaponPaths&&!browsingState;
const allContent=pack==='all'?'All states':weaponPaths?'All paths':contentLabel==='Armor set'?'All sets':'All content';
const contentNames=new Map([['',allContent],...contentChoices.map(([id,title])=>[id,title])]);
const defaultSort=(weaponPaths||armorPaths)&&!browsingState?'path':world?'name':'asc';
const find=new Map(items.map(x=>[x.i,x])),chunk=48;
const reference=window.altonisGearReference;
const useVanilla=window.altonisVanillaEquipment===true;
const esc=s=>String(s).replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const norm=s=>String(s).toLowerCase().normalize('NFKD').replace(/['’.\u0300-\u036f]/g,'').replace(/[-_/]/g,' ').replace(/\s+/g,' ').trim();
// Time Mage's place in the job mask is not next to the other 22.
const jobBit=i=>1<<(jobs[i][2]??i);
const jobNames=mask=>jobs.filter((j,i)=>mask&jobBit(i)).map(j=>j[0]);
const jobList=x=>jobNames(x.j);
const fmt=n=>n.toLocaleString('en-US');
const slotNames={1:'Main',2:'Sub',3:'Main/Sub',4:'Ranged',8:'Ammo',16:'Head',32:'Body',64:'Hands',128:'Legs',256:'Feet',512:'Neck',1024:'Waist',6144:'Ear',24576:'Ring',32768:'Back'};
const sources={reward:'Pack reward',moogli:'Moogli',shop:'Shop',nm:'NM drop',drop:'Drop',craft:'Craft',ah:'Auction',other:'Other',unknown:'Unconfirmed'};
const families=['Weapons','Off hand','Ranged','Armor','Accessories'];
const slotGroups=world?families.filter(name=>items.some(x=>x.g===name)):families;
const alpha=new Intl.Collator('en',{numeric:true,sensitivity:'base'});
for(const x of items){
 const t=window.itemText?.[x.i];
 if(t&&(!world||x.packName==='Base')){x.j=t.jobs;x.l=t.level;x.t=t.desc;x.rare=t.rare;x.ex=t.ex;x.slot=slotNames[t.slot];}
 const bell=window.altonisHandbells?.[x.i];
 if(bell&&(!world||x.packName==='Base')){x.t=bell.tooltip;x.l=bell.level;x.p=bell.role;}
 const stock=useVanilla&&reference?.vanilla?.[x.i];
 if(stock&&!x.hold){
  const [,il,,skill,damage,delay,stats]=stock;
  const attack=damage&&skill?'DMG:'+(skill===1?'+':'')+damage+
    (delay?(skill===1?' · Server delay ':' Delay:')+delay:''):'';
  x.t=[attack,stats.join(' · ')].filter(Boolean).join('\n');
  x.il=il;
  x.b='';
  x.note='';
 }
 x.def=Number(/(?:^|\s)DEF:\s*(\d+)/i.exec(x.t)?.[1]||0);
 x.dmg=Number(/(?:^|\s)DMG:\s*\+?(\d+)/i.exec(x.t)?.[1]||0);
 x.slot=x.slot||x.s;
 const a=x.a;x.from=['shop','drop','craft','other'].filter(k=>a[k].length);
 x.stockLeads=reference?.stockLeads?.[x.i]||[];
 if(x.stockLeads.length&&!x.from.includes('other'))x.from.push('other');
 if(a.nm)x.from.push('nm');
 if(a.shop.some(t=>t.startsWith('Moogli')))x.from.push('moogli');
 if(x.route)x.from.push('reward');
 if(a.ah)x.from.push('ah');
 x.from.push(x.from.length?'known':'unknown');
 if((x.j&4194303)===4194303)x.j|=1<<23;
 x.jobs=jobList(x);
 x.search=norm([x.i,x.n,x.db,x.slot,x.s,x.g,x.p,x.t,x.b,x.route,x.originalLevel,x.packName,x.pathName,x.rare?'rare':'',x.ex?'ex':'',x.q===3?'signature':'',...x.from,...a.shop,...a.drop,...a.craft,...a.other,...x.stockLeads].join(' '));
}
function option(parent,text,value){parent.append(new Option(text,value))}
jobs.forEach(([code,name],i)=>option($('job'),code+' · '+name,i+1));
if(world){
 $('query').placeholder='Item, ID, stat, enemy or source';
 $('levelbar').hidden=true;
 $('content-label').textContent=contentLabel;
 $('content-options').innerHTML=[...contentNames].map(([id,title])=>
  '<button data-content="'+esc(id)+'">'+esc(title)+'</button>').join('');
 $('tier-label').textContent='Pack access';
 $('role-label').textContent='Reward group';
 $('tier').replaceChildren();
 for(const [text,value] of [['Available gear',''],['Earned Squad access','earned'],
   ['Restored base stats','restored']])option($('tier'),text,value);
 if(stockBrowse)option($('tier'),weaponPaths?'Stock variants':'Unadapted weapons','unadapted');
 if(pack==='all'){
  option($('tier'),'Altonis gear originally Lv. 75–98','assigned-range');
  option($('tier'),'Stock gear originally Lv. 75–98','stock-range');
 }
 option($('source'),'Pack rewards','reward');
 $('sort').replaceChildren();
 if(defaultSort==='path')option($('sort'),armorPaths?'Armor path':'Weapon path','path');
 for(const [label,value] of [['Item name','name'],['Original equip level','original'],
  ['Highest item level','item-level']])option($('sort'),label,value);
}
option($('sort'),'Highest DEF','def');
option($('sort'),'Highest DMG','dmg');
for(const name of slotGroups){
 const group=document.createElement('optgroup');group.label=name;
 option(group,'All '+name.toLowerCase(),name);
 [...new Set(items.filter(x=>x.g===name).map(x=>x.s))].sort().forEach(n=>option(group,n,n));
 $('slot').append(group);
}
[...new Set(items.map(x=>x.p))].sort().forEach(n=>option($('role'),n,n));
const highest=stockBrowse?99:75;
$('lo').max=$('hi').max=highest;
if(!world){
 const bands=[[1,75],[1,10],[11,20],[21,30],[31,40],[41,50],[51,60],[61,70],[71,75],[75,75]];
 $('bands').innerHTML=bands.map(([a,b],i)=>'<button data-band="'+a+'-'+b+'">'+(!i?'All':a===b?'75 only':a+'–'+b)+'</button>').join('');
}
let pinned=[],filtered=[],start=0,end=0,inventory=false,openIds=[],selectedContent='';
const clamp=(v,d)=>Math.min(highest,Math.max(1,Math.trunc(+v||d)));
function filters(){
 const f={lo:clamp($('lo').value,1),hi:clamp($('hi').value,highest)};
 for(const k of ['job','slot','source','tier','role','query','sort'])f[k]=$(k).value;
 for(const k of ['race','rare','ex'])f[k]=$(k).checked;
 f.content=f.tier==='stock-range'||f.tier==='unadapted'&&!weaponPaths?'':selectedContent;
 return f;
}
function matchesTier(x,tier){
 if(!world)return !tier||(tier==='new'?x.q>=0:tier==='prior'?x.q<0:x.q===3);
 if(tier==='stock-range')return x.hold&&x.stockRange;
 if(tier==='unadapted')return x.hold&&x.unadapted!==false;
 if(x.hold)return false;
 if(tier==='assigned-range'){
  const original=reference.vanilla[x.i]?.[0];
  return original>=75&&original<=98;
 }
 return !tier||tier==='earned'&&!x.free&&x.packName!=='Base'||tier==='free'&&x.free||tier==='restored'&&x.restored;
}
function resultSet(f){
 const query=norm(f.query||''),words=query.split(' ').filter(Boolean);
 const id=/^#?(\d{4,})$/.exec(query)?.[1];
 // An explicit HQ name should not match the normal item just because it has a +1 stat.
 const exact=/\+\d+$/.test(query)&&items.some(x=>norm(x.n)===query);
 return items.filter(x=>matchesTier(x,f.tier)&&x.l>=f.lo&&x.l<=f.hi&&(!f.job||(x.j&jobBit(Number(f.job)-1)))&&
  (!id||x.i===+id)&&(!f.content||x.content===f.content)&&
  (!exact||norm(x.n)===query)&&
  (!f.slot||f.slot===x.g||f.slot===x.s)&&(!f.source||x.from.includes(f.source))&&(!f.race||!x.r)&&(!f.rare||x.rare)&&(!f.ex||x.ex)&&
  (!f.role||x.p===f.role)&&(id||words.every(k=>x.search.includes(k))));
}
const pic=i=>{const uri=window.itemIcon?.(i)||window.altonisEquipment?.icon?.(i);return uri?'<img class="pic" alt="" width="32" height="32" src="'+uri+'">':'<span class="pic" aria-hidden="true">◇</span>'};
function quick(f,base){
 // Keep the category emblems stable even when a job cannot equip the pictured item.
 const reps=[['',0],['Weapons',18276],['Off hand',15070],['Ranged',18348],['Armor',12555],['Accessories',15808]];
 const group=families.includes(f.slot)?f.slot:items.find(x=>x.s===f.slot)?.g;
 $('slots').innerHTML=reps.filter(([g])=>!g||slotGroups.includes(g)).map(([g,id])=>{
  const rows=g?base.filter(x=>x.g===g):base;
  return '<button data-slot="'+g+'" aria-pressed="'+((group||'')===g)+'">'+(g?pic(id):'')+(g||'All gear')+' <small>'+fmt(rows.length)+'</small></button>';
 }).join('');
 const sub=$('subslots');sub.hidden=!group;
 const types=group?[...new Set(items.filter(x=>x.g===group).map(x=>x.s))].sort():[];
 sub.innerHTML=types.map(s=>{
  const rows=base.filter(x=>x.s===s),representative=rows[0]||items.find(x=>x.s===s);
  return '<button data-slot="'+esc(f.slot===s?group:s)+'" aria-pressed="'+(f.slot===s)+'">'+pic(s==='Rings'?15808:representative.i)+esc(s)+' <small>'+fmt(rows.length)+'</small></button>';
 }).join('');
 for(const b of $('bands').children)b.setAttribute('aria-pressed',b.dataset.band===f.lo+'-'+f.hi);
 if(world){
  $('contentbar').hidden=!contentChoices.length||f.tier==='stock-range'||f.tier==='unadapted'&&!weaponPaths;
  for(const b of $('content-options').children)b.setAttribute('aria-pressed',b.dataset.content===f.content);
 }
 $('extra').querySelector('summary').textContent='More filters'+([f.tier,f.role,f.rare,f.race,f.ex].some(Boolean)?' · active':'');
}
function jumpIndex(f){
 const byItemLevel=f.sort==='item-level';
 const byPath=f.sort==='path';
 const stat=['def','dmg'].includes(f.sort)?f.sort:'';
 const sel=$('jump');sel.replaceChildren();option(sel,stat?'Jump to '+stat.toUpperCase():byPath?'Jump to '+(armorPaths?'armor':'weapon')+' path':byItemLevel?'Jump to item level':f.sort==='name'?'Jump to name':f.sort==='special'?'Jump to item':'Jump to level','');
 let prev='';
 filtered.forEach((x,i)=>{
  const key=stat?x[stat]:byPath?x.pathName:byItemLevel?x.il||0:f.sort==='name'?x.n[0].toUpperCase():f.sort==='special'?Math.floor(i/chunk):f.sort==='original'?x.originalLevel||x.l:x.l;
  const label=stat?(key?stat.toUpperCase()+' '+key:'No '+stat.toUpperCase()):byPath?key:byItemLevel?(key?'Item Lv. '+key:'No item level'):f.sort==='name'?key:f.sort==='special'?fmt(i+1)+' · '+x.n:'Lv. '+key;
  if(key!==prev){option(sel,label,i);prev=key}
 });sel.disabled=!filtered.length;
}
function filter(){
 const f=filters(),base=resultSet({...f,slot:''});
 filtered=base.filter(x=>!f.slot||x.s===f.slot||x.g===f.slot);
 const byPath=(a,b)=>alpha.compare(a.pathName,b.pathName)||a.pathIndex-b.pathIndex;
 const stat=['def','dmg'].includes(f.sort)?f.sort:'';
 filtered.sort((a,b)=>(stat?b[stat]-a[stat]:f.sort==='path'?byPath(a,b):f.sort==='name'?0:f.sort==='special'?b.q-a.q||a.l-b.l:f.sort==='desc'?b.l-a.l:
  f.sort==='original'?(a.originalLevel||a.l)-(b.originalLevel||b.l):f.sort==='item-level'?(b.il||0)-(a.il||0):a.l-b.l)||alpha.compare(a.n,b.n)||a.i-b.i);
 quick(f,base);jumpIndex(f);
 $('count').textContent=fmt(filtered.length)+(filtered.length===1?' item':' items');
 const worldScope=f.tier==='stock-range'?'Stock Lv. 75–98':f.tier==='assigned-range'?'Altonis gear · Original Lv. 75–98':
  f.tier==='unadapted'&&!weaponPaths?'Unadapted weapons':stateLabel&&f.content?stateLabel+' · '+contentNames.get(f.content):stateLabel||contentNames.get(f.content);
 const scope=world?worldScope:'Lv. '+f.lo+(f.lo===f.hi?'':'–'+f.hi);
 $('context').textContent=[jobs[+f.job-1]?.[0]||'All jobs',scope,f.slot,useVanilla?'Vanilla stats':''].filter(Boolean).join('  ·  ');
 renderFrom(0);syncUrl();window.altonisEquipment?.updateLinks?.(f);
}
function game(x){
 const flags=[x.rare?'Rare':'',x.ex?'Ex':''].filter(Boolean).join('  ');
 const jobsLine=x.jobs.length===jobs.length?'All Jobs':x.jobs.map(esc).join('/<wbr>');
 return '<span class="game">'+pic(x.i)+'<span><span class="flags">'+flags+'</span><span class="name">'+esc(x.n)+'</span><br>['+esc(x.slot)+'] '+esc(x.r||'All Races')+
 '<span class="desc" style="display:block">'+esc(x.t)+'</span><span class="wear">Lv.'+x.l+' '+jobsLine+(x.il?' · Item Lv. '+x.il:'')+'</span></span></span>';
}
function pinButton(x){
 const on=pinned.includes(x.i);
 return '<button data-pin="'+x.i+'" aria-label="Compare '+esc(x.n)+'" aria-pressed="'+on+'" '+(!on&&pinned.length===2?'disabled':'')+'>'+(on?'✓ Selected':'+ Compare')+'</button>';
}
function card(x){
 const chips=Object.keys(sources).filter(k=>x.from.includes(k)&&!(k==='shop'&&x.from.includes('moogli'))&&!(k==='drop'&&x.from.includes('nm'))).map(k=>'<span class="'+k+'">'+sources[k]+'</span>').join('');
 const pathStage=x.pathName?x.pathName+' · '+x.pathLabel:'';
 const body=inventory?pic(x.i)+'<span class="gold">Lv. '+x.l+'</span><strong>'+esc(x.n)+(pathStage?'<small class="path-stage">'+esc(pathStage)+'</small>':'')+'</strong><span class="slotName">'+esc(x.s)+'</span><span class="summaryStat">'+esc(x.t.replace(/\n/g,'  '))+'</span>':game(x);
 const stage=x.packName?'<span class="pack-meta">'+(pathStage&&!inventory?esc(pathStage)+' · ':'')+esc(x.packName)+' · #'+x.i+(x.originalLevel&&x.originalLevel!==x.l?' · Original Lv. '+x.originalLevel:'')+'</span>':'';
 return '<article class="card"><button class="openItem" data-view="'+x.i+'" aria-label="'+esc(x.n)+', level '+x.l+', '+esc(x.s)+'. View stats and sources">'+body+'</button><div class="cardfoot"><button class="detail" data-view="'+x.i+'">Details ›</button><div class="sources">'+stage+chips+'</div>'+pinButton(x)+'</div></article>';
}
function emptyResults(){
 const f=filters();
 if(world&&f.job&&f.query.trim()){
  const matches=resultSet({...f,job:''});
  if(matches.length){
   const eligible=[...new Set(matches.flatMap(item=>item.jobs))];
   const scope=eligible.length<=4?' for '+eligible.join(' / '):' across all jobs';
   return '<div class="empty"><h3>No matches for '+esc(jobs[+f.job-1][0])+'</h3><p>'+
    fmt(matches.length)+(matches.length===1?' match':' matches')+esc(scope)+
    '.</p><button data-all-jobs="1">Search all jobs</button></div>';
  }
 }
 return '<div class="empty"><h3>'+(f.lo>f.hi?'Minimum level exceeds maximum level':'No matching equipment')+
  '</h3><p>'+(world?'Try removing a filter or changing your search.':'Try widening the level range or removing a filter.')+
  '</p><button data-reset="1">Show all equipment</button></div>';
}
function renderFrom(i){
 start=i;end=Math.min(start+chunk,filtered.length);
 $('cards').innerHTML=filtered.length?filtered.slice(start,end).map(card).join(''):emptyResults();
 range();tray();
}
function range(){
 $('earlier').hidden=!start;$('more').hidden=end>=filtered.length;
 $('range').textContent=filtered.length?fmt(start+1)+'–'+fmt(end)+' of '+fmt(filtered.length):'';
}
function append(){
 if(end>=filtered.length)return;
 const next=Math.min(end+chunk,filtered.length);
 $('cards').insertAdjacentHTML('beforeend',filtered.slice(end,next).map(card).join(''));end=next;range();
}
function toResults(){
 $('bar').scrollIntoView({block:'start'});
}
$('more').onclick=append;
if('IntersectionObserver' in window)new IntersectionObserver(entries=>{if(entries[0].isIntersecting)append()},{rootMargin:'500px'}).observe($('more'));
$('earlier').onclick=()=>{
 const a=Math.max(0,start-chunk);
 $('cards').insertAdjacentHTML('afterbegin',filtered.slice(a,start).map(card).join(''));start=a;range();toResults();
};
$('jump').onchange=()=>{if($('jump').value==='')return;renderFrom(+$('jump').value);$('jump').value='';toResults()};
function mode(list){
 inventory=list;$('cards').classList.toggle('inventory',list);
 $('cardsMode').setAttribute('aria-pressed',!list);$('listMode').setAttribute('aria-pressed',list);
 $('cards').innerHTML=filtered.slice(start,end).map(card).join('');if(!filtered.length)renderFrom(0);syncUrl();
}
$('cardsMode').onclick=()=>mode(false);$('listMode').onclick=()=>mode(true);
function list(title,arr){return arr.length?'<h4>'+title+'</h4><ul>'+arr.map(s=>'<li>'+esc(s)+'</li>').join('')+'</ul>':''}
function routes(x){
 const a=x.a;
 if(x.from.includes('unknown'))return '<p>No source was confirmed. Other quest, trade or event routes may exist.</p>';
 const shelf=a.shop.find(source=>source.startsWith('Moogli'))?.match(/\b([A-Z]{3}) (?:shelf|75)\b/)?.[1];
 const shopLink=x.from.includes('moogli')?'<a href="'+root+'MOOGLI-75.html?id='+x.i+
  (shelf?'&amp;job='+shelf:'')+'">Open Moogli’s shop →</a>':'';
 return (x.route?'<h4>Altonis acquisition</h4><p>'+esc(x.route)+'</p>':'')+
 list('Shops',a.shop)+shopLink+
 list('Monster drops',a.drop)+list('Crafting',a.craft)+(find.has(a.hq)?'<button data-view="'+a.hq+'">View '+esc(find.get(a.hq).n)+'</button>':'')+
 list('Other leads',a.other)+list('Stock source leads',x.stockLeads)+(a.ah?'<h4>Auction house</h4><p>Listed in the original survey. Check current stock in game.</p>':'');
}
function vanilla(x){
 const stock=reference?.vanilla?.[x.i];
 if(!stock)return 'No matching item in the vanilla Forever server data.';
 const [lv,il,mask,skill,damage,delay,stats]=stock;
 return ['Lv. '+lv+(il?' · Item Lv. '+il:'')+' · '+jobNames(mask).join(' / '),
  damage?'DMG:'+damage+(delay?' · '+(skill===1?'Server delay ':'Delay:')+delay:''):'',stats.join(' · ')].filter(Boolean).join('\n');
}
function sheet(x){
 const phase=x.packName||(x.q<0?'Earlier tuning':x.q===3?'Signature pick':'Era Gear');
 const squad=world&&!x.hold&&x.packName!=='Base'?'Squad gift required':'';
 const worldRoot=true?'world/':'world/';
 const wings=(!world&&reference?.wingsUpgrades?.[x.i]||[]).map(([id,name])=>
  [id,'Wings Finale upgrade · '+name+' #'+id,worldRoot+'2.html?id='+id]);
 const related=[...(x.related||[]),...wings].map(([id,label,href])=>find.has(id)?'<button data-view="'+id+'">'+esc(label)+'</button>':'<a href="'+esc(href)+'">'+esc(label)+'</a>');
 if(x.pathLink)related.push('<a href="'+esc(x.pathLink[0])+'">'+esc(x.pathLink[1])+'</a>');
 return '<article class="sheet"><div style="display:flex">'+game(x)+'</div><div class="meta">'+esc(x.s)+' · '+esc(phase)+' · Item '+x.i+'</div>'+
 pinButton(x)+(squad?'<p class="muted">'+squad+'</p>':'')+
 (x.b?'<h3>'+esc(x.p)+'</h3><p>'+esc(x.b)+'</p><small class="muted">These bonuses are already included on the card.</small>':'')+
 (x.note?'<p class="muted">'+esc(x.note)+'</p>':'')+
 '<details><summary>Vanilla · Forever '+esc(window.altonisGearReference?.forever||'stock')+'</summary><div class="old">'+esc(vanilla(x))+'</div></details>'+
 '<details><summary>Before the world gear pass</summary><div class="old">'+esc(x.o||'No separate pre-pass description was recorded for this item.')+'</div></details>'+
 '<h3>Where to look</h3>'+routes(x)+(related.length?'<h3>Upgrade path</h3><div class="gear-upgrades">'+related.join(' ')+'</div>':'')+'</article>';
}
function show(ids){
 if(!ids.length||!ids.every(i=>find.has(i)))return;
 openIds=ids.slice();const two=ids.length===2;
 $('dialog').classList.toggle('wide',two);$('heading').textContent=two?'Compare equipment':'Equipment details';
 $('content').className=two?'compare':'';$('content').innerHTML=ids.map(i=>sheet(find.get(i))).join('');
 if(!$('dialog').open)$('dialog').showModal();$('dialog').scrollTop=0;syncUrl();
}
function tray(){
 $('tray').hidden=!pinned.length;$('compare').disabled=pinned.length!==2;
 $('chosen').textContent=pinned.map(i=>find.get(i).n).join('  /  ')+(pinned.length===1?'  ·  Choose one more piece':'');
}
function updatePins(){
 for(const b of document.querySelectorAll('[data-pin]')){
  const on=pinned.includes(+b.dataset.pin);b.setAttribute('aria-pressed',on);b.textContent=on?'✓ Selected':'+ Compare';b.disabled=!on&&pinned.length===2;
 }
 tray();
}
document.addEventListener('click',e=>{
 const b=e.target.closest('button');if(!b)return;
 const d=b.dataset;
 if(d.reset)reset();
 if(d.allJobs){$('job').value='';filter();$('query').focus()}
 if(d.view)show([+d.view]);
 if(d.pin){const i=+d.pin;if(pinned.includes(i))pinned=pinned.filter(n=>n!==i);else if(pinned.length<2)pinned.push(i);updatePins()}
 if(d.band){[$('lo').value,$('hi').value]=d.band.split('-');filter()}
 if(d.content!==undefined){selectedContent=d.content;filter()}
 if(d.slot!==undefined){$('slot').value=d.slot;filter()}
});
$('close').onclick=()=>$('dialog').close();
$('dialog').onclose=()=>{openIds=[];syncUrl()};
$('dialog').onclick=e=>{if(e.target===$('dialog')){const b=e.target.getBoundingClientRect();if(e.clientX<b.left||e.clientX>b.right||e.clientY<b.top||e.clientY>b.bottom)$('dialog').close()}};
$('clear').onclick=()=>{pinned=[];updatePins()};
$('compare').onclick=()=>show(pinned);
function reset(){
 for(const k of ['job','slot','source','role','tier','query'])$(k).value='';
 for(const k of ['race','rare','ex'])$(k).checked=false;
 selectedContent='';$('lo').value=1;$('hi').value=highest;$('sort').value=defaultSort;filter();
}
$('reset').onclick=reset;
for(const k of ['job','slot','source','tier','role','sort','race','rare','ex'])$(k).onchange=filter;
for(const k of ['query','lo','hi'])$(k).oninput=filter;
for(const k of ['lo','hi'])$(k).onblur=()=>{$(k).value=filters()[k]};
document.addEventListener('keydown',e=>{if(e.key==='/'&&!$('dialog').open&&!e.ctrlKey&&!e.metaKey&&!/INPUT|SELECT|TEXTAREA/.test(e.target.tagName)){e.preventDefault();$('query').focus();$('query').select()}});
function syncUrl(){
 const f=filters(),q=new URLSearchParams();
 if(pack)q.set('pack',pack);
 if(browsingState)q.set('state',state);
 if(f.job||defaultJob)q.set('job',jobs[+f.job-1]?.[0]||'');
 if(f.lo!==1)q.set('lo',f.lo);if(f.hi!==highest)q.set('level',f.hi);
 for(const k of ['slot','source','role','tier','query','rare','race','ex','content'])if(f[k])q.set(k,f[k]);
 if(f.sort!==defaultSort)q.set('sort',f.sort);if(inventory)q.set('view','inventory');if(openIds.length===1)q.set('id',openIds[0]);
 // Some browsers restrict URL replacement for local files. Filtering works independently.
 try{history.replaceState(null,'',location.pathname+(q.size?'?'+q:''))}catch{}
}
const args=new URLSearchParams(location.search);
const j=jobs.findIndex(([c])=>c===(args.get('job')??defaultJob).toUpperCase());
if(j>=0)$('job').value=j+1;
$('lo').value=world?1:clamp(args.get('lo'),1);$('hi').value=world?highest:clamp(args.get('level'),highest);
$('sort').value=defaultSort;
if(world){
 const content=args.get('content');
 if(contentNames.has(content))selectedContent=content;
 if(['Main','Main / sub'].includes(args.get('slot')))args.set('slot','Weapons');
}
for(const k of ['slot','source','tier','role','sort','query'])if(args.has(k)){const prev=$(k).value;$(k).value=args.get(k);if(!$(k).value)$(k).value=prev}
for(const k of ['race','rare','ex'])$(k).checked=args.get(k)==='true';
$('extra').open=['race','rare','ex','role','tier'].some(k=>args.has(k));
filter();if(args.get('view')==='inventory')mode(true);
if(find.has(+args.get('id')))show([+args.get('id')]);

