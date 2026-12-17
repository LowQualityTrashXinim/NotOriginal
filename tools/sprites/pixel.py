"""Small pixel-art helper library used by generate.py. Everything is drawn at 1x, with no antialiasing."""
import math
import random
from PIL import Image, ImageDraw


def hexc(h, a=255):
    h = h.lstrip('#')
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)


def ramp(*hexes):
    return [hexc(h) for h in hexes]


def canvas(w, h):
    return Image.new('RGBA', (w, h), (0, 0, 0, 0))


def put(img, x, y, c):
    if 0 <= x < img.width and 0 <= y < img.height:
        img.putpixel((int(x), int(y)), c)


def get(img, x, y):
    if 0 <= x < img.width and 0 <= y < img.height:
        return img.getpixel((int(x), int(y)))
    return (0, 0, 0, 0)


def outline(img, color, diagonal=False):
    """Adds a 1px outline of `color` around every opaque pixel (on transparent neighbours)."""
    src = img.copy()
    w, h = img.size
    px = src.load()
    out = img.load()
    nbrs = [(1, 0), (-1, 0), (0, 1), (0, -1)]
    if diagonal:
        nbrs += [(1, 1), (-1, -1), (1, -1), (-1, 1)]
    for y in range(h):
        for x in range(w):
            if px[x, y][3] != 0:
                continue
            for dx, dy in nbrs:
                nx, ny = x + dx, y + dy
                if 0 <= nx < w and 0 <= ny < h and px[nx, ny][3] > 100:
                    out[x, y] = color
                    break
    return img


def mix(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(4))


def with_alpha(c, a):
    return (c[0], c[1], c[2], a)


def shade_by_light(img, rampc, light=(-1, -1)):
    """Re-shades every opaque pixel with `rampc` based on distance to the shape edge facing the light.
    Gives a cheap lit-from-top-left look to flat silhouettes."""
    w, h = img.size
    px = img.load()
    mask = [[px[x, y][3] > 0 for x in range(w)] for y in range(h)]
    lx, ly = light
    for y in range(h):
        for x in range(w):
            if not mask[y][x]:
                continue
            # how many steps toward the light until leaving the shape
            d_light = 0
            sx, sy = x, y
            while 0 <= sx < w and 0 <= sy < h and mask[sy][sx] and d_light < 6:
                sx += lx
                sy += ly
                d_light += 1
            d_dark = 0
            sx, sy = x, y
            while 0 <= sx < w and 0 <= sy < h and mask[sy][sx] and d_dark < 6:
                sx -= lx
                sy -= ly
                d_dark += 1
            n = len(rampc)
            if d_light <= 1:
                idx = n - 1
            elif d_dark <= 1:
                idx = 0
            else:
                t = d_dark / (d_light + d_dark)
                idx = max(1, min(n - 2, int(round(t * (n - 1)))))
            a = px[x, y][3]
            c = rampc[idx]
            px[x, y] = (c[0], c[1], c[2], a)
    return img


def poly(img, pts, color):
    ImageDraw.Draw(img).polygon(pts, fill=color)
    return img


def ellipse(img, box, color):
    ImageDraw.Draw(img).ellipse(box, fill=color)
    return img


def line(img, pts, color, width=1):
    ImageDraw.Draw(img).line(pts, fill=color, width=width)
    return img


def rect(img, box, color):
    ImageDraw.Draw(img).rectangle(box, fill=color)
    return img


def diag_blade(img, origin, length, halfwidth_fn, color_fn):
    """Draws a 45-degree object running from `origin` (bottom-left) toward the top-right.
    halfwidth_fn(u) -> half width at distance u along the blade.
    color_fn(u, v) -> colour for along-coordinate u and across-coordinate v (negative v = upper-left side)."""
    ox, oy = origin
    w, h = img.size
    for y in range(h):
        for x in range(w):
            dx = x - ox
            dy = oy - y
            u = (dx + dy) / 2.0
            v = dx - dy  # integer: 0 on the centre diagonal
            if u < 0 or u > length:
                continue
            hw = halfwidth_fn(u)
            if hw < 0:
                continue
            if abs(v) <= hw:
                c = color_fn(u, v)
                if c is not None:
                    put(img, x, y, c)
    return img


def glow(img, color, radius=2, strength=0.5):
    """Soft additive-style glow around opaque pixels, drawn underneath them."""
    w, h = img.size
    base = img.copy()
    g = canvas(w, h)
    px = base.load()
    gp = g.load()
    for y in range(h):
        for x in range(w):
            if px[x, y][3] > 0:
                continue
            best = 0
            for dy in range(-radius, radius + 1):
                for dx in range(-radius, radius + 1):
                    nx, ny = x + dx, y + dy
                    if 0 <= nx < w and 0 <= ny < h and px[nx, ny][3] > 0:
                        d = math.hypot(dx, dy)
                        if d <= radius:
                            best = max(best, 1 - d / (radius + 1))
            if best > 0:
                gp[x, y] = with_alpha(color, int(255 * best * strength))
    g.alpha_composite(base)
    return g


def noise_texture(img, rampc, seed=1, density=0.25, region=None):
    """Sprinkles darker/lighter ramp pixels onto opaque pixels to break up flat areas."""
    rnd = random.Random(seed)
    px = img.load()
    w, h = img.size
    for y in range(h):
        for x in range(w):
            if px[x, y][3] == 0 or rnd.random() > density:
                continue
            if region and not region(x, y):
                continue
            c = px[x, y]
            # find closest ramp index and nudge it
            idx = min(range(len(rampc)), key=lambda i: sum((rampc[i][k] - c[k]) ** 2 for k in range(3)))
            idx = max(0, min(len(rampc) - 1, idx + rnd.choice([-1, 1])))
            px[x, y] = with_alpha(rampc[idx], c[3])
    return img


def sheet(frames, vertical=True):
    w = max(f.width for f in frames)
    h = max(f.height for f in frames)
    out = canvas(w, h * len(frames)) if vertical else canvas(w * len(frames), h)
    for i, f in enumerate(frames):
        out.alpha_composite(f, (0, i * h) if vertical else (i * w, 0))
    return out


def tile_sheet(img, cols, heights):
    """Splits a full multi-tile picture into the 16px-wide cells with 2px padding that Terraria tile sheets use."""
    out = canvas(cols * 18, sum(hh + 2 for hh in heights))
    y_src = 0
    y_dst = 0
    for hh in heights:
        for c in range(cols):
            cell = img.crop((c * 16, y_src, c * 16 + 16, y_src + hh))
            out.alpha_composite(cell, (c * 18, y_dst))
        y_src += hh
        y_dst += hh + 2
    return out


def recolor_by_luma(img, rampc):
    """Maps each opaque pixel's brightness onto `rampc` (dark to light). Keeps alpha."""
    out = img.convert('RGBA').copy()
    px = out.load()
    w, h = out.size
    lumas = sorted({int(0.3 * px[x, y][0] + 0.59 * px[x, y][1] + 0.11 * px[x, y][2])
                    for y in range(h) for x in range(w) if px[x, y][3] > 0})
    if not lumas:
        return out
    lo, hi = lumas[0], lumas[-1]
    for y in range(h):
        for x in range(w):
            p = px[x, y]
            if p[3] == 0:
                continue
            l = 0.3 * p[0] + 0.59 * p[1] + 0.11 * p[2]
            t = (l - lo) / max(1, hi - lo)
            idx = int(round(t * (len(rampc) - 1)))
            c = rampc[idx]
            px[x, y] = (c[0], c[1], c[2], p[3])
    return out
