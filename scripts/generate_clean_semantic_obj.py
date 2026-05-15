from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path
import math


ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "Assets" / "generated_3d"

WALL_H = 2.8
WALL_T = 0.16
FLOOR_T = 0.035
DOOR_H = 2.08
DOOR_T = 0.055
WINDOW_BOTTOM = 0.86
WINDOW_H = 1.08


@dataclass(frozen=True)
class MatBox:
    mat: str
    name: str
    x: float
    y: float
    z: float
    sx: float
    sy: float
    sz: float
    yaw: float = 0.0


class Obj:
    def __init__(self) -> None:
        self.lines: list[str] = []
        self.vertices: list[tuple[float, float, float]] = []
        self.current_mat = ""

    def v(self, x: float, y: float, z: float) -> int:
        self.vertices.append((x, y, z))
        return len(self.vertices)

    def use(self, mat: str) -> None:
        if mat != self.current_mat:
            self.lines.append(f"usemtl {mat}\n")
            self.current_mat = mat

    def face(self, mat: str, ids: list[int]) -> None:
        self.use(mat)
        self.lines.append("f " + " ".join(str(i) for i in ids) + "\n")

    def box(self, b: MatBox) -> None:
        c = math.cos(math.radians(b.yaw))
        s = math.sin(math.radians(b.yaw))
        hx, hy, hz = b.sx / 2.0, b.sy / 2.0, b.sz / 2.0
        local = [
            (-hx, -hy, -hz), (hx, -hy, -hz), (hx, -hy, hz), (-hx, -hy, hz),
            (-hx, hy, -hz), (hx, hy, -hz), (hx, hy, hz), (-hx, hy, hz),
        ]
        ids: list[int] = []
        for lx, ly, lz in local:
            x = b.x + lx * c - lz * s
            z = b.z + lx * s + lz * c
            ids.append(self.v(x, b.y + ly, z))

        # Winding chosen for outward normals in Unity.
        for q in ([0, 3, 2, 1], [4, 5, 6, 7], [0, 1, 5, 4], [1, 2, 6, 5], [2, 3, 7, 6], [3, 0, 4, 7]):
            self.face(b.mat, [ids[i] for i in q])

    def arc(self, mat: str, name: str, x: float, z: float, radius: float, yaw: float) -> None:
        self.lines.append(f"o {safe_name(name)}\n")
        self.use(mat)
        c = math.cos(math.radians(yaw))
        s = math.sin(math.radians(yaw))
        ids = []
        for i in range(20):
            a = math.radians(90.0 * i / 19.0)
            lx = math.cos(a) * radius
            lz = math.sin(a) * radius
            ids.append(self.v(x + lx * c - lz * s, 0.055, z + lx * s + lz * c))
        self.lines.append("l " + " ".join(str(i) for i in ids) + "\n")

    def write(self, path: Path, mtl_name: str) -> None:
        out = [f"mtllib {mtl_name}\n"]
        for x, y, z in self.vertices:
            out.append(f"v {x:.5f} {y:.5f} {z:.5f}\n")
        out.extend(self.lines)
        path.write_text("".join(out), encoding="utf-8")


def safe_name(name: str) -> str:
    return "".join(ch if ch.isalnum() else "_" for ch in name).strip("_")


def floor(name: str, x0: float, z0: float, x1: float, z1: float, mat: str = "floor") -> MatBox:
    return MatBox(mat, name, (x0 + x1) / 2.0, -FLOOR_T / 2.0, (z0 + z1) / 2.0, abs(x1 - x0), FLOOR_T, abs(z1 - z0))


def hwall(name: str, x0: float, x1: float, z: float, mat: str = "wall") -> MatBox:
    return MatBox(mat, name, (x0 + x1) / 2.0, WALL_H / 2.0, z, abs(x1 - x0), WALL_H, WALL_T)


def vwall(name: str, x: float, z0: float, z1: float, mat: str = "wall") -> MatBox:
    return MatBox(mat, name, x, WALL_H / 2.0, (z0 + z1) / 2.0, WALL_T, WALL_H, abs(z1 - z0))


def door(name: str, x: float, z: float, width: float, yaw: float) -> MatBox:
    if yaw == 0:
        return MatBox("door", name, x, DOOR_H / 2.0, z, width, DOOR_H, DOOR_T)
    return MatBox("door", name, x, DOOR_H / 2.0, z, DOOR_T, DOOR_H, width)


def window(name: str, x: float, z: float, width: float, yaw: float) -> list[MatBox]:
    if yaw == 0:
        glass = MatBox("window", name + " glass", x, WINDOW_BOTTOM + WINDOW_H / 2.0, z, width, WINDOW_H, 0.045)
        low = MatBox("frame", name + " lower frame", x, WINDOW_BOTTOM, z, width + 0.10, 0.06, 0.075)
        high = MatBox("frame", name + " upper frame", x, WINDOW_BOTTOM + WINDOW_H, z, width + 0.10, 0.06, 0.075)
        mid = MatBox("frame", name + " center mullion", x, WINDOW_BOTTOM + WINDOW_H / 2.0, z, 0.055, WINDOW_H, 0.075)
    else:
        glass = MatBox("window", name + " glass", x, WINDOW_BOTTOM + WINDOW_H / 2.0, z, 0.045, WINDOW_H, width)
        low = MatBox("frame", name + " lower frame", x, WINDOW_BOTTOM, z, 0.075, 0.06, width + 0.10)
        high = MatBox("frame", name + " upper frame", x, WINDOW_BOTTOM + WINDOW_H, z, 0.075, 0.06, width + 0.10)
        mid = MatBox("frame", name + " center mullion", x, WINDOW_BOTTOM + WINDOW_H / 2.0, z, 0.075, WINDOW_H, 0.055)
    return [glass, low, high, mid]


def boxes() -> tuple[list[MatBox], list[tuple[str, float, float, float, float]]]:
    floor_boxes = [
        floor("Kitchen floor", 1.46, 1.68, 3.78, 3.65),
        floor("Bathroom floor", 3.78, 1.77, 4.99, 3.65, "wet_floor"),
        floor("North bedroom floor", 4.59, 0.24, 6.54, 2.17),
        floor("Living dining floor", 0.25, 3.65, 7.52, 6.37),
        floor("South bedroom floor", 2.79, 4.63, 4.99, 6.79),
        floor("West balcony floor", 0.25, 6.37, 2.79, 6.97),
        floor("South balcony entry floor", 4.99, 6.79, 7.52, 7.67),
    ]

    wall_boxes = [
        hwall("North exterior left", 3.77, 4.75, 0.33, "exterior_wall"),
        hwall("North bedroom window gap left wall", 6.05, 6.63, 0.33, "exterior_wall"),
        vwall("North partition", 4.63, 0.24, 1.03),
        vwall("North east exterior", 6.54, 0.24, 2.27, "exterior_wall"),
        hwall("Entry top wall left of door", 6.45, 6.76, 1.51, "exterior_wall"),
        hwall("Entry top wall right of door", 7.34, 7.72, 1.51, "exterior_wall"),
        vwall("East exterior upper", 7.61, 1.43, 2.10, "exterior_wall"),
        vwall("East exterior between windows", 7.61, 3.30, 4.62, "exterior_wall"),
        vwall("East exterior lower", 7.61, 6.18, 7.85, "exterior_wall"),
        hwall("Kitchen north wall left", 1.46, 1.82, 1.77, "exterior_wall"),
        hwall("Kitchen exterior window gap right wall", 3.05, 4.11, 1.77, "exterior_wall"),
        hwall("Bathroom top wall", 4.47, 5.10, 1.82),
        hwall("North room lower wall", 5.77, 6.54, 2.22),
        vwall("Kitchen left wall upper", 1.55, 1.68, 2.05),
        vwall("Kitchen left wall lower", 1.55, 3.22, 3.83),
        vwall("Kitchen right wall", 3.82, 1.77, 3.83),
        vwall("Bathroom right wall", 5.04, 1.77, 3.83),
        hwall("Living upper west wall", 0.16, 2.55, 3.73),
        hwall("Living upper wall after bathroom door", 3.35, 5.10, 3.73),
        hwall("Bedroom upper wall left of door", 3.53, 3.80, 4.67),
        hwall("Bedroom upper wall right of door", 4.65, 5.10, 4.67),
        vwall("West exterior upper", 0.25, 3.65, 4.50, "exterior_wall"),
        vwall("West exterior lower", 0.25, 5.90, 6.55, "exterior_wall"),
        vwall("South bedroom west wall", 2.79, 4.57, 6.97),
        vwall("South bedroom east wall upper", 4.99, 4.63, 5.60),
        vwall("South bedroom east wall lower", 4.99, 6.40, 7.85),
        hwall("West balcony lower left", 0.16, 0.82, 6.45, "exterior_wall"),
        hwall("West balcony lower right", 1.87, 2.89, 6.45, "exterior_wall"),
        hwall("Bedroom lower wall left", 2.70, 3.35, 6.87),
        hwall("Bedroom lower wall right", 4.45, 5.10, 6.87),
        hwall("South exterior left", 4.90, 5.48, 7.75, "exterior_wall"),
        hwall("South exterior right", 7.02, 7.72, 7.75, "exterior_wall"),
    ]

    door_boxes = [
        door("Entry door", 7.05, 1.51, 0.62, 0),
        door("Kitchen door", 1.55, 2.64, 1.04, 90),
        door("Bathroom door", 2.95, 3.73, 0.78, 0),
        door("North bedroom door", 4.72, 3.83, 0.78, 0),
        door("South bedroom door", 4.99, 4.25, 0.82, 90),
        door("West balcony sliding door", 1.35, 6.45, 1.05, 0),
        door("South balcony sliding door", 3.90, 6.87, 0.96, 0),
    ]

    window_boxes: list[MatBox] = []
    for args in [
        ("North bedroom window", 5.38, 0.33, 1.30, 0),
        ("Kitchen exterior window", 2.42, 1.77, 1.25, 0),
        ("East upper window", 7.61, 2.70, 1.20, 90),
        ("East living window", 7.61, 5.40, 1.55, 90),
        ("West living window", 0.25, 5.20, 1.30, 90),
        ("South wide window", 6.25, 7.75, 1.45, 0),
    ]:
        window_boxes.extend(window(*args))

    arcs = [
        ("Entry door swing", 6.74, 1.51, 0.62, 0),
        ("Kitchen door swing", 1.55, 2.12, 1.04, 90),
        ("Bathroom door swing", 2.56, 3.73, 0.78, 0),
        ("North bedroom door swing", 4.33, 3.83, 0.78, 0),
        ("South bedroom door swing", 4.99, 3.84, 0.82, 90),
    ]

    return floor_boxes + wall_boxes + door_boxes + window_boxes, arcs


def write_mtl(path: Path) -> None:
    path.write_text(
        "newmtl floor\nKd 0.78 0.76 0.70\nKs 0.03 0.03 0.03\n\n"
        "newmtl wet_floor\nKd 0.62 0.72 0.76\nKs 0.04 0.04 0.04\n\n"
        "newmtl wall\nKd 0.86 0.84 0.78\nKs 0.05 0.05 0.05\n\n"
        "newmtl exterior_wall\nKd 0.74 0.72 0.66\nKs 0.05 0.05 0.05\n\n"
        "newmtl door\nKd 0.50 0.30 0.16\nKs 0.08 0.06 0.04\n\n"
        "newmtl window\nKd 0.25 0.62 0.86\nd 0.55\nTr 0.45\nKs 0.15 0.20 0.25\n\n"
        "newmtl frame\nKd 0.12 0.12 0.11\nKs 0.06 0.06 0.06\n",
        encoding="utf-8",
    )


def generate(obj_name: str, mtl_name: str) -> None:
    obj = Obj()
    model_boxes, arcs = boxes()
    for b in model_boxes:
        obj.lines.append(f"o {safe_name(b.name)}\n")
        obj.box(b)
    for name, x, z, radius, yaw in arcs:
        obj.arc("frame", name, x, z, radius, yaw)
    write_mtl(OUT / mtl_name)
    obj.write(OUT / obj_name, mtl_name)


def main() -> None:
    generate("floorplan_rough_3d.obj", "floorplan_rough_3d.mtl")
    generate("huang_home_clean_semantic.obj", "huang_home_clean_semantic.mtl")
    generate("huang_home_enhanced.obj", "huang_home_enhanced.mtl")
    print("wrote clean semantic OBJ files in", OUT)


if __name__ == "__main__":
    main()
