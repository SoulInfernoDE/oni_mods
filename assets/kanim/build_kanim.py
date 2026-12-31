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


def waves(base, parts, time):
    """Height of a moving surface as a function of x. Each part is (waves per tile, steps per loop, size).

    Whole numbers make it repeat after one tile and after one loop, so neighbours fit and the loop has no jump.
    """
    return lambda x: base + sum(size * math.sin(2 * math.pi * (count * x / 200 - steps * time)) for count, steps, size in parts)


def clouds(base, parts, time):
    """Like waves, but with the round tops of a fog bank."""
    return lambda x: base - sum(size * abs(math.sin(math.pi * (count * x / 200 - steps * time))) for count, steps, size in parts)


def surface(height):
    return "M" + "L".join(f"{x} {height(x):.2f}" for x in range(-100, 101, 4))


SURFACE = ((2, 2, 5.0), (3, -1, 2.0), (1, 1, 2.5))  # waves of the basin
DEEP = ((1, -1, 7.0), (2, 1, 2.5))  # darker layer below, runs the other way


FADE = 30


def fade(name, colour, opacity, y, down, length=FADE):
    """Colour that vanishes (down) or appears within a short way, because a hard edge would show as a fine line."""
    a, b = (opacity, 0) if down else (0, opacity)
    return (f'<linearGradient id="{name}" gradientUnits="userSpaceOnUse" x1="0" y1="{y}" x2="0" y2="{y + length}">'
            f'<stop offset="0" stop-color="{colour}" stop-opacity="{a}"/><stop offset="1" stop-color="{colour}" stop-opacity="{b}"/></linearGradient>')


def soft_end(name, top, colour, y, time):
    """Area below a moving line that ends softly above the resting area of the same colour."""
    key = f"{name}_{round(time * 10000)}"
    return fade(key, colour, 1, y, True, 16) + f'<path d="{top}V{y + 16}H-100Z" fill="url(#{key})"/>'


def basin_back():
    return plain("M-100 -178H100V-16H-100Z", "#15303f") + plain("M-100 -132H100V-16H-100Z", "#2f86a8") + plain("M-100 -66H100V-16H-100Z", "#236b8c")


def basin_deep(time):
    return soft_end("deep", surface(waves(-84, DEEP, time)), "#236b8c", -58, time)


def bottles(place=lambda x, drawing: drawing):
    """Two bottles and a gas canister. place: puts the one at x somewhere else."""
    def bottle(x, colour, light):
        body = f"M{x - 8} -74V-64Q{x - 21} -58 {x - 21} -44V-26Q{x - 21} -19 {x - 14} -19H{x + 14}Q{x + 21} -19 {x + 21} -26V-44Q{x + 21} -58 {x + 8} -64V-74Z"
        s = path(body, "#d5e8ec", 5) + plain(f"M{x - 18} -46H{x + 18}V-27Q{x + 18} -22 {x + 13} -22H{x - 13}Q{x - 18} -22 {x - 18} -27Z", colour)
        return s + stroke(f"M{x - 12} -49V-33", light, 5) + path(f"M{x - 11} -84H{x + 11}V-73H{x - 11}Z", METAL_DARK, 5)

    canister = path("M-15 -66Q-15 -82 0 -82T15 -66V-19H-15Z", "#d9b44c", 5) + plain("M-10 -64Q-10 -76 -2 -77V-24H-10Z", "#f3dc92")
    canister += path("M-5 -92H5V-82H-5Z", METAL_DARK, 4) + stroke("M-13 -48H13M-13 -36H13", LINE, 4)
    return place(-56, bottle(-56, "#3f9fd0", "#bfe6f5")) + place(0, canister) + place(56, bottle(56, "#8fae4a", "#dbe8b0"))


def bottles_in_rocks():
    """The same stuck in the pile, so that both can be seen. Any higher, the water surface would cover them."""
    way = {-56: (4, -28, -10), 0: (22, -18, 6), 56: (0, -26, 12)}  # x, y, turn
    return bottles(lambda x, drawing: f'<g transform="translate({way[x][0]} {way[x][1]}) rotate({way[x][2]} {x} -19)">{drawing}</g>')


def basin_tint():
    return plain("M-100 -126H100V-16H-100Z", "#58b4d1", 0.28)


def basin_surface(time):
    line = surface(waves(-146, SURFACE, time))
    # the colour of water and tint together, so the overlap with both cannot be seen
    return soft_end("surface", line, "#3b93b3", -122, time) + stroke(line, "#c4edf6", 6)


def rocks():
    return "".join(rock(*r) for r in (
        (-66, -30, 1.15, "#75685e", "#a29384", -8), (-22, -28, 1.0, "#5c544f", "#857a71", 10),
        (22, -30, 1.2, "#8b5a3c", "#c08558", -4), (68, -28, 1.05, "#6d747c", "#a0a9b1", 14),
        (-44, -58, 0.95, "#c99a35", "#f0cd70", 16), (2, -58, 1.0, "#6d747c", "#a0a9b1", -12),
        (46, -60, 0.9, "#75685e", "#a29384", 6)))


def basin_glass():
    return stroke("M-72 -168L-90 -132M-54 -168L-86 -104", "#ffffff", 6, 0.35)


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


# Fog banks: name, height, clouds, colour, opacity. Carbon dioxide is heavy, so it is densest at the bottom.
FOG = (("fog_high", -186, ((2, 1, 20.0), (3, -1, 7.0)), "#cfe3ea", 0.20),
       ("fog_middle", -88, ((3, -1, 17.0), (1, 1, 8.0)), "#dceef3", 0.36),
       ("fog_low", -42, ((2, 1, 13.0), (5, -2, 4.0)), "#eef8fb", 0.45))
def fog_top(bank, time):
    """The moving upper edge. It fades out where the resting part below fades in, so no seam shows."""
    name, base, parts, colour, opacity = bank
    key = f"{name}_{round(time * 10000)}"
    return fade(key, colour, opacity, base + 2, True) + f'<path d="{surface(clouds(base, parts, time))}V{base + 2 + FADE}H-100Z" fill="url(#{key})"/>'


def fog_rest(bank):
    name, base, _, colour, opacity = bank
    y = base + 2
    if y + FADE >= -16:  # the lowest bank ends at the floor
        return ""
    return fade(name + "_rest", colour, opacity, y, False) + f'<path d="M-100 {y}H100V-16H-100Z" fill="url(#{name}_rest)"/>'


def chamber_glass():
    # frost below the lid
    s = path("M-100 -378H100V-362L88 -364L80 -338L70 -363L46 -364L38 -346L28 -364L-8 -364L-18 -334L-30 -364L-56 -364L-64 -344L-72 -364L-100 -361Z", "#eef8fb", 4)
    return s + stroke("M-70 -322L-90 -272M-48 -330L-88 -232", "#ffffff", 6, 0.30)


def drop():
    return path("M-13 -13H13V13H-13Z", "#c98d4b", 5) + stroke("M-13 0H13", LINE, 4)


# ---------- buildings ----------

BEHIND_GOODS = ("deep", "bottles_in_goods")


class Building:
    def __init__(self, name, height, back, goods, glass, accent, light, puff, moving, rest, loop, rising, extra=()):
        """moving: (symbol, top, bottom, number of pictures, pixels per unit, drawing(time)), from back to front.

        rest: (symbol, drawing) that stays in place in front of the goods. loop: frames until the movement repeats.
        rising: bubbles or wisps as (x, start, duration, way, size). extra: (symbol, drawing) of further goods.
        """
        self.name, self.height, self.puff = name, height, puff
        self.loop, self.rising, self.moving, self.rest, self.extra = loop, rising, moving, rest, extra
        self.lid = -(height - 1) * 200  # height of the plate the intake stands on
        top = self.lid - 6
        self.gauge = (49, self.lid - 46)
        left, right = wall(-1, top, accent), wall(1, top, accent)
        h = height * 200

        def cut(drawing, bottom=0):  # cut off at the edges, so that neighbours fit without a seam
            return (f'<svg x="-100" y="{-h}" width="200" height="{h + bottom}" '
                    f'viewBox="-100 {-h} 200 {h + bottom}">{drawing}</svg>')

        body = cut(floor_plate() + beam(self.lid) + intake(self.lid, accent, light))
        back, goods, glass = cut(back, -16), cut(goods, -19), cut(glass + divider(self.lid + 22))
        flap = path("M0 -7H78V5H0Z", METAL_LIGHT, 5)
        # The build menu does not shrink tall icons, so this one is drawn to fit a square.
        icon = f'<g transform="scale({196 / h})">{self.inside(back, goods) + body + glass + left + right + self.flaps()}</g>'
        outline = (f"M-34 {self.lid}L-70 {self.lid - 110}H-84V{self.lid - 138}H84V{self.lid - 110}H70L34 {self.lid}"
                   f"M-100 {self.lid}H100M-100 -4H100")
        self.symbols = {  # name: (x, y, width, height, drawing)
            "body": (-100, -h, 200, h, body),
            "back": (-100, self.lid, 200, -self.lid, back),
            "goods": (-100, self.lid, 200, -self.lid, goods),
            "glass": (-100, self.lid, 200, -self.lid, glass),
            "inside_target": (-2, -2, 4, 4, plain("M-2 -2H2V2H-2Z", "#ffffff")),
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
        for symbol, drawing in extra:
            self.symbols[symbol] = (-100, self.lid, 200, -self.lid, cut(drawing, -19))
        for symbol, drawing in rest:
            self.symbols[symbol] = (-100, self.lid, 200, -self.lid, cut(drawing, -16))
        for symbol, y0, y1, count, scale, drawing in moving:
            self.symbols[symbol] = (-100, y0, 200, y1 - y0, [drawing(i / count) for i in range(count)], scale)

    def inside(self, back, goods):
        """A still picture of what is behind the glass, for the menu icon."""
        behind = "".join(drawing(0) for symbol, *_, drawing in self.moving if symbol in BEHIND_GOODS)
        before = "".join(d for _, d in self.rest) + "".join(drawing(0) for symbol, *_, drawing in self.moving if symbol not in BEHIND_GOODS)
        h = -self.lid
        return f'<svg x="-100" y="{-h}" width="200" height="{h - 16}" viewBox="-100 {-h} 200 {h - 16}">{back + behind + goods + before}</svg>'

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
        items = [("meter_target", (1, 0, 0, 1, *self.gauge), 1.0), ("inside_target", (1, 0, 0, 1, 0, 0), 1.0)]
        items += [("puff", (z, 0, 0, z, px, py), a) for px, py, z, a in puffs]
        items += [("flap_left", (c, -s, s, c, -80, y), 1.0), ("flap_right", (c, s, -s, c, 80, y), 1.0)]
        still = (1, 0, 0, 1, 0, 0)
        items += [(name, still, 1.0) for name in ("cap_left", "cap_right", "glass", "body")]
        return items + [("drop", (1, 0, 0, 1, dx, dy), a) for dx, dy, a in drops]

    def inside_frames(self):
        """What moves behind the glass all the time. The game plays it as a second animation behind the building."""
        still = (1, 0, 0, 1, 0, 0)
        frames = []
        for i in range(self.loop):
            time = i / self.loop
            items = []
            for x, start, duration, way, size in self.rising:
                t = ((time - start) % 1) / duration
                if t < 1:
                    scale = size * (0.7 + 0.3 * t)
                    items.append(("puff", (scale, 0, 0, scale, x + 5 * math.sin(t * 9 + x), way[0] + (way[1] - way[0]) * t),
                                  min(1, t * 6, (1 - t) * 6)))
            pictures = [((symbol, int(time * count) % count), still, 1.0) for symbol, _, _, count, _, _ in self.moving]
            front = [p for p in pictures if p[0][0] not in BEHIND_GOODS]
            behind = [p for p in pictures if p[0][0] in BEHIND_GOODS]
            items += front[::-1] + [(symbol, still, 1.0) for symbol, _ in self.rest[::-1]]
            further = [(symbol, still, 1.0) for symbol, _ in self.extra]
            items += [e for e in further if e[0] not in BEHIND_GOODS] + [("goods", still, 1.0)] + [e for e in further if e[0] in BEHIND_GOODS]
            frames.append(items + behind[::-1] + [("back", still, 1.0)])
        return frames

    OPEN = 1.25  # angle of the open hatch

    def opening(self):
        return [self.frame(self.OPEN * i / 8) for i in range(8)]

    def closing(self):
        return [self.frame(self.OPEN * (9 - i) / 10) for i in range(10)]

    def passing(self, out):
        """The hatch stays open while things fall in or fly out. Played over and over as long as somebody works."""
        frames, length = [], 15
        for i in range(length):
            t = min(1, i / 11)
            y = self.lid - 215 + 100 * (1 - t if out else t)
            seen = min(1, (11 - i if out else i + 1) / 3)  # fades at the upper end
            drops = [(0, y, seen)] if i < 11 else []
            puffs = []
            for x, start in ((-52, 0), (38, 0.35), (-8, 0.6)):
                p = i / length - start
                if p > 0:
                    puffs.append((x + 5 * math.sin(p * 7 + x), -52 - 90 * p, 0.6 + 0.5 * p, min(1, p * 6) * min(1, (1 - start - p) * 5)))
            frames.append(self.frame(self.OPEN, drops, puffs))
        return frames

    def working(self):
        """Opens and closes once, for goods that nobody carries."""
        frames = []
        for i in range(45):
            opening = min(1.0, i / 8, max(0.0, (44 - i) / 10))
            drops = [(0, self.lid - 215 + (i - 8) * 9, 1.0)] if 8 <= i < 20 else []
            puffs = []
            for n, (x, start) in enumerate(((-52, 16), (-8, 20), (38, 18), (62, 24), (-28, 27))):
                t = (i - start) / 17
                if 0 <= t < 1:
                    rise = 78 if self.height == 2 else 170
                    puffs.append((x + 5 * math.sin(t * 7 + n), -52 - rise * t, 0.6 + 0.6 * t, 1 - t * t))
            frames.append(self.frame(opening * self.OPEN, drops, puffs))
        return frames

    def anims(self):
        still = (1, 0, 0, 1, 0, 0)
        return {
            "off": [self.frame()], "on": [self.frame()], "working": self.working(),
            "working_pre": self.opening(), "working_in": self.passing(False), "working_out": self.passing(True), "working_pst": self.closing(),
            "inside": self.inside_frames(),
            "ui": [[("ui", still, 1.0)]],
            "place": [[("cap_left_place", still, 1.0), ("cap_right_place", still, 1.0), ("place", still, 1.0)]],
            "meter": [[("meter_level", (1, 0, 0, max(0.02, i / 10), 0, 0), 1.0)] for i in range(11)],
        }


class Container:
    """The transport container: a capsule with a window and the infinity sign, a little smaller than a tile."""
    height = 1

    def __init__(self, name, accent, light, inside):
        self.name = name
        s = path("M-62 -20H62V-4H-62Z", METAL_DARK) + path("M-70 -132H70V-18H-70Z", METAL)
        s += plain("M-65 -127H65V-118H-65Z", METAL_LIGHT) + plain("M-65 -32H65V-23H-65Z", METAL_DARK)
        s += path("M-50 -108H50V-42H-50Z", "#15303f") + f'<svg x="-47" y="-105" width="94" height="60" viewBox="-47 -105 94 60">{inside}</svg>'
        s += stroke("M-38 -100L-46 -78M-26 -102L-44 -62", "#ffffff", 5, 0.35) + path("M-50 -108H50V-42H-50Z", "none", 5)
        for x in (-70, 52):
            s += path(f"M{x} -136H{x + 18}V-14H{x}Z", accent, 5) + rivet(x + 9, -118) + rivet(x + 9, -32)
        s += path("M-34 -152H34V-132H-34Z", accent) + plain("M-30 -148H30V-142H-30Z", light)
        s += path("M-20 -152Q-20 -170 0 -170T20 -152", "none", 7)
        # infinity sign on the window
        eight = "M0 -75C10 -90 18 -94 26 -94A19 19 0 0 1 26 -56C18 -56 10 -60 0 -75C-10 -90 -18 -94 -26 -94A19 19 0 0 0 -26 -56C-18 -56 -10 -60 0 -75"
        s += stroke(eight, LINE, 15) + stroke(eight, light, 7)
        # Loose items are placed by their centre, which is 80 units above the ground for this one.
        self.symbols = {"object": (-80, -100, 160, 182, f'<g transform="translate(0 80)">{s}</g>'),
                        "ui": (-100, -200, 200, 200, f'<g transform="translate(0 -6) scale(1.1)">{s}</g>')}

    def anims(self):
        still = (1, 0, 0, 1, 0, 0)
        return {name: [[(name, still, 1.0)]] for name in ("object", "ui")}


def containers():
    ore = plain("M-60 -92H60V-40H-60Z", "#2f86a8") + "".join(rock(x, y, 0.8, c, l) for x, y, c, l in (
        (-34, -54, "#75685e", "#a29384"), (0, -52, "#8b5a3c", "#c08558"), (34, -54, "#c99a35", "#f0cd70")))
    cold = plain("M-60 -120H60V-40H-60Z", "#2b4a5c") + plain("M-60 -70Q-40 -86 -20 -72T20 -72T60 -72V-40H-60Z", "#dceef3", 0.55)
    return [Container("solids_infinite_container", "#c8773a", "#eaa869", ore), Container("solids_infinite_food_container", "#4f8fa8", "#9ccbdc", cold)]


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
    """Places all pictures in rows. Returns texture size and the pixel position of each (symbol, number)."""
    gap, width = 4, 1024
    pictures = [((name, i), math.ceil(w * scale), math.ceil(h * scale))
                for name, (_, _, w, h, drawings, scale) in symbols.items() for i in range(len(drawings))]
    x, y, row, places = gap, gap, 0, {}
    for key, w, h in sorted(pictures, key=lambda p: -p[2]):
        if x + w + gap > width:
            x, y, row = gap, y + row + gap, 0
        places[key] = (x, y, w, h)
        x, row = x + w + gap, max(row, h)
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
    # every symbol as (x, y, width, height, pictures, pixels per unit)
    symbols = {name: (*s[:4], s[4] if isinstance(s[4], list) else [s[4]], s[5] if len(s) > 5 else SCALE) for name, s in building.symbols.items()}
    width, height, places = pack(symbols)
    atlas = ""
    build = b"BILD" + struct.pack("<iii", 10, len(symbols), len(places)) + kstr(building.name)
    for name, (x, y, _, _, drawings, scale) in symbols.items():
        build += struct.pack("<iiiii", sdbm(name), sdbm(name), 0, 0, len(drawings))
        for i, drawing in enumerate(drawings):
            px, py, pw, ph = places[name, i]
            w, h = pw / scale, ph / scale
            atlas += f'<svg x="{px}" y="{py}" width="{pw}" height="{ph}" viewBox="{x} {y} {w} {h}">{drawing}</svg>'
            build += struct.pack("<iii", i, 1, 0) + struct.pack("<ffff", x + w / 2, y + h / 2, w, h)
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
                symbol, picture = symbol if isinstance(symbol, tuple) else (symbol, 0)
                data += struct.pack("<iiii", sdbm(symbol), picture, sdbm(symbol), 0)
                data += struct.pack("<ffff", alpha, 1, 1, 1) + struct.pack("<ffffff", *matrix) + struct.pack("<f", 0)
    data += struct.pack("<i", max(map(len, frames))) + table([building.name, *anims, *building.symbols])
    (folder / f"{building.name}_anim.bytes").write_bytes(data)


def compose(b, frame, hide=()):
    out = ""
    for symbol, m, alpha in reversed(frame):
        symbol, picture = symbol if isinstance(symbol, tuple) else (symbol, None)
        if symbol not in hide and not symbol.endswith("_target"):
            x, y, w, h, drawing = b.symbols[symbol][:5]
            if picture is not None:
                drawing = f'<svg x="{x}" y="{y}" width="{w}" height="{h}" viewBox="{x} {y} {w} {h}">{drawing[picture]}</svg>'
            out += f'<g transform="matrix({" ".join(map(str, m))})" opacity="{alpha}">{drawing}</g>'
    return out


def preview(buildings, folder):
    """Alone, joined with its own kind and mixed; below it some frames of the delivery animation."""
    folder.mkdir(parents=True, exist_ok=True)

    def draw(b, i, hide=(), frame=None):
        return compose(b, b.inside_frames()[i % b.loop], hide) + compose(b, frame or b.frame(), hide)

    basin, chamber = buildings
    layout = [(basin, 0, ("goods", "bottles", "bottles_in_goods")), (basin, 260, ("bottles",)), (chamber, 520, ("goods",)), (chamber, 780, ()),
              (basin, 1080, ("cap_right", "bottles", "bottles_in_goods")), (basin, 1280, ("cap_left", "cap_right", "goods", "bottles_in_goods")), (chamber, 1480, ("cap_right",)),
              (chamber, 1680, ("cap_left", "goods"))]
    body = "".join(f'<g transform="translate({x} 0)">{draw(b, 0, hide)}</g>' for b, x, hide in layout)
    sky = '<rect x="-150" y="-650" width="1980" height="650" fill="#8fa3a0"/><rect x="-150" y="0" width="1980" height="50" fill="#5b4a3a"/>'
    render(svg(1440, 509, "-150 -650 1980 700", body, sky), folder / "joined.png")
    body = ""
    for row, b in enumerate(buildings):
        for column, i in enumerate((0, 6, 12, 18, 24, 32, 40)):
            body += f'<g transform="translate({column * 250} {row * 700})">{draw(b, i * 4, ("bottles", "bottles_in_goods"), b.working()[i])}</g>'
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
    s += window(-90, "-66 -170 132 145", basin_back() + basin_deep(0) + rocks() + basin_tint() + basin_surface(0) + basin_glass()) + window(6, "-80 -382 146 160", chamber_back() + food() + "".join(fog_rest(b) + fog_top(b, 0) for b in FOG) + chamber_glass())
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
    return (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 256 256" role="img" aria-label="Infinite Storage &amp; Food Chamber">'
            f'{backdrop}<g transform="translate(128 234) scale(1.02)">{s}</g></svg>\n')


def both(bubble="", fog=""):
    basin = Building("solids_infinite_basin", 2, basin_back(), rocks(), basin_glass(), "#c8773a", "#eaa869", bubble,
                     moving=[("deep", -98, -42, 45, SCALE, basin_deep), ("surface", -162, -106, 90, SCALE, basin_surface)],
                     rest=[("tint", basin_tint())], loop=180, extra=[("bottles", bottles()), ("bottles_in_goods", bottles_in_rocks())],
                     rising=((-60, 0.0, 0.45, (-44, -136), 0.55), (-14, 0.3, 0.5, (-70, -137), 0.42), (30, 0.55, 0.4, (-50, -136), 0.62),
                             (66, 0.15, 0.5, (-66, -137), 0.42), (8, 0.8, 0.45, (-40, -136), 0.5)))
    chamber = Building("solids_infinite_food", 3, chamber_back(), food(), chamber_glass(), "#4f8fa8", "#9ccbdc", fog,
                       moving=[(bank[0], bank[1] - 32, bank[1] + 2 + FADE if bank[1] < -60 else -16, 100, 0.5, lambda time, bank=bank: fog_top(bank, time))
                               for bank in FOG],
                       rest=[(bank[0] + "_rest", fog_rest(bank)) for bank in FOG if fog_rest(bank)], loop=300,
                       rising=((-58, 0.0, 0.5, (-190, -262), 2.6), (22, 0.35, 0.5, (-196, -280), 2.1), (62, 0.7, 0.45, (-188, -250), 2.4)))
    return [basin, chamber]


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    bubble = '<circle cx="0" cy="0" r="9" fill="#d8f4fa" fill-opacity="0.6" stroke="#ffffff" stroke-width="3"/>'
    fog = ('<radialGradient id="puff"><stop offset="0" stop-color="#eef8fb" stop-opacity="0.4"/><stop offset="1" stop-color="#eef8fb" stop-opacity="0"/>'
           '</radialGradient><circle cx="0" cy="0" r="14" fill="url(#puff)"/>')
    buildings = both(bubble, fog)
    for building in buildings + containers():
        write(building, pathlib.Path(sys.argv[1]))
    if len(sys.argv) > 2:
        preview(buildings, pathlib.Path(sys.argv[2]))
        both_kinds = "".join(f'<g transform="translate({x} -80)">{c.symbols["object"][4]}</g>' for x, c in zip((0, 220), containers()))
        render(svg(400, 200, "-90 -190 400 200", both_kinds, '<rect x="-90" y="-190" width="400" height="200" fill="#8fa3a0"/>'),
               pathlib.Path(sys.argv[2]) / "containers.png")
        (pathlib.Path(sys.argv[2]) / "logo.svg").write_text(logo())


if __name__ == "__main__":
    main()
