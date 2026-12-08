"""Render guide icons from the player's locally installed English item tables."""
from base64 import b64encode
from hashlib import sha256
import json
import os
from pathlib import Path
import struct
from tempfile import NamedTemporaryFile
import zlib

from . import patch_client as client, safety


SCRIPT = 'local-item-icons.js'
TABLES = [(0, 4095, 'ROM/118/106.DAT'), (4096, 10239, client.SCROLL), *client.GEAR]
ICON_LEN = 0x839


def chunk(tag, data):
    return struct.pack('>I', len(data)) + tag + data + struct.pack('>I', zlib.crc32(tag + data))


def icon(record):
    """Decode the game's bottom-up 32 × 32 indexed DIB to PNG."""
    pos = client.HEAD
    if len(record) < pos + ICON_LEN + 4:
        raise ValueError('Incomplete item record')
    size, kind = struct.unpack_from('<IB', record, pos)
    dib = pos + 21
    header = struct.unpack_from('<IiiHHI', record, dib)
    if (size, kind, header) != (ICON_LEN, 0x91, (40, 32, 32, 1, 8, 0)):
        raise ValueError('Unrecognized item icon layout')
    start = dib + 40
    palette = list(struct.iter_unpack('BBBB', record[start:start + 1024]))
    indices = record[start + 1024:start + 2048]
    used = {}
    rows = bytearray()
    for y in reversed(range(32)):
        rows.append(0)
        for index in indices[32 * y:32 * (y + 1)]:
            b, g, r, a = palette[index]
            rgba = (r, g, b, min(255, 2 * a))
            rows.append(used.setdefault(rgba, len(used)))
    if not any(c[3] for c in used):
        raise ValueError('Empty item icon')
    colors = bytes(channel for rgba in used for channel in rgba[:3])
    alpha = bytes(c[3] for c in used).rstrip(b'\xff')
    return (b'\x89PNG\r\n\x1a\n'
            + chunk(b'IHDR', struct.pack('>IIBBBBB', 32, 32, 8, 3, 0, 0, 0))
            + chunk(b'PLTE', colors)
            + (chunk(b'tRNS', alpha) if alpha else b'')
            + chunk(b'IDAT', zlib.compress(rows, 9))
            + chunk(b'IEND', b''))


def signature(sources):
    return sha256(repr([(str(path), info.st_size, info.st_mtime_ns)
                        for _, _, path in sources for info in (path.stat(),)]).encode()).hexdigest()


def extract(sources):
    entries, pictures, decoded = {}, {}, {}
    for first, last, path in sources:
        with path.open('rb') as stream:
            for item in range(first, last + 1):
                row = stream.read(client.SIZE)
                if len(row) != client.SIZE:
                    break
                if int.from_bytes(row[:4].translate(client.ROT[5]), 'little') != item or not item:
                    continue
                # Ignore the texture label, which can differ between identical icons.
                start = client.HEAD
                key = row[start:start+5] + row[start+21:start+4+ICON_LEN]
                if key not in decoded:
                    try:
                        pixels = icon(row.translate(client.ROT[5]))
                        decoded[key] = pictures.setdefault(pixels, len(pictures))
                    except ValueError:
                        decoded[key] = None
                index = decoded[key]
                if index is not None:
                    entries[item] = index
    return entries, pictures


def build(root, guides):
    # The client is read only. Server and database availability are irrelevant to the guides.
    if not root.is_absolute() or root.resolve() != root or not safety._local(root):
        raise ValueError('Select an initialized local Forever folder to load item icons.')
    safety._check_path(guides)
    sources = []
    for first, last, rel in TABLES:
        path = root / client.GAME / rel
        safety._check_path(path)
        if path.is_file():
            sources.append((first, last, path))
    if not sources:
        raise ValueError('No English item tables found. Initialize Forever with Play and choose its folder in Settings.')
    version = signature(sources)
    output = guides / SCRIPT
    safety._check_path(output)
    header = '// Local item icons v1 ' + version + ' '
    if output.is_file():
        with output.open('rb') as stream:
            first_line = stream.readline(160).decode('ascii', errors='replace')
        if first_line.startswith(header) and first_line[len(header):].strip().isdigit():
            return dict(count=int(first_line[len(header):]), cached=True)
    entries, pictures = extract(sources)
    if not entries:
        raise ValueError('No supported item icons found in this client. Check that Forever is using its English game files.')
    if version != signature(sources):
        raise ValueError('Forever changed its item files while the guide loaded. Open the guide again to retry.')
    images = ['data:image/png;base64,' + b64encode(img).decode('ascii') for img in pictures]
    packed = lambda value: json.dumps(value, separators=(',', ':'))
    script = (header + str(len(entries)) + '\n(() => {\nconst images=' + packed(images)
              + ';\nconst items=' + packed(entries) + ';\nconst fallback=window.itemIcon;\n'
              + "window.itemIcon=id=>images[items[Number(id)]] || fallback?.(id) || '';\n})();\n")
    stream = NamedTemporaryFile(dir=guides, prefix='.guide-icons-', delete=False)
    temp = Path(stream.name)
    try:
        with stream:
            stream.write(script.encode())
        os.replace(temp, output)
    finally:
        temp.unlink(missing_ok=True)
    return dict(count=len(entries), cached=False)
