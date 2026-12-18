"""Wave 7 accessory sprites. Run from the mod root: python3 tools/sprites/gen7_acc.py"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403,E402
from generate import save, GOLD, STEEL, DARK, WOOD, LEAF  # noqa: E402
from generate_wave2 import SEA, CORAL, INK, PARCH, SEA_OUT, INK_OUT, GLOW, GLOW_OUT  # noqa: E402
from generate_wave3 import EMBER, FIRE, ICE, STAR, NIGHT, EMBER_OUT, ICE_OUT, sparkle  # noqa: E402
from generate_wave4 import CHLORO, MECH, rainbowize, ORIGIN  # noqa: E402
from generate_wave5 import BONE, SUN, VOID, LUNAR, VOID_OUT  # noqa: E402
from gen6_items import acc_generic, gear, LOAM, WISP, MOSS, STONE, BRASS, PETAL, GILT, ECLIPSE, HOLY, CHART, KNIGHT, LOAM_OUT, WISP_OUT, MOSS_OUT, BRASS_OUT, PETAL_OUT, GILT_OUT, ECLIPSE_OUT, HOLY_OUT, CHART_OUT, KNIGHT_OUT  # noqa: E402

D = 'Content/Items/Accessories/'
COPPER = ramp('3a1a0a', '6e3414', 'a8582a', 'd88a4a', 'f6c08a')
LEATHER = ramp('2a1608', '4e2c12', '7a4a22', 'a66e3a', 'd09a62')
MUSH = ramp('3a0e0e', '6a1a1a', 'a83030', 'e05a5a', 'ffb0a0')
SAND = ramp('5a4420', '8a6e3a', 'c0a060', 'e8d090', 'fff0c8')
OBSID = ramp('0a0614', '1a1028', '2e1e44', '4a3268', '7a5aa0')
GRANITE = ramp('0e1020', '1e2240', '30386a', '4a5aa0', '8a9ad8')
CACTUS = ramp('0e2a0e', '1a4a1a', '2e7a2a', '4aa83a', '8ad86a')
MARBLE = ramp('6a6a70', '9a9aa4', 'c8c8d0', 'e8e8f0', 'ffffff')
CRYSTAL = ramp('3a1a5a', '6a3a9a', 'a06ad8', 'd0a0ff', 'f4e0ff')
PIXIE = ramp('5a2a5a', '9a4a9a', 'e07ae0', 'ffb0ff', 'fff0ff')
VENOM = ramp('1a0a2a', '3a1a5a', '6a2a9a', '9a4ad0', 'd09aff')
TITAN = ramp('1a1a24', '34344a', '5a5a7a', '8a8ab0', 'c8c8e8')
SOUL = ramp('1a2a3a', '2a4a6a', '4a7aa8', '7ab0e0', 'c8e8ff')
ECTO = ramp('0a2a3a', '1a4a6a', '3a7aa8', '7ac8f0', 'd0f8ff')
BEETLE = ramp('1a0a2a', '2e1650', '4a2a7a', '7a4ab0', 'b08ae0')
TURTLE = ramp('1a2a0e', '2e4a1a', '4a7a2a', '7ab04a', 'b0e08a')
HELL = ramp('2a0a04', '5a1408', '9a2a0c', 'e05a10', 'ffa040')
VALOR = KNIGHT


def dot(*pts, c):
    def f(img):
        for (x, y) in pts:
            put(img, x, y, c)
    return f


def cross(c):
    def f(img):
        line(img, [(13, 7), (13, 19)], c)
        line(img, [(7, 13), (19, 13)], c)
    return f


def inner_gem(c, r=3):
    def f(img):
        ellipse(img, (13 - r, 13 - r, 13 + r, 13 + r), c)
        put(img, 12, 12, hexc('ffffff'))
    return f


def star(c, r=6):
    def f(img):
        pts = []
        for k in range(10):
            a = -math.pi / 2 + k * math.pi / 5
            rr = r if k % 2 == 0 else r * 0.45
            pts.append((13 + math.cos(a) * rr, 13 + math.sin(a) * rr))
        poly(img, pts, c)
    return f


def stripes(c, n=3):
    def f(img):
        for k in range(n):
            y = 9 + k * 4
            line(img, [(7, y), (19, y)], c)
    return f


def both(*fs):
    def f(img):
        for g in fs:
            g(img)
    return f


def feather_shape(r, out):
    img = canvas(26, 26)
    poly(img, [(4, 24), (16, 4), (22, 2), (20, 10)], r[3])
    line(img, [(4, 24), (20, 4)], r[1])
    shade_by_light(img, r, (-1, -1))
    outline(img, out)
    return img


def boot(r, out, accent=None):
    img = canvas(26, 26)
    rect(img, (7, 3, 15, 18), r[2])
    poly(img, [(7, 16), (22, 16), (23, 22), (7, 22)], r[2])
    shade_by_light(img, r, (-1, -1))
    if accent:
        accent(img)
    outline(img, out)
    return img


def dice():
    img = canvas(26, 26)
    rect(img, (4, 4, 21, 21), BONE[3])
    shade_by_light(img, BONE, (-1, -1))
    for (x, y) in [(8, 8), (17, 8), (12, 12), (8, 17), (17, 17)]:
        rect(img, (x, y, x + 1, y + 1), DARK)
    outline(img, DARK)
    return img


def drum():
    img = canvas(26, 26)
    ellipse(img, (3, 4, 22, 10), hexc('f0e0c0'))
    rect(img, (3, 7, 22, 20), MUSH[2])
    ellipse(img, (3, 17, 22, 23), MUSH[2])
    shade_by_light(img, MUSH, (-1, -1))
    for x in range(5, 22, 4):
        line(img, [(x, 9), (x + 2, 19)], GOLD[3])
    ellipse(img, (3, 4, 22, 10), hexc('f0e0c0'))
    outline(img, DARK)
    return img


def hourglass(r, out):
    img = canvas(26, 26)
    rect(img, (5, 2, 20, 4), WOOD[3])
    rect(img, (5, 21, 20, 23), WOOD[3])
    poly(img, [(7, 5), (18, 5), (13, 12), (12, 12)], hexc('d8f0ff', 200))
    poly(img, [(12, 13), (13, 13), (18, 20), (7, 20)], hexc('d8f0ff', 200))
    poly(img, [(9, 17), (16, 17), (18, 20), (7, 20)], r[3])
    put(img, 12, 14, r[3])
    outline(img, out)
    return img


def quill(r, out):
    img = canvas(26, 26)
    poly(img, [(3, 23), (18, 6), (24, 2), (22, 8), (6, 24)], r[3])
    line(img, [(5, 22), (21, 5)], r[4])
    shade_by_light(img, r, (-1, -1))
    line(img, [(1, 25), (4, 22)], DARK, 2)
    outline(img, out)
    return img


def card():
    img = canvas(26, 26)
    rect(img, (3, 6, 22, 20), PARCH[3])
    rect(img, (3, 6, 22, 8), hexc('c04040'))
    for y in (11, 14, 17):
        line(img, [(5, y), (20, y)], hexc('7ab0e0'))
    outline(img, INK_OUT)
    return img


def compass(r, out):
    img = acc_generic('round', r, out, None)
    poly(img, [(13, 5), (15, 13), (13, 21), (11, 13)], hexc('ffffff'))
    poly(img, [(13, 5), (15, 13), (11, 13)], hexc('e04040'))
    return img


def globe():
    img = canvas(26, 26)
    ellipse(img, (3, 2, 22, 20), hexc('d0ecff', 200))
    rect(img, (5, 19, 20, 23), WOOD[2])
    for (x, y) in [(8, 8), (14, 6), (17, 12), (10, 14), (13, 10)]:
        put(img, x, y, hexc('ffffff'))
    outline(img, ICE_OUT)
    return img


S = {
    'LuckyPebble': lambda: acc_generic('round', STONE, DARK, dot((10, 10), (15, 14), c=hexc('7ad84a'))),
    'FeatherAnklet': lambda: feather_shape(ramp('6a6a70', '9a9aa4', 'c8c8d0', 'e8e8f0', 'ffffff'), DARK),
    'StaticCoil': lambda: glow(acc_generic('band', COPPER, DARK, both(dot((13, 2), (5, 13), (21, 13), c=hexc('fff4a0')))), hexc('fff080'), 1, 0.3),
    'Bandolier': lambda: acc_generic('band', LEATHER, DARK, stripes(GOLD[3], 3)),
    'ManaThimble': lambda: acc_generic('charm', STEEL, DARK, inner_gem(hexc('5a8aff'))),
    'HuntersWhistle': lambda: acc_generic('charm', STEEL, DARK, dot((9, 12), (13, 12), (17, 12), c=DARK)),
    'MushroomCharm': lambda: acc_generic('round', MUSH, DARK, dot((8, 8), (15, 7), (17, 14), (10, 15), c=hexc('ffffff'))),
    'SandbagBelt': lambda: acc_generic('band', SAND, DARK, stripes(SAND[1], 2)),
    'FireflyLocket': lambda: glow(acc_generic('charm', GOLD, DARK, inner_gem(hexc('d0ff80'))), hexc('d0ff80'), 1, 0.35),
    'BoneDice': dice,
    'HeartbeatDrum': drum,
    'ObsidianHeart': lambda: glow(acc_generic('heart', OBSID, DARK, dot((9, 9), (16, 11), c=FIRE[3])), hexc('ff6a20'), 1, 0.25),
    'GraniteCore': lambda: glow(acc_generic('gem', GRANITE, DARK, inner_gem(hexc('8ad0ff'))), hexc('5aa0ff'), 1, 0.3),
    'CactusShell': lambda: acc_generic('round', CACTUS, MOSS_OUT, dot((6, 8), (19, 9), (8, 19), (18, 18), (13, 4), c=hexc('fff4c0'))),
    'GoldTooth': lambda: acc_generic('charm', GOLD, DARK, inner_gem(GOLD[3], 2)),
    'MarbleLaurel': lambda: acc_generic('band', MARBLE, DARK, dot((6, 9), (20, 9), (8, 17), (18, 17), c=LEAF[3])),
    'RootedSandals': lambda: boot(WOOD, DARK, dot((9, 22), (14, 23), (19, 22), c=LEAF[3])),
    'AcornLocket': lambda: acc_generic('charm', WOOD, DARK, inner_gem(LEAF[3], 2)),
    'QuakeBoots': lambda: boot(LOAM, LOAM_OUT, stripes(STONE[3], 1)),
    'MycelialNetwork': lambda: glow(acc_generic('round', GLOW, GLOW_OUT, cross(hexc('cce4ff'))), hexc('5a9cff'), 1, 0.3),
    'WispWard': lambda: glow(acc_generic('round', WISP, WISP_OUT, inner_gem(WISP[4])), hexc('6ae6c8'), 1, 0.35),
    'MirageCloak': lambda: acc_generic('gem', SAND, DARK, stripes(SAND[4], 3)),
    'EmberPouch': lambda: glow(acc_generic('round', EMBER, EMBER_OUT, dot((10, 10), (14, 13), (11, 16), c=FIRE[3])), hexc('ff8a30'), 1, 0.3),
    'BriarMantle': lambda: acc_generic('band', MOSS, MOSS_OUT, dot((3, 13), (22, 13), (13, 3), (13, 22), c=WOOD[4])),
    'CrystalHeartLocket': lambda: glow(acc_generic('heart', CRYSTAL, DARK, None), hexc('d0a0ff'), 1, 0.35),
    'PixieCharm': lambda: glow(acc_generic('charm', PIXIE, DARK, star(hexc('ffffff'), 4)), hexc('ffb0ff'), 1, 0.35),
    'VenomGland': lambda: acc_generic('round', VENOM, DARK, dot((10, 10), (15, 15), c=hexc('aaff6a'))),
    'TitanGrip': lambda: acc_generic('band', TITAN, DARK, stripes(TITAN[4], 2)),
    'RetaliationSpring': lambda: acc_generic('gem', MECH, DARK, stripes(hexc('ffd060'), 3)),
    'ArcanePrism': lambda: glow(rainbowize(acc_generic('gem', CRYSTAL, DARK, None), 0.5), hexc('ffffff'), 1, 0.3),
    'FrostCorePendant': lambda: glow(acc_generic('charm', ICE, ICE_OUT, star(hexc('ffffff'), 4)), hexc('c4ecff'), 1, 0.3),
    'PhoenixPlume': lambda: glow(feather_shape(HELL, EMBER_OUT), hexc('ff8a30'), 1, 0.35),
    'SunleafBloom': lambda: glow(acc_generic('round', CHLORO, MOSS_OUT, inner_gem(SUN[3])), hexc('fff080'), 1, 0.3),
    'TurtleShellPendant': lambda: acc_generic('round', TURTLE, MOSS_OUT, cross(TURTLE[1])),
    'EctoplasmVeil': lambda: glow(acc_generic('gem', ECTO, hexc('061420'), None), hexc('a0e8ff'), 1, 0.35),
    'BeetleCarapace': lambda: acc_generic('heart', BEETLE, DARK, cross(BEETLE[4])),
    'LunarCompass': lambda: glow(compass(LUNAR, VOID_OUT), hexc('5ae0c0'), 1, 0.35),
    'FragmentPrism': lambda: glow(rainbowize(acc_generic('gem', LUNAR, VOID_OUT, inner_gem(hexc('ffffff'))), 0.7), hexc('ffffff'), 1, 0.35),
    'TidepoolCharm': lambda: acc_generic('round', SEA, SEA_OUT, dot((9, 9), (14, 12), (10, 16), c=CORAL[3])),
    'DuelistsSash': lambda: acc_generic('band', VALOR, KNIGHT_OUT, stripes(GOLD[3], 1)),
    'ChallengeGauntlet': lambda: acc_generic('gem', VALOR, KNIGHT_OUT, cross(hexc('e04040'))),
    'SpectrumLens': lambda: glow(rainbowize(acc_generic('round', ramp('2a2a34', '505060', '8a8aa0', 'c4c4d8', 'f4f4ff'), DARK, inner_gem(hexc('ffffff'))), 0.6), hexc('ffffff'), 1, 0.3),
    'Gearbox': lambda: gear(26, BRASS, BRASS[4], MECH[3], 10),
    'EchoCharm': lambda: glow(acc_generic('charm', ramp('1d1433', '35265e', '574096', '8a6fd6', 'bca8ff'), hexc('0c0818'), inner_gem(hexc('efe8ff'))), hexc('a68cff'), 1, 0.3),
    'TuningPeg': lambda: acc_generic('gem', ramp('1d1433', '35265e', '574096', '8a6fd6', 'bca8ff'), hexc('0c0818'), stripes(hexc('efe8ff'), 2)),
    'PermafrostBand': lambda: glow(acc_generic('band', ICE, ICE_OUT, None), hexc('c4ecff'), 1, 0.3),
    'Snowglobe': globe,
    'IndexCard': card,
    'ErrantQuill': lambda: quill(INK, INK_OUT),
    'PollinatorsWreath': lambda: acc_generic('band', PETAL, PETAL_OUT, dot((13, 2), (3, 13), (22, 13), (13, 23), c=SUN[3])),
    'ThornyCorsage': lambda: acc_generic('heart', PETAL, PETAL_OUT, dot((7, 18), (18, 18), c=LEAF[3])),
    'ScarabBrooch': lambda: glow(acc_generic('gem', GILT, GILT_OUT, inner_gem(hexc('2a5aa8'), 3)), hexc('fff0a0'), 1, 0.25),
    'SandTimer': lambda: hourglass(SAND, GILT_OUT),
    'CometTail': lambda: glow(acc_generic('charm', STAR, DARK, star(hexc('ffffff'), 5)), hexc('fff4c0'), 1, 0.35),
    'PlumeQuill': lambda: glow(quill(STAR, DARK), hexc('fff4c0'), 1, 0.3),
    'PenumbralShroud': lambda: acc_generic('gem', ECLIPSE, ECLIPSE_OUT, inner_gem(SUN[3], 2)),
    'MeridianLine': lambda: glow(compass(CHART, CHART_OUT), hexc('74a6dc'), 1, 0.3),
    'LookingGlass': lambda: glow(acc_generic('round', ramp('1f2538', '3d4766', '67759e', '9eabd0', 'd2dbf3', 'ffffff'), DARK, dot((9, 8), (10, 9), (11, 10), c=hexc('ffffff'))), hexc('d2dbff'), 1, 0.35),
    'PrimordialEmber': lambda: glow(acc_generic('gem', ORIGIN, DARK, inner_gem(FIRE[3])), hexc('ffffff'), 1, 0.35),
    'GodsparkLocket': lambda: glow(acc_generic('charm', HOLY, HOLY_OUT, star(hexc('ffffff'), 5)), hexc('fff4c0'), 2, 0.45),
}


def main():
    for name, fn in S.items():
        save(fn(), D + name)


if __name__ == '__main__':
    main()
