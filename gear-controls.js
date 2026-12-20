(() => {
  document.getElementById('gear-browser').innerHTML = `<section class="panel tools" aria-label="Find equipment" id="filters">
<div class="inputs">
<label>Main job<select id="job"><option value="">All 22 jobs</option></select></label>
<label class="search">Search equipment<input type="search" id="query" placeholder="Item, stat, enemy or zone" autocomplete="off"></label>
<label>Equipment type<select id="slot"><option value="">All equipment</option></select></label>
<label>Source<select id="source"><option value="">Any source</option><option value="known">Known leads</option><option value="shop">Shops</option><option value="moogli">Moogli</option><option value="drop">Monster drops</option><option value="nm">Notorious monsters</option><option value="craft">Crafting</option><option value="ah">Auction listings</option><option value="other">Other leads</option><option value="unknown">Unconfirmed</option></select></label>
</div>
<nav class="path-states" id="path-states" aria-label="Browse gear by World State" hidden></nav>
<div class="levelbar" id="levelbar"><div class="bounds"><label>Min. level<input id="lo" type="number" min="1" max="75" value="1"></label><label>Max. level<input id="hi" type="number" min="1" max="75" value="75"></label></div>
<div class="presets"><span>Level range</span><div id="bands" role="group" aria-label="Level range"></div></div></div>
<div class="presets contentbar" id="contentbar" hidden><span id="content-label">Content</span><div id="content-options" role="group" aria-labelledby="content-label"></div></div>
<div class="options"><details id="extra"><summary>More filters</summary><div class="secondary">
<label><span id="tier-label">Mod pass</span><select id="tier"><option value="">All changes</option><option value="new">World gear</option><option value="prior">Earlier tuning</option><option value="special">Signature picks</option></select></label>
<label><span id="role-label">Role or bonus group</span><select id="role"><option value="">All roles</option></select></label>
<label><input type="checkbox" id="race"> All races only</label><label><input type="checkbox" id="rare"> Rare only</label><label><input type="checkbox" id="ex"> Ex only</label>
</div></details><button id="reset">Reset filters</button></div>
</section>
<div id="slots" role="group" aria-label="Quick equipment filters"></div>
<div id="subslots" role="group" aria-label="Narrow by equipment type" hidden></div>
<section aria-label="Matching equipment">
<div class="bar" id="bar"><div class="result"><h2 id="count" aria-live="polite"></h2><small id="context"></small></div>
<div class="modes" role="group" aria-label="Display"><button id="cardsMode" aria-pressed="true"><svg viewBox="0 0 16 16"><path d="M1 1h6v6H1zM9 1h6v6H9zM1 9h6v6H1zM9 9h6v6H9z"/></svg>Item cards</button><button id="listMode" aria-pressed="false"><svg viewBox="0 0 16 16"><path d="M1 2h14v2H1zM1 7h14v2H1zM1 12h14v2H1z"/></svg>Inventory</button></div>
<select id="sort" aria-label="Sort equipment"><option value="asc">Lowest level</option><option value="desc">Highest level</option><option value="name">Item name</option><option value="special">Signature first</option></select>
<select id="jump" aria-label="Jump to results"></select><a href="#filters" class="up">Filters ↑</a></div>
<button id="earlier" hidden>Show earlier items</button>
<div id="cards"></div>
<div class="end"><button id="more">Show more</button><span id="range"></span><a href="#filters">Back to filters ↑</a></div>
</section>
`;
  document.getElementById('gear-dialogs').innerHTML = `<div id="tray" hidden><div><span id="chosen" aria-live="polite"></span><button id="clear">Clear</button><button id="compare">Compare two</button></div></div>
<dialog id="dialog" aria-labelledby="heading"><div class="modalhead"><h2 id="heading">Equipment details</h2><button id="close">Close</button></div><div id="content"></div></dialog>
`;
})();
