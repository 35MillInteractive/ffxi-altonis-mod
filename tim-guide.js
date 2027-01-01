/* Time Mage field guide. All data and images are local. */
'use strict';
(() => {
const data=window.TIM, $=id=>document.getElementById(id);
const tabs=$('tabs'), panel=$('panel');
const sections={overview:'Overview',quests:'Quests',gear:'Gear',upgrades:'Upgrades',skills:'Skills',spells:'Spells',abilities:'Job abilities',traits:'Traits',weaponskills:'Weapon skills',art:'Gallery'};
const picked=new Set(), filters=new Map(), fmt=n=>n.toLocaleString('en-US');
const escape=s=>String(s).replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const icon=r=>'<img width="44" height="44" alt="" src="'+data.art[r.icon]+'">';
const h=(title,note='')=>'<div class="head"><div><h2>'+title+'</h2>'+(note?'<p>'+note+'</p>':'')+'</div></div>';
const figure=(file,caption)=>'<figure><button type="button" data-plate="'+file+'" aria-label="Enlarge '+escape(caption)+'"><img loading="lazy" src="tim-'+file+'.png" alt="'+escape(caption)+'"></button><figcaption>'+caption+'<span aria-hidden="true">⤢</span></figcaption></figure>';
const step=(num,title,note)=>'<div class="chapter"><div class="num">'+num+'</div><div><h3>'+title+'</h3><p>'+note+'</p></div></div>';
const feature=(tag,title,body,link,cta)=>'<article class="card"><div class="cap">'+tag+'</div><h3>'+title+'</h3><p>'+body+'</p><a href="#'+link+'">'+cta+' →</a></article>';
const caption={clockwarden:'Clockwarden’s attire · Artifact armor',hourkeeper:'Hourkeeper’s attire · Relic armor',meridian:'Above the harbor · Marksmanship concept',flux:'Time Flux · The thirty-second window',af:'Clockwarden · Eight model previews',relic:'Hourkeeper · Eight model previews'};
const picture=key=>figure(key,caption[key]);
function overview(){
 return h('Your first hour as a Time Mage','Your starting kit gives you a dagger and ammunition. Buy a scroll before you head out. Regain builds TP, while Regen restores HP.')+
 '<div class="trio">'+
 feature('01   /   Selbina','The Stopped Clock','Bring a Boarding Permit and 200 gil for two tickets. The quest has no job level requirement.','quests','Follow the crossing')+
 feature('02   /   First spells','Learn the rhythm','Start with Regen and Demi I. Learn Slow at 4, Bind at 6 and Regain I at 12.','spells','See prices and sources')+
 feature('03   /   The plaza','Start with the Dirk','Time Mage keeps full base MP through level 10. From level 11 you gradually gain up to 100 extra MP. At level 75 you get 75% of your racial and main job MP, half the usual support job contribution, and the full 100 MP bonus. Gear and merits keep their full value. Use Energy Drain and Rewind to recover MP. The Secondhand Dirk grants Dual Wield in your main hand. Clockmaker Mog gives you work orders for better daggers and guns.','upgrades','See the work orders')+
 '</div><div class="split gap">'+picture('meridian')+'<div class="card"><div class="cap">Playing the job</div>'+
 step('I','Set a checkpoint','At level 30, use Rewind before a dangerous move. Use it on the same ally within a minute to recover their saved state, even after a knockout.')+
 step('II','Build Time Magic','Cast your native spells to train their usual school and Time Magic together. Higher skill improves magic accuracy and Regain. <a href="#skills">Check skill caps →</a>')+
 step('III','Choose your moment','Time Flux protects nearby allies. At 75, Accelerate gives you an offensive alternative. They share a two-hour cooldown. <a href="#abilities">See job abilities →</a>')+'</div></div>'+
 '<h2 class="space">The two sets</h2><div class="duo">'+picture('clockwarden')+picture('hourkeeper')+'</div>';
}
function quests(){
 return h('The Stopped Clock','The outbound ferry unlocks the job. The plaza duel unlocks the full shop. You can complete them on different trips.')+
 '<div class="split"><section class="card">'+
 step('1','Get your Boarding Permit','Complete <b>The Road to Aht Urhgan</b> or <b>Inescapable Binds</b>. The Time Mage quest itself has no level gate.')+
 step('2','Board the Celcius in Selbina','Pay 100 gil for the dock gate ticket. On the pier, show Marisol your permit and buy the <b>Altonis Ferry Ticket</b> for another 100 gil. Take the gold ship to Port Altonis.')+
 step('3','Speak to Nomadi','After the Celcius leaves Selbina for Port Altonis, talk to <b>Nomadi aboard the ship</b> to reveal three <b>???</b>. Facing the bow, check the right rear rail, the left front rail and the cabin by the boarding hatch. Talk to Nomadi again <b>before docking</b>. Pirates do not prevent this. If you miss a step, your progress carries over to the next sailing from Selbina.')+
 step('4','Meet the Ferryman','At landfall, the Ferryman unlocks <b>Time Mage</b> and gives you a Secondhand Dirk, an Apprentice Carbine and 99 Aether Rounds. If the greeting did not fire, speak to him. If your bag was full, make room and return for your gear.')+
 step('5','Change jobs','In Port Altonis, talk to <b>Nomadi</b> and choose <b>Job Change → Time Mage</b>. Choose a support job if prompted. On older menus, select <b>Next page</b> until you reach the last page. You do not need the Elder Moogle duel. You can also change jobs aboard outside combat and raids.')+
 '</section><aside>'+picture('flux')+'<div class="card gap"><div class="cap">Unlock fanfare</div><h3>Twelve bells, right on time</h3><audio controls preload="none" src="tim-unlock.wav"></audio><p>The fanfare plays once with the Ferryman’s welcome. In game, use <b>/altonisfx on</b> to enable celebration sounds or <b>/altonisfx mute</b> to silence them.</p></div></aside></div>'+
 '<h2 class="space">Where to buy scrolls and gear</h2><div class="duo">'+
 feature('Lv. 1–50','Moogle Cadets','Check the gates in Windurst Woods, Bastok Markets and Southern San d’Oria, the Upper Jeuno entrance in Ru’Lude Gardens or the Mog House exit in Aht Urhgan Whitegate. No plaza win needed.','spells','Browse all 31 scrolls')+
 feature('Port Altonis   /   Lv. 30 trial','Time Mage Mog','Complete <b>Light on the Breakwater</b> and visit the Harbormaster in the Harbor Office. Take your permit and a level 30 or higher main job to the plaza. Clear any existing level restriction. The trial caps participants at 30 for up to ten minutes. Defeat the Lost Timekeeper to open all 56 shop listings.','gear','See the equipment')+
 '</div><section class="card gap"><h3>Watch the snapshot</h3><p>When the Lost Timekeeper announces a snapshot, count twenty seconds. Once that time passes, it can Rewind at half HP or below. Keep a burst of damage ready. The duel unlocks the shop even if you won on a different job.</p><a href="MOOGLI-75.html#alt-quest">Read the harbor quest guide →</a></section>';
}
function upgrades(){
 const order=r=>'<article class="card"><div class="cap">Lv. '+r.level+'</div><div class="row">'+icon(r)+'<h3>'+r.name+'</h3></div><p><strong>'+r.source+'</strong></p><p>'+r.meta+' · '+r.stats.join(' · ')+'</p><p>'+r.text+'</p></article>';
 const rows=(group,test)=>'<div class="duo">'+data.gear.filter(r=>r.group===group&&test(r)).map(order).join('')+'</div>';
 const early=r=>r.id<22323, eternal=r=>r.id>22322&&!r.name.endsWith('+1'), best=r=>r.name.endsWith('+1');
 return h('Your weapons are earned','Clockmaker Mog in Port Altonis gives you one work order at a time. Finish the task as a Time Mage, then trade the exact items. Your progress is saved.')+
 '<div class="trio">'+
 feature('The ledger','Nothing is lost for good','The Mog writes down every weapon you earn. He replaces lost weapons free unless you already earned the upgrade that consumed them. You always need one free bag slot.','gear','Compare weapons')+
 feature('Fair fights','What counts','Enemies must be strong enough to give experience. Echoes and support spells count during a battle. Notorious monsters count when your group defeats them in the same area as you.','quests','Find the ferry')+
 feature('Older characters','Already have some?','Weapons you own are in the ledger from your first login, and so are the ones before them.','weaponskills','Read about Time Vortex')+
 '</div><h2 class="space">Daggers</h2>'+rows('Daggers',early)+
 '<h2 class="space">Guns</h2>'+rows('Marksmanship',early)+
 '<h2 class="space">Level 75 versions</h2>'+rows('Daggers',eternal)+'<div class="gap"></div>'+rows('Marksmanship',eternal)+
 '<section class="card gap"><h3>Watch the mark</h3><p>Each crown fight gives you three seconds to react. When The Thirteenth Hour uses Stolen Moment, stop hitting it. The marked ally takes your damage for eight seconds unless they get more than 20 yalms away. Delay Rewind and stun Time Vortex. Silence blocks the extra spell hits.</p><p>Against Time Mage Mog, interrupt Long Stop with Delay or Stun. Erase Bind quickly. Final Hour favors bound targets. Dispel Regen and keep Slow up.</p></section>'+
 '<h2 class="space">The +1 weapons</h2>'+rows('Daggers',best)+'<div class="gap"></div>'+rows('Marksmanship',best)+
 '<h2 class="space">Points and armor</h2><div class="duo">'+
 feature('Bounty and Moogle Points','Where they come from','Your Quartermaster in the starboard cabin keeps your bounty tally at sea: 2 points for a raider, 10 for a notorious monster. Each crown costs 200 bounty. Eternals cost 30 Moogle Points, their +1 costs 60 and each crown +1 costs 100. You earn Moogle Points in rematches with Moogles you have beaten.','quests','Find the ferry')+
 feature('Lv. 52–60 / 71–75','Clockwarden and Hourkeeper','Speak with the Ferryman in Port Altonis at level 50 for The Clockwarden. Lost earned Artifact pieces are replaced free. Hourkeeper pieces drop in Dynamis. See Gear for locations.','art','View the armor')+'</div>';
}
function skills(){
 let rows=data.skills.slice().sort((a,b)=>a.group.localeCompare(b.group)||a.name.localeCompare(b.name));
 return h('Skill caps','Level 75 caps by World State. Casting a shared spell can raise its original school and Time Magic together.')+
 '<div class="tablebox" tabindex="0"><table class="caps"><thead><tr><th>Skill</th><th>Rank</th><th>Base</th><th>Wings opening</th><th>Wings finale</th><th>Adoulin onward</th></tr></thead><tbody>'+
 rows.map(r=>{let parts=r.meta.split(' · ');return '<tr><th scope="row">'+r.name+'</th><td>'+parts[0].replace('Rank ','')+'</td>'+parts.slice(2).map(v=>'<td>'+v.split(' ').pop()+'</td>').join('')+'</tr>'}).join('')+
 '</tbody></table></div><div class="grid">'+rows.map(r=>'<article class="card"><div class="cap">'+r.group+' / '+r.meta.split(' · ')[0]+'</div><h3>'+r.name+'</h3><p>'+r.text+'</p></article>').join('')+'</div>';
}
function gallery(){return h('The Time Mage collection','Select an illustration to enlarge it. The eight-race sheets are model previews. In-game lighting and equipment combinations can change the result.')+'<div class="duo">'+['flux','meridian','clockwarden','hourkeeper','af','relic'].map(picture).join('')+'</div>';}
const intros={
 gear:'Filter by slot or collection. Compare up to three pieces, including gear from a different level or collection. Prices are in gil.',
 spells:'Choose a school or search by effect. Expand any scroll for its vendor. Moogle Cadets stock scrolls through level 50. Win the plaza trial for the full selection.',
 abilities:'Time Flux shares a two-hour cooldown with Accelerate. Double and Triple also share a timer. Check the target and range before you commit.',
 traits:'Each rank replaces the lower rank. Dual Wield comes from your main-hand dagger. Subtle Blow comes from gear.',
 weaponskills:'Levels assume capped skill in Base. Higher World State caps can bring some skills within reach sooner. Time Vortex and Final Hour require the gear listed below.'
};
function entry(r,page){
 let tail='', level='Lv. '+r.level, label=escape(r.group)+(r.slot?' · '+escape(r.slot):'');
 if(page==='gear'){
  let selected=picked.has(r.id);
  tail='<div class="buy"><div><b class="price">'+(r.price?fmt(r.price)+' gil':'Trade only')+'</b> · '+escape(r.source)+'</div></div><button type="button" data-compare="'+r.id+'" aria-pressed="'+selected+'" aria-label="Compare '+escape(r.name)+'">'+(selected?'✓ Comparing':'+ Compare')+'</button>';
 }else if(r.scroll){
  let s=r.scroll;
  tail='<details><summary>'+escape(s.name)+' · '+fmt(s.price)+' gil</summary><div class="row">'+icon(s)+'<span>'+escape(s.source)+'</span></div></details>';
 }
 return '<article class="card entry"><div class="row">'+icon(r)+'<div><small>'+level+' &nbsp;·&nbsp; '+label+'</small><h3>'+escape(r.name)+'</h3></div></div><p class="meta">'+escape(r.meta)+'</p>'+
 (r.stats?.length?'<p class="stats">'+r.stats.map(escape).join(' · ')+'</p>':'')+
 (r.text?'<p>'+escape(r.text)+'</p>':'')+tail+'</article>';
}
function compare(){
 let items=Array.from(picked,k=>data.gear.find(r=>r.id===k));
 if(!items.length)return '';
 let rows=[['Level',r=>r.level],['Slot',r=>r.slot],['Base',r=>r.meta],['Bonuses',r=>r.stats.join(' · ')||'—'],['Effect',r=>r.text||'—'],['Price',r=>r.price?fmt(r.price)+' gil':'Trade only']];
 return '<div class="line"><h3>Comparing '+items.length+' of 3</h3><button data-clear>Clear comparison</button></div>'+
 '<div class="tablebox gap" tabindex="0"><table class="compare"><thead><tr><th>Equipment</th>'+items.map(r=>'<th scope="col">'+icon(r)+escape(r.name)+' <button data-remove="'+r.id+'" aria-label="Remove '+escape(r.name)+'">×</button></th>').join('')+
 '</tr></thead><tbody>'+rows.map(([name,f])=>'<tr><th scope="row">'+name+'</th>'+items.map(r=>'<td>'+escape(f(r))+'</td>').join('')+'</tr>').join('')+'</tbody></table></div>';
}
function list(page){
 let source=data[page], gear=page==='gear', key=gear?'slot':'group', choices=[...new Set(source.map(r=>r[key]))];
 const opts=(values,all)=>'<option value="">'+all+'</option>'+values.map(v=>'<option>'+escape(v)+'</option>').join('');
 panel.innerHTML=h(sections[page],intros[page])+
 '<form class="controls" id="filters" role="search"><input id="term" type="search" placeholder="Search '+sections[page].toLowerCase()+'…" aria-label="Search this chapter">'+
 (choices.length>1?'<select aria-label="Filter by '+key+'" id="group">'+opts(choices,gear?'All slots':'All groups')+'</select>':'')+
 (gear?'<select aria-label="Collection" id="collection">'+opts([...new Set(source.map(r=>r.group))],'All collections')+'</select>':'')+
 '<label>Up to Lv. <input type="number" min="1" max="75" value="75" id="lvl"></label><select aria-label="Sort by" id="sort"><option value="level">Lowest level</option><option value="highest">Highest level</option><option value="name">Name</option>'+(gear?'<option value="price">Lowest price</option>':'')+'</select><button type="reset">Reset</button><span class="count" id="count" aria-live="polite"></span></form>'+
 '<div id="comparison"></div><div id="entries" class="grid"></div>';
 const form=$('filters');
 for(const [k,v] of Object.entries(filters.get(page)||{}))$(k).value=v;
 function render(){
  let settings={};
  for(const node of form.elements)if(node.id)settings[node.id]=node.value;
  filters.set(page,settings);
  const terms=settings.term.trim().replace(/[\u2018\u2019]/g,"'").toLowerCase().split(/\s+/);
  const visible=source.filter(r=>r.level<=(Number(settings.lvl)||75)&&(!settings.group||r[key]===settings.group)&&(!settings.collection||r.group===settings.collection)&&terms.every(t=>[r.name,r.slot,r.group,r.meta,r.stats,r.text,r.source,r.scroll?.source,r.scroll?.name].join(' ').replace(/[\u2018\u2019]/g,"'").toLowerCase().includes(t)));
  if(settings.sort==='name')visible.sort((a,b)=>a.name.localeCompare(b.name));
  if(settings.sort==='highest')visible.sort((a,b)=>b.level-a.level);
  if(settings.sort==='price')visible.sort((a,b)=>(a.price||Infinity)-(b.price||Infinity));
  $('count').textContent=visible.length+' of '+source.length;
  $('entries').innerHTML=visible.map(r=>entry(r,page)).join('')||'<p>No matches. Clear the search or reset the filters.</p>';
  if(gear)refreshCompare();
 }
 form.oninput=render;
 form.onsubmit=e=>e.preventDefault();
 form.onreset=()=>setTimeout(render,0);
 render();
}
function refreshCompare(){
 $('comparison').innerHTML=compare();
 for(const el of document.querySelectorAll('[data-compare]')){
  let yes=picked.has(+el.dataset.compare);
  el.setAttribute('aria-pressed',String(yes));
  el.textContent=yes?'✓ Comparing':(picked.size===3?'Comparison full':'+ Compare');
  el.disabled=!yes&&picked.size===3;
 }
}
const viewer=$('viewer'),plate=$('plate');
panel.addEventListener('click',e=>{
 let el=e.target.closest('button');
 if(!el)return;
 if(el.dataset.plate){
  plate.classList.remove('big');$('zoom').textContent='Actual size';
  plate.src=el.querySelector('img').src;
  $('caption').textContent=plate.alt=caption[el.dataset.plate];
  viewer.showModal();return;
 }
 if(el.hasAttribute('data-clear'))picked.clear();
 if(el.dataset.remove)picked.delete(+el.dataset.remove);
 if(el.dataset.compare){
  const id=+el.dataset.compare;
  if(picked.has(id))picked.delete(id);else if(picked.size<3)picked.add(id);
 }
 refreshCompare();
});
$('zoom').onclick=()=>{$('zoom').textContent=plate.classList.toggle('big')?'Fit image':'Actual size';};
viewer.onclick=e=>{if(e.target===viewer)viewer.close()};
const chapters={overview,quests,upgrades,skills,art:gallery};
const keys=Object.keys(sections);
tabs.innerHTML=keys.map(k=>'<button role="tab" aria-controls="panel" data-id="'+k+'" id="tab-'+k+'">'+sections[k]+'</button>').join('');
function select(go){
 const hash=location.hash.substring(1),key=keys.includes(hash)?hash:'overview';
 for(const el of tabs.children){
  const active=el.dataset.id===key;
  el.setAttribute('aria-selected',String(active));el.tabIndex=active?0:-1;
 }
 panel.setAttribute('aria-labelledby','tab-'+key);
 if(chapters[key])panel.innerHTML=chapters[key]();else list(key);
 if(key==='gear')refreshCompare();
 const active=$('tab-'+key);
 if(active.offsetLeft<tabs.scrollLeft||active.offsetLeft+active.offsetWidth>tabs.scrollLeft+tabs.clientWidth)tabs.scrollLeft=active.offsetLeft-tabs.offsetLeft-10;
 if(go){
  if(key==='overview')window.scrollTo(0,0);
  else panel.scrollIntoView({block:'start'});
  active.focus({preventScroll:true});
 }
}
function jump(key){if(location.hash==='#'+key)select(true);else location.hash=key;}
tabs.onclick=e=>{if(e.target.dataset.id)jump(e.target.dataset.id)};
tabs.onkeydown=e=>{
 const cur=keys.indexOf(e.target.dataset.id);
 let pos=({ArrowRight:cur+1,ArrowLeft:cur-1,Home:0,End:keys.length-1})[e.key];
 if(pos===undefined)return;
 e.preventDefault();jump(keys[(pos+keys.length)%keys.length]);
};
document.querySelector('.skip').onclick=e=>{
 e.preventDefault();panel.focus({preventScroll:true});panel.scrollIntoView({block:'start'});
};
document.querySelector('footer a[href="#overview"]').onclick=e=>{e.preventDefault();jump('overview')};
window.addEventListener('hashchange',()=>select(true));
select(Boolean(location.hash));
})();