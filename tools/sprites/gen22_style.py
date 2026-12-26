"""Playstyle items (v0.25), from tools/sprites/style.json: accessories 26x26, held items 32x32, potions, Empowerments and spell cards.
The item's name picks the motif, its element the colours, its tier the metal and the trimmings. Run from the mod root."""
import json, math, os, re, sys, zlib
sys.path.insert(0, os.path.dirname(__file__))
from PIL import Image, ImageDraw
from pixel import canvas, hexc, line, mix, outline, poly, put, ramp, rect, ellipse  # noqa: E402
from gen21_gear import G, M, OUT, W, fist, gem, metal, ring, sparks, tiara  # noqa: E402
from gen15_potions import bottle, icon as buff_icon  # noqa: E402
import sigils  # noqa: E402

M['gore'] = ramp('2a0408', '5a0c16', '96182a', 'd03848', 'ff8c90'); M['wood'] = ramp('24140a', '4a2c16', '7c4e28', 'a8743e', 'd4a466')
M['rose'] = ramp('4a1030', '86264e', 'c85080', 'f088b0', 'ffd0e0'); M['cloth'] = ramp('1c1a28', '34303f', '565066', '80789a', 'b4accc'); M['leather'] = ramp('2a1608', '4e2c12', '7a4a22', 'a66e3a', 'd09a62')
LOOKS = {'fire': ('ember hell hell ember solar', 'fire'), 'ice': ('silver lead crystal ecto stardust', 'spark'), 'ink': ('dusk dusk void void nebula', 'void'), 'star': ('tin gold platinum hallow stardust', 'gold'),
         'light': ('silver gold crystal hallow solar', 'diamond'), 'void': ('dusk lead void dusk nebula', 'pink'), 'water': ('lead verdigris ecto lead vortex', 'sapphire'), 'elec': ('copper steel lead hallow vortex', 'spark'),
         'music': ('tin gold platinum gold nebula', 'pink'), 'steel': ('iron steel silver platinum platinum', 'ruby'), 'spore': ('verdigris dusk verdigris chloro vortex', 'leaf'), 'lunar': ('silver dusk ecto ecto stardust', 'moon'),
         'bone': ('bone bone bone bone nebula', 'ruby'), 'sand': ('tin honey gold honey solar', 'amber'), 'petal': ('rose rose rose hallow nebula', 'pink'), 'brass': ('copper gold ember gold solar', 'topaz'),
         'leaf': ('tungsten verdigris chloro chloro chloro', 'emerald'), 'blood': ('gore gore gore gore solar', 'blood')}
gold = M['gold']


def cut(img, *box): ImageDraw.Draw(img).ellipse(box, fill=(0, 0, 0, 0))
def lay(img, fn, m): img.alpha_composite(metal(fn, m)); return img


# ---- motifs: fn(metal, gem, tier 0-4) -> 26x26
def doll(m, g, t):
    i = metal(lambda i: (ellipse(i, (7, 1, 18, 12), W), poly(i, [(9, 11), (16, 11), (18, 20), (7, 20)], W), line(i, [(3, 13), (22, 13)], W, 3), line(i, [(9, 20), (8, 24)], W, 3), line(i, [(16, 20), (17, 24)], W, 3)), m)
    put(i, 10, 6, OUT); put(i, 15, 6, OUT); line(i, [(11, 9), (14, 9)], OUT); gem(i, 13, 15, 1 + (t > 2), g)
    if t: line(i, [(19, 7), (15, 12)], M['silver'][4])
    if t > 1: poly(i, [(8, 3), (6, 0), (12, 1)], g[1]); poly(i, [(17, 3), (19, 0), (13, 1)], g[1])
    if t > 2: rect(i, (8, 18, 17, 19), gold[3]); put(i, 10, 6, g[2]); put(i, 15, 6, g[2])
    if t > 3: [line(i, [(13, 0), e], G['fire'][2]) for e in ((10, 3), (16, 3))]
    return i
def lantern(m, g, t):
    i = canvas(26, 26); rect(i, (7, 8, 18, 20), mix(g[1], W, .2)[:3] + (190,)); ellipse(i, (9, 10, 16, 18), g[2]); poly(i, [(13, 9), (15, 14), (13, 17), (11, 14)], g[1])
    lay(i, lambda i: (poly(i, [(5, 8), (20, 8), (16, 4), (9, 4)], W), rect(i, (5, 20, 20, 23), W), rect(i, (6, 8, 7, 20), W), rect(i, (18, 8, 19, 20), W)), m)
    line(i, [(10, 4), (10, 1), (15, 1), (15, 4)], m[3])
    if t > 1: rect(i, (12, 8, 13, 20), m[1])
    return i
def belt(m, g, t):
    i = metal(lambda i: poly(i, [(0, 9), (12, 12), (25, 9), (25, 16), (12, 20), (0, 16)], W), M['leather'] if t < 3 else M['cloth'])
    lay(i, lambda i: rect(i, (7, 8, 18, 21), W), m); rect(i, (10, 11, 15, 18), m[0]); gem(i, 13, 14, 2 + (t > 2), g)
    for x in (3, 22): put(i, x, 13, m[4])
    return i
def bell(m, g, t):
    i = metal(lambda i: (ellipse(i, (10, 1, 15, 6), W), poly(i, [(9, 5), (16, 5), (19, 16), (23, 20), (2, 20), (6, 16)], W)), m); cut(i, 12, 2, 13, 4)
    ellipse(i, (11, 19, 15, 23), m[1]); line(i, [(5, 17), (20, 17)], m[1]); gem(i, 13, 11, 2 + (t > 2), g); return i
def pin(m, g, t):
    n = 5 + t; i = metal(lambda i: (line(i, [(4, 22), (21, 5)], W, 2), poly(i, [(13 + (10 if k % 2 == 0 else 5) * math.cos(math.pi * k / n - 1.57), 12 + (10 if k % 2 == 0 else 5) * math.sin(math.pi * k / n - 1.57)) for k in range(2 * n)], W)), m)
    gem(i, 13, 12, 3 + (t > 3), g); return i
def boots(m, g, t):
    i = canvas(26, 26)
    for x, y in ((10, 0), (0, 2)):
        lay(i, lambda i: poly(i, [(x + 3, y + 2), (x + 9, y + 2), (x + 9, y + 13), (x + 15, y + 17), (x + 15, y + 21), (x + 2, y + 21)], W), m if t > 1 else M['leather']); rect(i, (x + 2, y + 20, x + 15, y + 21), m[1]); rect(i, (x + 3, y + 3, x + 9, y + 5), m[4])
    gem(i, 6, 12, 1 + (t > 2), g); return i
def seed(m, g, t):
    i = metal(lambda i: ellipse(i, (5, 7, 20, 24), W), m); line(i, [(9, 12), (8, 18)], m[4]); gem(i, 14, 16, 2 + (t > 2), g)
    line(i, [(13, 7), (14, 2)], M['chloro'][2], 2); poly(i, [(14, 4), (21, 0), (20, 6)], M['chloro'][3])
    if t > 1: poly(i, [(12, 5), (5, 1), (6, 7)], M['chloro'][2])
    return i
def hourglass(m, g, t):
    i = canvas(26, 26); poly(i, [(7, 4), (18, 4), (13, 13)], hexc('d8ecff', 150)); poly(i, [(7, 21), (18, 21), (13, 12)], hexc('d8ecff', 150)); poly(i, [(9, 7), (16, 7), (13, 12)], g[1]); poly(i, [(8, 21), (17, 21), (13, 16)], g[1]); line(i, [(13, 11), (13, 17)], g[2])
    lay(i, lambda i: (rect(i, (4, 1, 21, 4), W), rect(i, (4, 21, 21, 24), W), rect(i, (4, 4, 5, 21), W), rect(i, (20, 4, 21, 21), W)), m)
    if t > 2: gem(i, 13, 2, 1, g); gem(i, 13, 23, 1, g)
    return i
def heart(m, g, t):
    i = metal(lambda i: (ellipse(i, (2, 4, 13, 15), W), ellipse(i, (12, 4, 23, 15), W), poly(i, [(2, 11), (23, 11), (13, 24)], W)), m); line(i, [(5, 8), (7, 6)], W); gem(i, 13, 13, 3 + (t > 3), g)
    if t > 1: line(i, [(8, 16), (6, 12)], g[1]); line(i, [(17, 16), (20, 12)], g[1])
    if t > 2: poly(i, [(10, 5), (13, 0), (15, 5)], gold[3])
    return i
def mask(m, g, t):
    i = metal(lambda i: (poly(i, [(4, 3), (21, 3), (22, 13), (17, 22), (13, 25), (8, 22), (3, 13)], W), poly(i, [(3, 5), (0, 0), (8, 3)], W) if t > 1 else None, poly(i, [(22, 5), (25, 0), (17, 3)], W) if t > 1 else None), m)
    poly(i, [(6, 10), (11, 12), (7, 14)], OUT); poly(i, [(19, 10), (14, 12), (18, 14)], OUT); put(i, 8, 12, g[2]); put(i, 17, 12, g[2]); line(i, [(9, 19), (16, 19)], OUT); gem(i, 13, 6, 1 + (t > 2), g); return i
def tooth(m, g, t):
    i = metal(lambda i: poly(i, [(6, 8), (18, 8), (17, 15), (12, 21), (6, 24), (9, 17)], W), M['bone'] if t < 4 else m); lay(i, lambda i: rect(i, (5, 5, 19, 9), W), m); line(i, [(8, 5), (4, 0)], m[2]); line(i, [(16, 5), (21, 0)], m[2]); gem(i, 12, 7, 1 + (t > 2), g)
    line(i, [(8, 21), (7, 23)], g[1]); put(i, 6, 25, g[1]); return i
def key(m, g, t):
    i = metal(lambda i: (ellipse(i, (1, 1, 14, 14), W), line(i, [(11, 11), (22, 22)], W, 3), line(i, [(18, 18), (22, 14)], W, 2), line(i, [(21, 21), (24, 18)], W, 2)), m); cut(i, 5, 5, 10, 10); gem(i, 8, 8, 2, g); return i
def eye(m, g, t):
    i = metal(lambda i: (poly(i, [(0, 13), (7, 5), (18, 5), (25, 13), (18, 21), (7, 21)], W)), m); ellipse(i, (6, 6, 19, 20), hexc('f4f0e8')); ellipse(i, (8, 8, 17, 18), g[1]); ellipse(i, (11, 10, 14, 16), OUT); put(i, 11, 10, W)
    if t > 1: line(i, [(4, 5), (6, 7)], m[4]); line(i, [(21, 5), (19, 7)], m[4]); line(i, [(13, 0), (13, 4)], m[4])
    return i
def orb(m, g, t):
    i = canvas(26, 26); ellipse(i, (3, 1, 22, 20), g[0]); ellipse(i, (4, 2, 20, 18), g[1]); ellipse(i, (7, 4, 12, 9), g[2]); line(i, [(6, 13), (12, 15), (18, 11)], mix(g[1], W, .4))
    lay(i, lambda i: (poly(i, [(6, 18), (19, 18), (22, 24), (3, 24)], W)), m)
    if t > 1: ImageDraw.Draw(i).arc((0, 6, 25, 15), 0, 180, fill=m[3])
    if t > 3: sparks(i, g, [(2, 3), (23, 3)])
    return i
def flask(m, g, t):
    i = canvas(26, 26); round_ = t % 2 == 0; b = (4, 8, 21, 24)
    (ellipse if round_ else rect)(i, b, hexc('cfe4f4', 170)); (ellipse if round_ else rect)(i, (5, 13, 20, 23), g[1]); line(i, [(7, 13), (18, 13)], g[2]); rect(i, (10, 4, 15, 9), hexc('cfe4f4', 170)); line(i, [(7, 14), (7, 19)], W); put(i, 13, 18, g[2]); put(i, 16, 16, g[2])
    lay(i, lambda i: rect(i, (9, 1, 16, 4), W), m if t > 1 else M['wood'])
    if t > 2: rect(i, (3, 15, 22, 17), m[3]); gem(i, 13, 16, 2, g)
    return i
def pendant(m, g, t):
    i = canvas(26, 26)
    for s in (-1, 1): line(i, [(13 + s * 10, 0), (13 + s * 3, 8)], m[2])
    lay(i, lambda i: ellipse(i, (4, 7, 21, 24), W), m); ellipse(i, (7, 10, 18, 21), m[1]); gem(i, 13, 15, 3 + (t > 2), g)
    if t > 1: [put(i, x, y, g[2]) for x, y in ((13, 8), (13, 23), (5, 15), (20, 15))]
    return i
def skull(m, g, t):
    i = metal(lambda i: (ellipse(i, (3, 2, 22, 18), W), rect(i, (8, 15, 17, 23), W)), M['bone'] if t < 2 else m); ellipse(i, (6, 8, 11, 14), OUT); ellipse(i, (14, 8, 19, 14), OUT); put(i, 9, 11, g[1]); put(i, 16, 11, g[1]); put(i, 9, 10, g[2]); put(i, 16, 10, g[2]); poly(i, [(13, 14), (14, 17), (11, 17)], OUT)
    for x in (10, 13, 15): line(i, [(x, 20), (x, 23)], OUT)
    if t > 2: poly(i, [(5, 5), (7, 0), (10, 3), (13, 0), (15, 3), (18, 0), (20, 5)], gold[3])
    return i
def crown(m, g, t): return tiara(m, g, t, None)
def box(m, g, t):
    i = metal(lambda i: rect(i, (3, 9, 22, 23), W), M['wood'] if t < 2 else m); lay(i, lambda i: (poly(i, [(3, 9), (22, 9), (19, 4), (6, 4)], W), rect(i, (2, 13, 23, 15), W), rect(i, (3, 9, 4, 23), W), rect(i, (21, 9, 22, 23), W)), m); gem(i, 13, 14, 3, g); return i
def bracer(m, g, t):
    i = metal(lambda i: (poly(i, [(6, 2), (19, 2), (21, 23), (4, 23)], W), *[poly(i, [(5, y), (0, y - 3), (5, y + 4)], W) for y in range(8, 8 + 5 * min(3, t + 1), 5)], *[poly(i, [(20, y), (25, y - 3), (20, y + 4)], W) for y in range(8, 8 + 5 * min(3, t + 1), 5)]), m)
    rect(i, (6, 5, 19, 5), m[1]); rect(i, (5, 20, 20, 20), m[1]); gem(i, 13, 12, 3 + (t > 3), g); return i
def shield(m, g, t):
    i = metal(lambda i: (poly(i, [(3, 3), (13, 0), (22, 3), (22, 13), (13, 25), (3, 13)], W)), m); poly(i, [(6, 6), (13, 3), (19, 6), (19, 13), (13, 21), (6, 13)], mix(m[1], g[0], .5)); line(i, [(13, 3), (13, 21)], m[3]); line(i, [(6, 10), (19, 10)], m[3]); gem(i, 13, 10, 3 + (t > 2), g); return i
def shell(m, g, t):
    i = metal(lambda i: ellipse(i, (2, 4, 23, 24), W), m)
    for a, b in (((13, 4), (13, 24)), ((3, 12), (22, 12)), ((5, 7), (20, 20)), ((20, 7), (5, 20))): line(i, [a, b], m[1])
    gem(i, 13, 13, 3 + (t > 3), g)
    if t: lay(i, lambda i: [poly(i, [(x - 2, y + 2), (x + 2, y + 2), (x, y - 4)], W) for x, y in ((7, 5), (13, 4), (18, 5))], m)
    return i
def cord(m, g, t):
    i = metal(lambda i: (ellipse(i, (2, 2, 16, 16), W), ellipse(i, (9, 8, 23, 22), W)), m); cut(i, 6, 6, 12, 12); cut(i, 13, 12, 19, 18); line(i, [(5, 15), (2, 24)], m[2], 2); line(i, [(12, 21), (10, 25)], m[2], 2); [put(i, x, y, m[4]) for x, y in ((4, 5), (9, 3), (15, 8), (21, 13), (17, 20))]
    if t: gem(i, 13, 12, 1 + (t > 1) + (t > 3), g)
    return i
def star(m, g, t):
    n = 5 if t < 3 else 8; i = metal(lambda i: poly(i, [(13 + (12 if k % 2 == 0 else 5) * math.cos(math.pi * k / n - 1.57), 13 + (12 if k % 2 == 0 else 5) * math.sin(math.pi * k / n - 1.57)) for k in range(2 * n)], W), m); gem(i, 13, 13, 2 + t // 2, g); return i
def flake(m, g, t):
    i = canvas(26, 26)
    for k in range(6):
        a = math.tau * k / 6; e = (13 + 11 * math.cos(a), 13 + 11 * math.sin(a)); line(i, [(13, 13), e], g[1], 2)
        for s in (-.5, .5): q = (13 + 7 * math.cos(a), 13 + 7 * math.sin(a)); line(i, [q, (q[0] + 4 * math.cos(a + s * 2), q[1] + 4 * math.sin(a + s * 2))], g[2])
    gem(i, 13, 13, 3, g); return i
def stick(m, g, t):
    i = metal(lambda i: line(i, [(3, 23), (19, 7)], W, 3), M['wood'] if t < 3 else m); lay(i, lambda i: (ellipse(i, (14, 2, 23, 11), W), rect(i, (4, 19, 7, 22), W)), m); gem(i, 19, 6, 2 + (t > 2), g); line(i, [(9, 14), (12, 17)], m[4])
    if t > 1: line(i, [(12, 11), (15, 14)], g[1])
    if t > 3: sparks(i, g, [(11, 3), (23, 15)])
    return i
def flute(m, g, t):
    i = metal(lambda i: line(i, [(2, 22), (22, 2)], W, 5), m)
    for k in range(4): x = 8 + k * 4; rect(i, (x - 1, 24 - x, x, 25 - x), OUT)
    rect(i, (1, 21, 4, 24), m[4]); gem(i, 21, 4, 2, g); return i
def pipe(m, g, t):
    i = metal(lambda i: (line(i, [(1, 8), (12, 17)], W, 2), rect(i, (12, 9, 21, 21), W)), M['wood'] if t < 2 else m); rect(i, (11, 8, 22, 10), m[3]); ellipse(i, (13, 5, 20, 10), g[1]); put(i, 16, 6, g[2]); line(i, [(16, 3), (18, 1), (16, 0)], g[1]); gem(i, 16, 15, 1 + (t > 1), g); return i
def cage(m, g, t):
    i = canvas(26, 26); ellipse(i, (8, 9, 17, 19), g[1]); ellipse(i, (10, 11, 15, 16), g[2]); poly(i, [(10, 10), (13, 5), (15, 10)], g[1]); put(i, 11, 13, OUT); put(i, 14, 13, OUT)
    lay(i, lambda i: (rect(i, (3, 21, 22, 24), W), poly(i, [(3, 7), (22, 7), (13, 2)], W), *[rect(i, (x, 6, x, 22), W) for x in (4, 9, 16, 21)]), m); ellipse(i, (11, 0, 14, 3), m[3])
    if t > 2: gem(i, 13, 22, 1, g)
    return i
def razor(m, g, t):
    i = metal(lambda i: poly(i, [(8, 1), (23, 1), (23, 6 + t // 2), (12, 13)], W), M['silver'] if t < 4 else m); line(i, [(12, 12), (22, 7)], g[1] if t else W); lay(i, lambda i: line(i, [(10, 10), (4, 23)], W, 4), m if t else M['wood']); gem(i, 9, 11, 1 + (t > 2), g); return i
def knives(m, g, t):
    i = canvas(26, 26)
    for x, y in ((3, 6), (9, 3), (15, 6)): lay(i, lambda i: poly(i, [(x + 3, y - 3), (x + 6, y + 1), (x + 5, y + 11), (x + 1, y + 11), (x, y + 1)], W), M['silver'] if t < 4 else m); rect(i, (x, y + 11, x + 6, y + 12), m[3]); rect(i, (x + 2, y + 13, x + 4, y + 17), M['wood'][2])
    return i
def satchel(m, g, t):
    i = metal(lambda i: (rect(i, (3, 8, 22, 23), W)), M['leather'] if t < 3 else M['cloth']); line(i, [(4, 8), (9, 1), (16, 1), (21, 8)], M['leather'][1], 2); poly(i, [(3, 8), (22, 8), (19, 16), (6, 16)], M['leather'][3] if t < 3 else m[2]); rect(i, (11, 13, 14, 18), m[3]); gem(i, 13, 16, 1 + (t > 1), g)
    if t > 1: ellipse(i, (17, 5, 20, 8), g[1]); ellipse(i, (6, 5, 9, 8), g[2])
    return i
def idol(m, g, t):
    i = metal(lambda i: (rect(i, (6, 1, 19, 13), W), rect(i, (8, 13, 17, 20), W), rect(i, (4, 20, 21, 24), W), rect(i, (3, 4, 6, 9), W), rect(i, (19, 4, 22, 9), W)), m); rect(i, (8, 5, 10, 7), g[1]); rect(i, (15, 5, 17, 7), g[1]); rect(i, (9, 10, 16, 11), OUT); [put(i, x, 10, m[4]) for x in (10, 12, 14)]; gem(i, 13, 17, 1 + (t > 2), g); return i
def collar(m, g, t):
    i = metal(lambda i: ellipse(i, (1, 3, 24, 21), W), m if t > 1 else M['leather']); cut(i, 6, 1, 19, 14); lay(i, lambda i: [poly(i, [(x - 2, y - 1), (x + 2, y - 1), (x, y + 5)], W) for x, y in ((4, 15), (9, 19), (16, 19), (21, 15))], M['bone']); gem(i, 13, 18, 2 + (t > 2), g); return i
def book(m, g, t):
    c = ramp(*['%02x%02x%02x' % mix(g[0], hexc('100c14'), k)[:3] for k in (.6, .35, .1)], '%02x%02x%02x' % mix(g[0], g[1], .4)[:3], '%02x%02x%02x' % g[1][:3])
    i = metal(lambda i: poly(i, [(4, 3), (20, 1), (22, 20), (6, 23)], W), c); poly(i, [(6, 23), (22, 20), (22, 23), (7, 25)], hexc('f0e6c8')); line(i, [(5, 3), (7, 23)], m[2], 2)
    for x, y in ((19, 3), (20, 18)): rect(i, (x - 1, y - 1, x + 1, y + 1), m[3])
    gem(i, 14, 11, 3 + (t > 2), g); return i
def horn(m, g, t):
    i = metal(lambda i: poly(i, [(2, 3), (6, 1), (11, 9), (18, 13), (25, 13), (23, 24), (13, 21), (5, 13)], W), M['bone'] if t < 3 else m); ellipse(i, (20, 13, 25, 24), m[1]); line(i, [(8, 8), (5, 12)], m[3], 2); line(i, [(16, 12), (13, 20)], m[3], 2); gem(i, 11, 14, 1 + (t > 2), g); return i
def gear(m, g, t):
    n = 8; i = metal(lambda i: (ellipse(i, (4, 4, 21, 21), W), *[poly(i, [(13 + r * math.cos(math.tau * k / n + d), 13 + r * math.sin(math.tau * k / n + d)) for r, d in ((8, -.28), (12, -.2), (12, .2), (8, .28))], W) for k in range(n)]), m); ImageDraw.Draw(i).ellipse((7, 7, 18, 18), outline=m[1]); gem(i, 13, 13, 3 + (t > 3), g); return i
def feather(m, g, t):
    i = metal(lambda i: poly(i, [(22, 1), (23, 8), (16, 18), (8, 21), (7, 14), (14, 5)], W), m); line(i, [(21, 3), (3, 24)], M['bone'][4]); [line(i, [(x, 24 - x), (x + 4, 25 - x)], m[1]) for x in (11, 15)]; gem(i, 7, 20, 1 + (t > 2), g); return i
def needle(m, g, t):
    i = metal(lambda i: (line(i, [(2, 23), (19, 6)], W, 2), ellipse(i, (15, 2, 23, 10), W)), m); cut(i, 18, 5, 20, 7); line(i, [(19, 6), (24, 12), (20, 17), (24, 23)], g[1]); put(i, 2, 24, g[1]); return i
def candle(m, g, t):
    i = metal(lambda i: rect(i, (9, 10, 16, 20), W), M['bone']); poly(i, [(13, 0), (16, 6), (13, 9), (9, 6)], g[1]); poly(i, [(13, 3), (14, 6), (13, 8), (11, 6)], g[2]); [line(i, [(x, 10), (x, y)], M['bone'][4]) for x, y in ((9, 15), (15, 13))]; lay(i, lambda i: (ellipse(i, (4, 18, 21, 24), W), ellipse(i, (18, 15, 24, 21), W)), m); return i
def censer(m, g, t):
    i = canvas(26, 26); line(i, [(13, 0), (5, 11)], m[3]); line(i, [(13, 0), (20, 11)], m[3]); lay(i, lambda i: (ellipse(i, (3, 9, 22, 22), W), rect(i, (8, 21, 17, 24), W)), m); [rect(i, (x, 13, x + 1, 17), g[1]) for x in (7, 12, 17)]; line(i, [(4, 11), (21, 11)], m[4]); line(i, [(13, 8), (15, 5), (13, 2)], g[2]); return i
def brazier(m, g, t):
    i = canvas(26, 26); poly(i, [(5, 11), (7, 4), (10, 8), (13, 0), (16, 7), (19, 3), (20, 11)], g[1]); poly(i, [(9, 11), (13, 4), (16, 11)], g[2]); lay(i, lambda i: (poly(i, [(2, 11), (23, 11), (19, 17), (6, 17)], W), rect(i, (11, 17, 14, 22), W), rect(i, (6, 22, 19, 24), W)), m); gem(i, 13, 14, 1, g); return i
def drum(m, g, t):
    i = metal(lambda i: rect(i, (3, 7, 22, 20), W), M['wood']); ellipse(i, (3, 15, 22, 24), M['wood'][1]); rect(i, (3, 8, 22, 18), g[0]); [line(i, [(x, 8), (x + 3, 19)], gold[3]) for x in (4, 11, 18)]; [line(i, [(x + 3, 19), (x + 7, 8)], gold[3]) for x in (4, 11)]; ellipse(i, (3, 3, 22, 11), M['bone'][3]); ellipse(i, (6, 4, 19, 9), M['bone'][4]); return i
def anchor(m, g, t):
    i = metal(lambda i: (ellipse(i, (9, 0, 16, 7), W), rect(i, (11, 5, 14, 23), W), rect(i, (6, 8, 19, 10), W), poly(i, [(1, 13), (6, 14), (12, 20), (19, 14), (24, 13), (20, 22), (13, 25), (5, 22)], W)), m); cut(i, 11, 2, 14, 5); gem(i, 13, 13, 1, g); return i
def mirror(m, g, t):
    i = metal(lambda i: (ellipse(i, (4, 0, 21, 17), W), rect(i, (11, 17, 14, 25), W)), m); ellipse(i, (7, 3, 18, 14), mix(g[1], W, .5)); line(i, [(9, 10), (14, 5)], W, 2); gem(i, 13, 18, 1, g); return i
def metronome(m, g, t):
    i = metal(lambda i: poly(i, [(9, 2), (16, 2), (22, 24), (3, 24)], W), M['wood'] if t < 3 else m); poly(i, [(10, 5), (15, 5), (18, 18), (7, 18)], hexc('f4ecd0')); line(i, [(13, 19), (18, 4)], m[2], 1); gem(i, 16, 9, 1, g); rect(i, (5, 20, 20, 21), m[3]); return i
def cloak(m, g, t):
    i = metal(lambda i: poly(i, [(8, 3), (17, 3), (23, 21), (19, 24), (16, 21), (13, 25), (9, 21), (6, 24), (2, 21)], W), ramp(*['%02x%02x%02x' % mix(g[0], g[1], k)[:3] for k in (0, .15, .35, .6, .9)])); [line(i, [(a, 7), (b, 20)], g[0]) for a, b in ((10, 7), (15, 18))]; lay(i, lambda i: poly(i, [(6, 1), (19, 1), (17, 6), (8, 6)], W), m); gem(i, 13, 5, 2, g); return i
def fan(m, g, t):
    i = canvas(26, 26)
    for k in range(7): a = math.radians(200 + k * 23.3); poly(i, [(13, 23), (13 + 21 * math.cos(a - .19), 23 + 21 * math.sin(a - .19)), (13 + 21 * math.cos(a + .19), 23 + 21 * math.sin(a + .19))], g[1] if k % 2 else mix(g[1], W, .5)); line(i, [(13, 23), (13 + 20 * math.cos(a), 23 + 20 * math.sin(a))], m[2])
    ellipse(i, (11, 20, 15, 24), m[3]); return i
def hive(m, g, t):
    h = M['honey']; i = metal(lambda i: (ellipse(i, (6, 1, 19, 10), W), ellipse(i, (3, 6, 22, 17), W), ellipse(i, (5, 13, 20, 24), W)), h); [line(i, [(4, y), (21, y)], h[1]) for y in (8, 14, 19)]; ellipse(i, (10, 14, 15, 19), OUT); put(i, 20, 4, OUT); put(i, 21, 4, G['gold'][1]); return i
def comb(m, g, t):
    i = canvas(26, 26); h = M['honey']
    for x, y in ((8, 7), (17, 7), (4, 14), (13, 14), (21, 14), (8, 21), (17, 21)): poly(i, [(x - 4, y - 2), (x, y - 4), (x + 4, y - 2), (x + 4, y + 2), (x, y + 4), (x - 4, y + 2)], h[1]); poly(i, [(x - 3, y - 1), (x, y - 3), (x + 2, y - 1), (x + 2, y + 1), (x, y + 2), (x - 3, y + 1)], h[3] if (x + y) % 3 else g[1])
    return i
def stone(m, g, t):
    i = metal(lambda i: poly(i, [(6, 6), (14, 3), (22, 8), (23, 17), (16, 23), (6, 22), (2, 14)], W), M['steel']); line(i, [(8, 8), (12, 14), (9, 20)], g[1]); line(i, [(12, 14), (19, 13)], g[1]); gem(i, 12, 14, 2, g); return i
def flower(m, g, t):
    i = canvas(26, 26); line(i, [(13, 14), (12, 25)], M['chloro'][2], 2); poly(i, [(12, 21), (19, 17), (18, 22)], M['chloro'][3])
    for k in range(7): a = math.tau * k / 7; cx, cy = 13 + 6 * math.cos(a), 9 + 5.5 * math.sin(a); ellipse(i, (cx - 3, cy - 3, cx + 3, cy + 3), g[1] if k % 2 else mix(g[1], W, .35))
    ellipse(i, (10, 6, 15, 11), gold[3]); put(i, 11, 7, gold[4]); return i
def goblet(m, g, t):
    i = metal(lambda i: (poly(i, [(4, 3), (21, 3), (18, 13), (14, 16), (11, 16), (7, 13)], W), rect(i, (11, 15, 14, 21), W), rect(i, (6, 21, 19, 24), W)), m); ellipse(i, (5, 1, 20, 6), g[0]); ellipse(i, (6, 2, 19, 5), g[1]); gem(i, 13, 10, 2, g); return i
def ribs(m, g, t):
    i = metal(lambda i: (rect(i, (12, 2, 14, 24), W), *[ImageDraw.Draw(i).arc((2, y, 23, y + 10), 160, 380, fill=W, width=2) for y in (2, 8, 14)]), m); gem(i, 13, 12, 2, g); return i
def coin(m, g, t):
    i = metal(lambda i: ellipse(i, (3, 3, 22, 22), W), m); ImageDraw.Draw(i).ellipse((6, 6, 19, 19), outline=m[1]); gem(i, 13, 13, 3, g); return i
def compass(m, g, t):
    i = pendant(m, g, t); ellipse(i, (7, 10, 18, 21), hexc('f4ecd0')); poly(i, [(13, 10), (15, 15), (11, 15)], G['ruby'][1]); poly(i, [(13, 21), (15, 16), (11, 16)], OUT); return i
def prism(m, g, t):
    i = canvas(26, 26); poly(i, [(13, 1), (23, 10), (13, 25), (2, 10)], g[1]); poly(i, [(13, 1), (13, 25), (2, 10)], g[2]); poly(i, [(8, 10), (17, 10), (13, 25)], mix(g[1], W, .5)); lay(i, lambda i: rect(i, (2, 9, 23, 11), W), m); return i


def pole(fn):  # 32x32 long held items
    def go(m, g, t): i = canvas(32, 32); fn(i, m, g, t); return i
    return go
@pole
def banner(i, m, g, t):
    lay32(i, lambda i: (rect(i, (5, 1, 7, 31), W), rect(i, (4, 3, 28, 4), W)), M['wood'] if t < 2 else m); poly(i, [(9, 5), (27, 5), (27, 24), (23, 20), (18, 25), (13, 20), (9, 24)], g[0]); poly(i, [(11, 6), (25, 6), (25, 19), (18, 22), (11, 19)], mix(g[0], g[1], .55)); gem(i, 18, 12, 4, g); line(i, [(10, 5), (26, 5)], m[4])
@pole
def totem(i, m, g, t):
    lay32(i, lambda i: (rect(i, (9, 1, 22, 30), W), poly(i, [(9, 5), (2, 1), (4, 10), (9, 11)], W), poly(i, [(22, 5), (29, 1), (27, 10), (22, 11)], W), rect(i, (6, 27, 25, 31), W)), m)
    for y in (4, 16): rect(i, (11, y + 2, 13, y + 4), g[1]); rect(i, (18, y + 2, 20, y + 4), g[1]); rect(i, (12, y + 7, 19, y + 8), OUT); [put(i, x, y + 7, W) for x in (13, 15, 17)]; line(i, [(9, y + 10), (22, y + 10)], m[0])
@pole
def scepter(i, m, g, t):
    lay32(i, lambda i: line(i, [(3, 28), (20, 11)], W, 3), M['wood'] if t < 2 else m); lay32(i, lambda i: (ellipse(i, (15, 1, 30, 16), W), poly(i, [(14, 4), (11, 8), (17, 14), (20, 17), (25, 18)], W)), m); ellipse(i, (18, 4, 27, 13), g[0]); gem(i, 23, 9, 4, g); rect(i, (2, 26, 5, 29), m[3]); sparks(i, g, [(10, 4), (27, 21)][:1 + (t > 2)])
def lay32(img, fn, m):
    from pixel import shade_by_light
    x = canvas(32, 32); fn(x); img.alpha_composite(shade_by_light(x, m))


WORDS = {}
for fn, ws in ((doll, 'doll effigy scarecrow post'), (lantern, 'lantern lamp'), (lambda m, g, t: ring(m, g, t, None), 'ring'), (belt, 'belt sash'), (bell, 'bell gong'), (pin, 'pin badge brooch charm'), (boots, 'boots treads'), (seed, 'seed egg heartroot'), (hourglass, 'hourglass'),
               (heart, 'heart'), (mask, 'mask'), (tooth, 'tooth fang claw'), (key, 'key'), (eye, 'eye'), (orb, 'orb orbs globe ball marble core orrery mobile'), (flask, 'flask bottle vial phial jar alembic'), (lambda m, g, t: fist(m, g, t, None), 'knuckle glove gloves mitts fist'),
               (pendant, 'pendant medallion locket'), (skull, 'skull'), (crown, 'crown'), (box, 'box coffer matchbox reliquary case armory'), (bracer, 'bracer bracelet'), (shield, 'ward plate aegis'), (shell, 'shell carapace scute'), (cord, 'cord knot curse-knot chain'), (star, 'star'), (flake, 'snowflake'),
               (stick, 'stick'), (flute, 'flute whistle'), (pipe, 'pipe'), (cage, 'cage'), (razor, 'razor'), (knives, 'knives'), (satchel, 'satchel pouch'), (idol, 'idol'), (collar, 'collar gorget'), (book, 'ledger book tome diary codex grimoire page scroll'), (horn, 'horn'), (gear, 'gear cog astrolabe weathervane'),
               (feather, 'feather plume quill'), (needle, 'needle'), (candle, 'candle'), (censer, 'censer thurible'), (brazier, 'brazier'), (drum, 'drum'), (anchor, 'anchor'), (mirror, 'mirror'), (metronome, 'metronome'), (cloak, 'cloak mantle cape'), (fan, 'fan'), (hive, 'hive'), (comb, 'comb'), (stone, 'stone coal'), (flower, 'flower'),
               (goblet, 'chalice grail goblet basin inkwell ladle'), (ribs, 'ribs'), (coin, 'coin'), (compass, 'compass watch'), (prism, 'prism'), (banner, 'banner standard'), (totem, 'totem'), (scepter, 'scepter wand rod baton crook')):
    for w in ws.split(): WORDS[w] = fn


def motif(name):
    low = name.lower().replace("'s", '').split()
    head = low[:next((k for k, w in enumerate(low) if w in ('of', 'in', 'full')), len(low))]
    for w in reversed(head): 
        if w in WORDS: return WORDS[w]
    for w in low:
        if w in WORDS: return WORDS[w]
    raise KeyError(name)


HASH = lambda s: zlib.crc32(s.encode())
ICONS = {'fire': 'flame', 'ice': 'snow', 'ink': 'skull orb', 'star': 'star', 'light': 'star gem', 'void': 'swirl eye', 'water': 'drop', 'elec': 'bolt', 'music': 'note', 'steel': 'shield blade tower', 'spore': 'orb', 'lunar': 'moon', 'bone': 'skull spike', 'sand': 'spike', 'petal': 'leaf', 'brass': 'clock ring', 'leaf': 'leaf spike', 'blood': 'heart drop'}
WORD_ICON = dict(shield='shield', guard='shield', bulwark='shield', fortress='tower', wall='tower', fuse='flame', eye='eye', clock='clock', clockwork='clock', metronome='clock', blade='blade', swords='blade', heart='heart', vitality='heart', bolt='bolt', wire='bolt', arrow='arrow', arrows='arrow', arrowproof='arrow', orbit='ring', crown='star', haunted='skull', plague='skull', iron='shield', skin='shield', tooth='spike', roots='leaf', moss='leaf')
TINTS = {'elec': 'electric'}
used = set()
def unique(it):
    """Icon and tint for a sigil or card, moved on to the next combination if another one looks exactly the same."""
    icon, tint, key = icon_of(it), TINTS.get(it['theme'], it['theme']), (it['kind'], it['tier'], it.get('types'))
    named = any(w in WORD_ICON for w in it['name'].lower().split())
    tints = [tint, 'brass', 'steel', 'blood', 'holy', 'leaf', 'ice', 'ink', 'petal', 'earth', 'lunar']; icons = [icon] if named else [icon] + ICONS[it['theme']].split() + dict(T='shield tower spike blade heart', L='star swirl gem clock ring orb', D='eye skull swirl drop orb')[it['style']].split()
    for t in tints:
        for i in icons:
            if (key, i, t) not in used: used.add((key, i, t)); return i, t
    return icon, tint
def icon_of(it):
    for w in it['name'].lower().split():
        if w in WORD_ICON: return WORD_ICON[w]
    o = ICONS[it['theme']].split(); return o[HASH(it['name']) % len(o)]


def look(it):
    metals, gm = LOOKS[it['theme']]; m = M[metals.split()[it['tier'] - 1]]
    if it['theme'] == 'steel': gm = ('ruby', 'sapphire', 'gold', 'emerald', 'amethyst')[HASH(it['name']) % 5]  # plain steel: any stone
    return m, G[gm]


def pad(img): b = canvas(32, 32); b.alpha_composite(img, (3, 3)); return b
def main():
    from collections import defaultdict
    sheets = defaultdict(list)
    for it in json.load(open('tools/sprites/style.json')):
        k, folder = it['kind'], f"Content/Items/{it.get('folder')}/{it['cls']}"
        if k in ('acc', 'tool'):
            m, g = look(it); img = motif(it['name'])(m, g, it['tier'] - 1)
            if k == 'tool' and img.width < 32: big = canvas(32, 32); big.alpha_composite(img, (3, 3)); sparks(big, g, [(3, 4), (28, 6), (4, 27)][:1 + it['tier'] // 2]); img = big
            if k == 'acc' and img.width > 26: img = img.resize((26, 26), Image.NEAREST)
            if it.get('root') and it['tier'] > 3: sparks(img, g, [(2, 4), (23, 3), (23, 22)][:1 + 2 * (it['tier'] - 4)])
            # same motif and colours as another item: swap the stone
            for alt in ['ruby', 'sapphire', 'topaz', 'emerald', 'amethyst', 'diamond', 'amber', 'pink', 'spark']:
                if img.tobytes() not in used: break
                img = motif(it['name'])(M[list(M)[(HASH(it['name']) + len(alt)) % len(M)]], G[alt], it['tier'] - 1); img = img if k == 'acc' or img.width == 32 else pad(img)
            used.add(img.tobytes()); outline(img, OUT); img.save(folder + '.png')
        elif k == 'potion':
            h = HASH(it['name']); c = G[LOOKS[it['theme']][1]][1]; c = mix(c, hexc('%06x' % (h & 0xffffff)), .3)[:3]; tier = {1: 0, 2: 0, 3: 4, 4: 4, 5: 8}[it['tier']] + h % (3 if it['tier'] in (3, 4) else 4)
            img = bottle(c, tier); img.save(folder + '.png'); buff_icon(c, tier).save(folder + 'Buff.png')
        elif k == 'emp':
            img = sigils.sigil(it['tier'], *unique(it)); img.save(folder + '.png')
        else:
            img = sigils.card_image(it['types'], it['tier'], *unique(it)); img.save(f"Content/Items/SpellCards/Cards/{it['cls']}.png")
        sheets[k].append(img)
    for name in ('ToolCooldown', 'GuardBroken', 'LastStandCooldown', 'Boosted'):
        fn, m, g = {'ToolCooldown': (idol, M['gold'], G['none']), 'GuardBroken': (shield, M['steel'], G['ruby']), 'LastStandCooldown': (heart, M['cloth'], G['none']), 'Boosted': (star, M['gold'], G['leaf'])}[name]
        b = Image.new('RGBA', (32, 32), (16, 12, 20, 255)); rect(b, (2, 2, 29, 29), hexc('3c3848')); rect(b, (4, 4, 27, 27), hexc('24202e')); b.alpha_composite(fn(m, g, 1), (3, 3))
        if name != 'Boosted': line(b, [(5, 27), (27, 5)], hexc('d03a3a'), 2)
        b.save(f'Content/Buffs/Gear/{name}.png')
    for k, v in sheets.items():
        s = 36; P = Image.new('RGBA', (25 * s, math.ceil(len(v) / 25) * s), (52, 48, 66, 255))
        for n, i in enumerate(v): P.alpha_composite(i, (n % 25 * s + (s - i.width) // 2, n // 25 * s + (s - i.height) // 2))
        P.resize((P.width * 2, P.height * 2), Image.NEAREST).save(f'/tmp/style_{k}.png')


if __name__ == '__main__': main()
