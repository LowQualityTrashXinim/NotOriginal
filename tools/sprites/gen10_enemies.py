"""v0.15 enemy sprites (100). Run from tools/sprites: python3 gen10_enemies.py. Sprites face left, like vanilla."""
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gen6_npcs import *  # noqa: F401,F403  (pixel helpers, palettes, humanoid/quad/winged/spirit/crystal)
import gen6_npcs as g

BARK = ramp('2a170c', '4a2c17', '6e4524', '93643a', 'b98a55')
SILK = ramp('140a24', '2e1650', '5a2a90', '9a5ad0', 'd8b0ff')
LEATHER = ramp('2a1608', '4e2c12', '7a4a22', 'a66e3a', 'd09a62')
PRISM = ramp('2a2a34', '505060', '8a8aa0', 'c4c4d8', 'f4f4ff')
CRYSTAL = ramp('3a1a5a', '6a3a9a', 'a06ad8', 'd0a0ff', 'f4e0ff')
ICEC = ramp('0a2a4a', '1a5a8a', '4a9ad0', '9ad8ff', 'f0ffff')
SLIME = ramp('0e2a5a', '1a4a9a', '3a7ade', '7ab4ff', 'cce4ff')
PINKGEL = ramp('4a0a3a', '8a1a6a', 'd04aa8', 'ff8ad8', 'ffd8f4')
FLESH = ramp('2a0610', '5a0e20', '9a2238', 'd04a5a', 'f8909a')
SHADOW = ramp('120a1a', '2a1638', '4a2a5e', '6e4a86', 'a07ab8')
CURSE = ramp('0a1a2a', '1a3a5a', '2a6aa0', '5ab0e8', 'b0f0ff')
BEE = ramp('2a1a04', '6a4a08', 'c09a10', 'f0d040', 'fff0a0')
HONEY = ramp('4a2a04', '8a5a0a', 'd09a1a', 'f4c84a', 'fff0b0')
FUR = ramp('3a2414', '6a4426', 'a06a3e', 'cc9a66', 'f0d0a8')
LIHZ = ramp('2a1404', '5a3010', '8a5a1a', 'c08a2a', 'f0c060')
RAIN = ramp('2a1a4a', '5a3a8a', 'a070d8', 'f0a0ff', 'ffffff')
PIXIE = ramp('5a2a5a', '9a4a9a', 'e07ae0', 'ffb0ff', 'fff0ff')
CULT = ramp('061a1a', '0e3a3a', '1a6a6a', '3aa8a0', 'a0fff0')
VORTEX = ramp('06201e', '0e4a40', '1e8a74', '40d0b0', 'a8fff0')
GRANITE = ramp('0e1020', '1e2240', '30386a', '4a5aa0', '8a9ad8')
MARBLE = ramp('6a6a70', '9a9aa4', 'c8c8d0', 'e8e8f0', 'ffffff')
P = dict(globals())
for k in dir(g):
    if k.isupper() and k not in P: P[k] = getattr(g, k)
RED = hexc('ff4040')

def pal(n):
    v = P[n]
    if isinstance(v, tuple) and v and isinstance(v[0], int):
        return v  # a single colour (outlines)
    p = list(v)
    return p + [p[-1]] * (5 - len(p))

def hum(w, h, i, body, head, out, hood=False):
    return humanoid(w, h, i, pal(body), pal(head), pal(out), hood=hood)

def quadr(w, h, i, r, out, legs):
    return quad(w, h, i, pal(r), pal(out), True, legs)

def wing(w, h, i, body, wg, out):
    return winged(w, h, i, pal(body), pal(wg), pal(out))

def spir(w, h, i, r, out, gl):
    return glow(spirit(w, h, i, pal(r), pal(out)), hexc(gl), 1, 0.35)

def crys(w, h, i, r, out, gl):
    return glow(crystal(w, h, i, pal(r), pal(out)), hexc(gl), 1, 0.3)

def slime(w, h, i, r, out, crown=False):
    img = canvas(w, h)
    sq = 2 if i else 0
    ellipse(img, (2 - sq, 6 + sq, w - 3 + sq, h - 1), with_alpha(pal(r)[3], 220))
    ellipse(img, (5, min(9 + sq, h // 2), w // 2, max(h // 2 + 2, min(9 + sq, h // 2) + 1)), with_alpha(pal(r)[4], 200))
    put(img, w // 2 - 4, h // 2 + 2, DARK)
    put(img, w // 2 + 3, h // 2 + 2, DARK)
    if crown:
        for k in range(3):
            poly(img, [(w // 2 - 6 + k * 5, 6 + sq), (w // 2 - 4 + k * 5, 1 + sq), (w // 2 - 2 + k * 5, 6 + sq)], GOLD[3])
    outline(img, pal(out))
    return img

def turret(w, h, i, r, out):
    img = canvas(w, h)
    rr = pal(r)
    rect(img, (3, h - 9, w - 4, h - 1), rr[1])
    ellipse(img, (5, 4, w - 6, h - 6), rr[3])
    shade_by_light(img, rr, (-1, -1))
    rect(img, (0, h // 2 - 4 - i, w // 2, h // 2 - 1 - i), rr[2])
    ellipse(img, (w // 2 - 3, h // 2 - 5, w // 2 + 3, h // 2 + 1), RED if r in ('BRASS', 'STEEL', 'LIHZ') else rr[4])
    outline(img, pal(out))
    return img

def eel_(w, h, i, r, out):
    img = canvas(w, h)
    rr = pal(r)
    for x in range(4, w - 2):
        y = h / 2 + math.sin(x * 0.3 + i * 1.5) * 3
        for k in range(-3, 4):
            put(img, x, round(y + k), rr[3] if k < 1 else rr[2])
    ellipse(img, (0, h // 2 - 5, 10, h // 2 + 5), rr[3])
    put(img, 3, h // 2 - 2, WHITE)
    outline(img, pal(out))
    return img

def eye_(w, h, i, r, out):
    img = canvas(w, h)
    rr = pal(r)
    ellipse(img, (2, 3 + i, w - 3, h - 4 - i), WHITE)
    ellipse(img, (w // 2 - 7, h // 2 - 7, w // 2 + 7, h // 2 + 7), rr[3])
    ellipse(img, (w // 2 - 3, h // 2 - 3, w // 2 + 3, h // 2 + 3), DARK)
    for k in range(5):
        a = k / 5 * math.tau
        line(img, [(w / 2 + math.cos(a) * (w / 2 - 4), h / 2 + math.sin(a) * (h / 2 - 4)), (w / 2 + math.cos(a) * (w / 2 - 1), h / 2 + math.sin(a) * (h / 2 - 1))], rr[2])
    outline(img, pal(out))
    return img

def drone_(w, h, i, r, out):
    img = canvas(w, h)
    rr = pal(r) if r else MECH
    rect(img, (4, h // 3, w - 5, h - 3), rr[2])
    shade_by_light(img, rr, (-1, -1))
    ellipse(img, (w // 2 - 5, h // 3 + 2, w // 2 + 5, h - 5), RED)
    sw = w // 2 - 2 if i == 0 else w // 4
    line(img, [(w // 2 - sw, 2), (w // 2 + sw, 2)], STEEL[4], 2)
    line(img, [(w // 2, 2), (w // 2, h // 3)], rr[3])
    outline(img, pal(out) if out else BRASS_OUT)
    return img

def meye(w, h, i, r):
    img = eye_(w, h, i, r, 'DARK')
    rect(img, (w // 2 - 2, 0, w // 2 + 2, 4), MECH[3])
    for k in range(3):
        put(img, 4 + k * 3, h // 2 + 6, MECH[4])
    return img

def mquad(w, h, i):
    img = quad(w, h, i, MECH, DARK, True, 4, lambda im, k: [rect(im, (x, 6, x + 3, 9), MECH[4]) for x in range(10, w - 6, 7)])
    put(img, 3, 8, RED)
    return img

def mhum(w, h, i):
    img = humanoid(w, h, i, MECH, STEEL, DARK)
    put(img, w // 2 - 3, 6, RED)
    line(img, [(w // 2 - 6, h // 2), (w // 2 - 14, h // 2 - 2), (w // 2 - 14, h // 2 + 4)], STEEL[4], 2)
    return img

def msaw(w, h, i):
    img = canvas(w, h)
    cx, cy = w / 2, h / 2
    for k in range(10):
        a = k / 10 * math.tau + i * 0.3
        poly(img, [(cx + math.cos(a) * 8, cy + math.sin(a) * 8), (cx + math.cos(a + 0.2) * 13, cy + math.sin(a + 0.2) * 13), (cx + math.cos(a + 0.5) * 8, cy + math.sin(a + 0.5) * 8)], STEEL[3])
    ellipse(img, (cx - 9, cy - 9, cx + 9, cy + 9), STEEL[2])
    ellipse(img, (cx - 3, cy - 3, cx + 3, cy + 3), RED)
    outline(img, DARK)
    return img

def mturret(w, h, i):
    return turret(w, h, i, 'STEEL', 'DARK')

def make(e):
    name, disp, theme, kind, (w, h), frames, mult, members, sp, lore = e
    k = sp[0]
    def frame(i):
        if k == 'hum': return hum(w, h, i, sp[1], sp[2], sp[3], len(sp) > 4 and sp[4])
        if k == 'quad': return quadr(w, h, i, sp[1], sp[2], sp[3])
        if k == 'wing': return wing(w, h, i, sp[1], sp[2], sp[3])
        if k == 'spirit': return spir(w, h, i, sp[1], sp[2], sp[3])
        if k == 'crystal': return crys(w, h, i, sp[1], sp[2], sp[3])
        if k == 'slime': return slime(w, h, i, sp[1], sp[2], len(sp) > 3 and sp[3])
        if k == 'turret': return turret(w, h, i, sp[1], sp[2])
        if k == 'eel': return eel_(w, h, i, sp[1], sp[2])
        if k == 'eye': return eye_(w, h, i, sp[1], sp[2])
        if k == 'drone': return drone_(w, h, i, sp[1], sp[2])
        if k == 'mdrone': return drone_(w, h, i, None, None)
        if k == 'meye': return meye(w, h, i, sp[1])
        if k == 'mquad': return mquad(w, h, i)
        if k == 'mhum': return mhum(w, h, i)
        if k == 'msaw': return msaw(w, h, i)
        if k == 'mturret': return mturret(w, h, i)
        raise ValueError(k)
    return sheet([frame(i) for i in range(frames)])

if __name__ == '__main__':
    from gen10_spec import E
    OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Content', 'NPCs', 'Enemies')
    imgs = []
    for e in E:
        im = make(e)
        im.save(os.path.join(OUT, e[0] + '.png'))
        imgs.append(im)
    from PIL import Image
    sheet_ = Image.new('RGBA', (20 * 52, 5 * 56), (30, 28, 40, 255))
    for n, im in enumerate(imgs):
        fr = im.crop((0, 0, im.width, im.height // [e[5] for e in E][n]))
        sheet_.paste(fr, ((n % 20) * 52 + 2, (n // 20) * 56 + 2), fr)
    sheet_.resize((sheet_.width * 2, sheet_.height * 2), 0).save('/tmp/enemies.png')
    print(len(imgs))
