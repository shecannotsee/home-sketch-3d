from __future__ import annotations

from pathlib import Path

import cv2


ROOT = Path(__file__).resolve().parents[1]
ASSET = ROOT / "Assets" / "generated_3d"
MASK_PATH = ASSET / "wall_mask.png"

PLAN_WIDTH_M = 8.0
WALL_HEIGHT_M = 2.8
FLOOR_Y = -0.012


class Obj:
    def __init__(self) -> None:
        self.v: list[tuple[float, float, float]] = []
        self.vt: list[tuple[float, float]] = []
        self.faces: list[tuple[str, list[int], list[int] | None]] = []

    def vertex(self, x: float, y: float, z: float) -> int:
        self.v.append((x, y, z))
        return len(self.v)

    def uv(self, u: float, v: float) -> int:
        self.vt.append((u, v))
        return len(self.vt)

    def face(self, mat: str, vertices: list[int], uvs: list[int] | None = None) -> None:
        self.faces.append((mat, vertices, uvs))

    def box(self, mat: str, x: float, z: float, sx: float, sy: float, sz: float, yaw: float = 0.0, y0: float = 0.0) -> None:
        import math

        hx, hz = sx / 2.0, sz / 2.0
        y1 = y0 + sy
        corners = [(-hx, z - hz), (hx, z - hz), (hx, z + hz), (-hx, z + hz)]
        c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
        points = [(x + px * c - (pz - z) * s, px * s + pz * c - z * c + z) for px, pz in corners]
        ids = [
            self.vertex(points[0][0], y0, points[0][1]),
            self.vertex(points[1][0], y0, points[1][1]),
            self.vertex(points[2][0], y0, points[2][1]),
            self.vertex(points[3][0], y0, points[3][1]),
            self.vertex(points[0][0], y1, points[0][1]),
            self.vertex(points[1][0], y1, points[1][1]),
            self.vertex(points[2][0], y1, points[2][1]),
            self.vertex(points[3][0], y1, points[3][1]),
        ]
        for quad in ([0, 1, 2, 3], [4, 7, 6, 5], [0, 4, 5, 1], [1, 5, 6, 2], [2, 6, 7, 3], [3, 7, 4, 0]):
            self.face(mat, [ids[i] for i in quad])

    def floor(self, width: float, depth: float) -> None:
        # Clockwise from above so Unity sees the textured side from the room view.
        ids = [
            self.vertex(0.0, FLOOR_Y, 0.0),
            self.vertex(0.0, FLOOR_Y, depth),
            self.vertex(width, FLOOR_Y, depth),
            self.vertex(width, FLOOR_Y, 0.0),
        ]
        uvs = [self.uv(0.0, 1.0), self.uv(0.0, 0.0), self.uv(1.0, 0.0), self.uv(1.0, 1.0)]
        self.face("floorplan", ids, uvs)

    def write(self, path: Path) -> None:
        lines = ["mtllib huang_home_enhanced.mtl\n", "o huang_home_enhanced\n"]
        for x, y, z in self.v:
            lines.append(f"v {x:.5f} {y:.5f} {z:.5f}\n")
        for u, v in self.vt:
            lines.append(f"vt {u:.5f} {v:.5f}\n")
        current = None
        for mat, vertices, uvs in self.faces:
            if mat != current:
                lines.append(f"usemtl {mat}\n")
                current = mat
            if uvs:
                refs = [f"{vi}/{ti}" for vi, ti in zip(vertices, uvs)]
            else:
                refs = [str(vi) for vi in vertices]
            lines.append("f " + " ".join(refs) + "\n")
        path.write_text("".join(lines), encoding="utf-8")


def add_walls(obj: Obj, mask, scale: float) -> None:
    rows, cols = mask.shape
    for y in range(rows):
        xs = [i for i, value in enumerate(mask[y]) if value > 127]
        if not xs:
            continue
        start = xs[0]
        prev = xs[0]
        for x in xs[1:] + [None]:
            if x is None or x != prev + 1:
                end = prev + 1
                if end - start >= 3:
                    obj.box("wall", (start + end) * scale / 2.0, (y + 0.5) * scale, (end - start) * scale, WALL_HEIGHT_M, scale)
                if x is not None:
                    start = x
            prev = x if x is not None else prev


def main() -> None:
    mask = cv2.imread(str(MASK_PATH), cv2.IMREAD_GRAYSCALE)
    if mask is None:
        raise SystemExit(f"missing {MASK_PATH}")
    rows, cols = mask.shape
    scale = PLAN_WIDTH_M / cols
    depth = rows * scale

    obj = Obj()
    obj.floor(PLAN_WIDTH_M, depth)
    add_walls(obj, mask, scale)

    doors = [
        ("door", 6.55, 7.34, 0.95, 2.10, 0.06, 0),
        ("door", 2.12, 3.58, 0.82, 2.05, 0.06, 90),
        ("door", 2.96, 4.65, 0.74, 2.05, 0.06, 0),
        ("door", 4.25, 4.58, 0.86, 2.05, 0.06, 0),
        ("door", 1.52, 6.00, 1.20, 2.15, 0.06, 0),
        ("door", 4.72, 6.02, 1.10, 2.15, 0.06, 0),
    ]
    windows = [
        ("window", 5.58, 0.24, 1.45, 1.10, 0.05, 0),
        ("window", 1.85, 1.68, 1.20, 1.05, 0.05, 0),
        ("window", 7.57, 2.15, 1.25, 1.05, 0.05, 90),
        ("window", 7.57, 5.90, 1.55, 1.15, 0.05, 90),
    ]
    for mat, x, z, sx, sy, sz, yaw in doors:
        obj.box(mat, x, z, sx, sy, sz, yaw)
    for mat, x, z, sx, sy, sz, yaw in windows:
        obj.box(mat, x, z, sx, sy, sz, yaw, y0=0.85)

    obj.write(ASSET / "huang_home_enhanced.obj")
    (ASSET / "huang_home_enhanced.mtl").write_text(
        "newmtl floorplan\nKd 1 1 1\nmap_Kd floorplan_crop.jpg\n\n"
        "newmtl wall\nKd 0.84 0.80 0.70\n\n"
        "newmtl door\nKd 0.56 0.32 0.16\n\n"
        "newmtl window\nKd 0.32 0.68 0.95\nTr 0.28\n",
        encoding="utf-8",
    )
    print("wrote", ASSET / "huang_home_enhanced.obj")


if __name__ == "__main__":
    main()
