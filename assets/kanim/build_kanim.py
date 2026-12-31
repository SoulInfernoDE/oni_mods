#!/usr/bin/env python3
"""Draws the two buildings and writes them in the game's animation format.

usage: build_kanim.py <anim/assets folder of the mod> [preview folder]

Needs only Python and rsvg-convert. All coordinates are animation units: 200 per tile,
x = 0 is the centre of the building, y = 0 the floor, up is negative.
"""
import math
import pathlib
import struct
import subprocess
import sys

SCALE = 0.75  # texture pixels per unit, 150 pixels per tile
LINE = "#231f20"
METAL, METAL_LIGHT, METAL_DARK = "#b9a987", "#dccfae", "#83745a"


# ---------- drawing helpers ----------

def shape(tag, fill, width=6, extra="", **attrs):
    a = " ".join(f'{k.replace("_", "-")}="{v}"' for k, v in attrs.items())
    return (f'<{tag} {a} fill="{fill}" stroke="{LINE}" stroke-width="{width}" '
            f'stroke-linejoin="round" stroke-linecap="round" {extra}/>')


def path(d, fill="none", width=6, extra=""):
    return shape("path", fill, width, extra, d=d)


def plain(d, fill, opacity=1.0):
    return f'<path d="{d}" fill="{fill}" fill-opacity="{opacity}"/>'


def stroke(d, colour, width, opacity=1.0):
    return (f'<path d="{d}" fill="none" stroke="{colour}" stroke-width="{width}" stroke-opacity="{opacity}" '
            f'stroke-linecap="round" stroke-linejoin="round"/>')


def rivet(x, y):
    return f'<circle cx="{x}" cy="{y}" r="4.5" fill="{METAL_DARK}" stroke="{LINE}" stroke-width="2.5"/>'


# ---------- parts ----------

def beam(y):
    """Metal plate across the full width, closes the lower part."""
    s = plain(f"M-100 {y}H100V{y + 26}H-100Z", METAL)
    s += plain(f"M-100 {y + 3}H100V{y + 10}H-100Z", METAL_LIGHT)
    s += stroke(f"M-100 {y + 1}H100M-100 {y + 25}H100", LINE, 6)
    return s + rivet(-62, y + 14) + rivet(62, y + 14)


def floor_plate():
    return plain("M-100 -18H100V0H-100Z", METAL_DARK) + stroke("M-100 -17H100M-100 -3H100", LINE, 6)


def divider(top):
    """Thin edges that stay visible between two joined buildings."""
    return stroke(f"M-98.5 -16V{top}M98.5 -16V{top}", LINE, 3)


def intake(base, accent, accent_light):
    """The device things are delivered to: a funnel with a hatch on top, one tile high."""
    s = path(f"M-34 {base + 2}L-70 {base - 112}H70L34 {base + 2}Z", METAL)
    s += plain(f"M-31 {base - 3}L-65 {base - 108}H-42L-15 {base - 3}Z", METAL_LIGHT)
    s += plain(f"M31 {base - 3}L65 {base - 108}H46L18 {base - 3}Z", METAL_DARK)
    s += path(f"M-13 {base - 88}H13V{base - 58}H28L0 {base - 26}L-28 {base - 58}H-13Z", accent, 5)
    s += stroke(f"M-6 {base - 81}V{base - 53}", accent_light, 5)
    s += path(f"M-84 {base - 138}H84V{base - 110}H-84Z", accent)
    s += plain(f"M-80 {base - 134}H80V{base - 127}H-80Z", accent_light)
    s += path(f"M-20 {base + 2}H20", "none", 6)
    # frame of the fill gauge
    s += path(f"M38 {base - 100}H60V{base - 42}H38Z", "#1b2a30", 5)
    return s


def wall(side, top, accent):
    """Outer wall, hidden by the game where another building is attached."""
    x0, x1 = (-100, -76) if side < 0 else (76, 100)
    s = path(f"M{x0 + 3} -3V{top + 3}H{x1 - 3}V-3Z", METAL)
    light = x0 + 7 if side < 0 else x0 + 6
    s += plain(f"M{light} -9V{top + 9}H{light + 5}V-9Z", METAL_LIGHT)
    s += path(f"M{x0 + 3} {top + 3}H{x1 - 3}V{top + 26}H{x0 + 3}Z", accent, 5)
    s += path(f"M{x0 + 3} -26H{x1 - 3}V-3H{x0 + 3}Z", accent, 5)
    middle = (x0 + x1) / 2 + 1
    y = -50
    while y > top + 40:
        s += rivet(middle, y)
        y -= 50
    return s


def rock(x, y, size, fill, light, turn=0):
    points = "M-20 14L-24 -2L-10 -17L9 -19L24 -5L20 14Z"
    return (f'<g transform="translate({x} {y}) rotate({turn}) scale({size})">'
            + path(points, fill, 5 / size) + plain("M-17 -2L-7 -13L6 -14L-4 -3Z", light) + "</g>")


WATER = "M-100 -146C-75 -156 -50 -136 -25 -146S25 -156 50 -146S85 -138 100 -146V-16H-100Z"


def basin_back():
    return (plain("M-100 -178H100V-16H-100Z", "#15303f") + plain(WATER, "#2f86a8")
            + plain("M-100 -84C-50 -96 0 -72 50 -84S90 -88 100 -84V-16H-100Z", "#236b8c"))


def rocks():
    return "".join(rock(*r) for r in (
        (-66, -30, 1.15, "#75685e", "#a29384", -8), (-22, -28, 1.0, "#5c544f", "#857a71", 10),
        (22, -30, 1.2, "#8b5a3c", "#c08558", -4), (68, -28, 1.05, "#6d747c", "#a0a9b1", 14),
        (-44, -58, 0.95, "#c99a35", "#f0cd70", 16), (2, -58, 1.0, "#6d747c", "#a0a9b1", -12),
        (46, -60, 0.9, "#75685e", "#a29384", 6)))


def basin_front():
    s = plain(WATER, "#58b4d1", 0.28)
    s += stroke("M-100 -146C-75 -156 -50 -136 -25 -146S25 -156 50 -146S85 -138 100 -146", "#c4edf6", 6)
    s += "".join(f'<circle cx="{x}" cy="{y}" r="{r}" fill="#d8f4fa" fill-opacity="0.55" stroke="#d8f4fa" stroke-width="2"/>'
                 for x, y, r in ((-60, -104, 5), (-14, -112, 4), (30, -100, 6), (66, -114, 4)))
    return s + stroke("M-72 -168L-90 -132M-54 -168L-86 -104", "#ffffff", 6, 0.35)


def food():
    """Generic groceries for the two shelves and the floor."""
    def berry(x, y):
        return (shape("circle", "#b8394c", 5, cx=x, cy=y - 15, r=15) + stroke(f"M{x - 7} {y - 21}q3 -5 8 -5", "#ea8792", 4)
                + path(f"M{x} {y - 29}q4 -12 15 -11q-3 11 -15 11Z", "#5d9a4d", 4))

    def loaf(x, y):
        return path(f"M{x - 30} {y - 2}V{y - 19}Q{x - 30} {y - 34} {x} {y - 34}T{x + 30} {y - 19}V{y - 2}Z", "#c98d4b", 5) \
            + stroke(f"M{x - 14} {y - 27}l6 9M{x + 2} {y - 29}l6 9M{x + 17} {y - 26}l5 8", "#8a5a2b", 4)

    def mushroom(x, y):
        return path(f"M{x - 8} {y - 2}L{x - 6} {y - 20}H{x + 6}L{x + 8} {y - 2}Z", "#e9dcc0", 5) \
            + path(f"M{x - 23} {y - 18}Q{x} {y - 50} {x + 23} {y - 18}Z", "#a66a8f", 5)

    def meat(x, y):
        return path(f"M{x - 26} {y - 8}Q{x - 28} {y - 32} {x - 4} {y - 32}Q{x + 26} {y - 34} {x + 26} {y - 14}Q{x + 22} {y - 1} {x} {y - 2}Q{x - 20} {y} {x - 26} {y - 8}Z", "#c4605a", 5) \
            + shape("circle", "#f3e6d4", 4, cx=x + 10, cy=y - 18, r=6)

    def box(x, y):
        return path(f"M{x - 20} {y - 2}V{y - 36}H{x + 20}V{y - 2}Z", "#d9b44c", 5) + plain(f"M{x - 16} {y - 26}H{x + 16}V{y - 15}H{x - 16}Z", "#f6e3a4")

    s = loaf(-44, -272) + berry(14, -272) + berry(44, -272)
    s += box(-52, -146) + mushroom(-4, -146) + meat(48, -146)
    return s + box(48, -18) + loaf(-20, -18) + berry(-66, -18)


def chamber_back():
    s = plain("M-100 -378H100V-16H-100Z", "#2b4a5c") + plain("M-100 -378H100V-300H-100Z", "#24404f")
    for y in (-272, -146):  # shelves
        s += plain(f"M-100 {y}H100V{y + 12}H-100Z", "#6d8794") + stroke(f"M-100 {y}H100M-100 {y + 12}H100", LINE, 4)
    return s


def chamber_front():
    # carbon dioxide is heavy: a cold fog, dense at the bottom
    s = plain("M-100 -196Q-80 -222 -52 -204Q-26 -230 4 -206Q34 -228 58 -204Q82 -220 100 -200V-16H-100Z", "#cfe3ea", 0.20)
    s += plain("M-100 -92Q-76 -118 -46 -98Q-18 -122 14 -98Q44 -118 66 -96Q86 -110 100 -96V-16H-100Z", "#dceef3", 0.36)
    s += plain("M-100 -44Q-70 -64 -40 -48Q-8 -66 24 -48Q60 -64 100 -46V-16H-100Z", "#eef8fb", 0.45)
    # frost below the lid
    s += path("M-100 -378H100V-362L88 -364L80 -338L70 -363L46 -364L38 -346L28 -364L-8 -364L-18 -334L-30 -364L-56 -364L-64 -344L-72 -364L-100 -361Z", "#eef8fb", 4)
    s += stroke("M-70 -322L-90 -272M-48 -330L-88 -232", "#ffffff", 6, 0.30)
    return s


def drop():
    return path("M-13 -13H13V13H-13Z", "#c98d4b", 5) + stroke("M-13 0H13", LINE, 4)


# ---------- buildings ----------

class Building:
    def __init__(self, name, height, back, goods, front, accent, light, puff):
        self.name, self.height, self.puff = name, height, puff
        self.lid = -(height - 1) * 200  # height of the plate the intake stands on
        top = self.lid - 6
        self.gauge = (49, self.lid - 46)
        left, right = wall(-1, top, accent), wall(1, top, accent)
        h = height * 200

        def cut(drawing, bottom=0):  # cut off at the edges, so that neighbours fit without a seam
            return (f'<svg x="-100" y="{-h}" width="200" height="{h + bottom}" '
                    f'viewBox="-100 {-h} 200 {h + bottom}">{drawing}</svg>')

        body = cut(back + floor_plate() + beam(self.lid) + intake(self.lid, accent, light))
        goods, front = cut(goods, -19), cut(front + divider(self.lid + 22))
        flap = path("M0 -7H78V5H0Z", METAL_LIGHT, 5)
        # The build menu does not shrink tall icons, so this one is drawn to fit a square.
        icon = f'<g transform="scale({196 / h})">{body + goods + front + left + right + self.flaps()}</g>'
        outline = (f"M-34 {self.lid}L-70 {self.lid - 110}H-84V{self.lid - 138}H84V{self.lid - 110}H70L34 {self.lid}"
                   f"M-100 {self.lid}H100M-100 -4H100")
        self.symbols = {  # name: (x, y, width, height, drawing)
            "body": (-100, -h, 200, h, body),
            "goods": (-100, self.lid, 200, -self.lid, goods),
            "front": (-100, self.lid, 200, -self.lid, front),
            "cap_left": (-104, top - 2, 32, -top + 2, left),
            "cap_right": (72, top - 2, 32, -top + 2, right),
            "flap_left": (-4, -12, 88, 24, flap),
            "flap_right": (-84, -12, 88, 24, f'<g transform="scale(-1 1)">{flap}</g>'),
            "drop": (-18, -18, 36, 36, drop()),
            "puff": (-14, -14, 28, 28, puff),
            "meter_level": (-7, -50, 14, 50, plain("M-7 -50H7V0H-7Z", "#8fd14f")),
            "meter_target": (-2, -2, 4, 4, plain("M-2 -2H2V2H-2Z", "#ffffff")),
            "ui": (-100, -200, 200, 200, icon),
            "place": (-104, -h, 208, h, stroke(outline, "#ffffff", 7)),
            "cap_left_place": (-104, top - 2, 32, -top + 2, stroke(f"M-97 -4V{self.lid}", "#ffffff", 7)),
            "cap_right_place": (72, top - 2, 32, -top + 2, stroke(f"M97 -4V{self.lid}", "#ffffff", 7)),
        }

    def flaps(self):
        y = self.lid - 142
        return (f'<g transform="translate(-80 {y})">{self.raw_flap()}</g>'
                f'<g transform="translate(80 {y}) scale(-1 1)">{self.raw_flap()}</g>')

    @staticmethod
    def raw_flap():
        return path("M0 -7H78V5H0Z", METAL_LIGHT, 5)

    # An element is (symbol, matrix a b c d x y, alpha). The first one in a frame is drawn on top.
    def frame(self, angle=0.0, drops=(), puffs=()):
        y = self.lid - 142
        c, s = math.cos(angle), math.sin(angle)
        items = [("meter_target", (1, 0, 0, 1, *self.gauge), 1.0)]
        items += [("puff", (z, 0, 0, z, px, py), a) for px, py, z, a in puffs]
        items += [("flap_left", (c, -s, s, c, -80, y), 1.0), ("flap_right", (c, s, -s, c, 80, y), 1.0)]
        still = (1, 0, 0, 1, 0, 0)
        items += [(name, still, 1.0) for name in ("cap_left", "cap_right", "front", "goods", "body")]
        return items + [("drop", (1, 0, 0, 1, dx, dy), 1.0) for dx, dy in drops]

    def working(self):
        frames = []
        for i in range(45):
            opening = min(1.0, i / 8, max(0.0, (44 - i) / 10))
            drops = [(0, self.lid - 215 + (i - 8) * 9)] if 8 <= i < 20 else []
            puffs = []
            for n, (x, start) in enumerate(((-52, 16), (-8, 20), (38, 18), (62, 24), (-28, 27))):
                t = (i - start) / 17
                if 0 <= t < 1:
                    rise = 82 if self.height == 2 else 170
                    puffs.append((x + 5 * math.sin(t * 7 + n), -52 - rise * t, 0.6 + 0.6 * t, 1 - t * t))
            frames.append(self.frame(opening * 1.25, drops, puffs))
        return frames

    def anims(self):
        still = (1, 0, 0, 1, 0, 0)
        return {
            "off": [self.frame()], "on": [self.frame()], "working": self.working(),
            "ui": [[("ui", still, 1.0)]],
            "place": [[("cap_left_place", still, 1.0), ("cap_right_place", still, 1.0), ("place", still, 1.0)]],
            "meter": [[("meter_level", (1, 0, 0, max(0.02, i / 10), 0, 0), 1.0)] for i in range(11)],
        }


# ---------- file format ----------

def sdbm(text):
    h = 0
    for ch in text.lower():
        h = (ord(ch) + (h << 6) + (h << 16) - h) & 0xFFFFFFFF
    return h - (1 << 32) if h & 0x80000000 else h


def kstr(text):
    raw = text.encode()
    return struct.pack("<i", len(raw)) + raw


def table(names):
    return struct.pack("<i", len(names)) + b"".join(struct.pack("<i", sdbm(n)) + kstr(n) for n in names)


def pack(symbols):
    """Places the symbols in rows. Returns texture size and the pixel position of each symbol."""
    gap, width = 4, 1024
    x = y = row = gap
    row = 0
    places = {}
    for name, (_, _, w, h, _) in sorted(symbols.items(), key=lambda s: -s[1][3]):
        pw, ph = math.ceil(w * SCALE), math.ceil(h * SCALE)
        if x + pw + gap > width:
            x, y, row = gap, y + row + gap, 0
        places[name] = (x, y, pw, ph)
        x, row = x + pw + gap, max(row, ph)
    height = 256
    while height < y + row + gap:
        height *= 2
    return width, height, places


def svg(width, height, view, body, background=""):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{height}" viewBox="{view}">'
            f"{background}{body}</svg>")


def render(text, file):
    subprocess.run(["rsvg-convert", "-o", str(file)], input=text.encode(), check=True)


def write(building, root):
    folder = root / building.name
    folder.mkdir(parents=True, exist_ok=True)
    width, height, places = pack(building.symbols)
    atlas = ""
    build = b"BILD" + struct.pack("<iii", 10, len(building.symbols), len(building.symbols)) + kstr(building.name)
    for name, (x, y, w, h, drawing) in building.symbols.items():
        px, py, pw, ph = places[name]
        atlas += (f'<svg x="{px}" y="{py}" width="{pw}" height="{ph}" '
                  f'viewBox="{x} {y} {pw / SCALE} {ph / SCALE}">{drawing}</svg>')
        w, h = pw / SCALE, ph / SCALE
        build += struct.pack("<iiiii", sdbm(name), sdbm(name), 0, 0, 1)
        build += struct.pack("<iii", 0, 1, 0) + struct.pack("<ffff", x + w / 2, y + h / 2, w, h)
        build += struct.pack("<ffff", px / width, py / height, (px + pw) / width, (py + ph) / height)
    build += table(list(building.symbols))
    render(svg(width, height, f"0 0 {width} {height}", atlas), folder / f"{building.name}_0.png")
    (folder / f"{building.name}_build.bytes").write_bytes(build)

    anims = building.anims()
    frames = [f for a in anims.values() for f in a]
    data = b"ANIM" + struct.pack("<iiii", 5, sum(map(len, frames)), len(frames), len(anims))
    total = building.height * 200
    for name, anim in anims.items():
        data += kstr(name) + struct.pack("<ifi", sdbm(building.name), 30.0, len(anim))
        for frame in anim:
            data += struct.pack("<ffffi", 0, -total / 2, 208, total, len(frame))
            for symbol, matrix, alpha in frame:
                data += struct.pack("<iiii", sdbm(symbol), 0, sdbm(symbol), 0)
                data += struct.pack("<ffff", alpha, 1, 1, 1) + struct.pack("<ffffff", *matrix) + struct.pack("<f", 0)
    data += struct.pack("<i", max(map(len, frames))) + table([building.name, *anims, *building.symbols])
    (folder / f"{building.name}_anim.bytes").write_bytes(data)


def preview(buildings, folder):
    """Alone, joined with its own kind and mixed; below it some frames of the delivery animation."""
    folder.mkdir(parents=True, exist_ok=True)

    def draw(b, frame, hide=()):
        out = ""
        for symbol, m, alpha in reversed(frame):
            if symbol not in hide and symbol != "meter_target":
                out += f'<g transform="matrix({" ".join(map(str, m))})" opacity="{alpha}">{b.symbols[symbol][4]}</g>'
        return out

    basin, chamber = buildings
    layout = [(basin, 0, ("goods",)), (basin, 260, ()), (chamber, 520, ("goods",)), (chamber, 780, ()),
              (basin, 1080, ("cap_right",)), (basin, 1280, ("cap_left", "cap_right")), (chamber, 1480, ("cap_right",)),
              (chamber, 1680, ("cap_left", "goods"))]
    body = "".join(f'<g transform="translate({x} 0)">{draw(b, b.frame(), hide)}</g>' for b, x, hide in layout)
    sky = '<rect x="-150" y="-650" width="1980" height="650" fill="#8fa3a0"/><rect x="-150" y="0" width="1980" height="50" fill="#5b4a3a"/>'
    render(svg(1440, 509, "-150 -650 1980 700", body, sky), folder / "joined.png")
    body = ""
    for row, b in enumerate(buildings):
        for column, i in enumerate((0, 6, 12, 18, 24, 32, 40)):
            body += f'<g transform="translate({column * 250} {row * 700})">{draw(b, b.working()[i])}</g>'
    render(svg(1440, 1120, "-150 -650 1800 1400", body, '<rect x="-150" y="-650" width="1800" height="1400" fill="#8fa3a0"/>'),
           folder / "working.png")


def logo():
    """The mod's logo: both storages side by side below an infinity sign."""
    def window(x, view, inside):
        return f'<svg x="{x}" y="-104" width="84" height="92" viewBox="{view}">{inside}</svg>'

    def loop(side, colour, light):
        d = f"M0 -156C{side * 20} -186 {side * 34} -192 {side * 50} -192A36 36 0 0 1 {side * 50} -120C{side * 34} -120 {side * 20} -126 0 -156"
        d = d.replace("0 0 1", "0 0 1" if side > 0 else "0 0 0")
        return stroke(d, LINE, 36), stroke(d, colour, 22), stroke(f"M{side * 34} -193Q{side * 44} -199 {side * 58} -196", light, 6)

    s = path("M-100 -116H100V-3H-100Z", METAL_DARK)
    s += window(-90, "-66 -170 132 145", basin_back() + rocks() + basin_front()) + window(6, "-80 -382 146 160", chamber_back() + food() + chamber_front())
    s += stroke("M-90 -104V-12M-6 -104V-12M6 -104V-12M90 -104V-12", LINE, 5)
    s += path("M-100 -124H100V-98H-100Z", METAL) + plain("M-96 -120H96V-113H-96Z", METAL_LIGHT)
    s += path("M-100 -18H100V-3H-100Z", METAL)
    for x, colour in ((-100, "#c8773a"), (-9, METAL_LIGHT), (82, "#4f8fa8")):
        s += path(f"M{x} -124H{x + 18}V-3H{x}Z", METAL) + path(f"M{x} -124H{x + 18}V-98H{x}Z", colour, 5) + path(f"M{x} -24H{x + 18}V-3H{x}Z", colour, 5)
        s += rivet(x + 9, -80) + rivet(x + 9, -44)
    left, right = loop(-1, "#c8773a", "#eaa869"), loop(1, "#4f8fa8", "#9ccbdc")
    s += left[0] + right[0] + left[1] + right[1] + left[2] + right[2]
    frame = '<rect x="4" y="4" width="248" height="248" rx="46"'
    backdrop = (f'{frame} fill="#cfc4ad"/>' + stroke("M8 88H248M8 170H248M88 8V248M170 8V248", "#b3a78e", 3)
                + f'{frame} fill="none" stroke="{LINE}" stroke-width="8"/>')
    return (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 256 256" role="img" aria-label="Infinite Storage: Solids &amp; Food">'
            f'{backdrop}<g transform="translate(128 234) scale(1.02)">{s}</g></svg>\n')


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    bubble = '<circle cx="0" cy="0" r="9" fill="#d8f4fa" fill-opacity="0.6" stroke="#ffffff" stroke-width="3"/>'
    fog = '<circle cx="0" cy="0" r="12" fill="#eef8fb" fill-opacity="0.75"/>'
    buildings = [Building("solids_infinite_basin", 2, basin_back(), rocks(), basin_front(), "#c8773a", "#eaa869", bubble),
                 Building("solids_infinite_food", 3, chamber_back(), food(), chamber_front(), "#4f8fa8", "#9ccbdc", fog)]
    for building in buildings:
        write(building, pathlib.Path(sys.argv[1]))
    if len(sys.argv) > 2:
        preview(buildings, pathlib.Path(sys.argv[2]))
        (pathlib.Path(sys.argv[2]) / "logo.svg").write_text(logo())


if __name__ == "__main__":
    main()
