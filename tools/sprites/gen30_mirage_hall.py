"""Mirage Hall: door, chest (closed over open), pedestal and the Mirage Doorknob. Drawn at half size and doubled, like the rest."""
import os
from PIL import Image, ImageDraw
D, I = 'Common/Dimensions/Art/', 'Content/Items/Dimensions/'
OUT, STONE, LIT, DIM, DARK = (44, 28, 22, 255), (196, 158, 98, 255), (230, 200, 138, 255), (150, 112, 68, 255), (98, 70, 46, 255)
TEAL, TEAL_L, TEAL_D = (62, 150, 150, 255), (128, 214, 200, 255), (34, 92, 100, 255)
GOLD, GOLD_L, GOLD_D = (240, 188, 70, 255), (255, 236, 158, 255), (172, 112, 34, 255)


def new(w, h):
    im = Image.new('RGBA', (w, h), (0, 0, 0, 0)); return im, ImageDraw.Draw(im)


def save(im, path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.resize((im.width * 2, im.height * 2), Image.NEAREST).save(path); return im


# door: a stone arch, two leaves with an inlaid eye
im, d = new(26, 34)
d.pieslice([0, 0, 25, 25], 180, 360, fill=OUT); d.rectangle([0, 12, 25, 33], fill=OUT)
d.pieslice([1, 1, 24, 24], 180, 360, fill=STONE); d.rectangle([1, 12, 24, 32], fill=STONE)
d.line([(1, 13), (1, 31)], fill=LIT); d.line([(24, 13), (24, 31)], fill=DIM)
for y in (17, 22, 27): d.line([(1, y), (4, y)], fill=DIM); d.line([(21, y), (24, y)], fill=DARK)
for p in ((4, 5), (8, 2), (16, 2), (20, 5)): d.point(p, fill=DIM)
d.pieslice([5, 5, 20, 20], 180, 360, fill=OUT); d.rectangle([5, 13, 20, 32], fill=OUT)
d.pieslice([6, 6, 19, 19], 180, 360, fill=TEAL); d.rectangle([6, 13, 19, 32], fill=TEAL)
d.line([(6, 13), (6, 32)], fill=TEAL_L); d.line([(19, 13), (19, 32)], fill=TEAL_D); d.line([(18, 12), (18, 32)], fill=TEAL_D)
d.line([(12, 6), (12, 32)], fill=OUT); d.line([(13, 6), (13, 32)], fill=TEAL_D)
d.ellipse([8, 11, 17, 17], fill=GOLD_D); d.ellipse([9, 12, 16, 16], fill=GOLD_L); d.rectangle([12, 12, 13, 16], fill=OUT)
for x in (10, 15): d.rectangle([x, 22, x, 24], fill=GOLD); d.point((x, 22), fill=GOLD_L)
d.rectangle([8, 28, 10, 29], fill=TEAL_D); d.rectangle([15, 28, 17, 29], fill=TEAL_D)
d.rectangle([0, 32, 25, 33], fill=OUT); d.line([(1, 32), (24, 32)], fill=DIM)
door = save(im, D + 'MirageHallDoor.png')

# chest: closed over open
im, d = new(20, 36)
for f in (0, 1):
    o = f * 18
    d.rectangle([1, o + 8, 18, o + 17], fill=OUT); d.rectangle([2, o + 9, 17, o + 16], fill=TEAL)
    d.line([(2, o + 16), (17, o + 16)], fill=TEAL_D); d.line([(2, o + 9), (2, o + 16)], fill=TEAL_L)
    for x in (4, 14): d.rectangle([x, o + 9, x + 1, o + 16], fill=GOLD); d.line([(x, o + 16), (x + 1, o + 16)], fill=GOLD_D)
    if f == 0:
        d.rounded_rectangle([1, 2, 18, 10], 3, fill=OUT); d.rounded_rectangle([2, 3, 17, 9], 2, fill=TEAL)
        d.line([(4, 3), (15, 3)], fill=TEAL_L); d.line([(2, 9), (17, 9)], fill=OUT)
        for x in (4, 14): d.rectangle([x, 3, x + 1, 8], fill=GOLD); d.point((x, 3), fill=GOLD_L)
        d.rectangle([8, 7, 11, 12], fill=OUT); d.rectangle([9, 8, 10, 11], fill=GOLD_L)
    else:
        d.rounded_rectangle([1, o, 18, o + 6], 2, fill=OUT); d.rectangle([2, o + 1, 17, o + 4], fill=TEAL_D); d.line([(3, o + 1), (16, o + 1)], fill=TEAL)
        d.rectangle([2, o + 6, 17, o + 9], fill=DARK)
        for x in range(3, 17, 2): d.point((x, o + 8), fill=GOLD_L); d.point((x + 1, o + 9), fill=GOLD)
chest = save(im, D + 'HallChest.png')

# pedestal
im, d = new(22, 15)
d.rectangle([0, 0, 21, 4], fill=OUT); d.rectangle([1, 1, 20, 3], fill=STONE); d.line([(1, 1), (20, 1)], fill=LIT)
d.rectangle([4, 4, 17, 11], fill=OUT); d.rectangle([5, 5, 16, 11], fill=STONE); d.line([(5, 5), (16, 5)], fill=DIM); d.line([(16, 5), (16, 11)], fill=DIM)
d.rectangle([9, 6, 12, 9], fill=TEAL_D); d.rectangle([10, 7, 11, 8], fill=TEAL_L)
d.rectangle([1, 11, 20, 14], fill=OUT); d.rectangle([2, 12, 19, 13], fill=STONE); d.line([(2, 12), (19, 12)], fill=LIT)
ped = save(im, D + 'MirageHallPedestal.png')

# doorknob on its plate
im, d = new(15, 15)
d.rounded_rectangle([1, 0, 9, 14], 2, fill=OUT); d.rounded_rectangle([2, 1, 8, 13], 1, fill=TEAL); d.line([(2, 2), (2, 12)], fill=TEAL_L); d.line([(8, 3), (8, 12)], fill=TEAL_D)
d.point((5, 2), fill=GOLD); d.point((5, 12), fill=GOLD)
d.ellipse([4, 3, 13, 11], fill=OUT); d.ellipse([5, 4, 12, 10], fill=GOLD); d.ellipse([6, 5, 9, 7], fill=GOLD_L); d.line([(7, 10), (11, 9)], fill=GOLD_D); d.point((12, 7), fill=GOLD_D)
knob = save(im, I + 'MirageDoorknob.png')

s = Image.new('RGBA', (100, 40), (70, 54, 36, 255)); x = 2
for i in (door, chest, ped, knob): s.alpha_composite(i, (x, 2)); x += i.width + 4
s.resize((800, 320), Image.NEAREST).save('/tmp/gen30.png')
