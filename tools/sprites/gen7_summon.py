"""Wave 7 summon sprites. Run from the mod root: python3 tools/sprites/gen7_summon.py"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403,E402
from generate import save, buff_icon, GOLD, STEEL, DARK, WOOD, LEAF  # noqa: E402
from generate_wave2 import whip_sheet, whip_icon, SEA, CORAL, INK, PARCH, SEA_OUT  # noqa: E402
from generate_wave3 import EMBER, FIRE, ICE, STAR, NIGHT, EMBER_OUT, ICE_OUT, sparkle, bell_shape  # noqa: E402
from generate_wave4 import CHLORO, MECH, rainbowize  # noqa: E402
from generate_wave5 import staff, BONE, SUN, VOID, LUNAR, VOID_OUT  # noqa: E402
from gen6_items import gear, LOAM, WISP, MOSS, STONE, BRASS, PETAL, GILT, ECLIPSE, HOLY, CHART, LOAM_OUT, WISP_OUT, MOSS_OUT, BRASS_OUT, PETAL_OUT, GILT_OUT, ECLIPSE_OUT, HOLY_OUT, CHART_OUT  # noqa: E402
from generate_wave4 import ORIGIN  # noqa: E402

D = 'Content/Items/Weapons/Summon/'
FUR = ramp('3a2414', '6a4426', 'a06a3e', 'cc9a66', 'f0d0a8')
HELL = ramp('2a0a04', '5a1408', '9a2a0c', 'e05a10', 'ffa040')
BEE = ramp('2a1a04', '6a4a08', 'c09a10', 'f0d040', 'fff0a0')
LEATHER = ramp('2a1608', '4e2c12', '7a4a22', 'a66e3a', 'd09a62')
SILK = ramp('1a1a1e', '34343c', '5a5a66', '9a9aa8', 'dcdce6')
WRAITH = ramp('0a1a2a', '1a3a5a', '3a6a9a', '7ab0e0', 'd0f0ff')
PRISM = ramp('2a2a34', '505060', '8a8aa0', 'c4c4d8', 'f4f4ff')


def frames2(fn):
    return sheet([fn(0), fn(1)])


def critter(w, h, body, out, draw):
    img = canvas(w, h)
    draw(img)
    shade_by_light(img, body, (-1, -1))
    outline(img, out)
    return img


# ------------------------------------------------------------------ minions
def squirrel(i):
    def d(img):
        ellipse(img, (6, 6, 18, 16), FUR[2])
        ellipse(img, (14, 3, 21, 10), FUR[2])
        poly(img, [(1, 4), (6, 8), (6, 14), (2, 12)], FUR[3])
        poly(img, [(4, 16 if i else 12), (20, 16 if i else 12), (12, 19 if i else 15)], FUR[3])
        put(img, 18, 5, DARK)
    return critter(24, 20, FUR, hexc('1a0e06'), d)


def dragonfly(i):
    def d(img):
        line(img, [(2, 7), (18, 7)], SEA[3], 2)
        ellipse(img, (16, 4, 21, 10), SEA[3])
        wy = 2 if i else 4
        for x in (8, 12):
            ellipse(img, (x - 3, wy - 2, x + 3, wy + 2), hexc('e0f8ff', 170))
            ellipse(img, (x - 3, 10, x + 3, 13 - (0 if i else 1)), hexc('e0f8ff', 170))
    return critter(22, 14, SEA, SEA_OUT, d)


def mole():
    img = canvas(22, 20)
    ellipse(img, (2, 4, 18, 18), LOAM[2])
    shade_by_light(img, LOAM, (-1, -1))
    ellipse(img, (15, 8, 21, 13), hexc('e89090'))
    put(img, 19, 9, hexc('ffd0d0'))
    for (x, y) in [(4, 17), (8, 18), (12, 18)]:
        put(img, x, y, hexc('f0d0b8'))
    put(img, 13, 8, DARK)
    outline(img, LOAM_OUT)
    return img


def meteor_shard():
    img = canvas(20, 20)
    poly(img, [(4, 4), (14, 2), (18, 10), (12, 18), (3, 13)], ramp('2a0e0a', '5a2014', '8a3a22', 'b45a32', 'e08a4a')[2])
    shade_by_light(img, ramp('2a0e0a', '5a2014', '8a3a22', 'b45a32', 'e08a4a'), (-1, -1))
    for (x, y) in [(8, 8), (12, 12), (7, 13)]:
        put(img, x, y, FIRE[2])
    outline(img, EMBER_OUT)
    return glow(img, hexc('ff8a30'), 1, 0.35)


def skull_lantern():
    img = canvas(22, 22)
    ellipse(img, (3, 2, 19, 16), BONE[3])
    rect(img, (6, 14, 16, 19), BONE[3])
    shade_by_light(img, BONE, (-1, -1))
    rect(img, (6, 7, 9, 10), FIRE[2])
    rect(img, (13, 7, 16, 10), FIRE[2])
    for x in (8, 11, 14):
        put(img, x, 17, DARK)
    outline(img, DARK)
    return glow(img, hexc('ff9a30'), 1, 0.3)


def magma_wisp():
    img = canvas(20, 20)
    ellipse(img, (3, 3, 16, 16), HELL[3])
    ellipse(img, (6, 6, 12, 12), FIRE[4])
    poly(img, [(6, 4), (10, 0), (13, 4)], HELL[4])
    outline(img, EMBER_OUT)
    return glow(img, hexc('ff6a20'), 2, 0.4)


def anglerfish():
    img = canvas(28, 22)
    ellipse(img, (2, 6, 22, 20), hexc('2a3a5a'))
    shade_by_light(img, ramp('0e1a2e', '1a2a4a', '2a3a5a', '3a5a8a', '6a8ac0'), (-1, -1))
    for x in range(14, 22, 2):
        put(img, x, 15, hexc('ffffff'))
    line(img, [(16, 7), (20, 2), (24, 3)], hexc('6a8ac0'))
    ellipse(img, (23, 2, 27, 6), hexc('c0f8ff'))
    put(img, 15, 10, hexc('ffffff'))
    outline(img, hexc('040810'))
    return img


def prism_familiar():
    img = canvas(20, 20)
    poly(img, [(10, 1), (18, 10), (10, 19), (2, 10)], PRISM[3])
    poly(img, [(10, 4), (14, 10), (10, 15)], PRISM[4])
    outline(img, DARK)
    return rainbowize(img, 0.6)


def unicorn_foal():
    img = canvas(32, 26)
    ellipse(img, (6, 8, 24, 20), hexc('f4f0ff'))
    ellipse(img, (20, 3, 30, 12), hexc('f4f0ff'))
    for x in (8, 12, 18, 22):
        rect(img, (x, 18, x + 1, 24), hexc('e0dcf0'))
    shade_by_light(img, ramp('8a84a0', 'b8b2cc', 'dcd8ec', 'f4f0ff', 'ffffff'), (-1, -1))
    line(img, [(28, 4), (31, 0)], GOLD[3])
    for k, c in enumerate(['ff6a6a', 'ffd06a', '6aff8a', '6ab0ff']):
        line(img, [(18 - k, 4 + k), (10 - k, 8 + k)], hexc(c))
    put(img, 26, 6, DARK)
    outline(img, hexc('3a3450'))
    return img


def lantern_ghost():
    img = canvas(24, 28)
    ellipse(img, (2, 2, 21, 20), hexc('d0f0ff', 210))
    poly(img, [(2, 12), (21, 12), (19, 26), (15, 22), (11, 27), (7, 22), (3, 26)], hexc('d0f0ff', 210))
    shade_by_light(img, WRAITH, (-1, -1))
    rect(img, (7, 8, 9, 11), DARK)
    rect(img, (14, 8, 16, 11), DARK)
    outline(img, hexc('3a6a9a', 200))
    return img


def prime_seed():
    img = canvas(24, 24)
    ellipse(img, (4, 4, 19, 19), ORIGIN[3])
    shade_by_light(img, ORIGIN, (-1, -1))
    line(img, [(12, 4), (12, 0)], LEAF[3])
    put(img, 13, 1, LEAF[4])
    outline(img, DARK)
    return img


# ------------------------------------------------------------------ sentries
def candle_sentry():
    img = canvas(16, 30)
    rect(img, (4, 8, 11, 28), hexc('f0e8d0'))
    shade_by_light(img, ramp('8a8270', 'c8c0a8', 'ece6d4', 'fffcf0'), (-1, -1))
    rect(img, (2, 26, 13, 29), BRASS[2])
    line(img, [(7, 4), (7, 7)], DARK)
    ellipse(img, (5, 0, 9, 5), WISP[3])
    outline(img, DARK)
    return glow(img, hexc('6ae6c8'), 1, 0.3)


def apiary():
    img = canvas(28, 30)
    for k in range(5):
        y = 4 + k * 5
        w = [8, 11, 12, 11, 9][k]
        ellipse(img, (14 - w, y, 13 + w, y + 6), BEE[2 + (k % 2)])
    shade_by_light(img, BEE, (-1, -1))
    ellipse(img, (11, 20, 16, 25), DARK)
    outline(img, hexc('1c1002'))
    return img


def silkspinner():
    img = canvas(30, 22)
    ellipse(img, (8, 6, 22, 18), SILK[1])
    ellipse(img, (18, 8, 26, 16), SILK[2])
    for k in range(4):
        line(img, [(12 + k * 3, 14), (4 + k * 5, 21)], SILK[1])
    shade_by_light(img, SILK, (-1, -1))
    put(img, 23, 11, hexc('ff3a3a'))
    put(img, 24, 13, hexc('ff3a3a'))
    outline(img, DARK)
    return img


def pendulum():
    g = gear(26, BRASS, BRASS[4], MECH[3], 10)
    return g


def snowman():
    img = canvas(26, 40)
    ellipse(img, (2, 18, 24, 39), hexc('f4f8ff'))
    ellipse(img, (5, 6, 21, 22), hexc('f4f8ff'))
    shade_by_light(img, ramp('8aa0b8', 'b8cce0', 'dceaf8', 'f4f8ff', 'ffffff'), (-1, -1))
    rect(img, (6, 2, 20, 7), DARK)
    rect(img, (3, 6, 23, 8), DARK)
    put(img, 10, 12, DARK)
    put(img, 16, 12, DARK)
    line(img, [(13, 14), (19, 15)], FIRE[2])
    outline(img, ICE_OUT)
    return img


def flytrap():
    img = canvas(30, 40)
    line(img, [(15, 39), (15, 20)], CHLORO[1], 3)
    poly(img, [(4, 26), (14, 30), (10, 34)], CHLORO[2])
    poly(img, [(26, 26), (16, 30), (20, 34)], CHLORO[2])
    ellipse(img, (3, 2, 27, 22), CHLORO[2])
    shade_by_light(img, CHLORO, (-1, -1))
    ellipse(img, (6, 8, 24, 16), hexc('c03040'))
    rect(img, (5, 11, 25, 12), hexc('7a1020'))
    for x in range(7, 24, 3):
        put(img, x, 9, hexc('ffffff'))
        put(img, x + 1, 15, hexc('ffffff'))
    outline(img, MOSS_OUT)
    return img


def sphinx():
    img = canvas(40, 32)
    ellipse(img, (2, 16, 30, 30), GILT[2])
    rect(img, (20, 24, 38, 30), GILT[2])
    shade_by_light(img, GILT, (-1, -1))
    head = canvas(40, 32)
    poly(head, [(24, 2), (36, 2), (39, 18), (21, 18)], hexc('2a5aa8'))
    for y in range(4, 18, 3):
        line(head, [(22, y), (38, y)], GILT[4])
    ellipse(head, (25, 4, 35, 16), GILT[3])
    put(head, 28, 9, DARK)
    put(head, 32, 9, DARK)
    line(head, [(29, 13), (31, 13)], GILT[1])
    img.alpha_composite(head)
    outline(img, GILT_OUT)
    return img


def surveyor():
    img = canvas(26, 30)
    ellipse(img, (3, 6, 22, 24), CHART[2])
    rect(img, (1, 13, 24, 16), STEEL[3])
    ellipse(img, (9, 11, 16, 18), hexc('c4e2ff'))
    put(img, 12, 13, hexc('ffffff'))
    line(img, [(12, 6), (12, 1)], STEEL[3])
    shade_by_light(img, CHART, (-1, -1))
    outline(img, CHART_OUT)
    return glow(img, hexc('74a6dc'), 1, 0.25)


# ------------------------------------------------------------------ items
def s_staff(shaft, head, out, glow_c=None):
    return staff(38, shaft, head, out, glow_c, 20)


def head_of(img_fn, scale=0.7):
    def head(img, x, y):
        h = img_fn()
        if h.height > 20 or h.width > 20:
            f = 18 / max(h.width, h.height)
            h = h.resize((max(1, int(h.width * f)), max(1, int(h.height * f))))
        img.alpha_composite(h, (int(x - h.width / 2), int(y - h.height / 2)))
    return head


def whip_tip(c):
    def tip(img, top):
        poly(img, [(4, top), (6, top), (8, top + 14), (5, top + 17), (2, top + 14)], c)
    return tip


def main():
    out = {}
    out['FlyingSquirrel'] = frames2(squirrel)
    out['DragonflyMinion'] = frames2(dragonfly)
    out['TunnelMole'] = mole()
    out['MeteorShardMinion'] = meteor_shard()
    out['SkullLanternMinion'] = skull_lantern()
    out['MagmaWispMinion'] = magma_wisp()
    out['AnglerfishMinion'] = anglerfish()
    out['PrismFamiliar'] = prism_familiar()
    out['UnicornFoal'] = unicorn_foal()
    out['LanternGhost'] = lantern_ghost()
    out['PrimeSeed'] = prime_seed()
    out['CandleSentry'] = candle_sentry()
    out['ApiarySentry'] = apiary()
    out['SilkspinnerSentry'] = silkspinner()
    out['PendulumSentry'] = pendulum()
    out['SnowmanSentry'] = snowman()
    out['FlytrapSentry'] = flytrap()
    out['SphinxSentry'] = sphinx()
    out['SurveyorSentry'] = surveyor()

    out['AcornSquirrelStaff'] = s_staff(WOOD, head_of(lambda: squirrel(0)), DARK)
    out['DragonflyStaff'] = s_staff(WOOD, head_of(lambda: dragonfly(0)), DARK)
    out['MoleWhistle'] = s_staff(LOAM, head_of(mole), LOAM_OUT)
    out['MeteorShardStaff'] = s_staff(STEEL, head_of(meteor_shard), DARK, hexc('ff8a30'))
    out['SkullLanternStaff'] = s_staff(BONE, head_of(skull_lantern), DARK)
    out['MagmaWispStaff'] = s_staff(HELL, head_of(magma_wisp), EMBER_OUT)
    out['AnglerfishStaff'] = s_staff(SEA, head_of(anglerfish), SEA_OUT)
    out['PrismFamiliarStaff'] = s_staff(PRISM, head_of(prism_familiar), DARK)
    out['UnicornFoalStaff'] = s_staff(HOLY, head_of(unicorn_foal), HOLY_OUT)
    out['HauntedLanternStaff'] = s_staff(WRAITH, head_of(lantern_ghost), hexc('060c14'), hexc('a0d8ff'))
    out['PrimeSeedStaff'] = s_staff(ORIGIN, head_of(prime_seed), DARK, hexc('ffffff'))
    out['DuskwingStaff'] = s_staff(ECLIPSE, head_of(lambda: canvas_moth()), ECLIPSE_OUT, hexc('d8b0ff'))
    out['ConstellationStaff'] = s_staff(LUNAR, head_of(star_head), VOID_OUT, hexc('c8e0ff'))
    out['CandleSentryStaff'] = s_staff(WOOD, head_of(candle_sentry), DARK)
    out['ApiaryStaff'] = s_staff(WOOD, head_of(apiary), DARK)
    out['SilkspinnerStaff'] = s_staff(SILK, head_of(silkspinner), DARK)
    out['PendulumSentryStaff'] = s_staff(BRASS, head_of(pendulum), BRASS_OUT)
    out['SnowmanSentryStaff'] = s_staff(ICE, head_of(snowman), ICE_OUT)
    out['FlytrapStaff'] = s_staff(CHLORO, head_of(flytrap), MOSS_OUT)
    out['SphinxSentryStaff'] = s_staff(GILT, head_of(sphinx), GILT_OUT)
    out['SurveyorSentryStaff'] = s_staff(CHART, head_of(surveyor), CHART_OUT)

    whips = {
        'LeatherLash': (LEATHER, LEATHER, LEATHER[4], hexc('140a04')),
        'BellropeWhip': (EMBER, ramp('5a3a1a', '8a5a2a', 'c08a4a', 'e8b878', 'fff0c0'), GOLD[3], EMBER_OUT),
        'ChainmailWhip': (STEEL, STEEL, STEEL[4], DARK),
        'ThornbloomLash': (MOSS, PETAL, PETAL[4], PETAL_OUT),
    }
    for name, (handle, body, tipc, o) in whips.items():
        out[name] = whip_icon(handle, body, tipc, o)
        out[name + 'Projectile'] = whip_sheet(handle, body, whip_tip(tipc), o)

    buffs = {
        'SquirrelBuff': out['FlyingSquirrel'].crop((0, 0, 24, 20)), 'DragonflyBuff': out['DragonflyMinion'].crop((0, 0, 22, 14)),
        'MoleBuff': out['TunnelMole'], 'MeteorShardBuff': out['MeteorShardMinion'], 'SkullLanternBuff': out['SkullLanternMinion'],
        'MagmaWispBuff': out['MagmaWispMinion'], 'AnglerfishBuff': out['AnglerfishMinion'], 'PrismFamiliarBuff': out['PrismFamiliar'],
        'UnicornFoalBuff': out['UnicornFoal'], 'HauntedLanternBuff': out['LanternGhost'], 'PrimeSeedBuff': out['PrimeSeed'],
        'DuskwingBuff': canvas_moth(), 'ConstellationBuff': star_head(),
        'LeatherTag': out['LeatherLash'], 'BellropeTag': out['BellropeWhip'], 'ChainmailTag': out['ChainmailWhip'], 'ThornbloomTag': out['ThornbloomLash'],
    }
    for name, img in buffs.items():
        out[name] = buff_icon(img)
    for name, img in out.items():
        save(img, D + name)


def canvas_moth():
    img = canvas(22, 20)
    ellipse(img, (1, 2, 10, 16), SUN[3])
    ellipse(img, (12, 2, 21, 16), ECLIPSE[3])
    rect(img, (10, 4, 11, 17), DARK)
    outline(img, ECLIPSE_OUT)
    return img


def star_head():
    img = canvas(20, 20)
    pts = []
    for k in range(10):
        a = -math.pi / 2 + k * math.pi / 5
        r = 9 if k % 2 == 0 else 4
        pts.append((10 + math.cos(a) * r, 10 + math.sin(a) * r))
    poly(img, pts, hexc('c8e0ff'))
    put(img, 10, 10, hexc('ffffff'))
    outline(img, VOID_OUT)
    return img


if __name__ == '__main__':
    main()
