"""Rune sprites: 100 runes (tablet by tier + sigil icon), Blank Rune, Runebreaker Chisel, Rune Etcher (item + 3x2 tile).
Run from the mod root."""
import json
import os
import sys
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(__file__))
from sigils import glyph, outline, shade, TINT  # noqa: E402

D = 'Content/Items/Runes/'
STONE = {1: (128, 124, 138), 2: (150, 112, 90), 3: (120, 100, 170), 4: (90, 140, 100), 5: (70, 60, 110)}
RIM = {1: (170, 168, 180), 2: (210, 150, 90), 3: (200, 160, 255), 4: (170, 230, 140), 5: (255, 210, 120)}


def rgba(c, a=255):
    return tuple(c[:3]) + (a,)


def rune(tier, icon, tint):
    img = Image.new('RGBA', (26, 26), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    s, r = STONE[tier], RIM[tier]
    shape = [(13, 1), (23, 7), (23, 19), (13, 25), (3, 19), (3, 7)] if tier % 2 else [(5, 2), (21, 2), (24, 13), (21, 24), (5, 24), (2, 13)]
    d.polygon(shape, fill=rgba(shade(s, 0.6)))
    inner = [(x + (1 if x < 13 else -1 if x > 13 else 0), y + (1 if y < 13 else -1 if y > 13 else 0)) for x, y in shape]
    d.polygon(inner, fill=rgba(s))
    d.line(inner + [inner[0]], fill=rgba(r), width=1)
    glyph(d, icon, rgba(TINT[tint]), 13, 13)
    d.point([(8, 6), (9, 6)], fill=rgba(shade(s, 1.4)))
    return outline(img)


def blank():
    img = Image.new('RGBA', (22, 22), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.polygon([(11, 1), (20, 6), (20, 16), (11, 21), (2, 16), (2, 6)], fill=(100, 98, 110, 255))
    d.polygon([(11, 3), (18, 7), (18, 15), (11, 19), (4, 15), (4, 7)], fill=(140, 138, 150, 255))
    d.point([(7, 6), (8, 6)], fill=(190, 190, 200, 255))
    return outline(img)


def chisel():
    img = Image.new('RGBA', (26, 26), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.line([(4, 22), (13, 13)], fill=(130, 90, 55, 255), width=4)
    d.polygon([(12, 12), (19, 5), (22, 4), (21, 7), (14, 14)], fill=(190, 195, 210, 255))
    d.line([(19, 5), (22, 4)], fill=(240, 245, 255, 255))
    d.point([(16, 16), (18, 13), (20, 17)], fill=(150, 190, 255, 255))
    return outline(img)


def etcher_art():
    """The 3x2 furniture drawn at 48x32 (no gaps)."""
    img = Image.new('RGBA', (48, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rectangle([2, 12, 45, 17], fill=(110, 80, 55, 255))
    d.rectangle([4, 18, 8, 31], fill=(90, 65, 45, 255))
    d.rectangle([39, 18, 43, 31], fill=(90, 65, 45, 255))
    d.rectangle([2, 12, 45, 13], fill=(150, 115, 80, 255))
    d.polygon([(16, 12), (22, 3), (28, 3), (32, 12)], fill=(130, 128, 140, 255))
    d.line([(21, 7), (27, 7)], fill=(130, 190, 255, 255))
    d.line([(24, 5), (24, 10)], fill=(130, 190, 255, 255))
    d.ellipse([35, 6, 41, 12], fill=(100, 98, 110, 255))
    d.line([(6, 11), (12, 5)], fill=(120, 85, 50, 255), width=2)
    d.polygon([(11, 6), (14, 3), (15, 4), (12, 7)], fill=(200, 205, 220, 255))
    return img


def etcher_sheet(art):
    sheet = Image.new('RGBA', (54, 36), (0, 0, 0, 0))
    for cx in range(3):
        for cy in range(2):
            h = 16 if cy == 0 else 16
            tile = art.crop((cx * 16, cy * 16, cx * 16 + 16, cy * 16 + h))
            sheet.paste(tile, (cx * 18, cy * 18))
    return sheet


if __name__ == '__main__':
    data = json.load(open('tools/sprites/runes.json'))
    prev = Image.new('RGBA', (20 * 30, 5 * 30 + 30), (34, 32, 44, 255))
    for i, r in enumerate(data):
        im = rune(r['tier'], r['icon'], r['tint'])
        im.save(D + r['cls'] + '.png')
        prev.alpha_composite(im, ((i % 20) * 30 + 2, (i // 20) * 30 + 2))
    blank().save(D + 'BlankRune.png')
    chisel().save(D + 'RunebreakerChisel.png')
    art = etcher_art()
    art.resize((32, 22), Image.NEAREST)
    item = art.crop((0, 0, 48, 32)).resize((32, 22), Image.NEAREST)
    item.save(D + 'RuneEtcherItem.png')
    etcher_sheet(art).save('Content/Tiles/RuneEtcher.png')
    for j, p in enumerate([D + 'BlankRune.png', D + 'RunebreakerChisel.png', D + 'RuneEtcherItem.png', 'Content/Tiles/RuneEtcher.png']):
        im = Image.open(p)
        prev.alpha_composite(im, (2 + j * 60, 152))
    prev.resize((prev.width * 2, prev.height * 2), Image.NEAREST).save('/tmp/gen16.png')
