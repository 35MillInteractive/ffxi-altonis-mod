"""Generate the executable-only Guardian update and GitHub channel listing."""
from hashlib import sha256
import json
from pathlib import Path
import re

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
EXE = 'FFXI Altonis Mod.exe'


def main():
    assembly = (HERE / 'ui/Assembly.cs').read_text(encoding='utf-8')
    version = re.search(r'AssemblyVersion\("(\d+\.\d+\.\d+)\.0"\)', assembly)[1]
    build = ROOT / ('FFXI Altonis Mod ' + version.rsplit('.', 1)[0]) / EXE
    executable = build.read_bytes()
    if executable[:2] != b'MZ' or not 0 < len(executable) < 16 * 1024 * 1024:
        raise ValueError('Build the matching Guardian executable first.')
    stage = ROOT / 'updates'
    asset = stage / version / EXE
    asset.parent.mkdir(parents=True, exist_ok=True)
    asset.write_bytes(executable)
    metadata = dict(schema=1, version=version, bytes=len(executable),
                    sha256=sha256(executable).hexdigest(),
                    notes='Check for and install new Guardian versions from GitHub in Settings.')
    (stage / 'stable.json').write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
    print(f'Staged Guardian {version}. SHA-256 {metadata["sha256"]}')


if __name__ == '__main__':
    main()
