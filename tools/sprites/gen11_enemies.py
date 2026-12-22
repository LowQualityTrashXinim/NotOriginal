"""v0.16 sprites: 100 enemies and 30 minibosses (specs in gen11_spec.py and gen11_spec_mini.py). Run from tools/sprites."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gen10_enemies import make, glow, hexc
from gen11_spec import E as E2
from gen11_spec_mini import E as E3
from PIL import Image

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Content', 'NPCs', 'Enemies')
shown = []
for e in E2 + E3:
    im = make(e)
    if e in E3:
        im = glow(im, hexc('ffd080'), 1, 0.2)  # minibosses get a faint golden rim
    im.save(os.path.join(OUT, e[0] + '.png'))
    shown.append((im.crop((0, 0, im.width, im.height // e[5]))))
sheet = Image.new('RGBA', (20 * 64, 7 * 70), (30, 28, 40, 255))
for n, fr in enumerate(shown):
    sheet.paste(fr, ((n % 20) * 64 + 2, (n // 20) * 70 + 2), fr)
sheet.resize((sheet.width * 2, sheet.height * 2), 0).save('/tmp/enemies2.png')
print(len(shown))
