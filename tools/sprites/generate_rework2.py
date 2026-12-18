"""
Weapon rework, batch 2: projectile sprites for the wave 6 magic and summon weapons.
Orientation: velocity + PiOver2 projectiles point up; SquireLance, CompassNeedle and GrowthVine face right;
RisenMummy faces left (like NPCs).
Run:  python3 tools/sprites/generate_rework2.py
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from generate import save  # noqa: E402
from gen6_items import *  # noqa: F401,F403,E402
from generate_rework1 import radial, rock, up_bolt, petal  # noqa: E402

FP = 'Content/Projectiles/Friendly/'


def soft_orb(size, inner, outer):
    def f(d, a):
        if d >= 1:
            return None
        return with_alpha(inner if d < 0.45 else outer, int(255 * (1 - d) ** 0.6))
    return radial(size, f)


def ring(size, col, width=0.12):
    def f(d, a):
        if 1 - width * 2 < d < 1:
            k = 1 - abs(d - (1 - width)) / width
            return with_alpha(col, int(255 * max(0, k)))
        return None
    return radial(size, f)


def main():
    # --- magic
    cry = canvas(14, 14)
    poly(cry, [(7, 0), (13, 6), (7, 13), (1, 6)], ECLIPSE[3])
    poly(cry, [(7, 0), (13, 6), (7, 6)], ECLIPSE[4])
    put(cry, 6, 4, WHITE)
    outline(cry, ECLIPSE_OUT)
    save(glow(cry, hexc('9a5ad0'), 1, 0.3), FP + 'GeodeCrystal')
    sh = canvas(6, 12)
    poly(sh, [(3, 0), (5, 5), (3, 11), (1, 5)], ECLIPSE[4])
    outline(sh, ECLIPSE_OUT)
    save(sh, FP + 'GeodeShard')

    lw = canvas(14, 14)
    poly(lw, [(7, 0), (12, 8), (7, 13), (2, 8)], WISP[3])
    ellipse(lw, (4, 6, 10, 12), WISP[4])
    put(lw, 7, 9, WHITE)
    outline(lw, WISP_OUT)
    save(glow(lw, hexc('6ae6c8'), 1, 0.4), FP + 'LanternWisp')

    vine = canvas(18, 16)
    for x in range(0, 14):
        y = 10 + round(math.sin(x * 0.7) * 2)
        line(vine, [(x, y), (x, y + 2)], MOSS[3])
    ellipse(vine, (11, 4, 17, 11), LEAF[3])
    put(vine, 15, 6, LEAF[4])
    outline(vine, MOSS_OUT)
    save(vine, FP + 'GrowthVine')

    def bloom(d, a):
        if d < 0.28:
            return SUN[4]
        if d < 1 and math.cos(a * 5) > 1.7 * d - 1.0:
            return PETAL[3] if d > 0.55 else PETAL[4]
        return None
    bl = radial(20, bloom)
    outline(bl, PETAL_OUT)
    save(bl, FP + 'VineBloom')

    blade = canvas(10, 26)
    poly(blade, [(5, 0), (8, 6), (7, 18), (3, 18), (2, 6)], KNIGHT[4])
    line(blade, [(5, 2), (5, 17)], WHITE)
    rect(blade, (1, 18, 8, 19), GOLD[3])
    rect(blade, (4, 20, 5, 25), KNIGHT[1])
    outline(blade, KNIGHT_OUT)
    save(glow(blade, hexc('d8e0f6'), 1, 0.3), FP + 'FeintBlade')

    save(soft_orb(12, hexc('fff4c0'), hexc('dcac4c')), FP + 'ChronoBolt')
    save(petal(10, 14, PETAL, PETAL_OUT), FP + 'HeartPetal')

    def bb(d, a):
        if d >= 1:
            return None
        arm = (math.cos(a * 6 + d * 4) + 1) / 2
        if arm > 0.4 + d * 0.3:
            return with_alpha(PETAL[4] if d < 0.5 else PETAL[3], int(255 * (1 - d) ** 0.5))
        return None
    save(radial(200, bb), FP + 'BloomBurst')

    hand = canvas(20, 36)
    rect(hand, (6, 14, 13, 35), BONE[3])
    for i, x in enumerate((4, 8, 11, 14)):
        rect(hand, (x, 2 + (i % 2) * 2, x + 2, 15), BONE[3 + (i % 2)])
    for y in range(16, 34, 4):
        line(hand, [(6, y), (13, y + 1)], BONE[1])
    shade_by_light(hand, BONE, (-1, -1))
    outline(hand, SAND_OUT)
    save(hand, FP + 'TombHand')

    mframes = []
    for i in range(3):
        m = canvas(20, 40)
        step = [0, 2, -2][i]
        rect(m, (6, 26, 9, 39 - max(0, step)), BONE[2])
        rect(m, (11, 26, 14, 39 - max(0, -step)), BONE[2])
        poly(m, [(4, 12), (16, 12), (15, 27), (5, 27)], BONE[3])
        ellipse(m, (4, 1, 15, 13), BONE[3])
        shade_by_light(m, BONE, (-1, -1))
        for y in range(4, 27, 4):
            line(m, [(4, y), (15, y + 1)], BONE[1])
        put(m, 6, 6, hexc('ffb040'))
        line(m, [(4, 15), (-1, 18 + step)], BONE[3], 2)
        outline(m, SAND_OUT)
        mframes.append(m)
    save(sheet(mframes), FP + 'RisenMummy')

    df = [soft_orb(16, hexc('fffbe0'), hexc('ffc860')), soft_orb(16, hexc('f0e0ff'), hexc('9a5ad0'))]
    save(sheet(df), FP + 'DuskFlare')
    dm = [moth(i, 14, 12, ECLIPSE, ECLIPSE, ECLIPSE_OUT) for i in range(2)]
    save(sheet(dm), FP + 'DuskMoth')

    def portal(d, a):
        if d >= 1:
            return None
        sw = (math.sin(a * 3 + d * 10) + 1) / 2
        if d < 0.35:
            return with_alpha(hexc('0e1a30'), 230)
        return with_alpha(CHART[4] if sw > 0.6 else CHART[2], int(255 * (1 - (d - 0.35) / 0.65) ** 0.4))
    save(radial(40, portal), FP + 'AtlasPortal')
    save(soft_orb(12, WHITE, CHART[3]), FP + 'AtlasBolt')

    def sigil(d, a):
        if 0.92 < d < 1 or 0.62 < d < 0.68:
            return with_alpha(GOLD[3], 230)
        if 0.68 <= d <= 0.92 and math.cos(a * 16) > 0.85:
            return with_alpha(HOLY[4], 220)
        if d < 0.62:
            for k in range(3):
                ang = k * math.tau / 3 + math.pi / 2
                if abs(math.sin(a - ang)) * d < 0.03 and math.cos(a - ang) > 0:
                    return with_alpha(GOLD[3], 200)
        return None
    save(radial(80, sigil), FP + 'ScriptureSigil')

    tw = canvas(6, 18)
    line(tw, [(3, 0), (3, 17)], WOOD[3], 2)
    put(tw, 1, 6, LEAF[4])
    put(tw, 4, 11, WOOD[2])
    outline(tw, DARK)
    save(tw, FP + 'SnapTwig')

    save(up_bolt(8, 22, INK, INK[4], INK_OUT, glow_c=hexc('9278cc')), FP + 'PhantomQuillBolt')

    def sun(d, a):
        if d >= 1:
            return None
        if d < 0.6:
            return SUN[4] if d < 0.35 else SUN[3]
        if math.cos(a * 10) > 0.3:
            return with_alpha(SUN[2], int(255 * (1 - d) * 2.5))
        return None
    save(radial(30, sun), FP + 'HeldSun')

    # --- summon
    save(rock(10, LOAM, LOAM_OUT, 3), FP + 'DirtClod')
    mg = canvas(12, 12)
    ellipse(mg, (1, 1, 10, 10), MOSS[3])
    shade_by_light(mg, MOSS, (-1, -1))
    put(mg, 4, 4, LEAF[4])
    outline(mg, MOSS_OUT)
    save(mg, FP + 'MossGlob')

    lance = canvas(40, 12)
    poly(lance, [(0, 4), (30, 3), (39, 6), (30, 9), (0, 8)], STEEL[3])
    line(lance, [(2, 6), (36, 6)], WHITE)
    rect(lance, (0, 2, 4, 10), GOLD[3])
    outline(lance, KNIGHT_OUT)
    save(lance, FP + 'SquireLance')

    sc = canvas(8, 8)
    poly(sc, [(4, 0), (7, 4), (4, 7), (0, 4)], SUN[3])
    put(sc, 3, 3, WHITE)
    outline(sc, GILT_OUT)
    save(sc, FP + 'MothScale')

    note = canvas(12, 14)
    ellipse(note, (0, 8, 6, 13), HOLY[4])
    line(note, [(6, 1), (6, 10)], HOLY[4])
    line(note, [(6, 1), (11, 3)], HOLY[4], 2)
    outline(note, HOLY_OUT)
    save(note, FP + 'ChoirNote')
    save(ring(128, hexc('fff4d0')), FP + 'HymnRing')
    save(ring(128, hexc('c8fff0'), 0.08), FP + 'KnellRing')

    save(up_bolt(6, 16, ramp('3a0a0a', '6a1414', 'c03030', 'ff6060', 'ffc0c0'), hexc('ffc0c0'), hexc('3a0a0a'), glow_c=hexc('ff6060')), FP + 'RemoteLaser')

    kf = []
    for i in range(3):
        f = canvas(12, 16)
        poly(f, [(6, [0, 1, 2][i]), (11, 9), (6, 15), (1, 9)], WISP[3])
        ellipse(f, (3, 8, 9, 14), WISP[4])
        put(f, 6, 11, WHITE)
        kf.append(glow(f, hexc('6ae6c8'), 1, 0.35))
    save(sheet(kf), FP + 'KeeperFlame')

    needle = canvas(64, 10)
    for x in range(64):
        for y in range(10):
            d = abs(y - 4.5) / 5
            if d < 1:
                put(needle, x, y, with_alpha(WHITE if d < 0.3 else CHART[4], int(255 * (1 - d) * (0.6 + 0.4 * x / 63))))
    save(needle, FP + 'CompassNeedle')

    save(up_bolt(6, 12, BRASS, BRASS[4], BRASS_OUT), FP + 'ClockBolt')
    ps = canvas(10, 10)
    ellipse(ps, (1, 1, 8, 8), CHLORO[3])
    put(ps, 3, 3, PETAL[4])
    put(ps, 6, 5, PETAL[4])
    outline(ps, DARK)
    save(ps, FP + 'PodSeed')
    save(soft_orb(14, hexc('fff0b0'), hexc('c49a20')), FP + 'CanopicCurse')

    sp = canvas(24, 24)
    for y in range(24):
        for x in range(24):
            d = math.hypot((x - 12) / 11, (y - 10) / 10)
            if d < 1 and not (y > 16 and (x // 4) % 2 == 0):
                put(sp, x, y, with_alpha(hexc('c8f0e8') if d < 0.6 else hexc('7ab0a8'), int(230 * (1 - d * 0.5))))
    put(sp, 8, 9, DARK)
    put(sp, 15, 9, DARK)
    rect(sp, (8, 1, 15, 3), GILT[3])
    save(sp, FP + 'CanopicSpirit')

    def shade_b(d, a):
        if d >= 1:
            return None
        arm = (math.sin(a * 4 - d * 8) + 1) / 2
        if arm > 0.5:
            return with_alpha(MIRROR[4] if d < 0.5 else ECLIPSE[3], int(255 * (1 - d) ** 0.5))
        return None
    save(radial(140, shade_b), FP + 'ShadeBurst')
    print('rework batch 2 sprites written')


if __name__ == '__main__':
    main()
