#!/usr/bin/env python3
"""Draws the square preview image for the Workshop from the parts of the two buildings.

usage: build_preview.py <output.svg>

Contains no lettering on purpose, so it stays valid whatever the mod is called.
"""
import pathlib
import sys

from build_kanim import (LINE, METAL, METAL_DARK, METAL_LIGHT, Building, basin_back, basin_front, chamber_back,
                         chamber_front, food, path, plain, rock, rocks, stroke)

SIZE = 1024
FLOOR = 900


def building(b, x, scale):
    """The finished building without its outer walls towards the neighbour."""
    out = ""
    for symbol, m, alpha in reversed(b.frame()):
        if symbol != "meter_target":
            out += f'<g transform="matrix({" ".join(map(str, m))})" opacity="{alpha}">{b.symbols[symbol][4]}</g>'
    return f'<g transform="translate({x} {FLOOR}) scale({scale})">{out}</g>'


def infinity(x, y, scale):
    """The sign as one band, orange like the basin on the left and blue like the chamber on the right."""
    points = ((0, 0), (22, -34), (40, -44), (60, -44))

    def start(share):
        """First part of the curve that leaves the crossing, as three control points."""
        def mix(a, b):
            return tuple(u + (v - u) * share for u, v in zip(a, b))
        a, b, c = (mix(points[n], points[n + 1]) for n in range(3))
        d, e = mix(a, b), mix(b, c)
        return a, d, mix(d, e)

    def band(d):
        return "".join(f'<path d="{d}" fill="none" stroke="{colour}" stroke-width="{width}" stroke-linecap="round"/>'
                       for colour, width in ((LINE, 42), ("url(#band)", 28)))

    whole = "".join(f"M0 0C{s * 22} -34 {s * 40} -44 {s * 60} -44A44 44 0 0 {1 if s > 0 else 0} {s * 60} 44C{s * 40} 44 {s * 22} 34 0 0"
                    for s in (-1, 1))
    # The strand from the lower left to the upper right passes in front. Its colour reaches a little further than
    # its outline, otherwise a hairline shows where it ends.
    def strand(share):
        a, b, c = start(share)
        return (f"M{-c[0]} {-c[1]}C{-b[0]} {-b[1]} {-a[0]} {-a[1]} 0 0"
                f"C{a[0]} {a[1]} {b[0]} {b[1]} {c[0]} {c[1]}")

    s = band(whole)
    s += "".join(f'<path d="{strand(share)}" fill="none" stroke="{colour}" stroke-width="{width}"/>'
                 for share, colour, width in ((0.55, LINE, 42), (0.65, "url(#band)", 28)))
    s += stroke("M-38 -46Q-52 -54 -70 -50", "#eaa869", 7) + stroke("M46 -50Q58 -54 72 -50", "#9ccbdc", 7)
    return f'<g transform="translate({x} {y}) scale({scale})">{s}</g>'


def backdrop():
    """Tiled wall of a colony, lit from the middle, with rough rock below."""
    s = f'<rect width="{SIZE}" height="{SIZE}" fill="#d8cdb4"/>'
    s += "".join(stroke(f"M{i} 0V{FLOOR}M0 {i - 20}H{SIZE}", "#b9ad92", 4) for i in range(92, SIZE, 168))
    s += f'<rect width="{SIZE}" height="{SIZE}" fill="url(#light)"/>'
    ground = f"M-20 {FLOOR + 4}L60 {FLOOR - 6}L210 {FLOOR + 6}L380 {FLOOR - 2}L560 {FLOOR + 5}L760 {FLOOR - 5}L900 {FLOOR + 6}L1050 {FLOOR - 4}V1050H-20Z"
    s += path(ground, "#5b4a3a", 14)
    s += plain(f"M0 {FLOOR + 14}L210 {FLOOR + 18}L560 {FLOOR + 17}L1024 {FLOOR + 14}V{FLOOR + 34}L700 {FLOOR + 40}L300 {FLOOR + 34}L0 {FLOOR + 42}Z", "#8a7050")
    s += stroke(f"M120 1000l40 -34l50 14M640 990l60 -26l38 22M880 1004l46 -40", LINE, 8, 0.6)
    return s


def provisions(x, y):
    """A crate of food on the other side."""
    s = "".join(f'<circle cx="{cx}" cy="{cy}" r="24" fill="#b8394c" stroke="{LINE}" stroke-width="8"/>'
                + stroke(f"M{cx - 11} {cy - 9}q5 -8 13 -8", "#ea8792", 6) + path(f"M{cx} {cy - 22}q6 -18 24 -17q-5 17 -24 17Z", "#5d9a4d", 6)
                for cx, cy in ((-32, -102), (28, -102), (-2, -114)))
    s += path("M-66 -88H66V0H-66Z", METAL, 9) + plain("M-61 -83H61V-72H-61Z", METAL_LIGHT) + stroke("M-62 -44H62", LINE, 7)
    s += plain("M-61 -14H61V-5H-61Z", METAL_DARK)
    return f'<g transform="translate({x} {y})">{s}</g>'


def preview():
    basin = Building("basin", 2, basin_back(), rocks(), basin_front(), "#c8773a", "#eaa869", "")
    chamber = Building("chamber", 3, chamber_back(), food(), chamber_front(), "#4f8fa8", "#9ccbdc", "")
    scale = 1.40
    light = ('<defs><radialGradient id="light" cx="50%" cy="48%" r="72%"><stop offset="0" stop-color="#fff6dc" stop-opacity="0.75"/>'
             '<stop offset="0.55" stop-color="#d8cdb4" stop-opacity="0"/><stop offset="1" stop-color="#2e2a26" stop-opacity="0.62"/>'
             "</radialGradient>"
             '<linearGradient id="band" gradientUnits="userSpaceOnUse" x1="-30" y1="0" x2="30" y2="0"><stop offset="0" stop-color="#c8773a"/>'
             '<stop offset="1" stop-color="#4f8fa8"/></linearGradient></defs>')
    s = light + backdrop()
    s += building(basin, 418, scale) + building(chamber, 418 + 200 * scale, scale)
    # goods waiting to be put in
    s += rock(150, 862, 3.0, "#8b5a3c", "#c08558", -6) + rock(232, 880, 1.9, "#6d747c", "#a0a9b1", 10) + rock(86, 884, 1.7, "#c99a35", "#f0cd70", 14)
    s += provisions(930, FLOOR + 2)
    s += infinity(282, 232, 1.95)
    return (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {SIZE} {SIZE}" width="{SIZE}" height="{SIZE}">{s}</svg>\n')


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    pathlib.Path(sys.argv[1]).write_text(preview())
