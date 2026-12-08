"""Port the sealed Altonis native source to the pinned Forever 0.4.17 commit."""
import difflib
import json
import os
from pathlib import Path, PurePosixPath
import subprocess
import sys
from zipfile import ZipFile

from engine import patch_client as client, world

ROOT = Path(__file__).resolve().parent.parent
WORK = ROOT / '.offline/public446'
BUILD = Path(os.environ['TEMP']).resolve() / 'altonis36-ed9ccbd'
NATIVE = BUILD / 'native'
OLD_CORE = ROOT / '.offline/mastery/core.zip'
SOURCE = 'power-up-plan/mastery75/source/'
PRIOR_PAYLOAD = ROOT / 'FFXI Altonis Mod 2.9/payload/altonis.zip'
COMMIT = '0ca30bfe4ea41edaf5bf98730629d283712bdfb6'
UPSTREAM = WORK / 'forever-0417-source.zip'


def archive_names(archive):
    root = archive.namelist()[0]
    assert root.endswith('/')
    records = {}
    for entry in archive.infolist():
        assert entry.filename.startswith(root)
        relative = entry.filename.removeprefix(root)
        if not relative or entry.is_dir():
            continue
        path = PurePosixPath(relative)
        assert not path.is_absolute() and '..' not in path.parts and '\\' not in relative
        records[relative] = entry
    return records


def content(archive, names, name):
    return archive.read(names[name]) if name in names else b''


def merge(name, stock, before, patched):
    if stock == before:
        return patched
    if not (before and patched and stock):
        raise ValueError(f'Upstream added or removed an Altonis source file: {name}')
    inputs = WORK / 'three-way' / name
    inputs.mkdir(parents=True, exist_ok=True)
    current, base, local = [inputs / side for side in ('forever.cpp', 'base.cpp', 'altonis.cpp')]
    for path, data in ((current, stock), (base, before), (local, patched)):
        path.write_bytes(data)
    merge = subprocess.run(['git', 'merge-file', '-p', str(current), str(base), str(local)],
                           stdout=subprocess.PIPE, stderr=subprocess.PIPE, check=False)
    if merge.returncode != 0:
        (inputs / 'conflicts.cpp').write_bytes(merge.stdout)
        raise ValueError(f'Native port conflict: {name}. Inspect {inputs}.')
    return merge.stdout


def plan():
    with ZipFile(PRIOR_PAYLOAD) as sealed, ZipFile(OLD_CORE) as previous, ZipFile(UPSTREAM) as latest:
        before_names = archive_names(previous)
        after_names = archive_names(latest)
        assert COMMIT in latest.namelist()[0]
        metadata = json.loads(sealed.read(SOURCE + 'sources.json'))
        original = {}
        result = {}
        for name, expected in metadata['after'].items():
            prior_stock = content(previous, before_names, name)
            assert world.digest(prior_stock) == metadata['before'].get(name, world.digest(b'')), name
            cached = WORK / 'previous-patched' / name
            if not cached.is_file():
                patched = (NATIVE / name).read_bytes()
                assert world.digest(patched) == expected, name
                cached.parent.mkdir(parents=True, exist_ok=True)
                cached.write_bytes(patched)
            patched = cached.read_bytes()
            assert world.digest(patched) == expected, name
            upstream = content(latest, after_names, name)
            original[name] = upstream
            result[name] = merge(name, upstream, prior_stock, patched)
        removed = set(before_names) - set(after_names) - result.keys()
        if removed:
            raise ValueError(f'Review removed upstream paths before reusing the build folder: {sorted(removed)}')
        changed_stock = {name: latest.read(entry) for name, entry in after_names.items()
                         if name not in result and
                         (name not in before_names or before_names[name].CRC != entry.CRC or
                          before_names[name].file_size != entry.file_size)}
    return original, result, changed_stock


def stage():
    original, result, changed_stock = plan()
    for name, data in (changed_stock | result).items():
        path = NATIVE / name
        if not path.is_file() or path.read_bytes() != data:
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(data)
    metadata = {'commit': COMMIT, 'before': {k: world.digest(v) for k, v in original.items() if v},
                'after': {k: world.digest(v) for k, v in result.items()}}
    patch = []
    for name, rendered in sorted(result.items()):
        before = original[name]
        patch.extend(difflib.unified_diff(before.decode().splitlines(True), rendered.decode().splitlines(True),
                                         'a/' + name if before else '/dev/null', 'b/' + name))
    (WORK / 'native-sources.json').write_bytes(client.jsonbytes(metadata))
    (WORK / 'native.patch').write_bytes(''.join(patch).encode())
    print(f'Staged {len(result)} Altonis source files and {len(changed_stock)} changed upstream files.', flush=True)


if __name__ == '__main__':
    stage()
    if '--stage-only' not in sys.argv:
        subprocess.run([sys.executable, '-B', str(BUILD / 'configure.py'), 'xi_map', 'xi_test'],
                       cwd=BUILD, check=True)
