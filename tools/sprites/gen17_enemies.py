"""v0.21 sprites: 120 enemies (spec in gen17_spec.py). Run from tools/sprites."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gen10_enemies import make
from gen17_spec import E
from PIL import Image

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Content', 'NPCs', 'Enemies')
shown = []
for e in E:
    im = make(e)
    im.save(os.path.join(OUT, e[0] + '.png'))
    shown.append(im.crop((0, 0, im.width, im.height // e[5])))
sheet = Image.new('RGBA', (20 * 64, 6 * 70), (30, 28, 40, 255))
for n, fr in enumerate(shown):
    sheet.paste(fr, ((n % 20) * 64 + 2, (n // 20) * 70 + 2), fr)
sheet.resize((sheet.width * 2, sheet.height * 2), 0).save('/tmp/enemies17.png')
print(len(shown))
