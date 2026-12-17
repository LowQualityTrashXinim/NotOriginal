"""Builds a contact sheet of every generated sprite: python3 tools/sprites/preview.py out.png [filter]"""
import glob, os, sys
from PIL import Image, ImageDraw
root = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
flt = sys.argv[2] if len(sys.argv) > 2 else ''
files = sorted(f for f in glob.glob(os.path.join(root, 'Content', '**', '*.png'), recursive=True) if flt in f)
scale = int(sys.argv[3]) if len(sys.argv) > 3 else 3
cells = []
for f in files:
    im = Image.open(f).convert('RGBA')
    if im.height > 140:  # sheets: show first frame(s) only
        im = im.crop((0, 0, im.width, min(im.height, 140)))
    cells.append((os.path.basename(f)[:-4], im.resize((im.width * scale, im.height * scale), Image.NEAREST)))
W = 1500
x = y = 0; rowh = 0; pos = []
for name, im in cells:
    w = max(im.width, 110)
    if x + w > W:
        x = 0; y += rowh + 16; rowh = 0
    pos.append((x, y)); x += w + 10; rowh = max(rowh, im.height)
out = Image.new('RGBA', (W, y + rowh + 20), (70, 78, 100, 255))
d = ImageDraw.Draw(out)
for (name, im), (px, py) in zip(cells, pos):
    out.alpha_composite(im, (px, py + 12)); d.text((px, py), name[:18], fill=(255, 255, 255, 255))
out.save(sys.argv[1])
