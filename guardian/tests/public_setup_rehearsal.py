"""Exercise the installed Guardian worker against an empty isolated Forever copy."""
import argparse
from hashlib import sha256
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile


def rehearse(app, root, vault, receipt, port):
    assert root.parent == Path(tempfile.gettempdir()).resolve()
    assert root.name == 'fresh-forever-altonis-446' and vault.parent == root.parent
    sys.path.insert(0, str(app))
    from engine import patch, safety
    assert safety._validate(root) == port == 33519
    assert not (root / 'XI Forever Offline.exe').exists()

    env = dict(os.environ, LOCALAPPDATA=str(vault.parent / 'altonis-446-test-profile'))
    python = app / 'runtime/python.exe'
    worker = app / 'engine/bridge.py'

    def run(op, **fields):
        req = dict(op=op, root=str(root), store=str(vault), **fields)
        with subprocess.Popen([python, '-I', '-B', '-X', 'utf8', worker],
                              stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                              cwd=app, env=env, text=True, encoding='utf-8') as child:
            child.stdin.write(json.dumps(req) + '\n')
            child.stdin.close()
            for line in child.stdout:
                if not line.startswith('{'):
                    print(line.rstrip(), flush=True)
                    continue
                event = json.loads(line)
                if event['event'] == 'error':
                    raise RuntimeError(event['message'])
                if event['event'] == 'saved':
                    print('Recovery backup created and verified', flush=True)
                if event['event'] == 'result':
                    result = event['data']
                    assert child.wait(timeout=20) == 0
                    print('Passed', op, result.get('message', ''), flush=True)
                    return result
            raise RuntimeError(f'Guardian {op} ended without a result ({child.poll()}).')

    def read_dats():
        return [sha256((root / patch.client.GAME / rel).read_bytes()).hexdigest() for rel in patch.client.FILES]

    expect = json.loads((app / 'SHA256.json').read_text())
    assert sha256((app / 'payload/altonis.zip').read_bytes()).hexdigest() == expect['payload/altonis.zip']
    probe = run('scan')
    assert probe['valid'] and not probe['running'], probe
    ready = probe['patch']
    assert ready['status'] == 'ready' and ready['release'] == '4.4.6', ready
    original_dats = read_dats()
    original_map = sha256((root / patch.EXE).read_bytes()).hexdigest()

    def apply(plan):
        return run('apply', version=plan['version'], world=plan.get('world',''),
                   run=plan.get('milestone',{}).get('run',''), partial=False)

    applied = apply(ready)
    backup = applied['backup_id']
    run('verify', id=backup)
    current = run('scan')['patch']
    assert current['status'] == 'current' and current['release'] == '4.4.6' and current['world'] == '0', current
    assert read_dats() != original_dats
    state = (root / patch.world.STATE).read_bytes()
    with patch.database.private_db(root) as db:
        assert db.query('SELECT COUNT(*) FROM chars;').strip() == b'0'
        levels = db.query('SELECT itemId,level FROM item_equipment '
                          'WHERE itemId IN (21353,21354,21460,21461,21462) ORDER BY itemId;')
        assert levels.strip()
        model = patch.Plan(root, app/'payload', verifying=True).info
        patch.world.verify_db(db, model)
        assert sha256((root / patch.EXE).read_bytes()).hexdigest() == model['exe']['mastery']
    apply(current)
    assert run('scan')['patch']['status'] == 'current'
    assert (root / patch.world.STATE).read_bytes() == state
    run('restore', id=backup)
    after_restore = run('scan')['patch']
    assert after_restore['status'] == 'ready' and not (root / patch.world.STATE).exists()
    assert original_dats == read_dats()
    assert sha256((root / patch.EXE).read_bytes()).hexdigest() == original_map
    with patch.database.private_db(root) as db:
        assert db.query('SELECT COUNT(*) FROM chars;').strip() == b'0'
    receipt.write_text(json.dumps(dict(
        guardian='3.0.0', patch='4.4.6', forever='0.4.17', setupPackage=expect['payload/altonis.zip'],
        checked=['bundled runtime', 'fresh empty save', 'backup and verification', 'first apply',
                 'world and bell database verification', 'reapply', 'restore and stock hash readback'],
        clientPlaythrough=False), indent=2) + '\n', encoding='utf-8')
    print('Verified clean Forever 0.4.17 setup, apply, reapply, and restore.', flush=True)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for field in ('app','root','vault','receipt'):
        parser.add_argument(field, type=lambda value: Path(value).resolve())
    parser.add_argument('--port', type=int, default=33519)
    options = parser.parse_args()
    rehearse(options.app, options.root, options.vault, options.receipt, options.port)
