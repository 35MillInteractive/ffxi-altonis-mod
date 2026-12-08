"""Per-installation progression. A repair never selects a new pack."""
import json, hashlib,re
try:from . import milestones as ms,patch_client as client
except ImportError:import milestones as ms,patch_client as client
from pathlib import Path

STATE='power-up-plan/world4/state.json'
PENDING='power-up-plan/world4/interrupted.json'
POLICY='server/modules/world41/policy.txt'
SQL='server/modules/world41/sql/altonis.sql'
LABEL=('Base','Wings opening','Wings finale','Adoulin opening','Adoulin finale','Reisenjima')
def digest(b):return hashlib.sha256(b).hexdigest()
def encoded(v):return (json.dumps(v,sort_keys=True,indent=2)+'\n').encode()
def read(p):return json.loads(p.read_bytes()) if p.exists() else {}
def select(get,files,info,model,request=None,verifying=False):
    if get(PENDING).exists() and not verifying:
        raise ValueError('An earlier world installation stopped before verification. Keep Forever closed. Restore the pre-patch snapshot in Backups. '+str(read(get(PENDING)).get('backup','')))
    stored=read(get(STATE))
    source_patch=stored.get('patch')
    marker=read(get('server/modules/power_up/installed.json')).get('world')
    active=stored.get('pack')
    reset=request in ms.RESET
    previous=stored.get('run','')
    if stored.get('schema')==2 and not re.fullmatch('[0-9a-f]{32}',previous):raise ValueError('Invalid world identity. Restore a matching backup.')
    run=ms.newrun() if reset or request in (1,2,3,4,5) or not previous else previous
    if get(STATE).exists():
        if type(active)!=int or not 0<=active<len(LABEL) or stored.get('schema') not in (1,2) or stored.get('name')!=LABEL[active]:
            raise ValueError('Unrecognized world state. Restore its matching backup or use the matching launcher.')
        if marker is not None and marker!=active and not verifying:
            raise ValueError('The saved world and installed patch disagree. Review your last verified backup.')
    elif marker is not None or get(POLICY).exists() or get(SQL).exists():
        raise ValueError('World files exist but the saved progression is missing. Restore the matching backup before playing.')
    if request is None:target=active if active is not None else 0
    elif request=='finale' and (not previous or active not in (1,2,3,4,5)):raise ValueError('Install Wings opening first.')
    elif request=='adoulin' and (not previous or active not in (2,3,4,5)):raise ValueError('Install Wings finale first.')
    elif request=='adfinale' and (not previous or active not in (4,5)):raise ValueError('Open Adoulin Finale first.')
    elif request=='reisenjima' and (not previous or active!=5):raise ValueError('Open Reisenjima first.')
    elif reset and previous:target={'finale':1,'adoulin':2,'adfinale':3,'reisenjima':4}.get(request,0)
    elif type(request)==int and request in (1,2,3,4,5) and active==request-1:target=request
    else:raise ValueError('Install Base first. Only the next available pack can be opened.')
    spec=json.loads(files['@world/'+str(target)+'.json'])
    assert spec['pack']==target
    for dest,key in spec['files'].items():
        if dest.startswith('server/scripts/commands/') and get(dest).exists() and get(dest).read_bytes() not in [files[k] for k in files if k.endswith('/'+dest)]:
            raise ValueError('An unrelated command already exists at '+dest)
        files[dest]=files[key].replace(b'RUN_TOKEN',run.encode()) if dest==ms.LUA else files[key]
        info['files'].append(dest)
    info['sql'].append(SQL)
    for rel,entries in spec['client'].items():
        model['items'][rel].update(entries)
    info['names']['item_equipment'].update(spec['names'])
    if reset and active>target:
        # Restore only records with withdrawn access. Keep icon bytes and other DAT edits.
        old=json.loads(files[f'@world/{active}.json'])
        originals=client.archive(get(client.BASE+'/gear-originals.zip').read_bytes())
        for rel,entries in old['client'].items():
            for key,entry in entries.items():
                if key in spec['client'].get(rel,{}):continue
                base=model['items'][rel].get(key)
                if base:
                    base['orig']=list(dict.fromkeys(base['orig']+entry['orig']+[entry['final']]))
                    continue
                raw=originals.get(key)
                if raw is None:
                    path=get(f'{client.BASE}/{rel}/{key}.bin')
                    # A downgrade can be the first operation on a 4.4.2 save.
                    # Those DAT heads were never applied and have no captured original.
                    if not path.exists() and source_patch not in ('4.4.3','4.4.4','4.4.5','4.4.6') and int(key) in info.get('reforgeIds',()):
                        continue
                    raw=path.read_bytes()
                head=raw[:client.HEAD]
                if len(head)!=client.HEAD or int.from_bytes(head[:2],'little')!=int(key) or int.from_bytes(head[16:18],'little')<=75:
                    raise ValueError('Missing original Wings client record '+key+'. Restore a matching backup.')
                model['items'][rel][key]=dict(orig=[*entry['orig'],entry['final']],final=head.hex())
        rollback_files={1:'@world/revert.sql',2:'@world/revert2.sql',3:'@world/revert3.sql',4:'@world/revert4.sql',5:'@world/revert5.sql'}
        info['rollbackSQL']='\n'.join(files[rollback_files[era]].decode() for era in range(active,target,-1))
    info['state']['world']=target
    info['worldChecks']=spec['checks']
    if native:=info.get('nativeEquipment'):
        info['nativeChecks']={key:row for key,row in json.loads(files[native]).items() if row['pack']<=target}
    # The approved English job bits are one position above the SQL equivalents.
    # Restore database-only drift on reapply, including individual missing jobs.
    fixes=[]
    for entries in spec['client'].values():
        for key,entry in entries.items():
            jobs=int.from_bytes(bytes.fromhex(entry['final'])[24:28],'little')>>1
            if not 0<jobs<=0x3fffff:raise ValueError('Invalid pack job mask')
            spec['checks'][key]['jobs']=jobs
            fixes.append(f'UPDATE item_equipment SET jobs={jobs} WHERE itemId={int(key)} AND jobs<>{jobs};')
    info['worldRepair']='\n'.join(fixes)
    desired=dict(schema=2,run=run,pack=target,name=LABEL[target],patch=info['version'],policy=digest(files[POLICY]),gear=digest(files[SQL]),
                 legacy=bool(target and (stored.get('legacy') or (active==1 and not previous))))
    if source_patch!=desired['patch'] and source_patch in ('4.1.1','4.2','4.2.1','4.2.2','4.3.1','4.3.2','4.3.3','4.3.4','4.4.1','4.4.2','4.4.3','4.4.4','4.4.5') and stored.get('schema')==2 and active in range(len(LABEL)):
        if source_patch in ('4.4.2','4.4.3','4.4.4','4.4.5'):
            prior=info['priorWorld'+source_patch.replace('.','')][active]
        else:
            previous_files=info['priorWorldFiles'][active] if 'priorWorldFiles' in info else json.loads(files['@world/'+str(active)+'.json'])['files']
            prior={path:digest(files[previous_files[path]]) for path in (POLICY,SQL)}
        if any(stored.get(field)!=prior[path] for field,path in [('policy',POLICY),('gear',SQL)]):raise ValueError('Prior pack mismatch')
        stored={}
    if stored.get('schema')==1:
        prior=info['priorWorldFiles'][active] if 'priorWorldFiles' in info else json.loads(files['@world/'+str(active)+'.json'])['files']
        if previous or stored.get('patch')!='4.1' or any(stored.get(field)!=digest(files[prior[path]]) for field,path in [('policy',POLICY),('gear',SQL)]):
            raise ValueError('Unknown prior world. Restore a matching backup.')
        stored={}
    if stored and not reset and active==target and stored!=desired:
        raise ValueError('The stored pack manifest differs from this release. Use the matching launcher or restore its backup.')
    return dict(active=active,target=target,state=desired,count=info['worldCount'],previous=previous,reset=reset)

def verify_db(db,info):
    # Verify real equipped level, item level and job access independently of SQL replay.
    checks=info.get('worldChecks')
    if not checks:return
    keys=','.join(str(int(i)) for i in checks)
    got={int(a):(int(b),int(c),int(d)) for a,b,c,d in
        (x.split() for x in db.query('SELECT itemId,level,ilevel,jobs FROM item_equipment WHERE itemId IN ('+keys+');').splitlines())}
    for key,rule in checks.items():
        v=got.get(int(key))
        if not v or (rule.get('open') and v[:2]!=(75,rule.get('ilvl',0))) or (rule.get('locked') and v[0]<=75) or (rule.get('dnc') and not v[2]&262144) or ('jobs' in rule and v[2]!=rule['jobs']):
            raise RuntimeError('World equipment verification failed for item '+key+'. Keep Forever closed and review the recovery backup.')
    if native:=info.get('nativeChecks'):
        verify_native_equipment(db,native)
    if bells:=info.get('baseHandbells'):
        ids=','.join(str(int(key)) for key in bells)
        actual={tuple(map(int,line.split())) for line in db.query(
            f'SELECT itemId,level,ilevel FROM item_equipment WHERE itemId IN ({ids});').splitlines()}
        if actual!={(int(key),row['level'],0) for key,row in bells.items()}:
            raise RuntimeError('Handbell equip levels failed verification.')
        verify_native_equipment(db,{key:dict(finalMods=row['mods'],
                                             finalPet={'8':row.get('luopan',{})},
                                             weapon=dict(damage=0,delay=999,hidden=[0,0,0]))
                                    for key,row in bells.items()})


def verify_native_equipment(db,items):
    ids=','.join(str(int(key)) for key in items)
    fields={
        'item_mods':'itemId,modId,value',
        'item_mods_pet':'itemId,modId,value,petType',
        'item_weapon':'itemId,dmg,delay,ilvl_skill,ilvl_parry,ilvl_macc',
    }
    expected={
        'item_mods':{(int(key),int(mod),value) for key,row in items.items() for mod,value in row['finalMods'].items()},
        'item_mods_pet':{(int(key),int(mod),value,int(pet)) for key,row in items.items() for pet,group in row['finalPet'].items() for mod,value in group.items()},
        'item_weapon':{(int(key),w['damage'],w['delay'],*w['hidden']) for key,row in items.items() if (w:=row['weapon'])},
        'item_equipment':{(int(key),row['look']) for key,row in items.items() if row.get('look')},
    }
    if expected['item_equipment']:
        fields['item_equipment']='itemId,MId'
    for name,columns in fields.items():
        selected=','.join(str(key) for key,_ in expected['item_equipment']) if name=='item_equipment' else ids
        actual={tuple(map(int,line.split())) for line in db.query(f'SELECT {columns} FROM {name} WHERE itemId IN ({selected});').splitlines()}
        if actual!=expected[name]:
            bad=next(iter(actual^expected[name]))[0]
            raise RuntimeError(f'Native equipment verification failed for item {bad}. Keep Forever closed and review the recovery backup.')


def unequip_withdrawn(db,item_ids):
    ids=','.join(str(int(i)) for i in item_ids)
    if not ids:
        return
    # The inventory is untouched. Saved job sets and Squad loadouts are
    # validated by the native policy whenever they are equipped.
    relation=(' FROM char_equip e JOIN char_inventory i ON i.charid=e.charid '
              'AND i.location=e.containerid AND i.slot=e.slotid '
              f'WHERE i.itemId IN ({ids})')
    db.query('DELETE e'+relation+';')
    if db.query('SELECT COUNT(*)'+relation+';').strip()!=b'0':
        raise RuntimeError('Could not safely remove equipped gear from a withdrawn pack. Restore the recovery backup.')

