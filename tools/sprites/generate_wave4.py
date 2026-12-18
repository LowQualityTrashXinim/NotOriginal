"""
Wave 4 textures: Mirage Matriarch, Refractor, The Original, 30 weapons, 3 armor sets, 5 potions, 10 accessories.
Run:  python3 tools/sprites/generate_wave4.py
"""
import colorsys
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403
from generate import (save, ramp_pick, sword, staff, gun, bag, shard_proj, orb, trophy, head_frames,  # noqa: E402
                      armor_body, armor_legs, item_chest, item_legs, simple_seed, buff_icon, trophy_item,
                      WOOD, LEAF, LIFE, ECHO, MIRROR, PINK, GOLD, STEEL, DARK, ECHO_OUT, MIRROR_OUT)
from generate_wave2 import (diag_item, book, whip_sheet, whip_icon, potion, symbol_buff, bow, sonic_note, head_item,  # noqa: E402
                            GLOW, STEM, SEA, CORAL, PARCH, INK, WHITE, GLOW_OUT, SEA_OUT, INK_OUT)
from generate_wave3 import EMBER, FIRE, ICE, STAR, NIGHT, EMBER_OUT, ICE_OUT, STAR_OUT, sparkle, star_point  # noqa: E402

SAND = ramp('3a2a14', '6a4c26', 'a07a44', 'd4b070', 'f0dca8', 'fff6dc')
TURQ = ramp('0e2e34', '1e5a60', '3a9a96', '7ad6cc', 'c8f6f0')
ORIGIN = ramp('2a2a30', '5a5a66', '9a9aa8', 'd0d0dc', 'f4f4fa', 'ffffff')
CHLORO = ramp('103010', '1e5a1e', '3a9a2a', '7ad84a', 'c8ff90')
MECH = ramp('1a1a22', '34343e', '5a5a6a', '8a8a9c', 'c0c0d0')
SAND_OUT = hexc('1e1408')
ORIGIN_OUT = hexc('18181e')


def hue(h, s=0.75, l=0.65, a=255):
    r, g, b = colorsys.hls_to_rgb(h % 1.0, l, s)
    return (int(r * 255), int(g * 255), int(b * 255), a)


def rainbow_ramp(h):
    return [hue(h, 0.6, 0.25), hue(h, 0.7, 0.4), hue(h, 0.75, 0.55), hue(h, 0.8, 0.7), hue(h, 0.8, 0.85)]


def rainbowize(img, strength=0.6, angle=0.6):
    """Tints every opaque pixel with a diagonal rainbow, keeping its brightness."""
    px = img.load()
    w, h = img.size
    for y in range(h):
        for x in range(w):
            p = px[x, y]
            if p[3] == 0:
                continue
            l = (0.3 * p[0] + 0.59 * p[1] + 0.11 * p[2]) / 255
            c = hue((x * math.cos(angle) + y * math.sin(angle)) / (w + h) * 2, 0.8, max(0.2, min(0.9, l)))
            px[x, y] = mix(p, (c[0], c[1], c[2], p[3]), strength)
    return img


# ------------------------------------------------------------------ materials & summons
def mirage_silk():
    img = canvas(22, 22)
    for i in range(4):
        for t in range(18):
            x = 3 + t
            y = 5 + i * 4 + math.sin(t * 0.5 + i) * 2
            put(img, x, y, TURQ[3] if i % 2 else SAND[4])
            put(img, x, y + 1, TURQ[2] if i % 2 else SAND[3])
    outline(img, SAND_OUT)
    return img


def prism_shard():
    img = canvas(20, 24)
    poly(img, [(10, 0), (18, 16), (10, 23), (2, 16)], WHITE)
    shade_by_light(img, ORIGIN, (-1, -1))
    rainbowize(img, 0.55)
    line(img, [(10, 1), (10, 22)], WHITE)
    outline(img, ORIGIN_OUT)
    return glow(img, hexc('f0e0ff'), 1, 0.35)


def origin_fragment():
    img = canvas(22, 22)
    ellipse(img, (2, 2, 19, 19), ORIGIN[4])
    shade_by_light(img, ORIGIN, (-1, -1))
    for i in range(6):
        a = i / 6 * math.tau
        put(img, round(11 + math.cos(a) * 6), round(11 + math.sin(a) * 6), hue(i / 6, 0.9, 0.6))
    put(img, 11, 11, WHITE)
    outline(img, ORIGIN_OUT)
    return glow(img, hexc('ffffff'), 2, 0.35)


def shimmering_scarab():
    img = canvas(22, 22)
    ellipse(img, (4, 5, 17, 19), TURQ[3])
    shade_by_light(img, TURQ, (-1, -1))
    line(img, [(10, 6), (10, 18)], TURQ[0])
    ellipse(img, (7, 1, 14, 6), GOLD[3])
    for (x0, y0, x1, y1) in [(4, 9, 1, 7), (4, 14, 1, 16), (17, 9, 20, 7), (17, 14, 20, 16)]:
        line(img, [(x0, y0), (x1, y1)], SAND[1])
    outline(img, SAND_OUT)
    return glow(img, hexc('7ad6cc'), 1, 0.3)


def prismatic_lens():
    img = canvas(24, 24)
    ellipse(img, (1, 1, 22, 22), GOLD[2])
    ellipse(img, (3, 3, 20, 20), ORIGIN[4])
    shade_by_light(img, ORIGIN, (-1, -1))
    rainbowize(img, 0.5)
    ellipse(img, (6, 6, 10, 10), WHITE)
    outline(img, ORIGIN_OUT)
    return img


def blank_page():
    img = canvas(22, 26)
    rect(img, (2, 2, 19, 23), ORIGIN[5])
    poly(img, [(15, 2), (19, 2), (19, 6)], ORIGIN[3])
    shade_by_light(img, ORIGIN, (-1, -1))
    outline(img, ORIGIN_OUT)
    return glow(img, hexc('ffffff'), 2, 0.4)


# ------------------------------------------------------------------ weapons
def sickle():
    img = canvas(36, 36)
    for a in range(200, 340):
        r = math.radians(a)
        for rr in range(11, 15):
            put(img, round(18 + math.cos(r) * rr), round(20 + math.sin(r) * rr), STEEL[3 if rr < 13 else 4])
    line(img, [(4, 32), (17, 19)], WOOD[3], 3)
    outline(img, DARK)
    return img


def thrown_sickle():
    img = canvas(22, 22)
    for a in range(0, 300):
        r = math.radians(a)
        rr = 8 + (a % 60) / 60 * 2
        put(img, round(11 + math.cos(r) * rr), round(11 + math.sin(r) * rr), STEEL[4])
    ellipse(img, (8, 8, 13, 13), WOOD[3])
    outline(img, DARK)
    return img


def khopesh():
    img = canvas(44, 44)
    line(img, [(4, 40), (14, 30)], SAND[2], 3)
    rect(img, (12, 27, 18, 31), GOLD[2])
    for t in range(0, 40):
        a = t / 40
        x = 15 + a * 20
        y = 28 - a * 18 - math.sin(a * math.pi) * 8
        for k in range(-3, 4):
            c = TURQ[4] if k < -1 else TURQ[3] if k < 2 else TURQ[2]
            put(img, round(x + k * 0.5), round(y + k), c)
    outline(img, SAND_OUT)
    return img


def sand_crescent():
    img = canvas(34, 34)
    cx, cy = -4, 17
    for y in range(34):
        for x in range(34):
            d = math.hypot(x - cx, y - cy)
            ang = math.atan2(y - cy, x - cx)
            frac = (ang + 1.1) / 2.2
            if 0 <= frac <= 1:
                thick = 1 + 6 * math.sin(frac * math.pi)
                if 30 - thick <= d <= 30:
                    put(img, x, y, ramp_pick(SAND[2:], (d - (30 - thick)) / thick))
    outline(img, SAND_OUT)
    return img


def prism_lance_item():
    def hw(u):
        if u < 32:
            return 1.3
        t = (u - 32) / 12
        return 6 * (1 - t) if t <= 1 else -1

    def col(u, v):
        if u < 32:
            return ramp_pick(MECH, 0.6 - v * 0.3) if int(u) % 6 else GOLD[3]
        return hue((u - 32) / 12 + v * 0.05, 0.8, 0.7)
    return diag_item(48, (3, 44), 44, hw, col, ORIGIN_OUT, glow_c=hexc('f0e0ff'))


def prism_lance_proj():
    from PIL import ImageOps
    item = prism_lance_item()
    big = canvas(60, 60)
    big.alpha_composite(item, (12, 12))
    return ImageOps.mirror(big)


def chakram():
    img = canvas(30, 30)
    c = 14.5
    for y in range(30):
        for x in range(30):
            d = math.hypot(x - c, y - c)
            if 7 <= d <= 13:
                ang = math.atan2(y - c, x - c)
                spike = 13 + 2 * max(0, math.cos(ang * 6))
                if d <= min(spike, 14.5):
                    put(img, x, y, ECHO[4] if d < 10 else ECHO[3])
    ellipse(img, (11, 11, 18, 18), ECHO[1])
    outline(img, ECHO_OUT)
    return glow(img, hexc('a68cff'), 1, 0.3)


def overgrowth():
    def extra(img):
        for (x, y) in [(20, 30), (30, 20), (38, 12)]:
            put(img, x + 3, y + 3, LEAF[4])
            put(img, x + 4, y + 2, LEAF[3])
    return sword(56, (4, 52), 9, 10, 10, 50, 7, CHLORO[1:], WOOD[:4], LEAF, DARK, edge_ramp=CHLORO[3:], extra=extra)


def epilogue():
    def fuller(u):
        return GOLD[3] if int(u) % 7 == 0 else ORIGIN[5]
    img = sword(70, (5, 64), 11, 12, 14, 62, 9, ORIGIN[1:], INK[:4], GOLD, ORIGIN_OUT, edge_ramp=ORIGIN[3:], fuller=fuller)
    return glow(img, hexc('fff0dc'), 1, 0.3)


def first_blade():
    img = sword(72, (5, 66), 11, 12, 13, 64, 8, ORIGIN[1:], ORIGIN[:4], ORIGIN, ORIGIN_OUT, edge_ramp=ORIGIN[3:])
    rainbowize(img, 0.35)
    return glow(img, hexc('ffffff'), 2, 0.3)


def sap_flinger():
    img = canvas(26, 26)
    line(img, [(4, 22), (16, 10)], WOOD[3], 3)
    ellipse(img, (14, 3, 24, 13), hexc('e0a030'))
    ellipse(img, (16, 5, 20, 9), hexc('ffd070'))
    outline(img, DARK)
    return img


def mirage_longbow():
    def deco(img):
        ellipse(img, (1, 20, 8, 27), TURQ[3])
        for y in (5, 42):
            put(img, 13, y, GOLD[3])
    return bow(48, SAND, hexc('fff6dc'), SAND_OUT, deco)


def spectrum_repeater():
    img = gun(50, 24, MECH, ORIGIN, ORIGIN_OUT, 20)
    for i in range(3):
        ellipse(img, (16 + i * 6, 2, 20 + i * 6, 6), hue(i / 3, 0.9, 0.6))
    return img


def thunderhead():
    img = gun(56, 26, NIGHT, SEA, STAR_OUT, 20)
    ellipse(img, (14, 0, 34, 10), ORIGIN[3])
    ellipse(img, (18, 2, 26, 8), ORIGIN[4])
    poly(img, [(28, 6), (25, 12), (28, 12), (26, 17)], STAR[4])
    return img


def spiral_shot():
    img = gun(52, 24, CHLORO, GOLD, DARK, 20)
    for x in range(32, 50, 3):
        put(img, x, 7 + (x // 3) % 2 * 3, GOLD[3])
    return img


def crescendo():
    img = gun(60, 26, INK, PINK, INK_OUT, 26)
    for i in range(4):
        ellipse(img, (18 + i * 5, 3 - i // 2, 20 + i * 5, 5 - i // 2), PINK[2 + i % 2])
    return img


def primordial_bow():
    img = bow(60, ORIGIN, WHITE, ORIGIN_OUT)
    rainbowize(img, 0.4, angle=1.4)
    return glow(img, hexc('ffffff'), 1, 0.3)


def dew_wand():
    def head(img, x, y):
        poly(img, [(x - 1, y - 10), (x + 3, y - 3), (x, y + 1), (x - 4, y - 3)], SEA[4])
        put(img, x - 1, y - 4, WHITE)
        poly(img, [(x - 4, y), (x - 9, y - 3), (x - 6, y + 2)], LEAF[3])
    return staff(32, WOOD, head, DARK, head_glow=hexc('8fe8ee'))


def dune_tome():
    def emblem(img, cx, cy):
        for k in range(4):
            line(img, [(cx - 6 + k, cy - 6 + k * 3), (cx + 6 - k, cy - 6 + k * 3)], SAND[4])
        put(img, cx, cy + 6, SAND[5])
    return book(TURQ, GOLD[3], emblem, SAND_OUT)


def refraction_staff():
    def head(img, x, y):
        tri = canvas(16, 16)
        poly(tri, [(8, 0), (15, 14), (1, 14)], WHITE)
        shade_by_light(tri, ORIGIN, (-1, -1))
        rainbowize(tri, 0.6)
        img.alpha_composite(tri, (x - 9, y - 12))
    return staff(40, MECH, head, ORIGIN_OUT, head_glow=hexc('f0e0ff'))


def soul_lantern():
    img = canvas(22, 30)
    line(img, [(11, 0), (11, 4)], STEEL[3])
    rect(img, (5, 4, 16, 6), STEEL[2])
    rect(img, (4, 7, 17, 25), with_alpha(SEA[4], 170))
    rect(img, (5, 26, 16, 28), STEEL[2])
    ellipse(img, (8, 12, 13, 20), SEA[5])
    line(img, [(4, 7), (4, 25)], STEEL[2])
    line(img, [(17, 7), (17, 25)], STEEL[2])
    outline(img, DARK)
    return glow(img, hexc('8fe8ee'), 1, 0.35)


def chain_codex():
    def emblem(img, cx, cy):
        for k in range(3):
            ellipse(img, (cx - 7 + k * 5, cy - 2 - k * 2, cx - 3 + k * 5, cy + 2 - k * 2), SEA[5])
    return book(MECH, SEA[4], emblem, DARK)


def bloom_sceptre():
    def head(img, x, y):
        for i in range(5):
            a = i / 5 * math.tau
            ellipse(img, (x - 2 + math.cos(a) * 5 - 3, y - 4 + math.sin(a) * 5 - 3, x - 2 + math.cos(a) * 5 + 3, y - 4 + math.sin(a) * 5 + 3), PINK[2])
        ellipse(img, (x - 4, y - 6, x, y - 2), GOLD[3])
    return staff(40, CHLORO, head, DARK, head_glow=hexc('ffc2e6'))


def aria():
    def emblem(img, cx, cy):
        note = sonic_note().resize((14, 14), 0)
        img.alpha_composite(note, (cx - 7, cy - 7))
    return book(ramp('3a1030', '6a2050', 'a04080', 'e080c0', 'ffd0f0'), GOLD[3], emblem, INK_OUT, 30, 34)


def codex_of_firsts():
    def emblem(img, cx, cy):
        for i in range(6):
            a = i / 6 * math.tau
            put(img, round(cx + math.cos(a) * 6), round(cy + math.sin(a) * 6), hue(i / 6, 0.9, 0.6))
        ellipse(img, (cx - 2, cy - 2, cx + 2, cy + 2), WHITE)
    return glow(book(ORIGIN, GOLD[3], emblem, ORIGIN_OUT, 30, 34), hexc('ffffff'), 1, 0.3)


def pinecone_staff():
    def head(img, x, y):
        poly(img, [(x - 1, y - 12), (x + 5, y), (x - 7, y)], LEAF[2])
        poly(img, [(x - 1, y - 16), (x + 3, y - 7), (x - 5, y - 7)], LEAF[3])
        ellipse(img, (x - 3, y - 1, x + 1, y + 4), WOOD[2])
    return staff(32, WOOD, head, DARK)


def scarab_staff():
    def head(img, x, y):
        ellipse(img, (x - 6, y - 9, x + 4, y + 1), TURQ[3])
        line(img, [(x - 1, y - 9), (x - 1, y)], TURQ[0])
        ellipse(img, (x - 4, y - 12, x + 2, y - 8), GOLD[3])
    return staff(34, SAND, head, SAND_OUT, head_glow=hexc('7ad6cc'))


def gyro_staff():
    def head(img, x, y):
        ellipse(img, (x - 7, y - 9, x + 5, y + 1), MECH[3])
        ellipse(img, (x - 4, y - 6, x + 2, y - 2), hexc('ff6060'))
        line(img, [(x - 10, y - 4), (x + 8, y - 4)], MECH[4])
    return staff(36, MECH, head, DARK)


def mandrake_staff():
    def head(img, x, y):
        ellipse(img, (x - 6, y - 8, x + 4, y + 2), hexc('c89a6a'))
        put(img, x - 3, y - 4, DARK)
        put(img, x + 1, y - 4, DARK)
        ellipse(img, (x - 2, y - 2, x, y), DARK)
        poly(img, [(x - 1, y - 8), (x - 6, y - 15), (x + 3, y - 14)], LEAF[3])
    return staff(34, CHLORO, head, DARK)


def echo_legion_staff():
    def head(img, x, y):
        poly(img, [(x - 1, y - 14), (x + 5, y - 4), (x - 1, y + 2), (x - 7, y - 4)], ECHO[4])
        rect(img, (x - 3, y - 8, x + 1, y - 6), ECHO[1])
        sparkle(img, x - 1, y - 16, WHITE, 2)
    return staff(40, INK, head, ECHO_OUT, head_glow=hexc('c8b0ff'))


def first_summoning():
    def head(img, x, y):
        ellipse(img, (x - 8, y - 10, x + 6, y + 4), ORIGIN[5])
        for i in range(4):
            a = i / 4 * math.tau
            ellipse(img, (x - 1 + math.cos(a) * 9 - 2, y - 3 + math.sin(a) * 9 - 2, x - 1 + math.cos(a) * 9 + 2, y - 3 + math.sin(a) * 9 + 2),
                    hue(i / 4, 0.9, 0.6))
    return glow(staff(40, ORIGIN, head, ORIGIN_OUT), hexc('ffffff'), 1, 0.3)


def whip_tip_prism(img, top):
    poly(img, [(4, top), (8, top + 9), (4, top + 17), (0, top + 9)], WHITE)
    rainbowize(img, 0.6)


def whip_tip_sun(img, top):
    ellipse(img, (0, top + 3, 9, top + 13), FIRE[3])
    for i in range(6):
        a = i / 6 * math.tau
        put(img, round(4.5 + math.cos(a) * 6), round(top + 8 + math.sin(a) * 6), FIRE[2])


# ------------------------------------------------------------------ projectiles
def frames(fn, n):
    return sheet([fn(i) for i in range(n)])


def sand_lance():
    img = canvas(12, 30)
    poly(img, [(6, 0), (10, 10), (8, 29), (4, 29), (2, 10)], SAND[3])
    shade_by_light(img, SAND, (-1, 0))
    line(img, [(6, 2), (6, 26)], SAND[5])
    outline(img, SAND_OUT)
    return img


def sand_puff():
    img = canvas(26, 26)
    rnd = random.Random(4)
    for i in range(6):
        x, y, r = 13 + rnd.uniform(-6, 6), 13 + rnd.uniform(-6, 6), rnd.uniform(4, 8)
        ellipse(img, (x - r, y - r, x + r, y + r), with_alpha(SAND[3 + i % 2], 190))
    return img


def scarab(i):
    img = canvas(14, 14)
    ellipse(img, (3, 2, 10, 12), TURQ[3])
    line(img, [(6, 2), (6, 12)], TURQ[0])
    leg = 1 if i else -1
    for y in (4, 8):
        put(img, 2, y + leg, SAND[1])
        put(img, 11, y - leg, SAND[1])
    outline(img, SAND_OUT)
    return img


def prism_bolt():
    img = canvas(12, 12)
    poly(img, [(6, 0), (11, 6), (6, 11), (1, 6)], WHITE)
    ellipse(img, (4, 4, 7, 7), WHITE)
    return img


def sap_glob():
    img = canvas(12, 12)
    ellipse(img, (1, 1, 10, 10), hexc('e0a030'))
    ellipse(img, (3, 3, 6, 6), hexc('ffd070'))
    outline(img, hexc('3a2008'))
    return img


def mirage_arrow():
    img = canvas(10, 30)
    rect(img, (4, 6, 5, 27), SAND[3])
    poly(img, [(4, 0), (8, 7), (1, 7)], TURQ[3])
    for (x, y) in [(2, 25), (7, 25), (3, 27), (6, 27)]:
        put(img, x, y, TURQ[4])
    outline(img, SAND_OUT)
    return img


def storm_cloud():
    img = canvas(60, 30)
    for (x, y, r) in [(15, 18, 10), (28, 13, 13), (43, 17, 11), (30, 20, 12)]:
        ellipse(img, (x - r, y - r, x + r, y + r), MECH[3])
    shade_by_light(img, MECH, (-1, -1))
    return img


def lightning():
    img = canvas(10, 40)
    pts = [(5, 0), (2, 12), (7, 18), (3, 30), (6, 39)]
    line(img, pts, hexc('e0f0ff'), 2)
    line(img, pts, WHITE)
    return glow(img, hexc('a0c8ff'), 1, 0.5)


def dew_drop():
    img = canvas(8, 10)
    poly(img, [(4, 0), (7, 6), (4, 9), (1, 6)], SEA[4])
    put(img, 3, 5, WHITE)
    outline(img, SEA_OUT)
    return img


def sand_tornado(i):
    img = canvas(50, 80)
    for y in range(80):
        t = y / 80
        half = 4 + (1 - t) * 20
        off = math.sin(y * 0.15 + i * 2) * 3
        for x in range(int(25 + off - half), int(25 + off + half)):
            band = (y + i * 4) % 8 < 4
            put(img, x, y, with_alpha(SAND[3 if band else 4], 170))
    return img


def soul_lantern_proj():
    img = canvas(20, 26)
    rect(img, (4, 4, 15, 22), with_alpha(SEA[4], 170))
    rect(img, (4, 2, 15, 4), STEEL[2])
    rect(img, (4, 22, 15, 24), STEEL[2])
    ellipse(img, (7, 9, 12, 17), SEA[5])
    outline(img, DARK)
    return glow(img, hexc('8fe8ee'), 1, 0.4)


def petal():
    img = canvas(10, 10)
    ellipse(img, (1, 2, 8, 8), PINK[2])
    put(img, 3, 4, PINK[3])
    outline(img, hexc('3a1030'))
    return img


def bloom_bud():
    img = canvas(22, 22)
    ellipse(img, (5, 3, 16, 18), PINK[2])
    shade_by_light(img, PINK, (-1, -1))
    poly(img, [(11, 18), (4, 21), (8, 14)], LEAF[3])
    poly(img, [(11, 18), (18, 21), (14, 14)], LEAF[3])
    outline(img, hexc('3a1030'))
    return img


def chain_bolt():
    img = canvas(10, 10)
    ellipse(img, (1, 1, 8, 8), SEA[4])
    ellipse(img, (3, 3, 6, 6), WHITE)
    return glow(img, hexc('a0d8ff'), 1, 0.5)


def pine_sentry():
    img = canvas(30, 44)
    rect(img, (13, 30, 17, 43), WOOD[3])
    for k, (w, y) in enumerate([(14, 28), (11, 20), (8, 12), (5, 5)]):
        poly(img, [(15 - w, y + 4), (15, y - 6), (15 + w, y + 4)], LEAF[2 + k % 2])
    for (x, y) in [(10, 26), (20, 18)]:
        ellipse(img, (x - 2, y - 2, x + 2, y + 3), WOOD[2])
    outline(img, DARK)
    return img


def pinecone():
    img = canvas(12, 14)
    ellipse(img, (2, 1, 9, 12), WOOD[3])
    for y in range(3, 12, 3):
        line(img, [(3, y), (8, y)], WOOD[1])
    outline(img, DARK)
    return img


def scarab_minion(i):
    img = canvas(20, 20)
    ellipse(img, (4, 3, 15, 17), TURQ[3])
    shade_by_light(img, TURQ, (-1, -1))
    line(img, [(9, 3), (9, 17)], TURQ[0])
    ellipse(img, (7, 0, 12, 4), GOLD[3])
    leg = 1 if i else -1
    for y in (6, 11, 15):
        put(img, 3, y + leg, SAND[1])
        put(img, 16, y - leg, SAND[1])
    outline(img, SAND_OUT)
    return img


def gyro_drone(i):
    img = canvas(24, 18)
    ellipse(img, (5, 5, 18, 15), MECH[3])
    shade_by_light(img, MECH, (-1, -1))
    ellipse(img, (9, 8, 14, 12), hexc('ff6060'))
    rw = 10 if i else 6
    line(img, [(12 - rw, 3), (12 + rw, 3)], MECH[4])
    line(img, [(12, 3), (12, 5)], MECH[2])
    outline(img, DARK)
    return img


def mandrake():
    img = canvas(26, 34)
    ellipse(img, (5, 12, 20, 32), hexc('c89a6a'))
    shade_by_light(img, ramp('5a3a20', '8a6038', 'c89a6a', 'e8c090'), (-1, -1))
    put(img, 9, 19, DARK)
    put(img, 15, 19, DARK)
    ellipse(img, (10, 23, 14, 28), DARK)
    for (a, b, c) in [((12, 12), (5, 2), (10, 10)), ((13, 12), (20, 1), (15, 10)), ((12, 11), (12, 0), (14, 9))]:
        poly(img, [a, b, c], LEAF[3])
    outline(img, DARK)
    return img


def echo_knight():
    img = canvas(24, 34)
    poly(img, [(12, 2), (19, 10), (19, 26), (12, 33), (5, 26), (5, 10)], with_alpha(ECHO[4], 220))
    shade_by_light(img, ECHO, (-1, -1))
    rect(img, (8, 9, 16, 11), ECHO[1])
    line(img, [(20, 12), (23, 3)], MIRROR[5], 2)
    outline(img, ECHO_OUT)
    return glow(img, hexc('c8b0ff'), 1, 0.3)


def origin_minion():
    forms = []
    cols = [LEAF, GLOW, MIRROR, ECHO]
    for i in range(4):
        img = canvas(26, 26)
        ellipse(img, (3, 3, 22, 22), cols[i][3])
        shade_by_light(img, cols[i], (-1, -1))
        ellipse(img, (9, 9, 16, 16), WHITE)
        outline(img, ORIGIN_OUT)
        forms.append(glow(img, hexc('ffffff'), 1, 0.3))
    return sheet(forms)


def ant(i):
    img = canvas(12, 8)
    for x, r in [(2, 2), (6, 2), (9, 2)]:
        ellipse(img, (x - r, 2, x + r, 6), hexc('5a2a14'))
    leg = 1 if i else 0
    for x in (3, 6, 8):
        put(img, x + leg, 7, hexc('3a1a08'))
    return img


def afterimage():
    img = canvas(20, 42)
    ellipse(img, (5, 2, 15, 12), with_alpha(ECHO[5], 200))
    poly(img, [(4, 13), (16, 13), (17, 30), (3, 30)], with_alpha(ECHO[4], 200))
    rect(img, (5, 30, 8, 41), with_alpha(ECHO[4], 200))
    rect(img, (12, 30, 15, 41), with_alpha(ECHO[4], 200))
    return img


# ------------------------------------------------------------------ bosses
def matriarch_boss():
    W, H = 84, 112
    out = []
    for f in range(4):
        t = f / 4 * math.tau
        img = canvas(W, H)
        cx = 42
        sway = round(math.sin(t) * 2)
        body = canvas(W, H)
        # robe
        poly(body, [(cx - 10, 30), (cx + 10, 30), (cx + 24 + sway, 104), (cx - 24 + sway, 104)], SAND[3])
        shade_by_light(body, SAND, (-1, -1))
        for y in (60, 80, 98):
            line(body, [(cx - 18 + sway * (y - 30) // 74, y), (cx + 18 + sway * (y - 30) // 74, y)], TURQ[2])
        # head + veil
        ellipse(body, (cx - 9, 12, cx + 9, 32), SAND[2])
        poly(body, [(cx - 9, 22), (cx + 9, 22), (cx + 6, 34), (cx - 6, 34)], TURQ[3])
        put(body, cx - 4, 19, TURQ[4])
        put(body, cx + 4, 19, TURQ[4])
        # headdress
        poly(body, [(cx - 13, 16), (cx, 0), (cx + 13, 16)], GOLD[3])
        line(body, [(cx, 2), (cx, 14)], TURQ[3])
        # arms with sand swirl
        for side in (-1, 1):
            hx = cx + side * 22
            hy = 52 + round(math.sin(t + side) * 3)
            line(body, [(cx + side * 8, 38), (hx, hy)], SAND[2], 3)
            for k in range(10):
                a = t * 2 + k * 0.7
                put(body, round(hx + math.cos(a) * (3 + k * 0.6)), round(hy + math.sin(a) * (3 + k * 0.6)), SAND[4])
        img.alpha_composite(body)
        outline(img, SAND_OUT)
        out.append(glow(img, hexc('f0dca8'), 1, 0.25))
    return sheet(out)


def refractor_boss():
    W, H = 100, 112
    out = []
    for f in range(6):
        img = canvas(W, H)
        cx, cy = 50, 56
        # octahedral prism with rotating facet colours
        top, bot = (cx, cy - 48), (cx, cy + 48)
        k = math.cos(f / 6 * math.pi) * 34
        left, right = (cx - 34, cy), (cx + 34, cy)
        mid = (cx + k * 0.5, cy + 6)
        faces = [(top, left, mid), (top, mid, right), (bot, left, mid), (bot, mid, right)]
        for i, face in enumerate(faces):
            poly(img, face, hue(f / 6 + i * 0.25, 0.7, 0.55 + 0.15 * (i % 2)))
        line(img, [top, mid, bot], WHITE)
        line(img, [left, mid, right], with_alpha(WHITE, 200))
        ellipse(img, (cx - 6, cy - 6, cx + 6, cy + 6), WHITE)
        for i in range(3):
            a = f / 6 * math.tau + i * math.tau / 3
            ox, oy = cx + math.cos(a) * 44, cy + math.sin(a) * 14
            poly(img, [(ox, oy - 5), (ox + 4, oy + 3), (ox - 4, oy + 3)], hue(i / 3, 0.8, 0.7))
        outline(img, ORIGIN_OUT)
        out.append(glow(img, hexc('fff0ff'), 2, 0.35))
    return sheet(out)


def original_boss():
    W, H = 116, 136
    out = []
    boss_cols = [LEAF[3], GLOW[3], SAND[4], FIRE[2], SEA[3], ICE[4], INK[4], STAR[4], MIRROR[4]]
    for f in range(6):
        t = f / 6 * math.tau
        img = canvas(W, H)
        cx, cy = 58, 66 + round(math.sin(t) * 2)
        body = canvas(W, H)
        # flowing robe of paper
        poly(body, [(cx, cy - 34), (cx + 18, cy - 20), (cx + 28 + round(math.sin(t) * 3), cy + 56), (cx, cy + 64),
                    (cx - 28 + round(math.sin(t + 1) * 3), cy + 56), (cx - 18, cy - 20)], ORIGIN[4])
        shade_by_light(body, ORIGIN, (-1, -1))
        for y in range(cy - 10, cy + 56, 10):
            line(body, [(cx - 14, y), (cx + 14, y + 2)], ORIGIN[3])
        # blank face
        ellipse(body, (cx - 12, cy - 56, cx + 12, cy - 28), ORIGIN[5])
        ellipse(body, (cx - 8, cy - 50, cx + 8, cy - 34), WHITE)
        img.alpha_composite(body)
        # the nine boss colours orbiting
        for i, c in enumerate(boss_cols):
            a = t + i * math.tau / 9
            ox, oy = cx + math.cos(a) * 50, cy - 10 + math.sin(a) * 18
            r = 4 if math.sin(a) > 0 else 3
            ellipse(img, (ox - r, oy - r, ox + r, oy + r), c)
        outline(img, ORIGIN_OUT)
        out.append(glow(img, hexc('ffffff'), 2, 0.35))
    return sheet(out)


def head_icon(fn):
    f = fn()
    n = 4 if f.height < 500 else 6
    first = f.crop((0, 0, f.width, f.height // n))
    first = first.crop(first.getbbox())
    s = 30 / max(first.width, first.height)
    return first.resize((max(1, int(first.width * s)), max(1, int(first.height * s))), 0)


# ------------------------------------------------------------------ trophies
def face_matriarch(img):
    ellipse(img, (16, 12, 32, 30), SAND[2])
    poly(img, [(16, 22), (32, 22), (29, 34), (19, 34)], TURQ[3])
    poly(img, [(12, 16), (24, 6), (36, 16)], GOLD[3])
    put(img, 20, 19, TURQ[4])
    put(img, 28, 19, TURQ[4])


def face_refractor(img):
    poly(img, [(24, 8), (36, 24), (24, 40), (12, 24)], WHITE)
    rainbowize(img, 0.6)
    ellipse(img, (21, 21, 27, 27), WHITE)


def face_original(img):
    ellipse(img, (14, 10, 34, 38), ORIGIN[5])
    for i in range(6):
        a = i / 6 * math.tau
        put(img, round(24 + math.cos(a) * 14), round(24 + math.sin(a) * 14), hue(i / 6, 0.9, 0.6))


# ------------------------------------------------------------------ armor heads
def mirage_hood(img, oy):
    poly(img, [(19, 5 + oy), (31, 14 + oy), (30, 30 + oy), (9, 30 + oy), (8, 14 + oy)], SAND[3])
    shade_by_light(img, SAND, (-1, -1))
    poly(img, [(18, 20 + oy), (31, 20 + oy), (30, 27 + oy), (19, 27 + oy)], TURQ[3])
    put(img, 25, 17 + oy, TURQ[4])
    outline(img, SAND_OUT)


def prism_crown(img, oy):
    rect(img, (11, 12 + oy, 29, 16 + oy), GOLD[2])
    for i, x in enumerate((12, 18, 24, 28)):
        tri = [(x - 3, 12 + oy), (x, 3 + oy - (i % 2) * 2), (x + 3, 12 + oy)]
        poly(img, tri, hue(i / 4, 0.8, 0.7))
    outline(img, ORIGIN_OUT)


def primordial_helm(img, oy):
    ellipse(img, (10, 9 + oy, 30, 30 + oy), ORIGIN[4])
    shade_by_light(img, ORIGIN, (-1, -1))
    for x in range(19, 31):
        put(img, x, 18 + oy, hue((x - 19) / 12, 0.9, 0.6))
        put(img, x, 19 + oy, hue((x - 19) / 12, 0.9, 0.5))
    poly(img, [(16, 9 + oy), (20, 0 + oy), (23, 9 + oy)], ORIGIN[5])
    outline(img, ORIGIN_OUT)


# ------------------------------------------------------------------ accessories
def acc_ant_jar():
    img = canvas(22, 28)
    rect(img, (6, 1, 15, 4), WOOD[3])
    ellipse(img, (2, 4, 19, 27), with_alpha(hexc('c8dce8'), 150))
    rect(img, (4, 16, 17, 25), hexc('8a6038'))
    for (x, y) in [(7, 14), (12, 18), (9, 21)]:
        put(img, x, y, hexc('3a1a08'))
        put(img, x + 1, y, hexc('3a1a08'))
    outline(img, hexc('1a1a26'))
    return img


def acc_veil():
    img = canvas(28, 24)
    poly(img, [(2, 4), (26, 4), (22, 22), (6, 22)], with_alpha(TURQ[3], 220))
    for y in range(8, 22, 4):
        line(img, [(5, y), (23, y)], TURQ[4])
    rect(img, (2, 2, 26, 4), GOLD[3])
    outline(img, SAND_OUT)
    return img


def acc_grave_lantern():
    img = canvas(22, 30)
    line(img, [(11, 0), (11, 5)], STEEL[2])
    poly(img, [(4, 6), (18, 6), (16, 27), (6, 27)], hexc('d8d0c0'))
    ellipse(img, (8, 12, 14, 20), SEA[4])
    for y in (10, 22):
        line(img, [(5, y), (17, y)], hexc('8a8070'))
    outline(img, DARK)
    return glow(img, hexc('8fe8ee'), 1, 0.3)


def acc_refracting_lens():
    img = canvas(26, 26)
    ellipse(img, (2, 2, 23, 23), GOLD[2])
    ellipse(img, (4, 4, 21, 21), WHITE)
    rainbowize(img, 0.55)
    ellipse(img, (7, 7, 11, 11), WHITE)
    outline(img, ORIGIN_OUT)
    return img


def acc_monocle():
    img = canvas(26, 26)
    ellipse(img, (2, 2, 18, 18), GOLD[2])
    ellipse(img, (4, 4, 16, 16), with_alpha(SEA[4], 170))
    put(img, 7, 7, WHITE)
    line(img, [(17, 15), (24, 25)], GOLD[3])
    outline(img, DARK)
    return img


def acc_valve():
    img = canvas(26, 26)
    rect(img, (10, 10, 15, 25), MECH[3])
    ellipse(img, (3, 2, 22, 13), EMBER[3])
    shade_by_light(img, EMBER, (-1, -1))
    line(img, [(12, 7), (12, 1)], EMBER[1], 2)
    for (x, y) in [(5, 1), (20, 0)]:
        put(img, x, y, ORIGIN[4])
    outline(img, DARK)
    return img


def acc_thornheart():
    img = canvas(26, 24)
    ellipse(img, (2, 2, 13, 13), CHLORO[3])
    ellipse(img, (12, 2, 23, 13), CHLORO[3])
    poly(img, [(2, 9), (23, 9), (12, 22)], CHLORO[3])
    shade_by_light(img, CHLORO, (-1, -1))
    for (x, y) in [(1, 4), (24, 4), (12, 0), (5, 16), (19, 16)]:
        put(img, x, y, WOOD[2])
    outline(img, DARK)
    return img


def acc_gyroscope():
    img = canvas(28, 28)
    for r, c in [(12, GOLD[3]), (9, STAR[4])]:
        for a in range(0, 360, 4):
            put(img, round(14 + math.cos(math.radians(a)) * r), round(14 + math.sin(math.radians(a)) * r * (0.5 if r == 9 else 1)), c)
    ellipse(img, (11, 11, 17, 17), STAR[3])
    outline(img, STAR_OUT)
    return img


def acc_ledger():
    def emblem(img, cx, cy):
        for k in range(4):
            line(img, [(cx - 6, cy - 6 + k * 4), (cx + 6, cy - 6 + k * 4)], GOLD[3])
    return book(PARCH, GOLD[3], emblem, hexc('2a1e10'), 24, 28)


def acc_spark():
    img = canvas(26, 26)
    for i in range(4):
        a = i / 4 * math.tau + math.pi / 4
        poly(img, [(13, 13), (13 + math.cos(a - 0.3) * 6, 13 + math.sin(a - 0.3) * 6), (13 + math.cos(a) * 12, 13 + math.sin(a) * 12),
                   (13 + math.cos(a + 0.3) * 6, 13 + math.sin(a + 0.3) * 6)], hue(i / 4, 0.9, 0.65))
    ellipse(img, (10, 10, 16, 16), WHITE)
    return glow(img, hexc('ffffff'), 2, 0.4)


# ------------------------------------------------------------------ main
def main():
    W = 'Content/Items/Weapons/'
    save(sickle(), W + 'Melee/SicklePair')
    save(khopesh(), W + 'Melee/MirageKhopesh')
    save(prism_lance_item(), W + 'Melee/PrismLance')
    save(chakram(), W + 'Melee/ReverberatingChakram')
    save(overgrowth(), W + 'Melee/Overgrowth')
    save(epilogue(), W + 'Melee/Epilogue')
    save(first_blade(), W + 'Melee/TheFirstBlade')
    save(sap_flinger(), W + 'Ranged/SapFlinger')
    save(mirage_longbow(), W + 'Ranged/MirageLongbow')
    save(spectrum_repeater(), W + 'Ranged/SpectrumRepeater')
    save(thunderhead(), W + 'Ranged/ThunderheadLauncher')
    save(spiral_shot(), W + 'Ranged/SpiralShot')
    save(crescendo(), W + 'Ranged/Crescendo')
    save(primordial_bow(), W + 'Ranged/PrimordialBow')
    save(dew_wand(), W + 'Magic/MorningDewWand')
    save(dune_tome(), W + 'Magic/DuneTome')
    save(refraction_staff(), W + 'Magic/RefractionStaff')
    save(soul_lantern(), W + 'Magic/SoulLantern')
    save(chain_codex(), W + 'Magic/ChainCodex')
    save(bloom_sceptre(), W + 'Magic/BloomSceptre')
    save(aria(), W + 'Magic/Aria')
    save(codex_of_firsts(), W + 'Magic/CodexOfFirsts')
    save(pinecone_staff(), W + 'Summon/PineconeSentryStaff')
    save(scarab_staff(), W + 'Summon/ScarabStaff')
    prism_whip_icon = whip_icon(MECH, ORIGIN, WHITE, ORIGIN_OUT)
    save(rainbowize(prism_whip_icon, 0.5), W + 'Summon/PrismWhip')
    save(gyro_staff(), W + 'Summon/GyroDroneStaff')
    save(mandrake_staff(), W + 'Summon/MandrakeStaff')
    save(whip_icon(EMBER, FIRE, FIRE[3], EMBER_OUT), W + 'Summon/SunfireWhip')
    save(echo_legion_staff(), W + 'Summon/EchoLegionStaff')
    save(first_summoning(), W + 'Summon/FirstSummoning')

    M = 'Content/Items/Materials/'
    save(mirage_silk(), M + 'MirageSilk')
    save(prism_shard(), M + 'PrismShard')
    save(origin_fragment(), M + 'OriginFragment')
    C = 'Content/Items/Consumables/'
    save(shimmering_scarab(), C + 'ShimmeringScarab')
    save(prismatic_lens(), C + 'PrismaticLens')
    save(blank_page(), C + 'BlankPage')
    save(bag(SAND, TURQ[3], TURQ[4], SAND_OUT), C + 'MatriarchBag')
    save(rainbowize(bag(ORIGIN, GOLD[3], WHITE, ORIGIN_OUT), 0.5), C + 'RefractorBag')
    save(bag(ORIGIN, GOLD[3], WHITE, ORIGIN_OUT), C + 'OriginalBag')
    save(potion(ramp('40b060', 'a0ffb0')), C + 'SecondWindPotion')
    save(potion(ramp('a04080', 'a0a0ff')), C + 'EquilibriumPotion')
    save(potion(ramp('103a70', '3a80c0')), C + 'UndertowPotion')
    save(potion(ramp('c06020', 'ffb060')), C + 'RecoilPotion')
    save(potion(ramp('8060c0', 'e0d0ff')), C + 'AfterimagePotion')

    A = 'Content/Items/Accessories/'
    save(acc_ant_jar(), A + 'AntColonyJar')
    save(acc_veil(), A + 'AmbushersVeil')
    save(acc_grave_lantern(), A + 'GraveLantern')
    save(acc_refracting_lens(), A + 'RefractingLens')
    save(acc_monocle(), A + 'AppraisersMonocle')
    save(acc_valve(), A + 'PressureValve')
    save(acc_thornheart(), A + 'Thornheart')
    save(acc_gyroscope(), A + 'Gyroscope')
    save(acc_ledger(), A + 'EchoLedger')
    save(acc_spark(), A + 'PolymathsSpark')

    P = 'Content/Projectiles/'
    save(thrown_sickle(), P + 'Friendly/ThrownSickle')
    save(sand_crescent(), P + 'Friendly/SandCrescent')
    save(prism_lance_proj(), P + 'Friendly/PrismLanceProjectile')
    save(chakram(), P + 'Friendly/ReverbChakram')
    save(sap_glob(), P + 'Friendly/SapGlob')
    save(mirage_arrow(), P + 'Friendly/MirageArrow')
    save(storm_cloud(), P + 'Friendly/StormCloud')
    save(lightning(), P + 'Friendly/LightningBolt')
    save(dew_drop(), P + 'Friendly/DewDrop')
    save(frames(sand_tornado, 3), P + 'Friendly/SandTornado')
    save(soul_lantern_proj(), P + 'Friendly/SoulLanternProj')
    save(orb(10, SEA, SEA_OUT, hexc('8fe8ee')), P + 'Friendly/SoulBolt')
    save(chain_bolt(), P + 'Friendly/ChainBolt')
    save(bloom_bud(), P + 'Friendly/BloomBud')
    save(petal(), P + 'Friendly/Petal')
    save(pine_sentry(), P + 'Friendly/PineSentry')
    save(pinecone(), P + 'Friendly/Pinecone')
    save(frames(scarab_minion, 2), P + 'Friendly/ScarabMinion')
    prism_sheet = whip_sheet(MECH, ORIGIN, whip_tip_prism, ORIGIN_OUT)
    save(prism_sheet, P + 'Friendly/PrismWhipProjectile')
    save(whip_sheet(EMBER, FIRE, whip_tip_sun, EMBER_OUT), P + 'Friendly/SunfireWhipProjectile')
    save(frames(gyro_drone, 2), P + 'Friendly/GyroDrone')
    save(mandrake(), P + 'Friendly/MandrakeSentry')
    save(echo_knight(), P + 'Friendly/EchoKnight')
    # The First Summoning minion draws The Original's own sprite since v0.7.1; origin_minion() now only makes its buff icon.
    save(frames(ant, 2), P + 'Friendly/FriendlyAnt')
    save(afterimage(), P + 'Friendly/AfterimageBlast')

    save(sand_lance(), P + 'Hostile/SandLance')
    save(sand_puff(), P + 'Hostile/SandPuff')
    save(frames(scarab, 2), P + 'Hostile/HomingScarab')
    save(prism_bolt(), P + 'Hostile/PrismBolt')

    N = 'Content/NPCs/'
    save(matriarch_boss(), N + 'Matriarch/MirageMatriarch')
    save(head_icon(matriarch_boss), N + 'Matriarch/MirageMatriarch_Head_Boss')
    save(refractor_boss(), N + 'Refractor/Refractor')
    save(head_icon(refractor_boss), N + 'Refractor/Refractor_Head_Boss')
    save(original_boss(), N + 'Original/TheOriginal')
    save(head_icon(original_boss), N + 'Original/TheOriginal_Head_Boss')

    for name, face in [('Matriarch', face_matriarch), ('Refractor', face_refractor), ('Original', face_original)]:
        t = trophy(face)
        save(t, f'Content/Tiles/{name}Trophy')
        save(trophy_item(t), f'Content/Items/Placeable/{name}TrophyItem')

    B = 'Content/Buffs/'
    save(buff_icon(scarab_minion(0)), B + 'ScarabBuff')
    save(buff_icon(gyro_drone(0)), B + 'GyroDroneBuff')
    save(buff_icon(echo_knight().resize((20, 28), 0)), B + 'EchoKnightBuff')
    save(buff_icon(origin_minion().crop((0, 0, 26, 26))), B + 'OriginMinionBuff')
    save(symbol_buff(SAND, lambda im: im.alpha_composite(sap_glob().resize((18, 18), 0), (7, 7)), SAND_OUT, debuff=True), B + 'Sapped')
    save(symbol_buff(GOLD, lambda im: im.alpha_composite(acc_monocle().resize((20, 20), 0), (6, 6)), STAR_OUT, debuff=True), B + 'Appraised')
    save(rainbowize(symbol_buff(ORIGIN, lambda im: im.alpha_composite(prism_bolt().resize((18, 18), 0), (7, 7)), ORIGIN_OUT, debuff=True), 0.4), B + 'PrismTag')
    save(symbol_buff(EMBER, lambda im: ellipse(im, (9, 9, 22, 22), FIRE[3]), EMBER_OUT, debuff=True), B + 'SunfireTag')
    save(symbol_buff(LEAF, lambda im: (line(im, [(6, 20), (12, 12), (18, 18), (26, 8)], WHITE, 2)), DARK), B + 'SecondWindBuff')
    save(symbol_buff(LEAF, lambda im: (line(im, [(6, 20), (12, 12), (18, 18), (26, 8)], WHITE, 2)), DARK), B + 'SecondWindRegen')
    save(symbol_buff(LEAF, lambda im: (line(im, [(6, 20), (26, 20)], WHITE, 2)), DARK, debuff=True), B + 'SecondWindCooldown')
    save(symbol_buff(ECHO, lambda im: (ellipse(im, (6, 10, 15, 19), PINK[2]), ellipse(im, (17, 10, 26, 19), SEA[4])), ECHO_OUT), B + 'EquilibriumBuff')
    save(symbol_buff(SEA, lambda im: (line(im, [(26, 16), (8, 16)], SEA[5], 2), poly(im, [(8, 10), (4, 16), (8, 22)], SEA[5])), SEA_OUT), B + 'UndertowBuff')
    save(symbol_buff(EMBER, lambda im: (line(im, [(8, 24), (22, 10)], FIRE[3], 2), poly(im, [(6, 18), (6, 26), (14, 26)], FIRE[3])), EMBER_OUT), B + 'RecoilBuff')
    save(symbol_buff(ECHO, lambda im: im.alpha_composite(afterimage().resize((12, 26), 0), (10, 3)), ECHO_OUT), B + 'AfterimageBuff')

    AR = 'Content/Items/Armor/'
    save(head_frames(mirage_hood), AR + 'Mirage/MirageHood_Head')
    save(head_item(mirage_hood), AR + 'Mirage/MirageHood')
    save(armor_body(SAND, accent=TURQ[3]), AR + 'Mirage/MirageWraps_Body')
    save(item_chest(SAND, TURQ[3], SAND_OUT), AR + 'Mirage/MirageWraps')
    save(armor_legs(SAND), AR + 'Mirage/MirageSandals_Legs')
    save(item_legs(SAND, TURQ[3], SAND_OUT), AR + 'Mirage/MirageSandals')

    save(head_frames(prism_crown), AR + 'Prism/PrismCrown_Head')
    save(head_item(prism_crown), AR + 'Prism/PrismCrown')
    save(rainbowize(armor_body(ORIGIN, accent=GOLD[3]), 0.35), AR + 'Prism/PrismMantle_Body')
    save(rainbowize(item_chest(ORIGIN, GOLD[3], ORIGIN_OUT), 0.35), AR + 'Prism/PrismMantle')
    save(rainbowize(armor_legs(ORIGIN), 0.35), AR + 'Prism/PrismLeggings_Legs')
    save(rainbowize(item_legs(ORIGIN, GOLD[3], ORIGIN_OUT), 0.35), AR + 'Prism/PrismLeggings')

    save(head_frames(primordial_helm), AR + 'Primordial/PrimordialHelm_Head')
    save(head_item(primordial_helm), AR + 'Primordial/PrimordialHelm')
    save(armor_body(ORIGIN, accent=hexc('ff80c0')), AR + 'Primordial/PrimordialPlate_Body')
    save(item_chest(ORIGIN, hexc('80c0ff'), ORIGIN_OUT), AR + 'Primordial/PrimordialPlate')
    save(armor_legs(ORIGIN), AR + 'Primordial/PrimordialGreaves_Legs')
    save(item_legs(ORIGIN, hexc('c0ff80'), ORIGIN_OUT), AR + 'Primordial/PrimordialGreaves')
    print('wave 4 sprites generated')


if __name__ == '__main__':
    main()
