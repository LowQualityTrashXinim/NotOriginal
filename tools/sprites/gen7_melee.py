"""Wave 7 melee sprites. Run from the mod root: python3 tools/sprites/gen7_melee.py"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403,E402
from generate import save, ramp_pick, GOLD, STEEL, DARK, WOOD, LEAF  # noqa: E402
from generate_wave2 import SEA, CORAL, INK, PARCH, SEA_OUT, INK_OUT  # noqa: E402
from generate_wave3 import EMBER, FIRE, ICE, STAR, NIGHT, EMBER_OUT, ICE_OUT, sparkle  # noqa: E402
from generate_wave4 import CHLORO, MECH, hue, rainbowize  # noqa: E402
from generate_wave5 import spear_item, spear_proj, BONE, SUN, VOID, VOID_OUT, LUNAR  # noqa: E402
from gen6_items import sw, gear, LOAM, WISP, MOSS, STONE, BRASS, PETAL, GILT, ECLIPSE, HOLY, LOAM_OUT, WISP_OUT, MOSS_OUT, BRASS_OUT, PETAL_OUT, GILT_OUT, ECLIPSE_OUT, HOLY_OUT  # noqa: E402

D = 'Content/Items/Weapons/Melee/'
COPPER = ramp('3a1a0a', '6e3414', 'a8582a', 'd88a4a', 'f6c08a')
SLIME = ramp('0e2a5a', '1a4a9a', '3a7ade', '7ab4ff', 'cce4ff')
HELL = ramp('2a0a04', '5a1408', '9a2a0c', 'e05a10', 'ffa040')
LIHZ = ramp('2a1404', '5a3010', '8a5a1a', 'c08a2a', 'f0c060')
WRAITH = ramp('0a1a2a', '1a3a5a', '3a6a9a', '7ab0e0', 'd0f0ff')
SOLAR = ramp('5a1a04', 'a03a08', 'e06a10', 'ffaa30', 'ffe890')


def handle_line(img, a, b, r, w=3):
    line(img, [a, b], r[2], w)
    for k in range(0, abs(b[0] - a[0]), 4):
        put(img, a[0] + k, a[1] - k, r[3])


def club(size, head_ramp, shaft_ramp, out, spikes=None):
    img = canvas(size, size)
    handle_line(img, (4, size - 4), (size // 2, size // 2), shaft_ramp)
    c = size * 0.66
    ellipse(img, (c - size * 0.22, size - c - size * 0.22, c + size * 0.22, size - c + size * 0.22), head_ramp[2])
    shade_by_light(img, head_ramp, (-1, -1))
    if spikes:
        spikes(img, c, size - c)
    outline(img, out)
    return img


def pebblebreaker():
    def lumps(img, cx, cy):
        for (dx, dy) in [(-5, -3), (4, -5), (5, 4), (-3, 5), (0, 0)]:
            put(img, round(cx + dx), round(cy + dy), STONE[4])
            put(img, round(cx + dx) + 1, round(cy + dy), STONE[1])
    return club(34, STONE, WOOD, DARK, lumps)


def gale_saber():
    img = sw(40, ramp('2a3a40', '4a6a74', '7aa4b0', 'b4dce4', 'eaffff'), WOOD, COPPER, DARK, 4)
    for i in range(3):
        put(img, 28 + i * 3, 6 + i, hexc('ffffff', 200))
    return glow(img, hexc('cfffff'), 1, 0.25)


def tremor_cleaver():
    img = canvas(46, 46)
    handle_line(img, (4, 42), (22, 24), WOOD)
    poly(img, [(18, 16), (30, 4), (42, 14), (34, 30), (24, 26)], LOAM[2])
    shade_by_light(img, LOAM, (-1, -1))
    line(img, [(30, 4), (42, 14)], STONE[4])
    for (x, y) in [(28, 16), (32, 20), (26, 22)]:
        put(img, x, y, LOAM[0])
    outline(img, LOAM_OUT)
    return img


def slimesplitter():
    def fuller(u):
        return SLIME[3]
    img = sw(42, ramp('2a2a34', '4a4a58', '7e7e90', 'b8b8c8', 'eeeef8'), WOOD, SLIME, DARK, 5, None, fuller)
    ellipse(img, (30, 3, 37, 9), SLIME[3])
    put(img, 32, 5, SLIME[4])
    return img


def bramblespin():
    img = canvas(26, 26)
    ellipse(img, (3, 3, 22, 22), MOSS[2])
    shade_by_light(img, MOSS, (-1, -1))
    for a in range(0, 360, 45):
        x = round(12.5 + math.cos(math.radians(a)) * 11)
        y = round(12.5 + math.sin(math.radians(a)) * 11)
        put(img, x, y, WOOD[4])
    line(img, [(12, 6), (12, 19)], WOOD[1])
    outline(img, MOSS_OUT)
    return img


def bramblespin_yoyo():
    img = canvas(16, 16)
    ellipse(img, (1, 1, 14, 14), MOSS[2])
    shade_by_light(img, MOSS, (-1, -1))
    for (x, y) in [(7, 0), (15, 7), (7, 15), (0, 7)]:
        put(img, x, y, WOOD[4])
    outline(img, MOSS_OUT)
    return img


def thorn_caltrop():
    img = canvas(12, 12)
    line(img, [(1, 10), (6, 2)], WOOD[3])
    line(img, [(6, 2), (11, 10)], WOOD[3])
    line(img, [(1, 10), (11, 10)], WOOD[2])
    put(img, 6, 7, MOSS[3])
    outline(img, MOSS_OUT)
    return img


def cratermaker():
    img = canvas(48, 48)
    handle_line(img, (4, 44), (24, 24), STEEL)
    poly(img, [(16, 18), (26, 8), (40, 22), (30, 32)], ramp('2a0e0a', '5a2014', '8a3a22', 'b45a32', 'e08a4a')[2])
    shade_by_light(img, ramp('2a0e0a', '5a2014', '8a3a22', 'b45a32', 'e08a4a'), (-1, -1))
    for (x, y) in [(24, 14), (30, 20), (26, 24), (34, 24)]:
        put(img, x, y, FIRE[2])
    outline(img, EMBER_OUT)
    return glow(img, hexc('ff7a30'), 1, 0.3)


def waxwick_dirk():
    img = sw(32, ramp('3a3226', '6a5c46', 'a8967a', 'dccaa8', 'fff6e0'), WOOD, WISP, DARK, 3)
    line(img, [(27, 5), (27, 2)], DARK)
    put(img, 27, 1, WISP[4])
    put(img, 28, 0, WISP[3])
    return glow(img, hexc('6ae6c8'), 1, 0.3)


def brimstone_disc(size=30):
    img = canvas(size, size)
    c = (size - 1) / 2
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c)
            a = math.atan2(y - c, x - c)
            tooth = 1.5 if int((a + math.pi) / (math.pi / 8)) % 2 else 0
            if 3.5 < d <= c - tooth:
                put(img, x, y, HELL[4] if d > c - tooth - 1.5 else HELL[2] if d > c * 0.55 else HELL[3])
    shade_by_light(img, HELL, (-1, -1))
    outline(img, EMBER_OUT)
    return glow(img, hexc('ff6a20'), 1, 0.3)


def ossuary_pike():
    def head(img, x, y):
        poly(img, [(x - 3, y + 3), (x + 9, y - 9), (x + 3, y + 3)], BONE[3])
        line(img, [(x - 4, y - 2), (x + 2, y + 4)], BONE[2], 2)
        put(img, x + 7, y - 7, BONE[4])
    return spear_item(48, WOOD, head, DARK)


def barkbiter():
    def fuller(u):
        return LEAF[2]
    bark = ramp('2a1a0e', '4a2e18', '6e4626', '946236', 'bc8a52')
    img = sw(54, bark, WOOD, MOSS, DARK, 7, None, fuller)
    for k in range(20, 46, 5):
        put(img, k, 54 - k - 2, bark[0])
    return img


def undertow():
    def fuller(u):
        return SEA[4]
    img = sw(50, ramp('0e2a3a', '1a4a62', '2f7a94', '5ab0c4', 'a8e4ee'), STEEL, SEA, SEA_OUT, 6, hexc('8fe8ee'), fuller)
    return img


def coral_halberd():
    def head(img, x, y):
        poly(img, [(x - 2, y + 2), (x + 10, y - 10), (x + 2, y + 2)], CORAL[3])
        poly(img, [(x - 7, y - 1), (x - 1, y - 7), (x + 1, y - 1)], CORAL[2])
        put(img, x + 8, y - 8, CORAL[4])
        put(img, x - 5, y - 3, CORAL[4])
    return spear_item(50, SEA, head, SEA_OUT, hexc('ffa894'))


def spectrum_katana():
    img = sw(52, ramp('2a2a34', '505060', '8a8aa0', 'c4c4d8', 'f4f4ff'), ramp('140a0a', '2a1414', '4a2626', '6a3a3a'), STEEL, DARK, 4)
    return glow(rainbowize(img, 0.55), hexc('ffffff'), 1, 0.25)


def clockhand_blade():
    img = canvas(50, 50)
    img.alpha_composite(sw(50, BRASS, MECH, BRASS, BRASS_OUT, 4))
    g = gear(14, BRASS, BRASS[4], MECH[3], 8)
    img.alpha_composite(g, (6, 30))
    return img


def penitent_blade():
    def fuller(u):
        return HOLY[4]
    img = sw(52, HOLY, ramp('3a2a20', '5a4030', '7a5a44', '9a785c'), GOLD, HOLY_OUT, 6, hexc('fff4c0'), fuller)
    return img


def judgment_blade():
    def fuller(u):
        return hexc('ffffff')
    img = sw(40, HOLY, HOLY, GOLD, HOLY_OUT, 5, hexc('fff4c0'), fuller)
    return img


def glacier_maul():
    img = canvas(56, 56)
    handle_line(img, (4, 52), (28, 28), STEEL, 4)
    poly(img, [(20, 20), (32, 6), (50, 22), (36, 38)], ICE[2])
    shade_by_light(img, ICE, (-1, -1))
    for (x, y) in [(30, 14), (38, 20), (32, 26), (42, 28)]:
        put(img, x, y, ICE[5])
    line(img, [(32, 6), (50, 22)], ICE[4])
    outline(img, ICE_OUT)
    return glow(img, hexc('c4ecff'), 1, 0.3)


def mossheart_claymore():
    def fuller(u):
        return CHLORO[3]
    img = sw(56, CHLORO, WOOD, MOSS, MOSS_OUT, 7, hexc('7ad84a'), fuller)
    return img


def footnote():
    def fuller(u):
        return INK[4]
    img = sw(40, ramp('1e1430', '3a2858', '5e4590', '9278cc', 'cdbcff'), PARCH, GOLD, INK_OUT, 4, hexc('9278cc'), fuller)
    put(img, 34, 5, PARCH[4])
    return img


def thornbloom_scythe():
    img = canvas(50, 50)
    handle_line(img, (4, 46), (36, 14), WOOD)
    shade_by_light(img, WOOD, (-1, -1))
    blade = canvas(50, 50)
    # long crescent sweeping left and down from the top of the shaft
    for y in range(50):
        for x in range(50):
            d1 = math.hypot(x - 22, (y - 22) * 1.3)
            d2 = math.hypot(x - 22, (y - 27) * 1.3)
            if d1 <= 17 and d2 > 15.5 and y <= 20 and x >= 6:
                put(blade, x, y, PETAL[4] if d2 < 17.5 else PETAL[3])
    shade_by_light(blade, PETAL, (-1, -1))
    img.alpha_composite(blade)
    for (x, y) in [(35, 14), (37, 12), (33, 16)]:
        put(img, x, y, LEAF[3])
    outline(img, PETAL_OUT)
    return img


def wraith_reaver():
    def fuller(u):
        return WRAITH[4]
    img = sw(54, WRAITH, ramp('101018', '22222e', '3a3a4a', '5a5a6e'), STEEL, hexc('060c14'), 6, hexc('a0d8ff'), fuller)
    return img


def sunspear():
    def head(img, x, y):
        poly(img, [(x - 3, y + 3), (x + 10, y - 10), (x + 3, y + 3)], GILT[3])
        ellipse(img, (x - 4, y - 4, x + 2, y + 2), SUN[3])
        put(img, x - 1, y - 1, SUN[4])
    return spear_item(52, GILT, head, GILT_OUT, hexc('fff6c0'))


def lihzahrd_crusher():
    img = canvas(56, 56)
    handle_line(img, (4, 52), (28, 28), LIHZ, 4)
    rect(img, (24, 6, 50, 26), LIHZ[2])
    shade_by_light(img, LIHZ, (-1, -1))
    for x in range(26, 50, 6):
        rect(img, (x, 14, x + 2, 16), hexc('e0b030'))
    line(img, [(24, 6), (50, 6)], LIHZ[4])
    outline(img, hexc('1a0c02'))
    return img


def coronal_edge():
    def fuller(u):
        return SOLAR[4]
    img = sw(58, SOLAR, ramp('2a0e04', '4a1a08', '6a2a10', '8a3a18'), SUN, hexc('2a0a02'), 7, hexc('ffaa30'), fuller)
    return img


def eclipse_rend():
    img = sw(56, ECLIPSE, ramp('0a0614', '1a0e2a', '2e1a44', '46285e'), GOLD, ECLIPSE_OUT, 6, hexc('d8b0ff'))
    for k in range(18, 50):
        x, y = k, 56 - k
        if (x + y) % 2 == 0 and k > 30:
            put(img, x + 1, y - 2, with_alpha(SUN[3], 200))
    return img


def unwritten_verdict():
    def fuller(u):
        return hexc('fff8e0') if int(u) % 4 else INK[3]
    img = sw(62, HOLY, PARCH, GOLD, HOLY_OUT, 7, hexc('ffffff'), fuller)
    sparkle(img, 54, 7, hexc('ffffff'), 3)
    return img


def slime_glob():
    img = canvas(14, 12)
    ellipse(img, (1, 2, 12, 11), SLIME[2])
    shade_by_light(img, SLIME, (-1, -1))
    put(img, 4, 4, SLIME[4])
    outline(img, hexc('06142a'))
    return img


def first_arc():
    """The First Blade's swing crescent. Pivot at the centre (80, 80); it covers -110..0 degrees (0 = +x, the blade's leading edge),
    brightest at the leading edge and the outer rim. White, so the game can tint it."""
    from PIL import Image
    size, c = 160, 80
    img = Image.new('RGBA', (size, size), (0, 0, 0, 0))
    px = img.load()
    for y in range(size):
        for x in range(size):
            dx, dy = x - c, y - c
            r = math.hypot(dx, dy)
            a = math.degrees(math.atan2(dy, dx))
            if not (-110 <= a <= 0) or r < 30 or r > 78:
                continue
            along = (a + 110) / 110            # 0 at the trailing end, 1 at the blade
            rim = (r - 30) / 48                 # 0 inside, 1 at the outer rim
            alpha = (along ** 1.6) * (0.25 + 0.75 * rim ** 1.5)
            if r > 74:
                alpha *= (78 - r) / 4
            v = int(200 + 55 * rim)
            px[x, y] = (v, v, v, int(255 * min(1, alpha)))
    return img


def main():
    items = {
        'Pebblebreaker': pebblebreaker(), 'GaleSaber': gale_saber(), 'TremorCleaver': tremor_cleaver(), 'Slimesplitter': slimesplitter(),
        'Bramblespin': bramblespin(), 'BramblespinYoyo': bramblespin_yoyo(), 'ThornCaltrop': thorn_caltrop(), 'Cratermaker': cratermaker(),
        'WaxwickDirk': waxwick_dirk(), 'BrimstoneDisc': brimstone_disc(), 'BrimstoneDiscProj': brimstone_disc(26), 'Barkbiter': barkbiter(),
        'Undertow': undertow(), 'SpectrumKatana': spectrum_katana(), 'ClockhandBlade': clockhand_blade(), 'PenitentBlade': penitent_blade(),
        'JudgmentBlade': judgment_blade(), 'GlacierMaul': glacier_maul(), 'MossheartClaymore': mossheart_claymore(), 'Footnote': footnote(),
        'ThornbloomScythe': thornbloom_scythe(), 'WraithReaver': wraith_reaver(), 'LihzahrdCrusher': lihzahrd_crusher(),
        'CoronalEdge': coronal_edge(), 'EclipseRend': eclipse_rend(), 'UnwrittenVerdict': unwritten_verdict(), 'SlimeGlob': slime_glob(),
    }
    for spear, fn in (('OssuaryPike', ossuary_pike), ('CoralHalberd', coral_halberd), ('Sunspear', sunspear)):
        img = fn()
        items[spear] = img
        items[spear + 'Proj'] = spear_proj(img, 64)
    items['FirstArc'] = first_arc()
    for name, img in items.items():
        save(img, D + name)


if __name__ == '__main__':
    main()
