"""Echo rune stones (one per tier). The echoed vanilla item is drawn on top in game (ItemEchoRune). Run from the mod root."""
import os, sys
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(__file__))
from sigils import outline, shade  # noqa: E402
from gen16_runes import STONE, RIM, rgba  # noqa: E402

for tier in range(1, 6):
    img = Image.new('RGBA', (26, 26), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    s, r = STONE[tier], RIM[tier]
    d.ellipse([1, 1, 24, 24], fill=rgba(shade(s, 0.55)))
    d.ellipse([2, 2, 23, 23], fill=rgba(s))
    d.ellipse([2, 2, 23, 23], outline=rgba(r))
    d.ellipse([5, 5, 20, 20], fill=rgba(shade(s, 0.7)))
    for a, b in [((12, 1), (13, 3)), ((12, 22), (13, 24)), ((1, 12), (3, 13)), ((22, 12), (24, 13))]:
        d.rectangle([a, b], fill=rgba(r))
    outline(img).save(f'Content/Items/Runes/Echoes/EchoStone{tier}.png')
prev = Image.new('RGBA', (5 * 30, 30), (34, 32, 44, 255))
for t in range(1, 6):
    im = Image.open(f'Content/Items/Runes/Echoes/EchoStone{t}.png')
    prev.alpha_composite(im, ((t - 1) * 30 + 2, 2))
prev.resize((prev.width * 4, prev.height * 4), Image.NEAREST).save('/tmp/gen18.png')
