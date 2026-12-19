"""Wave 7 ranged sprites. Run from the mod root: python3 tools/sprites/gen7_ranged.py"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403,E402
from generate import save, gun, GOLD, STEEL, DARK, WOOD, LEAF  # noqa: E402
from generate_wave2 import bow, SEA, CORAL, INK, PARCH, SEA_OUT, INK_OUT  # noqa: E402
from generate_wave3 import EMBER, FIRE, ICE, STAR, NIGHT, EMBER_OUT, ICE_OUT, sparkle  # noqa: E402
from generate_wave4 import CHLORO, MECH, rainbowize  # noqa: E402
from generate_wave5 import BONE, SUN, VOID, LUNAR  # noqa: E402
from gen6_items import LOAM, WISP, MOSS, STONE, BRASS, PETAL, GILT, ECLIPSE, HOLY, CHART, LOAM_OUT, WISP_OUT, MOSS_OUT, BRASS_OUT, PETAL_OUT, GILT_OUT, HOLY_OUT, CHART_OUT  # noqa: E402

D = 'Content/Items/Weapons/Ranged/'
SLIME = ramp('0e2a5a', '1a4a9a', '3a7ade', '7ab4ff', 'cce4ff')
HELL = ramp('2a0a04', '5a1408', '9a2a0c', 'e05a10', 'ffa040')
BEE = ramp('2a1a04', '6a4a08', 'c09a10', 'f0d040', 'fff0a0')
WRAITH = ramp('0a1a2a', '1a3a5a', '3a6a9a', '7ab0e0', 'd0f0ff')
SHROOM = ramp('0a1430', '14286a', '2a4aa8', '5a86e0', 'a8c8ff')
VORTEX = ramp('06201e', '0e4a40', '1e8a74', '40d0b0', 'a8fff0')
HONEY = ramp('4a2a04', '8a5a0a', 'd09a1a', 'f4c84a', 'fff0b0')


def farshot_sling():
    img = canvas(24, 28)
    line(img, [(6, 26), (11, 14)], WOOD[2], 2)
    line(img, [(11, 14), (5, 4)], WOOD[3], 2)
    line(img, [(11, 14), (18, 4)], WOOD[3], 2)
    line(img, [(5, 4), (12, 9)], hexc('e0e0e0'))
    line(img, [(18, 4), (12, 9)], hexc('e0e0e0'))
    ellipse(img, (10, 7, 14, 11), STONE[3])
    outline(img, DARK)
    # Drawn upright, then turned so the fork points forward (+x): it's held out like a gun when used.
    return img.rotate(-90, expand=True)


def stone_pebble():
    img = canvas(10, 10)
    ellipse(img, (1, 2, 8, 8), STONE[2])
    shade_by_light(img, STONE, (-1, -1))
    put(img, 3, 4, STONE[4])
    outline(img, DARK)
    return img


def gelshot_blaster():
    img = gun(38, 22, SLIME, ramp('5a3a0a', '9a6a1a', 'd8a040', 'ffe090'), hexc('06142a'), 12)
    ellipse(img, (14, 2, 22, 9), SLIME[3])
    put(img, 16, 4, SLIME[4])
    return img


def burrow_bow():
    def deco(img):
        for y in (10, 20, 30):
            put(img, 4, y, LOAM[4])
    return bow(40, LOAM, hexc('e0d0b0'), LOAM_OUT, deco)


def swarmstring():
    def deco(img):
        for y in range(6, 34, 6):
            put(img, 3 + (y % 4 == 0), y, DARK)
    return bow(40, BEE, hexc('fff4d0'), hexc('1c1002'), deco)


def candlelight_pistol():
    img = gun(30, 20, ramp('2a2420', '4a4036', '7a6a56', 'a8967a', 'd8c8a8'), WISP, WISP_OUT, 10)
    line(img, [(12, 3), (12, 6)], hexc('f0e8d0'))
    put(img, 12, 2, WISP[4])
    return glow(img, hexc('6ae6c8'), 1, 0.25)


def tinkerers_scattergun():
    return gun(44, 22, STEEL, ramp('3a2a10', '6a5020', 'a8843a', 'e0c070'), DARK, 16, double=True)


def bellows_cannon():
    img = gun(50, 26, EMBER, FIRE, EMBER_OUT, 18)
    poly(img, [(10, 16), (18, 12), (22, 22), (12, 24)], ramp('3a1a0a', '6a3416', 'a05a2a', 'd08a4a')[2])
    for x in (13, 16, 19):
        put(img, x, 18, EMBER[1])
    return glow(img, hexc('ff8a30'), 1, 0.25)


def magma_repeater():
    def deco(img):
        for y in range(6, 40, 7):
            put(img, 4, y, FIRE[3])
    return glow(bow(44, HELL, hexc('ffc080'), EMBER_OUT, deco), hexc('ff6a20'), 1, 0.25)


def crossbow(w, h, stock, limb, out, accent=None):
    img = canvas(w, h)
    cy = h // 2
    rect(img, (2, cy - 2, w - 6, cy + 1), stock[2])
    poly(img, [(2, cy), (10, cy), (8, cy + 6), (2, cy + 6)], stock[1])
    for y in range(2, h - 2):
        t = (y - cy) / (cy - 2)
        x = int(w - 10 + 5 * (1 - abs(t) ** 1.5))
        put(img, x, y, limb[3])
        put(img, x - 1, y, limb[2])
    line(img, [(w - 10, 2), (w - 18, cy)], hexc('e8e0c8'))
    line(img, [(w - 10, h - 3), (w - 18, cy)], hexc('e8e0c8'))
    shade_by_light(img, stock, (-1, -1))
    if accent:
        accent(img)
    outline(img, out)
    return img


def briarlash_crossbow():
    def acc(img):
        for x in range(6, 34, 5):
            put(img, x, 11, MOSS[4])
    return crossbow(46, 26, WOOD, MOSS, MOSS_OUT, acc)


def frostbite_blowgun():
    img = canvas(40, 12)
    rect(img, (2, 4, 37, 7), ICE[2])
    shade_by_light(img, ICE, (-1, -1))
    rect(img, (6, 3, 9, 8), hexc('f0f0f0'))
    rect(img, (30, 3, 33, 8), hexc('f0f0f0'))
    outline(img, ICE_OUT)
    return glow(img, hexc('c4ecff'), 1, 0.25)


def nightjar_rifle():
    img = gun(58, 22, NIGHT, ramp('3a3a5a', '6a6a9a', 'a8a8d8', 'e8e8ff'), hexc('05060f'), 22)
    sparkle(img, 30, 6, hexc('e8e8ff'), 2)
    return img


def riptide_speargun():
    img = gun(52, 22, SEA, CORAL, SEA_OUT, 18)
    poly(img, [(44, 6), (51, 8), (44, 10)], STEEL[4])
    return img


def tether_harpoon():
    img = canvas(22, 10)
    line(img, [(1, 5), (14, 5)], STEEL[3], 2)
    poly(img, [(14, 1), (21, 5), (14, 9)], STEEL[4])
    put(img, 12, 2, STEEL[2])
    put(img, 12, 8, STEEL[2])
    outline(img, DARK)
    return img


def refraction_longbow():
    img = bow(54, ramp('2a2a34', '505060', '8a8aa0', 'c4c4d8', 'f4f4ff'), hexc('ffffff'), DARK)
    return glow(rainbowize(img, 0.6), hexc('ffffff'), 1, 0.25)


def gatling_crank():
    img = gun(56, 24, MECH, BRASS, DARK, 22, double=True)
    for x in range(36, 54, 3):
        put(img, x, 9, MECH[1])
    ellipse(img, (24, 14, 30, 20), BRASS[3])
    return img


def pocketwatch_revolver():
    img = gun(34, 22, BRASS, ramp('2a2a30', '5a5a66', '9a9aa8', 'd0d0dc'), BRASS_OUT, 12)
    ellipse(img, (12, 4, 20, 12), hexc('f4f0e0'))
    line(img, [(16, 8), (16, 5)], DARK)
    line(img, [(16, 8), (18, 8)], DARK)
    return img


def avalanche_launcher():
    img = gun(54, 26, ICE, ramp('e0f0ff', 'f0f8ff', 'ffffff', 'ffffff'), ICE_OUT, 22)
    ellipse(img, (40, 3, 50, 12), hexc('ffffff'))
    return glow(img, hexc('c4ecff'), 1, 0.2)


def seraph_longbow():
    def deco(img):
        for y in (8, 27, 46):
            put(img, 3, y, GOLD[3])
    return glow(bow(54, HOLY, hexc('fff4c0'), HOLY_OUT, deco), hexc('fff4c0'), 1, 0.3)


def overgrowth_shotgun():
    img = gun(54, 22, CHLORO, ramp('3a1a0a', '6e3414', 'a8582a', 'd88a4a'), MOSS_OUT, 20, double=True)
    for (x, y) in [(20, 4), (30, 3), (40, 5)]:
        put(img, x, y, LEAF[3])
        put(img, x + 1, y - 1, LEAF[4])
    return img


def marginalia_crossbow():
    def acc(img):
        for x in range(8, 30, 4):
            put(img, x, 12, INK[4])
    return crossbow(46, 26, PARCH, INK, INK_OUT, acc)


def nectar_sprayer():
    img = gun(50, 22, PETAL, HONEY, PETAL_OUT, 16)
    ellipse(img, (14, 1, 24, 10), HONEY[3])
    put(img, 17, 3, HONEY[4])
    return img


def spectral_arbalest():
    def acc(img):
        for x in range(8, 36, 6):
            put(img, x, 13, WRAITH[4])
    img = crossbow(50, 28, WRAITH, WRAITH, hexc('060c14'), acc)
    return glow(img, hexc('a0d8ff'), 1, 0.3)


def sandstorm_rifle():
    img = gun(58, 22, GILT, ramp('6a5020', 'a8843a', 'e0c070', 'fff0c0'), GILT_OUT, 22)
    return img


def mycelial_sniper():
    img = gun(68, 24, SHROOM, ramp('0e2a5a', '3a7ade', '7ab4ff', 'cce4ff'), hexc('040a1a'), 28)
    rect(img, (22, 3, 34, 6), SHROOM[1])
    put(img, 33, 4, SHROOM[4])
    return glow(img, hexc('5a9cff'), 1, 0.25)


def vortex_cascade():
    img = gun(62, 24, VORTEX, ramp('0e4a40', '40d0b0', 'a8fff0', 'ffffff'), hexc('02100e'), 24, double=True)
    return glow(img, hexc('40d0b0'), 1, 0.3)


def longitude():
    img = gun(60, 24, CHART, GOLD, CHART_OUT, 24)
    for x in range(14, 46, 8):
        put(img, x, 9, CHART[4])
    return glow(img, hexc('74a6dc'), 1, 0.25)


def gel_blob():
    img = canvas(10, 10)
    ellipse(img, (1, 1, 8, 8), hexc('ffffff', 230))
    put(img, 3, 3, hexc('ffffff'))
    outline(img, hexc('404040', 200))
    return img


def main():
    items = {
        'FarshotSling': farshot_sling(), 'GelshotBlaster': gelshot_blaster(), 'BurrowBow': burrow_bow(), 'Swarmstring': swarmstring(),
        'CandlelightPistol': candlelight_pistol(), 'TinkerersScattergun': tinkerers_scattergun(), 'BellowsCannon': bellows_cannon(),
        'MagmaRepeater': magma_repeater(), 'BriarlashCrossbow': briarlash_crossbow(), 'FrostbiteBlowgun': frostbite_blowgun(),
        'NightjarRifle': nightjar_rifle(), 'RiptideSpeargun': riptide_speargun(), 'TetherHarpoon': tether_harpoon(),
        'RefractionLongbow': refraction_longbow(), 'GatlingCrank': gatling_crank(), 'PocketwatchRevolver': pocketwatch_revolver(),
        'AvalancheLauncher': avalanche_launcher(), 'SeraphLongbow': seraph_longbow(), 'OvergrowthShotgun': overgrowth_shotgun(),
        'MarginaliaCrossbow': marginalia_crossbow(), 'NectarSprayer': nectar_sprayer(), 'SpectralArbalest': spectral_arbalest(),
        'SandstormRifle': sandstorm_rifle(), 'MycelialSniper': mycelial_sniper(), 'VortexCascade': vortex_cascade(), 'Longitude': longitude(),
        'GelBlob': gel_blob(),
    }
    for name, img in items.items():
        save(img, D + name)
    save(stone_pebble(), 'Content/Items/Ammo/StonePebble')


if __name__ == '__main__':
    main()
