"""Materialize versioned item edits from the selected client's local DAT records."""
from base64 import b64decode, b64encode
from contextlib import ExitStack
from pathlib import Path
import hashlib
import json
import zlib

try:
    from . import patch_client as client
except ImportError:
    import patch_client as client

INDEX = '@public/client-recipes.json'
CHANGED = [('client.json', 'items'), *((f'@world/{n}.json', 'client') for n in range(6))]
CLIENT_FOLDERS = ('Era-DATs', 'dat-backup', client.GAME)


def digest(value):
    return hashlib.sha256(value).hexdigest()


def document_hash(value):
    return digest(json.dumps(value, sort_keys=True, ensure_ascii=False, separators=(',', ':')).encode())


def compress(original, target):
    if original == target:
        return None
    encoder = zlib.compressobj(9, wbits=-15, zdict=original)
    return b64encode(encoder.compress(target) + encoder.flush()).decode('ascii')


def restore(original, recipe):
    if recipe is None:
        return original
    decoder = zlib.decompressobj(wbits=-15, zdict=original)
    result = decoder.decompress(b64decode(recipe, validate=True), len(original) + 1)
    if not decoder.eof or decoder.unused_data or len(result) != len(original):
        raise ValueError('Invalid English client edit recipe')
    return result


class LocalRecords:
    def __init__(self, get, stack):
        self.get = get
        self.stack = stack
        self.handles = {}
        self.cached = {}

    def at(self, relative, offset, length, folders=CLIENT_FOLDERS):
        for folder in folders:
            path = f'{folder}/{relative}'
            if path not in self.handles:
                local = self.get(path)
                self.handles[path] = self.stack.enter_context(local.open('rb')) if local.is_file() else None
            handle = self.handles[path]
            if handle is None:
                continue
            handle.seek(offset)
            record = handle.read(length)
            if len(record) == length:
                yield record

    def head(self, relative, identifier, expected=None, permitted=None):
        key = relative, identifier, expected
        if key not in self.cached:
            rel, offset = client.location(int(identifier))
            assert relative == rel
            for record in self.at(rel, offset, client.HEAD):
                raw = record.translate(client.ROT[5])
                if expected is not None and digest(raw) != expected:
                    continue
                if permitted is not None and raw.hex() not in permitted:
                    continue
                self.cached[key] = raw
                break
            else:
                raise ValueError(f'Cannot verify the local English item data for item {identifier}. '
                                 'Complete Forever setup and prepare its matching English client before patching.')
        return self.cached[key]

    def legacy(self, identifier, choices):
        offset = 48 + 64 * int(identifier)
        for record in self.at(client.LEGACY, offset, 64):
            decoded = client.spell(record)
            key = digest(decoded)
            if key in choices:
                return decoded, choices[key]
        raise ValueError(f'Cannot verify the original English spell data for spell {identifier}.')


def compile_recipes(files, root):
    """Keep a mod-only delta and a cryptographic requirement for each local preimage."""
    index = {}
    checks = {}
    with ExitStack() as stack:
        records = LocalRecords(lambda rel: Path(root) / rel, stack)
        for name, field in CHANGED:
            data = json.loads(files[name])
            checks[name] = document_hash(data)
            for relative, entries in data[field].items():
                for key, entry in entries.items():
                    assert set(entry) <= {'orig', 'final', 'basic'}, (name, key)
                    original = records.head(relative, key, permitted=entry['orig'])
                    assert original.hex() in entry['orig'], (name, key)
                    encoded = {k: compress(original, bytes.fromhex(v))
                               for k, v in entry.items() if k != 'orig'}
                    encoded['orig'] = [compress(original, bytes.fromhex(v)) for v in entry['orig']]
                    encoded['source'] = digest(original)
                    entries[key] = encoded
            if name == 'client.json':
                for key, (original, final, jobs) in data['legacy'].items():
                    before, after = bytes.fromhex(original), bytes.fromhex(final)
                    data['legacy'][key] = (jobs, {
                        digest(before): [None, compress(before, after)],
                        digest(after): [compress(after, before), None],
                    })
            index[name] = data
    files[INDEX] = client.jsonbytes({'schema': 1, 'checks': checks, 'documents': index})
    for name, _ in CHANGED:
        del files[name]


def materialize(files, get):
    """Render exact release records in memory before Guardian can plan a write."""
    archive = json.loads(files.pop(INDEX))
    if archive['schema'] != 1:
        raise ValueError('Unsupported English client recipe version')
    with ExitStack() as stack:
        records = LocalRecords(get, stack)
        for name, field in CHANGED:
            data = archive['documents'][name]
            for relative, entries in data[field].items():
                for key, entry in entries.items():
                    original = records.head(relative, key, expected=entry['source'])
                    rendered = {'orig': [restore(original, v).hex() for v in entry['orig']],
                                'final': restore(original, entry['final']).hex()}
                    if 'basic' in entry:
                        rendered['basic'] = restore(original, entry['basic']).hex()
                    entries[key] = rendered
            if name == 'client.json':
                for key, (jobs, choices) in data['legacy'].items():
                    original, (before, after) = records.legacy(key, choices)
                    data['legacy'][key] = [restore(original, before).hex(),
                                           restore(original, after).hex(), jobs]
            # Older builders didn't serialize item-entry keys in a consistent order.
            # Verify the normalized data before returning the familiar private-payload shape.
            if document_hash(data) != archive['checks'][name]:
                raise ValueError(f'The local English client edits failed verification for {name}.')
            files[name] = client.jsonbytes(data)
