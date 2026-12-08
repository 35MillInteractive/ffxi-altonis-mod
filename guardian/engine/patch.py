"""Guardian's offline Altonis patch planner and installer.

The bridge takes the exclusive operation lock and verifies a full recovery
snapshot before calling apply. Inspection never starts MariaDB or writes files.
"""
from datetime import datetime
from pathlib import Path, PurePosixPath
import hashlib
import json
import os
import re
import secrets
import time

try:
    from . import patch_client as client, patch_db as database, patch_settings as settings, patch_stamp, safety, world, wings_battles, wings_story, adoulin_battles, client_recipes
except ImportError:
    import patch_client as client, patch_db as database, patch_settings as settings, patch_stamp, safety, world, wings_battles, wings_story, adoulin_battles, client_recipes

KIT='power-up-plan/'
MASTER=KIT+'mastery75/'
FLAG=MASTER+'enabled'
COMMAND='server/scripts/commands/wsmerit.lua'
INIT='server/modules/init.txt'
INSTALLED='server/modules/power_up/installed.json'
EXE='server/xi_map.exe'
REBUILD='Weapon Mastery and second specials need a map build matching this Forever release. Guardian will keep your map executable and disable the previous mastery hooks.'
LIMITS='Excluded until a matching build is available: the raised combat skill caps, Martial Mastery, weapon skill merits, trial access changes, Magian trials, Nyzul changes and Step 3.7 second specials.'

def sha(data):
    return hashlib.sha256(data).hexdigest()

def bundle(payload,get=None):
    raw=(Path(payload)/'altonis.zip').read_bytes()
    if sha(raw)!=patch_stamp.SHA256:raise ValueError('The patch payload does not match this Guardian build. Restore the matching app and payload together.')
    files=client.archive(raw)
    if client_recipes.INDEX in files:
        if get is None:raise ValueError('Choose an initialized Forever game folder to build its local English edits.')
        client_recipes.materialize(files,get)
    return files,json.loads(files['model.json']),json.loads(files['client.json'])

def checked(root,rel):
    parts=PurePosixPath(rel).parts
    if not parts or any(x in ('.','..','/') or '\\' in x or ':' in x for x in parts):
        raise ValueError('Invalid patch destination')
    p=root.joinpath(*parts)
    safety._check_path(p)
    if p.exists() and (not p.is_file() or p.stat().st_nlink>1):
        raise ValueError('Expected an ordinary file at '+rel)
    return p

def install_file(root,rel,data):
    p=checked(root,rel)
    if data is None:
        if p.exists():p.unlink()
        return
    if p.exists() and p.read_bytes()==data:return
    p.parent.mkdir(parents=True,exist_ok=True)
    tmp=p.with_name('.guardian-'+secrets.token_hex(10)+'.tmp')
    try:
        with tmp.open('xb') as stream:
            stream.write(data)
            stream.flush()
            os.fsync(stream.fileno())
        os.replace(tmp,p)
    finally:
        if tmp.exists():tmp.unlink()
    if p.read_bytes()!=data:raise IOError('Write verification failed for '+rel)

def trial_baseline(root,model):
    # On a new build honor its own two trial access bits. Remove only bits
    # that Altonis added and that this build still excludes.
    source=checked(root,'server/sql/item_equipment.sql').read_text(encoding='utf-8-sig')
    override=checked(root,'server/modules/phoenix/sql/pxi_item_equipment.sql')
    overlay=override.read_text(encoding='utf-8-sig') if override.exists() else ''
    rules=[]
    for i,name,bit in [(17507,'knuckles_of_trials',131072),(17456,'club_of_trials',2097152)]:
        m=re.search(r"VALUES\s*\(\s*"+str(i)+r",\s*'"+name+r"',\s*\d+,\s*\d+,\s*(\d+)",source)
        if not m:raise ValueError(f'Cannot confirm updated trial equipment identity {i}.')
        masks=re.findall(r'UPDATE\s+.item_equipment.\s+SET\s+.jobs.\s*=\s*(\d+)\s+WHERE\s+.itemId.\s*=\s*'+str(i)+r'\s*;',overlay,re.I)
        enabled=bool(int(masks[-1] if masks else m[1]) & bit)
        operation=' | '+str(bit) if enabled else ' & ~'+str(bit)
        rules.append(f"UPDATE item_equipment SET jobs=jobs{operation} WHERE itemId={i} AND name='{name}';")
        if enabled:
            entry=model['items'][client.location(i)[0]][str(i)]
            entry['basic']=entry['final']
    return '\n'.join(rules)

class Plan:
    def __init__(self,root,payload,progress=None,*,target=None,verifying=False):
        self.root=Path(root)
        safety.validate(self.root)
        # Forever's first Play installs every era DAT when its retail backup
        # directory is absent. A timestamp alone cannot protect this patch then.
        if (not (self.root/'dat-backup').is_dir()
            and any((self.root/'Era-DATs'/rel).is_file() for rel in client.FILES)
            and not any(self.root.glob('dat-backup-restored-*'))):
            raise ValueError('Finish initial Forever setup and its first Play so the era files are installed. Close everything and check again.')
        self.get=lambda rel:checked(self.root,rel)
        self.files,self.info,model=bundle(payload,self.get)
        self.updates={}
        self.inputs={}
        self.layers=[]
        self.details=[]
        def report(text,n):
            if progress:progress(text,n)
        def layer(name,start,detail):
            self.layers.append(dict(name=name,status='ready' if len(self.updates)>start else 'current',detail=detail))
        report('Checking launcher and expansion settings',6)
        version=self.get('server/VERSION.txt').read_text(encoding='utf-8-sig')
        self.version=version.splitlines()[0].strip()[:120]
        build=self.info['exe']
        binary=sha(self.get(EXE).read_bytes())
        match=bool(re.search(r'(?mi)^\s*commit\s+'+re.escape(build['commit'])+r'\s*$',version))
        previous=self.info['previousExe']
        prior_maps=[previous]+self.info.get('olderMaps',[])
        known=(build['stock'],build['mastery'],*(x['mastery'] for x in prior_maps))
        self.mastery=match and binary in known
        if not match and binary in known:
            raise ValueError('The server version and map executable disagree. Restore the matching Forever server files before patching.')
        metadata=client.readmeta(self.get(MASTER+'build.json'),{})
        if metadata and metadata not in [build,*prior_maps]:
            raise ValueError('A different mastery package is present. Use its matching Guardian build to avoid replacing a newer mod.')
        self.world=None
        self.release=self.info['version']
        if 'worldCount' in self.info:
            if not self.mastery:raise ValueError('World progression needs a matching Forever map. Keep your current save and use a compatible build.')
            self.world=world.select(self.get,self.files,self.info,model,target,verifying)
            self.put(world.STATE,world.encoded(self.world['state']))
            for name in ('xiforever.txt','phoenixsolo.txt','dualbox.txt'):
                path='Ashita/scripts/'+name
                if self.get(path).exists():
                    raw=self.get(path).read_bytes()
                    if not re.search(rb'(?im)^\s*/addon\s+load\s+altoniswin\s*$',raw):
                        self.put(path,raw.rstrip(b'\r\n')+b'\r\n/addon load altoniswin\r\n')
        elif target is not None:raise ValueError('This payload has no world packs.')
        if not self.mastery:
            if (metadata==build or (self.root/'server/modules/sp37').exists()
                or client.readmeta(self.get(INSTALLED),{}).get('specialAbilities')
                or b'sp37/' in self.get(INIT).read_bytes()):
                raise ValueError('Step 3.7 is already present. This Forever map needs a matching rebuild before it can run the second specials. Restore a matching full backup or use an updated patch.')
            for key in model.pop('casting'):
                del model['state']['spells'][key],model['modern'][key+'-16'],model['legacy'][key]
        else:
            self.info['state']['specialAbilities']='3.7'
        settings.switches(self.get,self.put)
        layer('Expansions and level 75',0,'Launcher, profile and server switches including Adoulin and Rhapsodies. Voidwatch remains off.')
        report('Checking all job, gear and Moogli modules',14)
        start=len(self.updates)
        for rel in self.info['files']:
            if rel in (COMMAND,FLAG) or rel.startswith(('server/modules/mastery75/','server/modules/sp37/')):continue
            if not self.mastery and rel.startswith(MASTER):continue
            story=self.info.get('storyFiles',{}).get(rel,[])
            opening=self.info.get('openingFiles',{}).get(rel,[])
            if (story or opening) and self.get(rel).exists():
                current=self.get(rel).read_bytes()
                if current!=self.files[rel] and sha(current) not in [*story,*opening]:
                    raise ValueError('Local story script differs at '+rel+'. Review it before applying.')
            if rel in self.info.get('skillScripts',{}):
                path=self.get(rel)
                if not path.exists():
                    raise ValueError('Missing skill script at '+rel+'. Restore Forever before applying.')
                current=path.read_bytes().replace(bytes([13,10]),bytes([10]))
                if current!=self.files[rel] and sha(current)!=self.info['skillScripts'][rel]:
                    raise ValueError('Local skill script differs at '+rel+'. Review it before applying.')
            if rel in self.info.get('battleFiles',{}) and self.get(rel).exists():
                current=self.get(rel).read_bytes()
                original=self.info['battleFiles'][rel]
                if current!=self.files[rel] and sha(current)!=original:
                    raise ValueError('Local Crystal War script differs at '+rel+'. Review it before applying.')
            if (rel=='server/scripts/commands/wings.lua' or rel.startswith('server/scripts/actions/mobskills/')) and self.get(rel).exists() and self.get(rel).read_bytes()!=self.files[rel]:
                raise ValueError('Conflicting script at '+rel+'. Review the local file before applying.')
            self.put(rel,self.files[rel])
        # Keep other local files, but refuse extra auto-loaded scripts whose SQL
        # or data layering cannot be checked by this version of Guardian.
        for folder,ext in [('power_up/sql','.sql'),('power_up/data','.yaml')]+([('mastery75/sql','.sql'),('mastery75/data','.yaml'),('sp37/sql','.sql'),('sp37/lua','.lua'),('world41/sql','.sql'),('world41/lua','.lua')] if self.mastery else []):
            for path in (self.root/'server/modules'/folder).rglob('*'+ext):
                if path.relative_to(self.root).as_posix() not in self.files:
                    raise ValueError('Unrecognized auto-loaded mod file '+path.name+'. Review it before patching.')
        state=client.readmeta(self.get(INSTALLED),{})
        base_dirty=any(state.get(k)!=v for k,v in self.info['state'].items())
        init=self.get(INIT).read_bytes()
        self.put(INIT,settings.init(init,self.mastery,self.world is not None))
        layer('Jobs, Moogli and equipment',start,'All 22 jobs, Temper and Temper II, GEO/RUN rewards, world gear, Onion Sword II and repair files.')
        if base_dirty:self.layers[-1]['status']='ready'
        if self.world:
            label=world.LABEL[self.world['target']]
            self.layers.append(dict(name='World progression',status='ready' if self.updates or base_dirty else 'current',
                detail=label+' Â· DNC can equip Mandau. Earlier packs remain available. Use World to advance.'))
        if self.info.get('capacityFiles'):
            command='server/scripts/commands/capacity.lua'
            if self.get(command).exists() and self.get(command).read_bytes()!=self.files[command]:
                raise ValueError('A different capacity command is installed. Review the local command before patching.')
            changed=any(path in self.updates for path in self.info['capacityFiles']) or binary!=build['mastery']
            self.layers.append(dict(name='Capacity Points and Job Mastery',status='ready' if changed else 'current',
                detail='Job Breaker for 10 Merits in Adoulin Opening. Rank 10 in Opening, 15 in Finale and 20 when Reisenjima opens.'))
        report('Checking weapon mastery compatibility',24)
        start=len(self.updates)
        scripts=self.info['edits']
        if self.get(COMMAND).exists() and self.get(COMMAND).read_bytes()!=self.files[COMMAND]:
            raise ValueError('A different wsmerit command is installed. Review the local command before patching.')
        if self.mastery:
            for rel in self.info['files']:
                if rel in (COMMAND,FLAG) or rel.startswith('server/modules/mastery75/'):
                    self.put(rel,self.files[rel])
            for rel,edits in scripts.items():
                self.put(rel,settings.transform(self.get(rel).read_bytes(),edits,True))
            self.put(EXE,self.files[MASTER+'bin/xi_map.mastery'])
            extra=self.files[self.info['trials']].decode('utf-8-sig')
            layer('Skill caps and Weapon Mastery',start,'Level 99 training caps at 75 for combat, defense, magic and automatons. Includes Scholar Arts, Squad skills, merit ranks and trials.')
            start=len(self.updates)
            for rel in self.info['files']:
                if rel.startswith('server/modules/sp37/'):
                    self.put(rel,self.files[rel])
            extra+='\n'+self.files[self.info['specialSQL']].decode('utf-8-sig')
            layer('Second special abilities',start,'All 22 jobs at level 75. Keeps original specials, carries over GEO and RUN timers and adds three learnable Unbridled spells.')
        else:
            self.details.extend([REBUILD,LIMITS])
            self.layers.append(dict(name='Weapon Mastery',status='partial',detail=REBUILD+' '+LIMITS))
            prior=bool(metadata or self.get(FLAG).exists() or self.get(COMMAND).exists()
                       or any(k.encode() in init for k in settings.MASTER))
            for rel,edits in scripts.items():
                if prior and self.get(rel).exists():
                    self.put(rel,settings.transform(self.get(rel).read_bytes(),edits,False))
            for rel in (COMMAND,FLAG):
                if self.get(rel).exists():
                    if self.get(rel).read_bytes()!=self.files[rel]:
                        raise ValueError('A different local mastery file needs review: '+rel)
                    self.put(rel,None)
            extra=trial_baseline(self.root,model)
        self.sql='\n'.join([self.files[k].decode('utf-8-sig') for k in self.info['sql']]+[extra,self.info.get('rollbackSQL',''),self.info.get('worldRepair','')])+'\n'
        report('Checking six English client data files',31)
        start=len(self.updates)
        client.plan_client(self.root,model,self.mastery,self.get,self.put)
        drift,_=client.era_state(self.root,self.get)
        layer('Client text and spell levels',start,'Six English DAT files, original records and launcher timestamps.')
        if drift:self.layers[-1]['status']='ready'
        self.layers.append(dict(name='Gameplay database',status='ready',detail='Verified during Apply, even when all files already match. Only old GEO and RUN special timers move to the shared second timer on a full install.'))
        self.details.append(f'{len(self.updates)} file changes planned before database verification and timestamp refresh.')
        self.details.append('Inspection checks files only. Apply rehearses and verifies eight gameplay tables using the bundled database.')
        self.status='partial' if not self.mastery else ('ready' if self.updates or drift or base_dirty else 'current')

    def put(self,rel,data):
        p=self.get(rel)
        old=p.read_bytes() if p.exists() else None
        if data!=old:
            self.updates[rel]=data
            self.inputs[rel]=sha(old) if old is not None else None

    def report(self):
        msg={'current':'Patch files match. Apply also checks and repairs the gameplay database.',
             'ready':f'Altonis {self.release} can be installed or repaired.',
             'partial':'Compatible changes only. Weapon Mastery and second specials require a matching map build.'}
        return dict(status=self.status,message=msg[self.status],details=self.details,layers=self.layers,version=self.version,
                    world=str(self.world['active']) if self.world and self.world['active'] is not None else '',
                    count=self.world['count'] if self.world else 0,openingCount=self.info.get('openingCount',0),
                    finaleCount=self.info.get('finaleCount',0),reisenjimaCount=self.info.get('reisenjimaCount',0),release=self.release,
                    milestone=world.ms.status(self.get,self.world['previous'],self.world['active'] or 0) if self.world else {},
                    legacy=bool(self.world and self.world['state']['legacy']))

def inspect_patch(root,payload):
    try:return Plan(root,payload).report()
    except Exception as exc:
        reason=str(exc) or type(exc).__name__
        return dict(status='blocked',message='Patch compatibility needs attention.',details=[reason],
                    layers=[dict(name='Compatibility',status='blocked',detail=reason)],version='')

def apply(root,payload,*,progress=None,allow_partial=False,target=None,backup=None,reviewed=None,run=None):
    root=Path(root)
    def report(msg,pct):
        if progress:progress(msg,pct)
    safety.require_closed(root)
    plan=Plan(root,payload,progress,target=target)
    if reviewed is not None and plan.report()['world']!=reviewed:raise ValueError('World changed. Refresh before applying.')
    if plan.world and run is not None and run!=plan.world['previous']:raise ValueError('World run changed. Refresh before continuing.')
    if allow_partial!=(not plan.mastery):
        raise ValueError('The compatibility result changed. Review the patch plan again.')
    safety.require_closed(root)
    report('Starting the private bundled database',42)
    with database.private_db(root) as db:
        database.check_identity(db,plan.info)
        if plan.info.get("battleFiles"):wings_battles.check(db,False)
        if plan.info.get('storyFiles'):wings_story.check(db,False)
        if plan.info.get('openingBattles'):adoulin_battles.check(db,False)
        if plan.info.get('finaleBattles'):adoulin_battles.check_finale(db,plan.info['finaleRegistrations'],False)
        if plan.info.get('reisenjimaBattles'):
            adoulin_battles.check_finale(db,plan.info['reisenjimaRegistrations'],False,'Reisenjima')
        if plan.world:
            ms=world.ms
            rows=ms.fetch(db,plan.world["active"] or 0)
            if target in (1,2,3,4,5) and (not plan.world['previous'] or not any(map(ms.eligible,rows))):
                install_file(root,ms.PROOF,world.encoded(ms.proof(plan.get,plan.world['previous'],rows)))
                raise ValueError(world.LABEL[target]+' remains locked. No single eligible character meets all requirements.')
        report('Rehearsing changes on temporary copies of eight gameplay tables',51)
        if plan.mastery:database.check_timer_table(db)
        expected,actual=database.project(db,plan.sql,plan.info if plan.mastery else None)
        for rel,old in plan.inputs.items():
            p=plan.get(rel)
            if (sha(p.read_bytes()) if p.exists() else None)!=old:
                raise RuntimeError('A file changed during preparation: '+rel)
        report('Applying reviewed gameplay changes',64)
        if plan.world:
            # The verified private database is running here. The normal closed
            # checks bracket its lifetime and reject even our own child inside it.
            install_file(root,world.PENDING,world.encoded(dict(backup=backup,target=plan.world['target'])))
        if expected!=actual:db.query(plan.sql)
        if plan.info.get("battleFiles"):
            db.query(wings_battles.sql())
            wings_battles.check(db,True)
        if plan.info.get('storyFiles'):
            db.query(wings_story.sql())
            wings_story.check(db,True)
        if plan.info.get('openingBattles'):
            db.query(plan.files[plan.info['openingBattles']].decode())
            adoulin_battles.check(db,True)
        if plan.info.get('finaleBattles'):
            db.query(plan.files[plan.info['finaleBattles']].decode())
            adoulin_battles.check_finale(db,plan.info['finaleRegistrations'],True)
        if plan.info.get('reisenjimaBattles'):
            db.query(plan.files[plan.info['reisenjimaBattles']].decode())
            adoulin_battles.check_finale(db,plan.info['reisenjimaRegistrations'],True,'Reisenjima')
        if plan.world:
            active,target_stage=plan.world['active'] or 0,plan.world['target']
            withdrawn=[]
            if active>=3>target_stage:withdrawn.extend(plan.info['openingIds'])
            if active>=4>target_stage:withdrawn.extend(plan.info['finaleIds'])
            if active>=5>target_stage:withdrawn.extend(plan.info['reisenjimaIds'])
            if withdrawn:world.unequip_withdrawn(db,withdrawn)
        world.verify_db(db,plan.info)
        if plan.world and plan.world['reset']:rows=ms.reset(db,target,rows)
        if plan.world:rows=ms.fetch(db,plan.world["target"])
        checks=database.verify(db,expected)
        if plan.mastery:database.migrate_timers(db)
        report('Gameplay rows verified. Closing the private database',74)
    safety.require_closed(root)
    state=client.readmeta(plan.get(INSTALLED),{})
    if plan.world:
        plan.put(ms.PROOF,world.encoded(ms.proof(plan.get,plan.world['state']['run'],rows)))
    desired={**state,**plan.info['state'],'checksums':checks}
    if desired!=state or plan.updates or expected!=actual:
        desired['updated']=datetime.now().isoformat(timespec='seconds')
        plan.put(INSTALLED,client.jsonbytes(desired))
    report('Writing verified game files',79)
    # Activate modules only after scripts, executable, client and backups exist.
    ordered=sorted(plan.updates,key=lambda k:(k==world.STATE,k==INIT,k==FLAG,k==EXE,not k.startswith('backups/')))
    next_scan=time.monotonic()+20
    for i,rel in enumerate(ordered):
        if rel in (EXE,FLAG,INIT) or time.monotonic()>=next_scan:
            safety.require_closed(root)
            next_scan=time.monotonic()+20
        if i%16==0:
            report(f'Writing verified game files ({i} of {len(ordered)})',79+13*i//len(ordered))
        path=plan.get(rel)
        if (sha(path.read_bytes()) if path.exists() else None)!=plan.inputs[rel]:
            raise RuntimeError('A file changed during installation: '+rel)
        install_file(root,rel,plan.updates[rel])
    safety.require_closed(root)
    changed,data=client.era_state(root,plan.get)
    if changed:install_file(root,client.ERA,data)
    report('Rechecking the installed files and launcher timestamps',93)
    # Release the large original planning buffers before verifying the result.
    changed_count=len(plan.updates)+int(changed)
    del plan
    result=Plan(root,payload,verifying=True)
    if result.updates or result.mastery==allow_partial or client.era_state(root,result.get)[0]:
        raise RuntimeError('The final installation differs from the reviewed patch.')
    if client.readmeta(result.get(INSTALLED),{})!=desired:
        raise RuntimeError('The installed gameplay manifest changed. Check your verified backup.')
    safety.require_closed(root)
    if result.world:install_file(root,world.PENDING,None)
    result.layers[-1].update(status='current',detail='Eight gameplay tables matched the rehearsal. The private database stopped.')
    report('Patch checks complete',100)
    details=[f'Verified gameplay, registered Crystal War encounters and six English client files. Updated {changed_count} files.',
             'The private database stopped. You can open the regular launcher.']
    if allow_partial:details.extend(['Your map executable was preserved. Previous Weapon Mastery hooks were disabled.',LIMITS])
    return dict(status='partial' if allow_partial else 'current',
                message='Compatible changes installed. Weapon Mastery is disabled.' if allow_partial else f'Altonis {result.release} installed and verified.'+(' World Â· '+world.LABEL[result.world['target']]+'.' if result.world else ''),
                details=details,layers=result.layers,version=result.version)
