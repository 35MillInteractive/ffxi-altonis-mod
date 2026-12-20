'use strict';
(() => {
const $=id=>document.getElementById(id), {rows,jobs,icons}=window.book
const statBook=window.altonisItemStats
if(window.altonisVanillaEquipment&&document.getElementById('balance-guide')){
 const box=document.getElementById('balance-guide');
 box.innerHTML='<summary>How pack equipment works at level 75</summary><p>Vanilla stats are active. World Pack equipment still equips at level 75 and follows its normal unlock and acquisition rules.</p>';
}
for(const r of rows){
 const opening=window.opening432?.[r.id],finale=window.finale433?.[r.id],reisenjima=window.reisenjima441?.[r.id]
 const reforge=statBook[r.id]?.route
 if(reforge)Object.assign(r,{pack:reforge.pack,lv:75,free:false,how:'Earned',family:reforge.family,
  tier:'Reforged +'+reforge.rank,route432:reforge.trade,source432:reforge.family+' reforge exchange'})
 else if(opening||finale||reisenjima)Object.assign(r,opening||finale||reisenjima,{pack:opening?3:finale?4:5,lv:75,free:false,how:'Earned'})
 else if(r.pack===1||r.pack===2)r.free=false
 else if(r.pack!==0&&r.pack!==1&&r.pack!==2)r.how='Hold'
}
const titles=['Base','Wings Opening','Wings Finale','Adoulin Opening','Adoulin Finale','Reisenjima','Armor paths','All packs','Weapon paths']
const intro=['','Find your first upgrades beyond classic level 75. Compare the original item with its Altonis version.','702 earned pieces at 75. Search by name, upgrade ID, material or source.','Coalitions, Reives and the first reforges.','Delve, Skirmish and stronger reforged gear.','Earn level-75 upgrades through island trials and hunts, then take on the Aeonic Vigil after Moogli records the finish.','Follow Artifact, Relic and Empyrean armor from the original sets through later reforges. Choose a job and slot to see every step together.']
const prompts=['','Reach level 75, finish Dawn and The Empress Crowned, and obtain Rhapsody in Crimson on one character.','After The Battle of Xarcabard.','After A Token of Troth.','After Glimmer of Portent.','Finish Undying Light and make an earned first arrival in Reisenjima on one character.','Each upgrade follows the requirements for its pack.']
function select(n){
 if(n===8){
  $('kicker').textContent='BASE THROUGH REISENJIMA';
  $('title').textContent=titles[n];
  $('intro').textContent='Follow weapon upgrades by family, or choose a World State for all weapon, shield, grip, ranged and ammo unlocks in that state.';
  return;
 }
 $('dragon').hidden=n!==2
 $('relic').hidden=n>=2
 if($('opening-guide'))$('opening-guide').hidden=n!==3
 if($('finale-guide'))$('finale-guide').hidden=n!==4
 $('kicker').textContent=n===7?'BASE THROUGH REISENJIMA':n===6?'ALL 22 JOBS':('PACK '+['','I','II','III','IV','V'][n]+'   /   LEVEL 75')
 $('title').textContent=titles[n];$('intro').textContent=intro[n]||'Compare Era Gear and World Pack rewards by item, job, or weapon type.';$('when').textContent=prompts[n]||'Open a pack for its story and milestone requirements.'
 $('availability').textContent=n===7?'ALL WORLD STATES':n===6?'JOB ARMOR':'NATIVE STATS AT LEVEL 75'
 $('story').textContent=n===3?'With Wings Finale active, finish A Token of Troth. Close Forever, verify the milestone in Guardian and choose Advance world. Restart Forever. In Adoulin, visit Brenton in Western Adoulin. Use !pioneer to survey and !adoulin to start combat assignments. Claim equipment from Moogli in Port Altonis.':n===2?'Verify the second milestone in World with Forever closed. Advance from Wings Opening and restart. For a Moogli order, use the item command on its card. Trade within three minutes. Leave a free slot. Use !wings cancel before an ordinary Relic trade.':n===1?'Close Forever and choose Verify milestone in World. Once verified, choose Advance world when your party is ready. Restart Forever. Earlier equipment stays available and you still earn each piece.':n===6?'Follow each armor set in upgrade order. Classic Artifact goes from +1 into its reforged set. Relic +2 opens in Wings Opening and Empyrean armor begins in Wings Finale.':''
 if(n===5)$('story').textContent='With Adoulin Finale active, finish Undying Light and speak to Moogli in Port Altonis. The expedition route below takes you through the missing Rhapsodies stretch and the first true island arrival. Verify the milestone in Guardian before you advance.'
 if(n===4)$('story').textContent='With Adoulin Opening active, finish Glimmer of Portent and reach Into the Fire on the same qualifying character. Verify the milestone in Guardian with Forever closed, advance the world and restart. Meet Brenton for advanced assignments and Moogli for rewards.'
 $('note').textContent=n===5?'Claim equipment with !reisenjima claim ITEMID at Ingress #1. Each card lists the source, prerequisites and cost.':n===4?'Use !finale with an item ID near Moogli. The ring choice and exchange use Ploh Trishbahk.':n===3?'Frontier Defense opens after three Pioneer reports. The hunt and skirmish open after six. Use !adoulin reive, !adoulin hunt or !adoulin skirmish near Brenton and confirm the dispatch. Find exact fees and predecessor IDs on each card.':n===2?'Use One Byne Bills, Ordelle Bronzepieces or Tukuku Whiteshells. All 702 pieces require earned Squad access. Trade costs apply only to the alternative Moogli route.':n===1?'At level 75 with 300 weapon skill and Limit Breaker, visit the Nomad Moogle in Ru\'Lude Gardens for Martial Mastery. Completing it costs 15 merits. Buy weapon skill ranks separately in your Mog House. Wings Opening includes 110 Relic +2 exchanges, five pieces for every job. Follow the links on those items to see their Base pieces and later reforges.':'See each card for requirements and acquisition details.'
}
const params=new URLSearchParams(location.search);
const page=params.get('pack')==='all'?7:Number(document.body.dataset.pack);
const pathPage=page===6||page===8;
const state=pathPage&&/^[0-5]$/.test(params.get('state'))?Number(params.get('state')):null;
const browsingState=state!==null;
const published=true;
const root=published?'../':'../../';
const era=window.altonisEraGear;
const reference=window.altonisGearReference.vanilla;
const weaponNames=['','Hand-to-hand','Dagger','Sword','Great sword','Axe','Great axe','Scythe','Polearm','Katana','Great katana','Club','Staff'];
const rangedSkills={25:'Bow',26:'Gun or crossbow',27:'Throwing',41:'String instrument',42:'Wind instrument',45:'Handbell'};
const emptySources=()=>({shop:[],drop:[],craft:[],other:[],ah:false});
const info=new Map(rows.map(r=>[r.id,r]));
const eraItems=new Map(era.items.map(x=>[x.i,x]));
const reforges=['Artifact reforge','Relic reforge','Empyrean reforge',
 'Artifact reforge exchange','Relic reforge exchange','Empyrean reforge exchange'];
const activities={
 1:[['abyssea','Abyssea hunts'],['cruor','Cruor exchange'],['relic','Relic +2 exchange'],['crafting','Crafting']],
 2:[['abyssea','Abyssea hunts'],['dynamis','Dynamis hunts'],
  ['empyrean','Empyrean paths',['Empyrean starts','Empyrean upgrades']],['legendary','Legendary paths'],
  ['shinryu','Shinryu',['Twilight']],['geo-run','GEO and RUN'],['epilogue','Wings epilogue']],
 3:[['coalition','Coalition assignments',['Coalition']],['wildskeeper','Wildskeeper hunts'],['skirmish','Skirmish'],
  ['sparks','Sparks'],['capes','Job capes'],['reforges','Armor reforges',reforges]],
 4:[['coalition','Coalition upgrades'],['delve','Delve',['Delve','Delve accessories']],['skirmish','Skirmish upgrades'],
  ['alluvion','Alluvion Skirmish'],['vagary','Vagary'],['oboro','Oboro job equipment'],
  ['rings','Ending rings'],['reforges','Armor reforges',reforges]],
 5:[['grove','Grove Hunt'],['summit','Summit Hunt'],['aeonic','Aeonic Vigil'],['reforges','Armor reforges',reforges]],
 6:[['artifact','Artifact'],['relic','Relic'],['empyrean','Empyrean']],
 7:[['base','Base Game'],['wings-opening',titles[1]],['wings-finale',titles[2]],
  ['adoulin-opening',titles[3]],['adoulin-finale',titles[4]],['reisenjima',titles[5]]],
 8:[['relic','Relic'],['mythic','Mythic'],['empyrean','Empyrean'],['ergon','Ergon'],['aeonic','Aeonic'],['skirmish','Skirmish'],['coalition','Coalition']]
};
const contentChoices=activities[state??page]||[];

function group(slot){
 if(slot==='Main'||slot==='Main / sub')return 'Weapons';
 if(slot==='Sub')return 'Off hand';
 if(slot==='Ranged'||slot==='Ammo')return 'Ranged';
 if(['Head','Body','Hands','Legs','Feet'].includes(slot))return 'Armor';
 return 'Accessories';
}

function trade(r){
 return r.route432||r.route42||(r.trade?'Trade Moogli '+r.trade[0]+' and 50 coins, or '+r.trade[1]+' and 30 coins.':'');
}

function rewardGroup(r){
 if(r.pack===1){
  if(r.trade)return 'Relic +2 exchange';
  if(r.hints.some(h=>h.startsWith('Drop list · Abyssea')))return 'Abyssea hunts';
  if(r.hints.some(h=>h.startsWith('Cruor Prospector')))return 'Cruor exchange';
  if(r.hints.some(h=>h.startsWith('Recipe ')))return 'Crafting';
 }
 return r.source432||r.why||(r.family?r.family+' '+r.tier:'World Pack');
}

function contentKey(r,reward){
 if(page===7)return r.how==='Hold'?'':contentChoices[r.pack][0];
 return contentChoices.find(([,label,groups=[label]])=>groups.includes(reward))?.[0]||'';
}

function packItem(r){
 const stock=reference[r.id], held=r.how==='Hold', prior=eraItems.get(r.id);
 const d=statBook[r.id];
 const lines=d?[d.attack,d.stats.join(' · '),...Object.entries(d.pets).map(([pet,stats])=>pet+': '+stats.join(' · ')),...(d.effects||[])]:[];
 const stockStats=stock&&[stock[4]||stock[5]?'DMG:'+stock[4]+' Delay:'+stock[5]:'',stock[6].join(' · ')].filter(Boolean).join('\n');
 const a=prior?.a||emptySources(), hints=r.hints||[];
 const where=[...new Set([...a.other,...hints.filter(h=>!h.startsWith('Drop list ·'))])];
 const drops=[...new Set([...a.drop,...hints.filter(h=>h.startsWith('Drop list ·')).map(h=>h.slice('Drop list ·'.length).trim())])];
 const oldLevel=r.old||stock?.[0];
 const earlier=prior?.o||d?.original||r.desc;
 const older=oldLevel?['Original equip requirement Lv. '+oldLevel+(stock?.[1]?' · Item Lv. '+stock[1]:'')+'.',
  earlier||'No separate earlier stat snapshot is recorded. See Vanilla for the stock server values.'].join('\n'):earlier;
 let note=held?'Stock reference only. This item has no assigned Altonis upgrade or World Pack reward.':d?.note;
 if(d?.engraving)note=[note,'Optional engraving · '+d.engraving].filter(Boolean).join(' ');
 return {i:r.id,n:r.name,j:held&&stock?stock[2]:r.jobs,l:held?oldLevel:r.pack===0?r.lv:75,il:held?stock?.[1]:d?.il,
  r:r.race==='All races'?'':r.race,g:group(r.slot),slot:r.slot,s:prior?.s||weaponNames[stock?.[3]]||rangedSkills[stock?.[3]]||r.slot,
  t:(held?stockStats:lines.filter(Boolean).join('\n')||r.final)||stockStats||'No stats recorded.',
  o:older,originalLevel:oldLevel,p:rewardGroup(r),
  q:0,b:d?.bonuses?.join(' · '),rare:r.rare,ex:r.ex,packName:held?'Unadapted':titles[r.pack],
  a:{...a,other:where,drop:drops},route:held?'':trade(r),hold:held,free:r.free,restored:d?.restored,note};
}
const baseItem=item=>({...item,packName:'Base',content:'base',originalLevel:reference[item.i]?.[0]});
const baseItems=era.items.map(baseItem);
const available=rows.filter(r=>r.pack>0&&r.how!=='Hold');
const availableById=new Map(available.map(r=>[r.id,r]));
const held=rows.filter(r=>r.how==='Hold'&&!eraItems.has(r.id)&&['Main','Main / sub','Ranged'].includes(r.slot)&&reference[r.id]?.[3]);
const paths=window.altonisGearReference.weaponPaths;
const armorPaths=window.altonisGearReference.armorPaths;
const stockPathIds=new Set(paths.flatMap(path=>path.stock));
const stockRange=new Set(window.altonisGearReference.stockRange);
const oldUnadapted=new Set(held.map(row=>row.id));
function armorItems(){
 return armorPaths.flatMap(path=>{
  const first=path.stages[0][0];
  const pathName=info.get(first).name+(path.race==='All races'?'':' · '+path.race);
  return path.stages.map(([id,label],index)=>{
   const record=availableById.get(id);
   const item=record?packItem(record):baseItem(eraItems.get(id));
   return {...item,content:path.kind,pathName,pathIndex:index,pathLabel:label};
  });
 });
}
function pathItems(){
 return paths.flatMap(path=>{
  const entries=path.stages.map((id,index)=>[id,index,false,'Stage '+(index+1)]);
  if(path.alternate)entries.push([path.alternate,0.5,false,'Nyzul Vigil alternative']);
  path.stock.forEach((id,index)=>entries.push([id,path.stages.length+index,true,'Stock variant']));
  return entries.map(([id,index,stock,label])=>{
   const record=availableById.get(id);
   const base=eraItems.get(id);
   const item=stock?packItem({...info.get(id),how:'Hold'}):record?packItem(record):baseItem(base);
   if(id===path.alternate)item.a={...item.a,other:[...item.a.other,
    'Nyzul Isle Investigation · Earn this job’s Vigil weapon. After three Shinryu wins, Moogli accepts it in place of the finished Mythic for the first Wings Finale exchange.']};
   return {...item,content:path.kind,pathName:path.name,pathIndex:index,pathLabel:label};
  });
 });
}
const stockRows=new Map(held.map(row=>[row.id,row]));
if(page===7)for(const id of stockRange){
 const extra={id,name:window.altonisGearReference.stockExtras[id],slot:'Ammo',hints:[]};
 stockRows.set(id,{...(info.get(id)||extra),how:'Hold'});
}
const catalogRows=page===7?[...available,...stockRows.values()]:available.filter(r=>r.pack===(state??page));
const catalogBase=page===7||state===0?baseItems:[];
const rewardItems=[...catalogBase,...catalogRows.map(row=>{
 const item=packItem(row);
 return {...item,content:contentKey(row,item.p),stockRange:stockRange.has(row.id),unadapted:oldUnadapted.has(row.id)};
})];
const catalog=browsingState?rewardItems.filter(item=>page===6?
 ['Armor','Accessories'].includes(item.g):['Weapons','Off hand','Ranged'].includes(item.g)):
 page===6?armorItems():page===8?pathItems():rewardItems;
const catalogById=new Map(catalog.map(item=>[item.i,item]));
const allPage=()=> 'index.html?pack=all';
function itemLink(id){
 const world=info.get(id);
 if(stockPathIds.has(id))return '8.html?tier=unadapted&id='+id;
 return world?.how==='Hold'?allPage()+'&tier=unadapted&id='+id:
  world?.pack>0?(world.pack===1?'index.html':world.pack+'.html')+'?id='+id:root+'GEAR-75.html?id='+id;
}
function addRelation(from,to,label){
 const item=catalogById.get(from), name=info.get(to)?.name||eraItems.get(to)?.n;
 if(!item||!name)return;
 item.related??=[];
 if(!item.related.some(entry=>entry[0]===to))item.related.push([to,label+' · '+name+' #'+to,itemLink(to)]);
}
const pathIds=new Set();
for(const path of armorPaths){
 const family=activities[6].find(([key])=>key===path.kind)[1];
 const job=jobs[Math.log2(path.jobs)];
 for(const [index,[id,,predecessors]] of path.stages.entries()){
  pathIds.add(id);
  const item=catalogById.get(id);
  if(item&&(page!==6||browsingState)){
   const query=new URLSearchParams({job,slot:path.slot,content:path.kind,id});
   item.pathLink=['6.html?'+query,'Browse '+family+' armor path'];
  }
  if(!predecessors.length&&index>0){
   const before=path.stages[index-1][0];
   addRelation(id,before,'Earlier stage');
   addRelation(before,id,'Later stage');
  }
  for(const [before,alternative] of predecessors){
   addRelation(id,before,alternative?'Alternative trade':'Previous stage');
   addRelation(before,id,alternative?'Direct exchange':'Next stage');
  }
 }
}
for(const path of paths){
 const {stages,alternate,stock}=path;
 const last=stages.at(-1);
 for(const [index,id] of stages.entries()){
  pathIds.add(id);
  const item=catalogById.get(id);
  if(item&&(page!==8||browsingState))item.pathLink=['8.html?query='+encodeURIComponent(path.name),'Browse '+path.name+' weapon path'];
  if(index>0)addRelation(id,stages[index-1],'Previous stage');
  if(index+1<stages.length)addRelation(id,stages[index+1],'Next stage');
 }
 if(alternate){
  addRelation(stages[1],alternate,'Nyzul Vigil alternative');
  addRelation(alternate,stages[1],'Wings Finale exchange');
 }
 for(const id of stock){
  addRelation(last,id,'Later stock version');
  addRelation(id,last,'Last Altonis stage');
 }
}
for(const r of available){
 if(pathIds.has(r.id))continue;
 const source=trade(r);
 if(!/trade|previous|predecessor/i.test(source))continue;
 const predecessor=/#(\d{4,})/.exec(source);
 if(!predecessor)continue;
 const id=+predecessor[1];
 if(id===r.id)continue;
 addRelation(r.id,id,'Previous stage');
 addRelation(id,r.id,'Next stage');
}
const railLinks=[[0,'Era Gear',root+'GEAR-75.html'],...titles.slice(1,7).map((title,index)=>[index+1,title,index===0?'index.html':(index+1)+'.html']),
 [8,titles[8],'8.html'],[7,'All packs',allPage()]];
for(const [target,title,href] of railLinks){
 const link=document.createElement('a');
 link.href=href;
 link.textContent=title;
 if(target===page)link.setAttribute('aria-current','page');
 $('rail').append(link);
}
const stockLink=page>=7&&!browsingState?document.createElement('a'):null;
const rangeLinks=page===7?[document.createElement('a'),document.createElement('a')]:[];
const states=pathPage?[null,0,1,2,3,4,5]:[];
const stateNav=$('path-states');
if(pathPage){
 stateNav.hidden=false;
 const label=document.createElement('span');
 label.textContent='Gear by World State';
 stateNav.append(label);
 for(const worldState of states){
  const link=document.createElement('a');
  link.textContent=worldState===null?'Named paths':titles[worldState];
  if(worldState===state)link.setAttribute('aria-current','page');
  stateNav.append(link);
 }
}
function updateLinks(filters){
 const selection=new URLSearchParams();
 if(filters.job)selection.set('job',era.jobs[+filters.job-1][0]);
 if(filters.query)selection.set('query',filters.query);
 for(const [index,[target,,href]] of railLinks.entries()){
  const args=new URLSearchParams(selection);
  if(target===7)args.set('pack','all');
  if(target===page&&browsingState)args.set('state',state);
  if(target===page&&['unadapted','assigned-range','stock-range'].includes(filters.tier))args.set('tier',filters.tier);
  $('rail').children[index].href=href.split('?')[0]+(args.size?'?'+args:'');
 }
 for(const [index,worldState] of states.entries()){
  const args=new URLSearchParams(selection);
  if(page===6&&!filters.job)args.set('job','');
  if(worldState!==null)args.set('state',worldState);
  if(filters.slot)args.set('slot',filters.slot);
  stateNav.children[index+1].href=page+'.html'+(args.size?'?'+args:'');
 }
 if(stockLink){
  const unadapted=filters.tier==='unadapted';
  if(page===7)selection.set('pack','all');
  if(page===8&&filters.content)selection.set('content',filters.content);
  if(!unadapted)selection.set('tier','unadapted');
  stockLink.href=(page===8?'8.html':'index.html')+'?'+selection;
  stockLink.textContent=unadapted?'Browse available gear':page===8?'Browse stock variants':'Browse unadapted weapons';
 }
 for(const [index,link] of rangeLinks.entries()){
  const tier=index===0?'assigned-range':'stock-range';
  const args=new URLSearchParams(selection);
  args.set('pack','all');
  args.delete('tier');
  if(filters.tier!==tier){
   args.set('tier',tier);
   args.set('sort','original');
  }
  if(filters.slot)args.set('slot',filters.slot);
  link.href='index.html?'+args;
  link.textContent=filters.tier===tier?'Show all assigned gear':index===0?'Altonis gear · Original Lv. 75–98':'Stock gear · Original Lv. 75–98';
 }
}
window.altonisEquipment={jobs:era.jobs,items:catalog,world:true,root,pack:page===6?'armor':page===7?'all':page===8?'weapons':'',defaultJob:page===6?'WAR':'',updateLinks,
 state,stateLabel:browsingState?titles[state]:'',contentChoices,
 contentLabel:browsingState?'Content':page===7?'World state':page===8?'Weapon family':page===6?'Armor set':'Content',
 icon:id=>{if(window.itemIcon)return window.itemIcon(id);const row=info.get(id),icon=row&&icons[row.icon];return icon?'data:image/png;base64,'+icon:''}};
select(page);
if(browsingState)$('note').textContent='Gear first available in '+titles[state]+'. Earlier equipment carries forward.';
if(stockLink){
 $('note').className='gear-links';
 $('note').replaceChildren(stockLink,...rangeLinks);
}
})();
