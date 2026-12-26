"""Ore, gem and upgrade-line accessories (v0.24), from tools/sprites/gear.json. Run from the mod root.
Each kind is one drawing that gains parts with its tier (0 to 4), so an upgrade looks like the item it was made from.
Shields also get a worn sheet, recoloured from ExampleMod's (MIT, see templates/)."""
import json, math, os, sys
sys.path.insert(0, os.path.dirname(__file__))
from PIL import Image, ImageDraw
from pixel import canvas, ramp, hexc, put, poly, ellipse, line, rect, outline, shade_by_light, mix  # noqa: E402

M = {  # metals and materials, dark to light
    'copper': ramp('3a1a0a', '6e3414', 'a8582a', 'd88a4a', 'f6c08a'), 'tin': ramp('3a3424', '665c40', '968a62', 'c4b88a', 'ece2b8'),
    'iron': ramp('2a2624', '4c4643', '766e6a', 'a69c96', 'd8d0ca'), 'lead': ramp('1c2430', '323e50', '4e5e76', '7688a0', 'a8b8cc'),
    'silver': ramp('363c46', '626c7a', '96a2b0', 'c6d0da', 'f6faff'), 'tungsten': ramp('1c3024', '32503c', '527a5c', '80aa88', 'b8dcbc'),
    'gold': ramp('4a2c06', '86560e', 'c48a1c', 'eebe3c', 'fff094'), 'platinum': ramp('30364e', '58628a', '8c98c0', 'bcc8e6', 'f0f6ff'),
    'verdigris': ramp('0c3430', '1a5c52', '2e8c7a', '58bca4', 'a0ecd4'), 'hell': ramp('2a0a04', '5e1c08', 'a03a10', 'e06c1c', 'ffb050'),
    'dusk': ramp('1a1030', '32205a', '52388a', '7e5cc0', 'b898f0'), 'crystal': ramp('2e2a62', '5452a4', '8486dc', 'b4bcff', 'e8f0ff'),
    'hallow': ramp('4a3a5e', '846a8e', 'c0a4b4', 'ecd8c0', 'fffbe0'), 'chloro': ramp('0c3410', '1c5e18', '369428', '6cc844', 'bcf880'),
    'bone': ramp('3e3426', '6e6048', 'a29470', 'd0c49c', 'f6eed0'), 'void': ramp('0c0618', '1e1038', '3a2064', '6438a0', 'a070e4'),
    'solar': ramp('4e1402', '96300a', 'dc6012', 'ffa030', 'ffe890'), 'vortex': ramp('02302c', '086054', '14a088', '48dcb8', 'b8ffe8'),
    'nebula': ramp('3a0836', '741668', 'b832a0', 'ec6cd4', 'ffc0f4'), 'stardust': ramp('081e4a', '144288', '2c7ccc', '64b8f4', 'c4ecff'),
    'ember': ramp('3a1206', '702a0c', 'b45216', 'ec8c2c', 'ffd070'), 'honey': ramp('4a2604', '885010', 'cc8a1c', 'f4bc40', 'ffec98'),
    'steel': ramp('20242e', '3c4454', '626e82', '94a2b6', 'd2dce8'), 'ecto': ramp('0a2a3a', '1a4e6c', '3680aa', '74c4e8', 'ccf6ff'),
}
G = {  # gems: dark, mid, light
    'amethyst': ('5a1a8a', 'b050f0', 'ecc0ff'), 'topaz': ('9a5a08', 'ffb020', 'fff0a0'), 'sapphire': ('10309a', '3c78ff', 'b8d8ff'),
    'emerald': ('0a6a30', '28d868', 'b8ffd0'), 'ruby': ('8a0a1c', 'f42c48', 'ffb8c0'), 'diamond': ('6a90b0', 'd0ecff', 'ffffff'),
    'amber': ('8a3c04', 'f08c18', 'ffdc80'), 'venom': ('4a1470', '9a3cdc', 'e4a8ff'), 'spark': ('1a5aa0', '60d8ff', 'eaffff'),
    'fire': ('9a2404', 'ff7418', 'ffe070'), 'void': ('1c0a34', '7030c0', 'd8a0ff'), 'moon': ('38508a', 'a8c8ff', 'ffffff'),
    'leaf': ('1a6a14', '6cd838', 'e0ffa0'), 'blood': ('5a0410', 'c01830', 'ff8090'), 'gold': ('8a5a08', 'ffc830', 'fff8b0'),
    'time': ('2a7a80', '7cf0e8', 'f0ffff'), 'pink': ('8a1868', 'f860c8', 'ffd0f4'), 'none': ('302838', '605870', 'a098b0'),
}
G = {k: tuple(hexc(c) for c in v) for k, v in G.items()}
OUT = hexc('14101c')
ALL = ['amethyst', 'topaz', 'sapphire', 'emerald', 'ruby', 'diamond', 'amber']

# (metal, gem) of the four upgrades of each line, by its first item.
LOOK = {
    'VerdigrisBand': [('verdigris', 'leaf'), ('dusk', 'venom'), ('chloro', 'venom'), ('vortex', 'leaf')],
    'ConductorsCuff': [('steel', 'spark'), ('crystal', 'spark'), ('hallow', 'spark'), ('vortex', 'spark')],
    'TinWhistle': [('bone', 'ruby'), ('dusk', 'pink'), ('ember', 'fire'), ('stardust', 'gold')],
    'IronKnuckle': [('hell', 'fire'), ('gold', 'ruby'), ('chloro', 'gold'), ('solar', 'fire')],
    'LeadSinker': [('dusk', 'none'), ('steel', 'void'), ('void', 'pink'), ('nebula', 'void')],
    'MoonsilverEarring': [('silver', 'moon'), ('dusk', 'moon'), ('ecto', 'moon'), ('stardust', 'moon')],
    'TungstenFilament': [('hell', 'fire'), ('ember', 'gold'), ('hallow', 'fire'), ('solar', 'gold')],
    'MidasSignet': [('gold', 'emerald'), ('gold', 'diamond'), ('ember', 'ruby'), ('solar', 'gold')],
    'PlatinumTiara': [('silver', 'sapphire'), ('platinum', 'pink'), ('ecto', 'moon'), ('nebula', 'spark')],
    'AmethystRing': [('dusk', 'amethyst'), ('crystal', 'void'), ('void', 'blood'), ('nebula', 'amethyst')],
    'TopazRing': [('steel', 'topaz'), ('crystal', 'topaz'), ('hallow', 'spark'), ('vortex', 'topaz')],
    'SapphireRing': [('lead', 'sapphire'), ('crystal', 'sapphire'), ('ecto', 'spark'), ('stardust', 'sapphire')],
    'EmeraldRing': [('tungsten', 'emerald'), ('verdigris', 'emerald'), ('chloro', 'emerald'), ('stardust', 'leaf')],
    'RubyRing': [('iron', 'blood'), ('dusk', 'ruby'), ('hell', 'ruby'), ('solar', 'blood')],
    'DiamondRing': [('gold', 'diamond'), ('crystal', 'diamond'), ('hallow', 'diamond'), ('stardust', 'diamond')],
    'SapphirePendant': [('lead', 'sapphire'), ('platinum', 'spark'), ('ecto', 'sapphire'), ('nebula', 'moon')],
    'EmeraldPendant': [('silver', 'emerald'), ('crystal', 'emerald'), ('hallow', 'leaf'), ('vortex', 'emerald')],
    'RubyPendant': [('hell', 'ruby'), ('gold', 'ruby'), ('ember', 'fire'), ('solar', 'ruby')],
    'AmberPendant': [('honey', 'amber'), ('bone', 'amber'), ('chloro', 'time'), ('stardust', 'time')],
    'AmberBrooch': [('bone', 'blood'), ('honey', 'amber'), ('chloro', 'gold'), ('stardust', 'amber')],
    'JewelersCrown': [('hell', 'ruby'), ('crystal', 'sapphire'), ('hallow', 'diamond'), ('stardust', 'pink')],
    'CopperTarge': [('steel', 'spark'), ('lead', 'spark'), ('hallow', 'topaz'), ('vortex', 'spark')],
    'IronKiteShield': [('dusk', 'none'), ('steel', 'fire'), ('chloro', 'gold'), ('solar', 'gold')],
    'TungstenBulwark': [('tungsten', 'diamond'), ('crystal', 'pink'), ('hallow', 'diamond'), ('stardust', 'diamond')],
    'PlatinumRondache': [('silver', 'blood'), ('platinum', 'diamond'), ('gold', 'ruby'), ('solar', 'diamond')],
}


def gem(img, x, y, r, g, cut='round'):
    """A cut stone centred at x, y."""
    d, m, l = g
    if cut == 'square':
        rect(img, (x - r, y - r, x + r, y + r), d); rect(img, (x - r, y - r, x + r - 1, y + r - 1), m)
    elif cut == 'drop':
        poly(img, [(x, y - r - 2), (x + r, y + 1), (x, y + r + 1), (x - r, y + 1)], m)
        line(img, [(x + r, y + 1), (x, y + r + 1)], d)
    else:
        poly(img, [(x, y - r), (x + r, y), (x, y + r), (x - r, y)], m)
        line(img, [(x + r, y), (x, y + r)], d); line(img, [(x, y + r), (x - r, y)], d)
        if r >= 3: rect(img, (x - r + 2, y - r + 2, x + r - 2, y + r - 2), m)
    put(img, x - 1, y - 1, l); put(img, x, y - 1, l)
    if r >= 3: put(img, x - 1, y, l)


def metal(fn, m):
    """Draws a flat shape and lights it from the top left."""
    img = canvas(26, 26); fn(img); return shade_by_light(img, m)


def sparks(img, g, pts):
    for x, y in pts:
        put(img, x, y, g[2])
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)): put(img, x + dx, y + dy, g[1])


W = (255, 255, 255, 255)


def ring(m, g, t, x):
    cy = 16
    def band(i):
        ellipse(i, (5, 8, 20, 23), W)
        if t >= 2: poly(i, [(7, 10), (12, 5), (18, 10)], W)
        if t >= 3: poly(i, [(3, 9), (8, 9), (7, 14)], W); poly(i, [(22, 9), (17, 9), (18, 14)], W)
    img = metal(band, m)
    ImageDraw.Draw(img).ellipse((9, 12, 16, 19), fill=(0, 0, 0, 0))
    if x == 'cross': rect(img, (12, 5, 13, 11), G['ruby'][1]); rect(img, (10, 7, 15, 8), G['ruby'][1]); return img
    gem(img, 13, 7, 3 + (t >= 1) + (t >= 4), g)
    if t >= 2: gem(img, 6, 13, 1, g); gem(img, 19, 13, 1, g)
    if t >= 4: sparks(img, g, [(3, 4), (22, 4), (13, 23)])
    return img


def pendant(m, g, t, x):
    img = canvas(26, 26)
    for k, (a, b) in enumerate(zip([(4, 1), (5, 4), (7, 7), (9, 9)], [(21, 1), (20, 4), (18, 7), (16, 9)])):
        c = m[3 - k % 2]
        for px, py in (a, b): put(img, px, py, c); put(img, px, py + 1, c); put(img, px + 1, py + 1, m[1])
    def frame(i):
        if t == 0: ellipse(i, (7, 10, 18, 22), W)
        elif t == 1: poly(i, [(13, 8), (20, 15), (13, 24), (6, 15)], W)
        elif t == 2: ellipse(i, (6, 9, 19, 22), W); poly(i, [(10, 21), (15, 21), (13, 25)], W)
        else:
            ellipse(i, (6, 9, 19, 22), W); poly(i, [(1, 10), (8, 12), (7, 18)], W); poly(i, [(24, 10), (17, 12), (18, 18)], W); poly(i, [(10, 21), (15, 21), (13, 25)], W)
    img.alpha_composite(metal(frame, m))
    gem(img, 13, 15 + (t == 0), 3 + (t >= 2), g, 'drop' if t < 2 else 'round')
    if t >= 3: put(img, 4, 13, g[1]); put(img, 21, 13, g[1])
    if t >= 4: sparks(img, g, [(2, 22), (23, 22), (13, 4)])
    return img


def brooch(m, g, t, x):
    def body(i):
        n = 6 + 2 * min(t, 3)
        for k in range(n):
            a = math.tau * k / n
            cx, cy = 13 + math.cos(a) * (6.5 + (t >= 2)), 13 + math.sin(a) * (6.5 + (t >= 2))
            ellipse(i, (cx - 2.5, cy - 2.5, cx + 2.5, cy + 2.5), W)
        ellipse(i, (6, 6, 19, 19), W)
    img = metal(body, m)
    gem(img, 13, 13, 4 + (t >= 3), g)
    if t >= 1:
        for px, py in ((13, 5), (13, 21), (5, 13), (21, 13)): put(img, px, py, g[1])
    if t >= 2:  # insect wings
        for s in (-1, 1): line(img, [(13 + s * 5, 9), (13 + s * 11, 4)], g[2]); line(img, [(13 + s * 5, 11), (13 + s * 11, 9)], g[2])
    if t >= 4: sparks(img, g, [(3, 22), (22, 22)])
    return img


def bangle(m, g, t, x):
    def b(i):
        ellipse(i, (2, 5, 23, 22), W)
        if t >= 2:
            for a in range(0, 360, 60 if t < 4 else 40):
                cx, cy = 13 + math.cos(math.radians(a)) * 10.5, 13.5 + math.sin(math.radians(a)) * 8.5; ellipse(i, (cx - 2, cy - 2, cx + 2, cy + 2), W)
    img = metal(b, m)
    ImageDraw.Draw(img).ellipse((6, 9, 19, 18), fill=(0, 0, 0, 0))
    if x == 'mixed':
        for k, n in enumerate(('topaz', 'emerald', 'ruby')): gem(img, 7 + k * 6, 20, 2, G[n])
        return img
    if t == 0: line(img, [(8, 20), (10, 21), (13, 20), (16, 21), (18, 20)], G['leaf'][0]); return img
    gem(img, 13, 20, 2 + (t >= 2), g)
    if t >= 3: gem(img, 5, 13, 1, g); gem(img, 21, 13, 1, g)
    if t >= 4: sparks(img, g, [(13, 3), (3, 4), (22, 4)])
    return img


def cuff(m, g, t, x):
    def b(i):
        poly(i, [(5, 6), (20, 6), (22, 20), (3, 20)], W)
        if t >= 2: poly(i, [(3, 20), (0, 13), (5, 12)], W); poly(i, [(22, 20), (25, 13), (20, 12)], W)
        if t >= 3: poly(i, [(8, 6), (13, 1), (17, 6)], W)
    img = metal(b, m)
    rect(img, (5, 8, 20, 8), m[1]); rect(img, (4, 18, 21, 18), m[1])
    c = g if t else G['topaz']
    line(img, [(14, 9), (10, 13), (15, 13), (11, 17)], c[1]); put(img, 13, 10, c[2]); put(img, 12, 13, c[2])
    if t >= 1:
        for y in (11, 15): put(img, 6, y, c[1]); put(img, 19, y, c[1])
    if t >= 4: sparks(img, c, [(3, 3), (22, 3), (13, 23)])
    return img


def whistle(m, g, t, x):
    img = canvas(26, 26)
    if t < 2:
        img = metal(lambda i: (ellipse(i, (3, 9, 16, 22), W), rect(i, (9, 9, 22, 14), W), ellipse(i, (1, 4, 6, 9), W)), m)
        ellipse(img, (7, 13, 12, 18), m[0]); rect(img, (15, 9, 17, 10), m[0]); put(img, 3, 6, (0, 0, 0, 0)); put(img, 4, 6, (0, 0, 0, 0))
        if t: gem(img, 19, 12, 1, g)
    else:  # a horn
        def h(i):
            for k in range(20):
                a = math.radians(200 - k * 8); r = 9; w = 1.2 + k * 0.24
                cx, cy = 14 + math.cos(a) * r, 13 - math.sin(a) * r + 2; ellipse(i, (cx - w, cy - w, cx + w, cy + w), W)
        img = metal(h, m)
        for k in range(t): gem(img, [9, 15, 20][k % 3], [7, 6, 11][k % 3], 1, g)
        if t >= 3: line(img, [(6, 14), (4, 22)], g[1]); line(img, [(8, 14), (9, 22)], g[0])
        if t >= 4: sparks(img, g, [(12, 18), (4, 4), (23, 4)])
    return img


def fist(m, g, t, x):
    def f(i):
        rect(i, (5, 8, 20, 17), W)
        for k in range(4): ellipse(i, (4 + k * 4, 4, 8 + k * 4, 9), W)
        rect(i, (7, 17, 18, 23), W)
        if t >= 2:
            for k in range(4): poly(i, [(5 + k * 4, 5), (7 + k * 4, 5), (6 + k * 4, 0)], W)
        if t >= 3: poly(i, [(5, 17), (1, 21), (7, 22)], W); poly(i, [(20, 17), (24, 21), (18, 22)], W)
    img = metal(f, m)
    for k in range(3): line(img, [(8 + k * 4, 7), (8 + k * 4, 11)], m[0])
    line(img, [(7, 18), (18, 18)], m[0])
    if t >= 1: gem(img, 13, 14, 2 + (t >= 3), g)
    if t >= 4: sparks(img, g, [(2, 10), (23, 10)])
    return img


def weight(m, g, t, x):
    def w(i):
        ellipse(i, (9, 1, 16, 8), W)
        if t == 0: poly(i, [(10, 6), (15, 6), (21, 22), (4, 22)], W)
        elif t == 1: poly(i, [(8, 7), (17, 7), (19, 12), (13, 24), (6, 12)], W)
        elif t == 2: rect(i, (11, 6, 14, 22), W); rect(i, (6, 9, 19, 11), W); poly(i, [(2, 15), (6, 14), (13, 20), (19, 14), (23, 15), (13, 25)], W)
        else: ellipse(i, (4, 6, 21, 23), W)
    img = metal(w, m)
    ellipse(img, (11, 3, 14, 6), (0, 0, 0, 0))
    if t == 0: rect(img, (9, 14, 16, 15), m[1])
    elif t < 3: gem(img, 13, 12, 2, g)
    else:
        ellipse(img, (8, 10, 17, 19), hexc('08040e')); ImageDraw.Draw(img).ellipse((8, 10, 17, 19), outline=g[1]); put(img, 10, 11, g[2])
        line(img, [(1, 18), (8, 20), (18, 18), (24, 12)], g[2])
        if t >= 4: line(img, [(2, 10), (9, 8), (18, 9), (24, 17)], g[1]); sparks(img, g, [(3, 4), (22, 4)])
    return img


def earring(m, g, t, x):
    img = metal(lambda i: ellipse(i, (3, 6, 21, 24), W), m)
    ImageDraw.Draw(img).ellipse((8, 4, 24, 20), fill=(0, 0, 0, 0))  # crescent
    line(img, [(13, 6), (13, 1), (16, 1), (16, 4)], m[3])
    if t >= 1: gem(img, 15, 13, 2 + (t >= 2), g)
    if t >= 2: put(img, 5, 14, g[1]); put(img, 8, 20, g[1]); put(img, 14, 22, g[1])
    if t >= 3: sparks(img, g, [(21, 6)]); line(img, [(15, 17), (15, 20)], g[1])
    if t >= 4: sparks(img, g, [(3, 4), (22, 19)])
    return img


def bulb(m, g, t, x):
    c = g if t else G['topaz']
    img = canvas(26, 26)
    ellipse(img, (6, 2, 19, 15), mix(c[1], (255, 255, 255, 255), 0.25)[:3] + (150,)); ellipse(img, (8, 4, 17, 13), c[1][:3] + (210,))
    line(img, [(9, 12), (10, 6), (12, 10), (14, 6), (16, 12)], c[2], 1)
    img.alpha_composite(metal(lambda i: (rect(i, (8, 15, 17, 21), W), rect(i, (10, 21, 15, 23), W)), m))
    for y in (17, 19): line(img, [(8, y), (17, y)], m[0])
    if t >= 1: line(img, [(6, 15), (5, 8)], m[3]); line(img, [(19, 15), (20, 8)], m[3])
    if t >= 2: line(img, [(5, 8), (12, 1)], m[3]); line(img, [(20, 8), (13, 1)], m[3])
    if t >= 3:
        for a, b in (((2, 8), (0, 8)), ((23, 8), (25, 8)), ((3, 2), (1, 0)), ((22, 2), (24, 0))): line(img, [a, b], c[2])
    if t >= 4: sparks(img, c, [(2, 14), (23, 14), (13, 8)])
    return img


def signet(m, g, t, x):
    def s(i):
        ellipse(i, (5, 9, 20, 24), W)
        [lambda: rect(i, (7, 3, 18, 12), W), lambda: poly(i, [(6, 4), (19, 4), (21, 8), (13, 14), (4, 8)], W), lambda: ellipse(i, (5, 1, 20, 13), W),
         lambda: poly(i, [(3, 2), (8, 5), (13, 1), (17, 5), (22, 2), (19, 13), (6, 13)], W), lambda: (ellipse(i, (5, 1, 20, 13), W), poly(i, [(1, 4), (6, 6), (6, 10)], W), poly(i, [(24, 4), (19, 6), (19, 10)], W))][t]()
    img = metal(s, m)
    ImageDraw.Draw(img).ellipse((9, 14, 16, 21), fill=(0, 0, 0, 0))
    if t == 0: rect(img, (10, 5, 15, 10), m[1]); rect(img, (12, 5, 13, 10), m[4]); rect(img, (10, 7, 15, 8), m[4])
    else: gem(img, 13, 7, 3, g, 'square' if t == 1 else 'round')
    if t >= 4: sparks(img, g, [(3, 20), (22, 20)])
    return img


def tiara(m, g, t, x, crown=False):
    n = 3 if t < 2 else 5
    def c(i):
        rect(i, (3, 15, 22, 21 if crown else 18), W)
        for k in range(n):
            cx = 4 + k * 18 / (n - 1); h = (4 if k == n // 2 else 9) - (t >= 3)
            if crown: h = 6 - (t >= 1) - (t >= 3) - (k == n // 2)
            poly(i, [(cx - 3, 16), (cx + 3, 16), (cx, h)], W)
        if t >= 3: poly(i, [(3, 15), (0, 8), (6, 14)], W); poly(i, [(22, 15), (25, 8), (19, 14)], W)
    img = metal(c, m)
    if crown:
        for k in range(4 + (t >= 2)): gem(img, 5 + k * (4 if t >= 2 else 5), 18, 1, G[ALL[(k + t) % 7]])
    gem(img, 13, 12, 2 + (t >= 2), g)
    for k in range(n):
        cx = int(4 + k * 18 / (n - 1))
        if t >= 1 and k != n // 2: put(img, cx, 11 if not crown else 8, G[ALL[k]][1] if crown else g[1])
    if t >= 4: sparks(img, g, [(13, 2), (4, 3), (21, 3)])
    return img


def shield(m, g, t, root):
    shapes = {
        'CopperTarge': lambda i: ellipse(i, (3, 3, 22, 22), W), 'TinBuckler': lambda i: ellipse(i, (5, 5, 20, 20), W),
        'IronKiteShield': lambda i: poly(i, [(4, 4), (13, 1), (22, 4), (21, 13), (13, 25), (5, 13)], W),
        'LeadPavise': lambda i: (rect(i, (5, 3, 20, 23), W), poly(i, [(5, 3), (13, 1), (20, 3)], W)),
        'SilverHeater': lambda i: poly(i, [(4, 3), (21, 3), (21, 13), (13, 24), (4, 13)], W),
        'TungstenBulwark': lambda i: poly(i, [(8, 1), (17, 1), (22, 6), (22, 19), (17, 24), (8, 24), (3, 19), (3, 6)], W),
        'GildedScutum': lambda i: (rect(i, (6, 1, 19, 24), W), rect(i, (5, 3, 20, 22), W)),
        'PlatinumRondache': lambda i: poly(i, [(13 + 11 * math.cos(math.tau * k / 8 + 0.39), 13 + 11 * math.sin(math.tau * k / 8 + 0.39)) for k in range(8)], W),
    }
    def s(i):
        shapes[root](i)
        if t >= 2: poly(i, [(13, 0), (10, 4), (16, 4)], W); poly(i, [(0, 8), (5, 7), (5, 12)], W); poly(i, [(25, 8), (20, 7), (20, 12)], W)
        if t >= 3: poly(i, [(1, 19), (6, 15), (7, 20)], W); poly(i, [(24, 19), (19, 15), (18, 20)], W)
    img = metal(s, m)
    # rim and field
    inner = canvas(26, 26); shapes[root](inner)
    small = inner.resize((18, 18), Image.NEAREST); field = canvas(26, 26); field.paste(small, (4, 4), small)
    base = mix(m[1], g[0], 0.55) if t else m[1]
    px, fp = img.load(), field.load()
    for y in range(26):
        for xx in range(26):
            if fp[xx, y][3]: px[xx, y] = base if (xx + y) % 9 else mix(base, m[2], 0.5)
    e = {'CopperTarge': 0, 'TinBuckler': 1, 'IronKiteShield': 2, 'LeadPavise': 3, 'SilverHeater': 2, 'TungstenBulwark': 4, 'GildedScutum': 5, 'PlatinumRondache': 6}[root]
    c = m[4]
    if e == 0: line(img, [(15, 7), (10, 13), (15, 13), (11, 19)], g[1] if t else c, 2)
    elif e == 1: ellipse(img, (10, 10, 15, 15), c); put(img, 11, 11, W)
    elif e == 2: line(img, [(13, 5), (13, 20)], c, 2); line(img, [(7, 10), (19, 10)], c, 2)
    elif e == 3: [line(img, [(8, y), (17, y)], c) for y in (8, 13, 18)]
    elif e == 4: line(img, [(8, 9), (13, 6), (18, 9), (18, 16), (13, 19), (8, 16), (8, 9)], c)
    elif e == 5: ellipse(img, (9, 9, 16, 16), c); [line(img, [(13, a), (13, b)], c) for a, b in ((4, 8), (17, 21))]
    else: [line(img, [(13, 13), (13 + 7 * math.cos(math.tau * k / 8), 13 + 7 * math.sin(math.tau * k / 8))], c) for k in range(8)]
    if t: gem(img, 13, 13 if e != 2 else 10, 2 + (t >= 2) + (t >= 4), g)
    if t >= 4: sparks(img, g, [(3, 3), (22, 3)])
    return img


def single(kind, m, g, x):
    img = canvas(26, 26)
    if kind == 'lamp':
        img = metal(lambda i: (rect(i, (3, 14, 22, 19), W), ellipse(i, (7, 4, 18, 16), W)), m); ellipse(img, (9, 6, 16, 13), G['topaz'][1]); ellipse(img, (10, 7, 13, 10), G['topaz'][2])
    elif kind == 'soldier':
        img = metal(lambda i: (ellipse(i, (9, 4, 16, 10), W), rect(i, (8, 10, 17, 17), W), rect(i, (9, 17, 11, 23), W), rect(i, (14, 17, 16, 23), W), rect(i, (6, 11, 7, 17), W), rect(i, (9, 1, 16, 5), W)), m)
        rect(img, (8, 11, 17, 15), G['ruby'][1]); line(img, [(8, 11), (17, 15)], W); line(img, [(20, 4), (20, 20)], M['iron'][3]); put(img, 11, 7, OUT); put(img, 14, 7, OUT)
    elif kind == 'spur':
        img = metal(lambda i: (ellipse(i, (1, 8, 14, 21), W), rect(i, (11, 13, 17, 15), W), poly(i, [(20 + 5 * math.cos(math.tau * k / 12) * (1 if k % 2 else .5), 14 + 5 * math.sin(math.tau * k / 12) * (1 if k % 2 else .5)) for k in range(12)], W)), m)
        ImageDraw.Draw(img).ellipse((4, 11, 11, 18), fill=(0, 0, 0, 0)); rect(img, (0, 8, 3, 21), (0, 0, 0, 0)); put(img, 20, 14, m[0])
    elif kind == 'pouch':
        L = ramp('2a1608', '4e2c12', '7a4a22', 'a66e3a', 'd09a62'); img = metal(lambda i: (ellipse(i, (4, 8, 21, 24), W), rect(i, (9, 5, 16, 10), W)), L)
        rect(img, (8, 9, 17, 10), m[3])
        for px, py in ((8, 4), (13, 2), (17, 4)): ellipse(img, (px - 2, py - 2, px + 2, py + 2), m[3]); put(img, px - 1, py - 1, m[4])
    elif kind == 'dial':
        img = metal(lambda i: (ellipse(i, (4, 5, 21, 22), W), ellipse(i, (10, 0, 15, 5), W)), m); ellipse(img, (7, 8, 18, 19), hexc('f4ecd0')); line(img, [(13, 13), (13, 9)], OUT); line(img, [(13, 13), (16, 15)], G['ruby'][1])
    elif kind == 'links':
        img = metal(lambda i: (ellipse(i, (2, 3, 12, 13), W), ellipse(i, (13, 12, 23, 22), W), line(i, [(9, 11), (16, 14)], W, 2)), m); gem(img, 7, 8, 2, G['diamond']); gem(img, 18, 17, 2, G['diamond'])
    elif kind == 'loupe':
        img = metal(lambda i: (ellipse(i, (2, 2, 17, 17), W), poly(i, [(14, 16), (16, 14), (24, 22), (22, 24)], W)), m); ellipse(img, (5, 5, 14, 14), hexc('bfe6ff', 170)); gem(img, 10, 10, 2, g)
    elif kind == 'keystone':
        img = metal(lambda i: poly(i, [(3, 3), (22, 3), (18, 23), (7, 23)], W), m); rect(img, (5, 6, 20, 6), m[1]); gem(img, 13, 13, 4, g); [put(img, a, b, m[0]) for a, b in ((8, 19), (17, 19))]
    return img


KIND = dict(ring=ring, pendant=pendant, brooch=brooch, bangle=bangle, cuff=cuff, whistle=whistle, fist=fist, weight=weight, earring=earring, bulb=bulb, signet=signet, tiara=tiara)

def main():
    items = json.load(open('tools/sprites/gear.json'))
    sheet = Image.open('tools/sprites/templates/ExampleShield_Shield.png').convert('RGBA')
    greys = sorted({p for p in sheet.getdata() if p[3]}, key=lambda p: sum(p[:3]))
    prev = {}
    for it in items:
        root, t = it['root'] or it['cls'], it['tier']
        look = it['look']; look = [look] if isinstance(look, str) else look
        if it['shield']: kind, mt, gm = 'shield', look[0], 'none'
        elif look[0] in ('ring', 'pendant', 'brooch'): kind, mt, gm = look[0], {'amethyst': 'tin', 'topaz': 'copper', 'sapphire': 'silver', 'emerald': 'tungsten', 'ruby': 'gold', 'diamond': 'platinum', 'amber': 'gold'}.get(look[1], look[1]), look[1]
        else: kind, mt, gm = look[0], look[1], look[2] if len(look) > 2 else 'none'
        x = look[2] if len(look) > 2 else None
        if t: mt, gm = LOOK[root][t - 1]
        m, g = M[mt], G.get(gm, G['ruby'])
        if kind == 'shield': img = shield(m, g, t, root)
        elif kind == 'crown': img = tiara(m, g, t, x, True)
        elif kind in KIND: img = KIND[kind](m, g, t, x)
        else: img = single(kind, m, g, x)
        outline(img, OUT)
        path = f'Content/Items/Accessories/{it["folder"]}/{it["cls"]}'
        img.save(path + '.png')
        prev.setdefault(root, []).append(img)
        if it['shield']:  # worn: the template's greys become this shield's metal, its brightest pixels the gem
            cols = {p: (OUT if k < len(greys) * 0.25 else m[min(4, int((k / len(greys)) * 5.5))]) for k, p in enumerate(greys)}
            if t: cols[greys[-1]] = g[1]
            w = sheet.copy(); w.putdata([cols[p] if p[3] else p for p in sheet.getdata()]); w.save(path + '_Shield.png')

    for name, src in (('ScutumCooldown', 'Ores/GildedScutum'), ('StillnessCooldown', 'Upgrades/EonstonePendant'), ('UndyingCooldown', 'Upgrades/PendantOfTheUndying')):
        b = Image.new('RGBA', (32, 32), (16, 12, 20, 255)); rect(b, (2, 2, 29, 29), hexc('3c3848')); rect(b, (4, 4, 27, 27), hexc('24202e'))
        i = Image.open(f'Content/Items/Accessories/{src}.png'); b.alpha_composite(i, (3, 3)); line(b, [(5, 27), (27, 5)], hexc('d03a3a'), 2); b.save(f'Content/Buffs/Gear/{name}.png')

    lines = [v for v in prev.values() if len(v) == 5]; ones = [v[0] for v in prev.values() if len(v) == 1]
    P = Image.new('RGBA', (5 * 5 * 28 + 60, 5 * 30 + 40), (52, 48, 66, 255))
    for k, v in enumerate(lines):
        for t, i in enumerate(v): P.alpha_composite(i, (k % 5 * (5 * 28 + 12) + t * 28 + 1, k // 5 * 30 + 2))
    for k, i in enumerate(ones): P.alpha_composite(i, (k * 28 + 1, 5 * 30 + 8))
    P.resize((P.width * 2, P.height * 2), Image.NEAREST).save('/tmp/gear.png')


if __name__ == '__main__': main()
