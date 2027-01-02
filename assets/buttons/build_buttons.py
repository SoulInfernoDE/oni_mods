"""Draws the buttons used in the READMEs and releases. Needs fontTools and Noto Sans Bold (SIL Open Font License).

Run: uv run --with fonttools assets/buttons/build_buttons.py
The text is turned into shapes, so the buttons look the same everywhere.
"""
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
    "download": "M12 3V14M7 9.5L12 14.5L17 9.5M3.5 16V20.5H20.5V16",
    "book": "M12 6.5C9 4.5 6 4.5 3 5.5V18.5C6 17.5 9 17.5 12 19.5C15 17.5 18 17.5 21 18.5V5.5C18 4.5 15 4.5 12 6.5V19.5",
    "code": "M7.5 6.5L2.5 12L7.5 17.5M16.5 6.5L21.5 12L16.5 17.5M13.6 4.5L10.4 19.5",
    "box": "M3.5 7.8L12 3.2L20.5 7.8V16.4L12 21L3.5 16.4ZM3.5 7.8L12 12.4L20.5 7.8M12 12.4V21",
    "speech": "M3.5 4H20.5V16H12.5L7.5 20.5V16H3.5ZM12 7V10.6M12 13V13.1",
    "wrench": "M14.9 4.2A5 5 0 0 0 10.2 10.8L3.9 17.1A2.1 2.1 0 0 0 6.9 20.1L13.2 13.8A5 5 0 0 0 19.8 9.1L16.8 12L13.3 10.7L12 7.2Z",
    "boxes": "M8.5 3.5H15.5V10.5H8.5ZM3.5 13H10.5V20H3.5ZM13.5 13H20.5V20H13.5Z",
    "scales": "M12 3.5V20M7.5 20.5H16.5M4.5 6.5H19.5M4.5 6.5L2 13.5H7ZM19.5 6.5L17 13.5H22Z",
    "checklist": "M3.5 6.5L5.5 8.5L9 4.5M3.5 15.5L5.5 17.5L9 13.5M13 6.5H20.5M13 15.5H20.5",
    "puzzle": "M4 8.5H7.8A2.7 2.7 0 1 1 12.7 8.5H16V12A2.7 2.7 0 1 1 16 17V20.5H4Z",
}
BUTTONS = {
    "workshop": ("download", "#4f8fa8", "#7fb8cc", "Steam Workshop", "Steam Workshop"),
    "guide": ("book", "#5d9a4d", "#8fc47f", "Guide", "Anleitung"),
    "source": ("code", "#5f6b76", "#8f9ba6", "Source code", "Quellcode"),
    "release": ("box", "#c8773a", "#eaa869", "Latest release", "Neuestes Release"),
    "issue": ("speech", "#b8394c", "#e0707f", "Bugs and ideas", "Fehler und Ideen"),
    "development": ("wrench", "#83745a", "#b0a080", "Development", "Entwicklung"),
    "releases": ("boxes", "#c8773a", "#eaa869", "All releases", "Alle Releases"),
    "license": ("scales", "#7a5a8c", "#a98bbb", "MIT License", "MIT-Lizenz"),
    "testing": ("checklist", "#4f8fa8", "#7fb8cc", "Test checklist", "Prüfliste"),
    "mods": ("puzzle", "#c8773a", "#eaa869", "All my mods", "Alle meine Mods"),
}


def text(string, x, size, color):
    """The text as one path, and where it ends."""
    scale, path = size / UNITS, ""
    baseline = HEIGHT / 2 + CAP_HEIGHT * size / 2
    for char in string:
        glyph, pen = GLYPHS[CMAP[ord(char)]], SVGPathPen(GLYPHS, ntos=lambda v: f"{v:.1f}".rstrip("0").rstrip("."))
        glyph.draw(TransformPen(pen, (scale, 0, 0, -scale, x, baseline)))
        path += pen.getCommands()
        x += glyph.width * scale
    return f'<path d="{path}" fill="{color}"/>', x


def svg(width, label, body):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{HEIGHT}" viewBox="0 0 {width} {HEIGHT}" role="img" '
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
        f'<g transform="translate(13.5 12)" fill="none" stroke-linecap="round" stroke-linejoin="round"><path d="{ICONS[icon]}" stroke="{OUTLINE}" stroke-width="6"/>'
        f'<path d="{ICONS[icon]}" stroke="{LIGHT}" stroke-width="2.6"/></g>{drawn}')
    return svg(width, label, body)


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
for code, label in (("en", "English"), ("de", "Deutsch")):
    for state in (True, False):
        (folder / f"language-{code}{'-active' if state else ''}.svg").write_text(language(label, state), encoding="utf-8")
