"""Relic weapon sprites (v0.17): the four relics, their projectiles, the Shrine Guardian and the Relic Altar.
Run from tools/sprites. Hand-placed pixel art: gold and ivory with a warm glow, shared across the four relics."""
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pixel import *  # noqa: F401,F403

R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Content')
GOLD = ramp('4a2a08', '8a5a14', 'c8902a', 'f0c450', 'fff0b0')
IVORY = ramp('5a5048', '9a9084', 'd4ccc0', 'f0ece4', 'ffffff')
STEELB = ramp('1e2230', '3a4258', '6a7898', 'a8b8d8', 'eef4ff')
WOODR = ramp('2a1608', '4e2c12', '7a4a22', 'a66e3a', 'd09a62')
EMBERG = hexc('ffd27a')
RUNE = hexc('ffe9a8')
OUT = hexc('1a1008')


def save(img, rel):
    p = os.path.join(R, rel + '.png')
    img.save(p)


def blade():
    """56x56 sword pointing up-right, hilt at the bottom-left (the swing draws from the bottom-left corner)."""
    img = canvas(56, 56)
    # blade: a long diamond from (12,44) to (53,3)
    for i in range(44):
        t = i / 43
        cx, cy = 12 + i * 0.95, 44 - i * 0.95
        half = 3.2 * (1 - t) ** 0.6 + 0.6
        for k in range(-4, 5):
            d = k * 0.5
            if abs(d) <= half:
                x, y = round(cx + d * 0.7), round(cy + d * 0.7)
                col = STEELB[4] if d < -half * 0.3 else STEELB[3] if d < half * 0.4 else STEELB[2]
                put(img, x, y, col)
    # fuller (gold rune line) down the middle
    for i in range(6, 34, 1):
        x, y = round(12 + i * 0.95), round(44 - i * 0.95)
        put(img, x, y, GOLD[3] if i % 4 else RUNE)
    # crossguard
    line(img, [(5, 39), (17, 51)], GOLD[2], 3)
    line(img, [(5, 39), (17, 51)], GOLD[3], 1)
    for (x, y) in [(4, 38), (18, 52)]:
        ellipse(img, (x - 2, y - 2, x + 2, y + 2), GOLD[3])
        put(img, x, y, RUNE)
    ellipse(img, (9, 43, 14, 48), GOLD[2])
    put(img, 11, 45, hexc('ff7a5a'))
    # grip and pommel
    line(img, [(10, 46), (3, 53)], WOODR[2], 3)
    for k in range(0, 7, 2):
        put(img, 9 - k, 47 + k, GOLD[2])
    ellipse(img, (0, 51, 5, 56), GOLD[3])
    put(img, 2, 53, RUNE)
    outline(img, OUT)
    return glow(img, EMBERG, 1, 0.25)


def bow():
    """30x60 bow facing right (string on the left; drawn rotated to the aim)."""
    img = canvas(30, 60)
    for y in range(2, 58):
        t = (y - 30) / 28
        x = round(8 + 14 * (1 - t * t))
        col = WOODR[3] if abs(t) < 0.3 else WOODR[2]
        rect(img, (x - 1, y, x + 1, y), col)
        if abs(t) < 0.15:
            rect(img, (x - 2, y, x + 2, y), GOLD[2])
    # gold limb tips with little sunbursts
    for y in (3, 56):
        ellipse(img, (6, y - 3, 12, y + 3), GOLD[3])
        put(img, 9, y, RUNE)
    # horizon emblem on the grip
    ellipse(img, (19, 26, 27, 34), GOLD[3])
    line(img, [(18, 30), (28, 30)], RUNE)
    ellipse(img, (21, 28, 25, 31), hexc('fff6d0'))
    line(img, [(9, 3), (9, 56)], IVORY[3])
    outline(img, OUT)
    return glow(img, EMBERG, 1, 0.2)


def codex():
    img = canvas(30, 34)
    rect(img, (3, 2, 27, 31), hexc('4a2a5a'))
    rect(img, (5, 3, 27, 30), hexc('6a3a84'))
    rect(img, (3, 2, 6, 31), GOLD[2])
    for y in (4, 29):
        rect(img, (6, y, 27, y + 1), GOLD[3])
    # sun glyph on the cover
    cx, cy = 16, 16
    ellipse(img, (cx - 5, cy - 5, cx + 5, cy + 5), GOLD[3])
    ellipse(img, (cx - 3, cy - 3, cx + 3, cy + 3), RUNE)
    for k in range(8):
        a = k / 8 * math.tau
        line(img, [(cx + math.cos(a) * 7, cy + math.sin(a) * 7), (cx + math.cos(a) * 9, cy + math.sin(a) * 9)], GOLD[3])
    rect(img, (27, 5, 28, 28), IVORY[3])
    outline(img, OUT)
    return glow(img, hexc('e0b0ff'), 1, 0.25)


def bell():
    img = canvas(28, 32)
    rect(img, (12, 0, 15, 4), GOLD[2])
    poly(img, [(8, 6), (19, 6), (23, 24), (4, 24)], GOLD[3])
    poly(img, [(9, 7), (13, 7), (9, 23), (6, 23)], GOLD[4])
    rect(img, (2, 23, 25, 26), GOLD[2])
    ellipse(img, (11, 25, 16, 30), IVORY[3])
    for x in range(7, 21, 3):
        put(img, x, 15, RUNE)
    outline(img, OUT)
    return glow(img, EMBERG, 1, 0.3)


def wave():
    img = canvas(40, 40)
    for r in range(13, 19):
        for a in range(-60, 61, 2):
            ang = math.radians(a)
            col = hexc('ffffff') if r in (15, 16) else hexc('ffe08a') if r in (14, 17) else hexc('f0b040')
            put(img, round(20 + math.cos(ang) * r - 6), round(20 + math.sin(ang) * r), with_alpha(col, 255 - abs(a) * 2))
    return glow(img, EMBERG, 2, 0.5)


def horizon_arrow():
    img = canvas(10, 34)
    rect(img, (4, 6, 5, 30), IVORY[3])
    poly(img, [(4.5, 0), (9, 8), (0, 8)], GOLD[4])
    poly(img, [(4.5, 2), (7, 7), (2, 7)], RUNE)
    for y in (26, 29):
        line(img, [(0, y + 3), (4, y)], GOLD[3])
        line(img, [(9, y + 3), (5, y)], GOLD[3])
    return glow(img, EMBERG, 1, 0.5)


def glyph():
    img = canvas(40, 40)
    cx = cy = 20
    for r, c in ((17, GOLD[3]), (16, GOLD[4])):
        for a in range(0, 360, 2):
            put(img, round(cx + math.cos(math.radians(a)) * r), round(cy + math.sin(math.radians(a)) * r), c)
    # inner triangle and runes
    pts = [(cx + math.cos(math.radians(a)) * 11, cy + math.sin(math.radians(a)) * 11) for a in (-90, 30, 150)]
    for i in range(3):
        line(img, [pts[i], pts[(i + 1) % 3]], RUNE)
    for k in range(12):
        a = math.radians(k * 30)
        x, y = cx + math.cos(a) * 14, cy + math.sin(a) * 14
        rect(img, (round(x), round(y), round(x) + (k % 2), round(y) + 1), GOLD[4])
    ellipse(img, (cx - 3, cy - 3, cx + 3, cy + 3), hexc('fff6d0'))
    return glow(img, EMBERG, 2, 0.45)


def guardian():
    frames = []
    for f in range(4):
        img = canvas(40, 44)
        bob = [0, 1, 2, 1][f]
        # spectral robe
        for y in range(14, 40):
            w = 6 + (y - 14) * 0.35
            sway = math.sin(y * 0.4 + f * 1.5) * 1.5
            for x in range(round(20 - w + sway), round(20 + w + sway)):
                put(img, x, y + bob, with_alpha(IVORY[3] if x < 20 + sway else IVORY[2], 215 - (y - 14) * 5))
        # hood
        ellipse(img, (12, 4 + bob, 28, 20 + bob), IVORY[3])
        ellipse(img, (14, 8 + bob, 26, 20 + bob), hexc('2a1a10'))
        put(img, 17, 13 + bob, RUNE)
        put(img, 22, 13 + bob, RUNE)
        # lantern held out front
        lx, ly = 31, 24 + bob + (1 if f % 2 else 0)
        line(img, [(26, 20 + bob), (lx, ly - 4)], GOLD[2])
        rect(img, (lx - 3, ly - 3, lx + 3, ly + 4), GOLD[2])
        rect(img, (lx - 2, ly - 2, lx + 2, ly + 3), hexc('ffe9a0'))
        put(img, lx, ly, hexc('ffffff'))
        outline(img, OUT)
        frames.append(glow(img, EMBERG, 1, 0.35))
    return sheet(frames)


def buff_icon():
    img = canvas(32, 32)
    rect(img, (0, 0, 31, 31), hexc('3a2a14'))
    b = bell().resize((22, 25), 0)
    img.alpha_composite(b, (5, 4))
    return img


def altar():
    """3x2 tiles (48x34 picture) split into the tile sheet."""
    img = canvas(48, 34)
    rect(img, (2, 22, 45, 33), IVORY[1])
    rect(img, (3, 23, 44, 32), IVORY[2])
    for x in range(6, 44, 8):
        rect(img, (x, 25, x + 3, 30), GOLD[2])
    rect(img, (8, 12, 39, 22), IVORY[2])
    rect(img, (9, 13, 38, 21), IVORY[3])
    rect(img, (6, 10, 41, 12), GOLD[3])
    # four relic emblems on the front
    for k, c in enumerate([STEELB[3], WOODR[3], hexc('a070d0'), GOLD[4]]):
        ellipse(img, (11 + k * 7, 15, 15 + k * 7, 19), c)
    # flame on top
    ellipse(img, (20, 2, 27, 10), hexc('ffb040'))
    ellipse(img, (22, 4, 25, 9), hexc('fff0b0'))
    outline(img, OUT)
    full = canvas(48, 34)
    full.alpha_composite(img)
    return full


def altar_item():
    a = altar()
    out = canvas(32, 22)
    out.alpha_composite(a.resize((32, 23), 0).crop((0, 1, 32, 23)))
    return out


if __name__ == '__main__':
    save(blade(), 'Items/Relics/OathboundBlade')
    save(bow(), 'Items/Relics/HorizonBow')
    save(codex(), 'Items/Relics/FirstCodex')
    save(bell(), 'Items/Relics/ShrineBell')
    save(wave(), 'Items/Relics/OathWave')
    save(horizon_arrow(), 'Items/Relics/HorizonArrow')
    save(glyph(), 'Items/Relics/CodexGlyph')
    save(guardian(), 'Items/Relics/ShrineGuardian')
    save(buff_icon(), 'Items/Relics/ShrineGuardianBuff')
    save(tile_sheet(altar(), 3, [16, 18]), 'Tiles/RelicAltar')
    save(altar_item(), 'Items/Placeable/RelicAltarItem')
    # preview
    from PIL import Image
    prev = Image.new('RGBA', (300, 70), (30, 28, 40, 255))
    x = 4
    for rel in ['Items/Relics/OathboundBlade', 'Items/Relics/HorizonBow', 'Items/Relics/FirstCodex', 'Items/Relics/ShrineBell',
                'Items/Relics/OathWave', 'Items/Relics/HorizonArrow', 'Items/Relics/CodexGlyph', 'Items/Placeable/RelicAltarItem']:
        im = Image.open(os.path.join(R, rel + '.png'))
        prev.alpha_composite(im, (x, 4))
        x += im.width + 6
    g = Image.open(os.path.join(R, 'Items/Relics/ShrineGuardian.png'))
    prev.alpha_composite(g.crop((0, 0, 40, 44)), (x, 4))
    prev.resize((prev.width * 3, prev.height * 3), 0).save('/tmp/relics.png')
    print('ok')
