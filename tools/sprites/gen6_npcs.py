"""Wave 6 boss and enemy sprites (imported by generate_wave6.py). NPC sprites face left, like vanilla."""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403
from gen6_items import *  # noqa: F401,F403


def layer(img, r, draw):
    """Draw and shade a part on its own canvas, then composite it, so shading never recolours other parts."""
    part = canvas(img.width, img.height)
    draw(part)
    shade_by_light(part, r, (-1, -1))
    img.alpha_composite(part)


def boss_sheet(draw, w, h, n=4, out=DARK, glow_c=None):
    frames_ = []
    for f in range(n):
        img = canvas(w, h)
        draw(img, f, f / n * math.tau)
        outline(img, out)
        if glow_c:
            img = glow(img, glow_c, 1, 0.25)
        frames_.append(img)
    return sheet(frames_)


# ================================================================== bosses
def burrowmother():
    def d(img, f, t):
        ellipse(img, (14, 10, 90, 58), LOAM[3])
        shade_by_light(img, LOAM, (-1, -1))
        ellipse(img, (2, 22, 22, 40), PINK[2])
        ellipse(img, (4, 25, 12, 32), PINK[3])
        put(img, 24, 24, DARK)
        put(img, 25, 24, DARK)
        for side, base in ((0, 30), (1, 66)):
            dx = round(math.sin(t + side * math.pi) * 3)
            for k in range(4):
                line(img, [(base + k * 4 + dx, 54), (base + k * 4 + dx - 3, 62)], BONE[3], 2)
        for (x, y) in [(40, 18), (60, 22), (74, 30), (52, 38)]:
            put(img, x, y, LOAM[1])
    return boss_sheet(d, 96, 66, 4, LOAM_OUT)


def lanternkeeper():
    def d(img, f, t):
        sway = round(math.sin(t) * 3)
        poly(img, [(20, 14), (44, 14), (52 + sway, 84), (12 + sway, 84)], with_alpha(WISP[1], 230))
        shade_by_light(img, WISP, (-1, -1))
        for x in range(12 + sway, 53 + sway, 8):
            poly(img, [(x, 84), (x + 4, 92), (x + 8, 84)], with_alpha(WISP[1], 230))
        ellipse(img, (18, 2, 46, 30), WISP[2])
        ellipse(img, (22, 8, 42, 28), VOID[0])
        put(img, 28, 17, WISP[4])
        put(img, 36, 17, WISP[4])
        line(img, [(16, 40), (10, 58)], WISP[2], 3)
        line(img, [(10, 58), (10, 64)], STONE[3])
        poly(img, [(4, 64), (16, 64), (14, 80), (6, 80)], with_alpha(GOLD[2], 255))
        flame = 2 if f % 2 else 0
        ellipse(img, (7, 67 - flame, 13, 77), WISP[4])
        put(img, 10, 71, WHITE)
    return boss_sheet(d, 64, 94, 4, WISP_OUT, hexc('6ae6c8'))


def verdant_colossus():
    def d(img, f, t):
        step = round(math.sin(t) * 5)
        rect(img, (36, 90, 52, 126 - max(0, step)), STONE[2])
        rect(img, (68, 90, 84, 126 - max(0, -step)), STONE[2])
        poly(img, [(24, 34), (96, 34), (104, 92), (16, 92)], STONE[3])
        shade_by_light(img, STONE, (-1, -1))
        ellipse(img, (40, 6, 80, 42), STONE[3])
        shade_by_light(img, STONE, (-1, -1))
        rect(img, (46, 20, 52, 24), LIFE[1])
        rect(img, (60, 20, 66, 24), LIFE[1])
        for side in (-1, 1):
            sx = 60 + side * 44
            line(img, [(60 + side * 34, 40), (sx, 74 + side * step)], ramp('3a2414', '5a3a20', '7a5230', '9a6a40', 'c08a58')[2], 8)
        for (x, y, r) in [(34, 40, 6), (80, 46, 7), (56, 60, 5), (44, 78, 6), (88, 80, 5), (60, 10, 6), (30, 88, 4)]:
            ellipse(img, (x - r, y - r // 2, x + r, y + r // 2), MOSS[3])
            put(img, x, y - 1, MOSS[4])
    return boss_sheet(d, 120, 128, 4, MOSS_OUT)


def ser_mirrin():
    def d(img, f, t):
        step = round(math.sin(t) * 3)
        rect(img, (18, 46, 23, 62 - max(0, step)), KNIGHT[2])
        rect(img, (27, 46, 32, 62 - max(0, -step)), KNIGHT[2])
        poly(img, [(14, 22), (36, 22), (34, 48), (16, 48)], KNIGHT[3])
        shade_by_light(img, KNIGHT, (-1, -1))
        ellipse(img, (16, 6, 34, 24), KNIGHT[4])
        rect(img, (18, 14, 32, 16), DARK)
        poly(img, [(25, 6), (30, 0), (36, 4)], ECHO[3])
        poly(img, [(8, 26), (15, 24), (15, 44), (10, 46), (8, 40)], KNIGHT[2])
        line(img, [(36, 30), (47, 6)], KNIGHT[4], 2)
        rect(img, (34, 28, 40, 30), GOLD[3])
    return boss_sheet(d, 50, 64, 4, KNIGHT_OUT, hexc('bca8ff'))


def clockwork_tick():
    out = []
    for f in range(4):
        img = gear(52, BRASS, BRASS_OUT, STEEL[2], 12).rotate(f * 7.5)
        ellipse(img, (19, 19, 32, 32), WHITE)
        ellipse(img, (23, 23, 28, 28), DARK)
        out.append(img)
    return sheet(out)


def clockwork_tock():
    def d(img, f, t):
        ellipse(img, (2, 2, 93, 93), BRASS[2])
        ellipse(img, (8, 8, 87, 87), ramp('d8d0b8', 'e8e0c8', 'f4eedc', 'fffaf0', 'ffffff')[2])
        for i in range(12):
            a = i / 12 * math.tau
            put(img, round(47.5 + math.cos(a) * 34), round(47.5 + math.sin(a) * 34), DARK)
            put(img, round(47.5 + math.cos(a) * 33), round(47.5 + math.sin(a) * 33), DARK)
        a1 = -math.pi / 2 + f * math.pi / 2
        a2 = -math.pi / 2 + f * math.pi / 24
        line(img, [(47.5, 47.5), (47.5 + math.cos(a1) * 28, 47.5 + math.sin(a1) * 28)], DARK, 2)
        line(img, [(47.5, 47.5), (47.5 + math.cos(a2) * 18, 47.5 + math.sin(a2) * 18)], DARK, 3)
        ellipse(img, (44, 44, 51, 51), BRASS[3])
    return boss_sheet(d, 96, 96, 4, BRASS_OUT)


def heartbloom():
    def d(img, f, t):
        pulse = math.sin(t) * 3

        def petals(p):
            for i in range(8):
                a = i / 8 * math.tau + 0.2
                r = 42 + pulse
                cx, cy = 64 + math.cos(a) * r * 0.75, 64 + math.sin(a) * r * 0.75
                ellipse(p, (cx - 20, cy - 20, cx + 20, cy + 20), PETAL[3])
        layer(img, PETAL, petals)
        layer(img, BLOOD, lambda p: ellipse(p, (40, 40, 88, 88), BLOOD[3]))
        for k in range(5):
            a = k / 5 * math.tau + t * 0.2
            line(img, [(64, 64), (64 + math.cos(a) * 20, 64 + math.sin(a) * 20)], BLOOD[1])
        ellipse(img, (56, 56, 72, 72), BLOOD[4])
    return boss_sheet(d, 128, 128, 4, PETAL_OUT, hexc('f494c0'))


def pollen_pod(i):
    img = canvas(36, 36)
    ellipse(img, (3, 3 + i, 32, 32), CHLORO[3])
    shade_by_light(img, CHLORO, (-1, -1))
    for k in range(5):
        a = k / 5 * math.tau
        put(img, round(17.5 + math.cos(a) * 8), round(18 + math.sin(a) * 8), SUN[4])
    outline(img, DARK)
    return img


def dune_sovereign():
    def d(img, f, t):
        bob = round(math.sin(t) * 2)
        poly(img, [(26, 40 + bob), (54, 40 + bob), (60, 108), (20, 108)], BONE[3])
        shade_by_light(img, BONE, (-1, -1))
        for y in range(50, 106, 7):
            line(img, [(22, y + bob), (58, y + 3 + bob)], BONE[1])
        poly(img, [(18, 16 + bob), (40, 4 + bob), (62, 16 + bob), (60, 44 + bob), (20, 44 + bob)], GILT[3])
        for x in range(22, 60, 6):
            line(img, [(x, 18 + bob), (x, 42 + bob)], TURQ[3])
        ellipse(img, (30, 16 + bob, 50, 36 + bob), GILT[2])
        put(img, 35, 24 + bob, TURQ[4])
        put(img, 45, 24 + bob, TURQ[4])
        line(img, [(16, 50 + bob), (6, 94 + bob)], GILT[3], 2)
        ellipse(img, (2, 44 + bob, 12, 54 + bob), SUN[3])
    return boss_sheet(d, 80, 112, 4, GILT_OUT, hexc('f0d050'))


def penumbra():
    def d(img, f, t):
        flap = math.sin(t) * 12
        for side, r in ((-1, SUN), (1, ECLIPSE)):
            tip = (70 + side * 68, 16 - flap)
            low = (70 + side * 56, 84 + flap * 0.4)
            poly(img, [(70, 40), tip, (70 + side * 66, 50), low], r[3])
            ellipse(img, (70 + side * 34 - 8, 34 - 8, 70 + side * 34 + 8, 34 + 8), r[4])
            ellipse(img, (70 + side * 34 - 3, 34 - 3, 70 + side * 34 + 3, 34 + 3), DARK)
        ellipse(img, (62, 22, 78, 82), DARK)
        ellipse(img, (63, 14, 77, 28), ECLIPSE[1])
        put(img, 66, 20, WHITE)
        put(img, 74, 20, WHITE)
        line(img, [(66, 14), (58, 2)], ECLIPSE[2])
        line(img, [(74, 14), (82, 2)], ECLIPSE[2])
    return boss_sheet(d, 140, 96, 4, ECLIPSE_OUT, hexc('d8b0ff'))


def cartographer():
    def d(img, f, t):
        poly(img, [(32, 26), (58, 26), (70, 102), (20, 102)], CHART[2])
        shade_by_light(img, CHART, (-1, -1))
        ellipse(img, (32, 4, 58, 30), CHART[3])
        ellipse(img, (36, 10, 54, 28), DARK)
        put(img, 41, 18, CHART[4])
        put(img, 49, 18, CHART[4])
        flutter = round(math.sin(t) * 3)
        poly(img, [(4, 44), (40, 40 + flutter), (40, 74 + flutter), (4, 78)], PARCH[3])
        for y in range(48, 74, 6):
            line(img, [(8, y), (36, y + flutter)], CHART[1])
        line(img, [(14, 46), (22, 70)], BLOOD[2])
        for a in range(0, 360, 6):
            put(img, round(45 + math.cos(math.radians(a)) * 30), round(16 + math.sin(math.radians(a)) * 9), GOLD[3])
    return boss_sheet(d, 90, 104, 4, CHART_OUT, hexc('c4e2ff'))


def unwritten(dark=False):
    body = VOID if dark else HOLY
    def d(img, f, t):
        spread = math.sin(t) * 6
        for side in (-1, 1):
            for k in range(3):
                ang = -0.6 + k * 0.55
                x2 = 55 + side * (52 + spread * 0.5) * math.cos(ang * 0.6)
                y2 = 60 - 50 * math.sin(-ang) + k * 6
                for w in range(-2, 3):
                    line(img, [(55 + side * 12, 44 + k * 10), (x2, y2 + w)], with_alpha(body[4], 200))
        poly(img, [(42, 34), (68, 34), (78, 136), (32, 136)], body[3])
        shade_by_light(img, body, (-1, -1))
        ellipse(img, (40, 10, 70, 40), body[4])
        ellipse(img, (44, 16, 66, 36), body[1] if not dark else body[0])
        rect(img, (47, 24, 52, 26), GOLD[3])
        rect(img, (58, 24, 63, 26), GOLD[3])
        line(img, [(55, 29), (55, 34)], GOLD[2])
        for a in range(0, 360, 6):
            put(img, round(55 + math.cos(math.radians(a)) * 20), round(6 + math.sin(math.radians(a)) * 5), GOLD[3])
        for y in range(56, 130, 12):
            line(img, [(40, y), (70, y)], body[2])
    return boss_sheet(d, 110, 140, 4, VOID_OUT if dark else HOLY_OUT, None if dark else hexc('fff4d0'))


def shade():
    big = unwritten(True)
    frames_ = []
    fh = big.height // 4
    for i in range(4):
        fr = big.crop((0, i * fh, big.width, (i + 1) * fh)).resize((60, 80), 0)
        frames_.append(fr)
    return sheet(frames_)


# ================================================================== enemy helpers
def humanoid(w, h, i, body, head, out, legs=None, weapon=None, extra=None, hood=False):
    img = canvas(w, h)
    step = [0, 2, -2][i % 3]
    cx = w // 2
    lr = legs or body
    rect(img, (cx - 5, h - 14, cx - 2, h - 1 - max(0, step)), lr[2])
    rect(img, (cx + 1, h - 14, cx + 4, h - 1 - max(0, -step)), lr[2])
    poly(img, [(cx - 7, 12), (cx + 7, 12), (cx + 6, h - 13), (cx - 6, h - 13)], body[3])
    shade_by_light(img, body, (-1, -1))
    if hood:
        ellipse(img, (cx - 7, 0, cx + 7, 14), head[2])
        ellipse(img, (cx - 5, 3, cx + 5, 13), DARK)
        put(img, cx - 3, 8, head[4])
        put(img, cx + 1, 8, head[4])
    else:
        ellipse(img, (cx - 6, 1, cx + 6, 13), head[3])
        put(img, cx - 3, 6, DARK)
    if weapon:
        weapon(img, cx, i)
    if extra:
        extra(img, cx, i)
    outline(img, out)
    return img


def quad(w, h, i, r, out, head_left=True, legs=4, extra=None):
    img = canvas(w, h)
    step = [0, 2, -2][i % 3]
    ellipse(img, (4, 4, w - 4, h - 7), r[3])
    shade_by_light(img, r, (-1, -1))
    for k in range(legs):
        x = 7 + k * (w - 14) // max(1, legs - 1)
        s = step if k % 2 == 0 else -step
        line(img, [(x, h - 8), (x + s, h - 1)], r[1], 2)
    if head_left:
        ellipse(img, (0, 4, 12, 15), r[3])
        put(img, 3, 8, DARK)
    if extra:
        extra(img, i)
    outline(img, out)
    return img


def winged(w, h, i, body, wing, out, extra=None):
    img = canvas(w, h)
    wy = 1 if i == 0 else h // 2
    cx, cy = w // 2, h // 2
    layer(img, wing, lambda p: (poly(p, [(cx, cy), (1, wy), (4, cy + 4)], wing[3]), poly(p, [(cx, cy), (w - 2, wy), (w - 5, cy + 4)], wing[3])))
    layer(img, body, lambda p: ellipse(p, (cx - 5, cy - 6, cx + 5, cy + 6), body[3]))
    put(img, cx - 3, cy - 2, DARK)
    if extra:
        extra(img, i)
    outline(img, out)
    return img


def spirit(w, h, i, r, out, extra=None, alpha=220):
    img = canvas(w, h)
    for y in range(h):
        for x in range(w):
            d = math.hypot((x - w / 2) / (w / 2), (y - h / 2.4) / (h / 2.4))
            if d < 0.9:
                put(img, x, y, with_alpha(r[3 if d < 0.5 else 2], alpha))
    for k in range(3):
        x = w // 4 + k * w // 4
        line(img, [(x, h // 2), (x + (1 if (i + k) % 2 else -1) * 2, h - 2)], with_alpha(r[2], alpha))
    if extra:
        extra(img, i)
    outline(img, out)
    return img


def en(fn, n):
    return sheet([fn(i) for i in range(n)])


# ================================================================== enemies
def enemies():
    E = {}
    E['SaplingSprite'] = en(lambda i: winged(24, 24, i, WOOD, LEAF, DARK, lambda im, k: put(im, 12, 4, LEAF[4])), 2)
    E['MossbackBeetle'] = en(lambda i: quad(36, 24, i, MOSS, MOSS_OUT, True, 3), 3)
    E['Burrowling'] = en(lambda i: burrowling_creature(28, 22, i), 2)
    E['CobbleCrawler'] = en(lambda i: quad(32, 32, i, STONE, DARK, False, 3,
                                             lambda im, k: [put(im, x, y, STONE[1]) for (x, y) in [(10, 10), (18, 14), (22, 8)]]), 3)
    E['GlowcapShambler'] = en(lambda i: humanoid(28, 42, i, STEM, GLOW, GLOW_OUT,
                                                 extra=lambda im, cx, k: (ellipse(im, (cx - 12, 0, cx + 12, 12), GLOW[3]), put(im, cx - 4, 4, GLOW[5]))), 3)
    E['SporeBat'] = en(lambda i: winged(28, 22, i, GLOW, GLOW, GLOW_OUT), 2)
    E['LampWisp'] = en(lambda i: glow(spirit(22, 22, i, WISP, WISP_OUT), hexc('6ae6c8'), 1, 0.4), 2)
    E['Candlewick'] = en(lambda i: humanoid(24, 44, i, ramp('8a8068', 'c8c0a8', 'e8e0c8', 'f4eedc', 'ffffff'), ramp('8a8068', 'c8c0a8', 'e8e0c8', 'f4eedc', 'ffffff'), DARK,
                                            extra=lambda im, cx, k: (line(im, [(cx, 6), (cx, 8)], DARK), ellipse(im, (cx - 2, 0 + k % 2, cx + 2, 6), FIRE[3]), put(im, cx, 4, FIRE[4]))), 3)
    E['MirageJackal'] = en(lambda i: quad(42, 28, i, SAND, SAND_OUT, True, 4, lambda im, k: poly(im, [(3, 4), (6, 0), (8, 5)], SAND[2])), 3)
    E['DuneSkipper'] = en(lambda i: quad(32, 24, i, SAND, SAND_OUT, True, 2), 2)
    E['DustDevil'] = en(lambda i: spirit(32, 46, i, SAND, SAND_OUT, lambda im, k: [line(im, [(4 + (y // 3 + k) % 6, y), (28 - (y // 3 + k) % 6, y)], SAND[4]) for y in range(4, 40, 6)], 200), 3)
    E['ScarabSwarmer'] = en(lambda i: winged(22, 18, i, TURQ, ramp('3a2a14', '6a4c26', 'a07a44', 'd4b070', 'f0dca8'), SAND_OUT), 2)
    E['BellWraith'] = en(lambda i: glow(wraithbell().resize((30, 36), 0) if i == 0 else wraithbell().rotate(8).resize((30, 36), 0), hexc('c8fff0'), 1, 0.3), 2)
    E['CinderSlug'] = en(lambda i: quad(42, 22, i, EMBER, EMBER_OUT, True, 0, lambda im, k: [put(im, x, 6, FIRE[3]) for x in range(10, 36, 6)]), 3)
    E['ThornbackToad'] = en(lambda i: quad(36, 28, i, MOSS, MOSS_OUT, True, 2, lambda im, k: [put(im, x, 3, BONE[3]) for x in range(12, 32, 4)]), 2)
    E['VineLurker'] = en(lambda i: lurker(i), 2)
    E['SirenEel'] = en(lambda i: eel(i), 2)
    E['PrismMoth'] = en(lambda i: rainbowize(moth(i, 36, 28, ramp('5a5a66', '9a9aa8', 'd0d0dc', 'f4f4fa', 'ffffff'), ramp('5a5a66', '9a9aa8', 'd0d0dc', 'f4f4fa', 'ffffff'), ORIGIN_OUT), 0.5), 2)
    E['EchoKnight'] = en(lambda i: humanoid(30, 48, i, KNIGHT, KNIGHT, KNIGHT_OUT, weapon=lambda im, cx, k: line(im, [(cx - 6, 24), (cx - 14, 8 + k)], KNIGHT[4], 2)), 3)
    E['EchoArcher'] = en(lambda i: humanoid(28, 46, i, ECHO, KNIGHT, ECHO_OUT, hood=True,
                                            weapon=lambda im, cx, k: [put(im, cx - 10 + abs(y - 26) // 4, y, WOOD[3]) for y in range(14, 38)]), 3)
    E['CoralCrab'] = en(lambda i: quad(44, 30, i, CORAL, hexc('2a0a10'), False, 4,
                                       lambda im, k: (ellipse(im, (0, 4, 10, 12), CORAL[4]), ellipse(im, (34, 4, 43, 12), CORAL[4]))), 3)
    E['FrostRevenant'] = en(lambda i: glow(humanoid(30, 50, i, ICE, ICE, ICE_OUT, hood=True), hexc('c4ecff'), 1, 0.25), 3)
    E['RimeElemental'] = en(lambda i: glow(crystal(32, 32, i, ICE, ICE_OUT), hexc('c4ecff'), 1, 0.3), 2)
    E['ClockworkDrone'] = en(lambda i: drone(i), 2)
    E['GearSpider'] = en(lambda i: quad(46, 28, i, BRASS, BRASS_OUT, False, 8, lambda im, k: ellipse(im, (18, 8, 28, 18), hexc('ff6060'))), 3)
    E['InkPhantom'] = en(lambda i: spirit(32, 42, i, INK, INK_OUT, lambda im, k: (put(im, 12, 14, WHITE), put(im, 19, 14, WHITE)), 210), 2)
    E['PaperGolem'] = en(lambda i: humanoid(34, 52, i, PAPER, PAPER, hexc('3a3630'),
                                            extra=lambda im, cx, k: [line(im, [(cx - 6, y), (cx + 6, y)], INK[3]) for y in range(16, 36, 5)]), 3)
    E['BloomMantis'] = en(lambda i: humanoid(36, 46, i, CHLORO, CHLORO, DARK,
                                             weapon=lambda im, cx, k: (line(im, [(cx - 6, 16), (cx - 16, 8)], CHLORO[4], 2), line(im, [(cx - 16, 8), (cx - 14, 18)], CHLORO[4], 2))), 3)
    E['PollenDrifter'] = en(lambda i: glow(spirit(32, 32, i, ramp('5a5010', '9a8a20', 'e8d040', 'fff080', 'fffcd0'), DARK, None, 200), hexc('f494c0'), 1, 0.3), 2)
    E['SunPriest'] = en(lambda i: humanoid(28, 50, i, GILT, BONE, GILT_OUT, hood=True,
                                           weapon=lambda im, cx, k: (line(im, [(cx - 9, 6), (cx - 9, 40)], GILT[3]), ellipse(im, (cx - 12, 0, cx - 6, 6), SUN[3]))), 3)
    E['MummySentinel'] = en(lambda i: humanoid(32, 52, i, BONE, BONE, SAND_OUT,
                                               weapon=lambda im, cx, k: poly(im, [(cx - 14, 14), (cx - 6, 14), (cx - 6, 36), (cx - 14, 36)], GILT[3])), 3)
    E['StarHound'] = en(lambda i: glow(quad(42, 28, i, NIGHT, STAR_OUT, True, 4, lambda im, k: [put(im, x, y, STAR[4]) for (x, y) in [(14, 10), (24, 8), (32, 14)]]), hexc('ffe9a0'), 1, 0.25), 2)
    E['MeteorWisp'] = en(lambda i: glow(spirit(28, 28, i, FIRE, EMBER_OUT), hexc('ff8030'), 1, 0.4), 2)
    E['EclipseMoth'] = en(lambda i: glow(moth(i, 42, 32), hexc('d8b0ff'), 1, 0.25), 2)
    E['VoidWatcher'] = en(lambda i: eye(i), 2)
    E['CartographSentry'] = en(lambda i: carto_sentry(i), 2)
    E['MirrorShade'] = en(lambda i: humanoid(26, 46, i, MIRROR, MIRROR, MIRROR_OUT), 3)
    E['ShatteredEcho'] = en(lambda i: glow(crystal(32, 32, i, MIRROR, MIRROR_OUT), hexc('d2dbff'), 1, 0.3), 2)
    E['UnwrittenAcolyte'] = en(lambda i: glow(humanoid(28, 52, i, HOLY, HOLY, HOLY_OUT, hood=True), hexc('fff4d0'), 1, 0.25), 3)
    E['FallenSeraph'] = en(lambda i: seraph(i), 3)
    return E


def lurker(i):
    img = canvas(32, 42)
    rect(img, (13, 18, 18, 41), MOSS[2])
    ellipse(img, (4, 2 + i, 28, 24 + i), CHLORO[3])
    shade_by_light(img, CHLORO, (-1, -1))
    poly(img, [(2, 12 + i), (12, 10 + i), (12, 16 + i)], BLOOD[3])
    for x in (6, 9):
        put(img, x, 13 + i, BONE[4])
    outline(img, DARK)
    return img


def eel(i):
    img = canvas(44, 20)
    for x in range(4, 42):
        y = 10 + math.sin(x * 0.3 + i * 1.5) * 3
        for k in range(-3, 4):
            put(img, x, round(y + k), SEA[3] if k < 1 else SEA[2])
    ellipse(img, (0, 5, 10, 15), SEA[3])
    put(img, 3, 8, WHITE)
    outline(img, SEA_OUT)
    return img


def crystal(w, h, i, r, out):
    img = canvas(w, h)
    for k in range(5):
        a = k / 5 * math.tau + i * 0.3
        cx, cy = w / 2 + math.cos(a) * 7, h / 2 + math.sin(a) * 7
        poly(img, [(cx, cy - 7), (cx + 4, cy), (cx, cy + 7), (cx - 4, cy)], r[3 + k % 2])
    shade_by_light(img, r, (-1, -1))
    outline(img, out)
    return img


def drone(i):
    img = canvas(32, 24)
    rect(img, (6, 8, 25, 20), MECH[2])
    shade_by_light(img, MECH, (-1, -1))
    ellipse(img, (11, 10, 20, 19), hexc('ff6060'))
    w = 12 if i == 0 else 6
    line(img, [(16 - w, 3), (16 + w, 3)], STEEL[4], 2)
    line(img, [(16, 3), (16, 8)], MECH[3])
    outline(img, BRASS_OUT)
    return img


def eye(i):
    img = canvas(40, 40)
    ellipse(img, (2, 6 + i, 37, 33 - i), WHITE)
    ellipse(img, (12, 12, 28, 28), CHART[3])
    ellipse(img, (17, 17, 23, 23), VOID[0])
    for k in range(6):
        a = k / 6 * math.tau
        line(img, [(20 + math.cos(a) * 18, 20 + math.sin(a) * 18), (20 + math.cos(a) * 22, 20 + math.sin(a) * 22)], VOID[3])
    outline(img, VOID_OUT)
    return glow(img, hexc('74a6dc'), 1, 0.3)


def carto_sentry(i):
    img = canvas(36, 42)
    poly(img, [(4, 41), (32, 41), (26, 14), (10, 14)], STONE[2])
    shade_by_light(img, STONE, (-1, -1))
    img.alpha_composite(compass_sentry().rotate(i * 45).resize((24, 28), 0), (6, 0))
    outline(img, CHART_OUT)
    return img


def seraph(i):
    img = humanoid(40, 46, i, HOLY, HOLY, HOLY_OUT)
    flap = 0 if i == 0 else 6
    poly(img, [(20, 16), (0, 2 + flap), (6, 28)], with_alpha(WHITE, 230))
    poly(img, [(20, 16), (39, 2 + flap), (34, 28)], with_alpha(WHITE, 230))
    line(img, [(12, 20), (2, 44)], GOLD[3], 2)
    outline(img, HOLY_OUT)
    return glow(img, hexc('fff4d0'), 1, 0.25)


def head_icon_of(sheet_img, n):
    first = sheet_img.crop((0, 0, sheet_img.width, sheet_img.height // n))
    first = first.crop(first.getbbox())
    s = 30 / max(first.width, first.height)
    return first.resize((max(1, int(first.width * s)), max(1, int(first.height * s))), 0)


def trophy_from(sheet_img, n):
    from generate import trophy
    face = head_icon_of(sheet_img, n)
    face = face.resize((min(34, face.width * 34 // max(face.width, face.height)), min(34, face.height * 34 // max(face.width, face.height))), 0)

    def draw(img):
        img.alpha_composite(face, (24 - face.width // 2, 24 - face.height // 2))
    return trophy(draw)
