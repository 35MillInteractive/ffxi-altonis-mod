'use strict'
const $=id=>document.getElementById(id), {rows,jobs,icons}=window.book
const statBook=window.altonisItemStats
for(const r of rows){
 const opening=window.opening432?.[r.id],finale=window.finale433?.[r.id],reisenjima=window.reisenjima441?.[r.id]
 const reforge=statBook[r.id]?.route
 if(reforge)Object.assign(r,{pack:reforge.pack,lv:75,free:false,how:'Earned',family:reforge.family,
  tier:'Reforged +'+reforge.rank,route432:reforge.trade,source432:reforge.family+' reforge exchange'})
 else if(opening||finale||reisenjima)Object.assign(r,opening||finale||reisenjima,{pack:opening?3:finale?4:5,lv:75,free:false,how:'Earned'})
 else if(r.pack===3||r.pack===4||r.pack===5)r.how='Hold'
}
const esc=s=>String(s??'').replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;')
const norm=s=>s.toLowerCase().replace(/['’._\s-]/g,'')
const titles=['Base','Wings Opening','Wings Finale','Adoulin Opening','Adoulin Finale','Reisenjima','Armor paths']
const intro=['','Find your first upgrades beyond classic level 75. Compare the original item with its Altonis version.','702 earned pieces at 75. Search by name, upgrade ID, material or source.','Coalitions, Reives and the first reforges.','Delve, Skirmish and stronger reforged gear.','Earn level-75 upgrades through island trials and hunts, then take on the Aeonic Vigil after Moogli records the finish.','Follow Artifact, Relic and Empyrean armor from the original sets through later reforges. Choose a job and slot to see every step together.']
const prompts=['','Reach level 75, finish Dawn and The Empress Crowned, and obtain Rhapsody in Crimson on one character.','After The Battle of Xarcabard.','After A Token of Troth.','After Glimmer of Portent.','Finish Undying Light and make an earned first arrival in Reisenjima on one character.','Each upgrade follows the requirements for its pack.']
const names=r=>jobs.filter((j,i)=>r.jobs&(1<<i))
const noBaseStats=stats=>!stats.attack&&!stats.stats.length&&!Object.keys(stats.pets).length&&!stats.effects?.length
const initial=new URLSearchParams(location.search).get('job')
let pack=Number(document.body.dataset.pack),matches=[],limit=30
for(const j of jobs)$('job').add(new Option(j,j))
if(jobs.includes(initial))$('job').value=initial
else if(pack===6)$('job').value='WAR'
for(const s of [...new Set(rows.map(x=>x.slot))].sort())$('slot').add(new Option(s,s))
for(const r of rows){
 const detail=statBook[r.id]
 const active=detail?[detail.attack,...detail.stats,...Object.entries(detail.pets).flat(),...(detail.effects||[]),...(detail.bonuses||[]),detail.engraving,detail.note]:[r.final,r.desc]
 r.search=norm([r.id,r.name,r.family,r.tier,r.why,r.route42,r.route432,r.source432,...active,...names(r),...r.hints,...(r.trade||[])].join(' '))
}
const badge=r=>r.how==='Hold'?'On hold':titles[r.pack]
function statCard(data){
 // These lines describe the server values, independently of the limited client tooltip.
 const tokens=values=>'<div class="stat-tokens">'+values.map(v=>'<span>'+esc(v)+'</span>').join('')+'</div>'
 if(noBaseStats(data))return '<p class="stat-note">'+esc(data.note||'No fixed base equipment bonuses.')+'</p>'
 return (data.attack?'<div class="stat-primary">'+esc(data.attack)+'</div>':'')+
  (data.stats.length?tokens(data.stats):'')+
  Object.entries(data.pets).map(([pet,values])=>'<div class="stat-pet"><b>'+esc(pet)+'</b>'+tokens(values)+'</div>').join('')+
  (data.effects||[]).map(value=>'<div class="stat-pet">'+esc(value)+'</div>').join('')+
  (data.bonuses?.length?'<div class="stat-pet"><b>Altonis bonuses included above</b>'+tokens(data.bonuses)+'</div>':'')
}
function card(r){
 const j=names(r),live=r.pack===1||r.pack===2||!!r.route432,base=r.pack===0
 const src=window.itemIcon?.(r.id)||(icons[r.icon]?'data:image/png;base64,'+icons[r.icon]:'')
 const img=src?'<img alt="" src="'+src+'">':'<span>◇</span>'
 const flags=(r.rare?' Rare':'')+(r.ex?' Ex':'')
 const data=statBook[r.id]
 const effects=data?statCard(data):'<div class="desc">'+esc(r.final||r.desc||'No English description')+'</div>'
 const tip='<div class="tip">'+img+'<div><strong>'+esc(r.name)+'</strong> '+flags+'<div>['+esc(r.slot)+'] '+esc(r.race||'')+'</div>'+effects+'<div class="jobs">Lv. '+(live?75:base?r.lv:r.old)+' '+(j.length===22?'All jobs':j.join(' / '))+(data?.il?' · Item Lv. '+data.il:'')+'</div></div></div>'
 const orig=(live||base)&&(data?.original||r.desc)?'<details class="info"><summary>Original tooltip · Lv. '+r.old+((data?.il||r.il)?' · i'+(data?.il||r.il):'')+'</summary><p>'+esc(data?.original||r.desc)+'</p></details>':''
 const route=r.route432?'<p class="trade">'+esc(r.route432)+'</p>':r.route42?'<p class="trade">'+esc(r.route42)+'</p>':r.trade?'<p class="trade">Moogli · '+esc(r.trade[0])+' + 50 coins<br>or '+esc(r.trade[1])+' + 30 coins</p>':''
 const status=live?(r.free?'Eligible for the Squad free pool':'Squad needs earned access'):base?'Available in Base':r.how==='Hold'?'On hold. This piece has no verified exchange in this release.':'Original stats · Future placement under review'
 const extra=data?(data.restored?'<p class="trade">Base stats restored from the original tooltip.</p>':'')+
  (data.engraving?'<p class="trade">Optional engraving · '+esc(data.engraving)+'</p>':'')+
  (data.note&&!noBaseStats(data)?'<p class="stat-note">'+esc(data.note)+'</p>':''):''
 const hints=r.hints.length?'<details class="info"><summary>Where to look</summary>'+r.hints.map(h=>'<p>'+esc(h)+'</p>').join('')+'</details>':''
 return '<article><div class="meta"><b>'+esc(badge(r))+'</b><span>'+esc(r.source432||(r.family?r.family+' '+r.tier:r.route42?r.why:''))+' · #'+r.id+'</span></div>'+tip+extra+route+'<p>'+status+'</p>'+orig+hints+'</article>'
}
function more(){
 const start=$('cards').childElementCount
 $('cards').insertAdjacentHTML('beforeend',matches.slice(start,limit).map(card).join(''))
 $('more').hidden=matches.length<=limit
 $('more').textContent='Show more · '+(matches.length-limit).toLocaleString()+' remaining'
}
const tiers=['Original','+1','+2','Reforged','Reforged +1','Reforged +2','Reforged +3','+3','Reforged +4','+4']
const order=['Head','Body','Hands','Legs','Feet']
function draw(){
 const q=$('q').value.trim().split(/\s+/).map(norm),j=$('job').value,s=$('slot').value,k=$('kind').value
 matches=rows.filter(r=>(pack===6?!!r.family:r.pack===pack&&r.how!=='Hold')&&(!j||names(r).includes(j))&&(!s||r.slot===s)&&(!k||k===r.family||k===r.source432||(pack===2&&k===r.why)||(k==='earned'&&r.free===false)||(k==='free'&&r.free===true)||(k==='restored'&&statBook[r.id]?.restored))&&q.every(t=>r.search.includes(t)))
 matches.sort((a,b)=>pack===6?a.jobs-b.jobs||order.indexOf(a.slot)-order.indexOf(b.slot)||a.family.localeCompare(b.family)||a.pack-b.pack||tiers.indexOf(a.tier)-tiers.indexOf(b.tier)||a.il-b.il:Number(!!b.trade)-Number(!!a.trade)||a.name.localeCompare(b.name))
 $('count').textContent=matches.length.toLocaleString()+' pieces'
 $('cards').replaceChildren();limit=30;more()
 if(!matches.length)$('cards').textContent='No matches. Try another slot, job or search.'
}
function select(n){
 pack=n
 $('dragon').hidden=n!==2
 $('relic').hidden=n>=2
 if($('opening-guide'))$('opening-guide').hidden=n!==3
 if($('finale-guide'))$('finale-guide').hidden=n!==4
 const choices=n===3||n===4||n===5?[...new Set(rows.filter(r=>r.pack===n&&r.route432).map(r=>r.source432))].sort():n===2?['Empyrean','GEO and RUN','Abyssea hunts','Dynamis hunts','Legendary paths','Twilight','Wings epilogue']:['Artifact','Relic','Empyrean']
 const kind=$('kind')
 kind.replaceChildren(new Option('All equipment',''))
 for(const v of choices)kind.add(new Option(v,v))
 if(n!==2){kind.add(new Option('Squad needs a copy','earned'));kind.add(new Option('Squad free pool','free'))}
 if(n>=2)kind.add(new Option('Restored base stats','restored'))
 $('kicker').textContent=n===6?'ALL 22 JOBS':('PACK '+['','I','II','III','IV','V'][n]+'   /   LEVEL 75')
 $('title').textContent=titles[n];$('intro').textContent=intro[n];$('when').textContent=prompts[n]
 $('availability').textContent=n===6?'JOB ARMOR':'NATIVE STATS AT LEVEL 75'
 $('story').textContent=n===3?'With Wings Finale active, finish A Token of Troth. Close Forever, verify the milestone in Guardian and choose Advance world. Restart Forever. In Adoulin, visit Brenton in Western Adoulin. Use !pioneer to survey and !adoulin to start combat assignments. Claim equipment from Moogli in Selbina.':n===2?'Verify the second milestone in World with Forever closed. Advance from Wings Opening and restart. For a Moogli order, use the item command on its card. Trade within three minutes. Leave a free slot. Use !wings cancel before an ordinary Relic trade.':n===1?'Close Forever and choose Verify milestone in World. Once verified, choose Advance world when your party is ready. Restart Forever. Earlier equipment stays available and you still earn each piece.':n===6?'Follow classic Artifact +1 in Base, per-job Relic +2 in Wings and Adoulin reforges. The cards label each release and flag candidates that are still on hold.':''
 if(n===5)$('story').textContent='With Adoulin Finale active, finish Undying Light and speak to Moogli in Selbina. The expedition route below takes you through the missing Rhapsodies stretch and the first true island arrival. Verify the milestone in Guardian before you advance.'
 if(n===4)$('story').textContent='With Adoulin Opening active, finish Glimmer of Portent and reach Into the Fire on the same qualifying character. Verify the milestone in Guardian with Forever closed, advance the world and restart. Meet Brenton for advanced assignments and Moogli for rewards.'
 $('note').textContent=n===5?'Claim equipment with !reisenjima claim ITEMID at Ingress #1. Each card lists the source, prerequisites and cost.':n===4?'Use !finale with an item ID near Moogli. The ring choice and exchange use Ploh Trishbahk.':n===3?'Frontier Defense opens after three Pioneer reports. The hunt and skirmish open after six. Use !adoulin reive, !adoulin hunt or !adoulin skirmish near Brenton and confirm the dispatch. Find exact fees and predecessor IDs on each card.':n===2?'Use One Byne Bills, Ordelle Bronzepieces or Tukuku Whiteshells. All 702 pieces require earned Squad access. Trade costs apply only to the alternative Moogli route.': 'See each card for requirements and acquisition details.'
 draw()
}
function packLinks(){
 const job=$('job').value
 for(const link of $('rail').children){
  const target=Number(link.dataset.n)
  link.href=(target===1?'index.html':`${target}.html`)+(job?`?job=${encodeURIComponent(job)}`:'')
 }
}
for(let n=1;n<=6;n++){
 const link=document.createElement('a');link.dataset.n=n
 link.innerHTML='<span class="gem" aria-hidden="true"></span><small>'+(n===6?'ALL PACKS':'PACK '+['','I','II','III','IV','V'][n])+'</small>'+titles[n]
 if(n===pack)link.setAttribute('aria-current','page')
 $('rail').append(link)
}
for(const id of ['q','job','slot','kind'])$(id).oninput=draw
$('job').oninput=()=>{packLinks();draw()}
$('more').onclick=()=>{limit+=30;more()}
$('clear').onclick=()=>{for(const id of ['q','job','slot','kind'])$(id).value='';packLinks();draw()}
packLinks()
select(pack)

