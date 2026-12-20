(() => {
 const nav=document.querySelector('nav[data-guide]');
 if(!nav)return;
 const crest='<svg viewBox="0 0 44 48" aria-hidden="true"><g stroke="#efc166" fill="none"><circle cx="22" cy="24" r="16" stroke-width="2"/><ellipse cx="22" cy="24" rx="21" ry="7" transform="rotate(-26 22 24)"/><path d="M2 24h5m30 0h5M22 3v5m0 32v5"/></g><path fill="#179ab4" stroke="#95fffa" d="M22 3l9 19-9 22-9-22Z"/><path fill="#67f5ff" d="M22 3l-2 18-7 1Z"/><path fill="#0f598f" d="M22 44l3-23 6 1Z"/><path fill="#c3fffe" d="M22 3l3 18-5 0Z"/><path fill="#42e1e2" d="M22 44l-2-23 5 0Z"/></svg>';
 const root=new URL('.',document.currentScript.src);
 const packaged=true;
 const local=path=>new URL(path,root).href;
 const world=path=>packaged?`world/${path}`:`world/${path}`;
 const help=packaged?'HELP.html':'guardian/HELP.html';
 for(const a of document.querySelectorAll('a[data-world-page]'))a.href=local(world(a.dataset.worldPage));
 if(!packaged&&nav.dataset.guide==='help'){
  for(const a of document.querySelectorAll('a[href$="-75.html"]'))a.href=local(a.getAttribute('href'));
 }
 const links=[
 ['route','World route','WORLD-ROUTE-75.html','M4 7h16M4 12h16M4 17h16M7 4v6m10-1v6M9 14v6'],
 ['gear','Era Gear','GEAR-75.html','M12 3 4 6v6q0 5 8 10 8-5 8-10V6ZM12 7v10M8 10h8'],
 ['world','World Gear',world('index.html'),'M12 2 4 10l8 12 8-12Z M4 10h16M12 2v20'],
 ['wings','Wings story','WINGS-STORY-75.html','M4 6h16v14H4ZM8 3v6m8-6v6'],
 ['mastery','Weapon skills','WEAPON-SKILLS-75.html','M5 19 17 7l3-1 1-4-5 1L5 15M3 13l8 8M3 21l4-4'],
 ['caps','Skill caps','SKILL-CAPS-75.html','M3 3v18h18M7 16v-4m5 4V8m5 8V4'],
 ['jobs','Job progression','JOBS-75.html','M12 6Q7 3 2 5v15q5-2 10 1 5-3 10-1V5Q17 3 12 6v15M5 9l4 1M15 10l4-1M5 13l4 1M15 14l4-1'],
 ['capacity','Job Points','CAPACITY-75.html','M12 2 4 10l8 12 8-12ZM4 10h16M12 2v20'],
 ['tim','Time Mage','TIME-MAGE-75.html','M12 2a10 10 0 1 1 0 20 10 10 0 0 1 0-20M12 6v6l4 3'],
 ['shop','Moogli Shop','SHOP-75.html','M5 7h14l2 5H3Zm1 5v9h12v-9M9 7V4h6v3'],
 ['moogli','Altonis','MOOGLI-75.html','M12 3a2 2 0 1 0 0 4 2 2 0 0 0 0-4M12 7v14M8 11h8M4 13a8 8 0 0 0 16 0'],
 ['help','Mod help',help,'M22 12a10 10 0 1 1-20 0 10 10 0 1 1 20 0M9 9a3 3 0 1 1 4 3q-1 .5-1 2M12 17h.01']];
 nav.setAttribute('aria-label','Field guides');
 nav.innerHTML='<a class="fg-brand" href="'+local('WORLD-ROUTE-75.html')+'">'+crest+'<span>FFXI: Altonis Mod</span></a><span class="fg-edition">Field guides <span>·</span> Lv. 75</span><div class="fg-links">'+links.map(([key,title,path,d])=>'<a data-book="'+key+'" href="'+local(path)+'" '+(key===nav.dataset.guide?'aria-current="page"':'')+'><svg viewBox="0 0 24 24" aria-hidden="true"><path d="'+d+'"/></svg>'+title.replace('&','&amp;')+'</a>').join('')+'</div>';
 // Preserve a job selection when moving between books, including links opened in another tab.
 function sync(){
  const params=new URLSearchParams(location.search),sel=document.querySelector('#job,select[name=job],#mainJob');
  const raw=sel?.selectedOptions?.[0]?.textContent.trim()||'';
  const job=raw.match(/^([A-Z]{3})\b/)?.[1]||(/^[A-Z]{3}$/.test(sel?.value)?sel.value:!sel?params.get('job'):'');
  const lev=document.querySelector('#slider,#level,#hi,#lv')?.value;
  const query=new URLSearchParams();if(job)query.set('job',job);if(+lev>=1&&+lev<75)query.set('level',lev);
  for(const [key,,path] of links)if(key!=='help'&&key!==nav.dataset.guide)nav.querySelector('[data-book="'+key+'"]').href=local(path)+(query.size?'?'+query:'');
 }
 document.addEventListener('input',sync);document.addEventListener('change',sync);nav.addEventListener('pointerdown',sync);nav.addEventListener('focusin',sync);sync();
})();
