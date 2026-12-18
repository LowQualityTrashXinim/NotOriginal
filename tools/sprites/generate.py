"""
Generates every texture the mod needs. Run from the mod root:

    python3 tools/sprites/generate.py

Requires Pillow. Output paths mirror the C# namespaces (tModLoader autoloads textures by class path).
Armor body/leg sheets recolour tModLoader ExampleMod's layout templates (MIT, see templates/LICENSE-tModLoader.txt);
everything else is drawn from scratch here.
"""
import math
import json
import os
import random
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: E402,F401,F403

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
TEMPLATES = os.path.join(os.path.dirname(__file__), 'templates')


# The source tree was re-laid-out (v0.6.6); generators still name the old paths, so redirect them.
with open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'texture_moves.json')) as _f:
    TEXTURE_MOVES = json.load(_f)


def save(img, rel):
    rel = TEXTURE_MOVES.get(rel, rel)
    path = os.path.join(ROOT, rel + '.png')
    os.makedirs(os.path.dirname(path), exist_ok=True)
    img.save(path)


# ------------------------------------------------------------------ palettes
WOOD = ramp('2a170c', '4a2c17', '6e4524', '93643a', 'b98a55', 'd9b07a')
LEAF = ramp('1e3a1c', '2f5d2a', '4a8a36', '76bf4c', 'b0ec7a')
LIFE = ramp('3f8f2a', '8ef25a', 'd8ffb0')
ECHO = ramp('1d1433', '35265e', '574096', '8a6fd6', 'bca8ff', 'efe8ff')
MIRROR = ramp('1f2538', '3d4766', '67759e', '9eabd0', 'd2dbf3', 'ffffff')
PINK = ramp('5a1f45', 'a0407e', 'e07ab8', 'ffc2e6')
GOLD = ramp('4a3210', '8a6420', 'c99a35', 'f0d070')
STEEL = ramp('1e2430', '3a4456', '5f6d85', '8e9bb3', 'c8d0de')
DARK = hexc('140d0a')
ECHO_OUT = hexc('120b22')
MIRROR_OUT = hexc('141828')


def ramp_pick(r, t):
    t = max(0.0, min(1.0, t))
    return r[int(round(t * (len(r) - 1)))]


# ------------------------------------------------------------------ swords
def sword(size, origin, handle_end, guard_u, guard_hw, tip_u, blade_hw, blade_ramp, handle_ramp, guard_ramp,
          out_color, edge_ramp=None, fuller=None, extra=None):
    img = canvas(size, size)

    def blade_hw_fn(u):
        if u < guard_u:
            return 2 if u >= 1.5 else (3 if u >= 0 else -1)
        if u <= guard_u + 1.5:
            return guard_hw
        # taper over the last third
        rem = tip_u - u
        taper_len = (tip_u - guard_u) * 0.35
        if rem < taper_len:
            return blade_hw * rem / taper_len
        return blade_hw

    def color(u, v):
        if u < 1.5:  # pommel
            return ramp_pick(guard_ramp, 0.6 - v * 0.15)
        if u < guard_u:  # grip with wrap bands
            band = int(u) % 3 == 0
            return ramp_pick(handle_ramp, (0.35 if band else 0.6) - v * 0.12)
        if u <= guard_u + 1.5:  # guard
            return ramp_pick(guard_ramp, 0.55 - v * 0.09 + (0.2 if abs(v) < 1 else 0))
        hw = max(1e-3, blade_hw_fn(u))
        t = 0.5 - v / (2 * hw) * 0.9  # upper-left side lighter
        if edge_ramp is not None and abs(v) >= hw - 0.6 and hw >= 1.5:
            return ramp_pick(edge_ramp, t)
        if fuller and abs(v) < 0.6 and guard_u + 3 < u < tip_u - (tip_u - guard_u) * 0.35:
            return fuller(u)
        return ramp_pick(blade_ramp, t)

    diag_blade(img, origin, tip_u, blade_hw_fn, color)
    if extra:
        extra(img)
    outline(img, out_color)
    return img


def thornlash():
    def extra(img):
        ox, oy = 3, 36
        # thorns sticking out of both edges
        for u in (14, 19, 24, 28):
            for side in (-1, 1):
                x = ox + u + (3 if side > 0 else -3)
                y = oy - u + (0 if side > 0 else 0)
                put(img, x + side, y + side, LEAF[2])
        # leafy guard sprigs
        put(img, ox + 6, oy - 11, LEAF[3])
        put(img, ox + 5, oy - 12, LEAF[2])
        put(img, ox + 11, oy - 6, LEAF[3])
        put(img, ox + 12, oy - 5, LEAF[2])
    return sword(40, (3, 36), 7, 8, 7, 34, 4.5, WOOD[1:], WOOD[:4], LEAF, DARK,
                 edge_ramp=LEAF[1:], extra=extra)


def echo_cleaver():
    def fuller(u):
        return ECHO[5] if int(u) % 4 < 2 else ECHO[4]

    def extra(img):
        # resonance notches on the blade
        ox, oy = 4, 52
        for u in (22, 30, 38):
            put(img, ox + u - 3, oy - u - 3, (0, 0, 0, 0))
    img = sword(56, (4, 52), 9, 10, 11, 50, 7.5, ECHO[1:], STEEL[:4], GOLD, ECHO_OUT, edge_ramp=ECHO[3:], fuller=fuller,
                extra=extra)
    return img


def mirrorbreaker():
    def fuller(u):
        return PINK[2] if int(u) % 6 < 3 else MIRROR[5]

    def extra(img):
        # cracks across the blade
        ox, oy = 5, 66
        for u0 in (26, 40, 52):
            for k in range(-3, 4):
                if abs(k) == 3:
                    continue
                put(img, ox + u0 + k, oy - u0 + k + (1 if k > 0 else 0), MIRROR[1])
    img = sword(72, (5, 66), 11, 12, 13, 64, 8, MIRROR[1:], STEEL[:4], PINK, MIRROR_OUT, edge_ramp=MIRROR[3:],
                fuller=fuller, extra=extra)
    return glow(img, hexc('c8d4ff'), 1, 0.35)


# ------------------------------------------------------------------ bows / guns / staffs / books
def barkbow():
    img = canvas(20, 40)
    # limb: an arc of wood on the left, string on the right (vanilla bows face right)
    for y in range(2, 38):
        t = (y - 20) / 18.0
        x = int(round(12 - 9 * math.cos(t * math.pi / 2) ** 0.8))
        for k in range(3):
            put(img, x + k - 1, y, WOOD[min(5, 2 + k)] if k < 2 else WOOD[1])
    # bark ridges and leaves on the tips
    for y in (8, 14, 26, 32):
        x = int(round(12 - 9 * math.cos(((y - 20) / 18.0) * math.pi / 2) ** 0.8))
        put(img, x - 1, y, WOOD[0])
    for (x, y, c) in [(13, 2, LEAF[3]), (14, 1, LEAF[2]), (13, 37, LEAF[3]), (14, 38, LEAF[2]), (12, 3, LEAF[2]),
                      (12, 36, LEAF[2])]:
        put(img, x, y, c)
    # grip
    rect(img, (3, 18, 5, 22), LEAF[1])
    # string
    for y in range(3, 37):
        put(img, 15, y, hexc('e8e0c8'))
    outline(img, DARK)
    # Drawn with the string on the right; vanilla bows have the limb on the right, so mirror it.
    from PIL import ImageOps
    return ImageOps.mirror(img)


def gun(width, height, body_ramp, accent_ramp, out_color, barrel_len, double=False, glow_color=None, mirror=False):
    img = canvas(width, height)
    cy = height // 2 - 2
    # stock
    poly(img, [(1, cy + 2), (10, cy), (12, cy + 6), (4, cy + 9), (1, cy + 8)], body_ramp[1])
    # body
    rect(img, (8, cy - 3, width - barrel_len, cy + 3), body_ramp[2])
    # grip
    poly(img, [(14, cy + 3), (20, cy + 3), (18, cy + 10), (13, cy + 10)], body_ramp[1])
    # barrel(s)
    rect(img, (width - barrel_len - 1, cy - 2, width - 2, cy), body_ramp[3])
    if double:
        rect(img, (width - barrel_len - 1, cy + 1, width - 4, cy + 3), body_ramp[3])
    shade_by_light(img, body_ramp, (-1, -1))
    # accent crystal / mirror panel
    if mirror:
        poly(img, [(18, cy - 5), (26, cy - 5), (30, cy - 1), (22, cy + 2)], accent_ramp[2])
        poly(img, [(19, cy - 4), (24, cy - 4), (21, cy - 1)], accent_ramp[3])
        poly(img, [(width - 14, cy - 5), (width - 8, cy - 5), (width - 10, cy - 2)], accent_ramp[2])
    else:
        ellipse(img, (18, cy - 2, 22, cy + 2), accent_ramp[3])
        put(img, 19, cy - 1, accent_ramp[-1])
    # muzzle ring
    rect(img, (width - 4, cy - 3, width - 3, cy + (3 if double else 0)), accent_ramp[2])
    outline(img, out_color)
    if glow_color:
        img = glow(img, glow_color, 1, 0.3)
    return img


def twin_refrain():
    return gun(50, 24, STEEL, ECHO, ECHO_OUT, 20, double=True, glow_color=hexc('a68cff'))


def doppelganger():
    img = gun(60, 26, MIRROR, PINK, MIRROR_OUT, 24, double=False, glow_color=hexc('d2dbff'), mirror=True)
    # a faint mirrored ghost of the barrel underneath
    return img


def staff(size, shaft_ramp, head_fn, out_color, head_glow=None):
    img = canvas(size, size)
    ox, oy = 2, size - 3
    shaft_len = size - 12

    def hw(u):
        return 1 if u <= shaft_len else -1

    def col(u, v):
        if int(u) % 7 == 0 and u > 3:
            return shaft_ramp[3]
        return ramp_pick(shaft_ramp, 0.55 - v * 0.3)
    diag_blade(img, (ox, oy), shaft_len, hw, col)
    head_fn(img, ox + shaft_len, oy - shaft_len)
    outline(img, out_color)
    if head_glow:
        img = glow(img, head_glow, 1, 0.3)
    return img


def sproutling_staff():
    def head(img, x, y):
        # a sapling bursting from the top of the staff
        ellipse(img, (x - 3, y - 3, x + 3, y + 3), WOOD[3])
        for (dx, dy, c) in [(1, -5, LEAF[3]), (2, -6, LEAF[4]), (0, -6, LEAF[2]), (4, -3, LEAF[3]), (5, -4, LEAF[4]),
                            (5, -2, LEAF[2]), (-2, -4, LEAF[3]), (-3, -5, LEAF[2]), (3, -5, LEAF[3]), (6, -3, LEAF[3]),
                            (1, -7, LEAF[3]), (-1, -5, LEAF[4])]:
            put(img, x + dx, y + dy, c)
        put(img, x, y, LIFE[1])
        put(img, x + 1, y - 1, LIFE[2])
    return staff(36, WOOD, head, DARK, head_glow=hexc('8ef25a'))


def paradox_lens():
    def head(img, x, y):
        # a ring frame holding a lens
        ellipse(img, (x - 7, y - 7, x + 5, y + 5), GOLD[2])
        ellipse(img, (x - 5, y - 5, x + 3, y + 3), MIRROR[4])
        ellipse(img, (x - 4, y - 4, x + 1, y + 1), MIRROR[5])
        put(img, x - 2, y - 2, PINK[3])
        put(img, x + 2, y + 2, MIRROR[2])
        put(img, x - 1, y + 1, MIRROR[3])
    return staff(44, STEEL, head, MIRROR_OUT, head_glow=hexc('c8d4ff'))


def reflection_scepter():
    def head(img, x, y):
        poly(img, [(x - 1, y - 9), (x + 5, y - 2), (x - 1, y + 4), (x - 6, y - 2)], MIRROR[3])
        poly(img, [(x - 1, y - 8), (x + 2, y - 3), (x - 1, y - 1), (x - 4, y - 3)], MIRROR[5])
        poly(img, [(x - 1, y - 1), (x + 4, y - 2), (x - 1, y + 3)], MIRROR[2])
        put(img, x - 1, y - 3, PINK[3])
        # two floating side shards
        poly(img, [(x + 6, y - 9), (x + 8, y - 7), (x + 6, y - 5)], MIRROR[4])
        poly(img, [(x - 8, y + 1), (x - 6, y + 3), (x - 8, y + 5)], MIRROR[4])
    return staff(40, STEEL, head, MIRROR_OUT, head_glow=hexc('ffb0dc'))


def resonance_tome():
    img = canvas(28, 30)
    # cover
    rect(img, (3, 3, 24, 27), ECHO[2])
    rect(img, (3, 3, 5, 27), ECHO[1])  # spine
    rect(img, (24, 5, 25, 27), hexc('e8e0d0'))  # pages
    rect(img, (6, 25, 24, 26), hexc('e8e0d0'))
    shade_by_light(img, ECHO[:5], (-1, -1))
    # corner caps
    for (x, y) in [(22, 3), (22, 24), (6, 3)]:
        rect(img, (x, y, x + 2, y + 2), GOLD[2])
    # emblem: concentric sound rings
    ellipse(img, (9, 9, 21, 21), ECHO[4])
    ellipse(img, (11, 11, 19, 19), ECHO[2])
    ellipse(img, (13, 13, 17, 17), ECHO[5])
    put(img, 15, 15, ECHO[3])
    outline(img, ECHO_OUT)
    return img


# ------------------------------------------------------------------ materials & consumables
def heartwood():
    img = canvas(22, 22)
    ellipse(img, (2, 4, 19, 19), WOOD[3])
    shade_by_light(img, WOOD, (-1, -1))
    # growth rings
    ellipse(img, (5, 7, 16, 16), WOOD[2])
    ellipse(img, (7, 9, 14, 14), WOOD[4])
    ellipse(img, (9, 10, 12, 13), LIFE[1])
    put(img, 10, 11, LIFE[2])
    # sprout
    for (x, y, c) in [(14, 3, LEAF[3]), (15, 2, LEAF[4]), (16, 2, LEAF[3]), (13, 4, LEAF[2]), (12, 3, LEAF[3])]:
        put(img, x, y, c)
    outline(img, DARK)
    return img


def echo_crystal():
    img = canvas(18, 24)
    poly(img, [(9, 1), (15, 8), (13, 21), (5, 21), (3, 8)], ECHO[3])
    shade_by_light(img, ECHO, (-1, -1))
    line(img, [(9, 2), (9, 20)], ECHO[4])
    poly(img, [(4, 9), (8, 3), (8, 10)], ECHO[5])
    outline(img, ECHO_OUT)
    return glow(img, hexc('b59bff'), 1, 0.4)


def mirror_essence():
    img = canvas(20, 20)
    poly(img, [(10, 1), (18, 10), (10, 18), (2, 10)], MIRROR[3])
    shade_by_light(img, MIRROR, (-1, -1))
    poly(img, [(10, 4), (14, 10), (10, 15), (6, 10)], PINK[2])
    poly(img, [(10, 5), (12, 9), (10, 11), (8, 9)], PINK[3])
    put(img, 9, 7, (255, 255, 255, 255))
    outline(img, MIRROR_OUT)
    return glow(img, hexc('d8e0ff'), 1, 0.4)


def ancient_acorn():
    img = canvas(20, 24)
    ellipse(img, (3, 8, 16, 22), WOOD[4])
    shade_by_light(img, WOOD, (-1, -1))
    # cap
    ellipse(img, (2, 5, 17, 12), WOOD[2])
    for x in range(3, 17, 2):
        put(img, x, 8, WOOD[1])
        put(img, x + 1, 10, WOOD[1])
    rect(img, (9, 1, 10, 5), WOOD[1])
    # glowing rune
    for (x, y) in [(9, 14), (10, 15), (9, 16), (10, 17), (8, 15), (11, 15)]:
        put(img, x, y, LIFE[1])
    put(img, 9, 15, LIFE[2])
    # leaf
    for (x, y, c) in [(11, 2, LEAF[3]), (12, 1, LEAF[4]), (13, 2, LEAF[3]), (12, 3, LEAF[2])]:
        put(img, x, y, c)
    outline(img, DARK)
    return img


def mirror_sigil():
    img = canvas(24, 24)
    ellipse(img, (1, 1, 22, 22), GOLD[2])
    ellipse(img, (3, 3, 20, 20), MIRROR[3])
    shade_by_light(img, MIRROR, (-1, -1))
    # reflected symbol: two mirrored half-moons
    ellipse(img, (6, 7, 11, 16), PINK[2])
    ellipse(img, (8, 7, 12, 16), MIRROR[3])
    ellipse(img, (12, 7, 17, 16), PINK[2])
    ellipse(img, (11, 7, 15, 16), MIRROR[3])
    line(img, [(11, 5), (11, 18)], MIRROR[5])
    outline(img, MIRROR_OUT)
    return img


def bag(main_ramp, tie, gem, out):
    img = canvas(32, 32)
    ellipse(img, (4, 9, 27, 30), main_ramp[2])
    poly(img, [(10, 10), (22, 10), (19, 4), (13, 4)], main_ramp[2])
    shade_by_light(img, main_ramp, (-1, -1))
    rect(img, (11, 8, 20, 10), tie)
    ellipse(img, (13, 16, 19, 22), gem)
    put(img, 15, 17, (255, 255, 255, 255))
    outline(img, out)
    return img


# ------------------------------------------------------------------ projectiles
def simple_seed(w, h, r, out):
    img = canvas(w, h)
    ellipse(img, (1, 1, w - 2, h - 2), r[2])
    shade_by_light(img, r, (-1, -1))
    outline(img, out)
    return img


def thorn_proj(length, r, out):
    """Vertical, pointing up (projectiles are rotated by velocity + 90 degrees)."""
    img = canvas(8, length)
    poly(img, [(3, 0), (5, length // 2), (4, length - 1), (2, length - 1), (1, length // 2)], r[2])
    shade_by_light(img, r, (-1, 0))
    outline(img, out)
    return img


def shard_proj(w, h, r, out, accent=None, glow_c=None):
    img = canvas(w, h)
    poly(img, [(w // 2, 0), (w - 2, h // 3), (w // 2, h - 1), (1, h // 3)], r[3])
    shade_by_light(img, r, (-1, -1))
    if accent:
        line(img, [(w // 2, 2), (w // 2, h - 3)], accent)
    outline(img, out)
    if glow_c:
        img = glow(img, glow_c, 1, 0.35)
    return img


def orb(size, r, out=None, glow_c=None):
    img = canvas(size, size)
    ellipse(img, (1, 1, size - 2, size - 2), r[2])
    shade_by_light(img, r, (-1, -1))
    c = size // 2
    put(img, c - 2, c - 2, r[-1])
    put(img, c - 1, c - 2, r[-1])
    if out:
        outline(img, out)
    if glow_c:
        img = glow(img, glow_c, 2, 0.4)
    return img


def ring(size, color):
    img = canvas(size, size)
    c = (size - 1) / 2
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c)
            if c - 4 <= d <= c - 1:
                a = 255 - int(abs(d - (c - 2.5)) * 120)
                put(img, x, y, with_alpha(color, max(0, a)))
    # four small sparks
    for ang in range(0, 360, 90):
        x = c + math.cos(math.radians(ang)) * (c - 8)
        y = c + math.sin(math.radians(ang)) * (c - 8)
        put(img, round(x), round(y), (255, 255, 255, 255))
    return img


def splinter_arrow():
    img = canvas(10, 30)
    rect(img, (4, 6, 5, 27), WOOD[3])
    poly(img, [(4, 0), (7, 6), (2, 6)], WOOD[1])  # splintered wooden head
    put(img, 4, 1, WOOD[4])
    for (x, y) in [(2, 24), (7, 24), (2, 26), (7, 26), (3, 25), (6, 25)]:
        put(img, x, y, LEAF[3])
    outline(img, DARK)
    return img


def sproutling_minion():
    frames = []
    for f in range(4):
        img = canvas(26, 30)
        bob = [0, 1, 1, 0][f]
        # pot-less sapling body: a little bulb of wood with a face
        ellipse(img, (6, 12 + bob, 19, 26 + bob), WOOD[3])
        shade_by_light(img, WOOD, (-1, -1))
        # eyes
        put(img, 10, 18 + bob, LIFE[2])
        put(img, 15, 18 + bob, LIFE[2])
        # leaves on top that flutter
        sway = [-1, 0, 1, 0][f]
        for (x, y, c) in [(12, 11, LEAF[2]), (12, 10, LEAF[2]), (12, 9, LEAF[3]), (13, 8, LEAF[3])]:
            put(img, x, y + bob, c)
        poly(img, [(12, 9 + bob), (6 + sway, 4 + bob), (9 + sway, 10 + bob)], LEAF[3])
        poly(img, [(13, 9 + bob), (20 + sway, 3 + bob), (17 + sway, 10 + bob)], LEAF[4])
        # roots / feet
        put(img, 9, 27 + bob, WOOD[1])
        put(img, 16, 27 + bob, WOOD[1])
        outline(img, DARK)
        frames.append(img)
    return sheet(frames)


def mirror_shard_minion():
    img = canvas(24, 24)
    poly(img, [(12, 0), (20, 10), (12, 23), (4, 10)], MIRROR[3])
    shade_by_light(img, MIRROR, (-1, -1))
    poly(img, [(12, 4), (16, 10), (12, 17), (8, 10)], MIRROR[5])
    ellipse(img, (10, 8, 14, 12), PINK[2])
    put(img, 11, 9, (255, 255, 255, 255))
    outline(img, MIRROR_OUT)
    return img


def blade_proj():
    """Mirrorbreaker's thrown blade: a crescent slash whose outer edge faces up-right (rotation adds pi/4)."""
    img = canvas(40, 40)
    cx, cy = 6, 34
    for y in range(40):
        for x in range(40):
            d = math.hypot(x - cx, y - cy)
            ang = math.atan2(cy - y, x - cx)  # 0 = right, pi/2 = up
            if not (0 <= ang <= math.pi / 2):
                continue
            frac = ang / (math.pi / 2)
            thick = 1 + 6 * math.sin(frac * math.pi)
            outer = 28
            if outer - thick <= d <= outer:
                t = (d - (outer - thick)) / max(1, thick)
                put(img, x, y, ramp_pick(MIRROR[2:], t))
    outline(img, MIRROR_OUT)
    return glow(img, hexc('d2dbff'), 2, 0.4)


def leaf_proj():
    frames = []
    for variant in range(2):
        img = canvas(14, 14)
        if variant == 0:
            poly(img, [(7, 0), (12, 6), (7, 13), (2, 6)], LEAF[3])
        else:
            poly(img, [(7, 0), (12, 6), (7, 13), (2, 6)], ramp('8a5a20', 'c98a2a', 'e8b84a')[1])
        line(img, [(7, 1), (7, 12)], LEAF[1] if variant == 0 else WOOD[2])
        outline(img, DARK)
        frames.append(img)
    return sheet(frames)


def root_spike():
    img = canvas(24, 112)
    for y in range(112):
        hw = min(10, 1 + y * 0.12)
        for x in range(24):
            v = x - 11.5
            if abs(v) <= hw:
                t = 0.5 - v / (2 * hw)
                c = ramp_pick(WOOD[1:], t)
                if (y + int(v * 3)) % 9 == 0:
                    c = WOOD[0]
                put(img, x, y, c)
    # little thorns along the root
    for y in (30, 52, 74, 94):
        hw = min(10, 1 + y * 0.12)
        put(img, int(11.5 - hw - 1), y, WOOD[2])
        put(img, int(11.5 + hw + 1), y + 6, WOOD[2])
    # moss
    for y in range(60, 112, 5):
        put(img, 4 + (y * 7) % 15, y, LEAF[2])
    outline(img, DARK)
    return img


# ------------------------------------------------------------------ bosses
def rootwarden():
    W, H = 96, 100
    frames = []
    rnd = random.Random(7)
    bark_marks = [(rnd.randint(20, 75), rnd.randint(25, 85)) for _ in range(40)]
    for f in range(8):
        phase2 = f >= 4
        k = f % 4
        img = canvas(W, H)
        bob = [0, 1, 2, 1][k]
        cx, cy = 48, 56 + bob
        # dangling roots below (behind the mask)
        for i, rx in enumerate((34, 42, 50, 58, 64)):
            sway = math.sin((k + i) * math.pi / 2) * 2
            length = 18 + (i * 7) % 11
            for t in range(length):
                x = rx + sway * t / length + math.sin(t * 0.4 + i) * 1.2
                y = cy + 28 + t
                put(img, x, y, WOOD[1] if t % 4 else WOOD[2])
                put(img, x + 1, y, WOOD[2])
        # leaf crown (behind the mask)
        n = 9
        for i in range(n):
            ang = math.pi + (i + 0.5) * math.pi / n
            flare = 1.12 if phase2 else 1.0
            r1 = 30
            r2 = (38 + (i % 2) * 5) * flare + [0, 1, 2, 1][(k + i) % 4]
            a = (cx + math.cos(ang) * r1, cy - 6 + math.sin(ang) * r1)
            b = (cx + math.cos(ang - 0.12) * r2, cy - 6 + math.sin(ang - 0.12) * r2)
            c = (cx + math.cos(ang + 0.12) * r2, cy - 6 + math.sin(ang + 0.12) * r2)
            col = LEAF[3 if i % 2 else 2]
            if phase2:
                col = [LEAF[3], ramp('c98a2a')[0], LEAF[4]][i % 3]
            poly(img, [a, b, ((b[0] + c[0]) / 2 + math.cos(ang) * 4, (b[1] + c[1]) / 2 + math.sin(ang) * 4), c], col)
        # the mask
        mask = canvas(W, H)
        ellipse(mask, (cx - 28, cy - 32, cx + 28, cy + 32), WOOD[3])
        shade_by_light(mask, WOOD, (-1, -1))
        mp = mask.load()
        for (mx, my) in bark_marks:
            my2 = my + bob
            for d in range(3):
                if mp[mx, my2 + d][3] > 0:
                    mp[mx, my2 + d] = WOOD[1]
        # brow ridge and carved mouth
        poly(mask, [(cx - 22, cy - 10), (cx - 4, cy - 6), (cx - 4, cy - 3), (cx - 22, cy - 6)], WOOD[1])
        poly(mask, [(cx + 22, cy - 10), (cx + 4, cy - 6), (cx + 4, cy - 3), (cx + 22, cy - 6)], WOOD[1])
        ellipse(mask, (cx - 10, cy + 14, cx + 10, cy + 22), WOOD[0])
        for x in range(cx - 8, cx + 9, 4):
            rect(mask, (x, cy + 14, x + 1, cy + 16), WOOD[4])
        # eyes
        eye = LIFE[2] if not phase2 else hexc('f4ff9a')
        core = (255, 255, 255, 255)
        for ex in (cx - 13, cx + 13):
            ellipse(mask, (ex - 6, cy - 4, ex + 6, cy + 6), WOOD[0])
            ellipse(mask, (ex - 3, cy - 1, ex + 3, cy + 4), eye)
            put(mask, ex - 1, cy, core)
        # moss on top of the mask
        for x in range(cx - 20, cx + 21):
            top = cy - int(math.sqrt(max(0, 28 ** 2 - (x - cx) ** 2 * (28 / 28) ** 2)) * 32 / 28)
            if rnd.random() < 0.8:
                put(mask, x, top + 1, LEAF[2])
                if rnd.random() < 0.5:
                    put(mask, x, top + 2, LEAF[1])
        if phase2:
            # glowing cracks
            for (x0, y0, x1, y1) in [(cx - 18, cy - 22, cx - 8, cy - 12), (cx + 20, cy + 6, cx + 10, cy + 20),
                                     (cx + 6, cy - 28, cx + 12, cy - 16)]:
                line(mask, [(x0, y0), (x1, y1)], LIFE[1])
        img.alpha_composite(mask)
        outline(img, DARK)
        img = glow(img, hexc('9cff6a') if phase2 else hexc('6fbf4a'), 1, 0.25)
        frames.append(img)
    return sheet(frames)


def rootwarden_head_icon():
    img = canvas(30, 32)
    ellipse(img, (5, 6, 24, 29), WOOD[3])
    shade_by_light(img, WOOD, (-1, -1))
    for i in range(5):
        x = 6 + i * 4
        poly(img, [(x, 8), (x + 2, 1 + (i % 2) * 2), (x + 4, 8)], LEAF[3])
    ellipse(img, (8, 15, 13, 20), WOOD[0])
    ellipse(img, (16, 15, 21, 20), WOOD[0])
    put(img, 10, 17, LIFE[2])
    put(img, 18, 17, LIFE[2])
    rect(img, (12, 23, 17, 25), WOOD[0])
    outline(img, DARK)
    return img


def mimesis():
    W, H = 120, 136
    frames = []
    for f in range(6):
        img = canvas(W, H)
        t = f / 6 * math.tau
        cx, cy = 60, 66 + round(math.sin(t) * 2)
        body = canvas(W, H)
        # cloak of shards (a tall faceted diamond)
        poly(body, [(cx, cy - 30), (cx + 26, cy + 4), (cx + 14, cy + 52), (cx, cy + 60), (cx - 14, cy + 52),
                    (cx - 26, cy + 4)], MIRROR[3])
        shade_by_light(body, MIRROR, (-1, -1))
        # facet lines
        for (a, b) in [((cx, cy - 30), (cx, cy + 60)), ((cx - 26, cy + 4), (cx + 14, cy + 52)),
                       ((cx + 26, cy + 4), (cx - 14, cy + 52))]:
            line(body, [a, b], MIRROR[2])
        # pink core
        poly(body, [(cx, cy + 2), (cx + 9, cy + 16), (cx, cy + 30), (cx - 9, cy + 16)], PINK[2])
        poly(body, [(cx, cy + 6), (cx + 5, cy + 16), (cx, cy + 24), (cx - 5, cy + 16)], PINK[3])
        # head: a floating diamond with one eye
        hy = cy - 44 + round(math.sin(t + 1) * 1.5)
        poly(body, [(cx, hy - 16), (cx + 13, hy), (cx, hy + 14), (cx - 13, hy)], MIRROR[4])
        poly(body, [(cx, hy - 16), (cx + 13, hy), (cx, hy)], MIRROR[5])
        ellipse(body, (cx - 6, hy - 4, cx + 6, hy + 4), MIRROR[0])
        blink = f == 3
        if not blink:
            ellipse(body, (cx - 3, hy - 3, cx + 3, hy + 3), PINK[3])
            put(body, cx - 1, hy - 1, (255, 255, 255, 255))
        else:
            line(body, [(cx - 4, hy), (cx + 4, hy)], PINK[2])
        # floating hands
        for side in (-1, 1):
            hx = cx + side * (40 + round(math.sin(t + side) * 2))
            hy2 = cy + 10 + round(math.cos(t + side) * 3)
            poly(body, [(hx, hy2 - 12), (hx + 7, hy2), (hx, hy2 + 14), (hx - 7, hy2)], MIRROR[3])
            poly(body, [(hx, hy2 - 12), (hx + side * 7, hy2), (hx, hy2)], MIRROR[5])
        img.alpha_composite(body)
        # orbiting shards
        for i in range(5):
            a = t + i * math.tau / 5
            ox = cx + math.cos(a) * 52
            oy = cy + 14 + math.sin(a) * 16
            s = 4 if math.sin(a) > 0 else 3
            poly(img, [(ox, oy - s - 2), (ox + s, oy), (ox, oy + s + 2), (ox - s, oy)], MIRROR[4] if s == 4 else MIRROR[2])
        outline(img, MIRROR_OUT)
        img = glow(img, hexc('c4ceff'), 2, 0.3)
        frames.append(img)
    return sheet(frames)


def mimesis_head_icon():
    img = canvas(30, 32)
    poly(img, [(15, 1), (28, 15), (15, 30), (2, 15)], MIRROR[3])
    shade_by_light(img, MIRROR, (-1, -1))
    ellipse(img, (9, 11, 21, 19), MIRROR[0])
    ellipse(img, (12, 12, 18, 18), PINK[3])
    put(img, 14, 14, (255, 255, 255, 255))
    outline(img, MIRROR_OUT)
    return img


# ------------------------------------------------------------------ tiles
def trophy(face_fn):
    img = canvas(48, 48)
    rect(img, (2, 2, 45, 45), WOOD[2])
    rect(img, (5, 5, 42, 42), WOOD[1])
    shade_by_light(img, WOOD[:5], (-1, -1))
    rect(img, (6, 6, 41, 41), hexc('2e2a3a'))
    face_fn(img)
    outline(img, DARK)
    return tile_sheet(img, 3, [16, 16, 16])


def rootwarden_trophy_face(img):
    ellipse(img, (13, 12, 34, 38), WOOD[3])
    for i in range(5):
        x = 14 + i * 4
        poly(img, [(x, 14), (x + 2, 7 + (i % 2) * 2), (x + 4, 14)], LEAF[3])
    ellipse(img, (16, 21, 21, 26), WOOD[0])
    ellipse(img, (26, 21, 31, 26), WOOD[0])
    put(img, 18, 23, LIFE[2])
    put(img, 28, 23, LIFE[2])
    rect(img, (20, 30, 27, 32), WOOD[0])


def mimesis_trophy_face(img):
    poly(img, [(24, 9), (36, 23), (24, 39), (12, 23)], MIRROR[3])
    poly(img, [(24, 9), (36, 23), (24, 23)], MIRROR[5])
    ellipse(img, (18, 19, 30, 27), MIRROR[0])
    ellipse(img, (21, 20, 27, 26), PINK[3])
    put(img, 23, 22, (255, 255, 255, 255))


def altar():
    img = canvas(48, 34)
    # stone base
    poly(img, [(2, 33), (6, 20), (42, 20), (46, 33)], STEEL[2])
    rect(img, (10, 14, 38, 21), STEEL[3])
    shade_by_light(img, STEEL, (-1, -1))
    # rune line
    for x in range(8, 40, 3):
        put(img, x, 26, ECHO[4])
    # standing mirror
    ellipse(img, (15, 0, 33, 16), GOLD[2])
    ellipse(img, (17, 2, 31, 15), MIRROR[3])
    ellipse(img, (19, 3, 26, 9), MIRROR[5])
    put(img, 28, 11, PINK[3])
    outline(img, DARK)
    return tile_sheet(img, 3, [16, 18])


def altar_item():
    full = canvas(48, 34)
    sheet_img = altar()
    # rebuild the full picture from the sheet for the item icon
    for c in range(3):
        full.alpha_composite(sheet_img.crop((c * 18, 0, c * 18 + 16, 16)), (c * 16, 0))
        full.alpha_composite(sheet_img.crop((c * 18, 18, c * 18 + 16, 36)), (c * 16, 16))
    return full.resize((32, 22), resample=0)


def trophy_item(sheet_img):
    full = canvas(48, 48)
    for r in range(3):
        for c in range(3):
            full.alpha_composite(sheet_img.crop((c * 18, r * 18, c * 18 + 16, r * 18 + 16)), (c * 16, r * 16))
    return full.resize((32, 32), resample=0)


# ------------------------------------------------------------------ buffs
def buff_icon(inner):
    img = canvas(32, 32)
    inner_img = inner
    img.alpha_composite(inner_img, ((32 - inner_img.width) // 2, (32 - inner_img.height) // 2))
    return img


# ------------------------------------------------------------------ armor
def head_frames(draw_fn):
    """Builds a 40x1120 head sheet. Frames 7-9 and 14-16 are raised by 2px (walk bob), matching vanilla."""
    frames = []
    for i in range(20):
        f = canvas(40, 56)
        oy = -2 if i in (7, 8, 9, 14, 15, 16) else 0
        draw_fn(f, oy)
        frames.append(f)
    return sheet(frames)


def heartwood_head(img, oy):
    # a carved wooden mask with a leafy crown, covering the face (player faces right)
    ellipse(img, (11, 11 + oy, 29, 30 + oy), WOOD[3])
    shade_by_light(img, WOOD, (-1, -1))
    ellipse(img, (21, 18 + oy, 25, 22 + oy), WOOD[0])
    put(img, 23, 20 + oy, LIFE[2])
    rect(img, (20, 25 + oy, 26, 26 + oy), WOOD[1])
    for (x, y, c) in [(12, 10, LEAF[3]), (14, 8, LEAF[4]), (15, 9, LEAF[3]), (18, 7, LEAF[3]), (19, 8, LEAF[4]),
                      (22, 8, LEAF[2]), (23, 9, LEAF[3]), (13, 9, LEAF[2]), (17, 8, LEAF[2]), (21, 9, LEAF[3])]:
        put(img, x, y + oy, c)
    outline(img, DARK)


def resonant_head(img, oy):
    # a rounded helm with a violet visor slit
    ellipse(img, (10, 9 + oy, 30, 30 + oy), STEEL[3])
    shade_by_light(img, STEEL, (-1, -1))
    rect(img, (19, 17 + oy, 30, 21 + oy), ECHO[2])
    rect(img, (20, 18 + oy, 29, 19 + oy), ECHO[5])
    # crest
    poly(img, [(14, 9 + oy), (20, 4 + oy), (22, 9 + oy)], ECHO[3])
    put(img, 19, 6 + oy, ECHO[5])
    outline(img, ECHO_OUT)


def mimetic_head(img, oy):
    # a faceted mirror mask with a single pink eye
    poly(img, [(20, 5 + oy), (31, 17 + oy), (27, 30 + oy), (12, 30 + oy), (9, 17 + oy)], MIRROR[3])
    shade_by_light(img, MIRROR, (-1, -1))
    line(img, [(20, 6 + oy), (20, 29 + oy)], MIRROR[2])
    ellipse(img, (22, 15 + oy, 28, 21 + oy), MIRROR[0])
    ellipse(img, (24, 16 + oy, 27, 19 + oy), PINK[3])
    # two shard horns
    poly(img, [(12, 12 + oy), (8, 3 + oy), (15, 9 + oy)], MIRROR[4])
    poly(img, [(27, 10 + oy), (32, 2 + oy), (30, 12 + oy)], MIRROR[4])
    outline(img, MIRROR_OUT)


def armor_body(rampc, accent=None, out=None):
    from PIL import Image
    tpl = Image.open(os.path.join(TEMPLATES, 'ExampleBreastplate_Body.png')).convert('RGBA')
    img = recolor_by_luma(tpl, rampc)
    if accent:
        # put an accent stripe on the torso cells (top-left 2 cells of each torso row)
        px = img.load()
        for (cx, cy) in [(0, 0), (40, 0), (0, 112), (40, 112)]:
            for y in range(cy + 25, cy + 40):
                for x in range(cx + 18, cx + 22):
                    if px[x, y][3] > 0:
                        px[x, y] = accent
    return img


def armor_legs(rampc):
    from PIL import Image
    tpl = Image.open(os.path.join(TEMPLATES, 'ExampleLeggings_Legs.png')).convert('RGBA')
    return recolor_by_luma(tpl, rampc)


def item_helmet(draw_fn):
    f = canvas(40, 56)
    draw_fn(f, 0)
    box = f.getbbox()
    return f.crop(box)


def item_chest(rampc, accent, out):
    img = canvas(30, 24)
    poly(img, [(4, 2), (12, 2), (15, 5), (18, 2), (26, 2), (29, 9), (24, 11), (24, 23), (6, 23), (6, 11), (1, 9)],
         rampc[3])
    shade_by_light(img, rampc, (-1, -1))
    rect(img, (14, 7, 16, 21), accent)
    outline(img, out)
    return img


def item_legs(rampc, accent, out):
    img = canvas(22, 20)
    poly(img, [(3, 1), (19, 1), (19, 6), (17, 19), (12, 19), (11, 8), (10, 19), (5, 19), (3, 6)], rampc[3])
    shade_by_light(img, rampc, (-1, -1))
    rect(img, (3, 1, 19, 3), accent)
    outline(img, out)
    return img


# ------------------------------------------------------------------ main
def main():
    W = 'Content/Items/Weapons/'
    save(thornlash(), W + 'Melee/Thornlash')
    save(echo_cleaver(), W + 'Melee/EchoCleaver')
    save(mirrorbreaker(), W + 'Melee/Mirrorbreaker')
    save(barkbow(), W + 'Ranged/Barkbow')
    save(twin_refrain(), W + 'Ranged/TwinRefrain')
    save(doppelganger(), W + 'Ranged/Doppelganger')
    save(resonance_tome(), W + 'Magic/ResonanceTome')
    save(paradox_lens(), W + 'Magic/ParadoxLens')
    save(sproutling_staff(), W + 'Summon/SproutlingStaff')
    save(reflection_scepter(), W + 'Summon/ReflectionScepter')

    save(heartwood(), 'Content/Items/Materials/Heartwood')
    save(echo_crystal(), 'Content/Items/Materials/EchoCrystal')
    save(mirror_essence(), 'Content/Items/Materials/MirrorEssence')
    save(ancient_acorn(), 'Content/Items/Consumables/AncientAcorn')
    save(mirror_sigil(), 'Content/Items/Consumables/MirrorSigil')
    save(bag(LEAF, WOOD[4], LIFE[1], DARK), 'Content/Items/Consumables/RootwardenBag')
    save(bag(MIRROR, PINK[2], PINK[3], MIRROR_OUT), 'Content/Items/Consumables/MimesisBag')

    P = 'Content/Projectiles/'
    save(simple_seed(10, 10, WOOD, DARK), P + 'Friendly/ThornSeed')
    save(splinter_arrow(), P + 'Friendly/SplinterArrow')
    save(thorn_proj(10, WOOD, DARK), P + 'Friendly/Splinter')
    save(simple_seed(8, 8, LEAF, DARK), P + 'Friendly/SproutSeed')
    save(ring(48, hexc('c8b0ff')), P + 'Friendly/EchoStrike')
    save(sproutling_minion(), P + 'Friendly/SproutlingMinion')
    save(mirror_shard_minion(), P + 'Friendly/MirrorShardMinion')
    save(shard_proj(8, 16, ECHO, ECHO_OUT, glow_c=hexc('a68cff')), P + 'Friendly/EchoBullet')
    save(orb(16, ECHO, ECHO_OUT, hexc('b59bff')), P + 'Friendly/ResonantBolt')
    save(orb(24, MIRROR, MIRROR_OUT, hexc('d2dbff')), P + 'Friendly/ParadoxOrb')
    save(shard_proj(10, 18, MIRROR, MIRROR_OUT, accent=PINK[3]), P + 'Friendly/ParadoxShard')
    save(blade_proj(), P + 'Friendly/MirrorbreakerBlade')
    save(shard_proj(12, 22, MIRROR, MIRROR_OUT, accent=MIRROR[5]), P + 'Friendly/MirrorShard')

    save(thorn_proj(16, LEAF, DARK), P + 'Hostile/RootThorn')
    save(root_spike(), P + 'Hostile/RootSpike')
    save(leaf_proj(), P + 'Hostile/FallingLeaf')
    save(shard_proj(10, 20, PINK, hexc('3a1030'), accent=PINK[3]), P + 'Hostile/MirrorBolt')
    save(orb(20, ramp('0f3a3a', '1f7a72', '4fd6c4', 'b0fff2', 'ffffff'), hexc('0a2424'), hexc('7af0e0')),
         P + 'Hostile/PhantasmOrb')
    save(shard_proj(20, 26, MIRROR, MIRROR_OUT, accent=PINK[2]), P + 'Hostile/WallShard')

    save(rootwarden(), 'Content/NPCs/Rootwarden/Rootwarden')
    save(rootwarden_head_icon(), 'Content/NPCs/Rootwarden/Rootwarden_Head_Boss')
    save(mimesis(), 'Content/NPCs/Mimesis/Mimesis')
    save(mimesis_head_icon(), 'Content/NPCs/Mimesis/Mimesis_Head_Boss')

    rt = trophy(rootwarden_trophy_face)
    mt = trophy(mimesis_trophy_face)
    save(rt, 'Content/Tiles/RootwardenTrophy')
    save(mt, 'Content/Tiles/MimesisTrophy')
    save(trophy_item(rt), 'Content/Items/Placeable/RootwardenTrophyItem')
    save(trophy_item(mt), 'Content/Items/Placeable/MimesisTrophyItem')
    save(altar(), 'Content/Tiles/AltarOfReflection')
    save(altar_item(), 'Content/Items/Placeable/AltarOfReflectionItem')

    save(buff_icon(sproutling_minion().crop((0, 0, 26, 30))), 'Content/Buffs/SproutlingBuff')
    save(buff_icon(mirror_shard_minion()), 'Content/Buffs/MirrorShardBuff')
    cd = mirror_shard_minion()
    px = cd.load()
    for y in range(cd.height):
        for x in range(cd.width):
            p = px[x, y]
            if p[3] and (x + y) % 3 == 0:
                px[x, y] = MIRROR_OUT  # cracked look while recharging
    save(buff_icon(cd), 'Content/Buffs/MirrorWardCooldown')

    A = 'Content/Items/Armor/'
    WOOD_ARMOR = ramp('2a170c', '4a2c17', '6e4524', '93643a', 'b98a55', 'd9b07a')
    save(head_frames(heartwood_head), A + 'Heartwood/HeartwoodMask_Head')
    save(item_helmet(heartwood_head), A + 'Heartwood/HeartwoodMask')
    save(armor_body(WOOD_ARMOR, accent=LEAF[3]), A + 'Heartwood/HeartwoodTunic_Body')
    save(item_chest(WOOD, LEAF[3], DARK), A + 'Heartwood/HeartwoodTunic')
    save(armor_legs(ramp('1e3a1c', '2f5d2a', '4a8a36', '6e4524', '93643a', 'b98a55')), A + 'Heartwood/HeartwoodLeggings_Legs')
    save(item_legs(WOOD, LEAF[2], DARK), A + 'Heartwood/HeartwoodLeggings')

    save(head_frames(resonant_head), A + 'Resonant/ResonantVisor_Head')
    save(item_helmet(resonant_head), A + 'Resonant/ResonantVisor')
    save(armor_body(ramp('1e2430', '3a4456', '5f6d85', '8e9bb3', 'c8d0de', 'efe8ff'), accent=ECHO[4]),
         A + 'Resonant/ResonantChestplate_Body')
    save(item_chest(STEEL, ECHO[4], ECHO_OUT), A + 'Resonant/ResonantChestplate')
    save(armor_legs(ramp('1d1433', '35265e', '574096', '5f6d85', '8e9bb3', 'c8d0de')), A + 'Resonant/ResonantGreaves_Legs')
    save(item_legs(STEEL, ECHO[3], ECHO_OUT), A + 'Resonant/ResonantGreaves')

    save(head_frames(mimetic_head), A + 'Mimetic/MimeticMask_Head')
    save(item_helmet(mimetic_head), A + 'Mimetic/MimeticMask')
    save(armor_body(MIRROR, accent=PINK[2]), A + 'Mimetic/MimeticPlate_Body')
    save(item_chest(MIRROR, PINK[2], MIRROR_OUT), A + 'Mimetic/MimeticPlate')
    save(armor_legs(MIRROR), A + 'Mimetic/MimeticGreaves_Legs')
    save(item_legs(MIRROR, PINK[2], MIRROR_OUT), A + 'Mimetic/MimeticGreaves')

    # mod icons
    icon = canvas(80, 80)
    rect(icon, (0, 0, 79, 79), hexc('181c2c'))
    mm = mimesis().crop((0, 0, 120, 136)).resize((60, 68), resample=0)
    icon.alpha_composite(mm, (10, 6))
    save(icon, 'icon')
    small = icon.resize((30, 30), resample=0)
    save(small, 'icon_small')
    print('sprites generated')


if __name__ == '__main__':
    main()
