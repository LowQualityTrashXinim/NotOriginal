"""Wave 7 magic sprites. Run from the mod root: python3 tools/sprites/gen7_magic.py"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403,E402
from generate import save, GOLD, STEEL, DARK, WOOD, LEAF  # noqa: E402
from generate_wave2 import book, SEA, CORAL, INK, PARCH, SEA_OUT, INK_OUT  # noqa: E402
from generate_wave3 import EMBER, FIRE, ICE, STAR, NIGHT, EMBER_OUT, ICE_OUT, sparkle, bell_shape  # noqa: E402
from generate_wave4 import CHLORO, MECH, rainbowize  # noqa: E402
from generate_wave5 import staff, BONE, SUN, VOID, LUNAR, VOID_OUT  # noqa: E402
from gen6_items import LOAM, WISP, MOSS, STONE, BRASS, PETAL, GILT, ECLIPSE, HOLY, CHART, LOAM_OUT, WISP_OUT, MOSS_OUT, BRASS_OUT, PETAL_OUT, GILT_OUT, ECLIPSE_OUT, HOLY_OUT, CHART_OUT  # noqa: E402

D = 'Content/Items/Weapons/Magic/'
HELL = ramp('2a0a04', '5a1408', '9a2a0c', 'e05a10', 'ffa040')
GLASS = ramp('3a5a6a', '6a94a8', 'a0d0e0', 'd8f4ff', 'ffffff')
SHADOW = ramp('120a1a', '2a1638', '4a2a5e', '6e4a86', 'a07ab8')
NEBULA = ramp('2a0a2a', '5a1a5a', '9a3a9a', 'e070d0', 'ffc0f4')
PRISM = ramp('2a2a34', '505060', '8a8aa0', 'c4c4d8', 'f4f4ff')
SILK = ramp('140a24', '2e1650', '5a2a90', '9a5ad0', 'd8b0ff')


def gem_head(r, size=4, glow_c=None):
    def head(img, x, y):
        poly(img, [(x, y - size - 1), (x + size + 1, y), (x, y + size + 1), (x - size - 1, y)], r[3])
        put(img, x - 1, y - 1, r[4])
    return head


def orb_head(r, rad=4):
    def head(img, x, y):
        ellipse(img, (x - rad, y - rad, x + rad, y + rad), r[3])
        put(img, x - 1, y - 2, r[4])
        put(img, x - 2, y - 1, r[4])
    return head


def tinderwand():
    def head(img, x, y):
        ellipse(img, (x - 2, y - 2, x + 2, y + 2), FIRE[2])
        put(img, x + 1, y - 4, FIRE[3])
        put(img, x, y - 3, FIRE[3])
        put(img, x, y - 1, FIRE[4])
    return staff(36, WOOD, head, DARK, hexc('ff9a30'))


def glass_wand():
    return staff(36, STEEL, gem_head(GLASS, 5), hexc('1a2a34'), hexc('d8f4ff'))


def loamcaller():
    def head(img, x, y):
        poly(img, [(x - 5, y + 3), (x - 1, y - 6), (x + 5, y - 2), (x + 3, y + 5)], LOAM[3])
        put(img, x, y - 2, LOAM[4])
        put(img, x - 2, y + 1, LOAM[1])
    return staff(38, WOOD, head, LOAM_OUT)


def wishing_wand():
    def head(img, x, y):
        pts = []
        for k in range(10):
            a = -math.pi / 2 + k * math.pi / 5
            r = 6 if k % 2 == 0 else 2.6
            pts.append((x + math.cos(a) * r, y + math.sin(a) * r))
        poly(img, pts, STAR[3])
        put(img, x, y, STAR[5])
    return staff(36, GOLD, head, hexc('1c1404'), hexc('fff4c0'))


def candlelight_codex():
    def emblem(img, cx, cy):
        rect(img, (cx - 2, cy - 2, cx + 1, cy + 7), hexc('f0e8d0'))
        poly(img, [(cx - 1, cy - 9), (cx + 2, cy - 4), (cx - 1, cy - 3), (cx - 3, cy - 5)], WISP[3])
        put(img, cx - 1, cy - 5, WISP[4])
    return glow(book(ramp('1a2a26', '2a4a42', '3e6e62', '5a9a88', '8acab8'), GOLD[3], emblem, WISP_OUT), hexc('6ae6c8'), 1, 0.2)


def siphon_rod():
    def head(img, x, y):
        ellipse(img, (x - 4, y - 4, x + 4, y + 4), hexc('a01a2a'))
        ellipse(img, (x - 2, y - 2, x + 1, y + 1), hexc('ff5a6a'))
        line(img, [(x - 6, y + 2), (x - 3, y - 1)], SHADOW[3])
        line(img, [(x + 2, y + 6), (x + 5, y + 3)], SHADOW[3])
    return staff(38, SHADOW, head, hexc('0a0410'), hexc('ff4a5a'))


def heatshimmer_tome():
    def emblem(img, cx, cy):
        for k in range(3):
            line(img, [(cx - 6, cy - 5 + k * 5), (cx - 2, cy - 7 + k * 5), (cx + 2, cy - 5 + k * 5), (cx + 6, cy - 7 + k * 5)], SUN[3])
    return book(ramp('3a2a10', '6a5020', 'a8843a', 'e0c070', 'fff0c0'), FIRE[2], emblem, GILT_OUT)


def carillon_staff():
    def head(img, x, y):
        b = bell_shape(14, 14, EMBER, EMBER_OUT)
        img.alpha_composite(b, (x - 7, y - 8))
    return staff(40, EMBER, head, EMBER_OUT, None, 22)


def hanging_bell():
    return bell_shape(22, 24, EMBER, EMBER_OUT)


def necromancers_primer():
    def emblem(img, cx, cy):
        ellipse(img, (cx - 5, cy - 6, cx + 5, cy + 3), BONE[3])
        rect(img, (cx - 3, cy + 2, cx + 3, cy + 5), BONE[3])
        put(img, cx - 2, cy - 2, DARK)
        put(img, cx + 2, cy - 2, DARK)
        put(img, cx, cy + 3, DARK)
    return book(ramp('1a1414', '2e2222', '4a3434', '6a4a4a', '8a6a6a'), BONE[3], emblem, DARK)


def brimfire_censer():
    img = canvas(36, 36)
    line(img, [(18, 0), (18, 12)], STEEL[3])
    ellipse(img, (9, 12, 27, 28), HELL[2])
    rect(img, (9, 18, 27, 20), HELL[1])
    shade_by_light(img, HELL, (-1, -1))
    for x in (13, 18, 23):
        put(img, x, 15, FIRE[3])
    outline(img, EMBER_OUT)
    return glow(img, hexc('ff7a30'), 1, 0.3)


def twilight_duality():
    def emblem(img, cx, cy):
        ellipse(img, (cx - 6, cy - 6, cx + 6, cy + 6), hexc('fff0c0'))
        for y in range(cy - 6, cy + 7):
            for x in range(cx, cx + 7):
                if (x - cx) ** 2 + (y - cy) ** 2 <= 36:
                    put(img, x, y, VOID[3])
    return book(ramp('1a1a2a', '2e2e46', '4a4a6a', '6e6e94', '9a9ac0'), GOLD[3], emblem, DARK)


def abyssal_conch():
    img = canvas(32, 28)
    for t in range(0, 360, 2):
        a = math.radians(t)
        r = 3 + t / 360 * 9
        x = 14 + math.cos(a) * r
        y = 14 + math.sin(a) * r * 0.8
        ellipse(img, (x - 2, y - 2, x + 2, y + 2), CORAL[3])
    poly(img, [(20, 8), (30, 4), (28, 14), (22, 18)], CORAL[3])
    shade_by_light(img, CORAL, (-1, -1))
    put(img, 28, 6, SEA[4])
    outline(img, hexc('2a0a10'))
    return img


def spectral_lattice():
    def head(img, x, y):
        for k in range(-5, 6):
            put(img, x + k, y, PRISM[3])
            put(img, x, y + k, PRISM[3])
        ellipse(img, (x - 2, y - 2, x + 2, y + 2), PRISM[4])
    return glow(rainbowize(staff(38, PRISM, head, DARK), 0.6), hexc('ffffff'), 1, 0.25)


def geomancers_prism():
    def head(img, x, y):
        poly(img, [(x - 1, y - 8), (x + 4, y - 1), (x, y + 5), (x - 5, y - 1)], hexc('c87aff'))
        poly(img, [(x - 1, y - 6), (x + 2, y - 1), (x - 1, y + 2)], hexc('f0c8ff'))
    return staff(38, MECH, head, DARK, hexc('e0a0ff'))


def fairy_ring_staff():
    def head(img, x, y):
        for a in range(0, 360, 20):
            put(img, round(x + math.cos(math.radians(a)) * 5), round(y + math.sin(math.radians(a)) * 5), PETAL[3])
        put(img, x, y, PETAL[4])
        for (dx, dy) in [(-3, -6), (5, -3), (2, 5)]:
            put(img, x + dx, y + dy, hexc('fff0ff'))
    return staff(38, ramp('3a3020', '6a5a40', 'a89470', 'dccaa8', 'fff6e0'), head, PETAL_OUT, hexc('ffb0e0'))


def repeating_hymn():
    def emblem(img, cx, cy):
        for k in range(3):
            ellipse(img, (cx - 7 + k * 5, cy + 2 - k * 2, cx - 4 + k * 5, cy + 4 - k * 2), hexc('bca8ff'))
            line(img, [(cx - 4 + k * 5, cy + 3 - k * 2), (cx - 4 + k * 5, cy - 5 - k * 2)], hexc('bca8ff'))
    return book(ramp('1d1433', '35265e', '574096', '8a6fd6', 'bca8ff'), GOLD[3], emblem, hexc('0c0818'))


def blizzard_codex():
    def emblem(img, cx, cy):
        for a in range(0, 180, 60):
            dx, dy = math.cos(math.radians(a)) * 6, math.sin(math.radians(a)) * 6
            line(img, [(cx - dx, cy - dy), (cx + dx, cy + dy)], ICE[4])
        put(img, cx, cy, hexc('ffffff'))
    return book(ICE, hexc('ffffff'), emblem, ICE_OUT)


def photosynthesis_tome():
    def emblem(img, cx, cy):
        poly(img, [(cx - 6, cy + 6), (cx - 2, cy - 6), (cx + 6, cy - 7), (cx + 2, cy + 4)], CHLORO[3])
        line(img, [(cx - 6, cy + 6), (cx + 4, cy - 5)], CHLORO[1])
        put(img, cx + 5, cy - 8, SUN[4])
    return book(ramp('103010', '1e4a1e', '2e6a2a', '4a9a3a', '7ad84a'), SUN[3], emblem, MOSS_OUT)


def erasure():
    def head(img, x, y):
        rect(img, (x - 4, y - 5, x + 4, y + 3), hexc('f4c8c8'))
        rect(img, (x - 4, y + 1, x + 4, y + 3), hexc('7ab0e0'))
        put(img, x - 3, y - 4, hexc('ffffff'))
    return staff(38, PARCH, head, INK_OUT)


def seance_tome():
    def emblem(img, cx, cy):
        ellipse(img, (cx - 5, cy - 7, cx + 5, cy + 3), hexc('d0f0ff', 220))
        poly(img, [(cx - 5, cy - 2), (cx + 5, cy - 2), (cx + 3, cy + 7), (cx, cy + 4), (cx - 3, cy + 7)], hexc('d0f0ff', 220))
        put(img, cx - 2, cy - 3, DARK)
        put(img, cx + 2, cy - 3, DARK)
    return glow(book(ramp('0a1a2a', '1a3a5a', '2a5a7a', '3a7a9a', '7ab0e0'), hexc('d0f0ff'), emblem, hexc('060c14')), hexc('a0d8ff'), 1, 0.25)


def sun_disc_scepter():
    def head(img, x, y):
        ellipse(img, (x - 6, y - 6, x + 6, y + 6), SUN[3])
        ellipse(img, (x - 3, y - 3, x + 3, y + 3), SUN[4])
        for a in range(0, 360, 45):
            put(img, round(x + math.cos(math.radians(a)) * 8), round(y + math.sin(math.radians(a)) * 8), GILT[4])
    return staff(42, GILT, head, GILT_OUT, hexc('fff0a0'), 22)


def moth_lantern_tome():
    def emblem(img, cx, cy):
        rect(img, (cx - 3, cy - 4, cx + 3, cy + 4), hexc('ffe0a0'))
        rect(img, (cx - 4, cy - 6, cx + 4, cy - 5), GOLD[2])
        rect(img, (cx - 4, cy + 5, cx + 4, cy + 6), GOLD[2])
        put(img, cx - 7, cy - 2, SILK[4])
        put(img, cx + 7, cy + 1, SILK[4])
    return book(SILK, GOLD[3], emblem, ECLIPSE_OUT)


def nebula_cradle():
    def head(img, x, y):
        for t in range(0, 540, 12):
            a = math.radians(t)
            r = 1 + t / 540 * 7
            put(img, round(x + math.cos(a) * r), round(y + math.sin(a) * r * 0.8), NEBULA[3 if t < 300 else 4])
        put(img, x, y, hexc('ffffff'))
    return staff(40, LUNAR, head, VOID_OUT, hexc('e070d0'), 22)


def cartographers_quill():
    img = canvas(36, 36)
    poly(img, [(4, 32), (30, 6), (34, 2), (32, 8), (8, 32)], CHART[3])
    line(img, [(6, 30), (31, 5)], CHART[4])
    line(img, [(2, 34), (6, 30)], DARK, 2)
    shade_by_light(img, CHART, (-1, -1))
    outline(img, CHART_OUT)
    return glow(img, hexc('74a6dc'), 1, 0.3)


def amen():
    def emblem(img, cx, cy):
        rect(img, (cx - 1, cy - 8, cx + 1, cy + 7), hexc('fff4c0'))
        rect(img, (cx - 5, cy - 4, cx + 5, cy - 2), hexc('fff4c0'))
    img = book(HOLY, GOLD[3], emblem, HOLY_OUT)
    sparkle(img, 23, 4, hexc('ffffff'), 2)
    return glow(img, hexc('fff4c0'), 1, 0.3)


def main():
    items = {
        'Tinderwand': tinderwand(), 'GlassWand': glass_wand(), 'Loamcaller': loamcaller(), 'WishingWand': wishing_wand(),
        'CandlelightCodex': candlelight_codex(), 'SiphonRod': siphon_rod(), 'HeatshimmerTome': heatshimmer_tome(),
        'CarillonStaff': carillon_staff(), 'HangingBell': hanging_bell(), 'NecromancersPrimer': necromancers_primer(),
        'BrimfireCenser': brimfire_censer(), 'TwilightDuality': twilight_duality(), 'AbyssalConch': abyssal_conch(),
        'SpectralLattice': spectral_lattice(), 'GeomancersPrism': geomancers_prism(), 'FairyRingStaff': fairy_ring_staff(),
        'RepeatingHymn': repeating_hymn(), 'BlizzardCodex': blizzard_codex(), 'PhotosynthesisTome': photosynthesis_tome(),
        'Erasure': erasure(), 'SeanceTome': seance_tome(), 'SunDiscScepter': sun_disc_scepter(), 'MothLanternTome': moth_lantern_tome(),
        'NebulaCradle': nebula_cradle(), 'CartographersQuill': cartographers_quill(), 'Amen': amen(),
    }
    for name, img in items.items():
        save(img, D + name)


if __name__ == '__main__':
    main()
