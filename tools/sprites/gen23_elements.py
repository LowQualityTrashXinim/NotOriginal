"""Elemental weapons, what they summon, and artifacts (v0.26). All designs are original: each weapon is drawn from its kit's theme.
Reads tools/sprites/artifacts.json. Run from the mod root, then run gen24_elements2.py, which adds to the element icons."""
import json, math, os, sys
sys.path.insert(0, os.path.dirname(__file__))
from PIL import Image, ImageDraw
from pixel import canvas, hexc, line, mix, outline, poly, put, ramp, rect, ellipse, shade_by_light  # noqa: E402

W = (255, 255, 255, 255); OUT = hexc('14101c')
M = {
    'ice': ramp('16324e', '2c6490', '5aa6d4', 'a0dcf4', 'f0fcff'), 'silver': ramp('2c3240', '5a6478', '92a0b4', 'c8d4e2', 'ffffff'), 'gold': ramp('4a2c06', '86560e', 'c48a1c', 'eebe3c', 'fff094'),
    'fire': ramp('4a0e04', '8e260a', 'd8541a', 'ff9a34', 'ffe48a'), 'char': ramp('140c10', '2a1a20', '463038', '6a4c54', '9a7a80'), 'wind': ramp('0a3a34', '16685a', '2ea88c', '72e4c0', 'dcfff0'),
    'volt': ramp('220a44', '46208a', '7c44d0', 'b488ff', 'f0dcff'), 'wood': ramp('24140a', '4a2c16', '7c4e28', 'a8743e', 'd4a466'), 'stone': ramp('3a2608', '6c4a14', 'a8782a', 'dcae50', 'fce8a4'),
    'chalk': ramp('4a4238', '8a7e6c', 'c4b89e', 'ece2ca', 'fffcf0'), 'water': ramp('08204e', '14489a', '2a7ede', '6cb8ff', 'd8f2ff'), 'leaf': ramp('4a1408', '8c2c10', 'd05a1c', 'f49038', 'ffd080'),
    'night': ramp('0c1420', '1a2c3c', '2c4e5c', '4a8088', '8ed0c4'), 'steel': ramp('1c222e', '3a4458', '64748c', '9cb0c4', 'e0ecf6'), 'plum': ramp('2a0c1e', '54183a', '8a2c56', 'c45480', 'f8a4bc'),
    'paper': ramp('5a4a30', '94805a', 'cab488', 'ecdcb4', 'fffaea'), 'blood': ramp('2a0408', '5a0c16', '96182a', 'd03848', 'ff8c90'),
}
G = {'ice': ('2c6490', '7cd0ff', 'f0ffff'), 'fire': ('9a2404', 'ff7418', 'ffe070'), 'wind': ('0c6a54', '40e0a8', 'dcfff0'), 'volt': ('4a1a90', 'a860ff', 'ecd0ff'), 'stone': ('8a5a08', 'ffb828', 'fff4b0'), 'water': ('10409a', '3c90ff', 'c8e8ff'),
     'plum': ('6a1438', 'f0508c', 'ffd0e0'), 'gold': ('8a5a08', 'ffc830', 'fff8b0'), 'blood': ('5a0410', 'e02840', 'ffa0a8')}
G = {k: tuple(hexc(c) for c in v) for k, v in G.items()}


class Pen:
    """Draws on a square canvas along its up-right diagonal: u from the butt, v across it (positive = lower right)."""
    def __init__(s, n, m=3): s.n, s.m, s.img = n, m, canvas(n, n)
    def at(s, u, v): return (s.m + (u + v) * .7071, s.n - 1 - s.m - (u - v) * .7071)
    @property
    def len(s): return (s.n - 2 * s.m) * 1.4142
    def poly(s, pts, r):
        t = canvas(s.n, s.n); poly(t, [s.at(*p) for p in pts], W); s.img.alpha_composite(shade_by_light(t, r))
    def flat(s, pts, c): poly(s.img, [s.at(*p) for p in pts], c)
    def line(s, pts, c, w=1): line(s.img, [s.at(*p) for p in pts], c, w)
    def disc(s, u, v, r, rp):
        t = canvas(s.n, s.n); x, y = s.at(u, v); ellipse(t, (x - r, y - r, x + r, y + r), W); s.img.alpha_composite(shade_by_light(t, rp))
    def gem(s, u, v, g, r=2):
        x, y = map(round, s.at(u, v)); poly(s.img, [(x, y - r), (x + r, y), (x, y + r), (x - r, y)], g[1]); line(s.img, [(x + r, y), (x, y + r)], g[0]); put(s.img, x - 1, y - 1, g[2]); put(s.img, x, y - 1, g[2])
    def done(s): return outline(s.img, OUT)


def mendfrost():  # a short, blunt healer's blade with a paper charm
    p = Pen(44); L = p.len; p.poly([(0, -2), (12, -2), (12, 2), (0, 2)], M['wood']); p.poly([(15, -4), (L - 8, -5), (L - 2, 0), (L - 8, 5), (15, 4)], M['ice']); p.line([(17, 0), (L - 6, 0)], M['ice'][4])
    p.poly([(12, -8), (16, -6), (16, 6), (12, 8)], M['silver']); p.flat([(3, 3), (3, 8), (10, 10), (10, 5)], M['paper'][3]); p.line([(5, 6), (8, 7)], G['blood'][1]); p.gem(14, 0, G['water']); return p.done()
def westwind():  # guard shaped like two folded wings
    p = Pen(50); L = p.len; p.poly([(0, -2), (13, -2), (13, 2), (0, 2)], M['wood']); p.poly([(17, -3), (L - 10, -4), (L, 0), (L - 10, 4), (17, 3)], M['silver']); p.line([(19, 0), (L - 12, 0)], G['wind'][1])
    for s in (-1, 1): p.poly([(13, 0), (11, 7 * s), (16, 15 * s), (20, 14 * s), (17, 8 * s), (18, 0)], M['gold']); p.line([(14, 6 * s), (17, 12 * s)], M['gold'][1])
    p.gem(15, 0, G['wind'], 3); p.disc(1, 0, 2.5, M['gold']); return p.done()
def violet():  # a needle of a sword, split at the tip like lightning
    p = Pen(50); L = p.len; p.poly([(0, -1.5), (12, -1.5), (12, 1.5), (0, 1.5)], M['char']); p.poly([(14, -3), (30, -4), (34, 1), (L - 2, -5), (L - 16, 3), (28, 4), (14, 3)], M['volt']); p.line([(16, 0), (30, 0), (36, 2), (L - 10, -1)], G['volt'][2])
    p.poly([(12, -7), (15, -2), (15, 2), (12, 7), (10, 2), (10, -2)], M['silver']); p.gem(13, 0, G['volt']); p.line([(1, 0), (-3, 5)], G['volt'][1]); return p.done()
def dawnwing():  # the blade is a wing: burning feathers along one edge
    p = Pen(66); L = p.len; p.poly([(0, -2.5), (18, -2.5), (18, 2.5), (0, 2.5)], M['char']); p.poly([(20, -8), (L - 14, -9), (L, 3), (L - 14, 8), (20, 7)], M['char'])
    for k, u in enumerate(range(24, int(L) - 12, 9)): p.poly([(u, 4), (u + 13, 4), (u + 9, 15 - k * .8), (u + 1, 10)], M['fire'])
    p.poly([(20, -3), (L - 16, -4), (L - 4, 2), (L - 16, 5), (20, 4)], M['fire']); p.line([(24, 0), (L - 14, 1)], G['fire'][2]); p.poly([(18, -12), (22, -9), (22, 10), (18, 13), (16, 0)], M['gold']); p.gem(19, 0, G['fire'], 3); p.disc(1, 0, 3, M['gold']); return p.done()
def chalk():  # an artist's sword: a white blade that grew out of a crystal flower
    p = Pen(50); L = p.len; p.poly([(0, -2), (12, -2), (12, 2), (0, 2)], M['char']); p.poly([(18, -3), (L - 12, -5), (L - 1, -1), (L - 10, 4), (18, 3)], M['chalk']); p.line([(20, 1), (L - 12, 1)], M['stone'][3])
    for a in (-10, -5, 5, 10): p.poly([(13, 0), (17, a - 3), (22, a), (17, a + 3)], M['stone'])
    p.gem(15, 0, G['stone'], 3); return p.done()
def maple():  # slim curved blade, one red leaf tied to the grip
    p = Pen(50); L = p.len; p.poly([(0, -2), (15, -2), (15, 2), (0, 2)], M['char']); [p.line([(u, -2), (u + 2, 2)], M['leaf'][3]) for u in range(1, 14, 4)]
    p.poly([(17, -2), (32, 0), (L - 8, -4), (L, -8), (L - 6, 0), (34, 4), (17, 2)], M['steel']); p.line([(18, 1), (34, 3), (L - 7, -1)], M['wind'][4]); p.disc(16, 0, 4, M['gold'])
    x, y = map(int, p.at(3, 8)); [poly(p.img, [(x, y), (x + int(7 * math.cos(a - .3)), y + int(7 * math.sin(a - .3))), (x + int(8 * math.cos(a)), y + int(8 * math.sin(a))), (x + int(7 * math.cos(a + .3)), y + int(7 * math.sin(a + .3)))], M['leaf'][2 + k % 2]) for k, a in enumerate((0, 1.1, -1.1, 2.2, -2.2))]; return p.done()
def grudge():  # a jagged slab of ice held in a dark, thorned guard
    p = Pen(68); L = p.len; p.poly([(0, -2.5), (19, -2.5), (19, 2.5), (0, 2.5)], M['steel']); p.poly([(22, -7), (38, -11), (42, -7), (58, -12), (L - 14, -8), (L, 0), (L - 18, 9), (56, 7), (50, 12), (36, 8), (22, 7)], M['ice'])
    p.poly([(26, -3), (L - 16, -4), (L - 6, 0), (L - 18, 4), (26, 3)], M['silver']); p.line([(28, 0), (L - 14, 0)], G['ice'][1])
    for s in (-1, 1): p.poly([(19, 0), (17, 8 * s), (12, 15 * s), (22, 12 * s), (24, 5 * s), (24, 0)], M['steel'])
    p.gem(21, 0, G['ice'], 3); p.poly([(-2, 0), (2, -4), (4, 0), (2, 4)], M['ice']); return p.done()
def snow():  # plain and perfect: a white blade, a round guard, a tassel
    p = Pen(52); L = p.len; p.poly([(0, -2), (16, -2), (16, 2), (0, 2)], M['silver']); p.poly([(18, -3), (L - 6, -4), (L, -3), (L - 8, 3), (18, 3)], M['silver']); p.line([(19, -1), (L - 8, -2)], M['ice'][3]); p.line([(20, 1), (L - 10, 1)], W)
    p.disc(17, 0, 5, M['ice']); p.disc(17, 0, 2.5, M['silver']); [p.gem(u, v, G['ice'], 1) for u, v in ((17, -7), (17, 7))]; p.line([(1, 1), (-1, 7), (4, 11)], G['water'][1]); p.flat([(3, 10), (6, 12), (2, 15)], G['water'][2]); return p.done()
def bedrock():  # a geometric stone spearhead, bound with gold like a seal
    p = Pen(76); L = p.len; p.poly([(0, -2), (L - 28, -2), (L - 28, 2), (0, 2)], M['char']); [p.poly([(u, -3), (u + 3, -3), (u + 3, 3), (u, 3)], M['stone']) for u in (2, 24, 50)]
    p.poly([(L - 30, -4), (L - 24, -9), (L - 14, -9), (L, 0), (L - 14, 9), (L - 24, 9), (L - 30, 4)], M['stone']); p.poly([(L - 24, -4), (L - 15, -4), (L - 7, 0), (L - 15, 4), (L - 24, 4)], M['char']); p.gem(L - 18, 0, G['stone'], 3); p.flat([(L - 32, 4), (L - 32, 9), (L - 44, 12), (L - 42, 5)], M['blood'][2]); return p.done()
def nightbane():  # a dark hooked spear with a feathered collar
    p = Pen(76); L = p.len; p.poly([(0, -2), (L - 24, -2), (L - 24, 2), (0, 2)], M['night']); p.poly([(L - 24, -3), (L - 12, -6), (L, 0), (L - 12, 4), (L - 24, 3)], M['steel']); p.poly([(L - 22, 3), (L - 14, 14), (L - 4, 15), (L - 14, 7), (L - 16, 3)], M['night']); p.line([(L - 22, 0), (L - 5, 0)], G['wind'][1])
    [p.poly([(L - 24, 0), (L - 34 - k * 3, 7 * s), (L - 28, 3 * s)], M['wind']) for k in range(2) for s in (-1, 1)]; p.gem(L - 23, 0, G['wind'], 3); p.poly([(-2, 0), (4, -4), (6, 0), (4, 4)], M['night']); return p.done()
def usher():  # a ferryman's pole: a caged flame under a black iron blade
    p = Pen(76); L = p.len; p.poly([(0, -2), (L - 26, -2), (L - 26, 2), (0, 2)], M['wood']); [p.line([(u, -2), (u + 3, 2)], G['plum'][1]) for u in range(6, 30, 6)]
    p.poly([(L - 14, -3), (L - 10, -6), (L, 0), (L - 10, 6), (L - 14, 3)], M['char']); p.line([(L - 12, 0), (L - 3, 0)], G['fire'][1])
    x, y = p.at(L - 21, 0); ellipse(p.img, (x - 8, y - 8, x + 8, y + 8), G['fire'][0]); ellipse(p.img, (x - 6, y - 6, x + 6, y + 6), G['fire'][1]); ellipse(p.img, (x - 3, y - 3, x + 3, y + 3), G['fire'][2])
    for v in (-7, 0, 7): p.line([(L - 28, v * .5), (L - 21, v), (L - 14, v * .5)], M['char'][1], 1)
    p.flat([(L - 29, 3), (L - 31, 9), (L - 36, 8), (L - 33, 4)], G['plum'][1]); p.flat([(L - 29, -3), (L - 31, -9), (L - 36, -8), (L - 33, -4)], G['plum'][1]); return p.done()


def bow(r, g, tips, grip, string, extra=None, w=30, h=60):
    """Vertical bow, belly to the right."""
    i = canvas(w, h); t = canvas(w, h); c = (3, h / 2)
    pts = lambda a, b: [(c[0] + a * math.sin(math.pi * k / 20), 4 + (h - 8) * k / 20) for k in range(21)][::b]
    poly(t, pts(w - 10, 1) + pts(w - 16, -1), W); i.alpha_composite(shade_by_light(t, r)); line(i, [(4, 4), (4, h - 5)], string)
    t = canvas(w, h); tips(t); i.alpha_composite(shade_by_light(t, r)); rect(i, (w - 14, h // 2 - 6, w - 8, h // 2 + 5), grip); x, y = w - 11, h // 2
    poly(i, [(x, y - 3), (x + 3, y), (x, y + 3), (x - 3, y)], g[1]); put(i, x - 1, y - 1, g[2])
    if extra: extra(i)
    return outline(i, OUT)
def hymn():  # curls like a clef at both ends, with three strings like a lyre
    def tips(t): [ImageDraw.Draw(t).arc(b, 0, 360, fill=W, width=3) for b in ((2, 1, 12, 11), (2, 48, 12, 58))]
    return bow(M['wind'], G['gold'], tips, M['wood'][2], M['gold'][4], lambda i: [line(i, [(x, 10), (x, 49)], M['gold'][3]) for x in (8, 11)])
def midsummer():  # festival: paper rockets tied to a red bow
    def tips(t): poly(t, [(3, 4), (12, 1), (10, 8)], W); poly(t, [(3, 55), (12, 58), (10, 51)], W)
    def ex(i):
        for y in (14, 42): rect(i, (15, y, 26, y + 4), M['paper'][3]); rect(i, (18, y, 20, y + 4), G['blood'][1]); poly(i, [(26, y - 1), (29, y + 2), (26, y + 5)], G['gold'][1])
    return bow(M['leaf'], G['fire'], tips, M['char'][2], M['paper'][4], ex)
def tide():  # two curved blades joined at the grip
    def tips(t): poly(t, [(2, 1), (16, 8), (9, 13)], W); poly(t, [(2, 58), (16, 51), (9, 46)], W)
    return bow(M['water'], G['water'], tips, M['steel'][1], M['water'][4], lambda i: rect(i, (17, 28, 21, 31), M['silver'][3]))
def tide_blade():  # one half of it
    p = Pen(48); L = p.len; p.poly([(0, -2), (12, -2), (12, 2), (0, 2)], M['steel']); p.poly([(13, -4), (30, 1), (L - 8, -4), (L, -12), (L - 3, 2), (32, 9), (13, 4)], M['water']); p.line([(15, 1), (32, 6), (L - 6, 0)], M['water'][4]); p.poly([(11, -5), (14, -5), (14, 5), (11, 5)], M['silver']); return p.done()
def lotus():  # ice branches, and a flower where the arrow rests
    def tips(t): [line(t, l, W, 2) for l in ([(6, 6), (1, 1)], [(12, 9), (14, 1)], [(6, 53), (1, 58)], [(12, 50), (14, 58)])]
    def ex(i): [poly(i, [(19, 30), (19 + 9 * math.cos(a - .35), 30 + 9 * math.sin(a - .35)), (19 + 11 * math.cos(a), 30 + 11 * math.sin(a)), (19 + 9 * math.cos(a + .35), 30 + 9 * math.sin(a + .35))], M['ice'][3 + k % 2]) for k, a in enumerate((-2.2, -1.1, 0, 1.1, 2.2))]; ellipse(i, (16, 27, 22, 33), G['gold'][1])
    return bow(M['ice'], G['ice'], tips, M['silver'][2], W, ex, 32, 60)


def tome(r, g, face):
    i = canvas(34, 38); t = canvas(34, 38); poly(t, [(4, 5), (27, 2), (30, 30), (7, 34)], W); poly(i, [(7, 34), (30, 30), (31, 33), (8, 37)], M['paper'][3]); i.alpha_composite(shade_by_light(t, r)); line(i, [(6, 5), (9, 34)], M['gold'][2], 2); face(i)
    for x, y in ((26, 4), (28, 28)): rect(i, (x - 1, y - 1, x + 2, y + 2), M['gold'][3])
    return outline(i, OUT)
def primer():  # a scorched school book with a lit fuse for a bookmark
    def f(i): ellipse(i, (12, 12, 23, 23), M['char'][1]); ellipse(i, (13, 13, 18, 18), M['char'][3]); line(i, [(20, 12), (23, 8)], M['paper'][3]); poly(i, [(24, 3), (27, 8), (23, 10), (21, 7)], G['fire'][1]); put(i, 24, 7, G['fire'][2]); line(i, [(12, 27), (24, 25)], M['fire'][4])
    return tome(M['blood'], G['fire'], f)
def almanac():  # tide rings around a star
    def f(i): d = ImageDraw.Draw(i); [d.arc((17 - r, 17 - r, 17 + r, 17 + r), a, a + 250, fill=M['water'][3 + (r > 6)]) for r, a in ((9, 20), (6, 200))]; poly(i, [(17, 11), (19, 16), (23, 17), (19, 19), (17, 23), (15, 19), (11, 17), (15, 16)], G['gold'][1]); put(i, 17, 17, W)
    return tome(M['water'], G['water'], f)


def burst_shape(n, r, r2, c=(24, 24), off=0): return [(c[0] + (r if k % 2 == 0 else r2) * math.cos(math.pi * k / n + off), c[1] + (r if k % 2 == 0 else r2) * math.sin(math.pi * k / n + off)) for k in range(2 * n)]
def lit(n, h, fn, r): t = canvas(n, h); fn(t); return shade_by_light(t, r)
def petals(i, c, n, r, w, cols, off=0):
    for k in range(n): a = math.tau * k / n + off; poly(i, [c, (c[0] + r * .6 * math.cos(a - w), c[1] + r * .6 * math.sin(a - w)), (c[0] + r * math.cos(a), c[1] + r * math.sin(a)), (c[0] + r * .6 * math.cos(a + w), c[1] + r * .6 * math.sin(a + w))], cols[k % len(cols)])


def entities():
    o = {}
    i = lit(30, 30, lambda t: (ellipse(t, (6, 6, 23, 23), W), poly(t, [(6, 8), (3, 0), (13, 6)], W), poly(t, [(23, 8), (26, 0), (16, 6)], W), poly(t, [(9, 20), (15, 29), (20, 20)], W)), M['ice']); [rect(i, (x, 13, x + 1, 15), OUT) for x in (10, 18)]; o['FrostSprite'] = i
    i = lit(24, 24, lambda t: ellipse(t, (3, 5, 20, 22), W), M['blood']); line(i, [(4, 12), (19, 12)], G['gold'][1], 2); line(i, [(14, 5), (18, 1)], M['paper'][3]); poly(i, [(18, 0), (22, 1), (19, 4)], G['fire'][1]); o['BounceCracker'] = i
    i = lit(14, 14, lambda t: ellipse(t, (2, 3, 11, 12), W), M['blood']); line(i, [(3, 7), (10, 7)], G['gold'][1]); put(i, 8, 1, G['fire'][2]); put(i, 8, 2, G['fire'][1]); o['CrackerMine'] = i
    i = canvas(40, 40); poly(i, burst_shape(8, 18, 9, (20, 20)), G['fire'][0]); poly(i, burst_shape(8, 14, 7, (20, 20), .2), G['fire'][1]); poly(i, burst_shape(8, 9, 4, (20, 20)), G['fire'][2]); o['PopStorm'] = i
    i = canvas(40, 40); petals(i, (20, 20), 12, 18, .16, [M['wind'][3], M['wind'][4]]); ellipse(i, (15, 15, 24, 24), M['wind'][2]); o['BreezeField'] = i
    i = lit(24, 44, lambda t: (poly(t, [(12, 0), (17, 14), (12, 43), (7, 14)], W), poly(t, [(2, 12), (22, 12), (12, 18)], W)), M['volt']); line(i, [(12, 4), (12, 36)], G['volt'][2]); o['StarMark'] = i
    # firebird, flying right
    i = canvas(130, 110)
    for s in (0, 1):
        for k in range(7): a = (-2.5 + k * .19) if s == 0 else (2.45 - k * .19); L = 58 - k * 4; poly(i, [(72, 55), (72 + L * math.cos(a - .09), 55 + L * math.sin(a - .09)), (72 + (L + 6) * math.cos(a), 55 + (L + 6) * math.sin(a)), (72 + L * math.cos(a + .09), 55 + L * math.sin(a + .09))], M['fire'][1 + k % 4])
    for k, y in enumerate((44, 55, 66)): poly(i, [(60, 55), (8, y - 3), (0, y), (8, y + 3)], M['fire'][2 + k % 2])
    i.alpha_composite(lit(130, 110, lambda t: (ellipse(t, (48, 42, 98, 68), W), ellipse(t, (88, 40, 110, 60), W), poly(t, [(106, 46), (126, 52), (106, 56)], W), poly(t, [(94, 42), (84, 26), (100, 40)], W)), M['fire'])); rect(i, (102, 47, 104, 49), OUT); o['EmberBird'] = i
    i = canvas(48, 44); petals(i, (24, 30), 9, 22, .3, [M['stone'][1], M['stone'][2]], -.2); petals(i, (24, 27), 7, 15, .35, [M['stone'][3], M['chalk'][3]]); ellipse(i, (19, 22, 28, 31), M['chalk'][4]); rect(i, (0, 38, 47, 43), (0, 0, 0, 0)); o['ChalkFlower'] = i
    i = canvas(120, 120)
    for k in range(4):
        for j in range(60): a = math.tau * k / 4 + j * .075; r = 6 + j * .85; s = 5 - j * .06; x, y = 60 + r * math.cos(a), 60 + r * math.sin(a); ellipse(i, (x - s, y - s, x + s, y + s), with_a(M['wind'][4 - min(3, j // 16)], 230 - j * 3))
    ellipse(i, (52, 52, 67, 67), M['wind'][0]); o['GaleEye'] = i
    i = lit(36, 48, lambda t: (ellipse(t, (11, 1, 24, 14), W), poly(t, [(12, 12), (23, 12), (32, 42), (18, 47), (4, 42)], W)), M['water']); line(i, [(14, 7), (16, 7)], W); line(i, [(20, 7), (22, 7)], W); poly(i, [(18, 20), (20, 25), (25, 26), (20, 28), (18, 33), (16, 28), (11, 26), (16, 25)], G['gold'][1]); o['TideTwin'] = i
    i = canvas(64, 64)
    for k in range(5): a = math.tau * k / 5; x, y = 32 + 20 * math.cos(a), 32 + 20 * math.sin(a); petals(i, (x, y), 5, 11, .34, [M['leaf'][2 + k % 2], M['leaf'][3]], a)
    ImageDraw.Draw(i).arc((8, 8, 55, 55), 0, 300, fill=M['wind'][3], width=2); o['MapleGale'] = i
    i = lit(48, 84, lambda t: (rect(t, (10, 8, 37, 83), W), poly(t, [(4, 8), (43, 8), (36, 0), (11, 0)], W), rect(t, (5, 76, 42, 83), W)), M['stone']); [rect(i, (14, y, 33, y + 1), M['stone'][0]) for y in (22, 66)]; poly(i, [(24, 28), (33, 43), (24, 58), (14, 43)], M['char'][1]); poly(i, [(24, 34), (29, 43), (24, 52), (18, 43)], G['stone'][1]); o['StonePillar'] = i
    i = canvas(100, 100); rim = [(26, 8), (52, 3), (74, 14), (95, 34), (91, 60), (97, 74), (78, 92), (52, 97), (30, 88), (8, 76), (12, 52), (3, 36)]; hub = [(44, 34), (66, 46), (40, 62)]
    faces = [(0, 1, 0), (1, 2, 0), (2, 3, 1), (3, 4, 1), (4, 5, 1), (5, 6, 1), (6, 7, 2), (7, 8, 2), (8, 9, 2), (9, 10, 2), (10, 11, 0), (11, 0, 0)]; tone = [4, 3, 3, 2, 1, 1, 0, 1, 1, 2, 3, 4]
    [poly(i, [rim[x], rim[y], hub[h]], M['stone'][t]) for (x, y, h), t in zip(faces, tone)]; poly(i, hub, M['stone'][2]); poly(i, [rim[2], hub[0], hub[1]], M['stone'][3]); poly(i, [rim[6], hub[1], hub[2]], M['stone'][1]); poly(i, [rim[10], hub[0], hub[2]], M['stone'][2])
    [line(i, l, G['stone'][1], 2) for l in ([(20, 30), (44, 34), (50, 18)], [(44, 34), (40, 62), (56, 80)], [(66, 46), (84, 44)])]; o['FallingStone'] = i
    i = lit(26, 64, lambda t: (poly(t, [(13, 63), (6, 40), (7, 14), (18, 14), (19, 40)], W), rect(t, (1, 12, 24, 15), W), rect(t, (11, 2, 14, 12), W)), M['ice']); line(i, [(13, 18), (13, 56)], W, 2); o['GrudgeBlade'] = i
    i = canvas(100, 100)
    for k in range(6): a = math.tau * k / 6; petals(i, (50 + 26 * math.cos(a), 50 + 26 * math.sin(a)), 3, 24, .22, [M['ice'][3], M['silver'][4]], a + 1); ImageDraw.Draw(i).arc((6, 6, 93, 93), k * 60, k * 60 + 40, fill=M['ice'][3], width=3)
    ellipse(i, (42, 42, 57, 57), W); o['SnowSquall'] = i
    i = canvas(48, 40); petals(i, (24, 32), 9, 24, .28, [M['ice'][1], M['ice'][2]], -.17); petals(i, (24, 30), 7, 18, .32, [M['ice'][3], M['ice'][4]], -.2); ellipse(i, (20, 24, 27, 31), G['gold'][1]); rect(i, (0, 35, 47, 39), (0, 0, 0, 0)); o['IceLotus'] = i
    i = lit(40, 40, lambda t: ellipse(t, (5, 5, 34, 34), W), M['ice']); ellipse(i, (10, 9, 18, 16), W); ImageDraw.Draw(i).arc((0, 12, 39, 27), 0, 180, fill=M['silver'][3], width=2); o['FrostPearl'] = i
    return {k: outline(v, OUT) for k, v in o.items()}
def with_a(c, a): return c[:3] + (max(0, int(a)),)


def bolts():
    """7 frames of 30x24, pale so the element can tint them, pointing right."""
    s = canvas(30, 24 * 7); P = ramp('585868', '8c8ca0', 'c0c0d0', 'e8e8f0', 'ffffff')
    fr = [lambda t: (rect(t, (3, 11, 20, 12), W), poly(t, [(19, 7), (29, 11), (29, 12), (19, 16)], W), poly(t, [(0, 7), (6, 11), (6, 12), (0, 16)], W)),
          lambda t: (ellipse(t, (13, 5, 27, 18), W), poly(t, [(2, 11), (16, 6), (16, 17)], W)),
          lambda t: (ellipse(t, (8, 5, 21, 18), W), line(t, [(18, 6), (23, 2)], W, 2)),
          lambda t: poly(t, [(1, 11), (12, 7), (29, 11), (29, 12), (12, 16)], W),
          lambda t: poly(t, [(2, 12), (12, 5), (28, 11), (14, 18)], W),
          lambda t: poly(t, [(8, 0), (20, 4), (27, 11), (20, 19), (8, 23), (16, 15), (17, 8)], W),
          lambda t: (rect(t, (0, 9, 18, 14), W), poly(t, [(16, 5), (29, 11), (29, 12), (16, 18)], W))]
    for k, f in enumerate(fr): t = canvas(30, 24); f(t); t = outline(shade_by_light(t, P), hexc('30303c')); s.alpha_composite(t, (0, 24 * k))
    return s
def slash():
    """A crescent: bright at angle 0, its tail fading counter-clockwise."""
    n = 128; i = canvas(n, n); px = i.load()
    for y in range(n):
        for x in range(n):
            dx, dy = x - 63.5, y - 63.5; r = math.hypot(dx, dy); a = -math.degrees(math.atan2(dy, dx))
            if a < -8: a += 360
            if not (-8 <= a <= 150) or not 26 < r < 60: continue
            t = max(0, a) / 150; edge = 1 - abs(r - (52 - 10 * t)) / (9 * (1 - t) + 2)
            if edge > 0: px[x, y] = (255, 255, 255, int(255 * min(1, edge * 1.6) * (1 - t) ** 1.3))
    return i
def shard(): i = lit(18, 24, lambda t: poly(t, [(9, 0), (17, 8), (9, 23), (0, 8)], W), ramp('585868', '8c8ca0', 'c0c0d0', 'e8e8f0', 'ffffff')); line(i, [(9, 1), (9, 21)], W); return outline(i, hexc('30303c'))


EC = {'Fire': 'ff7d3c', 'Water': '50a0ff', 'Ice': '96e6ff', 'Lightning': 'c37dff', 'Wind': '6ef0be', 'Stone': 'f0be46'}
def icon(e, n=16):
    """Own symbols: flame, drop, flake, bolt, swirl, cut stone."""
    i = canvas(n, n); c = hexc(EC[e]); hi = mix(c, W, .55); d = ImageDraw.Draw(i)
    if e == 'Fire': poly(i, [(8, 1), (13, 8), (11, 14), (4, 14), (2, 9), (5, 5), (6, 8)], c); poly(i, [(8, 8), (10, 12), (6, 13)], hi)
    elif e == 'Water': poly(i, [(8, 1), (13, 9), (3, 9)], c); ellipse(i, (3, 5, 12, 14), c); line(i, [(5, 9), (6, 11)], hi)
    elif e == 'Ice': [line(i, [(8 - 6 * math.cos(a), 8 - 6 * math.sin(a)), (8 + 6 * math.cos(a), 8 + 6 * math.sin(a))], c, 2) for a in (math.pi / 2, math.pi / 6, -math.pi / 6)]; rect(i, (7, 7, 8, 8), hi)
    elif e == 'Lightning': poly(i, [(10, 1), (3, 9), (7, 9), (5, 15), (13, 6), (9, 6)], c); line(i, [(9, 3), (6, 8)], hi)
    elif e == 'Wind': d.arc((2, 2, 11, 11), 90, 400, fill=c, width=2); d.arc((6, 6, 14, 14), 180, 450, fill=hi, width=2)
    else: poly(i, [(8, 1), (14, 6), (12, 14), (4, 14), (2, 6)], c); poly(i, [(8, 4), (11, 7), (8, 12), (5, 7)], hi)
    return outline(i, OUT)


TH = {'gold': ('gold', 'blood'), 'music': ('plum', 'gold'), 'petal': ('chalk', 'plum'), 'elec': ('steel', 'volt'), 'ember': ('char', 'fire'), 'silver': ('silver', 'water'), 'leaf': ('wind', 'gold'), 'volt': ('volt', 'gold'), 'fire': ('fire', 'gold'), 'ice': ('ice', 'ice'),
      'blood': ('blood', 'gold'), 'stone': ('stone', 'wind'), 'dusk': ('night', 'stone'), 'water': ('water', 'gold'), 'bronze': ('wood', 'stone'), 'pale': ('paper', 'ice'), 'shrine': ('leaf', 'gold'), 'thread': ('plum', 'volt')}
def art(piece, m, g, k):
    """k (0-17) varies the shape from set to set."""
    i = canvas(28, 28)
    if piece == 'Bloom': petals(i, (14, 13), 5 + k % 4, 12, .32 + .05 * (k % 3), [m[2], m[3]], k * .4); petals(i, (14, 13), 5 + k % 4, 7, .4, [m[3], m[4]], k * .4 + .5); ellipse(i, (11, 10, 16, 15), g[1]); put(i, 12, 11, g[2]); line(i, [(14, 20), (13, 27)], M['wind'][1], 2)
    elif piece == 'Plume':
        i = lit(28, 28, lambda t: poly(t, [(24, 1), (25, 9 + k % 3), (17, 19), (8, 22), (7, 14 - k % 2), (15, 5)], W), m); line(i, [(23, 3), (3, 26)], M['chalk'][4]); [line(i, [(x, 25 - x), (x + 4 + k % 2, 27 - x)], m[1]) for x in range(10, 19, 3 + k % 2)]; poly(i, [(8, 17), (11, 20), (8, 23), (5, 20)], g[1]); put(i, 8, 19, g[2])
    elif piece == 'Hourglass':
        if k % 2: i.alpha_composite(lit(28, 28, lambda t: (ellipse(t, (3, 4, 24, 25), W), rect(t, (11, 0, 16, 5), W)), m)); ellipse(i, (7, 8, 20, 21), M['chalk'][4]); line(i, [(14, 14), (14, 9)], OUT); line(i, [(14, 14), (17, 16)], g[1], 2)
        else: poly(i, [(8, 4), (19, 4), (14, 14)], hexc('d8ecff', 160)); poly(i, [(8, 23), (19, 23), (14, 13)], hexc('d8ecff', 160)); poly(i, [(10, 8), (17, 8), (14, 13)], g[1]); poly(i, [(9, 22), (18, 22), (14, 17)], g[1]); i.alpha_composite(lit(28, 28, lambda t: (rect(t, (5, 1, 22, 4), W), rect(t, (5, 23, 22, 26), W), rect(t, (5, 4, 6, 23), W), rect(t, (21, 4, 22, 23), W)), m))
    elif piece == 'Chalice':
        w = k % 3; i.alpha_composite(lit(28, 28, lambda t: (poly(t, [(4 + w, 4), (23 - w, 4), (20 - w, 13), (15, 17), (12, 17), (7 + w, 13)], W), rect(t, (12, 16, 15, 22), W), rect(t, (7, 23, 20, 26), W), *([ellipse(t, (0, 5, 8, 13), W), ellipse(t, (19, 5, 27, 13), W)] if k % 2 else [])), m)); ellipse(i, (5 + w, 1, 22 - w, 7), g[0]); ellipse(i, (6 + w, 2, 21 - w, 6), g[1]); poly(i, [(14, 8), (16, 11), (14, 14), (11, 11)], g[1]); put(i, 13, 10, g[2])
        if k % 2: [ellipse(i, b, (0, 0, 0, 0)) for b in ((2, 7, 4, 11), (23, 7, 25, 11))]
    else:
        n = 3 + 2 * (k % 2); i.alpha_composite(lit(28, 28, lambda t: (rect(t, (3, 17, 24, 22), W), *[poly(t, [(4 + j * 19 / (n - 1) - 3, 18), (4 + j * 19 / (n - 1) + 3, 18), (4 + j * 19 / (n - 1), (4 if j == n // 2 else 9 + k % 3))], W) for j in range(n)]), m)); poly(i, [(14, 11), (17, 15), (14, 19), (11, 15)], g[1]); put(i, 13, 14, g[2]); [put(i, x, 20, g[1]) for x in (6, 10, 17, 21)]
    return outline(i, OUT)


def buff(im, bad, c='3c3848'):
    b = Image.new('RGBA', (32, 32), (16, 12, 20, 255)); rect(b, (2, 2, 29, 29), hexc(c)); rect(b, (4, 4, 27, 27), hexc('24202e')); b.alpha_composite(im, ((32 - im.width) // 2, (32 - im.height) // 2))
    if bad: line(b, [(5, 27), (27, 5)], hexc('d03a3a'), 2)
    return b


def main():
    ar = dict(Mendfrost=mendfrost, WestwindOath=westwind, VioletDecree=violet, Dawnwing=dawnwing, Chalkbloom=chalk, WanderingMaple=maple, WintersGrudge=grudge, FirstSnow=snow, BedrockContract=bedrock, NightbaneVigil=nightbane, LastUsher=usher,
              HymnOfBreezes=hymn, MidsummerFlare=midsummer, TwoFacedTide=tide, TwoFacedTideBlade=tide_blade, Frostlotus=lotus, PopcrackerPrimer=primer, TidereadersAlmanac=almanac)
    out = {k: f() for k, f in ar.items()}; [v.save(f'Content/Items/Weapons/Elemental/{k}.png') for k, v in out.items()]
    ent = entities(); [v.save(f'Content/Projectiles/Elements/{k}.png') for k, v in ent.items()]
    P = 'Content/Projectiles/Elements/'; bolts().save(P + 'ArmBolt.png'); slash().save(P + 'ArmSwing.png'); shard().save(P + 'ElementShard.png')
    s = canvas(96, 16); ic = [icon(e) for e in EC]; [s.alpha_composite(i, (16 * k, 0)) for k, i in enumerate(ic)]; s.save('Common/Elements/ElementIcons.png')
    B = 'Content/Buffs/Elements/'
    sw = lit(24, 24, lambda t: (line(t, [(3, 20), (19, 4)], W, 4), line(t, [(4, 12), (11, 19)], W, 3)), M['silver']); st = canvas(24, 24); poly(st, burst_shape(6, 11, 5, (12, 12)), G['gold'][1]); sh = lit(24, 24, lambda t: poly(t, [(3, 3), (12, 1), (20, 3), (20, 12), (12, 23), (3, 12)], W), M['stone'])
    for n, b in dict(SkillRest=buff(sw, 1), BurstRest=buff(st, 1), ArmStance=buff(sw, 0, '6a5a2a'), ElementShield=buff(sh, 0, '6a5a2a'), FrostTalisman=buff(ic[2], 0), Riptide=buff(ic[1], 0), OmenBubble=buff(ic[1], 0, '2a4a8a')).items(): b.save(B + n + '.png')
    A = 'Content/Items/Artifacts/'; sets = json.load(open('tools/sprites/artifacts.json')); arts = []
    for k, x in enumerate(sets):
        if x['theme'] not in TH: continue  # those are in gen24
        m, g = M[TH[x['theme']][0]], G[TH[x['theme']][1]]
        for p in ('Bloom', 'Plume', 'Hourglass', 'Chalice', 'Crown'): i = art(p, m, g, k); i.save(f"{A}{x['cls']}{p}.png"); arts.append(i)
    i = lit(24, 20, lambda t: poly(t, [(1, 18), (6, 9), (12, 4), (17, 10), (22, 18)], W), M['gold']); [put(i, x, y, W) for x, y in ((9, 10), (14, 13), (6, 15), (18, 15), (12, 1), (4, 5), (20, 6))]; outline(i, OUT).save(A + 'GildedDust.png')
    i = lit(32, 26, lambda t: (rect(t, (2, 9, 29, 24), W), poly(t, [(2, 9), (29, 9), (25, 2), (6, 2)], W)), M['char']); rect(i, (2, 11, 29, 13), M['gold'][3]); rect(i, (6, 2, 7, 24), M['gold'][2]); rect(i, (24, 2, 25, 24), M['gold'][2]); poly(i, [(16, 8), (20, 13), (16, 18), (11, 13)], G['wind'][1]); put(i, 15, 11, W); outline(i, OUT).save(A + 'ArtifactCache.png')
    S = Image.new('RGBA', (900, 560), (52, 48, 66, 255)); x = y = 4; row = 0
    for im in list(out.values()) + list(ent.values()) + ic + [shard()]:
        if x + im.width > 896: x = 4; y += row + 4; row = 0
        S.alpha_composite(im, (x, y)); x += im.width + 5; row = max(row, im.height)
    y += row + 4
    for k, im in enumerate(arts): S.alpha_composite(im, (4 + k // 5 * 30 * 1 + 0, y + k % 5 * 30))
    S.alpha_composite(bolts(), (600, y - 20 if y + 150 < 560 else 380)); S.resize((1800, 1120), Image.NEAREST).save('/tmp/elements.png'); print(y)


if __name__ == '__main__': main()
