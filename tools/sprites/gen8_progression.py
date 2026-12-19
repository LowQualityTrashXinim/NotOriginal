"""v0.8 progression sprites: the ten vanilla boss materials and the Unwelcome debuff.
Run from the mod root: python3 tools/sprites/gen8_progression.py"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403,E402
from generate import save  # noqa: E402

D = 'Content/Items/Materials/'

GEL = ramp('0a2a6a', '1a4ab0', '3a7ae8', '7ab0ff', 'd0e8ff')
GOLDR = ramp('5a3a08', '9a6a10', 'd8a820', 'ffd84a', 'fff4b0')
IRIS = ramp('2a0606', '6a0e0e', 'b02020', 'e85a4a', 'ffc0b0')
WHITE = ramp('6a5a5a', 'a89a9a', 'd8d0d0', 'f0ecec', 'ffffff')
BONE = ramp('4a3a28', '7a6648', 'b0a07a', 'dcd0aa', 'f8f0d8')
CURSE = ramp('0a1a2a', '1a3a5a', '2a6aa0', '5ab0e8', 'b0f0ff')
SHADOW = ramp('0a0610', '1e1428', '362648', '58426e', '8a72a0')
FLESH = ramp('2a0610', '5a0e20', '9a2238', 'd04a5a', 'f8909a')
PINKGEL = ramp('4a0a3a', '8a1a6a', 'd04aa8', 'ff8ad8', 'ffd8f4')
PETAL = ramp('3a061a', '7a0e34', 'c02a5a', 'f0608a', 'ffb8cc')
LEAF = ramp('0a2a0a', '1a4a12', '2e7a22', '5ab03a', 'a8e07a')
SEA = ramp('041a2a', '0a3a5a', '1a6a98', '3aa8d0', 'a0e8ff')
RAIN = ramp('2a1a4a', '5a3a8a', 'a070d8', 'f0a0ff', 'ffffff')
CULT = ramp('061a1a', '0e3a3a', '1a6a6a', '3aa8a0', 'a0fff0')
VIOLET = ramp('1a0628', '3a0e5a', '6a2a9a', 'a85ad8', 'e0b0ff')


def finish(img, out):
    outline(img, out)
    return img


def shaded_ellipse(img, box, rampc, light=(-0.6, -0.8)):
    x0, y0, x1, y1 = box
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    rx, ry = (x1 - x0) / 2, (y1 - y0) / 2
    for y in range(int(y0), int(y1) + 1):
        for x in range(int(x0), int(x1) + 1):
            dx, dy = (x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry
            d = dx * dx + dy * dy
            if d <= 1:
                l = -(dx * light[0] + dy * light[1]) * 0.6 + (1 - d) * 0.5
                i = max(0, min(len(rampc) - 1, int(1 + l * 3)))
                put(img, x, y, rampc[i])


def crowned_gel():
    img = canvas(22, 22)
    shaded_ellipse(img, (2, 8, 19, 20), GEL)
    for x, y in [(6, 11), (7, 11), (6, 12)]:
        put(img, x, y, GEL[4])
    # a tiny gold crown sitting on top
    for x in range(6, 16):
        put(img, x, 7, GOLDR[2])
        put(img, x, 6, GOLDR[3])
    for x in (6, 9, 12, 15):
        put(img, x, 5, GOLDR[3])
        put(img, x, 4, GOLDR[4])
    put(img, 10, 5, GOLDR[3]); put(img, 11, 5, GOLDR[3])
    put(img, 11, 6, IRIS[3])
    return finish(img, (6, 14, 40, 255))


def watchers_iris():
    img = canvas(22, 22)
    shaded_ellipse(img, (2, 2, 19, 19), WHITE)
    shaded_ellipse(img, (6, 6, 15, 15), IRIS)
    shaded_ellipse(img, (8.5, 8.5, 12.5, 12.5), [(10, 0, 0, 255)] * 5)
    put(img, 8, 8, IRIS[4]); put(img, 9, 8, (255, 255, 255, 255))
    for (x, y) in [(3, 10), (4, 13), (17, 8), (18, 11), (5, 5), (16, 15)]:
        put(img, x, y, IRIS[2])
    return finish(img, (40, 10, 10, 255))


def cursed_marrow():
    img = canvas(22, 22)
    # a bone shaft running diagonally with knobby ends
    line(img, [(5, 16), (16, 5)], BONE[3], width=4)
    for c in [(4, 15), (6, 18), (15, 3), (18, 6)]:
        shaded_ellipse(img, (c[0] - 2, c[1] - 2, c[0] + 2, c[1] + 2), BONE)
    # blue cursed marrow leaking from a crack in the middle
    for (x, y) in [(10, 11), (11, 10), (11, 11), (12, 10), (10, 12)]:
        put(img, x, y, CURSE[3])
    put(img, 11, 10, CURSE[4])
    img = finish(img, (40, 30, 20, 255))
    glow(img, CURSE[3], radius=1, strength=0.35)
    return img


def shadow_antler():
    img = canvas(22, 24)
    pts = [(4, 22), (7, 14), (5, 8), (3, 2), (7, 6), (9, 12), (12, 5), (11, 1), (14, 4), (13, 9), (17, 6), (19, 3),
           (18, 9), (12, 15), (9, 22)]
    poly(img, pts, SHADOW[2])
    shade_by_light(img, SHADOW)
    for (x, y) in [(8, 17), (10, 12), (13, 7), (17, 7)]:
        put(img, x, y, SHADOW[4])
    return finish(img, (6, 2, 10, 255))


def fleshbound_sinew():
    img = canvas(22, 22)
    for i in range(3):
        pts = []
        for t in range(0, 19):
            x = 2 + t
            y = 11 + math.sin(t * 0.7 + i * 2.0) * 4 + (i - 1) * 2
            pts.append((x, y))
        line(img, pts, FLESH[1 + i], width=2)
    for t in range(3, 19, 4):
        put(img, 2 + t, 11 + int(math.sin(t * 0.7 + 2.0) * 4), FLESH[4])
    return finish(img, (30, 4, 10, 255))


def royal_gelatin():
    img = canvas(20, 22)
    # a faceted pink crystal of gel
    pts = [(10, 1), (17, 7), (15, 18), (10, 21), (5, 18), (3, 7)]
    poly(img, pts, PINKGEL[2])
    poly(img, [(10, 1), (17, 7), (10, 9)], PINKGEL[3])
    poly(img, [(10, 1), (10, 9), (3, 7)], PINKGEL[4])
    poly(img, [(3, 7), (10, 9), (5, 18)], PINKGEL[2])
    poly(img, [(10, 9), (15, 18), (10, 21), (5, 18)], PINKGEL[1])
    put(img, 8, 5, (255, 255, 255, 255))
    img = finish(img, (40, 4, 34, 255))
    glow(img, PINKGEL[3], radius=1, strength=0.3)
    return img


def bulb_petal():
    img = canvas(22, 22)
    pts = [(3, 19), (2, 12), (5, 5), (11, 1), (18, 3), (20, 9), (16, 16), (9, 19)]
    poly(img, pts, PETAL[2])
    shade_by_light(img, PETAL)
    line(img, [(4, 18), (9, 12), (15, 6)], PETAL[1])
    for (x, y) in [(3, 19), (4, 20), (2, 20)]:
        put(img, x, y, LEAF[3])
    return finish(img, (40, 4, 18, 255))


def tempest_fin():
    img = canvas(22, 22)
    pts = [(2, 20), (6, 12), (10, 5), (17, 1), (15, 8), (19, 14), (13, 13), (9, 20)]
    poly(img, pts, SEA[2])
    shade_by_light(img, SEA)
    for i in range(3):
        line(img, [(5 + i * 3, 19), (10 + i * 2, 9 - i)], SEA[1])
    put(img, 16, 3, SEA[4]); put(img, 15, 4, SEA[4])
    return finish(img, (2, 14, 24, 255))


def radiant_wingscale():
    img = canvas(22, 22)
    pts = [(11, 1), (19, 8), (17, 17), (11, 21), (5, 17), (3, 8)]
    poly(img, pts, RAIN[2])
    hues = [(255, 120, 160, 255), (255, 210, 120, 255), (150, 255, 170, 255), (120, 200, 255, 255), (210, 140, 255, 255)]
    for y in range(22):
        for x in range(22):
            c = get(img, x, y)
            if c[3]:
                h = hues[int((x + y) / 4) % len(hues)]
                put(img, x, y, mix(c, h, 0.45))
    line(img, [(11, 3), (11, 19)], (255, 255, 255, 200))
    img = finish(img, (40, 20, 60, 255))
    glow(img, (255, 230, 255, 255), radius=1, strength=0.35)
    return img


def eldritch_sigil():
    img = canvas(22, 22)
    shaded_ellipse(img, (1, 1, 20, 20), CULT)
    shaded_ellipse(img, (4, 4, 17, 17), [(4, 14, 14, 255)] * 5)
    # a crescent and an eye carved into the tablet
    for a in range(0, 360, 12):
        r = 5
        x = 10.5 + math.cos(math.radians(a)) * r
        y = 10.5 + math.sin(math.radians(a)) * r
        if not (200 < a < 340):
            put(img, x, y, CULT[4])
    shaded_ellipse(img, (8, 9, 13, 12), CULT)
    put(img, 10, 10, (10, 0, 20, 255)); put(img, 11, 10, (10, 0, 20, 255))
    img = finish(img, (2, 10, 10, 255))
    glow(img, CULT[3], radius=1, strength=0.3)
    return img


def unwelcome_buff():
    img = canvas(32, 32)
    shaded_ellipse(img, (4, 4, 27, 27), VIOLET)
    # a closed gate: two bars and a lock
    for x in (11, 20):
        rect(img, (x, 8, x + 1, 24), (20, 6, 30, 255))
    rect(img, (9, 10, 22, 11), (20, 6, 30, 255))
    rect(img, (13, 15, 18, 20), GOLDR[3])
    put(img, 15, 17, (20, 6, 30, 255)); put(img, 16, 17, (20, 6, 30, 255))
    for y in (13, 14):
        put(img, 14, y, GOLDR[2]); put(img, 17, y, GOLDR[2])
    put(img, 15, 12, GOLDR[2]); put(img, 16, 12, GOLDR[2])
    return finish(img, (10, 2, 18, 255))


def main():
    save(crowned_gel(), D + 'CrownedGel')
    save(watchers_iris(), D + 'WatchersIris')
    save(cursed_marrow(), D + 'CursedMarrow')
    save(shadow_antler(), D + 'ShadowAntler')
    save(fleshbound_sinew(), D + 'FleshboundSinew')
    save(royal_gelatin(), D + 'RoyalGelatin')
    save(bulb_petal(), D + 'BulbPetal')
    save(tempest_fin(), D + 'TempestFin')
    save(radiant_wingscale(), D + 'RadiantWingscale')
    save(eldritch_sigil(), D + 'EldritchSigil')
    save(unwelcome_buff(), 'Content/Buffs/Unwelcome')


# ------------------------------------------------------------------ v0.8.2 summon materials
BARK = ramp('2a170c', '4a2c17', '6e4524', '93643a', 'b98a55')
MOSSG = ramp('0e2a0a', '1e4a14', '3a7a22', '6ab03a', 'b0e07a')
FUR = ramp('2a1a10', '4a3020', '6e4a32', '9a6e4e', 'c8a07a')
WISPC = ramp('2a1a06', '6a3a0a', 'c06a10', 'ffb040', 'fff0b0')
STEELC = ramp('1a1a22', '3a3a48', '6a6a7a', 'a0a0b0', 'e0e0ec')
ICEC = ramp('0a2a4a', '1a5a8a', '4a9ad0', '9ad8ff', 'f0ffff')
DRY = ramp('2a1a10', '5a3a1a', '8a5a2a', 'b8864a', 'e0b87a')
STARC = ramp('3a2a06', '8a6a0a', 'e0b020', 'fff070', 'ffffff')


def rootknot():
    img = canvas(20, 20)
    shaded_ellipse(img, (4, 4, 15, 15), BARK)
    for pts in [[(9, 9), (2, 3)], [(10, 10), (18, 4)], [(9, 11), (3, 18)], [(11, 11), (17, 18)]]:
        line(img, pts, BARK[2])
    for (x, y) in [(7, 6), (12, 7), (9, 12)]:
        put(img, x, y, MOSSG[3])
    put(img, 8, 8, BARK[4])
    return finish(img, (20, 10, 4, 255))


def burrow_tuft():
    img = canvas(20, 20)
    shaded_ellipse(img, (3, 6, 16, 17), FUR)
    for x in range(4, 16, 2):
        line(img, [(x, 8), (x + 1, 3 + (x % 3))], FUR[3])
    for (x, y) in [(6, 12), (10, 14), (13, 11)]:
        put(img, x, y, FUR[1])
    return finish(img, (24, 14, 6, 255))


def wisp_cinder():
    img = canvas(18, 20)
    poly(img, [(9, 1), (14, 8), (15, 13), (12, 18), (6, 18), (3, 13), (4, 8)], WISPC[2])
    poly(img, [(9, 5), (12, 11), (11, 16), (7, 16), (6, 11)], WISPC[3])
    poly(img, [(9, 9), (10, 13), (9, 15), (8, 13)], WISPC[4])
    img = finish(img, (40, 16, 2, 255))
    glow(img, WISPC[3], radius=1, strength=0.35)
    return img


def prism_mote():
    img = canvas(18, 18)
    poly(img, [(9, 1), (16, 9), (9, 16), (2, 9)], RAIN[2])
    poly(img, [(9, 1), (16, 9), (9, 9)], RAIN[3])
    poly(img, [(9, 1), (9, 9), (2, 9)], RAIN[4])
    put(img, 8, 5, (255, 255, 255, 255))
    img = finish(img, (40, 20, 60, 255))
    glow(img, (255, 220, 255, 255), radius=1, strength=0.4)
    return img


def tarnished_crest():
    img = canvas(20, 22)
    poly(img, [(2, 2), (17, 2), (17, 10), (10, 20), (2, 10)], STEELC[2])
    shade_by_light(img, STEELC)
    line(img, [(10, 4), (10, 16)], (90, 70, 40, 255))
    line(img, [(5, 8), (15, 8)], (90, 70, 40, 255))
    for (x, y) in [(4, 4), (15, 12), (6, 13)]:
        put(img, x, y, (110, 90, 50, 255))
    return finish(img, (10, 10, 14, 255))


def rime_splinter():
    img = canvas(18, 22)
    poly(img, [(9, 1), (13, 8), (12, 20), (8, 21), (5, 12), (6, 6)], ICEC[2])
    shade_by_light(img, ICEC)
    line(img, [(9, 3), (9, 18)], ICEC[4])
    img = finish(img, (6, 20, 40, 255))
    glow(img, ICEC[3], radius=1, strength=0.3)
    return img


def withered_petal():
    img = canvas(20, 20)
    poly(img, [(3, 17), (2, 10), (6, 4), (12, 2), (17, 5), (17, 11), (12, 16)], DRY[2])
    shade_by_light(img, DRY)
    line(img, [(4, 16), (9, 10), (14, 5)], DRY[1])
    for (x, y) in [(12, 4), (15, 9), (6, 12)]:
        put(img, x, y, PETAL[2])
    return finish(img, (30, 16, 6, 255))


def starshard():
    img = canvas(20, 20)
    pts = []
    for k in range(10):
        r = 9 if k % 2 == 0 else 4
        a = -math.pi / 2 + k * math.pi / 5
        pts.append((9.5 + math.cos(a) * r, 10 + math.sin(a) * r))
    poly(img, pts, STARC[3])
    shade_by_light(img, STARC)
    put(img, 9, 8, (255, 255, 255, 255))
    img = finish(img, (50, 30, 4, 255))
    glow(img, STARC[3], radius=1, strength=0.4)
    return img


def sealed_reliquary():
    """2x2 tile sheet (16 px tiles with 2 px padding): a stone chest bound with violet seals."""
    art = canvas(32, 32)
    STONE = ramp('1e1a26', '3a3446', '5a526a', '847a96', 'b0a8c0')
    rect(art, (2, 10, 29, 31), STONE[2])
    rect(art, (1, 6, 30, 13), STONE[3])
    rect(art, (1, 13, 30, 14), STONE[1])
    shade_by_light(art, STONE)
    for x in (6, 25):
        rect(art, (x, 6, x + 1, 31), VIOLET[3])
    rect(art, (13, 15, 18, 22), GOLDR[3])
    put(art, 15, 18, (20, 6, 30, 255)); put(art, 16, 18, (20, 6, 30, 255)); put(art, 15, 19, (20, 6, 30, 255))
    for (x, y) in [(10, 9), (21, 9), (15, 8)]:
        put(art, x, y, VIOLET[4])
    outline(art, (10, 6, 14, 255))
    sheet = canvas(36, 36)
    for qx in range(2):
        for qy in range(2):
            sheet.alpha_composite(art.crop((qx * 16, qy * 16, qx * 16 + 16, qy * 16 + 16)), (qx * 18, qy * 18))
    return sheet


def main_082():
    save(sealed_reliquary(), 'Content/Tiles/SealedReliquary')
    save(rootknot(), D + 'Rootknot')
    save(burrow_tuft(), D + 'BurrowTuft')
    save(wisp_cinder(), D + 'WispCinder')
    save(prism_mote(), D + 'PrismMote')
    save(tarnished_crest(), D + 'TarnishedCrest')
    save(rime_splinter(), D + 'RimeSplinter')
    save(withered_petal(), D + 'WitheredPetal')
    save(starshard(), D + 'Starshard')


if __name__ == '__main__':
    main()
    main_082()
