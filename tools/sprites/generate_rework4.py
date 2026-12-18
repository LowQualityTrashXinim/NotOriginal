"""Weapon rework, batch 4: the one new sprite (Sap Flinger's puddle). Run: python3 tools/sprites/generate_rework4.py"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from generate import save  # noqa: E402
from pixel import canvas, put, hexc, with_alpha, outline  # noqa: E402

SAP = [hexc('6a3a0a'), hexc('a8661a'), hexc('d8962e'), hexc('f4c25a'), hexc('ffe6a0')]


def sap_puddle():
    img = canvas(70, 12)
    for x in range(70):
        # A lumpy top edge: thick in the middle, thin at the ends.
        h = 3 + 6 * math.sin(math.pi * x / 69) ** 0.6 + math.sin(x * 0.7) * 1.2
        for y in range(12 - int(h), 12):
            depth = (y - (12 - h)) / max(1, h)
            put(img, x, y, with_alpha(SAP[3] if depth < 0.25 else SAP[2] if depth < 0.7 else SAP[1], 235))
    for (x, y) in [(16, 6), (33, 4), (50, 6)]:
        put(img, x, y, SAP[4])
        put(img, x + 1, y, SAP[4])
    outline(img, SAP[0])
    return img


if __name__ == '__main__':
    save(sap_puddle(), 'Content/Projectiles/Friendly/SapPuddle')
    print('rework batch 4 sprite written')
