"""Build an editable Altonis ferry in a copy of the harbor scene."""

import math
import struct
import zlib
from pathlib import Path

import hou

from build_pier import PALETTE, add_finished_part, configure_export


COLORS = {
    "ivory": (0.90, 0.86, 0.73),
    "white": (0.97, 0.95, 0.86),
    "gold": (0.79, 0.55, 0.19),
    "bright_gold": (0.95, 0.73, 0.31),
    "teak": (0.63, 0.41, 0.23),
    "deck_planks": (0.63, 0.41, 0.23),
    "glass": (0.13, 0.25, 0.30),
    "copper": (0.37, 0.31, 0.24),
    "lantern_glass": (1.0, 0.79, 0.40),
}

BERTH = (4.8, 0.0, 8.5)
ATLAS_NAME = "Altonis_Ferry_Atlas.png"
# Z stations from stern to bow and the half beam at each station.
STATIONS = [
    (-6.25, 1.30), (-5.7, 2.15), (-4.55, 2.50), (-3.45, 2.65),
    (1.90, 2.65), (3.25, 2.42), (4.50, 1.92), (5.62, 1.15), (6.55, 0.04),
]


def hull_band(parent, name, low, high, shader, tint, cap_top=False, cap_bottom=False):
    """Loft one strip of the hull from corresponding points on two rings."""
    outline = [(x, z) for z, x in STATIONS]
    outline.extend((-x, z) for z, x in reversed(STATIONS))
    shell = parent.createNode("python", name)
    shell.parm("python").set(f'''
import hou
geo = hou.pwd().geometry()
outline = {outline!r}
low, high = {low!r}, {high!r}
count = len(outline)
material = geo.addAttrib(hou.attribType.Prim, "shop_materialpath", "")
color = geo.addAttrib(hou.attribType.Point, "Cd", (1.0, 1.0, 1.0))
uv = geo.addAttrib(hou.attribType.Vertex, "uv", (0.0, 0.0, 0.0))
for y, width, length in (low, high):
    for x, z in outline:
        p = geo.createPoint()
        p.setPosition((x * width, y, z * length))
        p.setAttribValue(color, {tint!r})
points = geo.points()

def face(indices, uvs):
    poly = geo.createPolygon()
    poly.setAttribValue(material, {shader.path()!r})
    for index, uvw in reversed(tuple(zip(indices, uvs))):
        poly.addVertex(points[index]).setAttribValue(uv, uvw)

for i in range(count):
    j = (i + 1) % count
    u0, u1 = i / count, (i + 1) / count
    face((i, i + count, j + count, j),
         ((u0, 0.0, 0.0), (u0, 1.0, 0.0), (u1, 1.0, 0.0), (u1, 0.0, 0.0)))

for cap, indices in (({cap_top!r}, reversed(range(count, 2 * count))),
                     ({cap_bottom!r}, range(count))):
    if cap:
        indices = list(indices)
        face(indices, [((points[i].position()[0] + 2.65)/5.3,
                        (points[i].position()[2] + 6.25)/12.8, 0.0) for i in indices])
''')
    return shell


def deck_surface(parent, shader):
    node = parent.createNode("python", "continuous_plank_deck")
    node.parm("python").set(f'''
import math
import hou
geo = hou.pwd().geometry()
stations = {STATIONS!r}
uv = geo.addAttrib(hou.attribType.Vertex, "uv", (0.0, 0.0, 0.0))
mat = geo.addAttrib(hou.attribType.Prim, "shop_materialpath", "")
color = geo.addAttrib(hou.attribType.Point, "Cd", (1.0, 1.0, 1.0))
for (z0, w0), (z1, w1) in zip(stations, stations[1:]):
    count = math.ceil((z1 - z0) / 1.35)
    for i in range(count):
        z_a, z_b = (z0 + (z1 - z0) * j / count for j in (i, i + 1))
        w_a, w_b = (w0 + (w1 - w0) * j / count for j in (i, i + 1))
        quad = geo.createPolygon()
        quad.setAttribValue(mat, {shader.path()!r})
        for x, z, u, v in ((-w_a, z_a, 0, 0), (w_a, z_a, 1, 0),
                           (w_b, z_b, 1, 1), (-w_b, z_b, 0, 1)):
            pt = geo.createPoint()
            pt.setPosition((x, 0.47, z))
            pt.setAttribValue(color, {COLORS["deck_planks"]!r})
            quad.addVertex(pt).setAttribValue(uv, (float(u), float(v), 0.0))
''')
    return node


def wheel_parts(parent, shaders):
    """Separate rim geometry so the helm wheel can become an interactive prop."""
    center_y, center_z = 1.57, 2.13
    ring = parent.createNode("python", "wheel_wooden_rim")
    ring.parm("python").set(f'''
import math
import hou
geo = hou.pwd().geometry()
mat = geo.addAttrib(hou.attribType.Prim, "shop_materialpath", "")
color = geo.addAttrib(hou.attribType.Point, "Cd", (1.0, 1.0, 1.0))
points = []
for i in range(12):
    angle = math.tau * i / 12
    for q in range(4):
        cross_angle = math.tau * q / 4
        radius = 0.38 + 0.043 * math.cos(cross_angle)
        pt = geo.createPoint()
        pt.setPosition((radius * math.cos(angle), {center_y} + radius * math.sin(angle),
                        {center_z} + 0.043 * math.sin(cross_angle)))
        pt.setAttribValue(color, {COLORS["teak"]!r})
        points.append(pt)
for i in range(12):
    for q in range(4):
        nxt, cross_next = (i + 1) % 12, (q + 1) % 4
        face = geo.createPolygon()
        face.setAttribValue(mat, {shaders["teak"].path()!r})
        for j in (i*4+q, i*4+cross_next, nxt*4+cross_next, nxt*4+q):
            face.addVertex(points[j])
''')
    yield ring
    for i in range(3):
        name = f"wheel_spokes_{i + 1}"
        yield add_finished_part(parent, (name, "bright_gold", (-0.024, center_y - 0.43, center_z - 0.021),
                                          (0.024, center_y + 0.43, center_z + 0.021)), shaders)
        parent.node(name).parm("rz").set(i * 60)
    for name, color, lower, upper in (
        ("wheel_hub", "gold", (-0.105, 1.465, 2.065), (0.105, 1.675, 2.22)),
        ("wheel_axle", "teak", (-0.052, 1.518, 2.16), (0.052, 1.622, 2.39)),
        ("helm_pedestal", "ivory", (-0.15, 0.47, 2.35), (0.15, 1.65, 2.56)),
        ("helm_pedestal_trim", "gold", (-0.19, 0.47, 2.31), (0.19, 0.59, 2.60)),
    ):
        yield add_finished_part(parent, (name, color, lower, upper), shaders)


def beam(parent, name, color, start, end, width, height, shaders):
    ax, y, az = start
    bx, _, bz = end
    length = math.hypot(bx - ax, bz - az)
    x, z = (ax + bx) / 2, (az + bz) / 2
    material = add_finished_part(parent, (name, color, (x - width / 2, y - height / 2, z - length / 2),
                                          (x + width / 2, y + height / 2, z + length / 2)), shaders)
    parent.node(name).parm("ry").set(math.degrees(math.atan2(bx - ax, bz - az)))
    return material


def cabin_parts():
    yield "helm_roof_frieze", "gold", (-1.52, 2.67, -0.17), (1.52, 2.79, 3.29)
    yield "helm_roof", "white", (-1.48, 2.79, -0.13), (1.48, 2.93, 3.25)
    yield "roof_lantern_body", "ivory", (-0.51, 2.93, 1.55), (0.51, 3.46, 2.58)
    yield "roof_lantern_glazing", "glass", (-0.52, 3.05, 1.62), (0.52, 3.35, 2.51)
    yield "roof_lantern_eaves", "bright_gold", (-0.62, 3.43, 1.47), (0.62, 3.53, 2.67)
    yield "roof_lantern_cap", "white", (-0.55, 3.53, 1.54), (0.55, 3.63, 2.60)
    yield "roof_finial", "bright_gold", (-0.075, 3.63, 2.00), (0.075, 3.88, 2.15)
    yield "stern_door_lintel", "gold", (-0.79, 2.59, -0.05), (0.79, 2.67, 0.15)
    yield "bow_window_sill", "ivory", (-1.36, 0.47, 2.94), (1.36, 1.36, 3.08)
    yield "bow_sill_trim", "gold", (-1.37, 1.36, 2.91), (1.37, 1.42, 3.13)
    yield "bow_window_header", "ivory", (-1.36, 2.43, 2.94), (1.36, 2.67, 3.08)
    for i, x in enumerate((-1.28, -0.45, 0.45, 1.28), 1):
        yield f"bow_window_mullion_{i}", "gold", (x - 0.08, 1.42, 2.93), (x + 0.08, 2.43, 3.10)
    for side, x0, x1, jamb0, jamb1 in (
        ("port", -1.36, -1.20, -0.76, -0.69), ("starboard", 1.20, 1.36, 0.69, 0.76),
    ):
        yield f"{side}_helm_sill", "ivory", (x0, 0.47, 0), (x1, 1.36, 3.08)
        yield f"{side}_helm_header", "ivory", (x0, 2.43, 0), (x1, 2.67, 3.08)
        for i, z in enumerate((0.08, 1.08, 2.06, 3.0), 1):
            yield f"{side}_helm_post_{i}", "gold", (x0, 1.36, z - 0.08), (x1, 2.43, z + 0.08)
        yield f"{side}_stern_wall", "ivory", (min(x0, jamb0), 0.47, 0), (max(x1, jamb1), 2.67, 0.15)
        yield f"{side}_door_jamb", "gold", (jamb0, 0.47, -0.05), (jamb1, 2.59, 0.17)


def lantern_parts():
    for i, x in enumerate((-1.87, 1.87), 1):
        z = -4.82
        yield f"stern_lantern_stand_{i}", "white", (x - 0.055, 0.47, z - 0.055), (x + 0.055, 1.28, z + 0.055)
        yield f"stern_lantern_sill_{i}", "copper", (x - 0.20, 1.25, z - 0.20), (x + 0.20, 1.32, z + 0.20)
        yield f"stern_lantern_glass_{i}", "lantern_glass", (x - 0.14, 1.32, z - 0.14), (x + 0.14, 1.64, z + 0.14)
        for j, (dx, dz) in enumerate(((-0.14, -0.14), (0.14, -0.14), (0.14, 0.14), (-0.14, 0.14)), 1):
            yield (f"stern_lantern_cage_{i}_{j}", "copper", (x + dx - 0.026, 1.30, z + dz - 0.026),
                   (x + dx + 0.026, 1.66, z + dz + 0.026))
        yield f"stern_lantern_eave_{i}", "gold", (x - 0.20, 1.63, z - 0.20), (x + 0.20, 1.69, z + 0.20)
        yield f"stern_lantern_roof_{i}", "copper", (x - 0.14, 1.69, z - 0.14), (x + 0.14, 1.76, z + 0.14)
        yield f"stern_lantern_finial_{i}", "bright_gold", (x - 0.039, 1.76, z - 0.039), (x + 0.039, 1.82, z + 0.039)


def write_atlas(path):
    """Write one 128 px RGB atlas with three-pixel edge padding per tile."""
    keys = tuple(COLORS)
    pixels = bytearray()
    for y in range(128):
        pixels.append(0)
        for x in range(128):
            tile = (3 - y // 32) * 4 + x // 32
            key = keys[tile] if tile < len(keys) else "ivory"
            u = min(28, max(3, x % 32))
            v = min(28, max(3, y % 32))
            grain = ((u * 11 + v * 7 + u * v * 3) % 9 - 4) / 250
            if key in ("deck_planks", "teak"):
                grain += ((v * 5) % 7 - 3) * 0.018
                if key == "deck_planks":
                    row = (v - 3) // 6
                    grain += (0.023, -0.025, 0.012, -0.045, 0)[row]
                    if (v - 3) % 6 == 0 and v != 3:
                        grain -= 0.17
                    if 3 < u < 28 and u in (9 + 5 * (row % 3), 22) and row % 2 == (u == 22):
                        grain -= 0.11
            elif key in ("gold", "bright_gold", "lantern_glass"):
                grain += 0.055 * (1 - abs(v - 13) / 16)
            rgb = [max(0, min(255, round(255 * (c ** 0.70 + grain)))) for c in COLORS[key]]
            pixels.extend(rgb)

    def chunk(tag, payload):
        return struct.pack(">I", len(payload)) + tag + payload + struct.pack(">I", zlib.crc32(tag + payload))

    path.write_bytes(b"\x89PNG\r\n\x1a\n" +
                     chunk(b"IHDR", struct.pack(">IIBBBBB", 128, 128, 8, 2, 0, 0, 0)) +
                     chunk(b"IDAT", zlib.compress(pixels, 9)) + chunk(b"IEND", b""))


def atlas_uvs(parent, source, atlas_shader):
    node = parent.createNode("python", "SHARED_ATLAS_UVS")
    node.setInput(0, source)
    node.parm("python").set(f'''
import hou
geo = hou.pwd().geometry()
keys = {tuple(COLORS)!r}
mat = geo.findPrimAttrib("shop_materialpath")
uv = geo.findVertexAttrib("uv") or geo.addAttrib(hou.attribType.Vertex, "uv", (0.0, 0.0, 0.0))
point_uv = geo.findPointAttrib("uv")
if point_uv:
    point_uv.destroy()
for prim in geo.prims():
    key = prim.attribValue(mat).split("/")[-1].removeprefix("Ferry_")
    index = keys.index(key)
    u_offset = (index % 4) * 32 + 3.5
    v_offset = (index // 4) * 32 + 3.5
    verts = prim.vertices()
    if key == "deck_planks":
        coords = [vert.attribValue(uv)[:2] for vert in verts]
    else:
        normal = prim.normal()
        axis = max(range(3), key=lambda i: abs(normal[i]))
        u_axis, v_axis = ((2, 1), (0, 2), (0, 1))[axis]
        projected = [(vert.point().position()[u_axis], vert.point().position()[v_axis]) for vert in verts]
        low = tuple(min(p[i] for p in projected) for i in (0, 1))
        span = tuple(max(max(p[i] for p in projected) - low[i], 0.0001) for i in (0, 1))
        coords = [(0.5 + (u - low[0]) / span[0] * 0.98 - 0.49,
                   0.5 + (v - low[1]) / span[1] * 0.98 - 0.49) for u, v in projected]
    for vert, (u, v) in zip(verts, coords):
        vert.setAttribValue(uv, ((u_offset+u*25)/128, (v_offset+v*25)/128, 0.0))
    prim.setAttribValue(mat, {atlas_shader.path()!r})
cd = geo.findPointAttrib("Cd")
if cd:
    cd.destroy()
''')
    node.setDisplayFlag(True)
    node.setRenderFlag(True)
    return node


def create_ferry(shaders, atlas_shader):
    ferry = hou.node("/obj").createNode("geo", "Altonis_Royal_Ferry")
    ferry.parmTuple("t").set(BERTH)
    merge = ferry.createNode("merge", "FERRY_PARTS")
    layers = [
        ("keel", "copper", (-1.14, 0.21, 0.78), (-0.53, 0.76, 0.93)),
        ("lower_hull", "copper", (-0.53, 0.76, 0.93), (0.015, 0.95, 0.98)),
        ("waterline_pinstripe", "gold", (0.015, 0.95, 0.98), (0.10, 0.97, 0.99)),
        ("ivory_freeboard", "ivory", (0.10, 0.97, 0.99), (0.40, 1.0, 1.0)),
        ("gold_sheer_trim", "bright_gold", (0.40, 1.0, 1.0), (0.47, 1.0, 1.0)),
    ]
    for i, (name, color, lo, hi) in enumerate(layers):
        merge.setNextInput(hull_band(ferry, name, lo, hi, shaders[color], COLORS[color], cap_bottom=i == 0))
    merge.setNextInput(deck_surface(ferry, shaders["deck_planks"]))
    for part in (*cabin_parts(), *lantern_parts()):
        merge.setNextInput(add_finished_part(ferry, part, shaders))
    for node in wheel_parts(ferry, shaders):
        merge.setNextInput(node)

    for side, sign in (("port", -1), ("starboard", 1)):
        route = [(1.23, -6.02), (2.10, -5.62), (2.46, -4.50), (2.58, -3.42),
                 (2.58, -1.99), (2.58, -0.52), (2.58, 1.87), (2.35, 3.24),
                 (1.85, 4.48), (1.08, 5.59), (0.04, 6.40)]
        for i, (x, z) in enumerate(route):
            x *= sign
            merge.setNextInput(add_finished_part(ferry, (f"{side}_stanchion_{i}", "white",
                                     (x - 0.045, 0.47, z - 0.045), (x + 0.045, 1.22, z + 0.045)), shaders))
            if i == 0 or (side == "port" and i == 5):
                continue
            from_x, from_z = route[i - 1]
            for level, y in (("top", 1.23), ("mid", 0.85)):
                merge.setNextInput(beam(ferry, f"{side}_rail_{i}_{level}", "gold",
                                        (from_x * sign, y, from_z), (x, y, z), 0.086, 0.07, shaders))
    for level, y in (("top", 1.23), ("mid", 0.85)):
        merge.setNextInput(beam(ferry, f"stern_rail_{level}", "gold",
                                (-1.23, y, -6.02), (1.23, y, -6.02), 0.086, 0.07, shaders))
    mesh = atlas_uvs(ferry, merge, atlas_shader)
    rop = configure_export(ferry, mesh, "EXPORT_ROYAL_FERRY", "Altonis_Royal_Ferry.glb")
    ferry.layoutChildren()
    return mesh, rop


def create_gangway(shaders, atlas_shader):
    ramp = hou.node("/obj").createNode("geo", "Ferry_Gangway")
    ramp.parmTuple("t").set((2.0, 0.41, 7.20))
    merge = ramp.createNode("merge", "GANGWAY")
    # Rise 14 cm from the pier end to the ferry end.
    tilt = math.degrees(math.atan2(0.14, 1.16))
    for name, color, lower, upper in (
        ("gangway_deck", "teak", (-0.62, -0.13, -0.58), (0.62, -0.02, 0.58)),
        ("gangway_trim_south", "gold", (-0.62, -0.10, -0.63), (0.62, 0.02, -0.55)),
        ("gangway_trim_north", "gold", (-0.62, -0.10, 0.55), (0.62, 0.02, 0.63)),
    ):
        material = add_finished_part(ramp, (name, color, lower, upper), shaders)
        merge.setNextInput(material)
    slope = ramp.createNode("xform", "DECK_RISE")
    slope.setInput(0, merge)
    slope.parm("rz").set(tilt)
    mesh = atlas_uvs(ramp, slope, atlas_shader)
    rop = configure_export(ramp, mesh, "EXPORT_FERRY_GANGWAY", "Altonis_Ferry_Gangway.glb")
    ramp.layoutChildren()
    return mesh, rop


def build(folder):
    hou.hipFile.load(str(folder / "Altonis_Pier.hip"), suppress_save_prompt=True)
    write_atlas(folder / ATLAS_NAME)
    PALETTE.update(COLORS)
    shaders = {}
    for color, rgb in COLORS.items():
        shader = hou.node("/mat").createNode("principledshader::2.0", "Ferry_" + color)
        shader.parmTuple("basecolor").set(rgb)
        shaders[color] = shader

    atlas_shader = hou.node("/mat").createNode("principledshader::2.0", "Royal_Ferry_Atlas")
    atlas_shader.parmTuple("basecolor").set((1, 1, 1))
    atlas_shader.parm("basecolor_useTexture").set(1)
    atlas_shader.parm("basecolor_texture").set("$HIP/" + ATLAS_NAME)
    results = [create_ferry(shaders, atlas_shader), create_gangway(shaders, atlas_shader)]
    for mesh, _ in results:
        mesh.cook(force=True)
        if mesh.errors() or not mesh.geometry().prims():
            raise RuntimeError(f"Failed to cook {mesh.path()}: {mesh.errors()}")
        print(mesh.path(), mesh.geometry().boundingBox(), len(mesh.geometry().prims()), flush=True)
    hou.node("/obj").layoutChildren()
    results[0][0].parent().setSelected(True, clear_all_selected=True)
    hou.hipFile.save(str(folder / "Altonis_Harbor_and_Ferry.hip"))
    for _, exporter in results:
        exporter.render()


if __name__ == "__main__":
    build(Path(__file__).resolve().parent)
