"""
Wave 2 textures: three bosses, twenty weapons, three armor sets, five potions and their extras.
Run from anywhere:  python3 tools/sprites/generate_wave2.py
Reuses the helpers and palettes from generate.py.
"""
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403
import generate as g  # noqa: E402
from generate import (save, ramp_pick, sword, staff, gun, bag, shard_proj, orb, ring, trophy, head_frames,  # noqa: E402
                      armor_body, armor_legs, item_chest, item_legs, simple_seed, thorn_proj, buff_icon, trophy_item,
                      WOOD, LEAF, LIFE, ECHO, MIRROR, PINK, GOLD, STEEL, DARK, ECHO_OUT, MIRROR_OUT)

# ------------------------------------------------------------------ palettes
GLOW = ramp('0d1a3a', '1d3a7a', '2f63c4', '5a9cff', 'a8d4ff', 'e8f6ff')
STEM = ramp('3a3640', '6a6470', '9c96a0', 'cfc8cc', 'f0eaea')
SEA = ramp('0a2a3a', '12506a', '1f7f9a', '3fb6c8', '8fe8ee', 'e0ffff')
CORAL = ramp('5a1a26', 'a03444', 'e0665e', 'ffa894', 'ffe0d0')
PARCH = ramp('4a3a26', '7a6446', 'b09a70', 'e0cc9c', 'fff2d4')
INK = ramp('0c0814', '1e1430', '3a2858', '5e4590', '9278cc', 'cdbcff')
GLOW_OUT = hexc('0a1028')
SEA_OUT = hexc('06202a')
INK_OUT = hexc('08050e')
WHITE = (255, 255, 255, 255)


# ------------------------------------------------------------------ helpers
def diag_item(size, origin, length, hw_fn, col_fn, out, extra=None, glow_c=None):
    img = canvas(size, size)
    diag_blade(img, origin, length, hw_fn, col_fn)
    if extra:
        extra(img)
    outline(img, out)
    if glow_c:
        img = glow(img, glow_c, 1, 0.3)
    return img


def book(cover, accent, emblem_fn, out, w=28, h=30):
    img = canvas(w, h)
    rect(img, (3, 3, w - 4, h - 3), cover[2])
    rect(img, (3, 3, 5, h - 3), cover[1])
    rect(img, (w - 4, 5, w - 3, h - 3), hexc('e8e0d0'))
    rect(img, (6, h - 5, w - 4, h - 4), hexc('e8e0d0'))
    shade_by_light(img, cover[:5], (-1, -1))
    for (x, y) in [(w - 6, 3), (w - 6, h - 6), (6, 3)]:
        rect(img, (x, y, x + 2, y + 2), accent)
    emblem_fn(img, w // 2 + 1, h // 2)
    outline(img, out)
    return img


def whip_sheet(handle, body, tip_fn, out):
    """10x92 whip sheet, facing down: handle 0-26, three segment frames (26-42, 42-58, 58-74), tip 74-92."""
    img = canvas(10, 92)
    rect(img, (3, 0, 6, 20), handle[2])
    rect(img, (3, 0, 4, 20), handle[3])
    rect(img, (2, 20, 7, 23), handle[1])
    rect(img, (4, 23, 5, 25), body[2])
    for top in (26, 42, 58):
        rect(img, (4, top, 5, top + 15), body[2])
        put(img, 4, top + 2, body[3])
        put(img, 5, top + 9, body[1])
    tip_fn(img, 74)
    outline(img, out)
    return img


def whip_icon(handle, body, tipc, out):
    img = canvas(30, 30)
    # coiled whip: handle bottom-left, loops of cord
    for t in range(0, 300):
        a = t / 300 * math.tau * 1.6
        r = 9 - t / 300 * 4
        x = 17 + math.cos(a) * r
        y = 12 + math.sin(a) * r * 0.8
        put(img, round(x), round(y), body[2] if t % 9 else body[3])
    poly(img, [(2, 27), (4, 29), (12, 20), (10, 18)], handle[2])
    line(img, [(3, 27), (10, 20)], handle[3])
    put(img, 22, 4, tipc)
    put(img, 23, 3, tipc)
    outline(img, out)
    return img


def potion(liquid):
    img = canvas(20, 28)
    # bottle
    rect(img, (7, 2, 12, 4), hexc('b08850'))  # cork
    rect(img, (8, 5, 11, 9), hexc('c8dce8'))  # neck
    ellipse(img, (2, 9, 17, 26), hexc('c8dce8'))
    ellipse(img, (3, 13, 16, 25), liquid[1])
    ellipse(img, (4, 14, 13, 22), liquid[0])
    put(img, 5, 12, WHITE)
    put(img, 5, 13, WHITE)
    put(img, 6, 11, WHITE)
    outline(img, hexc('1a1a26'))
    return img


def symbol_buff(bg_ramp, draw_fn, out, debuff=False):
    img = canvas(32, 32)
    rect(img, (2, 2, 29, 29), bg_ramp[1] if not debuff else hexc('3a1420'))
    rect(img, (4, 4, 27, 27), bg_ramp[2] if not debuff else hexc('5a2030'))
    draw_fn(img)
    outline(img, out)
    return img


# ------------------------------------------------------------------ materials & summons
def glowcap_fiber():
    img = canvas(22, 22)
    for i in range(5):
        x0 = 4 + i * 3
        for y in range(3, 20):
            x = x0 + math.sin(y * 0.5 + i) * 1.5
            put(img, round(x), y, GLOW[3 + (i % 2)])
    outline(img, GLOW_OUT)
    return glow(img, hexc('5a9cff'), 1, 0.4)


def siren_scale():
    img = canvas(22, 22)
    poly(img, [(11, 1), (20, 9), (17, 19), (11, 21), (5, 19), (2, 9)], SEA[3])
    shade_by_light(img, SEA, (-1, -1))
    for y in (7, 11, 15):
        line(img, [(5, y), (11, y + 3), (17, y)], SEA[4])
    outline(img, SEA_OUT)
    return img


def archive_fragment():
    img = canvas(22, 22)
    poly(img, [(3, 3), (18, 2), (19, 9), (16, 12), (19, 19), (4, 20), (2, 12), (5, 9)], PARCH[3])
    shade_by_light(img, PARCH, (-1, -1))
    for y in (6, 9, 14, 17):
        line(img, [(6, y), (15 - (y % 3), y)], INK[2])
    put(img, 14, 15, INK[4])
    outline(img, hexc('2a1e10'))
    return img


def spore_bulb():
    img = canvas(24, 24)
    ellipse(img, (3, 6, 20, 22), GLOW[3])
    shade_by_light(img, GLOW, (-1, -1))
    for (x, y) in [(8, 10), (14, 12), (10, 17), (16, 18)]:
        ellipse(img, (x - 1, y - 1, x + 1, y + 1), GLOW[5])
    rect(img, (10, 2, 13, 6), STEM[2])
    outline(img, GLOW_OUT)
    return glow(img, hexc('5a9cff'), 1, 0.4)


def siren_conch():
    img = canvas(24, 24)
    poly(img, [(3, 18), (8, 4), (20, 6), (22, 14), (13, 21)], CORAL[3])
    shade_by_light(img, CORAL, (-1, -1))
    for i in range(4):
        line(img, [(7 + i * 3, 6 + i), (6 + i * 3, 17 - i)], CORAL[1])
    ellipse(img, (2, 16, 7, 21), CORAL[4])
    put(img, 4, 18, CORAL[0])
    outline(img, hexc('2a0a12'))
    return img


def forbidden_index():
    def emblem(img, cx, cy):
        ellipse(img, (cx - 5, cy - 5, cx + 5, cy + 5), INK[5])
        ellipse(img, (cx - 3, cy - 3, cx + 3, cy + 3), INK[1])
        put(img, cx, cy, PINK[3])
    return book(INK, GOLD[2], emblem, INK_OUT, 24, 26)


# ------------------------------------------------------------------ weapons
def thornpike_item():
    def hw(u):
        if u < 28:
            return 1.2
        t = (u - 28) / 9
        return 5 * (1 - abs(t - 0.35) / 0.65) if t <= 1 else -1

    def col(u, v):
        if u < 28:
            return ramp_pick(WOOD, 0.55 - v * 0.3) if int(u) % 6 else LEAF[2]
        return ramp_pick(LEAF[1:], 0.55 - v * 0.12)
    return diag_item(40, (3, 36), 37, hw, col, DARK)


def thornpike_proj():
    # projectiles point top-left: flip the item horizontally... the item points top-right
    from PIL import ImageOps
    item = thornpike_item()
    big = canvas(54, 54)
    big.alpha_composite(item, (14, 14))
    return ImageOps.mirror(big)


def mycelium_item():
    img = canvas(24, 24)
    ellipse(img, (2, 2, 21, 21), GLOW[3])
    shade_by_light(img, GLOW, (-1, -1))
    ellipse(img, (8, 8, 15, 15), STEM[3])
    for (x, y) in [(6, 5), (16, 6), (5, 15), (17, 16)]:
        put(img, x, y, GLOW[5])
    outline(img, GLOW_OUT)
    return img


def mycelium_yoyo():
    img = canvas(16, 16)
    ellipse(img, (1, 1, 14, 14), GLOW[3])
    shade_by_light(img, GLOW, (-1, -1))
    ellipse(img, (5, 5, 10, 10), STEM[3])
    put(img, 4, 4, GLOW[5])
    outline(img, GLOW_OUT)
    return img


def tidebreaker():
    def fuller(u):
        return SEA[5] if int(u) % 5 < 2 else SEA[4]

    def extra(img):
        # wave curls on the back edge
        ox, oy = 4, 48
        for u in (18, 26, 34):
            put(img, ox + u - 6, oy - u - 2, SEA[5])
            put(img, ox + u - 5, oy - u - 3, SEA[4])
    return sword(52, (4, 48), 9, 10, 10, 46, 6.5, SEA[1:], CORAL[:4], CORAL, SEA_OUT, edge_ramp=SEA[3:], fuller=fuller,
                 extra=extra)


def lexicon_glaive():
    img = canvas(30, 30)
    c = 14.5
    for i in range(4):
        a = i * math.pi / 2
        tip = (c + math.cos(a) * 14, c + math.sin(a) * 14)
        l = (c + math.cos(a + 0.6) * 6, c + math.sin(a + 0.6) * 6)
        r = (c + math.cos(a - 0.3) * 5, c + math.sin(a - 0.3) * 5)
        poly(img, [tip, l, (c, c), r], PARCH[3] if i % 2 else PARCH[2])
    shade_by_light(img, PARCH, (-1, -1))
    ellipse(img, (10, 10, 19, 19), INK[2])
    ellipse(img, (12, 12, 17, 17), GOLD[3])
    put(img, 14, 14, INK[1])
    outline(img, hexc('2a1e10'))
    return img


def reverb_hammer():
    def hw(u):
        if u < 36:
            return 2
        if u <= 51:
            return 13
        return -1

    def col(u, v):
        if u < 36:
            return ramp_pick(STEEL, 0.6 - v * 0.2) if int(u) % 8 else GOLD[2]
        # hammer head: echo crystal with rings
        t = 0.55 - v * 0.04
        if abs(v) < 3 and 40 < u < 48:
            return ECHO[5]
        if int(abs(v)) % 6 == 4:
            return ECHO[1]
        return ramp_pick(ECHO[1:], t)
    return diag_item(60, (4, 56), 50, hw, col, ECHO_OUT, glow_c=hexc('a68cff'))


def acorn_slingshot():
    img = canvas(24, 28)
    line(img, [(12, 27), (12, 15)], WOOD[3], 3)
    line(img, [(12, 15), (5, 3)], WOOD[3], 3)
    line(img, [(12, 15), (19, 3)], WOOD[3], 3)
    shade_by_light(img, WOOD, (-1, -1))
    line(img, [(5, 4), (12, 9), (19, 4)], hexc('c8a070'))
    ellipse(img, (10, 7, 14, 11), WOOD[4])
    put(img, 11, 7, LEAF[3])
    outline(img, DARK)
    return img


def shroomshot():
    img = gun(46, 20, STEM, GLOW, GLOW_OUT, 18)
    ellipse(img, (14, 0, 30, 7), GLOW[3])
    ellipse(img, (16, 1, 20, 3), GLOW[5])
    put(img, 25, 3, GLOW[5])
    return img


def bow(height, limb_ramp, string_c, out, deco=None):
    w = 22
    img = canvas(w, height)
    mid = height / 2
    for y in range(2, height - 2):
        t = (y - mid) / (mid - 2)
        x = int(round(14 - 11 * math.cos(t * math.pi / 2) ** 0.8))
        for k in range(3):
            put(img, x + k - 1, y, limb_ramp[min(len(limb_ramp) - 1, 2 + k)] if k < 2 else limb_ramp[1])
    for y in range(3, height - 3):
        put(img, 17, y, string_c)
    if deco:
        deco(img)
    outline(img, out)
    # Mirror so the limb is on the right and the string on the left, like vanilla bows.
    from PIL import ImageOps
    return ImageOps.mirror(img)


def sirens_call():
    def deco(img):
        ellipse(img, (2, 18, 8, 25), CORAL[3])
        put(img, 4, 21, CORAL[1])
        for (x, y) in [(15, 1), (16, 2), (15, 42), (16, 41)]:
            put(img, x, y, SEA[5])
    return bow(44, SEA, hexc('e0ffff'), SEA_OUT, deco)


def encore_bow():
    def deco(img):
        ellipse(img, (1, 23, 8, 31), GOLD[3])
        put(img, 4, 26, ECHO[5])
        for y in (8, 46):
            put(img, 12, y, ECHO[5])
            put(img, 13, y + 1, ECHO[4])
    return glow(bow(54, ECHO, hexc('efe8ff'), ECHO_OUT, deco), hexc('a68cff'), 1, 0.3)


def quill_repeater():
    img = canvas(50, 24)
    rect(img, (4, 10, 40, 14), PARCH[2])  # stock
    poly(img, [(4, 10), (12, 10), (12, 18), (6, 18)], PARCH[1])
    shade_by_light(img, PARCH, (-1, -1))
    # bow limbs at the front
    line(img, [(38, 12), (44, 2)], INK[3], 2)
    line(img, [(38, 12), (44, 22)], INK[3], 2)
    line(img, [(44, 2), (34, 12), (44, 22)], hexc('e0d8f0'))
    # a quill loaded on top
    line(img, [(16, 8), (46, 8)], INK[4])
    poly(img, [(14, 5), (20, 8), (14, 11)], hexc('f0f0f0'))
    put(img, 47, 8, INK[5])
    outline(img, INK_OUT)
    return img


def verdant_wand():
    def head(img, x, y):
        poly(img, [(x - 1, y - 8), (x + 5, y - 3), (x + 1, y + 2), (x - 4, y - 2)], LEAF[3])
        line(img, [(x - 2, y + 1), (x + 3, y - 6)], LEAF[1])
        put(img, x + 2, y - 5, LEAF[4])
        put(img, x - 2, y - 4, LIFE[2])
    return staff(32, WOOD, head, DARK, head_glow=hexc('8ef25a'))


def spore_wand():
    def head(img, x, y):
        ellipse(img, (x - 7, y - 7, x + 4, y + 1), GLOW[3])
        ellipse(img, (x - 6, y - 6, x - 2, y - 3), GLOW[5])
        rect(img, (x - 2, y, x, y + 3), STEM[3])
        put(img, x + 1, y - 4, GLOW[5])
    return staff(36, STEM, head, GLOW_OUT, head_glow=hexc('5a9cff'))


def last_word():
    def head(img, x, y):
        ellipse(img, (x - 9, y - 9, x + 6, y + 6), GOLD[2])
        ellipse(img, (x - 7, y - 7, x + 4, y + 4), INK[1])
        # a single glyph inside
        line(img, [(x - 4, y - 4), (x + 1, y + 1)], MIRROR[5])
        line(img, [(x - 4, y + 1), (x + 1, y - 4)], PINK[3])
        put(img, x - 2, y - 2, WHITE)
    return staff(48, STEEL, head, MIRROR_OUT, head_glow=hexc('d2dbff'))


def tidal_hymn():
    def emblem(img, cx, cy):
        ellipse(img, (cx - 5, cy - 6, cx + 5, cy + 4), SEA[4])
        ellipse(img, (cx - 3, cy - 4, cx + 3, cy + 2), SEA[2])
        put(img, cx - 2, cy - 4, WHITE)
        line(img, [(cx - 6, cy + 6), (cx - 3, cy + 4), (cx, cy + 6), (cx + 3, cy + 4), (cx + 6, cy + 6)], SEA[5])
    return book(SEA, CORAL[3], emblem, SEA_OUT)


def unfinished_manuscript():
    img = canvas(28, 32)
    # an open book, pages fluttering
    poly(img, [(1, 10), (13, 8), (13, 28), (1, 30)], PARCH[3])
    poly(img, [(14, 8), (26, 10), (26, 30), (14, 28)], PARCH[4])
    rect(img, (13, 8, 14, 28), INK[2])
    for y in range(13, 27, 3):
        line(img, [(3, y), (11, y - 1)], INK[2])
        if y < 20:
            line(img, [(16, y - 1), (24, y)], INK[2])
    # loose pages above
    poly(img, [(6, 1), (13, 3), (11, 8), (4, 6)], PARCH[4])
    poly(img, [(17, 0), (24, 2), (22, 7), (15, 5)], PARCH[3])
    outline(img, hexc('2a1e10'))
    return img


def glowcap_staff():
    def head(img, x, y):
        ellipse(img, (x - 6, y - 9, x + 6, y - 1), GLOW[3])
        ellipse(img, (x - 4, y - 8, x - 1, y - 5), GLOW[5])
        rect(img, (x - 1, y - 1, x + 1, y + 2), STEM[3])
        put(img, x - 2, y - 4, WHITE)
        put(img, x + 2, y - 4, WHITE)
    return staff(36, WOOD, head, GLOW_OUT, head_glow=hexc('5a9cff'))


def coral_staff():
    def head(img, x, y):
        line(img, [(x - 1, y + 2), (x - 1, y - 9)], CORAL[2], 2)
        line(img, [(x - 1, y - 3), (x - 6, y - 8)], CORAL[3], 2)
        line(img, [(x - 1, y - 5), (x + 4, y - 10)], CORAL[3], 2)
        put(img, x - 6, y - 9, CORAL[4])
        put(img, x + 4, y - 11, CORAL[4])
        put(img, x - 1, y - 10, CORAL[4])
    return staff(36, SEA, head, hexc('2a0a12'))


def conductors_baton():
    img = canvas(36, 36)

    def hw(u):
        if u < 4:
            return 2.5
        return 1 if u < 34 else -1

    def col(u, v):
        if u < 4:
            return GOLD[2]
        return ramp_pick(ramp('c8c0d8', 'efe8ff', 'ffffff'), 0.5 - v * 0.3)
    diag_blade(img, (3, 32), 34, hw, col)
    # floating notes
    for (x, y) in [(22, 6), (28, 12)]:
        ellipse(img, (x - 2, y, x + 1, y + 2), ECHO[4])
        line(img, [(x + 1, y + 1), (x + 1, y - 5)], ECHO[4])
    outline(img, ECHO_OUT)
    return glow(img, hexc('c8b0ff'), 1, 0.3)


def briar_whip_sheet():
    def tip(img, top):
        poly(img, [(4, top), (7, top + 6), (5, top + 17), (2, top + 6)], LEAF[3])
        put(img, 4, top + 4, LEAF[4])
    return whip_sheet(WOOD, LEAF, tip, DARK)


def erratum_sheet():
    def tip(img, top):
        poly(img, [(4, top), (8, top + 8), (4, top + 17), (1, top + 8)], INK[4])
        put(img, 4, top + 6, PINK[3])
        put(img, 4, top + 9, INK[5])
    return whip_sheet(PARCH, INK, tip, INK_OUT)


# ------------------------------------------------------------------ friendly projectiles
def acorn_shot():
    img = canvas(12, 12)
    ellipse(img, (2, 3, 9, 11), WOOD[4])
    shade_by_light(img, WOOD, (-1, -1))
    ellipse(img, (1, 1, 10, 5), WOOD[2])
    outline(img, DARK)
    return img


def leaf(r, out):
    img = canvas(12, 14)
    poly(img, [(6, 0), (11, 6), (6, 13), (1, 6)], r[3])
    line(img, [(6, 1), (6, 12)], r[1])
    outline(img, out)
    return img


def spore_cloud():
    frames = []
    rnd = random.Random(3)
    for f in range(3):
        img = canvas(40, 40)
        for i in range(7):
            a = i / 7 * math.tau + f * 0.4
            r = 9 + rnd.random() * 4
            x = 20 + math.cos(a) * 8
            y = 20 + math.sin(a) * 8
            ellipse(img, (x - r, y - r, x + r, y + r), with_alpha(GLOW[3], 170))
        ellipse(img, (12, 12, 28, 28), with_alpha(GLOW[4], 200))
        for i in range(6):
            x = 8 + rnd.random() * 24
            y = 8 + rnd.random() * 24
            put(img, x, y, GLOW[5])
        frames.append(img)
    return sheet(frames)


def sonic_ring_tex():
    size = 128
    img = canvas(size, size)
    c = (size - 1) / 2
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c)
            if c - 5 <= d <= c - 1:
                a = 255 - int(abs(d - (c - 3)) * 90)
                put(img, x, y, (255, 255, 255, max(0, a)))
            elif c - 11 <= d < c - 5:
                put(img, x, y, (255, 255, 255, int(60 * (d - (c - 11)) / 6)))
    return img


def water_lance():
    img = canvas(14, 40)
    poly(img, [(7, 0), (12, 12), (10, 39), (4, 39), (2, 12)], SEA[3])
    shade_by_light(img, SEA, (-1, 0))
    line(img, [(7, 2), (7, 36)], SEA[5])
    outline(img, SEA_OUT)
    return img


def bubble(size):
    img = canvas(size, size)
    c = (size - 1) / 2
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c)
            if d <= c:
                edge = d / c
                a = int(40 + 200 * edge ** 4)
                put(img, x, y, (170, 230, 255, min(255, a)))
    put(img, round(c - c * 0.4), round(c - c * 0.4), WHITE)
    put(img, round(c - c * 0.4) + 1, round(c - c * 0.4), WHITE)
    return img


def water_wave():
    img = canvas(34, 40)
    cx, cy = -6, 20
    for y in range(40):
        for x in range(34):
            d = math.hypot(x - cx, y - cy)
            ang = math.atan2(y - cy, x - cx)
            frac = (ang + math.pi / 2.4) / (math.pi / 1.2)
            if not 0 <= frac <= 1:
                continue
            thick = 1 + 7 * math.sin(frac * math.pi)
            if 36 - thick <= d <= 36:
                t = (d - (36 - thick)) / max(1, thick)
                put(img, x, y, ramp_pick(SEA[2:], t))
    outline(img, SEA_OUT)
    return img


def page(w=12, h=16, r=PARCH):
    img = canvas(w, h)
    rect(img, (1, 1, w - 2, h - 2), r[3])
    for y in range(4, h - 3, 3):
        line(img, [(3, y), (w - 4, y)], INK[2])
    poly(img, [(w - 5, 1), (w - 2, 1), (w - 2, 4)], r[2])
    outline(img, hexc('2a1e10'))
    return img


def ink_splash():
    img = canvas(56, 56)
    rnd = random.Random(9)
    ellipse(img, (14, 14, 42, 42), with_alpha(INK[2], 210))
    for i in range(9):
        a = rnd.random() * math.tau
        r = 16 + rnd.random() * 10
        x, y = 28 + math.cos(a) * r, 28 + math.sin(a) * r
        s = 2 + rnd.random() * 4
        ellipse(img, (x - s, y - s, x + s, y + s), with_alpha(INK[3], 220))
    ellipse(img, (22, 22, 30, 30), with_alpha(INK[4], 230))
    return img


def quill():
    img = canvas(10, 30)
    line(img, [(5, 6), (5, 29)], INK[4])
    poly(img, [(5, 0), (6, 6), (4, 6)], INK[1])
    poly(img, [(5, 14), (9, 26), (5, 29), (1, 26)], hexc('f0f0f8'))
    line(img, [(5, 14), (5, 28)], hexc('b8b0c8'))
    outline(img, INK_OUT)
    return img


def magic_circle(size, ring_c, rune_c):
    img = canvas(size, size)
    c = (size - 1) / 2
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c)
            if c - 3 <= d <= c - 1 or c * 0.62 - 1 <= d <= c * 0.62 + 1:
                put(img, x, y, ring_c)
    # runes between the rings
    for i in range(12):
        a = i / 12 * math.tau
        r = c * 0.81
        x, y = c + math.cos(a) * r, c + math.sin(a) * r
        line(img, [(x - 2, y - 3), (x + 2, y + 3)], rune_c)
        put(img, round(x + 2), round(y - 2), rune_c)
    # inner star
    pts = []
    for i in range(10):
        a = i / 10 * math.tau - math.pi / 2
        r = c * 0.58 if i % 2 == 0 else c * 0.25
        pts.append((c + math.cos(a) * r, c + math.sin(a) * r))
    for i in range(10):
        line(img, [pts[i], pts[(i + 1) % 10]], rune_c)
    return img


def glowcap_minion():
    frames = []
    for f in range(4):
        img = canvas(24, 24)
        bob = [0, 1, 1, 0][f]
        ellipse(img, (2, 2 + bob, 21, 14 + bob), GLOW[3])
        shade_by_light(img, GLOW, (-1, -1))
        for (x, y) in [(6, 5), (12, 4), (17, 7)]:
            put(img, x, y + bob, GLOW[5])
        rect(img, (8, 13 + bob, 15, 21 + bob), STEM[3])
        put(img, 10, 16 + bob, GLOW_OUT)
        put(img, 13, 16 + bob, GLOW_OUT)
        outline(img, GLOW_OUT)
        frames.append(glow(img, hexc('5a9cff'), 1, 0.3))
    return sheet(frames)


def chorister_minion():
    frames = []
    for f in range(4):
        img = canvas(26, 30)
        sway = [0, 1, 0, -1][f]
        # ghostly robed singer
        poly(img, [(13, 4), (20, 12), (21 + sway, 28), (5 + sway, 28), (6, 12)], with_alpha(ECHO[4], 220))
        ellipse(img, (8, 2, 18, 12), with_alpha(ECHO[5], 240))
        ellipse(img, (11, 6, 15, 10), ECHO[1])  # open mouth, singing
        put(img, 10, 5, ECHO[1])
        put(img, 16, 5, ECHO[1])
        # note above
        nx = 20 + sway
        ellipse(img, (nx - 2, 1, nx + 1, 3), GOLD[3])
        line(img, [(nx + 1, 2), (nx + 1, -2)], GOLD[3])
        outline(img, ECHO_OUT)
        frames.append(img)
    return sheet(frames)


def sonic_note():
    img = canvas(14, 14)
    ellipse(img, (2, 8, 7, 12), ECHO[5])
    line(img, [(7, 10), (7, 1)], ECHO[5])
    line(img, [(7, 1), (11, 3)], ECHO[5])
    line(img, [(7, 2), (11, 4)], ECHO[4])
    outline(img, ECHO_OUT)
    return glow(img, hexc('c8b0ff'), 1, 0.5)


def coral_spire():
    img = canvas(26, 44)
    poly(img, [(4, 43), (8, 30), (18, 30), (22, 43)], STEEL[2])  # rock base
    shade_by_light(img, STEEL, (-1, -1))
    line(img, [(13, 31), (13, 4)], CORAL[2], 3)
    line(img, [(13, 22), (6, 12)], CORAL[3], 2)
    line(img, [(13, 16), (20, 8)], CORAL[3], 2)
    line(img, [(6, 12), (4, 6)], CORAL[3], 2)
    for (x, y) in [(13, 3), (4, 5), (20, 7)]:
        ellipse(img, (x - 2, y - 2, x + 2, y + 2), SEA[4])
    outline(img, hexc('2a0a12'))
    return img


# ------------------------------------------------------------------ hostile projectiles
def spore_mine():
    img = canvas(26, 26)
    ellipse(img, (2, 2, 23, 14), GLOW[3])
    shade_by_light(img, GLOW, (-1, -1))
    rect(img, (9, 13, 16, 23), STEM[2])
    for (x, y) in [(7, 5), (13, 4), (18, 8)]:
        put(img, x, y, GLOW[5])
    outline(img, GLOW_OUT)
    return glow(img, hexc('5a9cff'), 1, 0.4)


def glyph(size, c1, c2):
    img = canvas(size, size)
    c = size // 2
    ellipse(img, (1, 1, size - 2, size - 2), c1)
    ellipse(img, (3, 3, size - 4, size - 4), (0, 0, 0, 0))
    line(img, [(c, 3), (c, size - 4)], c2)
    line(img, [(4, c - 2), (size - 5, c + 2)], c2)
    put(img, c, c, WHITE)
    return img


def white_block():
    img = canvas(16, 16)
    rect(img, (0, 0, 15, 15), WHITE)
    return img


# ------------------------------------------------------------------ bosses
def gloomcap_boss():
    W, H = 124, 118
    frames = []
    rnd = random.Random(11)
    spots = [(rnd.uniform(-44, 44), rnd.uniform(-18, 6), rnd.uniform(3, 6)) for _ in range(9)]
    for f in range(6):
        t = f / 6 * math.tau
        img = canvas(W, H)
        cx = 62
        cy = 50 + round(math.sin(t) * 2)
        # dangling glowing tendrils
        for i, x0 in enumerate(range(36, 92, 9)):
            for k in range(22 + (i % 3) * 6):
                x = x0 + math.sin(k * 0.25 + t + i) * 2
                put(img, x, cy + 40 + k, with_alpha(GLOW[3 + (k // 6) % 2], 230 - k * 6))
        # stem / body with face
        body = canvas(W, H)
        poly(body, [(cx - 18, cy + 10), (cx + 18, cy + 10), (cx + 14, cy + 44), (cx - 14, cy + 44)], STEM[3])
        shade_by_light(body, STEM, (-1, -1))
        for ex in (cx - 8, cx + 8):
            ellipse(body, (ex - 4, cy + 20, ex + 4, cy + 28), GLOW_OUT)
            ellipse(body, (ex - 2, cy + 22, ex + 2, cy + 26), GLOW[5])
        line(body, [(cx - 6, cy + 35), (cx, cy + 33), (cx + 6, cy + 35)], GLOW_OUT)
        img.alpha_composite(body)
        # cap
        cap = canvas(W, H)
        ellipse(cap, (cx - 58, cy - 34, cx + 58, cy + 24), GLOW[3])
        rect(cap, (cx - 60, cy + 6, cx + 60, cy + 26), (0, 0, 0, 0))
        poly(cap, [(cx - 58, cy + 6), (cx + 58, cy + 6), (cx + 48, cy + 14), (cx - 48, cy + 14)], GLOW[2])
        shade_by_light(cap, GLOW, (-1, -1))
        for (sx, sy, r) in spots:
            ellipse(cap, (cx + sx - r, cy + sy - r * 0.7, cx + sx + r, cy + sy + r * 0.7), GLOW[5])
        # gills under the cap
        for x in range(cx - 46, cx + 47, 5):
            line(cap, [(x, cy + 8), (cx + (x - cx) * 0.8, cy + 13)], GLOW[1])
        # crown
        for i in range(5):
            x = cx - 16 + i * 8
            poly(cap, [(x - 4, cy - 30), (x, cy - 42 - (i % 2) * 4), (x + 4, cy - 30)], GOLD[2 + (i % 2)])
        img.alpha_composite(cap)
        outline(img, GLOW_OUT)
        img = glow(img, hexc('5a9cff'), 2, 0.3)
        frames.append(img)
    return sheet(frames)


def gloomcap_head():
    img = canvas(30, 30)
    ellipse(img, (1, 4, 28, 22), GLOW[3])
    rect(img, (0, 16, 29, 22), (0, 0, 0, 0))
    shade_by_light(img, GLOW, (-1, -1))
    rect(img, (10, 15, 19, 27), STEM[3])
    put(img, 12, 19, GLOW_OUT)
    put(img, 17, 19, GLOW_OUT)
    for (x, y) in [(7, 9), (15, 7), (22, 11)]:
        put(img, x, y, GLOW[5])
    outline(img, GLOW_OUT)
    return img


def cantor_boss():
    W, H = 112, 140
    frames = []
    for f in range(6):
        t = f / 6 * math.tau
        img = canvas(W, H)
        cx = 56
        cy = 46 + round(math.sin(t) * 2)
        # tentacles
        for i in range(7):
            x0 = cx - 27 + i * 9
            length = 50 + (i % 3) * 10
            for k in range(length):
                x = x0 + math.sin(k * 0.12 + t + i * 0.8) * (2 + k * 0.08)
                c = SEA[3] if k % 7 else SEA[4]
                put(img, x, cy + 26 + k, with_alpha(c, 240 - k * 2))
                put(img, x + 1, cy + 26 + k, with_alpha(SEA[2], 200 - k * 2))
        # translucent bell
        bell = canvas(W, H)
        ellipse(bell, (cx - 40, cy - 40, cx + 40, cy + 36), with_alpha(SEA[3], 215))
        rect(bell, (cx - 42, cy + 18, cx + 42, cy + 40), (0, 0, 0, 0))
        shade_by_light(bell, SEA, (-1, -1))
        # frilled rim
        for x in range(cx - 40, cx + 41, 6):
            ellipse(bell, (x - 4, cy + 13, x + 4, cy + 22), with_alpha(SEA[4], 220))
        # face of the siren inside the bell
        ellipse(bell, (cx - 14, cy - 14, cx + 14, cy + 14), with_alpha(SEA[5], 230))
        for ex in (cx - 6, cx + 6):
            ellipse(bell, (ex - 2, cy - 4, ex + 2, cy + 1), SEA[0])
            put(bell, ex - 1, cy - 3, CORAL[4])
        # singing mouth
        mo = 2 + (f % 3)
        ellipse(bell, (cx - 3, cy + 5, cx + 3, cy + 5 + mo), SEA[0])
        img.alpha_composite(bell)
        # shell crown
        for i in range(5):
            x = cx - 20 + i * 10
            poly(img, [(x - 6, cy - 34), (x, cy - 50 - (i == 2) * 6), (x + 6, cy - 34)], CORAL[3])
            line(img, [(x, cy - 35), (x, cy - 46 - (i == 2) * 6)], CORAL[1])
        outline(img, SEA_OUT)
        img = glow(img, hexc('6fe0f0'), 2, 0.3)
        frames.append(img)
    return sheet(frames)


def cantor_head():
    img = canvas(30, 30)
    ellipse(img, (3, 4, 26, 24), SEA[3])
    rect(img, (2, 18, 27, 24), (0, 0, 0, 0))
    shade_by_light(img, SEA, (-1, -1))
    for x in (7, 13, 19):
        line(img, [(x + 1, 18), (x + 1, 28)], SEA[4])
    put(img, 11, 11, SEA[0])
    put(img, 18, 11, SEA[0])
    poly(img, [(10, 5), (14, 0), (18, 5)], CORAL[3])
    outline(img, SEA_OUT)
    return img


def archivist_boss():
    W, H = 110, 140
    frames = []
    for f in range(6):
        t = f / 6 * math.tau
        img = canvas(W, H)
        cx = 55
        cy = 60 + round(math.sin(t) * 2)
        # orbiting pages behind
        for i in range(6):
            a = t + i * math.tau / 6
            if math.sin(a) < 0:
                px, py = cx + math.cos(a) * 46, cy + 10 + math.sin(a) * 14
                img.alpha_composite(page(10, 12), (int(px - 5), int(py - 6)))
        # robe
        robe = canvas(W, H)
        poly(robe, [(cx, cy - 46), (cx + 22, cy - 26), (cx + 30, cy + 50), (cx + 12 + round(math.sin(t) * 3), cy + 62),
                    (cx - 12 + round(math.sin(t) * 3), cy + 62), (cx - 30, cy + 50), (cx - 22, cy - 26)], INK[2])
        shade_by_light(robe, INK[:5], (-1, -1))
        # hood opening and eyes
        ellipse(robe, (cx - 13, cy - 36, cx + 13, cy - 12), INK[0])
        blink = f == 4
        for ex in (cx - 5, cx + 5):
            if blink:
                line(robe, [(ex - 2, cy - 24), (ex + 2, cy - 24)], GOLD[3])
            else:
                ellipse(robe, (ex - 2, cy - 26, ex + 2, cy - 22), GOLD[3])
        # gold trim
        line(robe, [(cx - 30, cy + 50), (cx + 30, cy + 50)], GOLD[2])
        line(robe, [(cx, cy - 12), (cx, cy + 48)], GOLD[1])
        img.alpha_composite(robe)
        # open book held in front
        bx, by = cx, cy + 10
        poly(img, [(bx - 22, by - 4), (bx, by), (bx, by + 14), (bx - 22, by + 10)], PARCH[3])
        poly(img, [(bx, by), (bx + 22, by - 4), (bx + 22, by + 10), (bx, by + 14)], PARCH[4])
        for k in range(3):
            line(img, [(bx - 18, by + 1 + k * 3), (bx - 4, by + 3 + k * 3)], INK[3])
            line(img, [(bx + 4, by + 3 + k * 3), (bx + 18, by + 1 + k * 3)], INK[3])
        # hands
        ellipse(img, (bx - 27, by + 2, bx - 21, by + 8), INK[3])
        ellipse(img, (bx + 21, by + 2, bx + 27, by + 8), INK[3])
        # orbiting pages in front
        for i in range(6):
            a = t + i * math.tau / 6
            if math.sin(a) >= 0:
                px, py = cx + math.cos(a) * 46, cy + 10 + math.sin(a) * 14
                img.alpha_composite(page(10, 12), (int(px - 5), int(py - 6)))
        outline(img, INK_OUT)
        img = glow(img, hexc('9278cc'), 2, 0.25)
        frames.append(img)
    return sheet(frames)


def archivist_head():
    img = canvas(30, 30)
    poly(img, [(15, 1), (26, 12), (25, 28), (5, 28), (4, 12)], INK[2])
    shade_by_light(img, INK[:5], (-1, -1))
    ellipse(img, (8, 9, 22, 22), INK[0])
    put(img, 12, 15, GOLD[3])
    put(img, 18, 15, GOLD[3])
    outline(img, INK_OUT)
    return img


# ------------------------------------------------------------------ trophies
def face_gloomcap(img):
    ellipse(img, (8, 10, 40, 30), GLOW[3])
    rect(img, (8, 24, 40, 30), hexc('2e2a3a'))
    rect(img, (19, 24, 29, 38), STEM[3])
    put(img, 21, 29, GLOW_OUT)
    put(img, 26, 29, GLOW_OUT)
    for (x, y) in [(14, 15), (24, 13), (33, 18)]:
        put(img, x, y, GLOW[5])


def face_cantor(img):
    ellipse(img, (11, 9, 37, 31), SEA[3])
    rect(img, (10, 26, 38, 32), hexc('2e2a3a'))
    for x in (15, 21, 27, 33):
        line(img, [(x, 27), (x, 39)], SEA[4])
    put(img, 20, 18, SEA[0])
    put(img, 28, 18, SEA[0])
    poly(img, [(19, 10), (24, 5), (29, 10)], CORAL[3])


def face_archivist(img):
    poly(img, [(24, 8), (36, 20), (36, 40), (12, 40), (12, 20)], INK[2])
    ellipse(img, (16, 16, 32, 30), INK[0])
    put(img, 20, 23, GOLD[3])
    put(img, 28, 23, GOLD[3])


# ------------------------------------------------------------------ armor heads
def sporeweave_head(img, oy):
    # a wide mushroom-cap hood
    ellipse(img, (6, 7 + oy, 34, 22 + oy), GLOW[3])
    rect(img, (6, 17 + oy, 34, 22 + oy), (0, 0, 0, 0))
    poly(img, [(6, 17 + oy), (34, 17 + oy), (30, 20 + oy), (10, 20 + oy)], GLOW[2])
    shade_by_light(img, GLOW, (-1, -1))
    for (x, y) in [(12, 11), (20, 9), (27, 12)]:
        put(img, x, y + oy, GLOW[5])
    rect(img, (12, 20 + oy, 15, 28 + oy), STEM[2])  # hood drape at the back
    outline(img, GLOW_OUT)


def tidecaller_head(img, oy):
    ellipse(img, (10, 9 + oy, 30, 30 + oy), SEA[3])
    shade_by_light(img, SEA, (-1, -1))
    rect(img, (20, 17 + oy, 30, 20 + oy), SEA[0])
    put(img, 25, 18 + oy, SEA[5])
    # fin crest
    poly(img, [(12, 10 + oy), (14, 2 + oy), (22, 9 + oy)], CORAL[3])
    line(img, [(14, 4 + oy), (16, 9 + oy)], CORAL[1])
    outline(img, SEA_OUT)


def scrivener_head(img, oy):
    poly(img, [(19, 5 + oy), (30, 14 + oy), (30, 30 + oy), (9, 30 + oy), (9, 14 + oy)], INK[2])
    shade_by_light(img, INK[:5], (-1, -1))
    ellipse(img, (18, 14 + oy, 30, 27 + oy), INK[0])
    put(img, 24, 19 + oy, GOLD[3])
    put(img, 27, 19 + oy, GOLD[3])
    line(img, [(9, 29 + oy), (30, 29 + oy)], GOLD[2])
    outline(img, INK_OUT)


def head_item(fn):
    f = canvas(40, 56)
    fn(f, 0)
    return f.crop(f.getbbox())


# ------------------------------------------------------------------ main
def main():
    W = 'Content/Items/Weapons/'
    save(thornpike_item(), W + 'Melee/Thornpike')
    save(mycelium_item(), W + 'Melee/Mycelium')
    save(tidebreaker(), W + 'Melee/Tidebreaker')
    save(lexicon_glaive(), W + 'Melee/LexiconGlaive')
    save(reverb_hammer(), W + 'Melee/ReverbHammer')
    save(acorn_slingshot(), W + 'Ranged/AcornSlingshot')
    save(shroomshot(), W + 'Ranged/Shroomshot')
    save(sirens_call(), W + 'Ranged/SirensCall')
    save(quill_repeater(), W + 'Ranged/QuillRepeater')
    save(encore_bow(), W + 'Ranged/Encore')
    save(verdant_wand(), W + 'Magic/VerdantWand')
    save(spore_wand(), W + 'Magic/SporeWand')
    save(tidal_hymn(), W + 'Magic/TidalHymn')
    save(unfinished_manuscript(), W + 'Magic/UnfinishedManuscript')
    save(last_word(), W + 'Magic/LastWord')
    save(whip_icon(WOOD, LEAF, LEAF[4], DARK), W + 'Summon/BriarWhip')
    save(glowcap_staff(), W + 'Summon/GlowcapStaff')
    save(coral_staff(), W + 'Summon/CoralSpireStaff')
    save(whip_icon(PARCH, INK, PINK[3], INK_OUT), W + 'Summon/Erratum')
    save(conductors_baton(), W + 'Summon/ConductorsBaton')

    M = 'Content/Items/Materials/'
    save(glowcap_fiber(), M + 'GlowcapFiber')
    save(siren_scale(), M + 'SirenScale')
    save(archive_fragment(), M + 'ArchiveFragment')
    C = 'Content/Items/Consumables/'
    save(spore_bulb(), C + 'LuminousSporeBulb')
    save(siren_conch(), C + 'SirenConch')
    save(forbidden_index(), C + 'ForbiddenIndex')
    save(bag(GLOW, STEM[3], GLOW[5], GLOW_OUT), C + 'GloomcapBag')
    save(bag(SEA, CORAL[3], CORAL[4], SEA_OUT), C + 'CantorBag')
    save(bag(INK, GOLD[2], GOLD[3], INK_OUT), C + 'ArchivistBag')
    save(potion(ramp('3a8ad8', '78c8ff')), C + 'EcholocationPotion')
    save(potion(ramp('6a4a28', 'a07a48')), C + 'QuakestepPotion')
    save(potion(ramp('2050c0', '5a9cff')), C + 'SporeburstPotion')
    save(potion(ramp('b8c4e8', 'f4f6ff')), C + 'MirrorglassPotion')
    save(potion(ramp('7040c0', 'c090ff')), C + 'EncorePotion')

    P = 'Content/Projectiles/'
    save(thornpike_proj(), P + 'Friendly/ThornpikeProjectile')
    save(acorn_shot(), P + 'Friendly/AcornShot')
    save(leaf(LEAF, DARK), P + 'Friendly/VerdantLeaf')
    save(mycelium_yoyo(), P + 'Friendly/MyceliumYoyo')
    save(shard_proj(8, 14, GLOW, GLOW_OUT, accent=GLOW[5], glow_c=hexc('5a9cff')), P + 'Friendly/SporeRound')
    save(water_wave(), P + 'Friendly/WaterWave')
    save(shard_proj(10, 26, SEA, SEA_OUT, accent=SEA[5], glow_c=hexc('6fe0f0')), P + 'Friendly/SonicArrow')
    save(simple_seed(8, 8, SEA, SEA_OUT), P + 'Friendly/WaterDroplet')
    save(coral_spire(), P + 'Friendly/CoralSpire')
    save(orb(10, SEA, SEA_OUT), P + 'Friendly/SentryWaterBolt')
    save(lexicon_glaive(), P + 'Friendly/LexiconGlaiveProjectile')
    save(quill(), P + 'Friendly/InkQuill')
    save(ink_splash(), P + 'Friendly/InkSplash')
    save(page(), P + 'Friendly/ManuscriptPage')
    save(briar_whip_sheet(), P + 'Friendly/BriarWhipProjectile')
    save(erratum_sheet(), P + 'Friendly/ErratumProjectile')
    save(glowcap_minion(), P + 'Friendly/GlowcapMinion')
    save(chorister_minion(), P + 'Friendly/ChoristerMinion')
    save(sonic_note(), P + 'Friendly/SonicNote')
    save(shard_proj(10, 24, ECHO, ECHO_OUT, accent=ECHO[5], glow_c=hexc('a68cff')), P + 'Friendly/EchoArrow')
    save(magic_circle(96, (235, 230, 255, 255), (255, 200, 240, 255)), P + 'Friendly/LastWordGlyph')

    save(spore_cloud(), P + 'Hostile/SporeCloud')
    save(orb(10, GLOW, GLOW_OUT, hexc('5a9cff')), P + 'Hostile/SporeBullet')
    save(shard_proj(12, 18, GLOW, GLOW_OUT, accent=GLOW[5], glow_c=hexc('5a9cff')), P + 'Hostile/MyceliumBolt')
    save(spore_mine(), P + 'Hostile/SporeMine')
    save(sonic_ring_tex(), P + 'Hostile/SonicRing')
    save(water_lance(), P + 'Hostile/WaterLance')
    save(bubble(20), P + 'Hostile/HostileBubble')
    save(page(14, 18), P + 'Hostile/FlyingPage')
    save(glyph(18, INK[4], INK[5]), P + 'Hostile/InkGlyph')
    save(white_block(), P + 'Hostile/InkLine')

    N = 'Content/NPCs/'
    save(gloomcap_boss(), N + 'Gloomcap/GloomcapSovereign')
    save(gloomcap_head(), N + 'Gloomcap/GloomcapSovereign_Head_Boss')
    save(cantor_boss(), N + 'Cantor/CantorOfTheDeep')
    save(cantor_head(), N + 'Cantor/CantorOfTheDeep_Head_Boss')
    save(archivist_boss(), N + 'Archivist/Archivist')
    save(archivist_head(), N + 'Archivist/Archivist_Head_Boss')

    for name, face in [('Gloomcap', face_gloomcap), ('Cantor', face_cantor), ('Archivist', face_archivist)]:
        t = trophy(face)
        save(t, f'Content/Tiles/{name}Trophy')
        save(trophy_item(t), f'Content/Items/Placeable/{name}TrophyItem')

    B = 'Content/Buffs/'
    save(buff_icon(glowcap_minion().crop((0, 0, 24, 24))), B + 'GlowcapBuff')
    save(buff_icon(chorister_minion().crop((0, 0, 26, 30))), B + 'ChoristerBuff')
    save(symbol_buff(LEAF, lambda im: leaf_into(im, LEAF), DARK, debuff=True), B + 'BriarTag')
    save(symbol_buff(INK, lambda im: im.alpha_composite(glyph(18, INK[4], PINK[3]), (7, 7)), INK_OUT, debuff=True), B + 'ErratumTag')
    save(symbol_buff(PARCH, lambda im: im.alpha_composite(page(12, 16), (10, 8)), INK_OUT, debuff=True), B + 'Inscribed')
    save(symbol_buff(SEA, rings_into, SEA_OUT, debuff=True), B + 'Echolocated')
    save(symbol_buff(SEA, rings_into, SEA_OUT), B + 'EcholocationBuff')
    save(symbol_buff(WOOD, quake_into, DARK), B + 'QuakestepBuff')
    save(symbol_buff(GLOW, lambda im: im.alpha_composite(spore_cloud().crop((0, 0, 40, 40)).resize((24, 24), 0), (4, 4)), GLOW_OUT), B + 'SporeburstBuff')
    save(symbol_buff(MIRROR, lambda im: im.alpha_composite(g.mirror_shard_minion(), (4, 4)), MIRROR_OUT), B + 'MirrorglassBuff')
    save(symbol_buff(ECHO, lambda im: im.alpha_composite(sonic_note().resize((20, 20), 0), (6, 6)), ECHO_OUT), B + 'EncoreBuff')
    save(symbol_buff(ECHO, lambda im: im.alpha_composite(sonic_note().resize((20, 20), 0), (6, 6)), ECHO_OUT, debuff=True), B + 'EncoreCooldown')

    A = 'Content/Items/Armor/'
    save(head_frames(sporeweave_head), A + 'Sporeweave/SporeweaveHood_Head')
    save(head_item(sporeweave_head), A + 'Sporeweave/SporeweaveHood')
    save(armor_body(ramp('0d1a3a', '1d3a7a', '2f63c4', '5a9cff', 'a8d4ff', 'e8f6ff'), accent=STEM[3]), A + 'Sporeweave/SporeweaveRobe_Body')
    save(item_chest(GLOW, STEM[3], GLOW_OUT), A + 'Sporeweave/SporeweaveRobe')
    save(armor_legs(ramp('3a3640', '6a6470', '9c96a0', '1d3a7a', '2f63c4', '5a9cff')), A + 'Sporeweave/SporeweavePants_Legs')
    save(item_legs(GLOW, STEM[3], GLOW_OUT), A + 'Sporeweave/SporeweavePants')

    save(head_frames(tidecaller_head), A + 'Tidecaller/TidecallerHelm_Head')
    save(head_item(tidecaller_head), A + 'Tidecaller/TidecallerHelm')
    save(armor_body(SEA, accent=CORAL[3]), A + 'Tidecaller/TidecallerBreastplate_Body')
    save(item_chest(SEA, CORAL[3], SEA_OUT), A + 'Tidecaller/TidecallerBreastplate')
    save(armor_legs(ramp('0a2a3a', '12506a', '1f7f9a', '3fb6c8', 'a03444', 'e0665e')), A + 'Tidecaller/TidecallerGreaves_Legs')
    save(item_legs(SEA, CORAL[3], SEA_OUT), A + 'Tidecaller/TidecallerGreaves')

    save(head_frames(scrivener_head), A + 'Scrivener/ScrivenerHood_Head')
    save(head_item(scrivener_head), A + 'Scrivener/ScrivenerHood')
    save(armor_body(INK, accent=GOLD[2]), A + 'Scrivener/ScrivenerRobe_Body')
    save(item_chest(INK, GOLD[2], INK_OUT), A + 'Scrivener/ScrivenerRobe')
    save(armor_legs(INK), A + 'Scrivener/ScrivenerLeggings_Legs')
    save(item_legs(INK, GOLD[2], INK_OUT), A + 'Scrivener/ScrivenerLeggings')
    print('wave 2 sprites generated')


def leaf_into(im, r):
    im.alpha_composite(leaf(r, DARK).resize((18, 21), 0), (7, 5))


def rings_into(im):
    for rr in (4, 8, 12):
        for a in range(0, 360, 6):
            x = 16 + math.cos(math.radians(a)) * rr
            y = 16 + math.sin(math.radians(a)) * rr
            put(im, round(x), round(y), SEA[5] if rr != 8 else SEA[4])


def quake_into(im):
    poly(im, [(8, 6), (14, 6), (11, 14), (17, 14), (10, 26), (12, 17), (7, 17)], GOLD[3])
    line(im, [(6, 26), (26, 26)], WOOD[4])
    for x in (18, 22, 25):
        line(im, [(x, 24), (x + 2, 20)], WOOD[4])


if __name__ == '__main__':
    main()
