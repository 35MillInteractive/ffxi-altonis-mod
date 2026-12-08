"""Build the local sharing bundle and record the public installer checksum."""
import hashlib
import json
from pathlib import Path
import re
from zipfile import ZIP_STORED, ZipFile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
EXE = 'FFXI-Altonis-Guardian-Setup.exe'


def sha(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def main():
    constants = (HERE / 'Install.cs').read_text(encoding='utf-8')
    version, kit_name, expected = (
        re.search(r'const string ' + name + r' = "([^"]+)";', constants)[1]
        for name in ('Version', 'Kit', 'KitSha256')
    )
    kit = ROOT / kit_name
    executable = HERE / 'bin' / EXE
    if sha(kit) != expected:
        raise ValueError('The local Guardian kit does not match the installer pin.')
    info = dict(version=version, asset=EXE, bytes=executable.stat().st_size, sha256=sha(executable),
                kit=kit_name, kitSha256=expected)
    (HERE / 'release.json').write_text(json.dumps(info, indent=2) + '\n', encoding='utf-8')
    bundle = ROOT / f'FFXI-Altonis-Guardian-Setup-{version}-Private.zip'
    with ZipFile(bundle, 'w', compression=ZIP_STORED) as archive:
        archive.write(executable, EXE)
        archive.write(kit, kit_name)
        archive.writestr('START-HERE.txt',
                         'Extract both files to the same folder, then run ' + EXE + '.\r\n'
                         'Setup verifies the kit, installs Guardian, and creates a desktop shortcut.\r\n'
                         'Use Guardian Settings to select your Forever installation and backup folder.\r\n')
    with ZipFile(bundle) as archive:
        if archive.testzip() is not None or archive.read(EXE) != executable.read_bytes():
            raise ValueError('The local setup bundle failed verification.')
        with archive.open(kit_name) as stream:
            if hashlib.file_digest(stream, 'sha256').hexdigest() != expected:
                raise ValueError('The bundled Guardian kit failed verification.')
    print(f'Verified {bundle.name} and {EXE} SHA-256 {info["sha256"]}.')


if __name__ == '__main__':
    main()
