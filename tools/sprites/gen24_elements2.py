"""The second batch of elemental weapons, what they summon, and their artifacts (v0.27). All designs are original, drawn from each kit's theme.
Uses the helpers of gen23. Run from the mod root, after gen23_elements.py."""
import json, math, os, sys
sys.path.insert(0, os.path.dirname(__file__))
from PIL import Image, ImageDraw
from pixel import canvas, hexc, line, mix, outline, poly, put, ramp, rect, ellipse, shade_by_light  # noqa: E402
import gen23_elements as g23
from gen23_elements import M, G, W, OUT, Pen, bow, tome, lit, petals, burst_shape, with_a, icon, buff, art, EC, TH

M.update({
    'grass': ramp('10300c', '25601a', '4a9a2c', '8cd04c', 'e0f8a0'), 'moss': ramp('1a2410', '38461c', '66782e', '9cac50', 'd8e0a0'), 'rose': ramp('4a0c22', '8c1c3c', 'd04464', 'f48aa0', 'ffd8e0'),
    'rust': ramp('2e1a14', '5e3424', '96583a', 'c88a5c', 'f0c8a0'), 'azure': ramp('0a1e44', '1c4078', '3a72b4', '76b0e4', 'd4ecff'), 'ivory': ramp('5a5048', '948878', 'ccc2ae', 'f0e8d8', 'ffffff'),
    'obsidian': ramp('08060e', '18142a', '2e2848', '54487c', '9a8cd0'), 'coral': ramp('4e1414', '943028', 'dc6048', 'ff9c7c', 'ffdcc8'), 'sand': ramp('4a3416', '80602e', 'b8904e', 'e0c07e', 'fcecc0'),
})
G.update({k: tuple(hexc(c) for c in v) for k, v in {'grass': ('286414', '78d838', 'e8ffb0'), 'rose': ('8c1c3c', 'f45c80', 'ffe0e8'), 'ice2': ('2c4a9c', '90b8ff', 'ffffff'), 'ink': ('100c18', '3a3450', '8a80b0')}.items()})


def shaft(p, u, r, w=2): p.poly([(0, -w), (u, -w), (u, w), (0, w)], M[r])
def star(i, x, y, n, r, r2, c, off=-math.pi / 2): poly(i, burst_shape(n, r, r2, (x, y), off), c)
def arc(i, b, a, e, c, w=2): ImageDraw.Draw(i).arc(b, a, e, fill=c, width=w)


# ------------------------------------------------------------------ swords
def lotus_dancer():  # a slim curved blade rising out of lily petals, ribbon at the end
    p = Pen(50); L = p.len; shaft(p, 13, 'gold'); p.poly([(16, -3), (32, 0), (L - 8, -5), (L, -9), (L - 5, 1), (34, 6), (16, 3)], M['azure']); p.line([(18, 1), (34, 4), (L - 7, -1)], M['water'][4])
    for a in (-9, 9, -5, 5): p.poly([(12, 0), (15, a * .8), (21, a * 1.1), (18, a * .4)], M['rose'] if abs(a) == 9 else M['ivory'])
    p.gem(14, 0, G['water'], 2); p.line([(1, 0), (-1, 6), (5, 9), (3, 13)], G['rose'][1], 2); return p.done()
def raincourt():  # a courtier's straight blade; the guard is a cloud, and drops hang from it
    p = Pen(52); L = p.len; shaft(p, 15, 'obsidian'); [p.line([(u, -2), (u + 3, 2)], M['silver'][3]) for u in (3, 7, 11)]
    p.poly([(18, -3), (L - 8, -3), (L, 3), (18, 3)], M['silver']); p.line([(19, 1), (L - 6, 1)], G['water'][1]); [p.disc(16, v, r, M['azure']) for v, r in ((-6, 3), (6, 3), (0, 4))]
    p.gem(16, 0, G['water']); [p.gem(u, v, G['water'], 1) for u, v in ((11, 9), (8, 7), (12, -10))]; return p.done()
def syllogism():  # two mirrored halves of a blade with light between them
    p = Pen(52); L = p.len; shaft(p, 13, 'moss'); p.poly([(17, -6), (L - 12, -6), (L - 2, -1), (17, -1)], M['steel']); p.poly([(17, 1), (L - 2, 1), (L - 12, 6), (17, 6)], M['steel'])
    p.line([(17, 0), (L - 2, 0)], G['grass'][2]); [p.gem(u, 0, G['grass'], 1) for u in (24, 33, 42)]; p.poly([(12, -9), (17, -7), (17, 7), (12, 9)], M['gold']); p.gem(14, 0, G['grass'], 3); p.disc(0, 0, 2.5, M['gold']); return p.done()
def shears():  # half of a pair of tailor's scissors, silk still caught on the ring
    p = Pen(52); L = p.len; x, y = p.at(6, 0); i = p.img; arc(i, (x - 7, y - 7, x + 7, y + 7), 0, 360, M['rust'][3], 3); arc(i, (x - 6, y - 6, x + 6, y + 6), 200, 320, M['rust'][4], 1)
    p.poly([(12, -2), (20, -3), (20, 3), (12, 2)], M['rust']); p.poly([(20, -4), (L - 6, -2), (L, 2), (34, 5), (20, 4)], M['silver']); p.line([(22, 3), (L - 4, 2)], W); p.disc(20, 0, 3, M['stone']); p.gem(20, 0, G['stone'], 1)
    p.line([(9, 6), (15, 11), (24, 9), (30, 13)], G['blood'][1], 2); p.line([(9, 6), (13, 13), (20, 14)], M['ivory'][3]); return p.done()
def nightwatch():  # a needle-thin rapier behind a basket of dark metal
    p = Pen(56); L = p.len; shaft(p, 11, 'obsidian', 1.5); p.poly([(15, -1.8), (L - 6, -1.2), (L, 0), (L - 6, 1.2), (15, 1.8)], M['steel']); p.line([(16, 0), (L - 3, 0)], G['volt'][2])
    p.poly([(12, -8), (17, -5), (17, 5), (12, 8), (14, 0)], M['obsidian']); p.line([(13, 7), (6, 8), (0, 3)], M['silver'][3], 2); p.line([(13, -7), (18, -10)], M['silver'][3], 2); p.gem(15, 0, G['volt'], 2); p.disc(0, 0, 2.5, M['silver']); return p.done()
def encore():  # stage sword: footlight guard, a tear for a jewel, curtain cloth
    p = Pen(52); L = p.len; shaft(p, 13, 'azure'); p.poly([(17, -3), (28, -5), (L - 10, -3), (L, 0), (L - 10, 3), (28, 5), (17, 3)], M['ivory']); p.line([(18, 0), (L - 4, 0)], G['water'][1])
    p.poly([(12, -11), (15, -10), (18, -5), (18, 5), (15, 10), (12, 11), (14, 0)], M['gold']); [p.gem(13, v, G['water'], 1) for v in (-9, 9)]; p.gem(16, 0, G['water'], 3)
    p.poly([(11, 3), (5, 5), (0, 11), (6, 12), (12, 9)], M['azure']); return p.done()


# ------------------------------------------------------------------ greatswords
def lioness():  # a broad blade with a mane of flame at the guard and claw marks burnt in
    p = Pen(68); L = p.len; shaft(p, 18, 'char', 2.5); p.poly([(22, -8), (L - 18, -11), (L, 2), (L - 10, 9), (22, 8)], M['rust']); p.poly([(24, 4), (L - 12, 6), (L - 3, 3), (L - 12, 9), (24, 8)], M['gold'])
    [p.line([(u, -7), (u + 9, 2)], G['fire'][1], 2) for u in (36, 44, 52)]; [p.poly([(20, 0), (15, a), (24, a * 1.25), (25, a * .5)], M['fire']) for a in (-13, 13, -8, 8)]; p.disc(20, 0, 5, M['gold']); p.gem(20, 0, G['fire'], 2); p.disc(0, 0, 3, M['gold']); return p.done()
def cudgel():  # a studded club of dark stone with a bright rope and two stubby horns
    p = Pen(68); L = p.len; shaft(p, 24, 'wood', 2.5); [p.line([(u, -2), (u + 3, 2)], G['blood'][1]) for u in range(3, 20, 5)]; p.poly([(24, -4), (34, -8), (L - 8, -10), (L, -5), (L, 5), (L - 8, 10), (34, 8), (24, 4)], M['char'])
    [p.gem(u, v, G['stone'], 2) for u in (38, 50, 62, 74) for v in (-5, 5)]; [p.gem(u, 0, G['gold'], 1) for u in (44, 56, 68)]; [p.poly([(30, 6 * s), (26, 14 * s), (34, 17 * s), (33, 12 * s), (37, 7 * s)], M['ivory']) for s in (-1, 1)]
    p.poly([(23, -5), (27, -6), (27, 6), (23, 5)], M['blood']); p.line([(24, 5), (18, 10), (21, 15)], G['blood'][1], 2); return p.done()
def vinehook():  # a cleaver whose back is a coiled vine ending in a hook
    p = Pen(66); L = p.len; shaft(p, 18, 'wood', 2.5); p.poly([(20, -4), (L - 16, -7), (L - 4, 0), (L - 14, 12), (26, 10), (20, 5)], M['stone']); p.line([(26, 9), (L - 14, 11), (L - 5, 1)], M['ivory'][3]); p.poly([(24, -1), (38, -3), (46, 2), (38, 6), (24, 4)], M['moss']); p.gem(36, 1, G['grass'], 3)
    p.line([(14, 0), (22, -7), (38, -8), (L - 18, -10), (L - 6, -12), (L - 2, -7)], M['grass'][2], 3); p.line([(22, -8), (38, -9), (L - 18, -11)], M['grass'][4]); [p.poly([(u, -9), (u + 3, -15), (u + 7, -10)], M['grass']) for u in (30, 46, 60)]; p.disc(1, 0, 3, M['grass']); return p.done()
def parasol():  # a furled parasol: lace, thorns, a brass muzzle at the tip
    p = Pen(68); L = p.len; p.line([(0, 0), (-1, 6), (4, 8)], M['wood'][3], 3); shaft(p, 24, 'wood'); p.poly([(24, -10), (L - 14, -3), (L - 14, 3), (24, 10), (28, 0)], M['char']); [p.poly([(24, v), (L - 14, v * .25), (28, v * .55)], M['gold']) for v in (-8, 0, 8)]
    [p.disc(25, v, 2.2, M['ivory']) for v in (-9, -4, 4, 9)]; p.poly([(L - 14, -3), (L, -2.5), (L, 2.5), (L - 14, 3)], M['stone']); p.flat([(L - 2, -1), (L, -1), (L, 1), (L - 2, 1)], OUT)
    x, y = map(int, p.at(48, 0)); petals(p.img, (x, y), 5, 7, .5, [M['rose'][2], M['rose'][3]], .3); ellipse(p.img, (x - 2, y - 2, x + 2, y + 2), G['stone'][1]); return p.done()


# ------------------------------------------------------------------ spears
def severed():  # ice spearhead under one spread crane's wing, a red knot of rope
    p = Pen(76); L = p.len; shaft(p, L - 24, 'obsidian'); p.poly([(L - 24, -4), (L - 12, -5), (L, 0), (L - 12, 5), (L - 24, 4)], M['ice']); p.line([(L - 22, 0), (L - 4, 0)], W); [p.poly([(L - 25, 0), (L - 20 - k * 6, -9 - k * 2), (L - 34 - k * 6, -13 + k * 2), (L - 30, -2)], M['ivory']) for k in range(3)]
    p.flat([(L - 38, -11), (L - 46, -8), (L - 36, -7)], OUT); p.disc(L - 25, 0, 3.5, M['blood']); p.line([(L - 25, 2), (L - 32, 8), (L - 28, 12)], G['blood'][1], 2); p.line([(L - 25, 2), (L - 36, 5)], G['blood'][1], 2); p.gem(2, 0, G['ice'], 2); return p.done()
def verdict():  # a judge's scales crossed with a long-eared beast's head
    p = Pen(76); L = p.len; shaft(p, L - 26, 'obsidian'); [p.poly([(u, -3), (u + 3, -3), (u + 3, 3), (u, 3)], M['gold']) for u in (8, 30, 48)]; [p.poly([(L - 26, 2 * s), (L - 12, 11 * s), (L - 4, 13 * s), (L - 14, 5 * s)], M['obsidian']) for s in (-1, 1)]; p.poly([(L - 28, -5), (L - 16, -5), (L, 0), (L - 16, 5), (L - 28, 5)], M['gold'])
    p.line([(L - 24, 0), (L - 5, 0)], G['volt'][1], 2); [p.gem(L - 18, v, G['volt'], 1) for v in (-3, 3)]; [p.line([(L - 28, 4 * s), (L - 34, 10 * s)], M['gold'][3]) for s in (-1, 1)]; [p.disc(L - 36, 11 * s, 2.6, M['gold']) for s in (-1, 1)]; return p.done()
def perfumer():  # a lamp-post for a spear: glass bulb of scent between two leaves
    p = Pen(76); L = p.len; shaft(p, L - 28, 'silver'); p.line([(6, 2), (20, -3), (34, 3), (46, -2)], M['grass'][3]); x, y = p.at(L - 20, 0); i = p.img; ellipse(i, (x - 8, y - 8, x + 8, y + 8), M['ivory'][4]); ellipse(i, (x - 6, y - 4, x + 6, y + 7), G['grass'][1]); ellipse(i, (x - 5, y - 6, x - 1, y - 2), W)
    p.poly([(L - 14, -3), (L - 8, -4), (L, 0), (L - 8, 4), (L - 14, 3)], M['silver']); [p.poly([(L - 29, 0), (L - 25, 9 * s), (L - 14, 13 * s), (L - 19, 6 * s)], M['grass']) for s in (-1, 1)]; p.poly([(L - 31, -4), (L - 28, -4), (L - 28, 4), (L - 31, 4)], M['gold']); return p.done()
def repose():  # one long quiet blade; a storm ring turns around its neck
    p = Pen(80); L = p.len; shaft(p, L - 40, 'plum'); [p.line([(u, -2), (u + 4, 2)], M['gold'][3]) for u in range(4, 40, 8)]; p.poly([(L - 36, -3), (L - 20, -4), (L - 2, -10), (L, -7), (L - 14, 2), (L - 36, 4)], M['steel']); p.line([(L - 35, 3), (L - 14, 1), (L - 2, -7)], G['volt'][2]); p.line([(L - 34, -1), (L - 16, -2)], G['volt'][1])
    x, y = p.at(L - 38, 0); arc(p.img, (x - 9, y - 9, x + 9, y + 9), 20, 160, M['gold'][3], 2); arc(p.img, (x - 9, y - 9, x + 9, y + 9), 200, 340, M['gold'][3], 2); [p.gem(L - 38 + a, b, G['volt'], 1) for a, b in ((9, 0), (-9, 0))]; p.disc(L - 38, 0, 4, M['volt']); return p.done()
def debt():  # a scythe-toothed spear wound with a ledger's red thread and hanging seals
    p = Pen(80); L = p.len; shaft(p, L - 28, 'char'); [p.line([(u, -2), (u + 5, 2)], G['blood'][1]) for u in range(4, 60, 7)]; p.poly([(L - 28, -3), (L - 14, -7), (L, 0), (L - 14, 7), (L - 28, 3)], M['obsidian']); p.poly([(L - 24, -2), (L - 12, -3), (L - 4, 0), (L - 12, 3), (L - 24, 2)], M['blood'])
    p.poly([(L - 26, 3), (L - 24, 13), (L - 12, 19), (L - 18, 10), (L - 18, 5)], M['blood']); p.poly([(L - 26, -3), (L - 30, -10), (L - 24, -13), (L - 20, -5)], M['obsidian']); p.gem(L - 26, 0, G['blood'], 3); p.line([(L - 30, 2), (L - 38, 8)], G['blood'][1]); p.disc(L - 40, 9, 3, M['paper']); p.gem(L - 40, 9, G['blood'], 1); return p.done()


# ------------------------------------------------------------------ bows
def scraphunter():  # riveted scrap and cable, one lens of ice
    def tips(t): rect(t, (2, 1, 9, 7), W); rect(t, (2, 52, 9, 58), W); poly(t, [(12, 12), (20, 9), (17, 17)], W); poly(t, [(12, 47), (20, 50), (17, 42)], W)
    def ex(i): [put(i, x, y, M['gold'][4]) for x, y in ((5, 4), (5, 55), (15, 14), (15, 45), (18, 21), (18, 38))]; line(i, [(22, 22), (27, 26), (27, 33), (22, 37)], M['azure'][3]); rect(i, (24, 28, 28, 31), G['ice'][1])
    return bow(M['rust'], G['ice'], tips, M['steel'][1], M['azure'][3], ex)
def thicket():  # living wood that still grows leaves, a tail-like curl at the bottom
    def tips(t): poly(t, [(3, 5), (2, 0), (8, 3)], W); arc(t, (2, 46, 13, 58), 0, 300, W, 3)
    def ex(i): [poly(i, [(x, y), (x + 6, y - 5), (x + 9, y), (x + 5, y + 3)], M['grass'][2 + k % 2]) for k, (x, y) in enumerate(((12, 10), (18, 19), (18, 41), (12, 50)))]; petals(i, (20, 30), 5, 6, .5, [M['volt'][3]], .2); ellipse(i, (18, 28, 21, 31), G['gold'][1])
    return bow(M['moss'], G['grass'], tips, M['wood'][2], M['grass'][4], ex)
def dosage():  # white frame, a dropper of blue medicine as the grip, bubbles
    def tips(t): ellipse(t, (1, 1, 9, 9), W); ellipse(t, (1, 50, 9, 58), W)
    def ex(i): rect(i, (17, 22, 22, 37), M['ivory'][4]); rect(i, (18, 28, 21, 36), G['water'][1]); rect(i, (18, 19, 21, 21), M['rose'][2]); [arc(i, (x, y, x + r, y + r), 0, 360, M['water'][3], 1) for x, y, r in ((23, 12, 5), (25, 41, 4), (12, 5, 4))]
    return bow(M['ivory'], G['water'], tips, M['rose'][2], M['water'][3], ex)
def sleight():  # a fan of cards bent into a bow, sparks at the tips
    def tips(t): poly(t, [(1, 3), (9, 0), (12, 8), (4, 10)], W); poly(t, [(1, 56), (9, 59), (12, 51), (4, 49)], W)
    def ex(i):
        for k, (y, a) in enumerate(((13, -.5), (21, -.25), (38, .25), (46, .5))): x = 17 + 2 * (k in (1, 2)); c, s = math.cos(a), math.sin(a); poly(i, [(x + c * u - s * v, y + s * u + c * v) for u, v in ((-3, -4), (6, -4), (6, 4), (-3, 4))], M['ivory'][3 + k % 2]); star(i, x + 2 * c, y + 2 * s, 4, 3, 1, G['blood'][1] if k % 2 else OUT)
        star(i, 5, 5, 4, 4, 1.4, G['fire'][2]); star(i, 5, 54, 4, 4, 1.4, G['fire'][2])
    return bow(M['blood'], G['fire'], tips, M['char'][2], M['gold'][4], ex)
def dice():  # dark jade frame strung with a glowing thread, a die for a sight
    def tips(t): poly(t, [(2, 6), (4, 0), (12, 2), (9, 8)], W); poly(t, [(2, 53), (4, 59), (12, 57), (9, 51)], W)
    def ex(i): poly(i, [(22, 24), (28, 27), (28, 33), (22, 36), (16, 33), (16, 27)], M['azure'][2]); poly(i, [(22, 24), (28, 27), (22, 30), (16, 27)], M['azure'][4]); line(i, [(22, 30), (22, 36)], M['azure'][1]); [put(i, x, y, W) for x, y in ((18, 30), (20, 33), (24, 32), (26, 30), (24, 34))]; put(i, 22, 27, G['blood'][1])
    return bow(M['obsidian'], G['water'], tips, M['azure'][1], G['water'][1], ex)


# ------------------------------------------------------------------ tomes and the like
def moonjelly():
    def f(i): i.alpha_composite(lit(34, 38, lambda t: (ellipse(t, (10, 9, 23, 22), W)), M['water'])); rect(i, (9, 18, 24, 23), M['azure'][2]); [line(i, [(x, 18), (x - 1, 23), (x + 1, 28)], M['water'][3 + x % 2]) for x in (11, 14, 17, 20, 23)]; ellipse(i, (13, 11, 16, 14), W)
    return tome(M['azure'], G['water'], f)
def viper():
    def f(i): line(i, [(11, 27), (20, 26), (23, 22), (18, 19), (12, 17), (13, 12), (19, 10)], M['ivory'][3], 3); poly(i, [(18, 7), (25, 9), (24, 13), (18, 13)], M['ivory'][4]); put(i, 22, 10, G['blood'][1]); line(i, [(25, 11), (28, 12)], G['blood'][1]); poly(i, [(8, 24), (12, 20), (14, 25)], G['gold'][1])
    return tome(M['grass'], G['grass'], f)
def foxfire():
    def f(i): i.alpha_composite(lit(34, 38, lambda t: (poly(t, [(9, 9), (14, 13), (20, 12), (24, 7), (24, 18), (18, 25), (11, 19)], W)), M['ivory'])); line(i, [(12, 17), (14, 18)], G['blood'][1]); line(i, [(19, 17), (21, 16)], G['blood'][1]); [star(i, x, y, 4, 3, 1, G['volt'][2]) for x, y in ((11, 28), (24, 25))]
    return tome(M['plum'], G['volt'], f)
def dreamseed():
    def f(i): petals(i, (17, 18), 4, 11, .5, [M['grass'][3], M['grass'][2]], .7); petals(i, (17, 18), 4, 7, .5, [M['ivory'][4]], 0); ellipse(i, (14, 15, 20, 21), G['gold'][1]); ellipse(i, (16, 17, 18, 19), M['grass'][1])
    return tome(M['moss'], G['grass'], f)
def sharkwake():
    def f(i): poly(i, [(6, 24), (11, 20), (16, 23), (21, 19), (27, 22), (28, 29), (8, 32)], M['water'][3]); i.alpha_composite(lit(34, 38, lambda t: poly(t, [(12, 22), (17, 7), (21, 12), (23, 20)], W), M['steel'])); line(i, [(8, 26), (13, 23), (17, 26), (22, 22), (27, 25)], W); poly(i, [(24, 6), (27, 9), (23, 10)], G['gold'][1])
    return tome(M['coral'], G['water'], f)
def tidecall():
    def f(i): line(i, [(17, 8), (17, 28)], M['gold'][4], 2); line(i, [(10, 12), (24, 10)], M['gold'][4], 2); [arc(i, (x - 4, y - 4, x + 4, y + 4), 0, 180, M['gold'][3], 2) for x, y in ((10, 17), (24, 15))]; poly(i, [(17, 15), (21, 21), (17, 26), (13, 21)], G['water'][1]); put(i, 16, 19, W); [star(i, x, y, 4, 2, 1, G['water'][2]) for x, y in ((9, 28), (25, 26))]
    return tome(M['obsidian'], G['water'], f)
def halo():  # not a book: a broken ring of wind, with a charm and trailing ribbons
    i = canvas(42, 42); arc(i, (4, 4, 33, 33), -60, 240, M['wind'][2], 5); arc(i, (5, 5, 32, 32), -50, 100, M['wind'][4], 1); [poly(i, [(18 + 15 * math.cos(a) - 3, 18 + 15 * math.sin(a)), (18 + 21 * math.cos(a), 18 + 21 * math.sin(a)), (18 + 15 * math.cos(a) + 3, 18 + 15 * math.sin(a))], M['gold'][3]) for a in (.2, 1.57, 3.0)]
    star(i, 18, 18, 4, 8, 2.5, G['wind'][2]); ellipse(i, (15, 15, 20, 20), M['azure'][2]); line(i, [(27, 30), (33, 34), (31, 40)], M['azure'][3], 2); line(i, [(24, 32), (27, 38), (23, 41)], M['azure'][2], 2); return outline(i, OUT)
def fan():  # a folding fan of plumes with a painted cloud
    i = canvas(44, 40); c = (21, 36)
    for k in range(9): a = math.radians(-160 + 17.5 * k); poly(i, [c, (c[0] + 30 * math.cos(a - .13), c[1] + 30 * math.sin(a - .13)), (c[0] + 34 * math.cos(a), c[1] + 34 * math.sin(a)), (c[0] + 30 * math.cos(a + .13), c[1] + 30 * math.sin(a + .13))], M['wind'][3 + k % 2]); line(i, [c, (c[0] + 27 * math.cos(a), c[1] + 27 * math.sin(a))], M['wood'][2])
    [ellipse(i, b, M['azure'][k]) for b, k in (((12, 12, 20, 19), 3), ((18, 9, 27, 18), 4), ((24, 13, 31, 19), 3))]; ellipse(i, (18, 33, 24, 39), M['gold'][3]); return outline(i, OUT)
def knuckles():  # a padded gauntlet: iron plates, a cog for a cuff, frost on the knuckles
    p = Pen(40); L = p.len; p.poly([(0, -6), (10, -7), (10, 7), (0, 6)], M['char']); p.poly([(8, -8), (13, -9), (13, 9), (8, 8)], M['gold']); p.poly([(13, -7), (24, -9), (L - 9, -8), (L - 9, 8), (24, 9), (13, 7)], M['steel']); p.poly([(18, 7), (26, 12), (32, 10), (28, 5)], M['steel'])
    [p.poly([(L - 11, v - 2.4), (L - 2, v - 1.6), (L - 2, v + 1.6), (L - 11, v + 2.4)], M['ice']) for v in (-6, -1.5, 3, 7)]; p.disc(20, 0, 4, M['azure']); p.gem(20, 0, G['ice'], 2); p.line([(2, -5), (2, 5)], M['silver'][3]); return p.done()


def entities():
    o = {}; k3 = lambda a, b, r, c=(20, 20): (c[0] + r * math.cos(a) * b, c[1] + r * math.sin(a) * b)
    i = canvas(40, 40); [arc(i, (3 + k * 2, 3 + k * 2, 36 - k * 2, 36 - k * 2), 30 + k * 60, 230 + k * 60, M['volt'][2 + k % 3], 2) for k in range(4)]; i.alpha_composite(lit(40, 40, lambda t: poly(t, [(8, 20), (20, 11), (31, 20), (20, 28)], W), M['volt'])); ellipse(i, (16, 15, 23, 24), W); rect(i, (19, 15, 20, 24), M['volt'][0]); o['StormEye'] = i
    i = lit(44, 48, lambda t: (ellipse(t, (4, 2, 39, 32), W), rect(t, (0, 22, 43, 47), (0, 0, 0, 0))), M['water']); [line(i, [(x, 21), (x + (-2, 2)[j % 2], 30), (x + (1, -2)[j % 2], 40 - 3 * (j % 3))], M['water'][3 + j % 2], 2) for j, x in enumerate(range(9, 37, 5))]; arc(i, (15, 7, 28, 20), 60, 300, W, 2); ellipse(i, (9, 9, 13, 13), W); o['MoonJelly'] = i
    i = canvas(48, 40); [poly(i, [(x - 4, 34), (x - 2, 34 - h * .6), (x + 1, 34 - h), (x + 5, 34)], M['fire'][c]) for x, h, c in ((10, 18, 1), (38, 20, 1), (17, 26, 2), (31, 28, 2), (24, 33, 3))]; [i.alpha_composite(lit(48, 40, lambda t: ellipse(t, (x, 29, x + 11, 38), W), M['char'])) for x in (3, 13, 24, 34)]; line(i, [(7, 33), (12, 35)], G['fire'][1]); line(i, [(28, 33), (33, 35)], G['fire'][1]); o['EmberSanctum'] = i
    i = canvas(44, 40); [(line(i, [(x, 38), (x + d, y + 6)], M['grass'][1], 2), petals(i, (x + d, y), 6, r, .42, [M['volt'][3], M['rose'][4]], x), ellipse(i, (x + d - 2, y - 2, x + d + 2, y + 2), G['gold'][1])) for x, y, d, r in ((12, 18, -3, 9), (31, 16, 3, 9), (21, 11, 0, 11))]; o['MindGrove'] = i
    i = canvas(46, 24); pts = [(3 + k, 12 + 6 * math.sin(k * .42)) for k in range(0, 34)]; [ellipse(i, (x - w, y - w, x + w, y + w), M['ivory'][2 + (j // 4) % 2]) for j, (x, y) in enumerate(pts) for w in (min(4, 1 + j * .15),)]; i.alpha_composite(lit(46, 24, lambda t: poly(t, [(32, 7), (39, 7), (45, 12), (39, 17), (32, 16)], W), M['ivory'])); rect(i, (39, 9, 40, 10), G['blood'][1]); o['PaleViper'] = i
    i = canvas(36, 36); i.alpha_composite(lit(36, 36, lambda t: (rect(t, (13, 6, 22, 11), W), poly(t, [(12, 11), (23, 11), (30, 24), (26, 32), (9, 32), (5, 24)], W)), M['ivory'])); poly(i, [(9, 21), (26, 21), (28, 25), (25, 30), (10, 30), (7, 25)], G['grass'][1]); rect(i, (14, 2, 21, 6), M['wood'][3]); rect(i, (16, 22, 18, 29), W); rect(i, (14, 24, 21, 26), W); o['RemedyVeil'] = i
    i = canvas(36, 36); ellipse(i, (2, 2, 33, 33), with_a(M['water'][3], 130)); arc(i, (2, 2, 33, 33), 0, 360, M['water'][4], 2); ellipse(i, (8, 7, 14, 12), W); poly(i, [(18, 27), (10, 18), (13, 14), (18, 18), (23, 14), (26, 18)], G['rose'][1]); o['CureBubble'] = i
    i = lit(16, 16, lambda t: ellipse(t, (3, 3, 12, 12), W), M['water']); o['TideStream'] = i
    i = canvas(56, 44); i.alpha_composite(lit(56, 44, lambda t: (ellipse(t, (6, 10, 40, 34), W), ellipse(t, (32, 8, 50, 28), W), *[rect(t, (x, 28, x + 5, 42), W) for x in (10, 18, 29, 36)]), M['sand'])); [poly(i, p, M['stone'][3]) for p in ([(36, 10), (32, 2), (41, 7)], [(47, 10), (52, 2), (44, 7)])]; [line(i, [(x, 12), (x - 3, 32)], M['sand'][1]) for x in (14, 21, 28)]; line(i, [(6, 18), (1, 26)], M['sand'][2], 2); rect(i, (45, 15, 46, 17), OUT); rect(i, (30, 14, 32, 31), G['blood'][1]); o['StrawBull'] = i
    i = canvas(52, 52); arc(i, (3, 3, 48, 48), 0, 360, M['ice'][2], 2); [star(i, *k3(a, 1, 19, (26, 26)), 4, 5, 1.6, M['ice'][4], a) for a in [math.tau * j / 6 for j in range(6)]]; [line(i, [k3(a, 1, 13, (26, 26)), k3(a + math.pi, 1, 13, (26, 26))], M['ice'][3], 2) for a in (0, math.pi / 3, -math.pi / 3)]; ellipse(i, (22, 22, 29, 29), W); o['QuietRite'] = i
    i = lit(34, 44, lambda t: (rect(t, (6, 38, 27, 43), W), rect(t, (10, 22, 23, 38), W), poly(t, [(2, 22), (17, 13), (31, 22)], W)), M['steel']); rect(i, (14, 26, 19, 36), G['volt'][1]); rect(i, (16, 28, 17, 34), W); i.alpha_composite(lit(34, 44, lambda t: poly(t, [(11, 13), (10, 2), (15, 7), (19, 7), (24, 2), (23, 13)], W), M['ivory'])); [put(i, x, 9, G['blood'][1]) for x in (14, 20)]; o['FoxShrine'] = i
    i = canvas(100, 100); [petals(i, k3(math.tau * k / 6, 1, 34, (50, 50)), 5, 13, .45, [M['rose'][3], M['ivory'][4]], k) for k in range(6)]; arc(i, (8, 8, 91, 91), 0, 360, M['water'][3], 3); arc(i, (16, 16, 83, 83), 30, 300, with_a(M['water'][4], 190), 2); o['LotusWheel'] = i
    i = lit(36, 34, lambda t: (rect(t, (9, 3, 26, 26), W), ellipse(t, (1, 23, 34, 32), W)), M['char']); rect(i, (9, 19, 26, 23), G['blood'][1]); star(i, 22, 21, 4, 5, 2, G['fire'][2]); star(i, 17, 4, 5, 4, 1.6, G['fire'][1]); o['TopHat'] = i
    i = canvas(40, 40); [star(i, *k3(math.tau * k / 5, 1, 12), 4, 7, 2, (G['fire'][1], G['fire'][2], M['blood'][3])[k % 3], k) for k in range(5)]; star(i, 20, 20, 8, 9, 4, W); o['SparkParade'] = i
    i = canvas(34, 48); body = lit(34, 48, lambda t: (ellipse(t, (11, 2, 22, 14), W), poly(t, [(11, 13), (22, 13), (29, 40), (20, 46), (6, 42)], W), poly(t, [(9, 10), (4, 24), (11, 20)], W)), M['water']); body.putalpha(body.getchannel('A').point(lambda v: v * 200 // 255)); i.alpha_composite(body); line(i, [(23, 20), (31, 34)], M['silver'][4], 2); o['RainShade'] = i
    i = canvas(48, 40); [ellipse(i, b, M['azure'][c]) for b, c in (((3, 8, 24, 24), 2), ((22, 6, 45, 24), 2), ((12, 2, 34, 20), 3))]; [poly(i, [(x, y), (x + 3, y + 9), (x, y + 13), (x - 3, y + 9)], M['water'][3 + x % 2]) for x, y in ((9, 25), (19, 23), (29, 26), (39, 23))]; o['RainGarden'] = i
    i = canvas(60, 60); arc(i, (3, 3, 56, 56), 0, 360, M['grass'][3], 2); petals(i, (30, 30), 8, 25, .22, [M['grass'][2], M['grass'][3]]); petals(i, (30, 30), 8, 15, .3, [M['ivory'][4], M['rose'][4]], .4); ellipse(i, (24, 24, 35, 35), G['gold'][1]); ellipse(i, (27, 27, 32, 32), M['grass'][1]); o['DreamShrine'] = i
    i = canvas(22, 30); poly(i, [(11, 0), (21, 10), (17, 27), (4, 27), (0, 10)], M['grass'][3]); poly(i, [(11, 3), (18, 11), (15, 24), (6, 24), (3, 11)], M['grass'][4]); line(i, [(7, 20), (14, 7)], W, 2); o['MirrorRing'] = i
    i = canvas(40, 42); i.alpha_composite(lit(40, 42, lambda t: poly(t, [(6, 10), (33, 10), (36, 24), (27, 39), (12, 39), (3, 24)], W), M['wood'])); [poly(i, [(x, 11), (x + d, 0), (x + 5, 11)], M['grass'][c]) for x, d, c in ((6, -2, 2), (13, 1, 3), (20, 4, 3), (28, 8, 2))]; [(poly(i, p, G['grass'][1]), ) for p in ([(9, 17), (17, 20), (10, 23)], [(30, 17), (22, 20), (29, 23)])]; rect(i, (12, 29, 27, 33), OUT); [rect(i, (x, 29, x + 1, 31), M['ivory'][4]) for x in (14, 18, 22, 26)]; line(i, [(20, 13), (20, 26)], M['gold'][3], 2); o['JungleMask'] = i
    def die(i, x, y, r, m): poly(i, [(x, y - r), (x + r, y - r / 2), (x + r, y + r / 2), (x, y + r), (x - r, y + r / 2), (x - r, y - r / 2)], m[2]); poly(i, [(x, y - r), (x + r, y - r / 2), (x, y), (x - r, y - r / 2)], m[4]); poly(i, [(x, y), (x + r, y - r / 2), (x + r, y + r / 2), (x, y + r)], m[1]); [put(i, int(x + a), int(y + b), W) for a, b in ((-r * .5, r * .25), (r * .35, r * .1), (r * .65, r * .45))]; put(i, int(x), int(y - r / 2), G['blood'][1])
    i = canvas(38, 34); die(i, 12, 13, 10, M['azure']); die(i, 26, 21, 9, M['water']); o['DiceThrow'] = i
    i = canvas(64, 42); i.alpha_composite(lit(64, 42, lambda t: (rect(t, (22, 10, 60, 20), W), rect(t, (57, 8, 62, 22), W), ellipse(t, (14, 6, 32, 24), W)), M['stone'])); i.alpha_composite(lit(64, 42, lambda t: poly(t, [(8, 20), (42, 20), (36, 29), (12, 29)], W), M['char'])); [(ellipse(i, (x, 24, x + 15, 39), M['wood'][3]), ellipse(i, (x + 3, 27, x + 12, 36), M['wood'][1]), line(i, [(x + 7, 25), (x + 7, 38)], M['gold'][3]), line(i, [(x + 1, 31), (x + 14, 31)], M['gold'][3])) for x in (6, 28)]; petals(i, (23, 15), 5, 6, .5, [M['rose'][2]]); o['CannonSalute'] = i
    i = canvas(64, 48); i.alpha_composite(lit(64, 48, lambda t: (poly(t, [(18, 26), (40, 22), (34, 32)], W), poly(t, [(36, 26), (46, 10), (50, 9), (41, 28)], W), poly(t, [(24, 26), (6, 2), (34, 20)], W), poly(t, [(30, 24), (24, 0), (40, 20)], W), poly(t, [(18, 27), (2, 34), (20, 32)], W)), M['ivory'])); poly(i, [(47, 9), (60, 13), (49, 14)], M['stone'][3]); poly(i, [(45, 7), (50, 6), (49, 10)], G['blood'][1]); [star(i, x, y, 4, 3, 1, G['wind'][2]) for x, y in ((14, 14), (30, 10), (28, 28))]; line(i, [(28, 31), (22, 44)], M['wind'][1]); o['StarCrane'] = i
    i = canvas(32, 48); i.alpha_composite(lit(32, 48, lambda t: (poly(t, [(8, 12), (23, 12), (20, 5), (11, 5)], W), rect(t, (6, 34, 25, 38), W), poly(t, [(9, 38), (22, 38), (26, 47), (5, 47)], W)), M['silver'])); ellipse(i, (6, 11, 25, 35), with_a(M['ivory'][4], 170)); ellipse(i, (9, 18, 22, 33), G['grass'][1]); star(i, 16, 26, 4, 6, 2, G['grass'][2]); arc(i, (11, 0, 20, 9), 180, 360, M['gold'][3], 2); o['ScentLamp'] = i
    i = canvas(32, 40); i.alpha_composite(lit(32, 40, lambda t: (ellipse(t, (10, 1, 21, 13), W), poly(t, [(2, 14), (29, 14), (25, 21), (20, 20), (25, 38), (6, 38), (11, 20), (6, 21)], W)), M['paper'])); line(i, [(12, 14), (19, 26)], M['paper'][1]); rect(i, (10, 22, 21, 25), G['blood'][1]); [put(i, x, 7, OUT) for x in (13, 18)]; line(i, [(26, 24), (30, 36)], M['silver'][4], 2); o['PaperDoll'] = i
    s = canvas(34, 34 * 3)
    for r, (m, mouth) in enumerate((('ivory', 0), ('azure', 1), ('rose', 2))):
        t = lit(34, 34, lambda t: poly(t, [(4, 5), (17, 3), (29, 5), (28, 20), (17, 30), (5, 20)], W), M[m]); [poly(t, [(x, 12), (x + 7, 11 + (r == 2) * 2), (x + 6, 15), (x + 1, 15)], OUT) for x in (7, 19)]
        if mouth == 0: arc(t, (10, 14, 23, 26), 10, 170, OUT, 2)
        elif mouth == 1: line(t, [(13, 22), (20, 22)], OUT, 2)
        else: arc(t, (11, 21, 22, 31), 190, 350, OUT, 2); line(t, [(10, 16), (10, 21)], G['water'][1], 2)
        line(t, [(4, 6), (1, 13)], M['gold'][3], 2); line(t, [(29, 6), (32, 13)], M['gold'][3], 2); s.alpha_composite(outline(t, OUT), (0, 34 * r))
    i = canvas(34, 46); i.alpha_composite(lit(34, 46, lambda t: (ellipse(t, (11, 3, 22, 14), W), poly(t, [(13, 13), (20, 13), (29, 40), (17, 45), (4, 40)], W)), M['azure'])); line(i, [(13, 18), (4, 14)], M['azure'][3], 2); line(i, [(20, 18), (29, 14)], M['azure'][3], 2); ellipse(i, (15, 9, 18, 12), OUT); [(line(i, [(x, y), (x, y - 5)], G['gold'][1]), ellipse(i, (x - 2, y - 1, x, y + 1), G['gold'][1])) for x, y in ((30, 8), (5, 8))]; [put(i, x, y, W) for x, y in ((12, 30), (20, 34), (16, 24), (24, 38))]; o['StageSinger'] = i
    i = lit(20, 24, lambda t: (poly(t, [(10, 0), (17, 12), (3, 12)], W), ellipse(t, (3, 8, 17, 22), W)), M['water']); ellipse(i, (6, 13, 9, 17), W); star(i, 12, 15, 4, 3, 1, G['gold'][2]); o['SourceDrop'] = i
    i = lit(24, 26, lambda t: poly(t, [(12, 1), (21, 9), (20, 19), (12, 25), (4, 19), (3, 9)], W), M['grass']); line(i, [(12, 2), (12, 24)], M['grass'][1]); ellipse(i, (8, 9, 15, 17), G['water'][1]); put(i, 10, 11, W); poly(i, [(12, 3), (16, 0), (19, 4)], M['grass'][3]); o['SeedCore'] = i
    o = {k: outline(v, OUT) for k, v in o.items()}; o['StageMask'] = s; return o


def more_icons():
    c = G['grass']; a = canvas(16, 16); poly(a, [(13, 2), (13, 8), (8, 13), (3, 12), (3, 7), (7, 3)], c[1]); line(a, [(12, 3), (3, 13)], c[2])
    b = canvas(16, 16); poly(b, [(7, 13), (1, 9), (2, 4), (7, 7)], c[1]); poly(b, [(8, 13), (14, 9), (13, 4), (8, 7)], c[1]); poly(b, [(9, 1), (6, 6), (8, 6), (7, 11), (11, 4), (9, 4)], G['volt'][2]); return outline(a, OUT), outline(b, OUT)


TH2 = {'moss': ('moss', 'grass'), 'dawn': ('ivory', 'gold'), 'lacquer': ('char', 'gold'), 'pearl': ('ivory', 'water'), 'sand': ('sand', 'grass'), 'dune': ('sand', 'wind'), 'cinnabar': ('coral', 'gold'), 'jade': ('wind', 'ice2'), 'lotus': ('rose', 'grass'), 'dew': ('azure', 'wind'),
       'coral': ('coral', 'water'), 'court': ('steel', 'gold'), 'velvet': ('gold', 'rose'), 'night': ('obsidian', 'stone'), 'masque': ('ivory', 'blood'), 'smoke': ('char', 'fire'), 'mural': ('rust', 'gold'), 'obsidian': ('obsidian', 'fire')}


def main():
    ar = dict(ScraphuntersBow=scraphunter, MoonjellyGrimoire=moonjelly, ThicketWarden=thicket, WhiteViperPharmacopeia=viper, BubblingDosage=dosage, EmberLioness=lioness, OnisCudgel=cudgel, SeveredCrane=severed, FoxfireFolio=foxfire, LotusDancer=lotus_dancer, ColdIronKnuckles=knuckles,
              JackalsVerdict=verdict, SleightOfFlame=sleight, RaincourtBlade=raincourt, DreamseedCodex=dreamseed, DriftersHalo=halo, MirroredSyllogism=syllogism, VinehookCleaver=vinehook, LoadedDice=dice, RosethornParasol=parasol, CloudcraneFan=fan, PerfumersLamp=perfumer,
              SharkwakeAlmanac=sharkwake, SilkenShears=shears, NightwatchRapier=nightwatch, ThundersRepose=repose, EncoreOfTears=encore, SovereignTidecall=tidecall, CrimsonDebt=debt)
    assert len(ar) == 29
    out = {k: f() for k, f in ar.items()}; [v.save(f'Content/Items/Weapons/Elemental/{k}.png') for k, v in out.items()]
    ent = entities(); [v.save(f'Content/Projectiles/Elements/{k}.png') for k, v in ent.items()]
    ic = [icon(e) for e in EC] + list(more_icons()); s = canvas(128, 16); [s.alpha_composite(i, (16 * k, 0)) for k, i in enumerate(ic)]; s.save('Common/Elements/ElementIcons.png')
    heart = lit(24, 22, lambda t: (ellipse(t, (2, 2, 12, 12), W), ellipse(t, (11, 2, 21, 12), W), poly(t, [(3, 9), (20, 9), (12, 20)], W)), M['blood']); chain = heart.copy(); line(chain, [(2, 14), (21, 5)], M['silver'][3], 2); fan2 = canvas(24, 24); star(fan2, 12, 12, 5, 11, 5, G['water'][1]); star(fan2, 12, 12, 5, 6, 3, G['gold'][2]); th = canvas(24, 24); line(th, [(2, 18), (8, 6), (15, 17), (21, 5)], G['water'][1], 2)
    for n, b in dict(LifeBond=buff(outline(chain, OUT), 0, '6a1a2a'), Fanfare=buff(outline(fan2, OUT), 0, '2a4a8a'), LifelineMark=buff(outline(th, OUT), 0, '2a4a8a')).items(): b.save(f'Content/Buffs/Elements/{n}.png')
    TH.update(TH2); sets = json.load(open('tools/sprites/artifacts.json')); arts = []
    for k, x in enumerate(sets):
        if x['theme'] not in TH2: continue
        m, g = M[TH[x['theme']][0]], G[TH[x['theme']][1]]
        for p in ('Bloom', 'Plume', 'Hourglass', 'Chalice', 'Crown'): i = art(p, m, g, k); i.save(f"Content/Items/Artifacts/{x['cls']}{p}.png"); arts.append(i)
    print(len(out), len(ent), len(arts))
    S = Image.new('RGBA', (820, 600), (52, 48, 66, 255)); x = y = 4; row = 0
    for im in list(out.values()) + list(ent.values()) + ic:
        if x + im.width > 816: x = 4; y += row + 4; row = 0
        S.alpha_composite(im, (x, y)); x += im.width + 5; row = max(row, im.height)
    y += row + 4; [S.alpha_composite(im, (4 + k // 5 * 30, min(570, y + k % 5 * 30))) for k, im in enumerate(arts)]; S.resize((1640, 1200), Image.NEAREST).save('/tmp/elements2.png')


if __name__ == '__main__': main()
