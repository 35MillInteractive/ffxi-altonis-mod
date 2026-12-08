"""Run with Houdini's hython, or from an empty Houdini Python Shell."""

from pathlib import Path

import hou


PALETTE = {
    "limestone": (0.57, 0.55, 0.48),
    "cut_stone": (0.71, 0.68, 0.60),
    "oak": (0.43, 0.27, 0.16),
    "dark_oak": (0.29, 0.17, 0.10),
    "iron": (0.16, 0.19, 0.20),
    "plaza_paving": (0.63, 0.57, 0.49),
    "lower_seawall": (0.33, 0.40, 0.39),
    "soil": (0.28, 0.21, 0.14),
    "hedge": (0.24, 0.37, 0.20),
    "young_hedge": (0.32, 0.45, 0.23),
    "harbor_water": (0.15, 0.39, 0.43),
}


def pier_parts():
    """Box bounds in metres. Y is up, +Z points out to sea."""
    for i in range(8):
        z = i * 0.36
        top = round(1.60 - (i + 1) * 0.16, 2)
        yield (f"stair_{i + 1:02}", "cut_stone", (-1.6, -1, z), (1.6, top, z + 0.36))
        for edge, x in (("port", -1.89), ("starboard", 1.61)):
            yield (f"{edge}_curb_{i + 1:02}", "limestone",
                   (x, -1, z), (x + 0.28, top + 0.22, z + 0.36))

    yield ("pier_header", "dark_oak", (-1.8, 0.0, 2.88), (1.8, 0.32, 3.24))
    for i in range(24):
        z = 3.24 + i * 0.36
        wood = "dark_oak" if i % 5 == 2 else "oak"
        yield (f"deck_plank_{i + 1:02}", wood, (-1.8, 0.12, z), (1.8, 0.32, z + 0.354))
    for edge, x in (("port", -1.61), ("starboard", 1.41)):
        yield (f"{edge}_stringer", "dark_oak", (x, -0.19, 3.05), (x + 0.20, 0.12, 11.88))
        for i, z in enumerate((3.35, 5.9, 8.5, 11.53), 1):
            yield (f"{edge}_pile_{i:02}", "dark_oak", (x - 0.065, -2.35, z - 0.16),
                   (x + 0.265, 0.76, z + 0.16))
            yield (f"{edge}_pile_cap_{i:02}", "iron", (x - 0.085, 0.73, z - 0.18),
                   (x + 0.285, 0.82, z + 0.18))
    for i, z in enumerate((3.35, 5.9, 8.5, 11.53), 1):
        yield (f"crossbeam_{i:02}", "dark_oak", (-1.75, -0.48, z - 0.13),
               (1.75, -0.19, z + 0.13))


def plaza_structure():
    """The harbor stair opening is the only exit from the plaza."""
    yield "plaza_foundation", "plaza_paving", (-8, -1.2, -14), (8, 1.60, 0)
    for name, x0, z0, x1, z1 in (
        ("rear", -8, -14, 8, -13.35),
        ("west", -8, -13.35, -7.35, 0),
        ("east", 7.35, -13.35, 8, 0),
        ("harbor_west", -7.35, -0.65, -1.95, 0),
        ("harbor_east", 1.95, -0.65, 7.35, 0),
    ):
        yield f"wall_{name}", "limestone", (x0, 1.60, z0), (x1, 4.95, z1)

    for edge, x in (("west", -2.25), ("east", 2.25)):
        yield f"stair_gate_pier_{edge}", "cut_stone", (x - 0.29, 1.60, -0.82), (x + 0.29, 5.35, 0.08)

    for edge, x in (("west", -5.25), ("east", 5.25)):
        for row, z in enumerate((-3.9, -9.65), 1):
            yield (f"planter_{edge}_{row}", "cut_stone", (x - 1.30, 1.60, z - 1.8),
                   (x + 1.30, 2.05, z + 1.8))


def plaza_details():
    for name, _, lower, upper in plaza_structure():
        x0, _, z0 = lower
        x1, top, z1 = upper
        if name.startswith("wall_"):
            yield f"{name}_coping", "cut_stone", (x0 - 0.07, top, z0 - 0.07), (x1 + 0.07, top + 0.18, z1 + 0.07)
            for y in (2.04, 3.62):
                tag = int(y * 100)
                yield (f"{name}_course_{tag}", "cut_stone", (x0 - 0.03, y, z0 - 0.03),
                       (x1 + 0.03, y + 0.09, z1 + 0.03))
        elif name.startswith("planter_"):
            yield f"{name}_soil", "soil", (x0 + 0.12, top, z0 + 0.12), (x1 - 0.12, top + 0.025, z1 - 0.12)
            for i, tone in enumerate(("hedge", "young_hedge", "hedge")):
                z = z0 + 0.30 + i
                yield (f"{name}_hedge_{i + 1}", tone, (x0 + 0.35, top + 0.025, z),
                       (x1 - 0.35, top + (0.85 if i == 1 else 0.67), z + 0.91))
    yield "west_seawall_watermark", "lower_seawall", (-8, -0.36, 0), (-1.95, 0.16, 0.035)
    yield "east_seawall_watermark", "lower_seawall", (1.95, -0.36, 0), (8, 0.16, 0.035)


def add_box(parent, name, lower, upper, tint):
    box = parent.createNode("box", name)
    box.parmTuple("size").set(tuple(b - a for a, b in zip(lower, upper)))
    box.parmTuple("t").set(tuple((a + b) / 2 for a, b in zip(lower, upper)))
    uv = parent.createNode("texture", name + "_uv")
    uv.setInput(0, box)
    # Box also works as a simple material preview in Houdini through Cd.
    color = parent.createNode("color", name + "_color")
    color.setInput(0, uv)
    color.parmTuple("color").set(tint)
    return color


def add_finished_part(parent, part, shaders):
    name, group, lower, upper = part
    color = add_box(parent, name, lower, upper, PALETTE[group])
    material = parent.createNode("material", name + "_material")
    material.setInput(0, color)
    material.parm("shop_materialpath1").set(shaders[group].path())
    return material


def configure_export(parent, mesh, name, filename):
    export_mesh = parent.createNode("attribdelete", "REMOVE_VIEWPORT_COLOR")
    export_mesh.setInput(0, mesh)
    export_mesh.parm("ptdel").set("Cd")
    rop = hou.node("/out").createNode("gltf", name)
    rop.parm("file").set("$HIP/" + filename)
    rop.parm("usesoppath").set(1)
    rop.parm("soppath").set(export_mesh.path())
    return rop


def build(output_dir):
    if any(hou.node(path) is not None for path in ("/obj/Altonis_Pier", "/mat/Altonis_oak")):
        raise RuntimeError("Open a clean Houdini scene before running the builder.")
    root = hou.node("/obj").createNode("geo", "Altonis_Pier")
    merge = root.createNode("merge", "PIER_MESH")
    shaders = {}
    for group, tint in PALETTE.items():
        shader = hou.node("/mat").createNode("principledshader::2.0", "Altonis_" + group)
        shader.parmTuple("basecolor").set(tint)
        shaders[group] = shader

    for name, components in (("PIER", pier_parts()), ("PLAZA", (*plaza_structure(), *plaza_details()))):
        section = root.createNode("merge", name)
        for part in components:
            section.setNextInput(add_finished_part(root, part, shaders))
        merge.setNextInput(section)

    # Keep water out of collision and bridge the plank gaps with one walking surface.
    collision = root.createNode("merge", "COLLISION_GUIDE")
    solid_parts = list(plaza_structure())
    solid_parts.extend(part for part in pier_parts() if part[0].startswith("stair_") or "_curb_" in part[0])
    for name, _, lower, upper in solid_parts:
        collision.setNextInput(add_box(root, name + "_proxy", lower, upper, (0.25, 0.65, 0.7)))
    collision.setNextInput(add_box(root, "continuous_deck_proxy", (-1.8, 0.08, 2.88),
                                   (1.8, 0.32, 11.88), (0.25, 0.65, 0.7)))
    mesh = root.createNode("null", "OUT_PIER")
    mesh.setInput(0, merge)
    mesh.setDisplayFlag(True)
    mesh.setRenderFlag(True)
    pier_export = configure_export(root, mesh, "EXPORT_ALTONIS_PIER", "Altonis_Pier.glb")

    water_root = hou.node("/obj").createNode("geo", "Harbor_Waterline")
    water = add_finished_part(water_root, ("still_water_at_Y0", "harbor_water",
                              (-24, -0.025, 0.035), (32, 0, 40)), shaders)
    water.setDisplayFlag(True)
    water.setRenderFlag(True)
    water_export = configure_export(water_root, water, "EXPORT_WATER_REFERENCE", "Altonis_Waterline.glb")

    # Suggested berth on the east side. Hidden guide with no export or collision.
    berth = hou.node("/obj").createNode("geo", "Ferry_Berth_Guide")
    hull_space = add_box(berth, "reserved_hull_space", (2.05, 0, 2.2),
                         (7.55, 1.6, 15.2), (0.92, 0.68, 0.24))
    gangway = add_box(berth, "gangway_between_piles", (1.18, 0.30, 6.60),
                      (2.25, 0.36, 7.80), (0.92, 0.68, 0.24))
    approach = add_box(berth, "seaward_approach", (2.05, 0, 15.2),
                       (7.55, 0.10, 40), (0.92, 0.68, 0.24))
    guides = berth.createNode("merge", "BERTH_AND_APPROACH")
    for guide in (hull_space, gangway, approach):
        guides.setNextInput(guide)
    guides.setDisplayFlag(True)
    berth.setDisplayFlag(False)

    root.layoutChildren()
    water_root.layoutChildren()
    berth.layoutChildren()
    hou.node("/obj").layoutChildren()
    root.setSelected(True, clear_all_selected=True)

    for node in (mesh, collision, water, guides):
        node.cook(force=True)
        if node.errors() or len(node.geometry().prims()) == 0:
            raise RuntimeError(f"{node.path()} failed to cook: {node.errors()}")
        print(node.path(), node.geometry().boundingBox(), len(node.geometry().prims()), flush=True)

    hou.hipFile.save(str(output_dir / "Altonis_Pier.hip"))
    pier_export.render()
    water_export.render()


if __name__ == "__main__":
    build(Path(__file__).resolve().parent)
