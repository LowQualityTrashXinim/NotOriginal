"""Roguelike mode sprites: Descent Sigil, Wandering Peddler, Boss Seal tile. Run from the mod root."""
import math
import os
import sys
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(__file__))
from sigils import outline  # noqa: E402


def sigil():
    img = Image.new('RGBA', (26, 26), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.ellipse([1, 1, 24, 24], fill=(60, 30, 90, 255))
    d.ellipse([3, 3, 22, 22], fill=(110, 60, 160, 255))
    for k in range(3):
        r = 9 - k * 3
        d.arc([12.5 - r, 12.5 - r, 12.5 + r, 12.5 + r], 200 + k * 40, 520 + k * 40, fill=(230, 200, 255, 255), width=1)
    d.polygon([(10, 14), (16, 14), (13, 19)], fill=(255, 230, 140, 255))
    d.rectangle([12, 8, 13, 14], fill=(255, 230, 140, 255))
    return outline(img)


def peddler():
    W, H = 34, 48
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    cloak = (90, 70, 60, 255)
    dark = (55, 42, 38, 255)
    # backpack
    d.rounded_rectangle([3, 14, 13, 34], 3, fill=(130, 95, 55, 255))
    d.rectangle([4, 20, 12, 22], fill=(90, 60, 35, 255))
    d.ellipse([2, 8, 9, 15], fill=(150, 120, 70, 255))  # rolled blanket
    # body / cloak
    d.polygon([(11, 16), (25, 16), (28, 46), (8, 46)], fill=cloak)
    d.line([(18, 18), (18, 45)], fill=dark)
    # belt + pouches
    d.rectangle([10, 30, 26, 32], fill=(60, 40, 30, 255))
    d.ellipse([21, 31, 26, 37], fill=(170, 140, 60, 255))
    # hood + face
    d.ellipse([11, 3, 26, 19], fill=dark)
    d.ellipse([13, 6, 24, 18], fill=cloak)
    d.ellipse([16, 9, 23, 17], fill=(30, 22, 20, 255))
    d.point([(18, 12), (21, 12)], fill=(255, 210, 120, 255))
    # lantern in hand
    d.line([(27, 24), (30, 30)], fill=(120, 110, 100, 255))
    d.rectangle([28, 30, 32, 36], fill=(255, 200, 90, 255))
    d.rectangle([28, 30, 32, 30], fill=(90, 80, 70, 255))
    # boots
    d.rectangle([11, 45, 16, 47], fill=(40, 30, 25, 255))
    d.rectangle([20, 45, 25, 47], fill=(40, 30, 25, 255))
    return outline(img)


def seal_sheet():
    sheet = Image.new('RGBA', (288, 270), (0, 0, 0, 0))
    tile = Image.new('RGBA', (16, 16), (0, 0, 0, 0))
    d = ImageDraw.Draw(tile)
    d.rectangle([0, 0, 15, 15], fill=(80, 30, 120, 200))
    d.rectangle([1, 1, 14, 14], fill=(130, 60, 190, 170))
    for i in range(-16, 16, 5):
        d.line([(i, 0), (i + 15, 15)], fill=(210, 160, 255, 200))
    d.rectangle([0, 0, 15, 15], outline=(230, 200, 255, 230))
    for gx in range(16):
        for gy in range(15):
            sheet.paste(tile, (gx * 18, gy * 18))
    return sheet


if __name__ == '__main__':
    sigil().save('Content/Items/Roguelike/DescentSigil.png')
    peddler().save('Content/NPCs/Roguelike/WanderingPeddler.png')
    seal_sheet().save('Content/Tiles/Roguelike/BossSeal.png')
    prev = Image.new('RGBA', (120, 60), (34, 32, 44, 255))
    for i, p in enumerate(['Content/Items/Roguelike/DescentSigil.png', 'Content/NPCs/Roguelike/WanderingPeddler.png']):
        im = Image.open(p)
        prev.paste(im, (6 + i * 40, 6), im)
    seal = Image.open('Content/Tiles/Roguelike/BossSeal.png').crop((0, 0, 34, 34))
    prev.paste(seal, (84, 6), seal)
    prev.resize((480, 240), Image.NEAREST).save('/tmp/gen14.png')
