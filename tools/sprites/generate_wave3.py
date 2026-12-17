"""
Wave 3 textures: Cinderbell, Rimeheart, Starfall Herald, 20 weapons, 3 armor sets, 5 potions, 10 accessories.
Run:  python3 tools/sprites/generate_wave3.py
Reuses helpers from generate.py and generate_wave2.py.
"""
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403
from generate import (save, ramp_pick, sword, staff, gun, bag, shard_proj, orb, trophy, head_frames,  # noqa: E402
                      armor_body, armor_legs, item_chest, item_legs, simple_seed, buff_icon, trophy_item,
                      WOOD, LEAF, LIFE, ECHO, MIRROR, PINK, GOLD, STEEL, DARK, ECHO_OUT, MIRROR_OUT)
from generate_wave2 import (diag_item, book, whip_sheet, whip_icon, potion, symbol_buff, bow, magic_circle,  # noqa: E402
                            sonic_note, head_item, GLOW, STEM, SEA, CORAL, PARCH, INK, WHITE, GLOW_OUT, SEA_OUT, INK_OUT)

EMBER = ramp('2a1206', '5a2a0e', '8a4a1a', 'c07a30', 'eab060', 'fff0b0')
FIRE = ramp('a02000', 'e05010', 'ff9a30', 'ffe080', 'fffbe0')
ICE = ramp('0e2a44', '1e5a88', '3c94c8', '7cc8ec', 'c4ecff', 'ffffff')
STAR = ramp('3a2a10', '7a5a20', 'c09a40', 'f0d070', 'fff4c0', 'ffffff')
NIGHT = ramp('0a0d20', '161c3a', '28325e', '3e4c88', '6070b8', '9aa8e0')
EMBER_OUT = hexc('1a0a04')
ICE_OUT = hexc('081a2c')
STAR_OUT = hexc('1e1608')


def sparkle(img, x, y, c, r=2):
    for k in range(-r, r + 1):
        put(img, x + k, y, c)
        put(img, x, y + k, c)


# ------------------------------------------------------------------ materials & summons
def ember_bronze():
    img = canvas(24, 20)
    poly(img, [(2, 14), (6, 4), (20, 3), (22, 12), (17, 18), (4, 18)], EMBER[3])
    shade_by_light(img, EMBER, (-1, -1))
    line(img, [(6, 9), (12, 12), (18, 7)], FIRE[2])
    put(img, 12, 12, FIRE[3])
    outline(img, EMBER_OUT)
    return img


def rime_shard():
    img = canvas(18, 24)
    poly(img, [(9, 0), (15, 9), (12, 23), (6, 23), (3, 9)], ICE[3])
    shade_by_light(img, ICE, (-1, -1))
    line(img, [(9, 1), (9, 21)], ICE[5])
    outline(img, ICE_OUT)
    return glow(img, hexc('9cdcff'), 1, 0.35)


def starlit_plume():
    img = canvas(22, 26)
    for t in range(24):
        x = 4 + t * 0.6
        y = 24 - t
        w = math.sin(t / 23 * math.pi) * 5 + 1
        for k in range(int(-w), int(w) + 1):
            put(img, x + k * 0.7, y + k * 0.3, STAR[3] if k < 0 else STAR[4])
    line(img, [(4, 25), (18, 2)], STAR[1])
    sparkle(img, 16, 6, WHITE)
    outline(img, STAR_OUT)
    return glow(img, hexc('ffe9a0'), 1, 0.35)


def tarnished_clapper():
    img = canvas(16, 28)
    line(img, [(8, 2), (8, 18)], EMBER[2], 3)
    ellipse(img, (2, 16, 13, 27), EMBER[3])
    shade_by_light(img, EMBER, (-1, -1))
    rect(img, (6, 0, 10, 3), STEEL[3])
    put(img, 5, 20, FIRE[2])
    outline(img, EMBER_OUT)
    return img


def frigid_locket():
    img = canvas(22, 26)
    line(img, [(11, 0), (11, 5)], STEEL[3])
    poly(img, [(11, 6), (20, 13), (11, 25), (2, 13)], ICE[3])
    shade_by_light(img, ICE, (-1, -1))
    poly(img, [(11, 10), (15, 14), (11, 20), (7, 14)], ICE[5])
    put(img, 11, 14, ICE[2])
    outline(img, ICE_OUT)
    return glow(img, hexc('9cdcff'), 1, 0.35)


def heralds_beacon():
    img = canvas(22, 28)
    rect(img, (7, 16, 14, 27), STEEL[2])
    rect(img, (5, 14, 16, 16), GOLD[2])
    shade_by_light(img, STEEL, (-1, -1))
    poly(img, [(11, 1), (14, 8), (20, 9), (15, 13), (11, 14), (7, 13), (2, 9), (8, 8)], STAR[4])
    sparkle(img, 11, 8, WHITE)
    outline(img, STAR_OUT)
    return glow(img, hexc('ffe9a0'), 2, 0.4)


# ------------------------------------------------------------------ weapons
def ember_rapier():
    def hw(u):
        if u < 2:
            return 2.5
        if u < 7:
            return 1.2
        if u < 8.5:
            return 5
        return 1.6 * (1 - (u - 8.5) / 22) + 0.3

    def col(u, v):
        if u < 2:
            return FIRE[2]
        if u < 7:
            return EMBER[2]
        if u < 8.5:
            return ramp_pick(EMBER[2:], 0.6 - v * 0.08)
        return ramp_pick(STEEL[2:], 0.6 - v * 0.3) if int(u) % 7 else FIRE[3]
    return diag_item(32, (2, 29), 30, hw, col, EMBER_OUT)


def rhythm_blade():
    def fuller(u):
        return FIRE[3] if int(u) % 6 == 0 else EMBER[4]
    return sword(48, (4, 44), 8, 9, 9, 42, 5.5, EMBER[1:], STEEL[:4], GOLD, EMBER_OUT, edge_ramp=EMBER[3:], fuller=fuller)


def rimecleaver():
    def fuller(u):
        return ICE[5] if int(u) % 4 < 2 else ICE[4]

    def extra(img):
        ox, oy = 4, 52
        for u in (20, 30, 40):
            for k in range(3):
                put(img, ox + u + 5 + k, oy - u + 5 - k + 3, ICE[4])
    img = sword(56, (4, 52), 9, 10, 12, 50, 8, ICE[1:], STEEL[:4], ICE, ICE_OUT, edge_ramp=ICE[3:], fuller=fuller, extra=extra)
    return glow(img, hexc('9cdcff'), 1, 0.25)


def starsplitter():
    def fuller(u):
        return WHITE if int(u) % 8 == 0 else STAR[4]
    img = sword(60, (4, 56), 10, 11, 13, 54, 7, STAR[1:], NIGHT[1:5], STAR, STAR_OUT, edge_ramp=STAR[3:], fuller=fuller)
    for (x, y) in [(44, 10), (36, 18)]:
        sparkle(img, x, y, WHITE)
    return glow(img, hexc('ffe9a0'), 1, 0.3)


def coda():
    def fuller(u):
        return ECHO[1] if int(u) % 5 == 0 else ECHO[5]
    img = sword(64, (4, 60), 10, 11, 12, 58, 7.5, ramp('2a1e4a', '4a3a7a', 'efe8ff', 'ffffff'), INK[:4], GOLD, ECHO_OUT,
                edge_ramp=ECHO[3:], fuller=fuller)
    return glow(img, hexc('c8b0ff'), 1, 0.3)


def bramble_blowpipe():
    img = canvas(38, 12)
    rect(img, (1, 4, 36, 7), WOOD[3])
    shade_by_light(img, WOOD, (0, -1))
    for x in (6, 14, 22, 30):
        put(img, x, 3, LEAF[3])
        put(img, x + 1, 8, LEAF[2])
    rect(img, (33, 3, 36, 8), WOOD[1])
    outline(img, DARK)
    return img


def bellmouth():
    img = gun(52, 22, EMBER, FIRE, EMBER_OUT, 22)
    poly(img, [(44, 4), (51, 1), (51, 14), (44, 11)], EMBER[3])
    put(img, 49, 7, FIRE[3])
    outline(img, EMBER_OUT)
    return img


def hailstorm_repeater():
    def deco(img):
        ellipse(img, (1, 21, 8, 29), ICE[4])
        for y in (6, 44):
            put(img, 12, y, ICE[5])
    return glow(bow(50, ICE, hexc('e0f6ff'), ICE_OUT, deco), hexc('9cdcff'), 1, 0.25)


def astrolabe_rifle():
    img = gun(60, 22, NIGHT, STAR, STAR_OUT, 26)
    ellipse(img, (18, 1, 28, 11), STAR[2])
    ellipse(img, (20, 3, 26, 9), NIGHT[1])
    line(img, [(19, 6), (27, 6)], STAR[4])
    line(img, [(23, 2), (23, 10)], STAR[4])
    return img


def metronome():
    img = gun(56, 24, INK, GOLD, INK_OUT, 22)
    # a little metronome arm on top
    poly(img, [(18, 10), (26, 10), (23, 2), (21, 2)], PARCH[3])
    line(img, [(22, 9), (26, 1)], GOLD[3])
    return img


def firefly_jar():
    img = canvas(20, 26)
    rect(img, (6, 1, 13, 4), WOOD[3])
    ellipse(img, (2, 4, 17, 25), with_alpha(hexc('c8e0e8'), 160))
    for (x, y) in [(7, 12), (12, 16), (9, 20), (13, 9)]:
        put(img, x, y, hexc('e0ff70'))
        put(img, x + 1, y, hexc('a0d040'))
    outline(img, hexc('1a1a26'))
    return glow(img, hexc('e0ff70'), 1, 0.3)


def bell_shape(w, h, body, out, crack=None):
    """A church-bell silhouette: domed crown, nearly straight waist, flared lip."""
    img = canvas(w, h)
    cx = (w - 1) / 2
    top = 3
    r = w * 0.24
    ellipse(img, (cx - r, top, cx + r, top + 2 * r), body[3])
    y0 = int(top + r)
    y1 = h - 4
    for y in range(y0, y1 + 1):
        t = (y - y0) / max(1, (y1 - y0))
        flare = max(0.0, (t - 0.62) / 0.38) ** 2
        half = r + w * 0.04 * t + (w * 0.47 - r - w * 0.04) * flare
        for x in range(int(round(cx - half)), int(round(cx + half)) + 1):
            put(img, x, y, body[3])
    rect(img, (cx - w * 0.46, h - 6, cx + w * 0.46, h - 4), body[2])
    shade_by_light(img, body, (-1, -1))
    rect(img, (cx - 2, 0, cx + 2, top + 1), STEEL[3])
    if crack:
        line(img, [(cx - 2, top + r), (cx + 2, h // 2), (cx - 1, h - 8)], crack)
    outline(img, out)
    return img


def molten_chime():
    def head(img, x, y):
        b = bell_shape(12, 14, EMBER, EMBER_OUT, FIRE[2])
        img.alpha_composite(b, (x - 7, y - 12))
    return staff(36, EMBER, head, EMBER_OUT, head_glow=hexc('ff9a30'))


def shatterglass_wand():
    def head(img, x, y):
        poly(img, [(x - 1, y - 11), (x + 5, y - 3), (x, y + 3), (x - 6, y - 3)], ICE[3])
        poly(img, [(x - 1, y - 10), (x + 2, y - 4), (x - 1, y - 2), (x - 4, y - 4)], ICE[5])
        put(img, x + 5, y - 9, ICE[4])
        put(img, x - 7, y - 8, ICE[4])
    return staff(40, STEEL, head, ICE_OUT, head_glow=hexc('9cdcff'))


def orrery_staff():
    def head(img, x, y):
        ellipse(img, (x - 9, y - 9, x + 6, y + 6), with_alpha(STAR[2], 255))
        ellipse(img, (x - 7, y - 7, x + 4, y + 4), (0, 0, 0, 0))
        ellipse(img, (x - 4, y - 4, x + 1, y + 1), STAR[4])
        ellipse(img, (x + 3, y - 10, x + 7, y - 6), SEA[3])
        ellipse(img, (x - 11, y + 1, x - 7, y + 5), CORAL[3])
    return staff(44, NIGHT, head, STAR_OUT, head_glow=hexc('ffe9a0'))


def requiem_book():
    def emblem(img, cx, cy):
        for k in range(5):
            line(img, [(cx - 7, cy - 5 + k * 3), (cx + 6, cy - 5 + k * 3)], PARCH[4])
        ellipse(img, (cx - 3, cy + 1, cx, cy + 4), WHITE)
        line(img, [(cx, cy + 2), (cx, cy - 6)], WHITE)
    return book(INK, GOLD[3], emblem, INK_OUT, 30, 34)


def lantern_moth_staff():
    def head(img, x, y):
        poly(img, [(x - 8, y - 10), (x - 1, y - 4), (x - 8, y + 1)], hexc('e8c890'))
        poly(img, [(x + 6, y - 10), (x - 1, y - 4), (x + 6, y + 1)], hexc('e8c890'))
        ellipse(img, (x - 3, y - 7, x + 1, y), FIRE[3])
    return staff(34, WOOD, head, DARK, head_glow=hexc('ffc860'))


def frostling_staff():
    def head(img, x, y):
        ellipse(img, (x - 6, y - 9, x + 4, y + 1), ICE[4])
        put(img, x - 3, y - 5, ICE_OUT)
        put(img, x + 1, y - 5, ICE_OUT)
        for a in range(0, 360, 60):
            px = x - 1 + math.cos(math.radians(a)) * 8
            py = y - 4 + math.sin(math.radians(a)) * 8
            put(img, round(px), round(py), ICE[5])
    return staff(38, ICE, head, ICE_OUT, head_glow=hexc('9cdcff'))


def cinder_rod():
    def head(img, x, y):
        line(img, [(x - 1, y - 12), (x - 1, y - 2)], STEEL[3])
        b = bell_shape(12, 12, EMBER, EMBER_OUT)
        img.alpha_composite(b, (x - 7, y - 4))
    return staff(36, STEEL, head, EMBER_OUT)


def pendulum_staff():
    def head(img, x, y):
        line(img, [(x - 1, y), (x + 3, y - 10)], GOLD[3])
        ellipse(img, (x - 2, y - 16, x + 8, y - 6), NIGHT[3])
        ellipse(img, (x, y - 14, x + 4, y - 10), STAR[4])
    return staff(40, NIGHT, head, STAR_OUT)


def starlace_sheet():
    def tip(img, top):
        poly(img, [(4, top), (6, top + 6), (9, top + 8), (6, top + 10), (4, top + 17), (3, top + 10), (0, top + 8), (3, top + 6)], STAR[4])
        put(img, 4, top + 8, WHITE)
    return whip_sheet(NIGHT, STAR, tip, STAR_OUT)


# ------------------------------------------------------------------ projectiles
def firefly_proj():
    frames = []
    for f in range(2):
        img = canvas(10, 10)
        ellipse(img, (3, 3, 7, 7), hexc('604a20'))
        ellipse(img, (3, 5, 7, 9), hexc('e0ff70') if f == 0 else hexc('a0d040'))
        put(img, 2, 3, with_alpha(WHITE, 150))
        put(img, 7, 3, with_alpha(WHITE, 150))
        frames.append(glow(img, hexc('e0ff70'), 1, 0.4))
    return sheet(frames)


def lantern_moth():
    frames = []
    for f in range(3):
        img = canvas(22, 18)
        wing = [0, 3, 5][f]
        poly(img, [(11, 8), (2, 2 + wing), (3, 12)], hexc('e8c890'))
        poly(img, [(11, 8), (20, 2 + wing), (19, 12)], hexc('e8c890'))
        ellipse(img, (8, 5, 13, 15), hexc('6a4a2a'))
        ellipse(img, (9, 9, 12, 14), FIRE[3])
        outline(img, DARK)
        frames.append(glow(img, hexc('ffc860'), 1, 0.3))
    return sheet(frames)


def rapier_proj():
    return ember_rapier()


def chime_proj():
    return glow(bell_shape(22, 30, EMBER, EMBER_OUT, FIRE[2]), hexc('ff9a30'), 1, 0.35)


def cinder_chime_sentry():
    img = canvas(28, 34)
    b = bell_shape(28, 30, EMBER, EMBER_OUT, FIRE[2])
    img.alpha_composite(b, (0, 4))
    for x in (6, 22):
        put(img, x, 1, FIRE[2])
    return glow(img, hexc('ff9a30'), 1, 0.3)


def frostling():
    frames = []
    for f in range(3):
        img = canvas(20, 20)
        ellipse(img, (3, 3, 16, 16), ICE[4])
        shade_by_light(img, ICE, (-1, -1))
        put(img, 7, 8, ICE_OUT)
        put(img, 12, 8, ICE_OUT)
        for a in range(f * 20, 360 + f * 20, 72):
            px = 10 + math.cos(math.radians(a)) * 9
            py = 10 + math.sin(math.radians(a)) * 9
            put(img, round(px), round(py), ICE[5])
        frames.append(glow(img, hexc('9cdcff'), 1, 0.4))
    return sheet(frames)


def star_point():
    img = canvas(16, 16)
    poly(img, [(8, 0), (10, 6), (16, 8), (10, 10), (8, 16), (6, 10), (0, 8), (6, 6)], STAR[4])
    put(img, 8, 8, WHITE)
    return glow(img, hexc('ffe9a0'), 1, 0.4)


def planet():
    img = canvas(26, 26)
    ellipse(img, (3, 3, 22, 22), SEA[3])
    shade_by_light(img, SEA, (-1, -1))
    line(img, [(0, 15), (25, 10)], STAR[3])
    line(img, [(0, 16), (25, 11)], STAR[2])
    ellipse(img, (8, 8, 12, 11), LEAF[3])
    outline(img, SEA_OUT)
    return img


def pendulum_weight():
    img = canvas(52, 52)
    ellipse(img, (4, 4, 47, 47), NIGHT[3])
    shade_by_light(img, NIGHT, (-1, -1))
    ellipse(img, (14, 14, 37, 37), STAR[2])
    ellipse(img, (17, 17, 34, 34), NIGHT[1])
    poly(img, [(25, 18), (28, 24), (34, 25), (28, 28), (25, 34), (22, 28), (16, 25), (22, 24)], STAR[4])
    rect(img, (23, 0, 28, 6), GOLD[2])
    outline(img, STAR_OUT)
    return img


def sapling():
    img = canvas(20, 28)
    rect(img, (9, 10, 11, 27), WOOD[3])
    poly(img, [(10, 12), (2, 6), (6, 14)], LEAF[3])
    poly(img, [(10, 9), (18, 3), (15, 12)], LEAF[4])
    poly(img, [(10, 7), (7, 0), (13, 1)], LEAF[3])
    rect(img, (6, 25, 14, 27), WOOD[1])
    outline(img, DARK)
    return img


def frost_patch():
    img = canvas(28, 10)
    ellipse(img, (0, 2, 27, 9), with_alpha(ICE[4], 190))
    for x in range(3, 26, 5):
        put(img, x, 4, ICE[5])
        put(img, x + 1, 6, WHITE)
    return img


def comet_dust():
    img = canvas(26, 26)
    for i in range(8):
        a = i / 8 * math.tau
        r = 6 + (i % 3) * 3
        sparkle(img, round(13 + math.cos(a) * r), round(13 + math.sin(a) * r), STAR[4], 1)
    sparkle(img, 13, 13, WHITE, 3)
    return glow(img, hexc('ffe9a0'), 1, 0.4)


def icicle():
    img = canvas(12, 30)
    poly(img, [(2, 0), (10, 0), (6, 29)], ICE[3])
    shade_by_light(img, ICE, (-1, 0))
    line(img, [(5, 1), (6, 25)], ICE[5])
    outline(img, ICE_OUT)
    return img


def meteor():
    img = canvas(22, 22)
    ellipse(img, (2, 2, 19, 19), FIRE[2])
    shade_by_light(img, FIRE, (-1, -1))
    ellipse(img, (6, 6, 12, 12), FIRE[4])
    outline(img, EMBER_OUT)
    return glow(img, hexc('ffb040'), 2, 0.5)


def ember_proj():
    img = canvas(10, 10)
    ellipse(img, (1, 1, 8, 8), FIRE[2])
    ellipse(img, (3, 3, 6, 6), FIRE[3])
    return glow(img, hexc('ff9a30'), 1, 0.5)


# ------------------------------------------------------------------ bosses
def cinderbell_boss():
    W, H = 104, 116
    frames = []
    for f in range(4):
        img = canvas(W, H)
        cx = 52
        top = 10
        swing = [-4, 0, 4, 0][f]
        # clapper (behind the rim)
        line(img, [(cx, top + 40), (cx + swing, top + 88)], STEEL[2], 3)
        ellipse(img, (cx + swing - 7, top + 82, cx + swing + 7, top + 96), EMBER[2])
        bell = bell_shape(96, 92, EMBER, EMBER_OUT)
        img.alpha_composite(bell, (cx - 48, top))
        # molten cracks and glowing eyes
        glowc = [FIRE[2], FIRE[3], FIRE[2], FIRE[1]][f]
        for (pts) in [[(cx - 20, top + 30), (cx - 12, top + 46), (cx - 18, top + 62)], [(cx + 16, top + 26), (cx + 22, top + 44), (cx + 14, top + 70)]]:
            line(img, pts, glowc)
        for ex in (cx - 13, cx + 13):
            ellipse(img, (ex - 5, top + 34, ex + 5, top + 42), EMBER_OUT)
            ellipse(img, (ex - 3, top + 36, ex + 3, top + 40), FIRE[3])
        # rim band with rivets
        for x in range(cx - 40, cx + 41, 8):
            put(img, x, top + 84, FIRE[3])
        # flame crown
        for i in range(5):
            x = cx - 12 + i * 6
            h = 8 + ((i + f) % 3) * 3
            poly(img, [(x - 3, top + 4), (x, top + 4 - h), (x + 3, top + 4)], FIRE[2 + (i % 2)])
        img = glow(img, hexc('ff8a30'), 2, 0.35)
        frames.append(img)
    return sheet(frames)


def rimeheart_boss():
    W, H = 104, 116
    frames = []
    for f in range(6):
        t = f / 6 * math.tau
        img = canvas(W, H)
        cx, cy = 52, 54 + round(math.sin(t) * 2)
        # heart: two lobes and a point, faceted
        heart = canvas(W, H)
        ellipse(heart, (cx - 34, cy - 30, cx + 2, cy + 6), ICE[3])
        ellipse(heart, (cx - 2, cy - 30, cx + 34, cy + 6), ICE[3])
        poly(heart, [(cx - 33, cy - 6), (cx + 33, cy - 6), (cx, cy + 40)], ICE[3])
        shade_by_light(heart, ICE, (-1, -1))
        for (a, b) in [((cx, cy - 22), (cx, cy + 38)), ((cx - 30, cy - 8), (cx, cy + 10)), ((cx + 30, cy - 8), (cx, cy + 10))]:
            line(heart, [a, b], ICE[2])
        pulse = 1 + (f % 3 == 1)
        ellipse(heart, (cx - 8 - pulse, cy - 6 - pulse, cx + 8 + pulse, cy + 10 + pulse), ICE[5])
        ellipse(heart, (cx - 4, cy - 2, cx + 4, cy + 6), hexc('e0f8ff'))
        img.alpha_composite(heart)
        # hanging icicles
        for i, x in enumerate(range(cx - 20, cx + 21, 10)):
            ln = 8 + (i * 5) % 9
            poly(img, [(x - 2, cy + 22 - abs(x - cx) // 2), (x + 2, cy + 22 - abs(x - cx) // 2), (x, cy + 22 - abs(x - cx) // 2 + ln)], ICE[4])
        # orbiting snowflakes
        for i in range(6):
            a = t + i * math.tau / 6
            ox, oy = cx + math.cos(a) * 46, cy - 4 + math.sin(a) * 18
            sparkle(img, round(ox), round(oy), ICE[5], 2)
        outline(img, ICE_OUT)
        img = glow(img, hexc('9cdcff'), 2, 0.35)
        frames.append(img)
    return sheet(frames)


def herald_boss():
    W, H = 132, 136
    frames = []
    for f in range(6):
        t = f / 6 * math.tau
        img = canvas(W, H)
        cx, cy = 66, 62
        flap = math.sin(t) * 10
        # wings of light (behind)
        for side in (-1, 1):
            for k in range(3):
                base = (cx + side * 10, cy - 10 + k * 8)
                tip = (cx + side * (58 - k * 8), cy - 40 + k * 18 + flap * (1 - k * 0.3))
                mid = (cx + side * (40 - k * 6), cy - 4 + k * 12 + flap * 0.5)
                poly(img, [base, tip, mid], with_alpha(STAR[4 - (k % 2)], 220 - k * 30))
        # robe
        body = canvas(W, H)
        poly(body, [(cx, cy - 22), (cx + 14, cy - 10), (cx + 22, cy + 50), (cx + 6, cy + 62), (cx - 6, cy + 62), (cx - 22, cy + 50),
                    (cx - 14, cy - 10)], NIGHT[3])
        shade_by_light(body, NIGHT, (-1, -1))
        rnd = random.Random(5)
        for _ in range(14):
            put(body, cx + rnd.randint(-16, 16), cy + rnd.randint(-6, 54), STAR[5] if rnd.random() < 0.5 else STAR[4])
        line(body, [(cx - 22, cy + 50), (cx + 22, cy + 50)], STAR[2])
        # head: a radiant star mask
        hy = cy - 34
        poly(body, [(cx, hy - 14), (cx + 4, hy - 4), (cx + 14, hy), (cx + 4, hy + 4), (cx, hy + 14), (cx - 4, hy + 4), (cx - 14, hy), (cx - 4, hy - 4)], STAR[4])
        ellipse(body, (cx - 4, hy - 4, cx + 4, hy + 4), WHITE)
        img.alpha_composite(body)
        # halo
        for a in range(0, 360, 8):
            x = cx + math.cos(math.radians(a)) * 20
            y = hy - 2 + math.sin(math.radians(a)) * 6
            put(img, round(x), round(y), STAR[3])
        outline(img, STAR_OUT)
        img = glow(img, hexc('ffe9a0'), 2, 0.3)
        frames.append(img)
    return sheet(frames)


def head_icon(fn):
    f = fn()
    first = f.crop((0, 0, f.width, f.height // (6 if f.height > 600 else 4)))
    box = first.getbbox()
    first = first.crop(box)
    scale = 30 / max(first.width, first.height)
    return first.resize((max(1, int(first.width * scale)), max(1, int(first.height * scale))), 0)


# ------------------------------------------------------------------ trophies
def face_cinderbell(img):
    b = bell_shape(30, 30, EMBER, EMBER_OUT, FIRE[2])
    img.alpha_composite(b, (9, 8))


def face_rimeheart(img):
    ellipse(img, (11, 12, 24, 25), ICE[3])
    ellipse(img, (23, 12, 36, 25), ICE[3])
    poly(img, [(11, 20), (36, 20), (24, 38)], ICE[3])
    ellipse(img, (20, 18, 27, 25), ICE[5])


def face_herald(img):
    poly(img, [(24, 8), (28, 19), (40, 22), (28, 26), (24, 38), (20, 26), (8, 22), (20, 19)], STAR[4])
    ellipse(img, (21, 19, 27, 25), WHITE)


# ------------------------------------------------------------------ armor heads
def ember_helm(img, oy):
    ellipse(img, (10, 10 + oy, 30, 30 + oy), EMBER[3])
    shade_by_light(img, EMBER, (-1, -1))
    rect(img, (20, 18 + oy, 30, 20 + oy), EMBER_OUT)
    put(img, 26, 19 + oy, FIRE[3])
    # plume of flame
    poly(img, [(12, 12 + oy), (8, 2 + oy), (14, 6 + oy), (16, 0 + oy), (19, 9 + oy)], FIRE[2])
    put(img, 13, 6 + oy, FIRE[3])
    outline(img, EMBER_OUT)


def rimeglass_hood(img, oy):
    poly(img, [(19, 4 + oy), (31, 14 + oy), (30, 30 + oy), (9, 30 + oy), (8, 14 + oy)], ICE[3])
    shade_by_light(img, ICE, (-1, -1))
    ellipse(img, (18, 14 + oy, 30, 27 + oy), ICE[1])
    put(img, 24, 19 + oy, ICE[5])
    put(img, 27, 19 + oy, ICE[5])
    poly(img, [(14, 6 + oy), (12, -1 + oy if oy == 0 else 0), (17, 5 + oy)], ICE[4])
    outline(img, ICE_OUT)


def starfall_visor(img, oy):
    ellipse(img, (10, 9 + oy, 30, 30 + oy), STAR[3])
    shade_by_light(img, STAR, (-1, -1))
    rect(img, (19, 17 + oy, 30, 21 + oy), NIGHT[1])
    put(img, 25, 19 + oy, STAR[5])
    poly(img, [(18, 9 + oy), (20, 1 + oy), (22, 9 + oy)], STAR[4])
    sparkle(img, 20, 3 + oy, WHITE, 1)
    outline(img, STAR_OUT)


# ------------------------------------------------------------------ accessories
def acc_seedling_pouch():
    img = canvas(26, 26)
    ellipse(img, (3, 8, 22, 25), hexc('a07848'))
    shade_by_light(img, ramp('4a3018', '7a5430', 'a07848', 'c8a070'), (-1, -1))
    rect(img, (8, 7, 17, 9), WOOD[1])
    poly(img, [(12, 7), (8, 1), (12, 4)], LEAF[3])
    poly(img, [(13, 7), (18, 0), (16, 5)], LEAF[4])
    outline(img, DARK)
    return img


def acc_locket():
    img = canvas(24, 28)
    line(img, [(12, 0), (6, 8)], STEEL[3])
    line(img, [(12, 0), (18, 8)], STEEL[3])
    ellipse(img, (3, 8, 20, 26), STEM[3])
    shade_by_light(img, STEM, (-1, -1))
    ellipse(img, (7, 12, 16, 22), GLOW[3])
    for (x, y) in [(9, 15), (13, 18)]:
        put(img, x, y, GLOW[5])
    outline(img, GLOW_OUT)
    return glow(img, hexc('5a9cff'), 1, 0.3)


def acc_tolling_charm():
    img = canvas(24, 28)
    line(img, [(12, 0), (12, 6)], STEEL[3])
    img.alpha_composite(bell_shape(20, 22, EMBER, EMBER_OUT, FIRE[2]), (2, 5))
    return glow(img, hexc('ff9a30'), 1, 0.25)


def acc_lullaby():
    img = canvas(28, 26)
    poly(img, [(2, 20), (7, 6), (20, 8), (22, 16), (13, 23)], CORAL[3])
    shade_by_light(img, CORAL, (-1, -1))
    outline(img, hexc('2a0a12'))
    note = sonic_note()
    img.alpha_composite(note.resize((12, 12), 0), (15, 0))
    return img


def acc_tuning_fork():
    img = canvas(20, 30)
    rect(img, (9, 16, 11, 29), STEEL[3])
    line(img, [(9, 16), (5, 12), (5, 1)], ECHO[3], 2)
    line(img, [(11, 16), (15, 12), (15, 1)], ECHO[3], 2)
    shade_by_light(img, ECHO, (-1, 0))
    for y in (3, 7):
        put(img, 2, y, ECHO[5])
        put(img, 18, y, ECHO[5])
    outline(img, ECHO_OUT)
    return glow(img, hexc('a68cff'), 1, 0.3)


def acc_spurs():
    img = canvas(28, 22)
    poly(img, [(2, 6), (14, 4), (22, 10), (22, 18), (4, 18)], STEEL[3])
    shade_by_light(img, STEEL, (-1, -1))
    for a in range(0, 360, 45):
        x = 23 + math.cos(math.radians(a)) * 4
        y = 14 + math.sin(math.radians(a)) * 4
        put(img, round(x), round(y), ICE[5])
    ellipse(img, (21, 12, 25, 16), ICE[3])
    outline(img, ICE_OUT)
    return img


def acc_bookmark():
    img = canvas(16, 30)
    poly(img, [(2, 0), (13, 0), (13, 29), (8, 23), (2, 29)], INK[3])
    shade_by_light(img, INK[:5], (-1, -1))
    for y in (5, 9, 13):
        line(img, [(4, y), (11, y)], PARCH[4])
    rect(img, (6, 0, 9, 3), GOLD[3])
    outline(img, INK_OUT)
    return img


def acc_comet():
    img = canvas(30, 30)
    for k in range(18):
        x, y = 6 + k, 24 - k
        a = 255 - k * 10
        for w in range(-2, 3):
            put(img, x + w, y + w, with_alpha(STAR[3 if abs(w) < 2 else 2], max(0, a)))
    ellipse(img, (18, 3, 28, 13), STAR[4])
    ellipse(img, (21, 5, 25, 9), WHITE)
    outline(img, STAR_OUT)
    return glow(img, hexc('ffe9a0'), 1, 0.35)


def acc_hourglass():
    img = canvas(22, 30)
    rect(img, (2, 0, 19, 3), GOLD[2])
    rect(img, (2, 26, 19, 29), GOLD[2])
    poly(img, [(4, 4), (17, 4), (11, 15), (17, 25), (4, 25), (10, 15)], with_alpha(hexc('c8e0f0'), 200))
    poly(img, [(6, 6), (15, 6), (11, 12)], STAR[3])
    poly(img, [(6, 24), (15, 24), (11, 19)], STAR[3])
    line(img, [(10, 13), (10, 20)], STAR[4])
    outline(img, STAR_OUT)
    return img


def acc_fractured_self():
    img = canvas(26, 30)
    ellipse(img, (2, 2, 23, 27), GOLD[2])
    ellipse(img, (4, 4, 21, 25), MIRROR[3])
    shade_by_light(img, MIRROR, (-1, -1))
    line(img, [(8, 6), (13, 14), (10, 20), (15, 25)], MIRROR[0])
    line(img, [(13, 14), (19, 12)], MIRROR[0])
    put(img, 9, 10, PINK[3])
    outline(img, MIRROR_OUT)
    return img


# ------------------------------------------------------------------ main
def main():
    W = 'Content/Items/Weapons/'
    save(ember_rapier(), W + 'Melee/EmberRapier')
    save(rhythm_blade(), W + 'Melee/RhythmBlade')
    save(rimecleaver(), W + 'Melee/Rimecleaver')
    save(starsplitter(), W + 'Melee/Starsplitter')
    save(coda(), W + 'Melee/Coda')
    save(bramble_blowpipe(), W + 'Ranged/BrambleBlowpipe')
    save(bellmouth(), W + 'Ranged/BellmouthBlunderbuss')
    save(hailstorm_repeater(), W + 'Ranged/HailstormRepeater')
    save(astrolabe_rifle(), W + 'Ranged/AstrolabeRifle')
    save(metronome(), W + 'Ranged/Metronome')
    save(firefly_jar(), W + 'Magic/FireflyJar')
    save(molten_chime(), W + 'Magic/MoltenChime')
    save(shatterglass_wand(), W + 'Magic/ShatterglassWand')
    save(orrery_staff(), W + 'Magic/OrreryStaff')
    save(requiem_book(), W + 'Magic/Requiem')
    save(lantern_moth_staff(), W + 'Summon/LanternMothStaff')
    save(frostling_staff(), W + 'Summon/FrostlingStaff')
    save(cinder_rod(), W + 'Summon/CinderChimeRod')
    save(pendulum_staff(), W + 'Summon/GrandPendulumStaff')
    save(whip_icon(NIGHT, STAR, WHITE, STAR_OUT), W + 'Summon/StarlaceWhip')

    M = 'Content/Items/Materials/'
    save(ember_bronze(), M + 'EmberBronze')
    save(rime_shard(), M + 'RimeShard')
    save(starlit_plume(), M + 'StarlitPlume')
    C = 'Content/Items/Consumables/'
    save(tarnished_clapper(), C + 'TarnishedClapper')
    save(frigid_locket(), C + 'FrigidLocket')
    save(heralds_beacon(), C + 'HeraldsBeacon')
    save(bag(EMBER, FIRE[2], FIRE[3], EMBER_OUT), C + 'CinderbellBag')
    save(bag(ICE, STEEL[3], ICE[5], ICE_OUT), C + 'RimeheartBag')
    save(bag(NIGHT, STAR[3], STAR[4], STAR_OUT), C + 'HeraldBag')
    save(potion(ramp('c02040', 'ff7090')), C + 'HarvestPotion')
    save(potion(ramp('6030b0', 'b080ff')), C + 'BlinkPotion')
    save(potion(ramp('b08010', 'ffd850')), C + 'BountyPotion')
    save(potion(ramp('3070b0', '9ad0ff')), C + 'RicochetPotion')
    save(potion(ramp('1878c8', '70e0ff')), C + 'StormlinkPotion')

    A = 'Content/Items/Accessories/'
    save(acc_seedling_pouch(), A + 'SeedlingPouch')
    save(acc_locket(), A + 'MycelialLocket')
    save(acc_tolling_charm(), A + 'TollingCharm')
    save(acc_lullaby(), A + 'SirensLullaby')
    save(acc_tuning_fork(), A + 'ResonantTuningFork')
    save(acc_spurs(), A + 'FrostbiteSpurs')
    save(acc_bookmark(), A + 'MarginaliaBookmark')
    save(acc_comet(), A + 'CometTail')
    save(acc_hourglass(), A + 'DeferredHourglass')
    save(acc_fractured_self(), A + 'FracturedSelf')

    P = 'Content/Projectiles/'
    save(firefly_proj(), P + 'Friendly/Firefly')
    save(shard_proj(8, 16, LEAF, DARK, accent=LEAF[4]), P + 'Friendly/BrambleDart')
    save(lantern_moth(), P + 'Friendly/LanternMoth')
    save(rapier_proj(), P + 'Friendly/EmberRapierProjectile')
    save(ember_proj(), P + 'Friendly/MoltenSlug')
    save(chime_proj(), P + 'Friendly/ChimeProjectile')
    save(cinder_chime_sentry(), P + 'Friendly/CinderChime')
    save(shard_proj(10, 26, ICE, ICE_OUT, accent=ICE[5], glow_c=hexc('9cdcff')), P + 'Friendly/HailArrow')
    save(shard_proj(14, 20, ICE, ICE_OUT, accent=ICE[5], glow_c=hexc('9cdcff')), P + 'Friendly/IceCrystalBolt')
    save(shard_proj(8, 12, ICE, ICE_OUT, accent=ICE[5]), P + 'Friendly/FriendlyIceShard')
    save(frostling(), P + 'Friendly/Frostling')
    save(shard_proj(8, 16, STAR, STAR_OUT, accent=WHITE, glow_c=hexc('ffe9a0')), P + 'Friendly/AstrolabeShot')
    save(star_point(), P + 'Friendly/StarPoint')
    save(planet(), P + 'Friendly/OrreryPlanet')
    save(starlace_sheet(), P + 'Friendly/StarlaceWhipProjectile')
    save(pendulum_weight(), P + 'Friendly/GrandPendulum')
    save(star_point(), P + 'Friendly/FriendlyFallingStar')
    save(sapling(), P + 'Friendly/SaplingTurret')
    save(frost_patch(), P + 'Friendly/FrostPatch')
    save(comet_dust(), P + 'Friendly/CometDust')

    save(ember_proj(), P + 'Hostile/HostileEmber')
    save(icicle(), P + 'Hostile/FallingIcicle')
    save(shard_proj(14, 22, ICE, ICE_OUT, accent=ICE[5], glow_c=hexc('9cdcff')), P + 'Hostile/OrbitShard')
    save(star_point(), P + 'Hostile/HeraldStar')
    save(meteor(), P + 'Hostile/HeraldMeteor')

    N = 'Content/NPCs/'
    save(cinderbell_boss(), N + 'Cinderbell/Cinderbell')
    save(head_icon(cinderbell_boss), N + 'Cinderbell/Cinderbell_Head_Boss')
    save(rimeheart_boss(), N + 'Rimeheart/Rimeheart')
    save(head_icon(rimeheart_boss), N + 'Rimeheart/Rimeheart_Head_Boss')
    save(herald_boss(), N + 'Herald/StarfallHerald')
    save(head_icon(herald_boss), N + 'Herald/StarfallHerald_Head_Boss')

    for name, face in [('Cinderbell', face_cinderbell), ('Rimeheart', face_rimeheart), ('Herald', face_herald)]:
        t = trophy(face)
        save(t, f'Content/Tiles/{name}Trophy')
        save(trophy_item(t), f'Content/Items/Placeable/{name}TrophyItem')

    B = 'Content/Buffs/'
    save(buff_icon(lantern_moth().crop((0, 0, 22, 18))), B + 'LanternMothBuff')
    save(buff_icon(frostling().crop((0, 0, 20, 20))), B + 'FrostlingBuff')
    save(symbol_buff(ICE, lambda im: im.alpha_composite(rime_shard(), (7, 4)), ICE_OUT, debuff=True), B + 'Chilled')
    save(symbol_buff(EMBER, lambda im: im.alpha_composite(bell_shape(18, 20, EMBER, EMBER_OUT), (7, 6)), EMBER_OUT, debuff=True), B + 'Dazed')
    save(symbol_buff(SEA, lambda im: im.alpha_composite(sonic_note().resize((18, 18), 0), (7, 7)), SEA_OUT, debuff=True), B + 'Lulled')
    save(symbol_buff(GOLD, lambda im: sparkle(im, 16, 16, STAR[4], 6), STAR_OUT, debuff=True), B + 'BountyMark')
    save(symbol_buff(NIGHT, lambda im: im.alpha_composite(star_point(), (8, 8)), STAR_OUT, debuff=True), B + 'StarlaceTag')
    save(symbol_buff(ramp('5a1020', '9a2040', 'c83060'), lambda im: (ellipse(im, (8, 10, 16, 18), WHITE), ellipse(im, (15, 10, 23, 18), WHITE),
                                                                     poly(im, [(8, 15), (23, 15), (16, 24)], WHITE)), DARK), B + 'HarvestBuff')
    save(symbol_buff(ECHO, lambda im: (line(im, [(7, 16), (24, 16)], ECHO[5], 2), poly(im, [(24, 10), (28, 16), (24, 22)], ECHO[5])), ECHO_OUT), B + 'BlinkBuff')
    save(symbol_buff(GOLD, lambda im: (ellipse(im, (8, 8, 23, 23), GOLD[3]), ellipse(im, (11, 11, 20, 20), GOLD[2])), STAR_OUT), B + 'BountyBuff')
    save(symbol_buff(ICE, lambda im: line(im, [(6, 24), (16, 8), (26, 24)], ICE[5], 2), ICE_OUT), B + 'RicochetBuff')
    save(symbol_buff(SEA, lambda im: poly(im, [(18, 4), (10, 17), (16, 17), (12, 28), (22, 13), (16, 13)], hexc('ffffa0')), SEA_OUT), B + 'StormlinkBuff')

    AR = 'Content/Items/Armor/'
    save(head_frames(ember_helm), AR + 'EmberBronze/EmberBronzeHelm_Head')
    save(head_item(ember_helm), AR + 'EmberBronze/EmberBronzeHelm')
    save(armor_body(EMBER, accent=FIRE[2]), AR + 'EmberBronze/EmberBronzeMail_Body')
    save(item_chest(EMBER, FIRE[2], EMBER_OUT), AR + 'EmberBronze/EmberBronzeMail')
    save(armor_legs(EMBER), AR + 'EmberBronze/EmberBronzeGreaves_Legs')
    save(item_legs(EMBER, FIRE[2], EMBER_OUT), AR + 'EmberBronze/EmberBronzeGreaves')

    save(head_frames(rimeglass_hood), AR + 'Rimeglass/RimeglassHood_Head')
    save(head_item(rimeglass_hood), AR + 'Rimeglass/RimeglassHood')
    save(armor_body(ICE, accent=ICE[5]), AR + 'Rimeglass/RimeglassRobe_Body')
    save(item_chest(ICE, ICE[5], ICE_OUT), AR + 'Rimeglass/RimeglassRobe')
    save(armor_legs(ICE), AR + 'Rimeglass/RimeglassLeggings_Legs')
    save(item_legs(ICE, ICE[5], ICE_OUT), AR + 'Rimeglass/RimeglassLeggings')

    save(head_frames(starfall_visor), AR + 'Starfall/StarfallVisor_Head')
    save(head_item(starfall_visor), AR + 'Starfall/StarfallVisor')
    save(armor_body(ramp('0a0d20', '161c3a', '28325e', 'c09a40', 'f0d070', 'fff4c0'), accent=STAR[4]), AR + 'Starfall/StarfallPlate_Body')
    save(item_chest(NIGHT, STAR[4], STAR_OUT), AR + 'Starfall/StarfallPlate')
    save(armor_legs(ramp('0a0d20', '161c3a', '28325e', '3e4c88', 'c09a40', 'f0d070')), AR + 'Starfall/StarfallGreaves_Legs')
    save(item_legs(NIGHT, STAR[3], STAR_OUT), AR + 'Starfall/StarfallGreaves')
    print('wave 3 sprites generated')


if __name__ == '__main__':
    main()
