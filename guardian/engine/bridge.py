"""One JSON request on stdin, newline-delimited JSON events on stdout."""
from __future__ import annotations
import contextlib, hashlib, json, os, sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
APP = HERE.parent
# -I keeps inherited PYTHONPATH and the working directory out of the import path.
sys.path.insert(0, str(APP))
sys.path.insert(1, str(HERE))
from engine import guide_icons, safety, vault, patch

def send(event, **data):
    print(json.dumps(dict(event=event, **data), ensure_ascii=True, default=str), file=sys.__stdout__, flush=True)

def progress(message, percent=None):
    send("progress", message=str(message), percent=percent)

def scaled(lo, hi, title):
    def update(message, percent=None):
        v=None if percent is None else lo+(hi-lo)*min(100,max(0,float(percent)))/100
        progress(title+"  ·  "+str(message),v)
    return update

def path(value):
    if not value or not Path(value).is_absolute():
        raise ValueError("Choose an absolute folder path in Settings.")
    return Path(value)

@contextlib.contextmanager
def exclusive(root, store):
    import msvcrt
    folder=Path(os.environ["LOCALAPPDATA"])/"Altonis Guardian"/"locks"
    folder.mkdir(parents=True, exist_ok=True)
    with contextlib.ExitStack() as stack:
        for p in sorted({root,store},key=str):
            name=hashlib.sha256(os.path.normcase(str(p)).encode()).hexdigest()
            f=stack.enter_context((folder/(name+".lock")).open("a+b"))
            f.seek(0)
            try: msvcrt.locking(f.fileno(),msvcrt.LK_NBLCK,1)
            except OSError as e: raise RuntimeError("Another Guardian operation is using this game or backup folder.") from e
        yield

def outside(root,store):
    if root==store or root in store.parents or store in root.parents:
        raise ValueError("Choose a separate backup folder outside the game installation.")
    if APP==root or root in APP.parents:
        raise ValueError("Move Guardian outside the game installation before changing files.")
    if store==APP or APP in store.parents:
        raise ValueError("Keep backups outside the Guardian application folder.")

def inspect(req):
    roots=[] if req.get("root") else safety.discover()
    root=req.get("root") or (str(roots[0]) if len(roots)==1 else "")
    store=req.get("store") or (str(Path(root).parent/"Altonis Backups") if root else "")
    out=dict(root=root,store=store,roots=roots,running=[],items=[],valid=False,storeError="",patch=dict(status="blocked",message="Choose the XI Forever Offline folder in Settings.",layers=[],details=[]))
    if store:
        try:
            v=path(store)
            if v.exists(): out["items"]=vault.inventory(v)
        except Exception as e: out["storeError"]=str(e)
    if not root: return out
    try:
        r=path(root)
        safety.validate(r)
        out["running"]=safety.running(r)
        out["valid"]=True
        try: outside(r,path(store))
        except Exception as e: out["storeError"]=str(e)
        progress("Checking installed patch files")
        out["patch"]=patch.inspect_patch(r,APP/"payload")
    except Exception as e: out["patch"]["message"]=str(e)
    return out

def dispatch(req):
    op=req["op"]
    if op=="scan": return inspect(req)
    if op=="probe": return dict(running=safety.running(path(req.get("root"))))
    if op=="guide-icons": return guide_icons.build(path(req.get("root")), APP/"guides")
    store=path(req.get("store"))
    sid=req.get("id","")
    label=req.get("label","").strip()
    if len(label)>80 or any(ord(c)<32 for c in label): raise ValueError("Use a single line of up to 80 characters.")
    if op in ("verify","rename","delete"):
        if not sid: raise ValueError("Select a backup.")
        with exclusive(store,store):
            if op=="verify": return vault.verify(store,sid,progress=progress)
            if op=="rename": return vault.rename(store,sid,label)
            return vault.delete(store,sid)
    root=path(req.get("root"))
    safety.validate(root)
    outside(root,store)
    if op=="compatibility": return vault.compatibility(root,store,sid)
    if op=="estimate": return vault.estimate(root,store)
    if op not in ("backup","restore","apply","milestone"): raise ValueError("Unknown operation.")
    guard=lambda: safety.require_closed(root)
    with exclusive(root,store):
        guard()
        if op=="backup":
            return vault.create(root,store,label or "Manual backup",progress=progress)
        if op=="restore":
            if not sid: raise ValueError("Select a backup.")
            return vault.restore(root,store,sid,progress=progress)
        payload=APP/"payload"
        info=patch.inspect_patch(root,payload)
        status=info["status"]
        partial=req.get("partial") is True
        if status not in ("current","ready","partial") or partial!=(status=="partial") or req.get("version")!=info.get("version",""):
            raise RuntimeError("The patch plan changed or is blocked. Refresh and review the Patch page.")
        current=info.get("world","")
        if req.get("world","")!=current:
            raise RuntimeError("World progression changed. Refresh and review it again.")
        run=info.get("milestone",{}).get("run","")
        if req.get("run","")!=run:raise RuntimeError("This journey changed. Refresh World.")
        if op=="milestone":
            if not run or status!="current" or current=="5":raise RuntimeError("Select a world with an available milestone.")
            ms=patch.world.ms
            get=lambda rel:patch.checked(root,rel)
            progress("Checking the current requirements on each saved character",30)
            # A failed refresh must never leave an earlier gold badge in place.
            patch.install_file(root,ms.PROOF,None)
            with patch.database.private_db(root) as db:rows=ms.fetch(db,int(current))
            guard()
            patch.install_file(root,ms.PROOF,patch.world.encoded(ms.proof(get,run,rows)))
            unlocked=any(map(ms.eligible,rows))
            name=patch.world.LABEL[int(current)+1]
            return dict(message=name+" verified. The owner may advance when ready." if unlocked else name+" remains locked. Review the character checklist in World.")
        target=req.get("advance")
        reset=target in patch.world.ms.RESET
        if reset and (not run or status!="current" or req.get("confirmReset")!=target):
            raise RuntimeError("Review the reset confirmation in World.")
        if target in (1,2,3,4,5) and not info.get("milestone",{}).get("verified"):
            raise RuntimeError("The next world is locked. Verify the milestone in World first.")
        if target is not None and not reset and (type(target)!=int or target not in (1,2,3,4,5) or current!=str(target-1) or status!="current"):
            raise RuntimeError("Install or repair the preceding world first. Refresh the World page.")
        guard()
        if reset:label="Before "+{'fresh':'new journey','finale':'clearing Wings finale','adoulin':'clearing Adoulin opening','adfinale':'clearing Adoulin finale','reisenjima':'clearing Reisenjima','clear':'clearing world milestones'}[target]
        elif target:label="Before "+patch.world.LABEL[target]
        else:label="Before patch "+info.get("release","3.7")+(" · "+patch.world.LABEL[int(current)] if current else "")
        saved=vault.create(root,store,label,progress=scaled(0,48,"Backing up"))
        ident=saved["id"]
        send("saved",message="Recovery backup created",id=ident)
        try:
            guard()
            result=patch.apply(root,payload,progress=scaled(48,100,"Applying"),allow_partial=partial,target=target,backup=ident,reviewed=current,run=run)
        except Exception as exc:
            raise RuntimeError(f"{exc}\n\nThe operation stopped. Some changes may have been applied. Your pre-patch backup is {ident}. Review Backups before playing.") from exc
        return dict(result,backup_id=ident)

def main():
    try:
        req=json.loads(sys.stdin.buffer.readline().decode("utf-8-sig"))
        with contextlib.redirect_stdout(sys.stderr):
            result=dispatch(req)
        send("result",data=result or {})
        return 0
    except Exception as e:
        send("error",message=str(e) or type(e).__name__)
        return 1

if __name__=="__main__":sys.exit(main())

