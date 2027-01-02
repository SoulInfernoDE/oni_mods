"""Draws the buttons used in the READMEs and releases. Needs fontTools and Noto Sans Bold (SIL Open Font License).

Run: uv run --with fonttools assets/buttons/build_buttons.py
The text is turned into shapes, so the buttons look the same everywhere.
The pictures in icons/ are artwork from Oxygen Not Included, see icons/NOTICE.md.
"""
import re
import sys
from pathlib import Path
from xml.sax.saxutils import escape

from fontTools.pens.svgPathPen import SVGPathPen
from fontTools.pens.transformPen import TransformPen
from fontTools.ttLib import TTFont

FONT = TTFont(sys.argv[1] if len(sys.argv) > 1 else "/usr/share/fonts/truetype/noto/NotoSans-Bold.ttf")
GLYPHS, CMAP, UNITS = FONT.getGlyphSet(), FONT.getBestCmap(), FONT["head"].unitsPerEm
CAP_HEIGHT = FONT["OS/2"].sCapHeight / UNITS
OUTLINE, PLATE, PLATE_LIGHT, PLATE_DARK, LIGHT = "#231f20", "#e4d9bf", "#f5eedc", "#c3b596", "#fffaf0"
HEIGHT = 48

ICONS = {
    "boxes": "M8.5 3.5H15.5V10.5H8.5ZM3.5 13H10.5V20H3.5ZM13.5 13H20.5V20H13.5Z",
    "scales": "M12 3.5V20M7.5 20.5H16.5M4.5 6.5H19.5M4.5 6.5L2 13.5H7ZM19.5 6.5L17 13.5H22Z",
    "down": "M12 4V19M5.5 13L12 19.5L18.5 13",
    "checklist": "M3.5 6.5L5.5 8.5L9 4.5M3.5 15.5L5.5 17.5L9 13.5M13 6.5H20.5M13 15.5H20.5",
}
BUTTONS = {
    "workshop": ("hat", "#4f8fa8", "#7fb8cc", "Steam Workshop", "Steam Workshop"),
    "guide": ("graduate", "#5d9a4d", "#8fc47f", "Guide", "Anleitung"),
    "source": ("computer", "#5f6b76", "#8f9ba6", "Source code", "Quellcode"),
    "release": ("truck", "#c8773a", "#eaa869", "Latest release", "Neuestes Release"),
    "issue": ("sad", "#b8394c", "#e0707f", "Bugs and ideas", "Fehler und Ideen"),
    "development": ("tools", "#83745a", "#b0a080", "Development", "Entwicklung"),
    "releases": ("boxes", "#c8773a", "#eaa869", "All releases", "Alle Releases"),
    "license": ("scales", "#7a5a8c", "#a98bbb", "MIT License", "MIT-Lizenz"),
    "testing": ("checklist", "#4f8fa8", "#7fb8cc", "Test checklist", "Prüfliste"),
    "mods": ("duplicants", "#3f8f86", "#74bdb4", "All my mods", "Alle meine Mods"),
}

# Small ones for links within a sentence. One label: the same in both languages.
INLINE = {
    "workshop": ("hat", "#4f8fa8", "Steam Workshop"),
    "ethan-plays": ("television", "#5f6b76", "Ethan Plays"),
    "video-storage": ("sandstone", "#c8773a", "Infinite solid, liquid, gas storage", "Infinite Solid, Liquid, Gas Storage"),
    "video-food": ("muffin", "#5d9a4d", "Infinite food storage", "Infinite Food Storage"),
    "dotnet": ("tools", "#83745a", ".NET SDK"),
    "repository": ("computer", "#5f6b76", "original repository", "ursprüngliche Repository"),
    "plib": ("gears", "#83745a", "PLib"),
    "license": ("scales", "#7a5a8c", "MIT license", "MIT-Lizenz"),
    "readme": ("graduate", "#5d9a4d", "README"),
    "below": ("down", "#4f8fa8", "below", "unten"),
}


def picture(name, x, y, size):
    """A drawn symbol or artwork of the game, centered in a square."""
    if name in ICONS:
        scale = size / 27
        return (f'<g transform="translate({x + size / 2 - 12 * scale:.2f} {y + size / 2 - 12 * scale:.2f}) scale({scale:.3f})" fill="none" stroke-linecap="round" stroke-linejoin="round">'
                f'<path d="{ICONS[name]}" stroke="{OUTLINE}" stroke-width="6"/><path d="{ICONS[name]}" stroke="{LIGHT}" stroke-width="2.6"/></g>')
    source = (Path(__file__).parent / "icons" / f"{name}.svg").read_text(encoding="utf-8")
    width, height = map(float, re.search(r'viewBox="0 0 (\S+) (\S+)"', source).groups())
    scale = size / max(width, height)
    outline = f' stroke="{OUTLINE}" stroke-width="26" stroke-linejoin="round" paint-order="stroke"' if name == "truck" else ""
    return (f'<g transform="translate({x + (size - width * scale) / 2:.2f} {y + (size - height * scale) / 2:.2f}) scale({scale:.4f})"{outline}>'
            + re.search(r"<svg[^>]*>(.*)</svg>", source, re.S).group(1) + "</g>")


def text(string, x, size, color, height=HEIGHT):
    """The text as one path, and where it ends."""
    scale, path = size / UNITS, ""
    baseline = height / 2 + CAP_HEIGHT * size / 2
    for char in string:
        glyph, pen = GLYPHS[CMAP[ord(char)]], SVGPathPen(GLYPHS, ntos=lambda v: f"{v:.1f}".rstrip("0").rstrip("."))
        glyph.draw(TransformPen(pen, (scale, 0, 0, -scale, x, baseline)))
        path += pen.getCommands()
        x += glyph.width * scale
    return f'<path d="{path}" fill="{color}"/>', x


def svg(width, label, body, height=HEIGHT):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{height}" viewBox="0 0 {width} {height}" role="img" '
            f'aria-label="{escape(label)}">{body}</svg>\n')


def button(icon, color, light, label):
    drawn, end = text(label, 60, 19, OUTLINE)
    width = round(end + 22)
    body = (
        f'<clipPath id="c"><rect x="3" y="3" width="{width - 6}" height="42" rx="10"/></clipPath><g clip-path="url(#c)">'
        f'<path d="M0 0H{width}V48H0Z" fill="{PLATE}"/><path d="M0 3H{width}V9H0Z" fill="{PLATE_LIGHT}"/><path d="M0 40H{width}V48H0Z" fill="{PLATE_DARK}"/>'
        f'<path d="M0 0H48V48H0Z" fill="{color}"/><path d="M0 3H48V9H0Z" fill="{light}"/><path d="M0 40H48V48H0Z" fill="{OUTLINE}" fill-opacity="0.22"/></g>'
        f'<path d="M48 4V44" stroke="{OUTLINE}" stroke-width="4"/>'
        f'<rect x="3" y="3" width="{width - 6}" height="42" rx="10" fill="none" stroke="{OUTLINE}" stroke-width="4"/>'
        f'<g fill="#83745a" stroke="{OUTLINE}" stroke-width="1.5"><circle cx="{width - 12.5}" cy="14" r="2.4"/><circle cx="{width - 12.5}" cy="34" r="2.4"/></g>'
        f'{picture(icon, 9, 7.5, 33)}{drawn}')
    return svg(width, label, body)


def inline(icon, color, label):
    drawn, end = text(label, 34, 15, OUTLINE, 26)
    width = round(end + 9)
    body = (
        f'<clipPath id="c"><rect x="1" y="1" width="{width - 2}" height="24" rx="6"/></clipPath><g clip-path="url(#c)"><path d="M0 0H{width}V26H0Z" fill="{PLATE}"/>'
        f'<path d="M0 0H{width}V4H0Z" fill="{PLATE_LIGHT}"/><path d="M0 23H{width}V26H0Z" fill="{PLATE_DARK}"/><path d="M0 0H27V26H0Z" fill="{color}"/></g>'
        f'<path d="M27.5 1V25" stroke="{OUTLINE}" stroke-width="2"/><rect x="1" y="1" width="{width - 2}" height="24" rx="6" fill="none" stroke="{OUTLINE}" stroke-width="2"/>'
        f'{picture(icon, 4.5, 3, 20)}{drawn}')
    return svg(width, label, body, 26)


def game():
    """The lettering of the game's logo, its two lines side by side so that it stays readable at the height of a line of text."""
    source = (Path(__file__).parent / "icons" / "logo.svg").read_text(encoding="utf-8")
    x, drawn = 7, ""
    for box, shapes in re.findall(r'<g id="\w+" data-box="([^"]+)">(.*?)</g>(?=<g id|</svg>)', source, re.S):
        left, top, width, height = map(int, box.split())
        scale = 17 / height
        drawn += f'<g transform="translate({x - left * scale:.2f} {4.5 - top * scale:.2f}) scale({scale:.5f})">{shapes}</g>'
        x += width * scale + 5
    width = round(x + 2)
    body = (
        f'<clipPath id="c"><rect x="1" y="1" width="{width - 2}" height="24" rx="6"/></clipPath><g clip-path="url(#c)"><path d="M0 0H{width}V26H0Z" fill="#4f8fa8"/>'
        f'<path d="M0 0H{width}V4H0Z" fill="#7fb8cc"/><path d="M0 23H{width}V26H0Z" fill="{OUTLINE}" fill-opacity="0.25"/></g>'
        f'<rect x="1" y="1" width="{width - 2}" height="24" rx="6" fill="none" stroke="{OUTLINE}" stroke-width="2"/>{drawn}')
    return svg(width, "Oxygen Not Included", body, 26)


def runs_on(label, left, right, logo):
    """A tile with the logo of an operating system in color, its name and a check mark."""
    height, panel = 88, 92
    drawn, end = text(label, panel + 20, 34, "#ffffff", height)
    check = end + 36
    width = round(check + 34)
    body = (
        f'<defs><linearGradient id="r" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="{left}"/><stop offset="1" stop-color="{right}"/></linearGradient>'
        f'<clipPath id="c"><rect x="2" y="2" width="{width - 4}" height="{height - 4}" rx="20"/></clipPath></defs>'
        f'<g clip-path="url(#c)"><path d="M0 0H{width}V{height}H0Z" fill="url(#r)"/><path d="M0 0H{panel}V{height}H0Z" fill="#ffffff"/></g>'
        f'<rect x="2" y="2" width="{width - 4}" height="{height - 4}" rx="20" fill="none" stroke="{left}" stroke-width="4"/>{logo}{drawn}'
        f'<circle cx="{check:.1f}" cy="44" r="17" fill="#2fb344" stroke="#ffffff" stroke-width="3.500"/>'
        f'<path d="M{check - 7.5:.1f} 44.500L{check - 2:.1f} 50L{check + 8:.1f} 38.500" fill="none" stroke="#ffffff" stroke-width="4.500" stroke-linecap="round" stroke-linejoin="round"/>')
    return svg(width, label, body, height)


WINDOWS = ('<defs><linearGradient id="w" gradientUnits="userSpaceOnUse" x1="22" y1="18" x2="74" y2="70"><stop offset="0" stop-color="#5fd0ff"/><stop offset="1" stop-color="#0067c0"/></linearGradient></defs>'
           '<path d="M21 18H46V43H21ZM49 18H74V43H49ZM21 46H46V71H21ZM49 46H74V71H49Z" fill="url(#w)"/>')


def language(label, active):
    fill, light, ink = ("#c8773a", "#eaa869", LIGHT) if active else (PLATE, PLATE_LIGHT, "#6b5f4a")
    _, end = text(label, 20, 18, ink)
    width = 112
    drawn, _ = text(label, 20 + (width - 20 - end) / 2, 18, ink)
    body = (f'<clipPath id="c"><rect x="3" y="3" width="{width - 6}" height="42" rx="21"/></clipPath><g clip-path="url(#c)"><path d="M0 0H{width}V48H0Z" fill="{fill}"/>'
            f'<path d="M0 3H{width}V9H0Z" fill="{light}"/><path d="M0 40H{width}V48H0Z" fill="{OUTLINE}" fill-opacity="0.18"/></g>'
            f'<rect x="3" y="3" width="{width - 6}" height="42" rx="21" fill="none" stroke="{OUTLINE}" stroke-width="4"/>{drawn}')
    return svg(width, label, body)


folder = Path(__file__).parent
for name, (icon, color, light, english, german) in BUTTONS.items():
    for code, label in (("en", english), ("de", german)):
        (folder / f"{name}-{code}.svg").write_text(button(icon, color, light, label), encoding="utf-8")
(folder / "inline-game.svg").write_text(game(), encoding="utf-8")
for name, (icon, color, *labels) in INLINE.items():
    for suffix, label in zip(("-en", "-de") if len(labels) == 2 else ("",), labels):
        (folder / f"inline-{name}{suffix}.svg").write_text(inline(icon, color, label), encoding="utf-8")
for code, label in (("en", "English"), ("de", "Deutsch")):
    for state in (True, False):
        (folder / f"language-{code}{'-active' if state else ''}.svg").write_text(language(label, state), encoding="utf-8")
tux = re.search(r"<svg[^>]*>(.*)</svg>", (folder / "icons" / "tux.svg").read_text(encoding="utf-8"), re.S).group(1)
(folder / "runs-on-windows.svg").write_text(runs_on("Windows", "#0067c0", "#1b93e8", WINDOWS), encoding="utf-8")
(folder / "runs-on-linux.svg").write_text(runs_on("Linux", "#2b3138", "#56606c", f'<g transform="translate(18 9) scale(0.6)">{tux}</g>'), encoding="utf-8")
