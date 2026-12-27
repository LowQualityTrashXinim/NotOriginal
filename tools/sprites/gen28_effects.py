"""White textures for the effects system (v0.32), tinted in game: a glow, two rings, a rune circle, a streak, a star flash and a sheet of motifs.
Run from the mod root. These are effects, not item sprites."""
import math, os
import numpy as np
from PIL import Image, ImageDraw
D = 'Common/Effects/'


def save(a, name):  # a: 0..1 alpha
    a = np.clip(a, 0, 1); i = np.full(a.shape + (4,), 255, np.uint8); i[..., 3] = (a * 255).astype(np.uint8); Image.fromarray(i).save(D + name + '.png')
def polar(n):
    y, x = np.mgrid[0:n, 0:n] + .5 - n / 2; return np.hypot(x, y) / (n / 2), np.arctan2(y, x)


def shapes():
    r, a = polar(96); save(np.clip(1 - r, 0, 1) ** 2.2, 'Glow')
    r, a = polar(256); save(np.exp(-((r - .93) / .022) ** 2) + .35 * np.exp(-((r - .88) / .05) ** 2) + .16 * np.clip((r - .35) / .58, 0, 1) ** 3 * (r < .94), 'Ring')
    save(np.exp(-((r - .9) / .05) ** 2) * (.55 + .45 * np.cos(a * 3 + 5 * r)) + .1 * (r < .9) * r ** 2, 'Wave')
    w, h = 128, 32; y, x = np.mgrid[0:h, 0:w]; u = (x + .5) / w; v = (y + .5 - h / 2) / (h / 2); save(np.exp(-(v / (.12 + .3 * u)) ** 2) * np.clip(u * 1.15, 0, 1) ** 1.3 * np.clip((1 - u) * 9, 0, 1), 'Streak')
    w, h = 16, 32; y, x = np.mgrid[0:h, 0:w]; v = (y + .5 - h / 2) / (h / 2); save(np.exp(-(v / .42) ** 2) * (np.abs(v) < .98), 'Line')
    r, a = polar(96); s = np.zeros_like(r)
    for k, l in ((0, 1.), (math.pi / 2, .8), (math.pi / 4, .45), (-math.pi / 4, .45)): d = np.abs(np.sin(a - k)) * r; s += np.exp(-(d / .035) ** 2) * np.clip(1 - r / l, 0, 1) ** 1.2
    save(s + .7 * np.clip(1 - r * 3, 0, 1), 'Flash')
    n = 512; i = Image.new('L', (n, n), 0); d = ImageDraw.Draw(i); c = n / 2
    ring = lambda R, w: d.ellipse((c - R, c - R, c + R, c + R), outline=255, width=w); at = lambda t, R: (c + R * math.cos(t), c + R * math.sin(t))
    ring(246, 5); ring(200, 3); ring(120, 3)
    for k in range(2): d.polygon([at(math.tau * j / 4 + k * math.pi / 4, 198) for j in range(4)], outline=200, width=3)
    for j in range(24):  # glyphs between the outer rings: short strokes at varying angles
        t = math.tau * j / 24; p = at(t, 223); q = [(p[0] + 13 * math.cos(t + b) * k, p[1] + 13 * math.sin(t + b) * k) for b in ((j * 1.7) % 3, (j * 2.9 + 1) % 3) for k in (-1, 1)]; d.line(q[:2], fill=230, width=4); d.line(q[2:], fill=230, width=4)
    for j in range(8): x, y = at(math.tau * j / 8 + math.pi / 8, 168); d.ellipse((x - 9, y - 9, x + 9, y + 9), outline=255, width=4)
    i.resize((256, 256), Image.LANCZOS).save('/tmp/c.png'); save(np.asarray(i.resize((256, 256), Image.LANCZOS)) / 255., 'Circle')


NAMES = 'Spark Flame Frost Leaf Drop Bolt Star Note Ink Gear Bone Petal Rune Blood Shadow Coin Sand Gust Feather Bubble Thorn Moon Heart Gem'.split()
def motifs():
    S = 96; out = Image.new('L', (S * len(NAMES), S), 0)
    for k, n in enumerate(NAMES):
        i = Image.new('L', (S, S), 0); d = ImageDraw.Draw(i); c = S / 2; P = lambda pts, f=255: d.polygon([(c + x, c + y) for x, y in pts], fill=f); L = lambda pts, w=8, f=255: d.line([(c + x, c + y) for x, y in pts], fill=f, width=w, joint='curve'); E = lambda x, y, r, f=255, q=None: d.ellipse((c + x - r, c + y - (q or r), c + x + r, c + y + (q or r)), fill=f); at = lambda t, r: (r * math.cos(t), r * math.sin(t))
        if n == 'Spark': P([(0, -42), (9, -9), (42, 0), (9, 9), (0, 42), (-9, 9), (-42, 0), (-9, -9)])
        elif n == 'Flame': P([(0, -44), (14, -18), (26, -2), (24, 24), (0, 40), (-24, 24), (-28, 0), (-14, -8), (-10, -26)]); P([(2, -8), (12, 12), (0, 32), (-12, 14)], 90)
        elif n == 'Frost':
            for j in range(3): t = math.pi * j / 3 + math.pi / 2; L([at(t, 42), at(t, -42)], 7); [L([at(t, s * 26), (at(t, s * 26)[0] + at(t + b, 14)[0] * s, at(t, s * 26)[1] + at(t + b, 14)[1] * s)], 6) for s in (-1, 1) for b in (-.9, .9)]
        elif n == 'Leaf': P([(-34, 34), (-28, -8), (0, -34), (36, -36), (34, 0), (8, 28)]); L([(-34, 34), (30, -30)], 5, 80)
        elif n == 'Drop': P([(0, -44), (18, -8), (24, 12), (-24, 12), (-18, -8)]); E(0, 14, 25); E(-8, 10, 7, 110)
        elif n == 'Bolt': P([(10, -44), (-22, 6), (-2, 6), (-12, 44), (24, -10), (4, -10)])
        elif n == 'Star': P([at(math.pi * j / 5 - math.pi / 2, 42 if j % 2 == 0 else 18) for j in range(10)])
        elif n == 'Note': E(-14, 26, 15, q=11); L([(0, 26), (0, -38), (22, -26), (24, -10)], 8)
        elif n == 'Ink': E(0, 0, 24); [E(*at(t, r), q) for t, r, q in ((.4, 32, 9), (1.7, 30, 11), (2.9, 34, 8), (4.0, 31, 10), (5.3, 36, 7))]
        elif n == 'Gear': E(0, 0, 28); [P([at(t - .22, 24), at(t - .16, 42), at(t + .16, 42), at(t + .22, 24)]) for t in [math.tau * j / 8 for j in range(8)]]; E(0, 0, 12, 0)
        elif n == 'Bone': L([(-22, 22), (22, -22)], 14); [E(x, y, 12) for x, y in ((-30, 18), (-18, 30), (30, -18), (18, -30))]
        elif n == 'Petal': P([(0, 42), (-22, 10), (-18, -22), (-5, -36), (0, -26), (5, -36), (18, -22), (22, 10)])
        elif n == 'Rune': P([(0, -42), (28, 0), (0, 42), (-28, 0)]); P([(0, -26), (17, 0), (0, 26), (-17, 0)], 0); L([(0, -16), (0, 16)], 7); L([(-8, 0), (8, -8)], 6)
        elif n == 'Blood': P([(0, -44), (15, -8), (22, 14), (-22, 14), (-15, -8)]); E(0, 16, 23); E(26, -20, 8); E(-26, -10, 6)
        elif n == 'Shadow': E(0, 0, 38, 150); E(-10, -8, 24, 220); E(14, 8, 20, 200)
        elif n == 'Coin': E(0, 0, 36, q=36); E(0, 0, 27, 120, 27); P([(0, -18), (12, 0), (0, 18), (-12, 0)])
        elif n == 'Sand': [E(x, y, r) for x, y, r in ((-20, -10, 9), (8, -24, 7), (22, 6, 10), (-6, 14, 11), (-28, 24, 6), (20, 30, 7))]
        elif n == 'Gust': d.arc((c - 40, c - 30, c + 12, c + 22), 150, 400, fill=255, width=8); d.arc((c - 14, c - 12, c + 40, c + 34), 200, 440, fill=255, width=8)
        elif n == 'Feather': P([(-36, 38), (-24, 6), (4, -24), (36, -40), (30, -4), (6, 18), (-18, 28)]); L([(-38, 40), (30, -32)], 4, 60)
        elif n == 'Bubble': d.ellipse((c - 36, c - 36, c + 36, c + 36), outline=255, width=7); d.arc((c - 24, c - 24, c + 24, c + 24), 190, 260, fill=255, width=8)
        elif n == 'Thorn': P([(0, -44), (10, -4), (12, 40), (-12, 40), (-10, -4)]); P([(8, 6), (34, -8), (12, 22)]); P([(-8, 14), (-32, 4), (-12, 30)])
        elif n == 'Moon': E(0, 0, 36); E(16, -8, 31, 0)
        elif n == 'Heart': E(-15, -10, 19); E(15, -10, 19); P([(-32, -2), (32, -2), (0, 38)])
        elif n == 'Gem': P([(-20, -30), (20, -30), (36, -8), (0, 40), (-36, -8)]); L([(-36, -8), (36, -8)], 4, 110); L([(-12, -8), (0, 38), (12, -8)], 4, 110)
        out.paste(i, (S * k, 0))
    save(np.asarray(out.resize((24 * len(NAMES), 24), Image.LANCZOS)) / 255., 'Motifs')


if __name__ == '__main__':
    os.makedirs(D, exist_ok=True); shapes(); motifs(); print(len(NAMES))
    b = Image.new('RGBA', (24 * 24 * 3, 600), (30, 30, 46, 255)); m = Image.open(D + 'Motifs.png'); b.alpha_composite(m.resize((m.width * 3, 72), 0), (0, 0)); x = 4
    for n in ('Glow', 'Ring', 'Wave', 'Circle', 'Flash', 'Streak', 'Line'): i = Image.open(D + n + '.png'); b.alpha_composite(i, (x, 90)); x += i.width + 10
    b.crop((0, 0, 1728, 360)).save('/tmp/fx.png')
