"""White dust for Common/Effects/DustArt.cs, tinted in game. LightDust: 3 frames of 8x8 in 10x30. CrossDust: 10x10."""
import os
from PIL import Image
OUT = os.path.join(os.path.dirname(__file__), '..', '..', 'Common', 'Effects')
FRAMES = [
    ['........', '...ll...', '..lhhl..', '.lhwwhl.', '.lhwwhl.', '..lhhl..', '...ll...', '........'],
    ['........', '..llll..', '.lhhhhl.', '.lhwwhl.', '.lhwwhl.', '.lhhhhl.', '..llll..', '........'],
    ['........', '...h....', '...hl...', '.hhwwl..', '..lwwhh.', '...lh...', '....h...', '........'],
]
A = {'.': 0, 'l': 110, 'h': 195, 'w': 255}
im = Image.new('RGBA', (10, 30), (255, 255, 255, 0))
for f, rows in enumerate(FRAMES):
    for y, row in enumerate(rows):
        for x, c in enumerate(row):
            im.putpixel((x, f * 10 + y), (255, 255, 255, A[c]))
im.save(os.path.join(OUT, 'LightDust.png'))
im = Image.new('RGBA', (10, 10), (255, 255, 255, 0))
for i in range(10):
    for j in (4, 5):
        a = 255 if 2 <= i <= 7 else 170
        im.putpixel((i, j), (255, 255, 255, a))
        im.putpixel((j, i), (255, 255, 255, a))
im.save(os.path.join(OUT, 'CrossDust.png'))
