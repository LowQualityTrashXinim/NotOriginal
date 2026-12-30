"""The six dimensions after the Mirage Hall: doors, pedestals, the things their rules need and the items that open them.
Drawn at half size and doubled, like the rest."""
import math, os
from PIL import Image, ImageDraw
D, I = 'Common/Dimensions/Art/', 'Content/Items/Dimensions/'
done = []


def c(h): return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)
def new(w, h):
    im = Image.new('RGBA', (w, h), (0, 0, 0, 0)); return im, ImageDraw.Draw(im)
def save(im, path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.resize((im.width * 2, im.height * 2), Image.NEAREST).save(path); done.append(im)


OUT = c('1c1626')
# name: stone lit, stone, stone dark, accent lit, accent, accent dark
P = {
    'Undercap': tuple(map(c, ('d8d2ee', '9d93c4', '5f5590', 'a8c8ff', '4f78e0', '2b3f96'))),
    'Belfry': tuple(map(c, ('9a7f8c', '5d4a5c', '3a2c3c', 'ffd27a', 'e07a30', '94401c'))),
    'DrownedChoir': tuple(map(c, ('ffd3c0', 'e08c84', '9c4f60', 'c4f6f2', '4fbcc8', '1f6c8a'))),
    'EndlessArchive': tuple(map(c, ('8c9cd0', '55629c', '333c6c', 'e4c8ff', '9a62dc', '5a3090'))),
    'Totality': tuple(map(c, ('7a74a0', '454062', '28243c', 'fff0b8', 'ffb648', 'b0601c'))),
    'BlankPage': tuple(map(c, ('ffffff', 'dfe2ea', 'a4aabc', '9cd0ff', '4a8ede', '24508e'))),
}


def pedestal(n):
    L, M, K, AL, A, AD = P[n]
    im, d = new(22, 15)
    d.rectangle([0, 0, 21, 4], fill=OUT); d.rectangle([1, 1, 20, 3], fill=M); d.line([(1, 1), (20, 1)], fill=L)
    d.rectangle([4, 4, 17, 11], fill=OUT); d.rectangle([5, 5, 16, 11], fill=M); d.line([(5, 5), (16, 5)], fill=K); d.line([(16, 5), (16, 11)], fill=K)
    d.rectangle([9, 6, 12, 9], fill=AD); d.rectangle([10, 7, 11, 8], fill=AL)
    d.rectangle([1, 11, 20, 14], fill=OUT); d.rectangle([2, 12, 19, 13], fill=M); d.line([(2, 12), (19, 12)], fill=L)
    save(im, f'{D}{n}Pedestal.png')


for n in P: pedestal(n)

# ================================================================ Undercap
L, M, K, AL, A, AD = P['Undercap']
im, d = new(30, 34)   # a door in a stem, under a cap
d.rectangle([5, 11, 24, 33], fill=OUT); d.rectangle([6, 11, 23, 32], fill=M); d.line([(6, 13), (6, 32)], fill=L); d.line([(23, 13), (23, 32)], fill=K); d.line([(22, 13), (22, 32)], fill=K)
d.pieslice([9, 16, 20, 27], 180, 360, fill=OUT); d.rectangle([9, 21, 20, 33], fill=OUT); d.pieslice([10, 17, 19, 26], 180, 360, fill=AD); d.rectangle([10, 21, 19, 32], fill=AD)
d.line([(10, 22), (10, 32)], fill=A); d.line([(14, 18), (14, 32)], fill=OUT); d.rectangle([17, 25, 18, 26], fill=AL)
d.pieslice([0, 0, 29, 25], 180, 360, fill=OUT); d.rectangle([0, 12, 29, 14], fill=OUT); d.pieslice([1, 1, 28, 24], 180, 360, fill=A); d.rectangle([1, 12, 28, 13], fill=AD)
d.arc([3, 2, 26, 22], 190, 270, fill=AL)
for x, y, s in ((8, 5, 2), (17, 3, 2), (22, 8, 2), (13, 9, 1)): d.ellipse([x, y, x + s, y + s], fill=AL)
save(im, D + 'UndercapDoor.png')
im, d = new(42, 30)   # cap: top at its row, stem and threads below
d.rectangle([17, 11, 24, 24], fill=OUT); d.rectangle([18, 11, 23, 24], fill=M); d.line([(18, 12), (18, 24)], fill=L); d.line([(23, 12), (23, 24)], fill=K)
for x, y in ((18, 28), (20, 26), (22, 29), (23, 26)): d.line([(x, 24), (x, y)], fill=M)
d.pieslice([0, 0, 41, 20], 180, 360, fill=OUT); d.rectangle([0, 10, 41, 12], fill=OUT); d.pieslice([1, 1, 40, 19], 180, 360, fill=A); d.rectangle([1, 10, 40, 11], fill=AD)
d.arc([4, 2, 37, 18], 195, 275, fill=AL)
for x, y, w in ((9, 5, 3), (18, 3, 4), (28, 5, 3), (34, 8, 2), (14, 8, 2)): d.ellipse([x, y, x + w, y + 2], fill=AL)
save(im, D + 'UndercapCap.png')
im, d = new(16, 20)   # pod
d.line([(8, 0), (8, 4)], fill=K); d.line([(7, 0), (7, 4)], fill=M); d.ellipse([1, 3, 14, 18], fill=OUT); d.ellipse([2, 4, 13, 17], fill=A); d.ellipse([3, 5, 8, 11], fill=AL); d.arc([2, 4, 13, 17], 20, 120, fill=AD)
for x, y in ((6, 13), (10, 9), (10, 14)): d.point((x, y), fill=L)
save(im, D + 'UndercapPod.png')
im, d = new(18, 18)   # parasol
d.line([(9, 6), (9, 15)], fill=OUT, width=3); d.line([(9, 6), (9, 15)], fill=M); d.arc([5, 12, 9, 17], 0, 180, fill=OUT); d.point((6, 16), fill=M); d.point((7, 16), fill=M)
d.pieslice([0, 1, 17, 14], 180, 360, fill=OUT); d.pieslice([1, 2, 16, 13], 180, 360, fill=A); d.line([(1, 7), (16, 7)], fill=AD); d.arc([3, 3, 14, 11], 190, 260, fill=AL)
for p in ((6, 4), (11, 4), (13, 6), (8, 6)): d.point(p, fill=AL)
save(im, I + 'CapParasol.png')

# ================================================================ Belfry
L, M, K, AL, A, AD = P['Belfry']


def bell(d, x, y, w, h):
    d.polygon([(x + w * .3, y), (x + w * .7, y), (x + w * .8, y + h * .6), (x + w, y + h * .9), (x, y + h * .9), (x + w * .2, y + h * .6)], fill=OUT)
    d.polygon([(x + w * .34, y + 1), (x + w * .66, y + 1), (x + w * .74, y + h * .6), (x + w * .92, y + h * .84), (x + w * .08, y + h * .84), (x + w * .26, y + h * .6)], fill=A)
    d.line([(x + w * .38, y + 2), (x + w * .3, y + h * .65)], fill=AL); d.line([(x + w * .66, y + 2), (x + w * .74, y + h * .7)], fill=AD)
    d.line([(x + w * .1, y + h * .8), (x + w * .9, y + h * .8)], fill=AD)
    d.ellipse([x + w * .42, y + h * .84, x + w * .58, y + h], fill=OUT)


im, d = new(28, 36)
d.polygon([(0, 35), (0, 12), (14, 0), (27, 12), (27, 35)], fill=OUT); d.polygon([(1, 35), (1, 13), (14, 1), (26, 13), (26, 35)], fill=M)
d.line([(1, 13), (13, 2)], fill=L); d.line([(1, 14), (1, 34)], fill=L); d.line([(26, 14), (26, 34)], fill=K)
bell(d, 9, 4, 9, 9)
d.rectangle([5, 15, 22, 35], fill=OUT); d.rectangle([6, 16, 21, 34], fill=AD); d.line([(13, 16), (13, 34)], fill=OUT); d.line([(14, 16), (14, 34)], fill=OUT)
for y in (18, 25, 32): d.line([(6, y), (21, y)], fill=K); d.point((7, y), fill=AL); d.point((20, y), fill=AL)
d.point((11, 27), fill=AL); d.point((16, 27), fill=AL); d.line([(0, 35), (27, 35)], fill=OUT)
save(im, D + 'BelfryDoor.png')
im, d = new(30, 34); d.rectangle([13, 0, 16, 4], fill=OUT); d.rectangle([14, 0, 15, 4], fill=L); bell(d, 1, 3, 28, 30); save(im, D + 'BelfryBell.png')
im, d = new(16, 52)   # lit over snuffed
for f in (0, 1):
    o = f * 26
    d.line([(5, o + 17), (3, o + 25)], fill=OUT, width=2); d.line([(10, o + 17), (12, o + 25)], fill=OUT, width=2)
    d.pieslice([0, o + 7, 15, o + 21], 0, 180, fill=OUT); d.pieslice([1, o + 8, 14, o + 20], 0, 180, fill=M); d.line([(1, o + 14), (14, o + 14)], fill=L)
    if f == 0:
        d.polygon([(3, 13), (4, 7), (6, 9), (8, 1), (10, 8), (12, 6), (12, 13)], fill=AD); d.polygon([(4, 13), (5, 9), (7, 10), (8, 4), (10, 10), (11, 13)], fill=A); d.polygon([(6, 13), (8, 8), (9, 13)], fill=AL)
    else: d.line([(3, o + 13), (12, o + 13)], fill=K); d.point((6, o + 12), fill=AD)
save(im, D + 'BelfryBrazier.png')
im, d = new(16, 18)   # a coil of bell rope with a clapper
ROPE, RL, RD = c('c89a5c'), c('ecc88a'), c('8a6234')
for r, col in ((7, OUT), (6, ROPE), (3, OUT), (2, (0, 0, 0, 0))): d.ellipse([7 - r, 7 - r, 7 + r, 7 + r], fill=col)
for a in range(0, 360, 36): x, y = 7 + 4.6 * math.cos(math.radians(a)), 7 + 4.6 * math.sin(math.radians(a)); d.point((round(x), round(y)), fill=RD); d.point((round(x) - 1, round(y) - 1), fill=RL)
d.line([(12, 8), (12, 13)], fill=OUT, width=3); d.line([(12, 8), (12, 13)], fill=ROPE); d.ellipse([9, 12, 15, 17], fill=OUT); d.ellipse([10, 13, 14, 16], fill=A); d.point((11, 14), fill=AL)
save(im, I + 'BelfryRope.png')

# ================================================================ Drowned Choir
L, M, K, AL, A, AD = P['DrownedChoir']


def shell(d, cx, base, r, cols):
    li, mi, da = cols
    d.pieslice([cx - r, base - r * 1.75, cx + r, base + r * .25], 160, 380, fill=OUT); d.pieslice([cx - r + 1, base - r * 1.75 + 1, cx + r - 1, base + r * .25 - 1], 160, 380, fill=mi)
    for k in range(-3, 4):
        a = math.radians(-90 + k * 26); d.line([(cx, base - 1), (cx + math.cos(a) * r * .86, base - r * .75 + math.sin(a) * r * .86)], fill=li if k < 1 else da)
    d.rectangle([cx - r * .3, base - 2, cx + r * .3, base], fill=OUT); d.line([(cx - r * .3 + 1, base - 1), (cx + r * .3 - 1, base - 1)], fill=mi)


im, d = new(32, 34); shell(d, 15.5, 33, 16, (L, M, K))
d.pieslice([8, 13, 23, 28], 180, 360, fill=OUT); d.rectangle([8, 20, 23, 33], fill=OUT); d.pieslice([9, 14, 22, 27], 180, 360, fill=AD); d.rectangle([9, 20, 22, 32], fill=AD)
for y in (19, 23, 27, 31): d.arc([9, y - 2, 15, y + 2], 0, 180, fill=A); d.arc([15, y - 2, 21, y + 2], 0, 180, fill=A)
d.ellipse([14, 16, 17, 19], fill=AL); save(im, D + 'DrownedChoirDoor.png')
G = (c('ffffff'), c('d6d6de'), c('9696a6'))   # tinted in game
im, d = new(20, 19); shell(d, 9.5, 18, 9.5, G); save(im, D + 'DrownedChoirShell.png')
im, d = new(18, 18); d.line([(3, 15), (15, 3)], fill=OUT, width=4); d.line([(3, 15), (15, 3)], fill=L, width=2); d.line([(4, 15), (15, 4)], fill=M)
d.ellipse([0, 11, 6, 17], fill=OUT); d.ellipse([1, 12, 5, 16], fill=A); d.point((2, 13), fill=AL)
d.arc([10, 0, 17, 7], 100, 330, fill=A); d.point((15, 2), fill=AL); save(im, I + 'ChoirBaton.png')

# ================================================================ Endless Archive
L, M, K, AL, A, AD = P['EndlessArchive']
PAPER, PD = c('efe6d0'), c('b8a888')
im, d = new(28, 36)   # a book as tall as you
d.rounded_rectangle([0, 0, 27, 35], 2, fill=OUT); d.rounded_rectangle([1, 1, 26, 34], 1, fill=AD); d.rectangle([22, 2, 25, 33], fill=PAPER)
for y in range(3, 33, 2): d.line([(23, y), (25, y)], fill=PD)
d.rectangle([1, 1, 21, 34], fill=AD); d.rectangle([1, 1, 4, 34], fill=K); d.line([(1, 1), (1, 34)], fill=M); d.line([(21, 1), (21, 34)], fill=OUT)
for y in (5, 28): d.rectangle([5, y, 20, y + 1], fill=A)
d.ellipse([7, 12, 18, 23], fill=OUT); d.ellipse([8, 13, 17, 22], fill=A); d.ellipse([11, 14, 14, 21], fill=OUT); d.point((12, 16), fill=AL); d.arc([8, 13, 17, 22], 180, 280, fill=AL)
save(im, D + 'EndlessArchiveDoor.png')
im, d = new(28, 5); d.rectangle([0, 1, 27, 4], fill=OUT); d.rectangle([1, 2, 26, 4], fill=M); d.line([(1, 2), (26, 2)], fill=L); d.rectangle([5, 0, 22, 2], fill=A); d.line([(5, 0), (22, 0)], fill=AL); save(im, D + 'EndlessArchivePlate.png')
im, d = new(13, 16); d.polygon([(0, 0), (9, 0), (12, 3), (12, 15), (0, 15)], fill=OUT); d.polygon([(1, 1), (8, 1), (11, 4), (11, 14), (1, 14)], fill=PAPER); d.polygon([(8, 1), (8, 4), (11, 4)], fill=PD)
for y, w in ((4, 5), (6, 8), (8, 7), (10, 8), (12, 4)): d.line([(2, y), (1 + w, y)], fill=A)
save(im, D + 'EndlessArchivePage.png')
im, d = new(18, 14); d.rounded_rectangle([0, 0, 17, 13], 2, fill=OUT); d.rounded_rectangle([1, 1, 16, 12], 1, fill=PAPER); d.rectangle([1, 2, 16, 4], fill=A); d.line([(1, 2), (16, 2)], fill=AL)
for y, w in ((7, 7), (9, 5), (11, 7)): d.line([(3, y), (2 + w, y)], fill=PD)
d.ellipse([11, 6, 15, 10], fill=AD); d.point((13, 8), fill=AL); save(im, I + 'LibraryCard.png')

# ================================================================ Totality
L, M, K, AL, A, AD = P['Totality']
im, d = new(34, 36)   # a dark sun you walk into
for k in range(16):
    a = k * math.pi / 8; r = 17 if k % 2 == 0 else 15; d.line([(16.5, 17), (16.5 + math.cos(a) * r, 17 + math.sin(a) * r)], fill=AD if k % 2 else A, width=2)
d.ellipse([3, 3, 30, 31], fill=A); d.ellipse([4, 4, 29, 30], fill=AL); d.ellipse([6, 6, 27, 28], fill=OUT); d.ellipse([8, 8, 25, 26], fill=K)
for p in ((13, 12), (20, 15), (15, 20), (18, 10)): d.point(p, fill=AL)
d.rectangle([4, 30, 29, 35], fill=OUT); d.rectangle([5, 31, 28, 32], fill=L); d.rectangle([5, 33, 28, 34], fill=M); save(im, D + 'TotalityDoor.png')
im, d = new(14, 60)   # lit over dark
for f in (0, 1):
    o = f * 30
    d.rectangle([6, o + 13, 7, o + 27], fill=M); d.line([(5, o + 13), (5, o + 27)], fill=OUT); d.line([(8, o + 13), (8, o + 27)], fill=OUT); d.rectangle([2, o + 27, 11, o + 29], fill=OUT); d.line([(3, o + 28), (10, o + 28)], fill=L)
    d.rectangle([2, o + 3, 11, o + 13], fill=OUT); d.rectangle([3, o + 4, 10, o + 12], fill=AL if f == 0 else K); d.polygon([(1, o + 3), (12, o + 3), (7, o), (6, o)], fill=OUT); d.line([(4, o + 2), (9, o + 2)], fill=L)
    if f == 0: d.rectangle([5, 6, 8, 12], fill=A); d.rectangle([6, 8, 7, 12], fill=c('ffffff'))
    d.line([(6, o + 4), (6, o + 5)], fill=OUT)
save(im, D + 'TotalityLamp.png')
im, d = new(16, 18); d.arc([4, 0, 11, 7], 180, 360, fill=L); d.rectangle([2, 4, 13, 6], fill=OUT); d.line([(3, 5), (12, 5)], fill=L); d.rectangle([3, 6, 12, 14], fill=OUT); d.rectangle([4, 7, 11, 13], fill=c('5a1420'))
d.ellipse([5, 8, 10, 13], fill=A); d.ellipse([6, 8, 10, 12], fill=OUT); d.rectangle([2, 14, 13, 16], fill=OUT); d.line([(3, 15), (12, 15)], fill=M); save(im, I + 'DarkroomLantern.png')

# ================================================================ Blank Page
L, M, K, AL, A, AD = P['BlankPage']
im, d = new(26, 34)   # a door someone has drawn
d.rectangle([1, 1, 24, 33], fill=L); d.rectangle([3, 3, 22, 33], fill=M)
for x in range(0, 26):
    if x % 5 != 4: d.point((x, 0), fill=AD); d.point((x, 1), fill=A)
for y in range(0, 34):
    if y % 5 != 4: d.point((0, y), fill=AD); d.point((25, y), fill=AD); d.point((1, y), fill=A); d.point((24, y), fill=A)
for y0, y1 in ((5, 15), (18, 29)): d.rectangle([5, y0, 20, y1], outline=A)
d.line([(6, 28), (19, 19)], fill=AL); d.line([(6, 14), (19, 6)], fill=AL); d.ellipse([18, 15, 21, 18], fill=AD); d.line([(0, 33), (25, 33)], fill=AD); save(im, D + 'BlankPageDoor.png')
im, d = new(11, 18); d.line([(5, 9), (5, 17)], fill=OUT, width=3); d.line([(5, 9), (5, 16)], fill=K); d.ellipse([0, 0, 10, 10], fill=OUT); d.ellipse([1, 1, 9, 9], fill=c('e0503c')); d.ellipse([2, 2, 5, 5], fill=c('ffb09c')); save(im, D + 'BlankPagePin.png')
im, d = new(21, 21)   # an eight-pointed rose
for k in range(8):
    a = k * math.pi / 4; r = 10 if k % 2 == 0 else 6; b = 2.6; q = a + math.pi / 2
    d.polygon([(10 + math.cos(a) * r, 10 + math.sin(a) * r), (10 + math.cos(q) * b, 10 + math.sin(q) * b), (10 - math.cos(q) * b, 10 - math.sin(q) * b)], fill=AD if k % 2 else A)
d.ellipse([7, 7, 13, 13], fill=OUT); d.ellipse([8, 8, 12, 12], fill=AL); d.point((10, 10), fill=L); save(im, D + 'BlankPageSeal.png')
im, d = new(20, 16); d.rectangle([2, 1, 17, 14], fill=OUT); d.rectangle([3, 2, 16, 13], fill=L); d.rectangle([0, 0, 4, 15], fill=OUT); d.rectangle([1, 1, 3, 14], fill=M); d.rectangle([15, 0, 19, 15], fill=OUT); d.rectangle([16, 1, 18, 14], fill=M)
d.line([(1, 1), (1, 14)], fill=L); d.line([(18, 1), (18, 14)], fill=K)
for x in range(6, 14, 2): d.point((x, 5 + x % 4), fill=AL)
d.line([(11, 9), (13, 11)], fill=c('e0503c')); d.line([(13, 9), (11, 11)], fill=c('e0503c')); save(im, I + 'BlankMap.png')

W = 330; s = Image.new('RGBA', (W, 230), (70, 74, 90, 255)); x = y = 4; row = 0
for i in done:
    if x + i.width > W - 4: x, y, row = 4, y + row + 4, 0
    s.alpha_composite(i, (x, y)); x += i.width + 5; row = max(row, i.height)
s = s.crop((0, 0, W, y + row + 4)); s.resize((s.width * 4, s.height * 4), Image.NEAREST).save('/tmp/gen31.png'); print(len(done), s.size)
