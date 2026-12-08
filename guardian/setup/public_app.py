"""Package the verified Guardian application and its private Python runtime."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
from zipfile import ZIP_DEFLATED, ZipFile


ROOT = Path(__file__).resolve().parents[2]
GUARDIAN = ROOT / 'guardian'
RUNTIME_SHA256 = '9e35319bffedab8b36ad44d8f377cb4f1733bcec257a0b6d04d94f01486ddb38'


def catalog(path):
    prefix, _, raw = path.read_text(encoding='utf-8').partition('=')
    data, _ = json.JSONDecoder().raw_decode(raw.lstrip())
    if path.name == 'gear.js':
        data['icons'] = {}
        for row in data['rows']:
            row.pop('desc', None)
    else:
        for row in data.values():
            row.pop('original', None)
            if row.get('note') == 'See Original tooltip for effects whose server behavior is unverified.':
                row['note'] = 'Some original effects still have unverified server behavior.'
    return (prefix + '=' + json.dumps(data, ensure_ascii=True, separators=(',', ':'))
            .replace('<', '\\u003c') + ';\n').encode()


def package(app, runtime, output):
    files = {name: (app / name).read_bytes() for name in
             ('FFXI Altonis Mod.exe', 'assets/Guardian.ico', 'assets/crystal.png', 'assets/harbor.png',
              'payload/altonis.zip', 'payload/SHA256.txt')}
    for path in (app / 'engine').glob('*.py'):
        files[f'engine/{path.name}'] = path.read_bytes()
    for name in (GUARDIAN / 'fields/files.txt').read_text().splitlines():
        # These two catalogs are direct exports from the retail client.
        files['guides/' + name] = (b'/* Item art and DAT text are supplied by the local game. */\n'
                                   if name in ('item-icons.js', 'item-text.js') else (ROOT / name).read_bytes())
    for path in (GUARDIAN / 'worldbook').iterdir():
        if path.is_file():
            files['guides/world/' + path.name] = (
                catalog(path) if path.name in ('gear.js', 'stats.js') else path.read_bytes())
    files['guides/local-item-icons.js'] = b'/* Guardian generates icons locally when opening a guide. */\n'
    for name in ('HELP.html', 'PATCH.md', 'VAULT.md'):
        files['guides/' + name] = (GUARDIAN / name).read_bytes()
    files['README.md'] = (GUARDIAN / 'README.md').read_bytes()
    if sha256(runtime.read_bytes()).hexdigest() != RUNTIME_SHA256:
        raise ValueError('The official Python 3.13.17 runtime package does not match the release pin.')
    with ZipFile(runtime) as official:
        for name in official.namelist():
            if '/' in name or '\\' in name or ':' in name or name in ('', '.', '..'):
                raise ValueError(f'Unexpected runtime path {name}')
            files['runtime/' + name] = official.read(name)
    files['SHA256.json'] = json.dumps({name: sha256(data).hexdigest()
                                       for name, data in sorted(files.items())}).encode()
    with ZipFile(output, 'w', ZIP_DEFLATED, compresslevel=6) as archive:
        for name, data in sorted(files.items()):
            archive.writestr(name, data)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for arg in ('app', 'runtime', 'output'):
        parser.add_argument(arg, type=Path)
    args = parser.parse_args()
    package(args.app, args.runtime, args.output)
