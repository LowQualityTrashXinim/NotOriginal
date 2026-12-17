"""
Wave 5 textures: 50 weapons, 5 potions, 20 accessories, their projectiles and buff icons.
Run:  python3 tools/sprites/generate_wave5.py
"""
import math
import os
import random
import sys

from PIL import ImageOps

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403
from generate import (save, ramp_pick, sword, staff, gun, bag, shard_proj, orb, buff_icon,  # noqa: E402
                      WOOD, LEAF, LIFE, ECHO, MIRROR, PINK, GOLD, STEEL, DARK, ECHO_OUT, MIRROR_OUT)
from generate_wave2 import (diag_item, book, whip_sheet, whip_icon, potion, symbol_buff, bow, sonic_note,  # noqa: E402
                            GLOW, STEM, SEA, CORAL, PARCH, INK, WHITE, GLOW_OUT, SEA_OUT, INK_OUT)
from generate_wave3 import EMBER, FIRE, ICE, STAR, NIGHT, EMBER_OUT, ICE_OUT, STAR_OUT, sparkle  # noqa: E402
from generate_wave4 import (SAND, TURQ, ORIGIN, CHLORO, MECH, SAND_OUT, ORIGIN_OUT, hue, rainbowize, frames)  # noqa: E402

LUNAR = ramp('0e2a2a', '1a5a50', '2fa08a', '5ae0c0', 'b0fff0')
VOID = ramp('08040e', '1a0e2e', '3a1e60', '6a3aa0', 'a070e0', 'e0c8ff')
BONE = ramp('4a4436', '8a8270', 'c8c0a8', 'ece6d4', 'fffcf0')
PAPER = ramp('8a8478', 'b8b2a4', 'dcd6c8', 'f4f0e6', 'ffffff')
SUN = ramp('7a3a08', 'c06a10', 'f0a020', 'ffd860', 'fff6c0')
BLOOD = ramp('3a0a0e', '6a1418', 'a02428', 'd85048', 'ff9a8a')
VOID_OUT = hexc('06020c')


def staff(size, shaft_ramp, head_fn, out_color, head_glow=None, margin=18):
    """Like generate.staff, but leaves room for bigger heads so they aren't clipped."""
    img = canvas(size, size)
    ox, oy = 3, size - 3
    shaft_len = size - margin

    def hw(u):
        return 1 if u <= shaft_len else -1

    def col(u, v):
        if int(u) % 7 == 0 and u > 3:
            return shaft_ramp[3]
        return ramp_pick(shaft_ramp, 0.55 - v * 0.3)
    diag_blade(img, (ox, oy), shaft_len, hw, col)
    head_fn(img, ox + shaft_len, oy - shaft_len)
    outline(img, out_color)
    if head_glow:
        img = glow(img, head_glow, 1, 0.3)
    return img


def flip(img):
    return ImageOps.mirror(img)


def spear_proj(item, size=60):
    big = canvas(size, size)
    big.alpha_composite(item, ((size - item.width) // 2, (size - item.height) // 2))
    return flip(big)


def spear_item(size, shaft, head_fn, out, glow_c=None, shaft_len=None):
    shaft_len = shaft_len or size - 14

    def hw(u):
        return 1.3 if u <= shaft_len else -1

    def col(u, v):
        return ramp_pick(shaft, 0.6 - v * 0.3) if int(u) % 6 else GOLD[3]
    img = canvas(size, size)
    diag_blade(img, (3, size - 4), shaft_len, hw, col)
    head_fn(img, 3 + shaft_len, size - 4 - shaft_len)
    outline(img, out)
    if glow_c:
        img = glow(img, glow_c, 1, 0.3)
    return img


# ================================================================== MELEE
def heartwood_splitter():
    img = canvas(40, 40)
    line(img, [(4, 36), (22, 18)], WOOD[2], 3)
    for k in range(0, 18, 4):
        put(img, 6 + k, 34 - k, WOOD[4])
    # broad cleaver head
    poly(img, [(18, 10), (30, 2), (38, 10), (30, 22), (22, 20)], STEEL[3])
    shade_by_light(img, STEEL, (-1, -1))
    line(img, [(30, 2), (38, 10)], STEEL[4])
    rect(img, (19, 15, 23, 19), LEAF[2])
    outline(img, DARK)
    return img


def glowcap_mace():
    img = canvas(40, 40)
    line(img, [(4, 36), (22, 18)], STEM[2], 3)
    ellipse(img, (18, 4, 36, 18), GLOW[3])
    shade_by_light(img, GLOW, (-1, -1))
    for (x, y) in [(22, 8), (28, 6), (31, 11), (25, 13)]:
        put(img, x, y, GLOW[5])
    rect(img, (20, 17, 32, 19), STEM[3])
    outline(img, GLOW_OUT)
    return glow(img, hexc('5a9cff'), 1, 0.35)


def sandstride_scimitar():
    img = canvas(44, 44)
    line(img, [(4, 40), (12, 32)], SAND[2], 3)
    rect(img, (10, 29, 16, 33), GOLD[2])
    for t in range(0, 44):
        a = t / 44
        x = 14 + a * 26
        y = 30 - a * 26 + math.sin(a * math.pi) * 6
        for k in range(-2, 3):
            put(img, round(x + k * 0.6), round(y + k * 0.6 - 1), SAND[5] if k < 0 else SAND[4] if k < 2 else SAND[3])
    outline(img, SAND_OUT)
    return img


def forgebrand():
    def fuller(u):
        return FIRE[2] if int(u) % 4 else FIRE[3]
    img = sword(46, (4, 42), 8, 9, 8, 40, 5, EMBER[1:], WOOD[:4], EMBER, EMBER_OUT, edge_ramp=EMBER[3:], fuller=fuller)
    return glow(img, hexc('ff8030'), 1, 0.3)


def riptide_trident_item():
    def head(img, x, y):
        line(img, [(x - 4, y + 4), (x + 4, y - 4)], SEA[3], 2)
        line(img, [(x, y), (x + 8, y - 8)], SEA[4], 2)
        line(img, [(x - 3, y - 3), (x + 3, y - 9)], SEA[4], 1)
        line(img, [(x + 3, y + 3), (x + 9, y - 3)], SEA[4], 1)
        put(img, x + 9, y - 9, SEA[5])
    return spear_item(48, CORAL, head, SEA_OUT, hexc('8fe8ee'))


def glimmer_saber():
    def fuller(u):
        return PINK[3]
    img = sword(44, (4, 40), 8, 9, 8, 40, 4, ramp('6a5aa0', 'a890e0', 'd8c8ff', 'f4eeff'), STEEL[:4], GOLD, ECHO_OUT,
                edge_ramp=ramp('e0d0ff', 'ffffff'), fuller=fuller)
    for (x, y) in [(28, 8), (34, 4), (22, 14)]:
        sparkle(img, x, y, WHITE, 1)
    return glow(img, hexc('ffc2f0'), 1, 0.35)


def hoarfrost_item():
    img = canvas(24, 24)
    ellipse(img, (2, 2, 21, 21), ICE[3])
    shade_by_light(img, ICE, (-1, -1))
    for i in range(6):
        a = i / 6 * math.tau
        line(img, [(11.5, 11.5), (11.5 + math.cos(a) * 9, 11.5 + math.sin(a) * 9)], ICE[5])
    ellipse(img, (9, 9, 14, 14), ICE[1])
    outline(img, ICE_OUT)
    return img


def refrain_boomerang():
    img = canvas(26, 26)
    poly(img, [(2, 4), (8, 2), (14, 12), (24, 18), (22, 24), (10, 16)], ECHO[3])
    shade_by_light(img, ECHO, (-1, -1))
    line(img, [(5, 4), (12, 14), (22, 20)], ECHO[5])
    outline(img, ECHO_OUT)
    return glow(img, hexc('a68cff'), 1, 0.3)


def palimpsest():
    def fuller(u):
        return INK[3] if int(u) % 5 else PARCH[3]
    return sword(50, (4, 46), 9, 10, 9, 44, 6, PARCH[1:], INK[1:5], GOLD, INK_OUT, edge_ramp=PARCH[3:], fuller=fuller)


def skyfall_maul():
    img = canvas(44, 44)
    line(img, [(4, 40), (24, 20)], MECH[2], 3)
    poly(img, [(16, 12), (28, 0), (43, 15), (31, 27)], NIGHT[3])
    shade_by_light(img, NIGHT, (-1, -1))
    for (x, y) in [(26, 6), (33, 12), (29, 18), (36, 9)]:
        put(img, x, y, STAR[4])
    line(img, [(18, 13), (29, 2)], STAR[3])
    outline(img, STAR_OUT)
    return glow(img, hexc('ffe9a0'), 1, 0.25)


def meteor_maul_proj():
    img = canvas(34, 34)
    poly(img, [(6, 14), (18, 2), (32, 16), (20, 28)], NIGHT[3])
    shade_by_light(img, NIGHT, (-1, -1))
    line(img, [(2, 32), (12, 22)], MECH[2], 3)
    for (x, y) in [(16, 8), (23, 14), (19, 20)]:
        put(img, x, y, STAR[4])
    outline(img, STAR_OUT)
    return img


def eventide():
    def fuller(u):
        return SUN[3] if u < 30 else NIGHT[4]
    img = sword(60, (5, 55), 10, 11, 11, 54, 7, ramp('2a325e', '5a6aa8', 'c0a060', 'f0d080', 'fff0c0'), NIGHT[:4], GOLD, STAR_OUT,
                edge_ramp=ramp('9aa8e0', 'fff0c0'), fuller=fuller)
    ellipse(img, (40, 2, 50, 12), SUN[3])
    ellipse(img, (43, 2, 52, 10), (0, 0, 0, 0))
    return glow(img, hexc('fff0c0'), 1, 0.3)


def mirrorpike_item():
    def head(img, x, y):
        poly(img, [(x - 3, y + 3), (x + 10, y - 10), (x + 3, y - 3)], MIRROR[5])
        poly(img, [(x - 3, y + 3), (x + 3, y - 3), (x + 4, y + 2)], MIRROR[3])
        line(img, [(x - 5, y - 1), (x + 1, y + 5)], MIRROR[2], 2)
    return spear_item(56, MIRROR, head, MIRROR_OUT, hexc('d2dbff'))


def genesis():
    def fuller(u):
        return GOLD[3] if int(u) % 6 == 0 else WHITE
    img = sword(64, (5, 59), 10, 11, 14, 58, 8, ORIGIN[2:], ORIGIN[:4], GOLD, ORIGIN_OUT, edge_ramp=ORIGIN[4:], fuller=fuller)
    for (x, y) in [(50, 6), (40, 16), (56, 14)]:
        sparkle(img, x, y, GOLD[3], 1)
    return glow(img, hexc('fff4c0'), 2, 0.3)


# ================================================================== RANGED
def woodpecker():
    def deco(img):
        ellipse(img, (2, 16, 9, 23), hexc('c03028'))
        put(img, 5, 18, WHITE)
    return bow(40, WOOD, hexc('e8dcc0'), DARK, deco)


def spore_mortar():
    img = canvas(46, 26)
    rect(img, (2, 12, 14, 22), WOOD[2])
    poly(img, [(10, 6), (42, 2), (44, 12), (12, 18)], STEM[2])
    shade_by_light(img, STEM, (-1, -1))
    ellipse(img, (30, 0, 44, 12), GLOW[3])
    put(img, 34, 3, GLOW[5])
    put(img, 39, 6, GLOW[5])
    outline(img, GLOW_OUT)
    return img


def sidewinder():
    def deco(img):
        for y in range(6, 38, 4):
            put(img, 4 + (y // 4) % 2, y, TURQ[3])
        ellipse(img, (1, 18, 7, 24), GOLD[3])
    return bow(44, SAND, hexc('fff6dc'), SAND_OUT, deco)


def cinderspitter():
    img = gun(50, 22, EMBER, FIRE, EMBER_OUT, 16)
    ellipse(img, (12, 0, 22, 8), STEEL[2])
    put(img, 16, 3, FIRE[3])
    for x in (44, 47):
        put(img, x, 6, FIRE[3])
    return img


def leviathan_harpoon():
    img = gun(52, 22, SEA, CORAL, SEA_OUT, 18)
    poly(img, [(44, 3), (51, 7), (44, 11)], STEEL[4])
    line(img, [(36, 7), (44, 7)], STEEL[3])
    return img


def harpoon_proj():
    img = canvas(30, 10)
    line(img, [(0, 5), (20, 5)], STEEL[3])
    poly(img, [(20, 1), (29, 5), (20, 9)], STEEL[4])
    put(img, 22, 2, STEEL[2])
    put(img, 22, 8, STEEL[2])
    outline(img, DARK)
    return img


def kaleidoscope():
    img = gun(50, 24, MECH, ORIGIN, ORIGIN_OUT, 18)
    ellipse(img, (16, 0, 28, 10), WHITE)
    rainbowize(img, 0.45)
    return img


def frostbore():
    img = gun(62, 24, ICE, ICE, ICE_OUT, 26)
    rect(img, (20, 2, 34, 4), STEEL[3])
    ellipse(img, (22, 0, 26, 4), ICE[5])
    return glow(img, hexc('c4ecff'), 1, 0.25)


def echo_chamber():
    img = gun(50, 26, INK, ECHO, ECHO_OUT, 16)
    for r in (3, 5):
        for a in range(0, 360, 20):
            put(img, round(40 + math.cos(math.radians(a)) * r), round(6 + math.sin(math.radians(a)) * r), ECHO[4])
    return glow(img, hexc('a68cff'), 1, 0.25)


def typesetter():
    img = gun(48, 26, PARCH, INK, INK_OUT, 16)
    for i in range(4):
        rect(img, (14 + i * 4, 1, 16 + i * 4, 4), INK[2 + i % 2])
    return img


def comet_caller():
    def deco(img):
        sparkle(img, 4, 26, STAR[4], 2)
        for y in (4, 48):
            put(img, 13, y, STAR[3])
    return glow(bow(52, NIGHT, STAR[4], STAR_OUT, deco), hexc('ffe9a0'), 1, 0.25)


def overture():
    img = gun(60, 26, INK, PINK, INK_OUT, 24)
    for i in range(3):
        put(img, 22 + i * 6, 2, PINK[3])
        line(img, [(23 + i * 6, 2), (23 + i * 6, -2)], PINK[2])
    return img


def seven_years():
    img = gun(56, 24, MIRROR, MIRROR, MIRROR_OUT, 22, double=True)
    for (x, y) in [(20, 4), (26, 2), (24, 7)]:
        line(img, [(x, y), (x + 3, y + 2)], WHITE)
    return glow(img, hexc('d2dbff'), 1, 0.25)


def firstlight():
    img = bow(60, ORIGIN, GOLD[3], ORIGIN_OUT)
    return glow(img, hexc('fff4c0'), 2, 0.35)


# ================================================================== MAGIC
def dandelion_wand():
    def head(img, x, y):
        for i in range(10):
            a = i / 10 * math.tau
            line(img, [(x - 1, y - 5), (x - 1 + math.cos(a) * 6, y - 5 + math.sin(a) * 6)], WHITE)
        ellipse(img, (x - 3, y - 7, x + 1, y - 3), hexc('e8e0a0'))
    return staff(32, LEAF, head, DARK)


def lumen_lamp():
    img = canvas(22, 30)
    line(img, [(11, 0), (11, 4)], STEM[3])
    poly(img, [(4, 6), (18, 6), (15, 25), (7, 25)], STEM[1])
    ellipse(img, (6, 8, 16, 22), GLOW[4])
    ellipse(img, (8, 11, 13, 17), GLOW[5])
    rect(img, (5, 25, 17, 28), STEM[2])
    outline(img, GLOW_OUT)
    return glow(img, hexc('a8d4ff'), 2, 0.4)


def hourglass():
    img = canvas(22, 30)
    rect(img, (2, 1, 19, 3), WOOD[3])
    rect(img, (2, 26, 19, 28), WOOD[3])
    poly(img, [(4, 4), (17, 4), (11, 15), (10, 15)], with_alpha(TURQ[4], 150))
    poly(img, [(10, 15), (11, 15), (17, 25), (4, 25)], with_alpha(TURQ[4], 150))
    poly(img, [(7, 8), (14, 8), (11, 14), (10, 14)], SAND[4])
    poly(img, [(5, 25), (16, 25), (12, 20), (9, 20)], SAND[4])
    line(img, [(10, 15), (10, 20)], SAND[3])
    outline(img, SAND_OUT)
    return img


def kindling_tome():
    def emblem(img, cx, cy):
        poly(img, [(cx, cy - 8), (cx + 5, cy + 2), (cx, cy + 6), (cx - 5, cy + 2)], FIRE[2])
        poly(img, [(cx, cy - 3), (cx + 2, cy + 2), (cx, cy + 4), (cx - 2, cy + 2)], FIRE[3])
    return book(EMBER, GOLD[3], emblem, EMBER_OUT)


def bubble_prison():
    def head(img, x, y):
        ellipse(img, (x - 8, y - 12, x + 4, y), with_alpha(SEA[4], 170))
        put(img, x - 5, y - 9, WHITE)
        put(img, x - 4, y - 10, WHITE)
        ellipse(img, (x + 2, y - 16, x + 6, y - 12), with_alpha(SEA[4], 170))
    return staff(36, CORAL, head, SEA_OUT, head_glow=hexc('8fe8ee'))


def stasis_shard():
    def head(img, x, y):
        poly(img, [(x - 1, y - 16), (x + 4, y - 6), (x - 1, y + 2), (x - 6, y - 6)], ICE[4])
        line(img, [(x - 1, y - 14), (x - 1, y)], ICE[5])
        for i in range(4):
            a = i / 4 * math.tau + 0.4
            put(img, round(x - 1 + math.cos(a) * 9), round(y - 7 + math.sin(a) * 9), ICE[5])
    return staff(38, STEEL, head, ICE_OUT, head_glow=hexc('c4ecff'))


def recall_scepter():
    def head(img, x, y):
        for a in range(0, 300, 6):
            put(img, round(x - 1 + math.cos(math.radians(a)) * 6), round(y - 6 + math.sin(math.radians(a)) * 6), ECHO[4])
        poly(img, [(x + 3, y - 12), (x + 7, y - 10), (x + 3, y - 7)], ECHO[4])
        ellipse(img, (x - 3, y - 8, x + 1, y - 4), ECHO[5])
    return staff(36, INK, head, ECHO_OUT, head_glow=hexc('c8b0ff'))


def inkwell():
    img = canvas(22, 26)
    rect(img, (7, 1, 14, 5), INK[2])
    poly(img, [(3, 8), (18, 8), (20, 24), (1, 24)], with_alpha(hexc('c8dce8'), 200))
    rect(img, (3, 12, 18, 23), INK[2])
    line(img, [(4, 12), (17, 12)], INK[4])
    line(img, [(15, 0), (8, 14)], PARCH[3])
    put(img, 15, 0, WHITE)
    outline(img, INK_OUT)
    return img


def nova_tome():
    def emblem(img, cx, cy):
        poly(img, [(cx, cy - 8), (cx + 2, cy - 2), (cx + 8, cy), (cx + 2, cy + 2), (cx, cy + 8), (cx - 2, cy + 2), (cx - 8, cy), (cx - 2, cy - 2)], STAR[4])
        put(img, cx, cy, WHITE)
    return glow(book(NIGHT, STAR[3], emblem, STAR_OUT), hexc('ffe9a0'), 1, 0.25)


def gravity_well():
    def head(img, x, y):
        ellipse(img, (x - 9, y - 13, x + 7, y + 3), VOID[3])
        ellipse(img, (x - 5, y - 9, x + 3, y - 1), VOID[0])
        for a in range(0, 360, 30):
            put(img, round(x - 1 + math.cos(math.radians(a)) * 10), round(y - 5 + math.sin(math.radians(a)) * 4), VOID[5])
    return staff(40, NIGHT, head, VOID_OUT, head_glow=hexc('a070e0'))


def shard_storm():
    def head(img, x, y):
        for i in range(5):
            a = i / 5 * math.tau
            poly(img, [(x - 1 + math.cos(a) * 3, y - 6 + math.sin(a) * 3), (x - 1 + math.cos(a + 0.3) * 10, y - 6 + math.sin(a + 0.3) * 10),
                       (x - 1 + math.cos(a - 0.2) * 9, y - 6 + math.sin(a - 0.2) * 9)], MIRROR[4])
        ellipse(img, (x - 3, y - 8, x + 1, y - 4), WHITE)
    return staff(40, MIRROR, head, MIRROR_OUT, head_glow=hexc('d2dbff'))


def ex_nihilo():
    def head(img, x, y):
        ellipse(img, (x - 10, y - 15, x + 8, y + 3), ORIGIN[5])
        ellipse(img, (x - 7, y - 12, x + 5, y), VOID[0])
        sparkle(img, x - 1, y - 6, ORIGIN[4], 2)
    return glow(staff(42, ORIGIN, head, ORIGIN_OUT), hexc('ffffff'), 1, 0.3)


# ================================================================== SUMMON
def owlet_staff():
    def head(img, x, y):
        ellipse(img, (x - 7, y - 11, x + 5, y + 1), WOOD[3])
        ellipse(img, (x - 5, y - 8, x - 2, y - 5), GOLD[3])
        ellipse(img, (x, y - 8, x + 3, y - 5), GOLD[3])
        put(img, x - 4, y - 7, DARK)
        put(img, x + 1, y - 7, DARK)
        poly(img, [(x - 7, y - 11), (x - 5, y - 14), (x - 4, y - 10)], WOOD[2])
        poly(img, [(x + 5, y - 11), (x + 3, y - 14), (x + 2, y - 10)], WOOD[2])
    return staff(34, WOOD, head, DARK)


def sun_obelisk_rod():
    def head(img, x, y):
        poly(img, [(x - 4, y + 2), (x - 1, y - 14), (x + 2, y + 2)], SAND[4])
        ellipse(img, (x - 4, y - 18, x + 2, y - 12), SUN[3])
    return staff(36, SAND, head, SAND_OUT, head_glow=hexc('ffd860'))


def ember_bat_staff():
    def head(img, x, y):
        poly(img, [(x - 10, y - 6), (x - 3, y - 9), (x - 1, y - 4), (x + 1, y - 9), (x + 8, y - 6), (x + 2, y - 1), (x - 4, y - 1)], EMBER[2])
        put(img, x - 2, y - 5, FIRE[3])
        put(img, x, y - 5, FIRE[3])
    return staff(34, EMBER, head, EMBER_OUT, head_glow=hexc('ff8030'))


def jellyfish_staff():
    def head(img, x, y):
        ellipse(img, (x - 8, y - 14, x + 6, y - 4), with_alpha(PINK[2], 220))
        for k in range(4):
            line(img, [(x - 6 + k * 4, y - 4), (x - 7 + k * 4, y + 2)], PINK[3])
        put(img, x - 3, y - 10, WHITE)
    return staff(36, SEA, head, SEA_OUT, head_glow=hexc('ffc2e6'))


def cryo_totem_rod():
    def head(img, x, y):
        rect(img, (x - 5, y - 14, x + 3, y), ICE[3])
        rect(img, (x - 4, y - 11, x - 2, y - 9), ICE[5])
        rect(img, (x, y - 11, x + 2, y - 9), ICE[5])
        line(img, [(x - 4, y - 5), (x + 2, y - 5)], ICE[1])
    return staff(36, STEEL, head, ICE_OUT, head_glow=hexc('c4ecff'))


def paper_crane_staff():
    def head(img, x, y):
        img.alpha_composite(paper_crane().resize((18, 14), 0), (x - 10, y - 14))
    return staff(36, INK, head, INK_OUT)


def starling_staff():
    def head(img, x, y):
        img.alpha_composite(starling(0), (x - 12, y - 16))
    return staff(38, NIGHT, head, STAR_OUT, head_glow=hexc('ffe9a0'))


def twin_mirror_staff():
    def head(img, x, y):
        poly(img, [(x - 8, y - 14), (x - 2, y - 14), (x - 2, y), (x - 8, y - 4)], MIRROR[4])
        poly(img, [(x, y - 14), (x + 6, y - 10), (x + 6, y), (x, y)], MIRROR[3])
        line(img, [(x - 7, y - 12), (x - 4, y - 6)], WHITE)
    return staff(40, MIRROR, head, MIRROR_OUT, head_glow=hexc('d2dbff'))


def progenitor_staff():
    def head(img, x, y):
        for r, c in [(8, ORIGIN[3]), (5, ORIGIN[4]), (2, WHITE)]:
            ellipse(img, (x - 1 - r, y - 7 - r, x - 1 + r, y - 7 + r), c)
        rainbowize(img, 0.15)
    return glow(staff(40, ORIGIN, head, ORIGIN_OUT), hexc('ffffff'), 1, 0.3)


# ================================================================== projectiles
def bouncing_cap():
    img = canvas(16, 14)
    ellipse(img, (0, 0, 15, 8), GLOW[3])
    shade_by_light(img, GLOW, (-1, -1))
    rect(img, (6, 8, 9, 13), STEM[3])
    put(img, 4, 3, GLOW[5])
    put(img, 10, 2, GLOW[5])
    outline(img, GLOW_OUT)
    return img


def molten_arc():
    img = canvas(40, 40)
    cx, cy = -6, 20
    for y in range(40):
        for x in range(40):
            d = math.hypot(x - cx, y - cy)
            ang = math.atan2(y - cy, x - cx)
            frac = (ang + 1.0) / 2.0
            if 0 <= frac <= 1:
                thick = 1 + 6 * math.sin(frac * math.pi)
                if 40 - thick <= d <= 40:
                    put(img, x, y, ramp_pick(FIRE, (d - (40 - thick)) / thick))
    return glow(img, hexc('ff8030'), 1, 0.4)


def whirlpool(i):
    img = canvas(70, 70)
    for t in range(0, 600):
        a = t / 600 * math.tau * 3 + i * 0.7
        r = 4 + t / 600 * 30
        c = SEA[5] if t % 40 < 10 else SEA[4] if t % 40 < 25 else SEA[3]
        put(img, round(35 + math.cos(a) * r), round(35 + math.sin(a) * r), with_alpha(c, 200))
    return img


def pixie_mote():
    img = canvas(14, 14)
    ellipse(img, (3, 3, 10, 10), PINK[3])
    ellipse(img, (5, 5, 8, 8), WHITE)
    sparkle(img, 7, 7, WHITE, 6)
    return glow(img, hexc('ffc2f0'), 1, 0.4)


def hanging_icicle():
    img = canvas(10, 22)
    poly(img, [(1, 0), (8, 0), (5, 21), (4, 21)], ICE[4])
    line(img, [(3, 1), (4, 16)], ICE[5])
    outline(img, ICE_OUT)
    return img


def ink_wave():
    img = canvas(36, 36)
    cx, cy = -4, 18
    for y in range(36):
        for x in range(36):
            d = math.hypot(x - cx, y - cy)
            ang = math.atan2(y - cy, x - cx)
            frac = (ang + 1.1) / 2.2
            if 0 <= frac <= 1:
                thick = 1 + 5 * math.sin(frac * math.pi)
                if 34 - thick <= d <= 34:
                    put(img, x, y, ramp_pick(INK[1:], (d - (34 - thick)) / thick))
    outline(img, INK_OUT)
    return img


def sun_disc():
    img = canvas(30, 30)
    ellipse(img, (6, 6, 23, 23), SUN[3])
    shade_by_light(img, SUN, (-1, -1))
    for i in range(8):
        a = i / 8 * math.tau
        poly(img, [(14.5 + math.cos(a - 0.2) * 9, 14.5 + math.sin(a - 0.2) * 9), (14.5 + math.cos(a) * 14, 14.5 + math.sin(a) * 14),
                   (14.5 + math.cos(a + 0.2) * 9, 14.5 + math.sin(a + 0.2) * 9)], SUN[4])
    return glow(img, hexc('ffd860'), 1, 0.4)


def crescent_moon():
    img = canvas(30, 30)
    ellipse(img, (2, 2, 27, 27), NIGHT[5])
    ellipse(img, (-4, 3, 20, 26), (0, 0, 0, 0))
    shade_by_light(img, ramp('3e4c88', '6070b8', '9aa8e0', 'd0d8ff', 'ffffff'), (1, -1))
    return glow(img, hexc('c0d0ff'), 1, 0.4)


def genesis_point():
    img = canvas(20, 20)
    sparkle(img, 10, 10, GOLD[3], 8)
    sparkle(img, 10, 10, WHITE, 4)
    ellipse(img, (7, 7, 13, 13), WHITE)
    return glow(img, hexc('fff4c0'), 2, 0.5)


def mushroom_bomb():
    img = canvas(16, 16)
    ellipse(img, (1, 2, 14, 15), GLOW[2])
    shade_by_light(img, GLOW, (-1, -1))
    rect(img, (6, 0, 9, 3), STEM[3])
    put(img, 5, 6, GLOW[5])
    put(img, 10, 9, GLOW[5])
    outline(img, GLOW_OUT)
    return img


def sand_serpent():
    img = canvas(12, 30)
    for y in range(4, 30):
        x = 6 + math.sin(y * 0.5) * 2
        for k in (-1, 0, 1):
            put(img, round(x + k), y, SAND[4] if k < 1 else SAND[3])
    ellipse(img, (2, 0, 9, 7), SAND[4])
    put(img, 4, 2, DARK)
    put(img, 7, 2, DARK)
    outline(img, SAND_OUT)
    return img


def type_glyph(i):
    img = canvas(12, 12)
    shapes = [
        [(2, 10), (6, 1), (10, 10)],
        [(2, 1), (2, 10), (9, 10)],
        [(10, 2), (2, 2), (2, 10), (10, 10)],
    ]
    line(img, shapes[i], INK[4], 2)
    return glow(img, hexc('9278cc'), 1, 0.4)


def full_stop():
    img = canvas(16, 16)
    ellipse(img, (1, 1, 14, 14), INK[1])
    shade_by_light(img, INK, (-1, -1))
    put(img, 5, 4, INK[5])
    outline(img, INK_OUT)
    return img


def comet_shot():
    img = canvas(16, 30)
    for y in range(30):
        w = max(0, (y - 4) / 26 * 5)
        for x in range(16):
            if abs(x - 7.5) <= w:
                put(img, x, 29 - y if False else y, with_alpha(STAR[4], int(80 + 175 * y / 29)))
    ellipse(img, (3, 20, 12, 29), STAR[5])
    return glow(img, hexc('ffe9a0'), 1, 0.4)


def overture_blast():
    img = canvas(40, 26)
    for x in range(40):
        h = int(2 + 10 * (x / 39) ** 0.7)
        for y in range(13 - h, 13 + h):
            put(img, x, y, with_alpha(PINK[2 + (abs(y - 13) < h // 2)], int(80 + 175 * x / 39)))
    ellipse(img, (26, 5, 39, 20), WHITE)
    return glow(img, hexc('ffc2e6'), 2, 0.4)


def firstlight_arrow():
    img = canvas(14, 34)
    line(img, [(7, 6), (7, 33)], with_alpha(GOLD[3], 200), 2)
    poly(img, [(7, 0), (12, 8), (2, 8)], WHITE)
    for y in range(10, 34, 4):
        put(img, 5, y, GOLD[3])
        put(img, 9, y + 2, GOLD[3])
    return glow(img, hexc('fff4c0'), 2, 0.45)


def dandelion_puff():
    img = canvas(20, 20)
    for i in range(16):
        a = i / 16 * math.tau
        line(img, [(10, 10), (10 + math.cos(a) * 8, 10 + math.sin(a) * 8)], with_alpha(WHITE, 200))
        put(img, round(10 + math.cos(a) * 9), round(10 + math.sin(a) * 9), WHITE)
    ellipse(img, (8, 8, 12, 12), hexc('d8d0a0'))
    return img


def dandelion_seed():
    img = canvas(8, 12)
    line(img, [(4, 4), (4, 11)], hexc('c8b890'))
    for dx in (-3, -1, 1, 3):
        line(img, [(4, 4), (4 + dx, 0)], WHITE)
    return img


def sand_grain():
    img = canvas(8, 8)
    ellipse(img, (1, 1, 6, 6), SAND[4])
    put(img, 2, 2, SAND[5])
    outline(img, SAND_OUT)
    return img


def kindling_bolt():
    img = canvas(18, 12)
    poly(img, [(0, 6), (10, 1), (17, 6), (10, 11)], FIRE[2])
    poly(img, [(6, 6), (12, 3), (16, 6), (12, 9)], FIRE[3])
    return glow(img, hexc('ff8030'), 1, 0.4)


def prison_bubble():
    img = canvas(24, 24)
    for y in range(24):
        for x in range(24):
            d = math.hypot(x - 11.5, y - 11.5)
            if d <= 11:
                a = 40 if d < 9 else 200
                put(img, x, y, with_alpha(SEA[4], a))
    for (x, y) in [(6, 6), (7, 5), (5, 7)]:
        put(img, x, y, WHITE)
    return img


def stasis_zone():
    img = canvas(30, 30)
    poly(img, [(15, 0), (22, 15), (15, 29), (8, 15)], ICE[4])
    shade_by_light(img, ICE, (-1, -1))
    line(img, [(15, 2), (15, 27)], ICE[5])
    outline(img, ICE_OUT)
    return glow(img, hexc('c4ecff'), 2, 0.4)


def recall_bolt():
    return orb(14, ECHO, ECHO_OUT, hexc('c8b0ff'))


def ink_pot():
    img = canvas(14, 16)
    rect(img, (4, 0, 9, 3), INK[2])
    ellipse(img, (1, 3, 12, 15), INK[2])
    shade_by_light(img, INK, (-1, -1))
    outline(img, INK_OUT)
    return img


def ink_puddle():
    img = canvas(110, 22)
    for x in range(110):
        h = int(3 + 6 * math.sin(math.pi * x / 109) + math.sin(x * 0.4) * 1.5)
        for y in range(22 - h, 22):
            put(img, x, y, INK[2] if y > 22 - h + 1 else INK[4])
    return img


def nova_star():
    img = canvas(20, 20)
    poly(img, [(10, 0), (12, 7), (20, 10), (12, 13), (10, 20), (8, 13), (0, 10), (8, 7)], STAR[4])
    ellipse(img, (7, 7, 13, 13), WHITE)
    return glow(img, hexc('ffe9a0'), 1, 0.4)


def black_hole():
    img = canvas(80, 80)
    for y in range(80):
        for x in range(80):
            d = math.hypot(x - 39.5, y - 39.5)
            if d < 16:
                put(img, x, y, VOID[0])
            elif d < 38:
                ang = math.atan2(y - 39.5, x - 39.5)
                swirl = (math.sin(ang * 3 + d * 0.3) + 1) / 2
                a = int(220 * (1 - (d - 16) / 22) * (0.4 + 0.6 * swirl))
                put(img, x, y, with_alpha(VOID[3 + int(swirl * 2)], max(0, a)))
    return img


def nihil_void():
    img = canvas(40, 40)
    for y in range(40):
        for x in range(40):
            d = math.hypot(x - 19.5, y - 19.5)
            if d < 9:
                put(img, x, y, VOID[0])
            elif d < 19:
                a = int(255 * (1 - (d - 9) / 10))
                put(img, x, y, with_alpha(ORIGIN[5] if d < 11 else VOID[4], a))
    return img


def owlet(i):
    img = canvas(22, 20)
    ellipse(img, (5, 4, 16, 18), WOOD[3])
    shade_by_light(img, WOOD, (-1, -1))
    wing_y = 6 if i == 0 else 10
    poly(img, [(5, 10), (0, wing_y), (4, 16)], WOOD[2])
    poly(img, [(16, 10), (21, wing_y), (17, 16)], WOOD[2])
    ellipse(img, (6, 6, 9, 9), GOLD[3])
    ellipse(img, (12, 6, 15, 9), GOLD[3])
    put(img, 8, 7, DARK)
    put(img, 13, 7, DARK)
    put(img, 10, 10, GOLD[2])
    poly(img, [(5, 4), (6, 1), (8, 4)], WOOD[2])
    poly(img, [(16, 4), (15, 1), (13, 4)], WOOD[2])
    outline(img, DARK)
    return img


def sun_obelisk():
    img = canvas(26, 50)
    poly(img, [(4, 49), (21, 49), (17, 10), (12, 2), (8, 10)], SAND[3])
    shade_by_light(img, SAND, (-1, -1))
    for y in (20, 30, 40):
        line(img, [(8, y), (17, y)], SAND[1])
    ellipse(img, (9, 5, 16, 12), SUN[3])
    put(img, 12, 8, WHITE)
    outline(img, SAND_OUT)
    return img


def cryo_totem():
    img = canvas(24, 44)
    rect(img, (4, 4, 19, 43), ICE[2])
    shade_by_light(img, ICE, (-1, -1))
    for oy in (6, 20):
        rect(img, (7, oy + 2, 9, oy + 4), ICE[5])
        rect(img, (14, oy + 2, 16, oy + 4), ICE[5])
        line(img, [(7, oy + 8), (16, oy + 8)], ICE[0])
    poly(img, [(4, 4), (0, 0), (8, 4)], ICE[4])
    poly(img, [(19, 4), (23, 0), (15, 4)], ICE[4])
    outline(img, ICE_OUT)
    return img


def ember_bat(i):
    img = canvas(20, 14)
    ellipse(img, (7, 4, 12, 11), EMBER[2])
    wy = [2, 6, 9][i]
    poly(img, [(8, 6), (0, wy), (3, 10), (7, 9)], EMBER[1])
    poly(img, [(11, 6), (19, wy), (16, 10), (12, 9)], EMBER[1])
    put(img, 8, 6, FIRE[3])
    put(img, 11, 6, FIRE[3])
    outline(img, EMBER_OUT)
    return img


def jellyfish(i):
    img = canvas(22, 26)
    top = 1 if i == 0 else 3
    ellipse(img, (2, top, 19, top + 12), with_alpha(PINK[2], 220))
    ellipse(img, (5, top + 2, 12, top + 7), with_alpha(PINK[3], 220))
    for k in range(5):
        for y in range(top + 12, 25):
            x = 4 + k * 3.5 + math.sin(y * 0.6 + k + i) * 1
            put(img, round(x), y, with_alpha(PINK[3], 200))
    put(img, 7, top + 4, WHITE)
    return img


def paper_crane():
    img = canvas(24, 18)
    poly(img, [(0, 10), (10, 8), (12, 0), (14, 8), (23, 6), (15, 12), (8, 13)], PAPER[3])
    poly(img, [(12, 0), (14, 8), (10, 8)], PAPER[4])
    line(img, [(8, 13), (12, 8)], PAPER[1])
    put(img, 22, 6, hexc('c03028'))
    outline(img, hexc('3a3630'))
    return img


def starling(i):
    img = canvas(22, 18)
    ellipse(img, (5, 6, 16, 14), NIGHT[3])
    wy = 2 if i == 0 else 9
    poly(img, [(8, 9), (2, wy), (9, 12)], NIGHT[4])
    poly(img, [(13, 9), (19, wy), (12, 12)], NIGHT[4])
    poly(img, [(16, 9), (21, 10), (16, 11)], STAR[3])
    for (x, y) in [(7, 8), (11, 11), (13, 7)]:
        put(img, x, y, STAR[4])
    put(img, 14, 9, WHITE)
    outline(img, STAR_OUT)
    return img


def mirror_half():
    img = canvas(20, 30)
    poly(img, [(2, 2), (17, 0), (18, 29), (2, 27)], MIRROR[3])
    shade_by_light(img, MIRROR, (-1, -1))
    line(img, [(5, 5), (12, 18)], WHITE)
    line(img, [(8, 4), (14, 13)], MIRROR[5])
    outline(img, MIRROR_OUT)
    return glow(img, hexc('d2dbff'), 1, 0.3)


def progenitor():
    img = canvas(30, 30)
    ellipse(img, (3, 3, 26, 26), ORIGIN[3])
    shade_by_light(img, ORIGIN, (-1, -1))
    ellipse(img, (10, 10, 19, 19), WHITE)
    rainbowize(img, 0.3)
    for i in range(4):
        a = i / 4 * math.tau
        put(img, round(14.5 + math.cos(a) * 12), round(14.5 + math.sin(a) * 12), WHITE)
    return img


def coin_shard(i):
    cols = [hexc('c87a40'), hexc('c8ccd4'), hexc('f0c850'), hexc('b8d8e8')]
    img = canvas(10, 10)
    poly(img, [(5, 0), (9, 5), (5, 9), (1, 5)], cols[i])
    put(img, 4, 3, WHITE)
    outline(img, DARK)
    return img


def bone_hand():
    img = canvas(22, 30)
    rect(img, (8, 16, 13, 29), BONE[3])
    for k in range(4):
        rect(img, (4 + k * 4, 2 + abs(k - 1.5) * 2, 6 + k * 4, 16), BONE[3])
        put(img, 5 + k * 4, 8, BONE[1])
    poly(img, [(2, 14), (5, 10), (6, 16)], BONE[3])
    outline(img, hexc('2a261c'))
    return img


def watcher_eye():
    img = canvas(18, 18)
    ellipse(img, (1, 3, 16, 14), WHITE)
    ellipse(img, (6, 5, 12, 12), STAR[3])
    ellipse(img, (8, 7, 10, 10), DARK)
    outline(img, STAR_OUT)
    return glow(img, hexc('ffe9a0'), 1, 0.3)


def watcher_bolt():
    img = canvas(8, 8)
    ellipse(img, (1, 1, 6, 6), STAR[4])
    put(img, 3, 3, WHITE)
    return glow(img, hexc('ffe9a0'), 1, 0.4)


def twin_shadow():
    img = canvas(20, 42)
    ellipse(img, (5, 0, 14, 10), VOID[4])
    rect(img, (5, 10, 14, 28), VOID[3])
    rect(img, (2, 12, 4, 24), VOID[3])
    rect(img, (15, 12, 17, 24), VOID[3])
    rect(img, (5, 28, 8, 41), VOID[3])
    rect(img, (11, 28, 14, 41), VOID[3])
    put(img, 8, 4, WHITE)
    put(img, 11, 4, WHITE)
    return img


def breadcrumb():
    img = canvas(8, 8)
    ellipse(img, (1, 2, 6, 6), hexc('e8c070'))
    put(img, 2, 3, hexc('fff0c0'))
    outline(img, hexc('4a3010'))
    return img


# ================================================================== accessories
def acc_tinder_box():
    img = canvas(26, 22)
    rect(img, (2, 6, 23, 20), WOOD[3])
    rect(img, (2, 4, 23, 8), WOOD[4])
    shade_by_light(img, WOOD, (-1, -1))
    rect(img, (10, 10, 15, 14), GOLD[3])
    poly(img, [(14, 4), (16, 0), (18, 4)], FIRE[3])
    outline(img, DARK)
    return img


def acc_magpie():
    img = canvas(26, 26)
    for t in range(22):
        x, y = 3 + t, 23 - t
        for k in range(-4, 5):
            if abs(k) <= 4 * math.sin(t / 22 * math.pi) + 0.5:
                put(img, x + k // 2, y + k // 2 + (k > 0), DARK if k < 0 else hexc('3a4aa0') if t > 12 else WHITE)
    line(img, [(2, 24), (24, 2)], hexc('8a8a8a'))
    put(img, 22, 6, GOLD[3])
    put(img, 20, 3, GOLD[3])
    outline(img, hexc('101018'))
    return img


def acc_bouncecap():
    img = canvas(26, 22)
    ellipse(img, (1, 2, 24, 14), GLOW[3])
    shade_by_light(img, GLOW, (-1, -1))
    rect(img, (9, 13, 16, 21), STEM[3])
    for x in range(8, 18, 3):
        put(img, x, 17, STEM[1])
    for (x, y) in [(6, 6), (14, 4), (19, 8)]:
        put(img, x, y, GLOW[5])
    outline(img, GLOW_OUT)
    return glow(img, hexc('5a9cff'), 1, 0.3)


def acc_snare():
    img = canvas(26, 26)
    for a in range(0, 360, 6):
        put(img, round(13 + math.cos(math.radians(a)) * 10), round(14 + math.sin(math.radians(a)) * 7), hexc('b09060'))
        put(img, round(13 + math.cos(math.radians(a)) * 9), round(14 + math.sin(math.radians(a)) * 6), hexc('8a6a40'))
    line(img, [(13, 7), (20, 0)], hexc('b09060'))
    rect(img, (11, 5, 15, 8), STEEL[3])
    outline(img, DARK)
    return img


def acc_chainlink():
    img = canvas(28, 26)
    poly(img, [(2, 2), (26, 2), (22, 14), (6, 14)], TURQ[3])
    shade_by_light(img, TURQ, (-1, -1))
    for i in range(4):
        for a in range(0, 360, 20):
            put(img, round(6 + i * 5 + math.cos(math.radians(a)) * 3), round(19 + math.sin(math.radians(a)) * 2), STEEL[3 + i % 2])
    outline(img, SAND_OUT)
    return img


def acc_execution():
    img = canvas(24, 28)
    rect(img, (4, 4, 19, 24), PARCH[3])
    ellipse(img, (2, 1, 21, 6), PARCH[2])
    ellipse(img, (2, 22, 21, 27), PARCH[2])
    line(img, [(7, 9), (16, 9)], BLOOD[2])
    line(img, [(7, 13), (14, 13)], INK[2])
    line(img, [(7, 17), (16, 17)], INK[2])
    poly(img, [(12, 19), (16, 23), (12, 27), (8, 23)], BLOOD[2])
    outline(img, hexc('2a1e10'))
    return img


def acc_bone_rattle():
    img = canvas(24, 28)
    line(img, [(12, 27), (12, 12)], BONE[2], 2)
    ellipse(img, (4, 2, 19, 14), BONE[3])
    shade_by_light(img, BONE, (-1, -1))
    for (x, y) in [(8, 6), (14, 6)]:
        rect(img, (x, y, x + 2, y + 2), DARK)
    line(img, [(9, 11), (14, 11)], BONE[1])
    outline(img, hexc('2a261c'))
    return img


def acc_glove():
    img = canvas(24, 26)
    rect(img, (5, 12, 18, 25), hexc('8a4a2a'))
    for k in range(4):
        rect(img, (5 + k * 3 + (k > 0), 2 + (k in (0, 3)) * 3, 7 + k * 3 + (k > 0), 12), hexc('a05a34'))
    poly(img, [(18, 14), (23, 10), (21, 18)], hexc('a05a34'))
    shade_by_light(img, ramp('4a2414', '6a3420', '8a4a2a', 'b8704a', 'e0a070'), (-1, -1))
    rect(img, (5, 20, 18, 22), PRISM_BAND)
    outline(img, DARK)
    return img


PRISM_BAND = hexc('d0c0ff')


def acc_lamp_oil():
    img = canvas(20, 28)
    rect(img, (7, 0, 12, 4), hexc('b08850'))
    rect(img, (8, 4, 11, 8), hexc('c8dce8'))
    ellipse(img, (1, 8, 18, 27), hexc('c8dce8'))
    ellipse(img, (2, 13, 17, 26), hexc('c89a30'))
    ellipse(img, (4, 15, 10, 21), hexc('f0d070'))
    poly(img, [(9, 0), (11, -3), (13, 0)], FIRE[3])
    outline(img, hexc('1a1a26'))
    return img


def acc_frozen_tear():
    img = canvas(20, 26)
    poly(img, [(10, 0), (17, 14), (15, 22), (10, 25), (5, 22), (3, 14)], ICE[3])
    shade_by_light(img, ICE, (-1, -1))
    put(img, 7, 12, WHITE)
    put(img, 7, 13, WHITE)
    outline(img, ICE_OUT)
    return glow(img, hexc('c4ecff'), 1, 0.35)


def acc_retribution():
    img = canvas(24, 28)
    for y in range(3, 26, 3):
        line(img, [(4, y), (19, y + 1)], hexc('c07a30'))
    rect(img, (10, 0, 13, 27), STEEL[2])
    line(img, [(18, 4), (14, 12), (20, 12), (15, 22)], ECHO[5], 2)
    outline(img, DARK)
    return glow(img, hexc('a68cff'), 1, 0.3)


def acc_strings():
    img = canvas(26, 26)
    line(img, [(2, 4), (24, 4)], WOOD[3], 2)
    line(img, [(8, 2), (18, 6)], WOOD[3], 2)
    for x in (5, 12, 20):
        line(img, [(x, 6), (x + (x - 12) // 3, 24)], with_alpha(VOID[5], 220))
    ellipse(img, (9, 18, 16, 25), VOID[4])
    outline(img, DARK)
    return img


def acc_errata():
    img = canvas(24, 26)
    poly(img, [(3, 2), (20, 1), (21, 24), (4, 25)], PARCH[3])
    for y in (6, 10, 14, 18):
        line(img, [(6, y), (17, y)], INK[2])
    line(img, [(6, 10), (17, 10)], BLOOD[2])
    line(img, [(14, 13), (19, 7)], BLOOD[3])
    outline(img, hexc('2a1e10'))
    return img


def acc_meteor_anklet():
    img = canvas(26, 22)
    for a in range(0, 360, 4):
        put(img, round(13 + math.cos(math.radians(a)) * 10), round(11 + math.sin(math.radians(a)) * 5), GOLD[3])
    ellipse(img, (9, 12, 17, 20), NIGHT[3])
    shade_by_light(img, NIGHT, (-1, -1))
    put(img, 12, 14, FIRE[3])
    line(img, [(17, 14), (24, 8)], FIRE[2])
    outline(img, STAR_OUT)
    return img


def acc_watcher():
    img = canvas(26, 26)
    ellipse(img, (2, 6, 23, 19), WHITE)
    ellipse(img, (8, 6, 17, 19), STAR[3])
    ellipse(img, (11, 9, 14, 15), DARK)
    for i in range(6):
        a = i / 6 * math.tau
        put(img, round(12.5 + math.cos(a) * 12), round(12.5 + math.sin(a) * 12), GOLD[3])
    outline(img, STAR_OUT)
    return glow(img, hexc('ffe9a0'), 1, 0.3)


def acc_abacus():
    img = canvas(28, 24)
    rect(img, (1, 1, 26, 22), WOOD[2])
    rect(img, (3, 3, 24, 20), (0, 0, 0, 0))
    for r in range(4):
        line(img, [(3, 5 + r * 4), (24, 5 + r * 4)], STEEL[3])
        for b in range(3):
            ellipse(img, (5 + b * 3 + r * 2, 4 + r * 4, 7 + b * 3 + r * 2, 6 + r * 4), LUNAR[3 + b % 2])
    outline(img, DARK)
    return glow(img, hexc('5ae0c0'), 1, 0.25)


def acc_horizon():
    img = canvas(28, 28)
    for y in range(28):
        for x in range(28):
            d = math.hypot(x - 13.5, y - 13.5)
            if d < 6:
                put(img, x, y, VOID[0])
            elif d < 13:
                put(img, x, y, with_alpha(VOID[3 if (d + math.atan2(y - 13.5, x - 13.5) * 2) % 3 < 1.5 else 4], int(255 * (1 - (d - 6) / 7))))
    for a in range(0, 360, 8):
        put(img, round(13.5 + math.cos(math.radians(a)) * 6), round(13.5 + math.sin(math.radians(a)) * 6), LUNAR[4])
    return img


def acc_twin_soul():
    img = canvas(26, 26)
    ellipse(img, (2, 6, 15, 21), MIRROR[4])
    ellipse(img, (10, 4, 23, 19), with_alpha(VOID[4], 200))
    put(img, 7, 11, DARK)
    put(img, 17, 9, WHITE)
    outline(img, MIRROR_OUT)
    return glow(img, hexc('d2dbff'), 1, 0.3)


def acc_mimic_mask():
    img = canvas(26, 24)
    poly(img, [(2, 4), (24, 4), (22, 16), (13, 22), (4, 16)], MIRROR[3])
    shade_by_light(img, MIRROR, (-1, -1))
    ellipse(img, (6, 8, 11, 12), DARK)
    ellipse(img, (15, 8, 20, 12), DARK)
    for x in range(8, 19, 2):
        put(img, x, 17, WHITE)
    line(img, [(13, 4), (13, 21)], PINK[2])
    outline(img, MIRROR_OUT)
    return img


def acc_origin():
    img = canvas(26, 26)
    for r in (11, 7):
        for a in range(0, 360, 5):
            put(img, round(12.5 + math.cos(math.radians(a)) * r), round(12.5 + math.sin(math.radians(a)) * r), GOLD[3] if r == 11 else ORIGIN[4])
    sparkle(img, 12, 12, WHITE, 4)
    line(img, [(12, 12), (23, 3)], GOLD[3])
    return glow(img, hexc('fff4c0'), 2, 0.4)


# ================================================================== main
def main():
    W = 'Content/Items/Weapons/'
    melee = {
        'HeartwoodSplitter': heartwood_splitter(), 'GlowcapMace': glowcap_mace(), 'SandstrideScimitar': sandstride_scimitar(),
        'Forgebrand': forgebrand(), 'RiptideTrident': riptide_trident_item(), 'GlimmerSaber': glimmer_saber(), 'Hoarfrost': hoarfrost_item(),
        'ReturningRefrain': refrain_boomerang(), 'Palimpsest': palimpsest(), 'SkyfallMaul': skyfall_maul(), 'Eventide': eventide(),
        'Mirrorpike': mirrorpike_item(), 'Genesis': genesis(),
    }
    ranged = {
        'WoodpeckerRepeater': woodpecker(), 'SporeMortar': spore_mortar(), 'Sidewinder': sidewinder(), 'Cinderspitter': cinderspitter(),
        'LeviathanHarpoon': leviathan_harpoon(), 'Kaleidoscope': kaleidoscope(), 'FrostboreRifle': frostbore(), 'EchoChamber': echo_chamber(),
        'Typesetter': typesetter(), 'CometCaller': comet_caller(), 'Overture': overture(), 'SevenYears': seven_years(), 'Firstlight': firstlight(),
    }
    magic = {
        'DandelionWand': dandelion_wand(), 'LumenLamp': lumen_lamp(), 'HourglassOfSand': hourglass(), 'KindlingTome': kindling_tome(),
        'BubblePrison': bubble_prison(), 'StasisShard': stasis_shard(), 'RecallScepter': recall_scepter(), 'Inkwell': inkwell(),
        'NovaTome': nova_tome(), 'GravityWell': gravity_well(), 'ShardStorm': shard_storm(), 'ExNihilo': ex_nihilo(),
    }
    summon = {
        'OwletStaff': owlet_staff(), 'MycelialLash': whip_icon(STEM, GLOW, GLOW[4], GLOW_OUT), 'SunObeliskRod': sun_obelisk_rod(),
        'EmberBatStaff': ember_bat_staff(), 'JellyfishStaff': jellyfish_staff(), 'ChorusLash': whip_icon(INK, ECHO, ECHO[5], ECHO_OUT),
        'CryoTotemRod': cryo_totem_rod(), 'PaperCraneStaff': paper_crane_staff(), 'StarlingStaff': starling_staff(),
        'Fortissimo': whip_icon(INK, PINK, PINK[3], INK_OUT), 'TwinMirrorStaff': twin_mirror_staff(), 'ProgenitorStaff': progenitor_staff(),
    }
    for folder, group in (('Melee', melee), ('Ranged', ranged), ('Magic', magic), ('Summon', summon)):
        for name, img in group.items():
            save(img, f'{W}{folder}/{name}')

    C = 'Content/Items/Consumables/'
    save(potion(ramp('c89a50', 'f0d090')), C + 'BreadcrumbPotion')
    save(potion(ramp('3a2e50', '7a6a90')), C + 'ShroudPotion')
    save(potion(ramp('a02010', 'ff7040')), C + 'OverkillPotion')
    save(potion(ramp('2a70b0', '90d8ff')), C + 'RipplePotion')
    save(potion(ramp('a07820', 'ffe090')), C + 'RewindPotion')

    A = 'Content/Items/Accessories/'
    accs = {
        'TinderBox': acc_tinder_box(), 'MagpieFeather': acc_magpie(), 'Bouncecap': acc_bouncecap(), 'HuntersSnare': acc_snare(),
        'ChainlinkSash': acc_chainlink(), 'ExecutionScroll': acc_execution(), 'BoneRattle': acc_bone_rattle(), 'DuelistsGlove': acc_glove(),
        'LampOilFlask': acc_lamp_oil(), 'FrozenTear': acc_frozen_tear(), 'RetributionCoil': acc_retribution(), 'PuppeteersStrings': acc_strings(),
        'ErrataSlip': acc_errata(), 'MeteorAnklet': acc_meteor_anklet(), 'WatchersEye': acc_watcher(), 'CelestialAbacus': acc_abacus(),
        'EventHorizon': acc_horizon(), 'TwinSoul': acc_twin_soul(), 'MimicsMask': acc_mimic_mask(), 'PointOfOrigin': acc_origin(),
    }
    for name, img in accs.items():
        save(img, A + name)

    P = 'Content/Projectiles/Friendly/'
    projs = {
        'BouncingCap': bouncing_cap(), 'MoltenArc': molten_arc(), 'RiptideTridentProjectile': spear_proj(riptide_trident_item()),
        'Whirlpool': frames(whirlpool, 3), 'PixieMote': pixie_mote(), 'HoarfrostYoyo': hoarfrost_item().resize((16, 16), 0),
        'HangingIcicle': hanging_icicle(), 'RefrainBoomerang': refrain_boomerang(), 'InkWave': ink_wave(), 'MeteorMaul': meteor_maul_proj(),
        'SunDisc': sun_disc(), 'CrescentMoon': crescent_moon(), 'MirrorpikeProjectile': spear_proj(mirrorpike_item(), 68),
        'GenesisPoint': genesis_point(), 'MushroomBomb': mushroom_bomb(), 'SandSerpent': sand_serpent(),
        'LeviathanHarpoonProj': harpoon_proj(), 'TypeGlyph': frames(type_glyph, 3), 'FullStop': full_stop(), 'CometShot': ImageOps.flip(comet_shot()),
        'OvertureBlast': overture_blast(), 'FirstlightArrow': firstlight_arrow(), 'DandelionPuff': dandelion_puff(),
        'DandelionSeed': dandelion_seed(), 'SandGrain': sand_grain(), 'KindlingBolt': kindling_bolt(), 'PrisonBubble': prison_bubble(),
        'StasisZone': stasis_zone(), 'RecallBolt': recall_bolt(), 'InkPot': ink_pot(), 'InkPuddle': ink_puddle(), 'NovaStar': nova_star(),
        'BlackHole': black_hole(), 'NihilVoid': nihil_void(), 'OwletMinion': frames(owlet, 2),
        'MycelialLashProjectile': whip_sheet(STEM, GLOW, lambda im, top: (ellipse(im, (0, top + 2, 9, top + 10), GLOW[3]), rect(im, (4, top + 10, 5, top + 17), STEM[3])), GLOW_OUT),
        'ChorusLashProjectile': whip_sheet(INK, ECHO, lambda im, top: im.alpha_composite(sonic_note().resize((10, 14), 0), (0, top + 2)), ECHO_OUT),
        'FortissimoProjectile': whip_sheet(INK, PINK, lambda im, top: (poly(im, [(4, top), (9, top + 9), (4, top + 17), (0, top + 9)], PINK[3]), put(im, 4, top + 8, WHITE)), INK_OUT),
        'SunObelisk': sun_obelisk(), 'CryoTotem': cryo_totem(), 'EmberBat': frames(ember_bat, 3), 'JellyfishMinion': frames(jellyfish, 2),
        'PaperCrane': paper_crane(), 'StarlingMinion': frames(starling, 2), 'MirrorHalf': mirror_half(), 'ProgenitorMinion': progenitor(),
        'CoinShard': frames(coin_shard, 4), 'BoneHand': bone_hand(), 'WatcherEye': watcher_eye(), 'WatcherBolt': watcher_bolt(),
        'TwinShadow': twin_shadow(), 'Breadcrumb': breadcrumb(),
    }
    for name, img in projs.items():
        save(img, P + name)

    B = 'Content/Buffs/'
    save(buff_icon(owlet(0)), B + 'OwletBuff')
    save(buff_icon(ember_bat(0)), B + 'EmberBatBuff')
    save(buff_icon(jellyfish(0)), B + 'JellyfishBuff')
    save(buff_icon(paper_crane()), B + 'PaperCraneBuff')
    save(buff_icon(starling(0)), B + 'StarlingBuff')
    save(buff_icon(mirror_half()), B + 'TwinMirrorBuff')
    save(buff_icon(progenitor()), B + 'ProgenitorBuff')
    save(symbol_buff(INK, lambda im: im.alpha_composite(ink_pot(), (9, 8)), INK_OUT, debuff=True), B + 'Inked')
    save(symbol_buff(WOOD, lambda im: im.alpha_composite(acc_snare().resize((22, 22), 0), (5, 5)), DARK, debuff=True), B + 'Snared')
    save(symbol_buff(SEA, lambda im: im.alpha_composite(prison_bubble(), (4, 4)), SEA_OUT, debuff=True), B + 'Bubbled')
    save(symbol_buff(NIGHT, lambda im: (line(im, [(16, 6), (16, 22)], FIRE[3], 3), poly(im, [(9, 19), (23, 19), (16, 27)], FIRE[3])), STAR_OUT, debuff=True), B + 'Slammed')
    save(symbol_buff(GLOW, lambda im: im.alpha_composite(bouncing_cap(), (8, 9)), GLOW_OUT, debuff=True), B + 'MycelialTag')
    save(symbol_buff(ECHO, lambda im: im.alpha_composite(sonic_note().resize((16, 16), 0), (8, 8)), ECHO_OUT, debuff=True), B + 'ChorusTag')
    save(symbol_buff(PINK, lambda im: (poly(im, [(16, 6), (24, 16), (16, 26), (8, 16)], WHITE)), INK_OUT, debuff=True), B + 'FortissimoTag')
    save(symbol_buff(WOOD, lambda im: [im.alpha_composite(breadcrumb(), (6 + k * 7, 20 - k * 4)) for k in range(3)], DARK), B + 'BreadcrumbBuff')
    save(symbol_buff(VOID, lambda im: im.alpha_composite(twin_shadow().resize((10, 21), 0), (11, 6)), VOID_OUT), B + 'ShroudBuff')
    save(symbol_buff(BLOOD, lambda im: (line(im, [(8, 24), (24, 8)], WHITE, 2), line(im, [(8, 8), (24, 24)], WHITE, 2)), DARK), B + 'OverkillBuff')
    save(symbol_buff(SEA, lambda im: [ellipse(im, (16 - r, 16 - r, 16 + r, 16 + r), with_alpha(SEA[5], 255)) or ellipse(im, (17 - r, 17 - r, 15 + r, 15 + r), SEA[2]) for r in (10, 6, 2)], SEA_OUT), B + 'RippleBuff')
    rewind_icon = lambda im: (poly(im, [(6, 16), (15, 9), (15, 23)], GOLD[3]), poly(im, [(15, 16), (24, 9), (24, 23)], GOLD[3]))
    save(symbol_buff(GOLD, rewind_icon, STAR_OUT), B + 'RewindBuff')
    save(symbol_buff(GOLD, rewind_icon, STAR_OUT, debuff=True), B + 'RewindCooldown')
    save(symbol_buff(ICE, lambda im: im.alpha_composite(acc_frozen_tear(), (6, 3)), ICE_OUT), B + 'Encased')
    print('wave 5 sprites generated')


if __name__ == '__main__':
    main()
