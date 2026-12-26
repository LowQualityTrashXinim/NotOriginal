"""Debuff icons for Living On Edge (32x32). Run from the mod root."""
import os, sys
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(__file__))
from sigils import glyph, shade  # noqa: E402

ICONS = {  # name: (background, [(icon, colour, x, y)])
    'Frostbitten': ((34, 62, 98), [('drop', (170, 225, 255), 16, 16)]),
    'Heatstroke': ((104, 44, 20), [('sun', (255, 190, 70), 16, 16)]),
    'HuntedByTheDark': ((22, 14, 34), [('eye', (235, 70, 80), 16, 16)]),
    'Choking': ((36, 66, 34), [('skull', (190, 235, 130), 16, 16)]),
    'Blighted': ((70, 26, 66), [('heart', (190, 90, 180), 16, 16)]),
    'OpenWound': ((78, 18, 24), [('drop', (235, 50, 60), 16, 16)]),
    'Shaken': ((70, 62, 30), [('shield', (240, 215, 110), 16, 16)]),
}
prev = Image.new('RGBA', (len(ICONS) * 36, 36), (40, 36, 50, 255))
for i, (name, (bg, parts)) in enumerate(ICONS.items()):
    img = Image.new('RGBA', (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rectangle([1, 0, 30, 31], fill=(16, 12, 20, 255)); d.rectangle([0, 1, 31, 30], fill=(16, 12, 20, 255))
    d.rectangle([2, 2, 29, 29], fill=shade(bg, 1.6))   # the red-hot rim shared by every Edge debuff sits on top
    d.rectangle([2, 2, 29, 29], outline=(190, 50, 50, 255))
    d.rectangle([4, 4, 27, 27], fill=bg + (255,))
    big = Image.new('RGBA', (16, 16), (0, 0, 0, 0))
    for icon, c, _, _ in parts:
        glyph(ImageDraw.Draw(big), icon, c + (255,), 8, 8)
    big = big.crop(big.getbbox()).resize([v * 3 // 2 for v in big.crop(big.getbbox()).size], Image.NEAREST)
    img.alpha_composite(big, ((32 - big.width) // 2, (32 - big.height) // 2))
    img.save(f'Content/Buffs/Edge/{name}.png')
    prev.alpha_composite(img, (i * 36 + 2, 2))
prev.resize((prev.width * 4, prev.height * 4), Image.NEAREST).save('/tmp/gen20.png')
