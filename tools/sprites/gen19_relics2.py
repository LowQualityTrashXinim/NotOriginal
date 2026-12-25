"""Second set of relic sprites (v0.22): Skyrend Halberd, Thunderclap Revolver, Aurora Scepter (+ bolt), Verdict Lash
(+ whip sheet). Run from tools/sprites. Same gold-and-ivory relic language as gen12, each with its own accent."""
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pixel import *  # noqa: F401,F403
from gen12_relics import GOLD, IVORY, STEELB, WOODR, EMBERG, RUNE, OUT, save

SKY = ramp('10284a', '1e4e86', '3a86c8', '7cc4f0', 'd8f2ff')
COPPER = ramp('3a1a0a', '6e3414', 'a85a26', 'd88a48', 'f8c890')
DARK = ramp('101018', '22222e', '3a3a4a', '5c5c70', '8a8aa0')
AUR = [hexc('6effaa'), hexc('6ebeff'), hexc('ff82dc')]
LEATHER = ramp('2a1408', '4a2410', '6e3a1c', '94582e', 'b87a48')


def diag(img, x0, y0, n, col_fn, width=1):
    """A 45-degree run up-right from (x0, y0), n pixels long."""
    for i in range(n):
        for w in range(width):
            put(img, x0 + i + w, y0 - i, col_fn(i, w))


def halberd():
    """64x64 polearm pointing up-right, butt at the bottom-left."""
    img = canvas(64, 64)
    # shaft
    diag(img, 1, 62, 46, lambda i, w: WOODR[3] if w == 0 else WOODR[2], 2)
    for i in range(6, 44, 7):
        put(img, 1 + i, 62 - i, GOLD[3]); put(img, 2 + i, 62 - i, GOLD[2])
    ellipse(img, (0, 59, 4, 63), GOLD[3])
    # gold collar
    ellipse(img, (44, 14, 50, 20), GOLD[2]); put(img, 47, 17, RUNE)
    # spear tip
    poly(img, [(48, 15), (63, 0), (52, 19)], STEELB[3])
    poly(img, [(48, 15), (63, 0), (56, 6)], STEELB[4])
    # axe blade (crescent on the lower-right side of the head)
    poly(img, [(46, 22), (52, 16), (60, 22), (60, 32), (52, 34)], SKY[2])
    poly(img, [(50, 22), (54, 18), (59, 23), (59, 30), (54, 31)], SKY[3])
    line(img, [(59, 22), (59, 31)], SKY[4])
    # back spike
    poly(img, [(42, 14), (36, 6), (45, 12)], STEELB[2])
    put(img, 53, 25, RUNE); put(img, 55, 27, RUNE)
    outline(img, OUT)
    return glow(img, hexc('9ad8ff'), 1, 0.25)


def halberd_held():
    """104x26 held halberd pointing right; the grip (where the hand holds it) is at x=38, y=13."""
    img = canvas(104, 26)
    rect(img, (2, 12, 80, 13), WOODR[3])
    rect(img, (2, 14, 80, 14), WOODR[2])
    for x in range(10, 78, 9):
        rect(img, (x, 12, x + 1, 14), GOLD[3])
    rect(img, (33, 11, 43, 15), LEATHER[3])         # leather grip wrap
    for x in range(34, 43, 2):
        put(img, x, 11, LEATHER[4])
    ellipse(img, (0, 10, 5, 16), GOLD[3]); put(img, 2, 13, RUNE)   # butt cap
    rect(img, (78, 10, 83, 16), GOLD[2]); rect(img, (79, 11, 82, 11), GOLD[4]); put(img, 80, 13, RUNE)  # collar
    poly(img, [(83, 10), (103, 13), (83, 16)], STEELB[3])  # spear tip
    poly(img, [(83, 10), (103, 13), (83, 13)], STEELB[4])
    poly(img, [(76, 16), (90, 16), (94, 20), (92, 25), (80, 24), (76, 20)], SKY[2])  # axe blade (underside)
    poly(img, [(79, 17), (89, 17), (92, 20), (90, 23), (81, 22)], SKY[3])
    line(img, [(91, 20), (89, 24)], SKY[4])
    poly(img, [(77, 10), (72, 2), (82, 10)], STEELB[2])  # back spike (top)
    put(img, 84, 20, RUNE); put(img, 87, 19, RUNE)
    outline(img, OUT)
    return glow(img, hexc('9ad8ff'), 1, 0.2)


def revolver():
    """40x24 revolver facing right, grip at the bottom-left."""
    img = canvas(40, 24)
    rect(img, (14, 5, 38, 9), DARK[3])       # barrel
    rect(img, (14, 5, 38, 6), DARK[4])
    rect(img, (36, 3, 37, 4), GOLD[3])       # front sight
    rect(img, (10, 4, 22, 13), COPPER[2])    # frame
    rect(img, (10, 4, 22, 6), COPPER[3])
    ellipse(img, (13, 6, 21, 13), DARK[2])   # cylinder
    for (x, y) in [(15, 8), (18, 8), (15, 11), (18, 11)]:
        put(img, x, y, DARK[0])
    put(img, 17, 9, GOLD[4])
    poly(img, [(8, 4), (12, 2), (12, 5)], DARK[3])  # hammer
    # grip
    poly(img, [(9, 11), (16, 11), (12, 23), (3, 22)], WOODR[2])
    poly(img, [(10, 12), (14, 12), (11, 21), (6, 20)], WOODR[3])
    ellipse(img, (8, 15, 11, 18), GOLD[3]); put(img, 9, 16, RUNE)
    # trigger guard
    line(img, [(16, 13), (18, 16), (22, 16), (22, 13)], GOLD[2])
    put(img, 19, 13, DARK[4])
    # lightning inlay on the barrel
    line(img, [(24, 7), (27, 6), (29, 8), (32, 7)], GOLD[4])
    outline(img, OUT)
    return glow(img, hexc('ffe28a'), 1, 0.2)


def scepter():
    """44x44 staff pointing up-right with an aurora crystal crown."""
    img = canvas(44, 44)
    diag(img, 1, 42, 30, lambda i, w: IVORY[3] if w == 0 else IVORY[2], 2)
    for i in range(4, 28, 6):
        put(img, 1 + i, 42 - i, GOLD[3])
    ellipse(img, (0, 39, 4, 43), GOLD[3])
    # crown prongs
    line(img, [(28, 15), (30, 6)], GOLD[3], 2)
    line(img, [(28, 15), (37, 13)], GOLD[3], 2)
    ellipse(img, (27, 12, 33, 18), GOLD[2])
    # crystal: three-hued diamond
    poly(img, [(35, 2), (42, 9), (35, 16), (28, 9)], AUR[1])
    poly(img, [(35, 2), (42, 9), (35, 9)], AUR[0])
    poly(img, [(28, 9), (35, 16), (35, 9)], AUR[2])
    line(img, [(33, 5), (31, 8)], hexc('ffffff'))
    outline(img, OUT)
    return glow(img, hexc('a0ffe0'), 2, 0.3)


def bolt():
    img = canvas(14, 14)
    ellipse(img, (1, 3, 12, 10), hexc('ffffff', 120))
    ellipse(img, (3, 4, 11, 9), hexc('ffffff', 220))
    ellipse(img, (6, 5, 10, 8), hexc('ffffff'))
    return img


def lash_icon():
    """36x36 coiled whip with a gold handle."""
    img = canvas(36, 36)
    for k in range(3):
        r = 13 - k * 3.5
        pts = [(19 + r * math.cos(a / 20 * math.tau), 15 + r * 0.8 * math.sin(a / 20 * math.tau)) for a in range(21)]
        line(img, pts, LEATHER[3 - k % 2], 2)
    line(img, [(19 + 13, 15), (33, 26), (30, 33)], LEATHER[3], 2)
    poly(img, [(29, 32), (34, 33), (31, 35)], GOLD[3])
    # handle
    line(img, [(3, 33), (12, 24)], GOLD[2], 4)
    line(img, [(4, 32), (11, 25)], GOLD[3], 1)
    ellipse(img, (1, 31, 6, 36), GOLD[3]); put(img, 3, 33, RUNE)
    ellipse(img, (10, 21, 15, 26), GOLD[3]); put(img, 12, 23, hexc('ff7a5a'))
    outline(img, OUT)
    return glow(img, EMBERG, 1, 0.2)


def lash_sheet():
    """10x92 whip sheet: handle (26), three segments (16 each), tip (18)."""
    img = canvas(10, 92)
    rect(img, (3, 0, 6, 20), GOLD[2]); rect(img, (4, 0, 5, 20), GOLD[3])
    ellipse(img, (2, 18, 7, 24), GOLD[3]); put(img, 4, 21, RUNE)
    for i, (y, col) in enumerate([(26, LEATHER[3]), (42, LEATHER[2]), (58, LEATHER[3])]):
        rect(img, (3, y, 6, y + 15), col)
        rect(img, (4, y, 4, y + 15), LEATHER[4])
        put(img, 5, y + 8, GOLD[3 + i % 2])
    poly(img, [(4, 74), (6, 74), (8, 86), (5, 91), (2, 86)], GOLD[3])
    poly(img, [(5, 76), (6, 76), (7, 86), (5, 89)], GOLD[4])
    put(img, 5, 84, RUNE)
    outline(img, OUT)
    return img


save(halberd(), 'Items/Relics/SkyrendHalberd')
save(halberd_held(), 'Items/Relics/SkyrendStrike')
save(revolver(), 'Items/Relics/ThunderclapRevolver')
save(scepter(), 'Items/Relics/AuroraScepter')
save(bolt(), 'Items/Relics/AuroraBolt')
save(lash_icon(), 'Items/Relics/VerdictLash')
save(lash_sheet(), 'Items/Relics/VerdictLashWhip')

from PIL import Image
names = ['SkyrendStrike', 'SkyrendHalberd', 'ThunderclapRevolver', 'AuroraScepter', 'AuroraBolt', 'VerdictLash', 'VerdictLashWhip']
ims = [Image.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Content', 'Items', 'Relics', n + '.png')) for n in names]
W = sum(i.width for i in ims) + 10 * len(ims) + 10
prev = Image.new('RGBA', (W, 100), (40, 36, 50, 255))
x = 10
for i in ims:
    prev.alpha_composite(i, (x, 4)); x += i.width + 10
prev.resize((W * 4, 400), Image.NEAREST).save('/tmp/gen19.png')
