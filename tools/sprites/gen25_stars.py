"""The 3 and 4 star elemental weapons, what they drop, and the Primal Gem (v0.28). Original designs: every weapon is built from parts
(blade, guard, grip, ornament) picked for its theme. Uses the helpers of gen23 and gen24. Run from the mod root."""
import math, os, sys
sys.path.insert(0, os.path.dirname(__file__))
from PIL import Image, ImageDraw
from pixel import canvas, hexc, line, mix, outline, poly, put, ramp, rect, ellipse, shade_by_light  # noqa: E402
import gen24_elements2  # noqa: F401  (adds its palettes)
from gen24_elements2 import star, arc
from gen23_elements import M, G, W, OUT, Pen, bow, tome, lit, petals

M.update({'iron': ramp('16181e', '30343e', '4e5664', '788294', 'b0bac8'), 'brass': ramp('3a2408', '6e4a14', 'a8782a', 'd8ac50', 'f8e09a'), 'bone': ramp('4a4030', '887a5c', 'c0b08a', 'e6dab6', 'fffbe8'), 'teal': ramp('06262c', '10505a', '248690', '5cc0c4', 'c0f4ee'),
          'lapis': ramp('0c1038', '1e2a70', '3a4cac', '6c84e0', 'c0d0ff'), 'sun': ramp('5a1c04', 'a04408', 'e07c14', 'ffb638', 'fff0a0'), 'violet': ramp('1c0e34', '3c2268', '6844a4', '9c78d8', 'dcc4ff')})
G.update({k: tuple(hexc(c) for c in v) for k, v in {'red': ('7a1010', 'f04040', 'ffc0b0'), 'white': ('9098a8', 'e8f0f8', 'ffffff'), 'teal': ('0c5a60', '40d0c8', 'd8fff8'), 'sun': ('a04408', 'ffa828', 'fff4b8'), 'violet': ('3c2268', 'a070f0', 'e8d8ff')}.items()})


# ------------------------------------------------------------------ parts, along the pen's diagonal (b = where the blade starts, L = its tip, w = half width)
BLADE = {
    'straight': lambda b, L, w: [(b, -w), (L - 7, -w), (L, 0), (L - 7, w), (b, w)],
    'taper': lambda b, L, w: [(b, -w * 1.2), (L - 12, -w * .8), (L, 0), (L - 12, w * .8), (b, w * 1.2)],
    'leaf': lambda b, L, w: [(b, -w * .5), (b + (L - b) * .35, -w * .7), (b + (L - b) * .65, -w * 1.4), (L, 0), (b + (L - b) * .65, w * 1.4), (b + (L - b) * .35, w * .7), (b, w * .5)],
    'saber': lambda b, L, w: [(b, -w), (b + (L - b) * .5, -w * .2), (L - 6, -w * 1.6), (L, -w * 2.4), (L - 3, 0), (b + (L - b) * .5, w * 1.8), (b, w)],
    'cutlass': lambda b, L, w: [(b, -w * .8), (b + (L - b) * .6, -w * .6), (L, -w * 1.6), (L - 5, w * 1.7), (b + (L - b) * .6, w * 1.9), (b, w * .9)],
    'needle': lambda b, L, w: [(b, -w * .55), (L, -.4), (L, .4), (b, w * .55)],
    'broad': lambda b, L, w: [(b, -w), (L - 10, -w * 1.15), (L, -w * .2), (L - 4, w * .9), (b, w)],
    'cleaver': lambda b, L, w: [(b, -w * .5), (L - 3, -w * .7), (L, 0), (L - 2, w * 1.6), (b + 6, w * 1.5), (b, w * .6)],
    'jag': lambda b, L, w: [(b, -w), (b + (L - b) * .3, -w * 1.4), (b + (L - b) * .36, -w * .8), (b + (L - b) * .65, -w * 1.4), (b + (L - b) * .7, -w * .7), (L, 0), (b + (L - b) * .78, w * 1.3), (b + (L - b) * .7, w * .7), (b + (L - b) * .4, w * 1.4), (b + (L - b) * .32, w * .8), (b, w)],
    'fork': lambda b, L, w: [(b, -w), (L, -w * 1.3), (L - 12, -w * .1), (L - 16, 0), (L - 8, w * .3), (L - 4, w * 1.3), (b, w)],
    'bar': lambda b, L, w: [(b, -w), (L, -w), (L, w), (b, w)],
    'club': lambda b, L, w: [(b, -w * .6), (L - 8, -w * 1.2), (L, -w * .6), (L, w * .6), (L - 8, w * 1.2), (b, w * .6)],
    'wedge': lambda b, L, w: [(b, -w * .4), (L - 6, -w * 1.5), (L, 0), (L - 6, w * 1.5), (b, w * .4)],
}


def guard(p, u, kind, pal, w):
    m = M[pal]
    if kind == 'cross': p.poly([(u - 1.5, -w), (u + 1.5, -w), (u + 1.5, w), (u - 1.5, w)], m)
    elif kind == 'wing': [p.poly([(u - 1, 0), (u - 2, w * .6 * s), (u + 5, w * 1.2 * s), (u + 4, w * .4 * s), (u + 2, 0)], m) for s in (-1, 1)]
    elif kind == 'hook': [p.poly([(u - 1, 0), (u - 1, w * s), (u - 6, w * 1.2 * s), (u - 3, w * .5 * s), (u + 2, 0)], m) for s in (-1, 1)]
    elif kind == 'disc': p.disc(u, 0, w * .75, m)
    elif kind == 'gear': [p.disc(u + w * .7 * math.cos(a), w * .7 * math.sin(a), 1.6, m) for a in (k * math.pi / 3 for k in range(6))]; p.disc(u, 0, w * .6, m)
    elif kind == 'petal': [p.poly([(u, 0), (u + 2 + a * 0, a * w * .7), (u + 5, a * w), (u + 5, a * w * .4)], m) for a in (-1, 1)]; [p.poly([(u, 0), (u - 3, a * w * .8), (u + 1, a * w * .9)], m) for a in (-1, 1)]
    elif kind == 'half': p.poly([(u - 1.5, 0), (u - 1.5, w * 1.1), (u - 8, w * 1.1), (u - 6, w * .7), (u - 1, w * .6), (u + 2, 0)], m); p.poly([(u - 1.5, 0), (u - 1.5, -w * .7), (u + 1.5, -w * .7), (u + 1.5, 0)], m)


def ornament(p, kind, u, L, w, g):
    i, c = p.img, G[g]
    if kind == 'tassel': p.line([(3, 1), (7, 6), (12, 8)], c[1], 2); p.flat([(11, 7), (17, 8), (13, 12)], c[1])
    elif kind == 'ribbon': p.line([(u, 3), (u - 6, 8), (u - 3, 13), (u - 9, 15)], c[1], 2)
    elif kind == 'leafy': [p.poly([(u + k, -w), (u + k + 3, -w - 5), (u + k + 7, -w - 1)], M['grass']) for k in (4, 13)]
    elif kind == 'line': p.line([(u + 5, 0), (L - 8, 0)], c[1])
    elif kind == 'gems': [p.gem(u + 6 + k * (L - u - 14) / 3, 0, G[g], 1) for k in range(3)]
    elif kind == 'notch': [p.line([(x, -w), (x + 3, 0)], c[1]) for x in (u + 8, u + 15, u + 22)]
    elif kind == 'edge': p.line([(u + 4, w * .8), (L - 7, w * .7)], c[2])
    elif kind == 'teeth': [p.poly([(x, w), (x + 4, w), (x + 2, w + 4)], M['silver']) for x in range(int(u) + 6, int(L) - 8, 6)]
    elif kind == 'bell': p.disc(u - 3, 8, 3.2, M['gold']); p.line([(u, 3), (u - 2, 6)], c[1])
    elif kind == 'spots': [p.disc(x, v, 1.4, M['ivory']) for x, v in ((u + 8, -1), (u + 15, 1.5), (u + 22, -1.5))]
    elif kind == 'rings': [p.line([(x, -w - 1), (x, w + 1)], M['gold'][3], 2) for x in (u + 5, u + 12, u + 19)]
    elif kind == 'stars': [star(i, *p.at(x, v), 4, 3, 1, c[2]) for x, v in ((u + 9, 0), (L - 11, 0))]
    elif kind == 'flower': x, y = map(int, p.at(u, 0)); petals(i, (x, y), 5, 6, .5, [c[1], c[2]], .3); ellipse(i, (x - 1, y - 1, x + 1, y + 1), G['gold'][1])
    elif kind == 'holes': [p.disc(x, 0, 1.2, M['obsidian']) for x in range(int(u) + 6, int(L) - 4, 5)]
    elif kind == 'cloth': p.poly([(u, 2), (u - 7, 5), (u - 11, 11), (u - 4, 11), (u + 2, 8)], M['blood'] if g == 'red' else M['azure'])


def sword(blade, bp, gk, gp, grip, g, orn=None, w=3, n=48, u=12, gw=6):
    p = Pen(n); L = p.len
    if orn in ('cloth', 'ribbon'): ornament(p, orn, u, L, w, g)
    p.poly([(0, -1.8), (u, -1.8), (u, 1.8), (0, 1.8)], M[grip]); p.poly(BLADE[blade](u + 3, L, w), M[bp]); guard(p, u + 1, gk, gp, gw); p.gem(u + 1, 0, G[g], 2); p.disc(0, 0, 2, M[gp])
    if orn not in (None, 'cloth', 'ribbon'): ornament(p, orn, u, L, w, g)
    return p.done()
def great(blade, bp, gk, gp, grip, g, orn=None, w=7, n=64): return sword(blade, bp, gk, gp, grip, g, orn, w, n, 17, 9 if gk != 'disc' else 7)
def spear(blade, bp, gk, gp, grip, g, orn=None, w=4, n=74, head=22):
    p = Pen(n); L = p.len; u = L - head
    if orn in ('cloth', 'ribbon'): ornament(p, orn, u, L, w, g)
    p.poly([(0, -1.7), (u + 2, -1.7), (u + 2, 1.7), (0, 1.7)], M[grip]); [p.poly([(x, -2.4), (x + 2.5, -2.4), (x + 2.5, 2.4), (x, 2.4)], M[gp]) for x in (3, u * .5)]; p.poly(BLADE[blade](u + 2, L, w), M[bp]); guard(p, u, gk, gp, 6); p.gem(u, 0, G[g], 2)
    if orn not in (None, 'cloth', 'ribbon'): ornament(p, orn, u, L, w, g)
    return p.done()


def bowed(r, g, tip, grip, string, orn=None, w=30, h=58):
    def tips(t):
        for s in (0, 1):
            f = lambda y: y if s == 0 else h - 1 - y
            if tip == 'hook': poly(t, [(2, f(6)), (3, f(0)), (11, f(2)), (8, f(7))], W)
            elif tip == 'curl': arc(t, (1, min(f(0), f(10)), 11, max(f(0), f(10))), 0, 360, W, 3)
            elif tip == 'wing': poly(t, [(3, f(5)), (13, f(0)), (20, f(8)), (12, f(11))], W); poly(t, [(9, f(11)), (20, f(13)), (15, f(18))], W)
            elif tip == 'block': rect(t, (1, min(f(1), f(8)), 9, max(f(1), f(8))), W)
            elif tip == 'horn': poly(t, [(3, f(7)), (0, f(0)), (9, f(6))], W); poly(t, [(9, f(9)), (15, f(2)), (15, f(11))], W)
            elif tip == 'leaf': poly(t, [(3, f(4)), (10, f(0)), (15, f(5)), (8, f(8))], W)
    def ex(i):
        y, c = h // 2, G[g]
        if orn == 'gear': arc(i, (15, y - 14, 25, y - 4), 0, 360, M['brass'][3], 2); arc(i, (15, y + 3, 25, y + 13), 0, 360, M['brass'][3], 2)
        elif orn == 'feather': [poly(i, [(20, y + s * 5), (28, y + s * 9), (21, y + s * 14)], M['ivory'][3]) for s in (-1, 1)]
        elif orn == 'flower': [petals(i, (18, y + s * 13), 5, 5, .5, [c[1], c[2]], .2) for s in (-1, 1)]
        elif orn == 'wrap': [line(i, [(13, k), (21, k + 2)], c[1], 2) for k in (y - 15, y - 11, y + 9, y + 13)]
        elif orn == 'star': [star(i, 20, y + s * 14, 4, 5, 1.6, c[2]) for s in (-1, 1)]
        elif orn == 'chain': [arc(i, (14, k, 20, k + 5), 0, 360, M['silver'][3], 1) for k in (y - 18, y - 13, y + 8, y + 13)]
        elif orn == 'spots': [put(i, x, k, c[2]) for x, k in ((17, y - 14), (19, y - 10), (19, y + 10), (17, y + 14))]
        elif orn == 'sight': arc(i, (20, y - 4, 28, y + 4), 0, 360, M['gold'][3], 1); put(i, 24, y, c[1])
        elif orn == 'leafy': [poly(i, [(x, k), (x + 6, k - 4), (x + 8, k + 1)], M['grass'][3]) for x, k in ((13, 12), (19, 22), (19, 38), (13, 48))]
        elif orn == 'moon': arc(i, (17, y - 6, 28, y + 5), 60, 300, c[2], 2)
    return bow(M[r], G[g], tips, M[grip][2], string, ex, w, h)


def book(r, g, sym):
    def f(i):
        c, x, y = G[g], 17, 18
        if sym == 'eye': poly(i, [(8, y), (17, 11), (26, y), (17, 25)], M['ivory'][4]); ellipse(i, (13, 14, 21, 22), c[1]); ellipse(i, (15, 16, 19, 20), OUT)
        elif sym == 'orb': ellipse(i, (9, 10, 25, 26), c[0]); ellipse(i, (10, 11, 24, 25), c[1]); ellipse(i, (13, 13, 17, 17), c[2])
        elif sym == 'dragon': line(i, [(9, 25), (15, 21), (12, 15), (19, 11), (24, 13)], c[1], 3); poly(i, [(15, 17), (24, 18), (21, 24)], c[2]); put(i, 22, 12, OUT)
        elif sym == 'rune': star(i, x, y, 6, 9, 4, c[1]); star(i, x, y, 6, 5, 2, c[2])
        elif sym == 'note': line(i, [(13, 25), (13, 12), (22, 10), (22, 22)], c[1], 2); ellipse(i, (9, 23, 14, 27), c[1]); ellipse(i, (18, 20, 23, 24), c[1])
        elif sym == 'map': line(i, [(9, 13), (14, 17), (12, 23), (20, 25), (25, 19)], c[1], 2); line(i, [(21, 10), (25, 14)], c[2], 2); line(i, [(25, 10), (21, 14)], c[2], 2)
        elif sym == 'mask': ellipse(i, (9, 11, 17, 21), M['ivory'][4]); ellipse(i, (17, 15, 25, 25), c[1]); arc(i, (10, 13, 16, 19), 20, 160, OUT, 1); arc(i, (18, 20, 24, 26), 200, 340, OUT, 1)
        elif sym == 'crown': poly(i, [(9, 24), (8, 13), (13, 18), (17, 10), (21, 17), (25, 12), (25, 23)], c[1]); line(i, [(9, 24), (25, 23)], c[2], 2)
        elif sym == 'cup': poly(i, [(10, 11), (24, 11), (20, 19), (18, 24), (22, 27), (12, 27), (16, 24), (14, 19)], c[1]); line(i, [(11, 12), (23, 12)], c[2])
        elif sym == 'wind': arc(i, (9, 10, 20, 20), 90, 380, c[1], 2); arc(i, (14, 16, 26, 27), 180, 450, c[2], 2)
        elif sym == 'story': [line(i, [(11, k), (24, k - 1)], c[1]) for k in (12, 15, 18, 21)]; star(i, 20, 26, 4, 4, 1.4, c[2])
    return tome(M[r], G[g], f)
def ring(r, g, orn):
    i = canvas(38, 38); arc(i, (4, 4, 33, 33), 0, 360, M[r][1], 6); arc(i, (5, 5, 32, 32), 0, 360, M[r][3], 3); c = G[g]
    if orn == 'spark': [star(i, 18.5 + 14 * math.cos(a), 18.5 + 14 * math.sin(a), 4, 5, 1.6, c[1]) for a in (-1.57, .5, 2.6)]; ellipse(i, (15, 15, 22, 22), c[2])
    elif orn == 'jade': [ellipse(i, (18 + 14 * math.cos(a) - 2, 18 + 14 * math.sin(a) - 2, 18 + 14 * math.cos(a) + 3, 18 + 14 * math.sin(a) + 3), c[1]) for a in (.8, 2.4, 3.9, 5.5)]; petals(i, (18, 18), 4, 8, .4, [c[1], c[2]])
    else: poly(i, [(18, 9), (27, 18), (18, 27), (9, 18)], c[1]); poly(i, [(18, 12), (22, 18), (18, 24), (14, 18)], c[2])
    return outline(i, OUT)
def orb(g, base, orn):
    i = canvas(32, 38); c = G[g]; poly(i, [(9, 28), (22, 28), (25, 36), (6, 36)], M[base][2]); line(i, [(7, 35), (24, 35)], M[base][3]); ellipse(i, (3, 3, 28, 28), c[0]); ellipse(i, (5, 4, 27, 26), c[1]); ellipse(i, (8, 7, 14, 13), c[2])
    if orn == 'eye': ellipse(i, (13, 11, 21, 21), W); ellipse(i, (15, 13, 19, 19), OUT)
    elif orn == 'sun': star(i, 17, 16, 8, 8, 4, c[2])
    elif orn == 'claw': [line(i, l, M[base][3], 2) for l in ([(6, 30), (3, 18), (7, 8)], [(25, 30), (28, 18), (24, 8)])]
    elif orn == 'crack': line(i, [(20, 6), (16, 13), (21, 17), (17, 25)], c[0], 2)
    elif orn == 'amber': poly(i, [(14, 12), (20, 15), (18, 21), (12, 19)], M['wood'][1]); line(i, [(11, 11), (21, 22)], M['wood'][1])
    return outline(i, OUT)
def jades():
    i = canvas(38, 34)
    for x, y, r in ((13, 14, 'wind'), (24, 20, 'teal')): ellipse(i, (x - 11, y - 11, x + 11, y + 11), M[r][1]); ellipse(i, (x - 10, y - 10, x + 9, y + 9), M[r][3]); ellipse(i, (x - 4, y - 4, x + 4, y + 4), (0, 0, 0, 0)); arc(i, (x - 9, y - 9, x + 8, y + 8), 190, 280, M[r][4], 2)
    line(i, [(12, 25), (9, 33)], G['red'][1], 2); return outline(i, OUT)
def branch():
    p = Pen(44); L = p.len; p.line([(2, 0), (18, 2), (32, -2), (L - 4, 1)], M['wood'][2], 4); p.line([(2, -1), (18, 1), (32, -3)], M['wood'][3]); [p.line([(u, 0), (u + 6, v)], M['wood'][2], 2) for u, v in ((14, -8), (24, 9), (33, -8))]; [p.disc(u, v, 3.4, M['ice']) for u, v in ((21, -10), (31, 11), (41, -9))]; p.gem(L - 3, 1, G['ice'], 3); [p.gem(u, v, G['ice'], 1) for u, v in ((12, 3), (27, -4))]; return p.done()
def fruit():
    i = lit(32, 36, lambda t: (ellipse(t, (3, 8, 28, 33), W), ellipse(t, (3, 8, 16, 24), W)), M['coral']); poly(i, [(15, 9), (17, 1), (19, 9)], M['wood'][2]); poly(i, [(18, 6), (28, 2), (26, 10)], M['grass'][3]); star(i, 11, 17, 4, 4, 1.4, W); line(i, [(18, 12), (21, 22), (17, 31)], M['coral'][1]); return outline(i, OUT)
def lantern():
    i = canvas(30, 40); arc(i, (10, 0, 19, 9), 180, 360, M['gold'][3], 2); i.alpha_composite(lit(30, 40, lambda t: (poly(t, [(5, 13), (24, 13), (19, 6), (10, 6)], W), rect(t, (6, 31, 23, 35), W)), M['violet'])); rect(i, (7, 13, 22, 31), G['violet'][0]); star(i, 14, 22, 4, 9, 3, G['gold'][2]); star(i, 14, 22, 4, 5, 2, W); [line(i, [(x, 13), (x, 31)], M['violet'][3]) for x in (6, 23)]; line(i, [(14, 36), (12, 39)], G['violet'][1], 2); return outline(i, OUT)
def bottle():
    i = lit(28, 40, lambda t: (ellipse(t, (3, 14, 24, 37), W), rect(t, (10, 4, 17, 16), W)), M['teal']); rect(i, (9, 2, 18, 5), M['wood'][3]); line(i, [(5, 19), (23, 19)], G['red'][1], 2); line(i, [(12, 23), (12, 30)], M['gold'][4], 2); line(i, [(12, 23), (17, 22)], M['gold'][4], 2); ellipse(i, (9, 29, 13, 32), M['gold'][4]); line(i, [(22, 20), (26, 27)], G['red'][1], 2); return outline(i, OUT)
def toy():  # cardboard, tape and a big painted star
    p = Pen(62); L = p.len; p.poly([(0, -2.5), (17, -2.5), (17, 2.5), (0, 2.5)], M['wood']); p.poly(BLADE['broad'](20, L, 8), M['sand']); p.line([(24, -3), (L - 12, -4)], M['ivory'][3], 3); [p.line([(u, -8), (u + 3, 8)], M['azure'][3], 2) for u in (30, 56)]; x, y = p.at(44, 1); star(p.img, x, y, 5, 8, 3.5, G['red'][1]); star(p.img, x, y, 5, 5, 2, G['gold'][1]); p.poly([(17, -11), (21, -11), (21, 11), (17, 11)], M['rose']); [p.disc(19, v, 2.5, M['gold']) for v in (-10, 10)]; return p.done()
def tuna_sword():
    p = Pen(64); L = p.len; p.poly([(0, -2), (12, -2), (12, 2), (0, 2)], M['wood']); p.poly([(12, 0), (18, -9), (22, -3), (22, 3), (18, 9)], M['steel']); p.poly([(20, -3), (36, -9), (56, -9), (L - 4, -3), (L, 1), (L - 6, 5), (54, 9), (36, 8), (20, 3)], M['azure']); p.poly([(26, 2), (54, 4), (L - 6, 3), (54, 8.5), (36, 7.5)], M['ivory']); p.poly([(40, -8), (46, -15), (50, -8)], M['steel']); p.disc(L - 10, -2, 1.6, M['ivory']); p.gem(L - 10, -2, G['ink'], 1); p.line([(L - 18, -7), (L - 20, 0), (L - 17, 6)], M['azure'][1]); p.line([(4, -3), (4, 3)], G['red'][1], 2); return p.done()
def saw():
    p = Pen(64); L = p.len; p.poly([(0, -3), (16, -3), (16, 3), (0, 3)], M['wood']); p.poly([(14, -8), (28, -8), (28, 8), (14, 8)], M['rust']); p.poly([(28, -5), (L - 5, -5), (L, 0), (L - 5, 5), (28, 5)], M['steel']); [p.poly([(u, s * 5), (u + 4, s * 5), (u + 3, s * 8.5)], M['silver']) for u in range(29, int(L) - 6, 6) for s in (-1, 1)]; p.line([(30, 0), (L - 6, 0)], M['steel'][1], 2); p.disc(21, 0, 4, M['brass']); p.gem(21, 0, G['teal'], 1); return p.done()
def drill():
    p = Pen(74); L = p.len; p.poly([(0, -1.8), (L - 28, -1.8), (L - 28, 1.8), (0, 1.8)], M['wood']); p.poly([(L - 30, -6), (L - 20, -6), (L - 20, 6), (L - 30, 6)], M['rust']); p.poly([(L - 20, -5.5), (L, 0), (L - 20, 5.5)], M['silver']); [p.line([(L - 18 + k * 5, -5 + k * 1.3), (L - 15 + k * 5, 5 - k * 1.4)], M['steel'][1], 2) for k in range(3)]; p.gem(L - 25, 0, G['teal'], 2); p.line([(L - 30, 5), (L - 38, 9), (L - 46, 3)], M['iron'][3], 2); return p.done()
def bellblade():
    p = Pen(64); L = p.len; p.poly([(0, -2.5), (18, -2.5), (18, 2.5), (0, 2.5)], M['wood']); p.poly([(20, -4), (L - 24, -5), (L - 24, 5), (20, 4)], M['teal']); p.poly([(L - 26, -5), (L - 20, -9), (L - 4, -12), (L, -13), (L, 13), (L - 4, 12), (L - 20, 9), (L - 26, 5)], M['brass']); p.line([(L - 4, -11), (L - 4, 11)], M['brass'][4], 2); p.disc(L - 1, 0, 3, M['iron']); p.gem(19, 0, G['teal'], 2); p.line([(18, 3), (12, 9)], G['red'][1], 2); return p.done()
def slingshot():
    i = canvas(34, 42); [line(i, l, M['wood'][2], 5) for l in ([(16, 40), (16, 24)], [(16, 25), (6, 13), (7, 5)], [(16, 25), (27, 13), (26, 5)])]; [line(i, l, M['wood'][3], 2) for l in ([(15, 39), (15, 24)], [(14, 23), (5, 13), (6, 6)], [(18, 23), (26, 13), (25, 6)])]; line(i, [(6, 8), (16, 15), (26, 8)], G['red'][1], 2); rect(i, (13, 13, 19, 17), M['wood'][1]); rect(i, (13, 29, 19, 33), G['red'][1]); return outline(i, OUT)
def parasol_edge():
    p = Pen(50); L = p.len; p.line([(0, 0), (-1, 5), (3, 7)], M['wood'][3], 2); p.poly([(0, -1.5), (14, -1.5), (14, 1.5), (0, 1.5)], M['obsidian']); p.poly([(14, -7), (L - 12, -2.5), (L - 12, 2.5), (14, 7), (17, 0)], M['violet']); [p.line([(15, v), (L - 13, v * .3)], M['violet'][4]) for v in (-4, 0, 4)]; p.poly([(L - 13, -2), (L, 0), (L - 13, 2)], M['silver']); p.gem(15, 0, G['violet'], 2); p.line([(14, 4), (9, 9)], G['rose'][1], 2); return p.done()
def flute(m='wood', g='gold', deco='tassel'):
    p = Pen(48); L = p.len; p.poly([(4, -3), (L - 2, -3), (L, 0), (L - 2, 3), (4, 3)], M[m]); [p.disc(u, 0, 1.3, M['obsidian']) for u in range(18, int(L) - 6, 6)]; [p.poly([(u, -4), (u + 3, -4), (u + 3, 4), (u, 4)], M['gold']) for u in (4, 12, L - 5)]; ornament(p, deco, 12, L, 3, g); p.line([(8, -3), (L - 6, -3)], M[m][4]); return p.done()
def stick():
    p = Pen(64); L = p.len; p.poly([(0, -2.5), (22, -2.5), (22, 2.5), (0, 2.5)], M['wood']); p.poly(BLADE['club'](20, L, 7), M['wood']); p.disc(L - 24, -3, 2.6, M['ivory']); p.disc(L - 24, 4, 2.6, M['ivory']); [p.gem(L - 24, v, G['red'], 1) for v in (-3, 4)]; p.line([(L - 15, -5), (L - 13, 0), (L - 15, 5)], OUT, 2); [p.poly([(u, -7), (u - 3, -13), (u + 5, -8)], M['grass']) for u in (L - 10, L - 32)]; [p.line([(u, -2), (u + 2, 2)], G['sun'][1], 2) for u in (6, 11, 16)]; return p.done()


S, GR, L_, B_, T_ = sword, great, spear, bowed, book
ART = dict(
    # 3 stars: plain metal, one idea each
    TidewaterEdge=lambda: S('straight', 'azure', 'cross', 'silver', 'wood', 'water', 'line'), BlackironCutlass=lambda: S('cutlass', 'iron', 'half', 'iron', 'rust', 'red'), FilletingKnife=lambda: S('needle', 'silver', 'disc', 'rust', 'wood', 'teal', 'edge', 4, 42),
    EarlyRiser=lambda: S('taper', 'silver', 'wing', 'gold', 'blood', 'sun', 'line'), CloudrunnerSaber=lambda: S('saber', 'silver', 'cross', 'azure', 'azure', 'white', 'tassel'), WayfarersSidearm=lambda: S('leaf', 'steel', 'hook', 'brass', 'wood', 'wind', 'ribbon'),
    SootredCleaver=lambda: GR('cleaver', 'blood', 'cross', 'iron', 'char', 'red', 'notch', 6), FinalArgument=lambda: GR('club', 'wood', 'disc', 'iron', 'wood', 'gold', 'rings'), IronUmbrage=lambda: GR('jag', 'iron', 'hook', 'steel', 'char', 'violet'),
    CloudrunnerGreatsword=lambda: GR('broad', 'silver', 'wing', 'azure', 'azure', 'white', 'line', 6), Palegrip=lambda: GR('straight', 'ivory', 'cross', 'silver', 'bone', 'white', 'edge', 6),
    SlimebanePike=lambda: L_('taper', 'steel', 'disc', 'iron', 'wood', 'ink', 'tassel'), MilitiaHalberd=lambda: L_('cleaver', 'steel', 'cross', 'brass', 'wood', 'red', None, 6), PaleTasselSpear=lambda: L_('leaf', 'silver', 'disc', 'ivory', 'wood', 'white', 'ribbon'),
    CouriersBow=lambda: B_('wood', 'sun', 'block', 'brass', M['ivory'][3], 'wrap'), RookfeatherBow=lambda: B_('obsidian', 'red', 'wing', 'iron', M['silver'][3], 'feather'), GamekeepersRecurve=lambda: B_('wood', 'wind', 'hook', 'moss', M['ivory'][3]), MarksmansPromise=lambda: B_('steel', 'red', 'block', 'wood', W, 'sight'), ForkedSlingshot=slingshot,
    VerdigrisOrb=lambda: orb('teal', 'brass', 'claw'), PrimerOfSmallSpells=lambda: T_('azure', 'sun', 'rune'), TaleFromElsewhere=lambda: T_('violet', 'teal', 'story'), DragonslayersSerial=lambda: T_('blood', 'gold', 'dragon'), PairedJades=jades,
    # families share a palette and a guard
    CragbornLongsword=lambda: S('straight', 'obsidian', 'gear', 'coral', 'char', 'red', 'notch', 3.5), CragbornSlasher=lambda: GR('jag', 'obsidian', 'gear', 'coral', 'char', 'red', 'notch', 7.5), CragbornPole=lambda: L_('jag', 'obsidian', 'gear', 'coral', 'char', 'red', 'gems', 5), CragbornWarbow=lambda: B_('obsidian', 'red', 'horn', 'coral', M['coral'][3], 'spots'), CragbornAgate=lambda: orb('red', 'obsidian', 'crack'),
    ZephyrGuardSword=lambda: S('taper', 'silver', 'wing', 'teal', 'teal', 'wind', 'line', 3.2, 48, 12, 8), ZephyrGuardGreatsword=lambda: GR('broad', 'silver', 'wing', 'teal', 'teal', 'wind', 'line', 6.5), ZephyrGuardLance=lambda: L_('leaf', 'silver', 'wing', 'teal', 'teal', 'wind', 'line', 5), ZephyrGuardWarbow=lambda: B_('teal', 'wind', 'wing', 'silver', M['silver'][4], 'feather'), ZephyrGuardCodex=lambda: T_('teal', 'wind', 'wind'),
    CrownguardSword=lambda: S('straight', 'gold', 'cross', 'lapis', 'lapis', 'sun', 'gems', 3.2, 48, 12, 8), CrownguardGreatsword=lambda: GR('fork', 'gold', 'cross', 'lapis', 'lapis', 'sun', 'gems'), CrownguardSpear=lambda: L_('fork', 'gold', 'cross', 'lapis', 'lapis', 'sun', 'cloth', 5), CrownguardBow=lambda: B_('gold', 'sun', 'curl', 'lapis', M['lapis'][3], 'star'), CrownguardGrimoire=lambda: T_('lapis', 'sun', 'crown'),
    PlaywrightsSword=lambda: S('saber', 'bone', 'petal', 'violet', 'blood', 'violet', 'ribbon'), PlaywrightsGreatsword=lambda: GR('cleaver', 'bone', 'petal', 'violet', 'blood', 'violet', 'stars', 6), PlaywrightsBow=lambda: B_('bone', 'violet', 'curl', 'blood', M['violet'][3], 'wrap'), PlaywrightsFragments=lambda: T_('bone', 'violet', 'mask'),
    # swords
    Seedcutter=lambda: S('saber', 'steel', 'disc', 'moss', 'wood', 'grass', 'leafy', 2.6, 50), VermilionSpindle=lambda: S('needle', 'coral', 'petal', 'stone', 'char', 'red', 'rings', 5), GnawingDesire=lambda: S('jag', 'plum', 'hook', 'iron', 'violet', 'rose', 'line'), DrownedFinale=lambda: S('leaf', 'water', 'wing', 'gold', 'lapis', 'water', 'line', 3), AshRiverSabre=lambda: S('cutlass', 'steel', 'half', 'silver', 'char', 'ice', 'edge'),
    WarFlute=lambda: flute('coral', 'sun', 'leafy'), IronWasp=lambda: S('needle', 'iron', 'wing', 'stone', 'char', 'gold', 'notch', 5), Cagebreaker=lambda: S('saber', 'silver', 'gear', 'iron', 'violet', 'rose', 'edge', 2.6, 52), Lionthroat=lambda: S('broad', 'silver', 'petal', 'sun', 'blood', 'sun', 'line', 4), DraftRancor=lambda: S('straight', 'rust', 'cross', 'brass', 'iron', 'sun', 'gems', 3.4),
    SaplingBlade=lambda: S('leaf', 'moss', 'hook', 'wood', 'wood', 'grass', 'leafy', 3), FallenStarShortblade=lambda: S('taper', 'lapis', 'cross', 'silver', 'steel', 'white', 'stars', 3.6, 42), OrderOfTwoFaces=lambda: S('fork', 'ivory', 'disc', 'obsidian', 'obsidian', 'white', 'line', 3.6), BackstreetFlash=lambda: S('cutlass', 'teal', 'cross', 'brass', 'char', 'sun', 'edge', 2.6, 44), NightblackSword=lambda: S('taper', 'obsidian', 'wing', 'blood', 'char', 'red', 'line', 3.4),
    DockhandsGaff=lambda: S('fork', 'brass', 'gear', 'rust', 'wood', 'teal', 'ribbon', 3), HollowFlute=lambda: flute(), RainshadeEdge=parasol_edge, Wolfsbite=lambda: S('jag', 'silver', 'hook', 'steel', 'azure', 'ice', None, 3.2), MoonlitScimitar=lambda: S('saber', 'violet', 'disc', 'gold', 'lapis', 'violet', 'tassel', 3.2),
    # greatswords
    RedwaveCleaver=lambda: GR('cutlass', 'blood', 'petal', 'gold', 'char', 'red', 'cloth', 5.5), Landsplitter=lambda: GR('club', 'stone', 'gear', 'coral', 'wood', 'sun', 'notch', 8), WoodlandRegalia=lambda: GR('leaf', 'grass', 'petal', 'wood', 'wood', 'grass', 'leafy', 6), OrchardHook=lambda: GR('cutlass', 'coral', 'hook', 'grass', 'wood', 'grass', 'spots', 5.5), OreboundLongsteel=lambda: GR('saber', 'steel', 'disc', 'iron', 'violet', 'violet', 'edge', 4), StonepactGreatsword=lambda: GR('wedge', 'stone', 'cross', 'char', 'char', 'gold', 'rings', 6),
    CatchOfTheDay=tuna_sword, ArmoredBloom=lambda: GR('broad', 'steel', 'petal', 'rose', 'iron', 'rose', 'flower', 6.5), AquamarineFalx=lambda: GR('cutlass', 'teal', 'disc', 'gold', 'sand', 'teal', 'gems', 5.5), TimbermansSaw=saw, DraftArchaic=lambda: GR('bar', 'rust', 'cross', 'brass', 'iron', 'sun', 'gems', 6), Rainhewer=lambda: GR('fork', 'azure', 'wing', 'steel', 'lapis', 'water', 'line', 7), SerpentsBackbone=lambda: GR('jag', 'bone', 'hook', 'coral', 'char', 'red', 'holes', 7),
    BuriedStarsilver=lambda: GR('broad', 'ice', 'wing', 'silver', 'silver', 'ice', 'stars', 6.5), SpeakingStick=stick, StillwaterBell=bellblade, Undertide=lambda: GR('saber', 'lapis', 'wing', 'silver', 'azure', 'water', 'edge', 4.5), GrandSupremeToySword=toy, SightlessWhite=lambda: GR('straight', 'ivory', 'half', 'iron', 'iron', 'white', None, 6),
    # spears
    Fjordsong=lambda: L_('leaf', 'azure', 'hook', 'silver', 'wood', 'ice', 'cloth', 5), CrescentHalfpike=lambda: L_('cutlass', 'silver', 'disc', 'brass', 'blood', 'white', None, 4.5), ArenaRule=lambda: L_('wedge', 'blood', 'cross', 'gold', 'char', 'red', 'notch', 5), SandsageDialogues=lambda: L_('fork', 'gold', 'disc', 'teal', 'sand', 'teal', 'ribbon', 4.5), FairShare=lambda: L_('taper', 'silver', 'petal', 'gold', 'azure', 'water', 'gems', 5), Wyrmbane=lambda: L_('jag', 'coral', 'wing', 'gold', 'blood', 'sun', None, 5),
    DrakespineLance=lambda: L_('needle', 'bone', 'hook', 'ice', 'bone', 'ice', 'holes', 8, 76, 30), IrisStrider=lambda: L_('leaf', 'rose', 'wing', 'grass', 'violet', 'sun', 'leafy', 5), CrossedKitespear=lambda: L_('straight', 'steel', 'cross', 'violet', 'violet', 'violet', 'cloth', 3.4), StonepactSpear=lambda: L_('wedge', 'stone', 'cross', 'char', 'char', 'gold', 'rings', 4.5), WindborneLetter=lambda: L_('taper', 'ivory', 'wing', 'wind', 'wood', 'red', 'ribbon', 4), Moonfang=lambda: L_('cutlass', 'violet', 'petal', 'grass', 'moss', 'grass', 'leafy', 4.5),
    CliffholdBolt=lambda: L_('bar', 'iron', 'gear', 'rust', 'wood', 'sun', 'rings', 3.4), MinersDrill=drill, DraftStarglitter=lambda: L_('taper', 'rust', 'cross', 'brass', 'iron', 'sun', 'stars', 5), FishersDue=lambda: L_('fork', 'azure', 'hook', 'wood', 'wood', 'water', 'ribbon', 5), WavebreakPike=lambda: L_('leaf', 'water', 'petal', 'gold', 'blood', 'water', 'cloth', 5),
    # bows
    BackAlleyHunter=lambda: B_('char', 'violet', 'hook', 'iron', M['violet'][3], 'wrap'), Chainsnapper=lambda: B_('coral', 'sun', 'block', 'teal', M['ivory'][3], 'chain'), Cloudwrought=lambda: B_('azure', 'white', 'curl', 'silver', W, 'moon'), PulleyBow=lambda: B_('iron', 'sun', 'block', 'brass', M['silver'][4], 'gear'), LinesEnd=lambda: B_('water', 'teal', 'horn', 'wood', M['ivory'][4], 'spots'), FadingAfterglow=lambda: B_('sun', 'violet', 'curl', 'violet', M['sun'][4], 'moon'),
    WardingBow=lambda: B_('blood', 'gold', 'leaf', 'ivory', M['ivory'][3], 'wrap'), Ibisbeak=lambda: B_('sand', 'teal', 'wing', 'gold', M['teal'][3], 'feather'), SquireOfTheWood=lambda: B_('moss', 'grass', 'leaf', 'wood', M['grass'][4], 'leafy'), MidnightWaltz=lambda: B_('lapis', 'violet', 'curl', 'silver', M['silver'][4], 'star'), MoonwaveBow=lambda: B_('lapis', 'gold', 'horn', 'coral', M['gold'][4], 'moon'), RelentlessPursuer=lambda: B_('steel', 'ice', 'block', 'iron', G['ice'][1], 'sight'),
    DraftCrescent=lambda: B_('rust', 'sun', 'horn', 'brass', M['brass'][4], 'star'), SurveyorsGauge=lambda: B_('brass', 'teal', 'block', 'wood', M['silver'][4], 'gear'), Rustbucket=lambda: B_('rust', 'red', 'hook', 'iron', M['iron'][4], 'chain'), HeirOfTheNoonSun=lambda: B_('sun', 'sun', 'wing', 'gold', M['gold'][4], 'star'), HushedSong=lambda: B_('water', 'white', 'curl', 'silver', M['water'][4], 'feather'), Unstrung=lambda: B_('teal', 'gold', 'curl', 'gold', with_dim(M['gold'][4]), 'flower'),
    GreenwoodHunt=lambda: B_('grass', 'wind', 'horn', 'wood', M['wind'][3], 'leafy'), OdeToWindflowers=lambda: B_('ivory', 'rose', 'leaf', 'wind', M['wind'][3], 'flower'),
    # tomes, rings and stranger things
    SongOfTheOpenBlue=lambda: T_('water', 'white', 'note'), BangsAndButtons=lambda: T_('sun', 'red', 'rune'), MarbleEye=lambda: orb('white', 'violet', 'eye'), PureCurrent=lambda: orb('water', 'silver', 'claw'), RimefruitBranch=branch, RipeningFruit=fruit, WhiteThunderRing=lambda: ring('silver', 'violet', 'spark'), MapmakersSea=lambda: T_('sand', 'red', 'map'),
    SwornGaze=lambda: T_('lapis', 'teal', 'eye'), DraftAmber=lambda: orb('sun', 'rust', 'amber'), JadeCourtRing=lambda: ring('gold', 'wind', 'jade'), OfferedJade=lambda: ring('teal', 'wind', 'gem'), Sunpearl=lambda: orb('sun', 'gold', 'sun'), TroubadoursDebut=lambda: T_('plum', 'gold', 'mask'), EveningStarLantern=lantern, DrinkingSong=bottle,
)
def with_dim(c): return c[:3] + (90,)


def gem():
    i = canvas(24, 26); top, mid, low = [(6, 2), (17, 2)], [(1, 9), (22, 9)], (12, 25)
    poly(i, [top[0], top[1], mid[1], low, mid[0]], hexc('2a8c94')); poly(i, [top[0], top[1], (15, 9), (8, 9)], hexc('d8fff4')); poly(i, [top[0], (8, 9), mid[0]], hexc('8ef0dc')); poly(i, [top[1], mid[1], (15, 9)], hexc('58c8c4')); poly(i, [mid[0], (8, 9), low], hexc('f4a8d8')); poly(i, [(8, 9), (15, 9), low], hexc('b890f0')); poly(i, [(15, 9), mid[1], low], hexc('5a68c8'))
    [put(i, x, y, W) for x, y in ((9, 4), (10, 4), (9, 5), (6, 11), (11, 12))]; return outline(i, OUT)
def gift_leaf(): i = canvas(24, 24); poly(i, [(20, 2), (21, 11), (13, 20), (4, 19), (4, 11), (11, 4)], M['grass'][3]); poly(i, [(20, 2), (11, 4), (4, 11), (4, 19)], M['grass'][4]); line(i, [(19, 4), (2, 22)], M['grass'][1], 2); return outline(i, OUT)
def big_tuna():
    i = lit(96, 48, lambda t: (poly(t, [(14, 24), (34, 9), (62, 7), (86, 17), (94, 25), (84, 33), (60, 41), (34, 38)], W), poly(t, [(18, 24), (1, 6), (9, 24), (1, 43)], W), poly(t, [(46, 9), (54, 0), (62, 8)], W), poly(t, [(48, 39), (52, 47), (62, 40)], W)), M['azure'])
    poly(i, [(22, 27), (60, 30), (91, 27), (83, 33), (60, 40), (34, 37)], M['ivory'][3]); ellipse(i, (78, 17, 84, 23), W); ellipse(i, (80, 18, 83, 22), OUT); line(i, [(72, 13), (68, 24), (72, 34)], M['azure'][1], 2); line(i, [(88, 28), (93, 27)], OUT); [poly(i, [(x, 11), (x + 4, 7), (x + 5, 12)], M['sun'][3]) for x in (30, 38)]; return outline(i, OUT)
def whirl():
    i = canvas(56, 56)
    for k in range(3):
        for j in range(44): a = math.tau * k / 3 + j * .1; r = 4 + j * .5; s = 4 - j * .06; x, y = 28 + r * math.cos(a), 28 + r * math.sin(a); ellipse(i, (x - s, y - s, x + s, y + s), M['grass'][4 - min(3, j // 12)][:3] + (225 - j * 4,))
    return outline(i, OUT)


def main():
    D = 'Content/Items/Weapons/Elemental/'; out = {k: f() for k, f in ART.items()}
    for k, v in out.items(): v.save(D + k + '.png')
    ex = dict(GiftLeaf=gift_leaf(), BigTuna=big_tuna(), HuntWhirl=whirl()); [v.save(f'Content/Projectiles/Elements/{k}.png') for k, v in ex.items()]
    g = gem(); g.save('Content/Items/Materials/PrimalGem.png'); print(len(out))
    P = Image.new('RGBA', (1000, 820), (52, 48, 66, 255)); x = y = 4; row = 0
    for im in list(out.values()) + list(ex.values()) + [g]:
        if x + im.width > 996: x = 4; y += row + 3; row = 0
        P.alpha_composite(im, (x, y)); x += im.width + 3; row = max(row, im.height)
    P = P.crop((0, 0, 1000, y + row + 4)); P.resize((P.width * 2, P.height * 2), Image.NEAREST).save('/tmp/stars.png'); print(P.size)


if __name__ == '__main__': main()
