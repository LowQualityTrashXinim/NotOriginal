"""
Weapon rework, batch 1: own projectile sprites for the wave 6 melee and ranged weapons.
Orientation: projectiles rotated by velocity + PiOver2 point up; UmbraMoon (rotated by velocity) faces right.
Run:  python3 tools/sprites/generate_rework1.py
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from generate import save  # noqa: E402
from gen6_items import *  # noqa: F401,F403,E402

FP = 'Content/Projectiles/Friendly/'


def radial(size, color_fn):
    """Fill a square canvas pixel by pixel from (distance 0..1, angle) -> colour or None."""
    img = canvas(size, size)
    c = (size - 1) / 2
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c) / (size / 2)
            a = math.atan2(y - c, x - c)
            col = color_fn(d, a)
            if col is not None:
                put(img, x, y, col)
    return img


def rock(size, r, out, seed=0):
    img = canvas(size, size)
    pts = []
    for i in range(7):
        a = i / 7 * math.tau + seed
        rr = size / 2 - 1 - ((i * 37 + seed * 11) % 3)
        pts.append((size / 2 - 0.5 + math.cos(a) * rr, size / 2 - 0.5 + math.sin(a) * rr))
    poly(img, pts, r[2])
    shade_by_light(img, r, (-1, -1))
    outline(img, out)
    return img


def up_bolt(w, h, body, tip, out, fletch=None, glow_c=None):
    """A projectile pointing up: tip at the top."""
    img = canvas(w, h)
    cx = w // 2
    line(img, [(cx, 4), (cx, h - 2)], body[2], max(1, w // 6))
    poly(img, [(cx, 0), (cx + w // 2 - 1, 6), (cx, 4), (cx - w // 2 + 1, 6)], tip)
    if fletch:
        poly(img, [(cx, h - 6), (cx - w // 2 + 1, h - 1), (cx, h - 3)], fletch)
        poly(img, [(cx, h - 6), (cx + w // 2 - 1, h - 1), (cx, h - 3)], fletch)
    outline(img, out)
    return glow(img, glow_c, 1, 0.35) if glow_c else img


def round_bullet(w, h, r, out, glow_c=None):
    img = canvas(w, h)
    ellipse(img, (1, 0, w - 2, h - 3), r[3])
    rect(img, (1, h // 2, w - 2, h - 1), r[2])
    shade_by_light(img, r, (-1, -1))
    outline(img, out)
    return glow(img, glow_c, 1, 0.4) if glow_c else img


def petal(w, h, r, out):
    img = canvas(w, h)
    ellipse(img, (1, 0, w - 2, h - 1), r[3])
    line(img, [(w // 2, 2), (w // 2, h - 3)], r[4])
    shade_by_light(img, r, (-1, -1))
    outline(img, out)
    return img


def main():
    # --- melee
    save(rock(10, STONE, DARK), FP + 'ClawPebble')
    boulder = rock(24, STONE, DARK, 1)
    for (x, y) in [(8, 8), (14, 12), (10, 16)]:
        put(boulder, x, y, STONE[1])
    save(boulder, FP + 'ClawBoulder')

    wisp_frames = []
    for i in range(3):
        f = canvas(16, 16)
        flick = [0, 1, -1][i]
        poly(f, [(8, 1 + flick), (13, 9), (8, 15), (3, 9)], WISP[3])
        ellipse(f, (5, 7, 11, 14), WISP[4])
        put(f, 8, 10, WHITE)
        outline(f, WISP_OUT)
        wisp_frames.append(glow(f, hexc('6ae6c8'), 1, 0.4))
    save(sheet(wisp_frames), FP + 'WickWisp')

    wave = h_wave()
    px = wave.load()
    for y in range(wave.height):
        for x in range(wave.width):
            r, g, b, a = px[x, y]
            if a:
                t = y / wave.height
                px[x, y] = (int(60 + 60 * t), int(140 + 80 * t), int(50 + 30 * t), a)
    for (x, y) in [(6, 24), (13, 14), (19, 22)]:
        line(wave, [(x, y), (x, y - 5)], BONE[3])
    save(wave, FP + 'MossWave')

    spike = canvas(14, 34)
    poly(spike, [(7, 0), (13, 33), (1, 33)], MOSS[3])
    shade_by_light(spike, MOSS, (-1, -1))
    for y in (10, 18, 26):
        put(spike, 4 + y // 12, y, BONE[4])
        put(spike, 10 - y // 12, y + 3, BONE[4])
    outline(spike, MOSS_OUT)
    save(spike, FP + 'MossSpike')

    slash = canvas(110, 14)
    for x in range(110):
        t = x / 109
        half = math.sin(t * math.pi) * 6
        for y in range(14):
            d = abs(y - 6.5)
            if d <= half:
                put(slash, x, y, with_alpha(WHITE if d < half * 0.4 else KNIGHT[4], int(255 * (1 - d / (half + 0.01)) ** 0.5)))
    save(slash, FP + 'RiposteSlash')

    shrap = canvas(12, 12)
    poly(shrap, [(1, 3), (6, 0), (11, 4), (9, 11), (3, 9)], BRASS[3])
    shade_by_light(shrap, BRASS, (-1, -1))
    put(shrap, 6, 5, STEEL[1])
    outline(shrap, BRASS_OUT)
    save(shrap, FP + 'CogShrapnel')

    save(petal(10, 14, PETAL, PETAL_OUT), FP + 'StormPetal')

    def vortex(d, a):
        if d > 1:
            return None
        arm = (math.sin(a * 5 + d * 9) + 1) / 2
        if arm > 0.55 and 0.15 < d < 0.98:
            return with_alpha(PETAL[3] if d > 0.5 else PETAL[4], int(255 * (1 - d) ** 0.4))
        return None
    save(radial(160, vortex), FP + 'PetalVortex')

    k = khopesh_kings().resize((30, 30), 0)
    px = k.load()
    for y in range(k.height):
        for x in range(k.width):
            r, g, b, a = px[x, y]
            if a:
                px[x, y] = (min(255, r + 30), min(255, g + 20), b, int(a * 0.85))
    save(k, FP + 'RoyalKhopesh')

    def sun(d, a):
        if d > 1:
            return None
        if d < 0.55:
            return SUN[4] if d < 0.3 else SUN[3]
        if math.cos(a * 8) > 0.2 and d < 0.98:
            return SUN[2]
        return None
    save(radial(30, sun), FP + 'UmbraSun')

    moon = canvas(26, 26)
    ellipse(moon, (1, 1, 24, 24), ECLIPSE[3])
    ellipse(moon, (-6, 0, 16, 25), (0, 0, 0, 0))
    px = moon.load()
    for y in range(26):  # carve the inner disc out properly (ellipse with transparent fill does not erase)
        for x in range(26):
            if math.hypot(x - 5, y - 12.5) < 11.5:
                px[x, y] = (0, 0, 0, 0)
    shade_by_light(moon, ECLIPSE, (-1, -1))
    outline(moon, ECLIPSE_OUT)
    save(glow(moon, hexc('d8b0ff'), 1, 0.3), FP + 'UmbraMoon')

    def eclipse(d, a):
        if 0.78 < d < 1:
            return with_alpha(SUN[4], int(255 * (1 - abs(d - 0.89) / 0.11)))
        if 0.6 < d <= 0.78 and math.cos(a * 12) > 0.6:
            return with_alpha(SUN[3], 160)
        if d <= 0.6:
            return with_alpha(ECLIPSE[0], 230)
        return None
    save(radial(220, eclipse), FP + 'EclipseBurst')

    def star(d, a):
        r = 0.45 + 0.55 * abs(math.cos(a * 2)) ** 6
        if d < r:
            return WHITE if d < 0.25 else CHART[4]
        return None
    save(radial(30, star), FP + 'StarNode')

    save(up_bolt(8, 16, CHART, CHART[4], CHART_OUT, glow_c=hexc('c4e2ff')), FP + 'MeridianShard')

    spear = canvas(14, 48)
    line(spear, [(7, 10), (7, 47)], GOLD[3], 2)
    poly(spear, [(7, 0), (12, 12), (7, 10), (2, 12)], WHITE)
    rect(spear, (3, 12, 11, 13), GOLD[3])
    outline(spear, HOLY_OUT)
    save(glow(spear, hexc('fff4d0'), 1, 0.4), FP + 'HolySpear')

    spore = canvas(12, 12)
    ellipse(spore, (1, 1, 10, 10), GLOW[3])
    shade_by_light(spore, GLOW, (-1, -1))
    put(spore, 4, 4, GLOW[5])
    outline(spore, GLOW_OUT)
    save(glow(spore, hexc('5a9cff'), 1, 0.4), FP + 'StickySpore')

    def echo_arc(d, a):
        if 0.7 < d < 1 and -2.4 < a < 0.6:
            fade = 1 - abs(a + 0.9) / 1.5
            return with_alpha(ECHO[4] if d > 0.82 else WHITE, int(255 * max(0, fade)))
        return None
    save(radial(60, echo_arc), FP + 'EchoSlash')

    # --- ranged
    save(rock(10, STONE, DARK, 2), FP + 'SlingPebble')
    save(up_bolt(10, 30, WOOD, WISP[4], WISP_OUT, fletch=WISP[3], glow_c=hexc('6ae6c8')), FP + 'WispArrow')

    def mote(d, a):
        return with_alpha(WISP[4] if d < 0.5 else WISP[3], int(255 * (1 - d))) if d < 1 else None
    save(radial(10, mote), FP + 'WispMote')

    seed = canvas(8, 12)
    ellipse(seed, (1, 1, 6, 11), MOSS[3])
    put(seed, 3, 0, MOSS[4])
    shade_by_light(seed, MOSS, (-1, -1))
    outline(seed, MOSS_OUT)
    save(seed, FP + 'BushSeed')

    save(up_bolt(10, 36, STEEL, WHITE, KNIGHT_OUT, fletch=KNIGHT[4], glow_c=hexc('e0e6ff')), FP + 'DuelArrow')
    save(round_bullet(6, 12, BRASS, BRASS_OUT, hexc('fae29a')), FP + 'EscapementRound')

    shell = canvas(16, 16)
    ellipse(shell, (1, 1, 14, 14), CHLORO[3])
    shade_by_light(shell, CHLORO, (-1, -1))
    for i in range(5):
        a = i / 5 * math.tau
        put(shell, round(7.5 + math.cos(a) * 4), round(7.5 + math.sin(a) * 4), PETAL[4])
    outline(shell, DARK)
    save(shell, FP + 'PollenShell')

    def flower(d, a):
        if d < 0.3:
            return SUN[4] if d < 0.15 else SUN[3]
        if d < 1 and math.cos(a * 6) > 1.6 * d - 1.1:
            return PETAL[3] if d > 0.6 else PETAL[4]
        return None
    fl = radial(28, flower)
    outline(fl, PETAL_OUT)
    save(fl, FP + 'PollenFlower')

    save(up_bolt(12, 40, GILT, SUN[4], GILT_OUT, fletch=SUN[3], glow_c=hexc('ffd860')), FP + 'SunbargeArrow')

    cor = canvas(8, 16)
    poly(cor, [(4, 0), (7, 6), (6, 15), (2, 15), (1, 6)], ECLIPSE[3])
    line(cor, [(4, 2), (4, 13)], SUN[4])
    outline(cor, ECLIPSE_OUT)
    save(glow(cor, hexc('ffb060'), 1, 0.4), FP + 'CoronaBullet')

    sx = canvas(8, 14)
    poly(sx, [(4, 0), (7, 5), (4, 13), (1, 5)], CHART[4])
    put(sx, 4, 5, WHITE)
    outline(sx, CHART_OUT)
    save(glow(sx, hexc('c4e2ff'), 1, 0.4), FP + 'SextantBullet')

    rs = canvas(10, 20)
    poly(rs, [(5, 0), (9, 7), (5, 19), (1, 7)], HOLY[4])
    line(rs, [(5, 2), (5, 15)], WHITE)
    outline(rs, HOLY_OUT)
    save(glow(rs, hexc('fff4d0'), 1, 0.4), FP + 'RiteShard')

    bell = canvas(28, 30)
    poly(bell, [(9, 4), (19, 4), (25, 24), (3, 24)], HOLY[3])
    shade_by_light(bell, HOLY, (-1, -1))
    rect(bell, (12, 0, 16, 4), GOLD[3])
    ellipse(bell, (11, 23, 17, 29), GOLD[3])
    for x in range(5, 24, 4):
        put(bell, x, 20, GOLD[3])
    outline(bell, HOLY_OUT)
    save(glow(bell, hexc('fff4d0'), 2, 0.45), FP + 'RiteBell')

    fang = canvas(8, 18)
    poly(fang, [(4, 0), (7, 13), (4, 17), (1, 13)], BONE[4])
    line(fang, [(5, 3), (5, 13)], BONE[2])
    rect(fang, (2, 14, 6, 17), BLOOD[2])
    outline(fang, SAND_OUT)
    save(fang, FP + 'JackalFang')

    save(up_bolt(10, 30, ECHO, ECHO[4], ECHO_OUT, fletch=ECHO[3], glow_c=hexc('bca8ff')), FP + 'HollowEcho')
    print('rework batch 1 sprites written')


if __name__ == '__main__':
    main()
