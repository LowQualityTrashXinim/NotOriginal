"""Wave 6 item, buff and projectile sprites (imported by generate_wave6.py)."""
import math
import os
import sys

from PIL import ImageOps

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403
from generate import ramp_pick, sword, gun, bag, orb, buff_icon, WOOD, LEAF, LIFE, ECHO, MIRROR, PINK, GOLD, STEEL, DARK, ECHO_OUT, MIRROR_OUT  # noqa: E402
from generate_wave2 import book, whip_sheet, whip_icon, potion, symbol_buff, bow, sonic_note, GLOW, STEM, SEA, CORAL, PARCH, INK, WHITE, GLOW_OUT, SEA_OUT, INK_OUT  # noqa: E402
from generate_wave3 import EMBER, FIRE, ICE, STAR, NIGHT, EMBER_OUT, ICE_OUT, STAR_OUT, sparkle  # noqa: E402
from generate_wave4 import SAND, TURQ, ORIGIN, CHLORO, MECH, SAND_OUT, ORIGIN_OUT, hue, rainbowize, frames  # noqa: E402
from generate_wave5 import staff, LUNAR, VOID, BONE, PAPER, SUN, BLOOD, VOID_OUT  # noqa: E402

LOAM = ramp('2a1a0e', '4e3018', '7a4c26', 'a8723e', 'd0a068')
WISP = ramp('0c2a26', '17544a', '2f9a84', '6ae6c8', 'c8fff0')
MOSS = ramp('1a2a14', '2e4a22', '4a7a30', '78b048', 'b4e080')
STONE = ramp('24242a', '44444c', '6a6a74', '9a9aa4', 'c8c8d0')
KNIGHT = ramp('1c2234', '38425e', '5e6c92', '98a6cc', 'd8e0f6')
BRASS = ramp('3a2408', '6e4614', 'a8742a', 'dcac4c', 'fae29a')
PETAL = ramp('5a1838', '9a2c60', 'd8508e', 'f494c0', 'ffd8ea')
GILT = ramp('3a2a08', '7a5a10', 'c49a20', 'f0d050', 'fff4b0')
ECLIPSE = ramp('140a24', '2e1650', '5a2a90', '9a5ad0', 'd8b0ff')
CHART = ramp('0e1a30', '1e3660', '3a64a0', '74a6dc', 'c4e2ff')
HOLY = ramp('6a5a30', 'a89458', 'e0d098', 'fff4d0', 'ffffff')
LOAM_OUT = hexc('160c06')
WISP_OUT = hexc('06140f')
MOSS_OUT = hexc('0c1408')
KNIGHT_OUT = hexc('0c1020')
BRASS_OUT = hexc('1c1004')
PETAL_OUT = hexc('2a0a1a')
GILT_OUT = hexc('1c1404')
ECLIPSE_OUT = hexc('0a0414')
CHART_OUT = hexc('060c1a')
HOLY_OUT = hexc('3a3220')


def sw(size, blade, handle, guard, out, bw=6, glow_c=None, fuller=None, extra=None):
    img = sword(size, (4, size - 4), 8, 9, bw + 2, size - 8, bw, blade[1:], handle[:4], guard, out, edge_ramp=blade[3:], fuller=fuller, extra=extra)
    return glow(img, glow_c, 1, 0.3) if glow_c else img


# ================================================================== melee
def clawpick():
    img = canvas(40, 40)
    line(img, [(4, 36), (24, 16)], WOOD[2], 3)
    for k in range(3):
        a = -0.9 + k * 0.45
        for r in range(6, 16):
            put(img, round(26 + math.cos(a + r * 0.05) * r), round(14 - math.sin(a + r * 0.05) * r * 0.9), BONE[3 if r < 12 else 4])
    ellipse(img, (20, 10, 30, 20), LOAM[3])
    shade_by_light(img, LOAM, (-1, -1))
    outline(img, LOAM_OUT)
    return img


def wickblade():
    def fuller(u):
        return WISP[3]
    img = sw(44, ramp('2a2a30', '4a4a56', '7a7a8a', 'b0b0c0', 'e0e0ea'), WOOD, GOLD, DARK, 5, hexc('6ae6c8'), fuller)
    sparkle(img, 36, 7, WISP[4], 2)
    return img


def mossmaul():
    img = canvas(52, 52)
    line(img, [(4, 48), (30, 22)], WOOD[2], 4)
    poly(img, [(20, 14), (36, 0), (51, 16), (36, 32)], STONE[2])
    shade_by_light(img, STONE, (-1, -1))
    for (x, y) in [(26, 12), (32, 8), (40, 14), (36, 22), (30, 20)]:
        ellipse(img, (x - 2, y - 2, x + 2, y + 1), MOSS[3])
    outline(img, MOSS_OUT)
    return img


def riposte():
    def hw(u):
        if u < 8:
            return 1.5
        if u < 10:
            return 4
        return 1.6 * (1 - (u - 10) / 28) + 0.4
    def col(u, v):
        if u < 8:
            return ramp_pick(WOOD, 0.6 - v * 0.2)
        if u < 10:
            return GOLD[3]
        return ramp_pick(KNIGHT[2:], 0.6 - v * 0.3)
    img = canvas(40, 40)
    diag_blade(img, (4, 36), 38, hw, col)
    for a in range(0, 360, 20):
        put(img, round(9 + math.cos(math.radians(a)) * 4), round(31 + math.sin(math.radians(a)) * 4), GOLD[2])
    outline(img, KNIGHT_OUT)
    return img


def gear(size, r, rim, hub, teeth=10):
    img = canvas(size, size)
    c = (size - 1) / 2
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c)
            a = math.atan2(y - c, x - c)
            outer = c - 3 + (2 if math.cos(a * teeth) > 0.3 else 0)
            if d <= outer and d >= c * 0.35:
                put(img, x, y, r[3] if d > c - 5 else r[2])
    ellipse(img, (c - c * 0.35, c - c * 0.35, c + c * 0.35, c + c * 0.35), hub)
    put(img, round(c), round(c), r[4])
    outline(img, rim)
    return img


def gearsaw():
    return gear(30, BRASS, BRASS_OUT, STEEL[2], 12)


def petalstorm():
    def fuller(u):
        return PETAL[3]
    img = sw(50, ramp('3a5a2a', '5a8a3a', 'f494c0', 'ffc0dc', 'ffe8f2'), CHLORO, PETAL, PETAL_OUT, 6, hexc('f494c0'), fuller)
    for (x, y) in [(40, 6), (34, 14), (45, 12)]:
        ellipse(img, (x - 1, y - 1, x + 1, y + 1), PETAL[4])
    return img


def khopesh_kings():
    img = canvas(48, 48)
    line(img, [(4, 44), (14, 34)], GILT[1], 3)
    rect(img, (12, 31, 18, 35), TURQ[3])
    for t in range(0, 46):
        a = t / 46
        x = 15 + a * 28
        y = 32 - a * 22 - math.sin(a * math.pi) * 10
        for k in range(-3, 4):
            put(img, round(x + k * 0.5), round(y + k), GILT[4] if k < -1 else GILT[3] if k < 2 else GILT[2])
    outline(img, GILT_OUT)
    return glow(img, hexc('f0d050'), 1, 0.25)


def umbra_edge():
    def fuller(u):
        return SUN[3] if int(u) % 2 else ECLIPSE[3]
    img = sw(58, ramp('140a24', '3a1a60', '7a4ab0', 'f0d080', 'fff0c0'), ECLIPSE, GOLD, ECLIPSE_OUT, 7, hexc('d8b0ff'), fuller)
    return img


def meridian():
    def fuller(u):
        return CHART[4] if int(u) % 6 == 0 else CHART[2]
    img = sw(60, CHART, MECH, GOLD, CHART_OUT, 7, hexc('c4e2ff'), fuller)
    for x in range(8, 56, 8):
        put(img, x, 58 - x, WHITE)
    return img


def apotheosis():
    def fuller(u):
        return GOLD[3] if int(u) % 5 == 0 else WHITE
    img = sw(70, HOLY, HOLY, GOLD, HOLY_OUT, 9, hexc('fff4d0'), fuller)
    for a in range(0, 360, 10):
        put(img, round(14 + math.cos(math.radians(a)) * 8), round(56 + math.sin(math.radians(a)) * 3), GOLD[3])
    return glow(img, hexc('ffffff'), 1, 0.25)


def shamblers_club():
    img = canvas(40, 40)
    line(img, [(4, 36), (22, 18)], STEM[2], 4)
    ellipse(img, (16, 6, 34, 22), GLOW[2])
    shade_by_light(img, GLOW, (-1, -1))
    for (x, y) in [(20, 10), (27, 9), (29, 16), (22, 17)]:
        put(img, x, y, GLOW[5])
    outline(img, GLOW_OUT)
    return img


def echo_knight_blade():
    def fuller(u):
        return ECHO[4]
    return sw(46, KNIGHT, MECH, ECHO, KNIGHT_OUT, 6, hexc('bca8ff'), fuller)


# ================================================================== ranged
def pebble_shotsling():
    img = canvas(26, 26)
    line(img, [(4, 22), (13, 13)], WOOD[3], 3)
    line(img, [(13, 13), (8, 4)], WOOD[3], 2)
    line(img, [(13, 13), (22, 8)], WOOD[3], 2)
    line(img, [(8, 4), (22, 8)], hexc('c8b890'))
    for (x, y) in [(13, 5), (16, 6)]:
        ellipse(img, (x - 1, y - 1, x + 1, y + 1), STONE[3])
    outline(img, LOAM_OUT)
    return img


def wispfire_bow():
    def deco(img):
        ellipse(img, (1, 18, 7, 24), WISP[3])
        put(img, 4, 20, WISP[4])
    return glow(bow(44, ramp('1a1a20', '3a3a44', '6a6a7a', '9a9aaa', 'd0d0dc'), WISP[4], DARK, deco), hexc('6ae6c8'), 1, 0.25)


def thornspitter():
    img = gun(50, 24, MOSS, LEAF, MOSS_OUT, 18)
    for x in range(14, 34, 4):
        put(img, x, 4, MOSS[1])
        put(img, x + 1, 3, MOSS[1])
    return img


def duelists_longbow():
    def deco(img):
        rect(img, (2, 24, 6, 28), KNIGHT[3])
        for y in (4, 48):
            put(img, 13, y, GOLD[3])
    return bow(54, KNIGHT, WHITE, KNIGHT_OUT, deco)


def escapement():
    img = gun(52, 24, BRASS, STEEL, BRASS_OUT, 18)
    g = gear(12, BRASS, BRASS_OUT, STEEL[2], 8)
    img.alpha_composite(g, (16, 0))
    return img


def pollen_cannon():
    img = gun(54, 26, CHLORO, PETAL, DARK, 16)
    ellipse(img, (38, 0, 52, 12), PETAL[3])
    for i in range(5):
        a = i / 5 * math.tau
        put(img, round(45 + math.cos(a) * 5), round(6 + math.sin(a) * 5), PETAL[4])
    return img


def sunbarge_bow():
    def deco(img):
        ellipse(img, (0, 22, 8, 30), SUN[3])
        put(img, 3, 25, WHITE)
    return glow(bow(54, GILT, SUN[4], GILT_OUT, deco), hexc('ffd860'), 1, 0.25)


def corona_rifle():
    img = gun(62, 26, ECLIPSE, SUN, ECLIPSE_OUT, 24)
    for a in range(0, 360, 20):
        put(img, round(24 + math.cos(math.radians(a)) * 5), round(5 + math.sin(math.radians(a)) * 5), SUN[3])
    ellipse(img, (21, 2, 27, 8), ECLIPSE[0])
    return img


def sextant_gun():
    img = gun(52, 24, CHART, GOLD, CHART_OUT, 18)
    for a in range(200, 340, 6):
        put(img, round(22 + math.cos(math.radians(a)) * 9), round(10 + math.sin(math.radians(a)) * 9), GOLD[3])
    line(img, [(22, 10), (16, 2)], GOLD[3])
    return img


def last_rites():
    img = gun(64, 28, HOLY, GOLD, HOLY_OUT, 24)
    rect(img, (24, 0, 26, 8), GOLD[3])
    rect(img, (21, 3, 29, 4), GOLD[3])
    return glow(img, hexc('fff4d0'), 1, 0.3)


def jackal_fangs():
    img = canvas(24, 24)
    for i, off in enumerate((0, 5, 10)):
        poly(img, [(4 + off, 20 - off // 2), (10 + off, 4 + off // 3), (12 + off, 6 + off // 3), (7 + off, 21 - off // 2)], BONE[3 + i % 2])
    outline(img, SAND_OUT)
    return img


def hollow_longbow():
    def deco(img):
        for y in range(6, 42, 6):
            put(img, 3, y, ECHO[4])
    return glow(bow(48, ramp('140a24', '2e2048', '4e3a7a', '7a64b0', 'bca8ff'), ECHO[4], ECHO_OUT, deco), hexc('bca8ff'), 1, 0.25)


# ================================================================== magic
def geode_wand():
    def head(img, x, y):
        poly(img, [(x - 1, y - 12), (x + 4, y - 5), (x - 1, y + 1), (x - 6, y - 5)], ECLIPSE[3])
        line(img, [(x - 1, y - 10), (x - 1, y - 1)], ECLIPSE[4])
        ellipse(img, (x - 5, y - 2, x + 3, y + 3), LOAM[3])
    return staff(34, LOAM, head, LOAM_OUT, hexc('9a5ad0'))


def wisp_lantern():
    img = canvas(22, 30)
    line(img, [(11, 0), (11, 4)], STONE[3])
    rect(img, (5, 4, 16, 6), STONE[2])
    rect(img, (4, 7, 17, 25), with_alpha(WISP[3], 170))
    ellipse(img, (7, 11, 14, 21), WISP[4])
    ellipse(img, (9, 13, 12, 18), WHITE)
    rect(img, (5, 26, 16, 28), STONE[2])
    outline(img, WISP_OUT)
    return glow(img, hexc('6ae6c8'), 2, 0.4)


def wildgrowth_tome():
    def emblem(img, cx, cy):
        for t in range(16):
            put(img, round(cx - 7 + t), round(cy + 4 - math.sin(t * 0.6) * 4), MOSS[4])
        put(img, cx - 2, cy - 4, LEAF[4])
        put(img, cx + 3, cy - 2, LEAF[4])
    return book(MOSS, GOLD[3], emblem, MOSS_OUT)


def feint_tome():
    def emblem(img, cx, cy):
        line(img, [(cx - 6, cy + 4), (cx, cy - 2), (cx - 3, cy - 2), (cx + 6, cy - 6)], KNIGHT[4], 2)
    return book(KNIGHT, GOLD[3], emblem, KNIGHT_OUT)


def chrono_spark():
    def head(img, x, y):
        g = gear(16, BRASS, BRASS_OUT, STEEL[3], 8)
        img.alpha_composite(g, (x - 9, y - 14))
    return staff(38, BRASS, head, BRASS_OUT, hexc('fae29a'))


def bloomheart_staff():
    def head(img, x, y):
        for i in range(6):
            a = i / 6 * math.tau
            ellipse(img, (x - 1 + math.cos(a) * 5 - 3, y - 6 + math.sin(a) * 5 - 3, x - 1 + math.cos(a) * 5 + 3, y - 6 + math.sin(a) * 5 + 3), PETAL[3])
        ellipse(img, (x - 4, y - 9, x + 2, y - 3), BLOOD[3])
    return staff(40, CHLORO, head, PETAL_OUT, hexc('f494c0'))


def book_of_dead():
    def emblem(img, cx, cy):
        ellipse(img, (cx - 5, cy - 6, cx + 5, cy + 3), BONE[3])
        put(img, cx - 2, cy - 2, DARK)
        put(img, cx + 2, cy - 2, DARK)
        line(img, [(cx - 2, cy + 2), (cx + 2, cy + 2)], DARK)
    return book(ramp('1a1008', '3a2a10', '6a5020', 'a08040', 'd0b070'), TURQ[3], emblem, GILT_OUT)


def duskflare_tome():
    def emblem(img, cx, cy):
        ellipse(img, (cx - 6, cy - 6, cx + 6, cy + 6), SUN[3])
        ellipse(img, (cx - 3, cy - 6, cx + 8, cy + 5), ECLIPSE[0])
    return glow(book(ECLIPSE, SUN[3], emblem, ECLIPSE_OUT), hexc('d8b0ff'), 1, 0.25)


def atlas_elsewhere():
    def emblem(img, cx, cy):
        for a in range(0, 360, 8):
            put(img, round(cx + math.cos(math.radians(a)) * 7), round(cy + math.sin(math.radians(a)) * 7), CHART[4])
        line(img, [(cx - 7, cy), (cx + 7, cy)], CHART[3])
        line(img, [(cx, cy - 7), (cx, cy + 7)], CHART[3])
    return book(CHART, GOLD[3], emblem, CHART_OUT, 30, 34)


def scripture():
    def emblem(img, cx, cy):
        for r in (8, 4):
            for a in range(0, 360, 12):
                put(img, round(cx + math.cos(math.radians(a)) * r), round(cy + math.sin(math.radians(a)) * r), GOLD[3])
        put(img, cx, cy, WHITE)
    return glow(book(HOLY, GOLD[3], emblem, HOLY_OUT, 30, 34), hexc('ffffff'), 1, 0.3)


def twigsnap_wand():
    def head(img, x, y):
        line(img, [(x - 1, y), (x + 4, y - 8)], WOOD[3], 2)
        line(img, [(x + 1, y - 4), (x - 5, y - 9)], WOOD[3], 1)
        put(img, x + 4, y - 9, LEAF[4])
        put(img, x - 5, y - 10, LEAF[4])
    return staff(30, WOOD, head, DARK, None, 14)


def phantom_quill():
    img = canvas(28, 28)
    for t in range(22):
        x, y = 4 + t, 24 - t
        w = math.sin(t / 22 * math.pi) * 4
        for k in range(-int(w), int(w) + 1):
            put(img, x + k // 2, y + k // 2 + (k > 0), INK[3] if k < 0 else INK[4])
    line(img, [(2, 26), (8, 20)], INK[1], 2)
    outline(img, INK_OUT)
    return glow(img, hexc('9278cc'), 1, 0.3)


def sunstaff():
    def head(img, x, y):
        ellipse(img, (x - 7, y - 13, x + 5, y - 1), SUN[3])
        for i in range(8):
            a = i / 8 * math.tau
            put(img, round(x - 1 + math.cos(a) * 9), round(y - 7 + math.sin(a) * 9), SUN[4])
    return staff(38, GILT, head, GILT_OUT, hexc('ffd860'))


# ================================================================== summon
def summon_staff(shaft, out, glow_c, head_fn, size=36):
    return staff(size, shaft, head_fn, out, glow_c)


def burrowling_staff():
    def head(img, x, y):
        ellipse(img, (x - 7, y - 10, x + 5, y + 1), LOAM[3])
        ellipse(img, (x - 2, y - 6, x + 2, y - 3), PINK[2])
        put(img, x - 4, y - 7, DARK)
    return summon_staff(LOAM, LOAM_OUT, None, head)


def keepers_censer():
    def head(img, x, y):
        line(img, [(x - 1, y), (x - 1, y + 4)], STONE[3])
        ellipse(img, (x - 6, y - 12, x + 4, y - 1), GOLD[2])
        ellipse(img, (x - 4, y - 10, x + 2, y - 3), WISP[4])
    return summon_staff(STONE, WISP_OUT, hexc('6ae6c8'), head)


def mossling_staff():
    def head(img, x, y):
        ellipse(img, (x - 7, y - 11, x + 5, y + 1), MOSS[3])
        put(img, x - 4, y - 6, LIFE[1])
        put(img, x, y - 6, LIFE[1])
    return summon_staff(WOOD, MOSS_OUT, None, head)


def squires_banner():
    img = canvas(36, 36)
    line(img, [(4, 34), (26, 4)], WOOD[3], 2)
    poly(img, [(24, 4), (34, 8), (30, 14), (34, 20), (20, 16)], KNIGHT[3])
    shade_by_light(img, KNIGHT, (-1, -1))
    put(img, 27, 11, GOLD[3])
    outline(img, KNIGHT_OUT)
    return img


def clockwork_rod():
    def head(img, x, y):
        img.alpha_composite(gear(14, BRASS, BRASS_OUT, STEEL[3], 8), (x - 8, y - 12))
    return summon_staff(MECH, BRASS_OUT, None, head)


def pod_staff():
    def head(img, x, y):
        ellipse(img, (x - 6, y - 12, x + 4, y), CHLORO[3])
        line(img, [(x - 1, y - 12), (x - 1, y)], CHLORO[1])
        put(img, x - 4, y - 7, PETAL[3])
    return summon_staff(CHLORO, DARK, hexc('f494c0'), head)


def canopic_staff():
    def head(img, x, y):
        rect(img, (x - 5, y - 10, x + 3, y), BONE[3])
        ellipse(img, (x - 5, y - 14, x + 3, y - 8), GILT[3])
        line(img, [(x - 5, y - 5), (x + 3, y - 5)], TURQ[3])
    return summon_staff(GILT, GILT_OUT, None, head)


def mothlight_staff():
    def head(img, x, y):
        poly(img, [(x - 1, y - 6), (x - 10, y - 14), (x - 8, y - 2)], SUN[3])
        poly(img, [(x - 1, y - 6), (x + 8, y - 14), (x + 6, y - 2)], ECLIPSE[3])
        line(img, [(x - 1, y - 10), (x - 1, y)], DARK)
    return summon_staff(ECLIPSE, ECLIPSE_OUT, hexc('d8b0ff'), head, 38)


def compass_rose_staff():
    def head(img, x, y):
        for i in range(4):
            a = i / 4 * math.tau
            poly(img, [(x - 1, y - 7), (x - 1 + math.cos(a) * 10, y - 7 + math.sin(a) * 10), (x - 1 + math.cos(a + 0.5) * 3, y - 7 + math.sin(a + 0.5) * 3)], CHART[4 if i % 2 else 3])
        put(img, x - 1, y - 7, GOLD[3])
    return summon_staff(CHART, CHART_OUT, hexc('c4e2ff'), head, 40)


def choir_staff():
    def head(img, x, y):
        for a in range(0, 360, 10):
            put(img, round(x - 1 + math.cos(math.radians(a)) * 7), round(y - 9 + math.sin(math.radians(a)) * 3), GOLD[3])
        poly(img, [(x - 1, y - 6), (x - 9, y - 2), (x - 6, y + 2)], WHITE)
        poly(img, [(x - 1, y - 6), (x + 7, y - 2), (x + 4, y + 2)], WHITE)
    return glow(summon_staff(HOLY, HOLY_OUT, None, head, 40), hexc('ffffff'), 1, 0.3)


def wraithbell():
    img = canvas(26, 30)
    poly(img, [(8, 6), (18, 6), (23, 24), (3, 24)], BRASS[3])
    shade_by_light(img, BRASS, (-1, -1))
    rect(img, (11, 2, 15, 6), BRASS[2])
    ellipse(img, (10, 23, 16, 28), BRASS[1])
    outline(img, BRASS_OUT)
    return glow(img, hexc('c8fff0'), 1, 0.3)


def drone_remote():
    img = canvas(24, 30)
    rect(img, (4, 6, 19, 28), MECH[2])
    shade_by_light(img, MECH, (-1, -1))
    line(img, [(15, 6), (19, 0)], MECH[3])
    ellipse(img, (7, 10, 16, 18), hexc('ff6060'))
    for (x, y) in [(7, 22), (12, 22), (16, 22)]:
        put(img, x, y, BRASS[3])
    outline(img, DARK)
    return img


# ================================================================== accessories
def acc_generic(shape, r, out, accent=None, glow_c=None):
    img = canvas(26, 26)
    if shape == 'gem':
        poly(img, [(13, 2), (23, 11), (13, 24), (3, 11)], r[3])
    elif shape == 'round':
        ellipse(img, (3, 3, 22, 22), r[3])
    elif shape == 'charm':
        line(img, [(13, 0), (13, 6)], GOLD[3])
        ellipse(img, (5, 6, 20, 23), r[3])
    elif shape == 'heart':
        ellipse(img, (2, 3, 13, 14), r[3])
        ellipse(img, (12, 3, 23, 14), r[3])
        poly(img, [(2, 10), (23, 10), (12, 23)], r[3])
    elif shape == 'band':
        for a in range(0, 360, 3):
            for rr in (9, 10, 11):
                put(img, round(12.5 + math.cos(math.radians(a)) * rr), round(12.5 + math.sin(math.radians(a)) * rr * 0.7), r[3 if rr == 10 else 2])
    shade_by_light(img, r, (-1, -1))
    if accent:
        accent(img)
    outline(img, out)
    return glow(img, glow_c, 1, 0.3) if glow_c else img


def heartwood_seed():
    return acc_generic('round', WOOD, DARK, lambda im: (line(im, [(13, 3), (13, 0)], LEAF[3]), put(im, 14, 0, LEAF[4]), put(im, 9, 9, LIFE[1])), hexc('8ef25a'))


def spore_sac():
    return acc_generic('round', GLOW, GLOW_OUT, lambda im: [put(im, x, y, GLOW[5]) for (x, y) in [(8, 8), (15, 10), (11, 16), (17, 17)]], hexc('5a9cff'))


def matriarchs_veil():
    img = canvas(28, 24)
    poly(img, [(2, 4), (26, 4), (21, 22), (7, 22)], with_alpha(SAND[4], 220))
    for y in range(8, 22, 4):
        line(img, [(5, y), (23, y)], TURQ[3])
    rect(img, (2, 2, 26, 4), GILT[3])
    put(img, 14, 12, TURQ[4])
    outline(img, SAND_OUT)
    return img


def cracked_bell():
    img = canvas(26, 26)
    poly(img, [(8, 4), (18, 4), (23, 21), (3, 21)], EMBER[3])
    shade_by_light(img, EMBER, (-1, -1))
    line(img, [(12, 6), (14, 11), (11, 15), (13, 20)], DARK)
    ellipse(img, (10, 20, 16, 25), EMBER[1])
    outline(img, EMBER_OUT)
    return glow(img, hexc('ff8030'), 1, 0.25)


def sirens_heart():
    return acc_generic('heart', SEA, SEA_OUT, lambda im: (put(im, 8, 7, WHITE), line(im, [(6, 14), (19, 14)], CORAL[3])), hexc('8fe8ee'))


def prism_core():
    img = acc_generic('gem', ramp('5a5a66', '9a9aa8', 'd0d0dc', 'f4f4fa', 'ffffff'), ORIGIN_OUT)
    return glow(rainbowize(img, 0.55), hexc('ffffff'), 1, 0.3)


def frozen_heart():
    return acc_generic('heart', ICE, ICE_OUT, lambda im: (put(im, 8, 7, WHITE), line(im, [(12, 5), (12, 18)], ICE[5])), hexc('c4ecff'))


def annotated_codex():
    def emblem(img, cx, cy):
        for k in range(4):
            line(img, [(cx - 6, cy - 6 + k * 4), (cx + 4, cy - 6 + k * 4)], INK[3])
        line(img, [(cx + 6, cy - 7), (cx + 2, cy + 7)], BLOOD[3])
    return book(PARCH, GOLD[3], emblem, hexc('2a1e10'), 24, 28)


def heralds_feather():
    img = canvas(26, 26)
    for t in range(20):
        x, y = 4 + t, 22 - t
        w = math.sin(t / 20 * math.pi) * 4
        for k in range(-int(w), int(w) + 1):
            put(img, x + k // 2, y + k // 2 + (k > 0), STAR[3] if k < 0 else STAR[4])
    line(img, [(3, 24), (22, 4)], NIGHT[4])
    sparkle(img, 22, 4, WHITE, 2)
    outline(img, STAR_OUT)
    return glow(img, hexc('ffe9a0'), 1, 0.3)


def hollow_mirror():
    img = canvas(24, 28)
    ellipse(img, (2, 2, 21, 21), GOLD[2])
    ellipse(img, (4, 4, 19, 19), MIRROR[3])
    shade_by_light(img, MIRROR, (-1, -1))
    line(img, [(7, 8), (12, 15)], WHITE)
    rect(img, (10, 21, 13, 27), GOLD[2])
    ellipse(img, (8, 8, 15, 15), with_alpha(VOID[0], 160))
    outline(img, MIRROR_OUT)
    return img


def first_page():
    img = canvas(24, 28)
    poly(img, [(3, 2), (18, 2), (21, 6), (21, 26), (3, 26)], ORIGIN[4])
    poly(img, [(18, 2), (21, 6), (18, 6)], ORIGIN[2])
    for y in (10, 14, 18):
        line(img, [(6, y), (17, y)], ORIGIN[2])
    put(img, 6, 6, GOLD[3])
    outline(img, ORIGIN_OUT)
    return glow(img, hexc('ffffff'), 1, 0.3)


def loam_heart():
    return acc_generic('heart', LOAM, LOAM_OUT, lambda im: [put(im, x, y, STONE[3]) for (x, y) in [(7, 8), (15, 9), (12, 15)]])


def keepers_wick():
    img = canvas(20, 28)
    rect(img, (7, 10, 12, 27), with_alpha(hexc('f0ead0'), 255))
    poly(img, [(9, 2), (12, 8), (9, 10), (7, 7)], WISP[4])
    put(img, 9, 7, WHITE)
    line(img, [(9, 9), (9, 11)], DARK)
    outline(img, WISP_OUT)
    return glow(img, hexc('6ae6c8'), 2, 0.4)


def colossus_bark():
    return acc_generic('round', ramp('2a1a10', '4e3020', '6e4a30', '8e6a48', 'b8946a'), MOSS_OUT,
                       lambda im: [ellipse(im, (x - 2, y - 2, x + 2, y + 1), MOSS[3]) for (x, y) in [(8, 9), (16, 12), (11, 17)]])


def riposte_charm():
    img = acc_generic('charm', KNIGHT, KNIGHT_OUT, lambda im: (line(im, [(8, 18), (17, 9)], WHITE), line(im, [(8, 9), (17, 18)], WHITE)))
    return img


def mainspring():
    img = canvas(26, 26)
    for t in range(0, 400):
        a = t / 400 * math.tau * 3.5
        r = 2 + t / 400 * 9
        put(img, round(13 + math.cos(a) * r), round(13 + math.sin(a) * r), BRASS[3 if t % 30 < 20 else 4])
    outline(img, BRASS_OUT)
    return img


def bloom_seed():
    return acc_generic('round', PETAL, PETAL_OUT, lambda im: (line(im, [(13, 3), (16, 0)], CHLORO[3]), put(im, 9, 9, WHITE)), hexc('f494c0'))


def sovereigns_cartouche():
    img = canvas(18, 30)
    ellipse(img, (2, 2, 15, 27), GILT[3])
    shade_by_light(img, GILT, (-1, -1))
    ellipse(img, (4, 4, 13, 25), TURQ[2])
    for y in (8, 13, 18):
        line(img, [(6, y), (11, y)], GILT[4])
    put(img, 8, 22, SUN[4])
    outline(img, GILT_OUT)
    return img


def eclipse_scale():
    img = canvas(26, 26)
    poly(img, [(13, 2), (23, 12), (13, 24), (3, 12)], SUN[3])
    poly(img, [(13, 2), (23, 12), (13, 24)], ECLIPSE[3])
    shade_by_light(img, SUN, (-1, -1))
    outline(img, ECLIPSE_OUT)
    return glow(img, hexc('d8b0ff'), 1, 0.3)


def cartographers_compass():
    img = canvas(26, 26)
    ellipse(img, (2, 2, 23, 23), GOLD[2])
    ellipse(img, (4, 4, 21, 21), CHART[1])
    poly(img, [(13, 4), (15, 12), (13, 13), (11, 12)], BLOOD[3])
    poly(img, [(13, 21), (15, 13), (13, 12), (11, 13)], WHITE)
    outline(img, CHART_OUT)
    return img


def halo_forsaken():
    img = canvas(28, 20)
    for a in range(0, 360, 2):
        for rr in (10, 11):
            put(img, round(14 + math.cos(math.radians(a)) * rr * 1.2), round(10 + math.sin(math.radians(a)) * rr * 0.6), GOLD[3] if rr == 10 else HOLY[3])
    line(img, [(10, 6), (8, 2)], VOID[3])
    return glow(img, hexc('fff4d0'), 2, 0.45)


def upgrade(base, accent_ramp, out, glow_c):
    """Upgrades: a framed medallion that combines two motifs."""
    img = canvas(28, 28)
    ellipse(img, (1, 1, 26, 26), GOLD[2])
    ellipse(img, (3, 3, 24, 24), accent_ramp[1])
    inner = base().resize((18, 18), 0)
    img.alpha_composite(inner, (5, 5))
    outline(img, out)
    return glow(img, glow_c, 1, 0.3)


def acc_tinder():
    img = canvas(26, 22)
    rect(img, (2, 6, 23, 20), WOOD[3])
    shade_by_light(img, WOOD, (-1, -1))
    poly(img, [(14, 4), (16, 0), (18, 4)], FIRE[3])
    outline(img, DARK)
    return img


# ================================================================== projectiles & minions
def h_orb():
    img = canvas(16, 16)
    for y in range(16):
        for x in range(16):
            d = math.hypot(x - 7.5, y - 7.5)
            if d < 7.5:
                put(img, x, y, with_alpha(WHITE, int(255 * min(1, (7.5 - d) / 3.5))))
    return img


def h_shard():
    img = canvas(10, 20)
    poly(img, [(5, 0), (9, 8), (5, 19), (1, 8)], WHITE)
    return img


def h_wave():
    img = canvas(26, 40)
    for x in range(26):
        h = int(36 * math.sin(math.pi * x / 25) ** 0.7)
        for y in range(40 - h, 40):
            put(img, x, y, with_alpha(WHITE, int(120 + 135 * (y - (40 - h)) / max(1, h))))
    return img


def thorn_bush():
    img = canvas(40, 26)
    for i in range(7):
        x0 = 3 + i * 5
        h = 10 + (i * 7) % 12
        line(img, [(x0, 25), (x0 + 2, 25 - h)], MOSS[3 if i % 2 else 2], 2)
        put(img, x0 + 3, 25 - h + 2, BONE[3])
        put(img, x0 - 1, 25 - h + 5, BONE[3])
    outline(img, MOSS_OUT)
    return img


def burrowling_creature(w=22, h=22, i=0):
    img = canvas(w, h)
    ellipse(img, (2, 6 + i, w - 3, h - 2), LOAM[3])
    shade_by_light(img, LOAM, (-1, -1))
    ellipse(img, (0, 10 + i, 6, 15 + i), PINK[2])
    put(img, 6, 9 + i, DARK)
    for k in range(3):
        line(img, [(4 + k * 4, h - 2), (3 + k * 4, h)], BONE[3])
    outline(img, LOAM_OUT)
    return img


def mossling():
    img = canvas(24, 24)
    ellipse(img, (2, 2, 21, 21), MOSS[3])
    shade_by_light(img, MOSS, (-1, -1))
    for (x, y) in [(6, 6), (16, 5), (14, 15)]:
        put(img, x, y, LEAF[4])
    put(img, 8, 11, LIFE[1])
    put(img, 14, 11, LIFE[1])
    outline(img, MOSS_OUT)
    return img


def squire():
    img = canvas(26, 30)
    rect(img, (8, 8, 17, 22), KNIGHT[3])
    ellipse(img, (8, 1, 17, 10), KNIGHT[4])
    rect(img, (9, 5, 16, 6), DARK)
    line(img, [(17, 14), (25, 10)], STEEL[4], 2)
    rect(img, (8, 22, 11, 29), KNIGHT[2])
    rect(img, (14, 22, 17, 29), KNIGHT[2])
    poly(img, [(3, 10), (8, 10), (8, 20), (5, 22), (3, 18)], GOLD[2])
    outline(img, KNIGHT_OUT)
    return flip(img)


def flip(img):
    return ImageOps.mirror(img)


def moth(i, w=26, h=22, left=SUN, right=ECLIPSE, out=ECLIPSE_OUT):
    img = canvas(w, h)
    wy = 2 if i == 0 else 6
    poly(img, [(w // 2, h // 2), (1, wy), (3, h - 3)], left[3])
    poly(img, [(w // 2, h // 2), (w - 2, wy), (w - 4, h - 3)], right[3])
    ellipse(img, (w // 2 - 2, 4, w // 2 + 2, h - 3), DARK)
    outline(img, out)
    return img


def choir_angel():
    img = canvas(28, 34)
    poly(img, [(10, 12), (18, 12), (22, 33), (6, 33)], HOLY[3])
    shade_by_light(img, HOLY, (-1, -1))
    ellipse(img, (9, 3, 18, 12), HOLY[4])
    for a in range(0, 360, 12):
        put(img, round(13.5 + math.cos(math.radians(a)) * 6), round(2 + math.sin(math.radians(a)) * 2), GOLD[3])
    poly(img, [(10, 14), (0, 8), (3, 22)], WHITE)
    poly(img, [(18, 14), (27, 8), (24, 22)], WHITE)
    outline(img, HOLY_OUT)
    return img


def keeper_lantern():
    img = canvas(26, 30)
    line(img, [(13, 0), (13, 5)], STONE[3])
    poly(img, [(6, 6), (20, 6), (18, 26), (8, 26)], with_alpha(WISP[3], 170))
    ellipse(img, (9, 11, 17, 21), WISP[4])
    rect(img, (5, 5, 21, 7), GOLD[2])
    rect(img, (7, 26, 19, 28), GOLD[2])
    outline(img, WISP_OUT)
    return glow(img, hexc('6ae6c8'), 2, 0.4)


def compass_sentry():
    img = canvas(26, 30)
    ellipse(img, (1, 3, 25, 27), GOLD[2])
    ellipse(img, (3, 5, 23, 25), CHART[1])
    for i in range(4):
        a = i / 4 * math.tau
        poly(img, [(13, 15), (13 + math.cos(a) * 9, 15 + math.sin(a) * 9), (13 + math.cos(a + 0.6) * 3, 15 + math.sin(a + 0.6) * 3)], CHART[4])
    outline(img, CHART_OUT)
    return glow(img, hexc('c4e2ff'), 1, 0.3)


def clock_sentry():
    img = canvas(30, 36)
    rect(img, (6, 20, 23, 35), MECH[2])
    shade_by_light(img, MECH, (-1, -1))
    img.alpha_composite(gear(22, BRASS, BRASS_OUT, STEEL[3], 10), (4, 0))
    outline(img, BRASS_OUT)
    return img


def pod_sentry():
    img = canvas(30, 32)
    ellipse(img, (3, 2, 26, 26), CHLORO[3])
    shade_by_light(img, CHLORO, (-1, -1))
    poly(img, [(10, 4), (15, 0), (20, 4)], PETAL[3])
    line(img, [(14, 26), (14, 31)], CHLORO[1], 3)
    outline(img, DARK)
    return img


def canopic_jar():
    img = canvas(24, 34)
    rect(img, (4, 12, 19, 33), BONE[3])
    shade_by_light(img, BONE, (-1, -1))
    ellipse(img, (3, 2, 20, 15), GILT[3])
    put(img, 8, 8, DARK)
    put(img, 14, 8, DARK)
    for y in (18, 24, 29):
        line(img, [(5, y), (18, y)], TURQ[3])
    outline(img, GILT_OUT)
    return img


def shade_whip_tip(img, top):
    poly(img, [(4, top), (8, top + 9), (4, top + 17), (0, top + 9)], MIRROR[4])
    put(img, 4, top + 8, VOID[0])
