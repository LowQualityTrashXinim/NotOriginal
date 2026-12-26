"""Sigil icons shared by the spell card and Empowerment sprites (copied from the generators used for them).
glyph(draw, icon, rgba, cx, cy) draws a small icon; sigil(tier, icon, tint) makes an Empowerment frame."""
import math, sys, os
from PIL import Image, ImageDraw


TINT = {
    'fire': (255, 120, 50), 'ice': (140, 210, 255), 'ink': (120, 90, 200), 'star': (255, 230, 120),
    'holy': (255, 245, 190), 'electric': (120, 220, 255), 'spore': (110, 200, 140), 'bone': (230, 225, 200),
    'petal': (255, 150, 190), 'sand': (230, 200, 130), 'void': (170, 90, 230), 'steel': (200, 210, 225),
    'lunar': (120, 255, 220), 'water': (80, 160, 255), 'music': (255, 170, 240), 'light': (255, 255, 220),
    'leaf': (120, 210, 90), 'blood': (220, 50, 70), 'earth': (170, 130, 90), 'brass': (230, 180, 80),
}
TYPE = {'O': (210, 70, 60), 'D': (70, 120, 220), 'U': (70, 180, 90)}
GEM = [(170, 170, 190), (90, 220, 110), (240, 110, 220), (255, 210, 60)]


def shade(c, f):
    return tuple(max(0, min(255, int(v * f))) for v in c[:3]) + (255,)


def glyph(d, icon, c, cx, cy):
    """Draws a ~12x12 symbol centred at (cx, cy)."""
    hi = shade(c, 1.25)
    lo = shade(c, 0.7)
    P = lambda pts, col=c: d.polygon(pts, fill=col)
    if icon == 'orb':
        d.ellipse([cx - 5, cy - 5, cx + 5, cy + 5], fill=lo)
        d.ellipse([cx - 4, cy - 4, cx + 3, cy + 3], fill=c)
        d.rectangle([cx - 2, cy - 3, cx - 1, cy - 2], fill=hi)
    elif icon == 'star':
        P([(cx, cy - 6), (cx + 2, cy - 2), (cx + 6, cy - 1), (cx + 3, cy + 2), (cx + 4, cy + 6), (cx, cy + 4), (cx - 4, cy + 6), (cx - 3, cy + 2), (cx - 6, cy - 1), (cx - 2, cy - 2)])
        d.point((cx, cy - 1), fill=hi)
    elif icon == 'line':
        for i in range(-6, 7):
            d.point((cx + i, cy - i // 2), fill=c)
            d.point((cx + i, cy - i // 2 + 1), fill=lo)
        d.rectangle([cx + 4, cy - 5, cx + 6, cy - 3], fill=hi)
    elif icon == 'bolt':
        P([(cx + 2, cy - 6), (cx - 4, cy + 1), (cx, cy + 1), (cx - 2, cy + 6), (cx + 4, cy - 1), (cx, cy - 1)])
    elif icon == 'ring':
        d.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], outline=c, width=2)
        d.ellipse([cx - 2, cy - 2, cx + 2, cy + 2], fill=lo)
    elif icon == 'leaf':
        P([(cx - 5, cy + 5), (cx - 4, cy - 1), (cx + 1, cy - 5), (cx + 5, cy - 5), (cx + 4, cy), (cx - 1, cy + 4)])
        d.line([(cx - 5, cy + 5), (cx + 3, cy - 3)], fill=lo)
    elif icon == 'note':
        d.ellipse([cx - 5, cy + 1, cx - 1, cy + 5], fill=c)
        d.rectangle([cx - 2, cy - 6, cx - 1, cy + 3], fill=c)
        d.rectangle([cx - 1, cy - 6, cx + 4, cy - 4], fill=lo)
    elif icon == 'blade':
        P([(cx + 5, cy - 6), (cx + 6, cy - 5), (cx - 2, cy + 3), (cx - 3, cy + 2)], hi)
        d.line([(cx - 5, cy + 1), (cx - 1, cy + 5)], fill=lo, width=2)
        d.rectangle([cx - 6, cy + 4, cx - 4, cy + 6], fill=lo)
    elif icon == 'snow':
        for a, b in [((-6, 0), (6, 0)), ((0, -6), (0, 6)), ((-4, -4), (4, 4)), ((-4, 4), (4, -4))]:
            d.line([(cx + a[0], cy + a[1]), (cx + b[0], cy + b[1])], fill=c)
        d.rectangle([cx - 1, cy - 1, cx + 1, cy + 1], fill=hi)
    elif icon == 'tower':
        d.rectangle([cx - 2, cy - 3, cx + 2, cy + 6], fill=lo)
        P([(cx, cy - 7), (cx + 3, cy - 3), (cx - 3, cy - 3)], c)
        d.rectangle([cx - 4, cy + 5, cx + 4, cy + 6], fill=c)
    elif icon == 'swirl':
        d.arc([cx - 6, cy - 6, cx + 6, cy + 6], 0, 270, fill=c, width=2)
        d.arc([cx - 3, cy - 3, cx + 3, cy + 3], 90, 360, fill=hi, width=1)
    elif icon == 'skull':
        d.ellipse([cx - 5, cy - 6, cx + 5, cy + 3], fill=c)
        d.rectangle([cx - 3, cy + 2, cx + 3, cy + 5], fill=c)
        d.rectangle([cx - 3, cy - 2, cx - 1, cy], fill=(30, 20, 30, 255))
        d.rectangle([cx + 1, cy - 2, cx + 3, cy], fill=(30, 20, 30, 255))
    elif icon == 'flame':
        P([(cx, cy - 7), (cx + 4, cy - 1), (cx + 4, cy + 3), (cx, cy + 6), (cx - 4, cy + 3), (cx - 4, cy - 1), (cx - 1, cy - 2)])
        P([(cx, cy - 2), (cx + 2, cy + 2), (cx, cy + 4), (cx - 2, cy + 2)], hi)
    elif icon == 'eye':
        d.ellipse([cx - 6, cy - 3, cx + 6, cy + 3], fill=lo)
        d.ellipse([cx - 3, cy - 3, cx + 3, cy + 3], fill=c)
        d.rectangle([cx - 1, cy - 1, cx + 1, cy + 1], fill=(20, 15, 25, 255))
    elif icon == 'arrow':
        d.line([(cx - 5, cy + 5), (cx + 4, cy - 4)], fill=lo, width=2)
        P([(cx + 6, cy - 6), (cx + 5, cy), (cx, cy - 5)], c)
    elif icon == 'moon':
        d.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=c)
        d.ellipse([cx - 3, cy - 7, cx + 8, cy + 4], fill=(52, 44, 64, 255))
    elif icon == 'cross':
        d.rectangle([cx - 1, cy - 6, cx + 1, cy + 6], fill=c)
        d.rectangle([cx - 5, cy - 3, cx + 5, cy - 1], fill=c)
        d.point((cx, cy - 2), fill=hi)
    elif icon == 'sun':
        d.ellipse([cx - 3, cy - 3, cx + 3, cy + 3], fill=c)
        for a, b in [((0, -7), (0, -5)), ((0, 5), (0, 7)), ((-7, 0), (-5, 0)), ((5, 0), (7, 0)), ((-5, -5), (-4, -4)), ((4, 4), (5, 5)), ((-5, 5), (-4, 4)), ((4, -4), (5, -5))]:
            d.line([(cx + a[0], cy + a[1]), (cx + b[0], cy + b[1])], fill=hi)
    elif icon == 'spike':
        for i, h in [(-4, 5), (0, 7), (4, 4)]:
            P([(cx + i - 2, cy + 6), (cx + i, cy + 6 - h * 2 + 1), (cx + i + 2, cy + 6)], c if i else hi)
    elif icon == 'gem':
        P([(cx - 5, cy - 2), (cx - 2, cy - 5), (cx + 2, cy - 5), (cx + 5, cy - 2), (cx, cy + 6)], c)
        d.line([(cx - 5, cy - 2), (cx + 5, cy - 2)], fill=hi)
        d.line([(cx, cy - 5), (cx, cy + 5)], fill=lo)
    elif icon == 'clock':
        d.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=lo)
        d.ellipse([cx - 5, cy - 5, cx + 5, cy + 5], fill=c)
        d.line([(cx, cy), (cx, cy - 4)], fill=(40, 30, 20, 255))
        d.line([(cx, cy), (cx + 3, cy + 1)], fill=(40, 30, 20, 255))
    elif icon == 'heart':
        d.ellipse([cx - 6, cy - 5, cx, cy + 1], fill=c)
        d.ellipse([cx, cy - 5, cx + 6, cy + 1], fill=c)
        P([(cx - 6, cy - 1), (cx + 6, cy - 1), (cx, cy + 6)], c)
        d.rectangle([cx - 4, cy - 3, cx - 3, cy - 2], fill=hi)
    elif icon == 'shield':
        P([(cx - 5, cy - 6), (cx + 5, cy - 6), (cx + 5, cy), (cx, cy + 6), (cx - 5, cy)], c)
        P([(cx - 3, cy - 4), (cx, cy - 4), (cx, cy + 3), (cx - 3, cy)], hi)
    elif icon == 'wing':
        P([(cx - 6, cy + 4), (cx - 3, cy - 5), (cx + 6, cy - 6), (cx + 3, cy - 2), (cx + 5, cy - 1), (cx + 1, cy + 2), (cx + 2, cy + 3)], c)
        d.line([(cx - 5, cy + 3), (cx + 4, cy - 5)], fill=hi)
    elif icon == 'boot':
        d.rectangle([cx - 3, cy - 6, cx + 1, cy + 3], fill=c)
        d.rectangle([cx - 3, cy + 2, cx + 5, cy + 5], fill=c)
        d.rectangle([cx - 3, cy + 5, cx + 5, cy + 6], fill=lo)
        d.line([(cx - 6, cy - 2), (cx - 4, cy - 2)], fill=hi)
        d.line([(cx - 6, cy + 1), (cx - 4, cy + 1)], fill=hi)
    elif icon == 'key':
        d.ellipse([cx - 6, cy - 6, cx - 1, cy - 1], outline=c, width=2)
        d.line([(cx - 2, cy - 2), (cx + 5, cy + 5)], fill=c, width=2)
        d.line([(cx + 2, cy + 2), (cx + 4, cy)], fill=c)
        d.line([(cx + 4, cy + 4), (cx + 6, cy + 2)], fill=c)
    elif icon == 'drop':
        P([(cx, cy - 7), (cx + 4, cy), (cx, cy + 5), (cx - 4, cy)], c)
        d.ellipse([cx - 4, cy - 2, cx + 4, cy + 6], fill=c)
        d.rectangle([cx - 2, cy, cx - 1, cy + 2], fill=hi)
    elif icon == 'card':
        d.rectangle([cx - 5, cy - 6, cx + 1, cy + 3], fill=lo, outline=shade(c, 0.5))
        d.rectangle([cx - 1, cy - 3, cx + 5, cy + 6], fill=c, outline=shade(c, 0.5))
        d.point((cx + 2, cy + 1), fill=hi)


FRAME = {1: (150, 220, 255), 2: (210, 150, 255), 3: (255, 210, 110)}
def outline(img):
    w, h = img.size; px = img.load(); out = img.copy(); po = out.load()
    for y in range(h):
        for x in range(w):
            if px[x, y][3] == 0 and any(0 <= x+dx < w and 0 <= y+dy < h and px[x+dx, y+dy][3] > 0 for dx, dy in ((1,0),(-1,0),(0,1),(0,-1))):
                po[x, y] = (20, 16, 28, 255)
    return out
def sigil(tier, icon, tint):
    img = Image.new('RGBA', (26, 26), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    f = FRAME[tier]; c = TINT[tint]
    if tier == 1:   # round rune stone
        d.ellipse([2, 2, 23, 23], fill=shade(f, 0.55)); d.ellipse([3, 3, 22, 22], fill=shade(f, 0.85))
        d.ellipse([5, 5, 20, 20], fill=(34, 30, 48, 255))
    elif tier == 2:  # diamond
        d.polygon([(13, 0), (25, 13), (13, 25), (1, 13)], fill=shade(f, 0.55))
        d.polygon([(13, 2), (23, 13), (13, 23), (3, 13)], fill=shade(f, 0.9))
        d.polygon([(13, 5), (20, 13), (13, 20), (6, 13)], fill=(34, 30, 48, 255))
    else:            # eight-point star
        pts = []
        for i in range(16):
            a = math.pi * 2 * i / 16 - math.pi / 2; r = 12.5 if i % 2 == 0 else 8
            pts.append((12.5 + math.cos(a) * r, 12.5 + math.sin(a) * r))
        d.polygon(pts, fill=shade(f, 0.7))
        d.ellipse([5, 5, 20, 20], fill=shade(f, 1.0)); d.ellipse([7, 7, 18, 18], fill=(34, 30, 48, 255))
    glyph(d, icon, c + (255,), 13, 13)
    return outline(img)


def card_image(types, rarity, icon, tint):
    W, H = 22, 30
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    cols = [TYPE[t] for t in types]
    # border: split vertically between the card's types
    for y in range(H):
        col = cols[min(len(cols) - 1, y * len(cols) // H)]
        for x in range(W):
            if (x in (0, W - 1) and 1 <= y <= H - 2) or (y in (0, H - 1) and 1 <= x <= W - 2) or (x in (1, W - 2) and y in (1, H - 2)):
                img.putpixel((x, y), shade(col, 0.6))
            elif 1 <= x <= W - 2 and 1 <= y <= H - 2 and (x in (1, W - 2) or y in (1, H - 2)):
                img.putpixel((x, y), col + (255,))
    d.rectangle([2, 2, W - 3, H - 3], fill=(38, 32, 48, 255))
    d.rectangle([3, 3, W - 4, H - 4], fill=(52, 44, 64, 255))
    # rarity gem
    g = GEM[rarity]
    d.rectangle([3, 3, 5, 5], fill=g + (255,))
    d.point((3, 3), fill=shade(g, 1.3))
    # corner pips for each type
    for i, t in enumerate(types):
        d.rectangle([W - 6 - i * 3, 3, W - 5 - i * 3, 4], fill=TYPE[t] + (255,))
    glyph(d, icon, TINT[tint] + (255,), W // 2, H // 2 + 1)
    # bottom flourish
    d.line([(6, H - 6), (W - 7, H - 6)], fill=shade(cols[-1], 0.9))
    return img
