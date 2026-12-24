"""Combat potion sprites (item 20x28 + buff icon 32x32). Data comes from the potion list; run from the mod root."""
import json
import os
import sys
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(__file__))
from sigils import outline, shade  # noqa: E402

D = 'Content/Items/Potions/'
GLASS = (205, 225, 240, 190)


def rgba(c, a=255):
    return tuple(c[:3]) + (a,)


def bottle(color, tier):
    img = Image.new('RGBA', (20, 28), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    cork = (150, 105, 65, 255) if tier < 4 else (200, 170, 90, 255) if tier < 7 else (230, 220, 255, 255)
    shape = tier % 4
    if shape == 0:      # round flask
        d.rectangle([8, 1, 11, 3], fill=cork)
        d.rectangle([8, 4, 11, 9], fill=GLASS)
        d.ellipse([2, 8, 17, 26], fill=GLASS)
        d.ellipse([3, 13, 16, 25], fill=rgba(color))
        d.ellipse([3, 13, 16, 17], fill=rgba(shade(color, 1.25)))
    elif shape == 1:    # tall vial
        d.rectangle([7, 1, 12, 3], fill=cork)
        d.rounded_rectangle([5, 4, 14, 26], 3, fill=GLASS)
        d.rounded_rectangle([6, 10, 13, 25], 2, fill=rgba(color))
        d.rectangle([6, 10, 13, 11], fill=rgba(shade(color, 1.25)))
    elif shape == 2:    # conical flask
        d.rectangle([8, 1, 11, 3], fill=cork)
        d.rectangle([8, 4, 11, 10], fill=GLASS)
        d.polygon([(8, 10), (11, 10), (18, 26), (1, 26)], fill=GLASS)
        d.polygon([(6, 15), (13, 15), (17, 25), (2, 25)], fill=rgba(color))
        d.line([(6, 15), (13, 15)], fill=rgba(shade(color, 1.25)))
    else:               # square bottle
        d.rectangle([7, 1, 12, 3], fill=cork)
        d.rectangle([8, 4, 11, 7], fill=GLASS)
        d.rounded_rectangle([3, 7, 16, 26], 2, fill=GLASS)
        d.rectangle([4, 12, 15, 25], fill=rgba(color))
        d.rectangle([4, 12, 15, 13], fill=rgba(shade(color, 1.25)))
    d.line([(5, 14), (5, 20)], fill=(255, 255, 255, 200))
    if tier >= 7:
        d.point([(15, 9), (16, 8), (14, 8)], fill=(255, 250, 200, 255))
    return outline(img)


def icon(color, tier):
    img = Image.new('RGBA', (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    frame = (120, 90, 60) if tier < 4 else (150, 110, 190) if tier < 7 else (220, 190, 90)
    d.rounded_rectangle([0, 0, 31, 31], 5, fill=rgba(shade(frame, 0.5)))
    d.rounded_rectangle([2, 2, 29, 29], 4, fill=rgba(shade(color, 0.35)))
    b = bottle(color, tier)
    img.alpha_composite(b, (6, 2))
    return img


def main(spec):
    data = json.load(open(spec))
    sheet = Image.new('RGBA', (10 * 56, 4 * 36), (34, 32, 44, 255))
    for i, p in enumerate(data):
        b = bottle(p['color'], p['tier'])
        b.save(D + p['cls'] + '.png')
        ic = icon(p['color'], p['tier'])
        ic.save(D + p['cls'] + 'Buff.png')
        sheet.alpha_composite(b, ((i % 10) * 56 + 2, (i // 10) * 36 + 4))
        sheet.alpha_composite(ic, ((i % 10) * 56 + 22, (i // 10) * 36 + 2))
    sheet.resize((sheet.width * 2, sheet.height * 2), Image.NEAREST).save('/tmp/gen15.png')


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else 'tools/sprites/potions.json')
