"""v0.18 sprites: build lines, glyphs, splitters, alchemy, Omen of Trials, Aegis line and the new Empowerments.
Run from the mod root: python3 tools/sprites/gen13_stats.py"""
import math
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(__file__))
from sigils import glyph, shade, outline, sigil, TINT  # noqa: E402

R = 'Content/Items/'
METAL = {1: (176, 112, 70), 2: (196, 140, 230), 3: (240, 200, 90)}
STONE = (120, 118, 132)


def new():
    img = Image.new('RGBA', (26, 26), (0, 0, 0, 0))
    return img, ImageDraw.Draw(img)


def rgba(c, a=255):
    return tuple(c[:3]) + (a,)


def save(img, rel):
    path = R + rel + '.png'
    os.makedirs(os.path.dirname(path), exist_ok=True)
    outline(img).save(path)


# ------------------------------------------------------------------ build lines

def lens(t):
    img, d = new()
    m = METAL[t]
    d.line([(17, 17), (23, 23)], fill=rgba(shade(m, 0.7)), width=3)
    d.ellipse([2, 2, 19, 19], fill=rgba(shade(m, 0.6)))
    d.ellipse([3, 3, 18, 18], fill=rgba(m))
    d.ellipse([5, 5, 16, 16], fill=(150, 200, 230, 255))
    d.ellipse([6, 6, 15, 15], fill=(110, 170, 215, 255))
    d.line([(7, 9), (9, 7)], fill=(240, 250, 255, 255), width=2)
    if t == 3:
        d.point([(13, 13), (14, 12)], fill=(255, 255, 255, 255))
        glyph(d, 'eye', (255, 240, 170, 255), 10, 10)
    return img


def grip(t):
    img, d = new()
    m = METAL[t]
    d.rounded_rectangle([6, 3, 19, 22], 4, fill=(110, 70, 40, 255))
    for y in range(5, 21, 3):
        d.line([(7, y), (18, y + 2)], fill=(150, 100, 60, 255))
    d.rectangle([5, 3, 20, 5], fill=rgba(m))
    d.rectangle([5, 20, 20, 22], fill=rgba(m))
    d.line([(9, 7), (9, 18)], fill=(190, 140, 90, 255))
    return img


def charm(t, icon, tint):
    img, d = new()
    m = METAL[t]
    d.line([(13, 0), (13, 5)], fill=rgba(shade(m, 0.8)))
    d.ellipse([4, 5, 21, 22], fill=rgba(shade(m, 0.6)))
    d.ellipse([5, 6, 20, 21], fill=rgba(m))
    d.ellipse([7, 8, 18, 19], fill=(40, 34, 52, 255))
    glyph(d, icon, rgba(TINT[tint]), 13, 14)
    return img


def token(t, icon, tint):
    img, d = new()
    m = METAL[t]
    d.ellipse([2, 3, 23, 24], fill=rgba(shade(m, 0.5)))
    d.ellipse([3, 2, 22, 21], fill=rgba(shade(m, 0.85)))
    d.ellipse([6, 5, 19, 18], fill=(48, 36, 40, 255))
    glyph(d, icon, rgba(TINT[tint]), 13, 12)
    return img


def thorns(t):
    img, d = new()
    m = METAL[t]
    green = (70, 150, 60)
    for a in range(0, 360, 45):
        r = math.radians(a + 20)
        x, y = 13 + math.cos(r) * 10, 13 + math.sin(r) * 10
        d.polygon([(x, y), (13 + math.cos(r - 0.25) * 7, 13 + math.sin(r - 0.25) * 7), (13 + math.cos(r + 0.25) * 7, 13 + math.sin(r + 0.25) * 7)], fill=(200, 210, 150, 255))
    d.ellipse([4, 4, 21, 21], fill=rgba(shade(green, 0.6)))
    d.ellipse([5, 5, 20, 20], fill=rgba(green))
    d.ellipse([8, 8, 17, 17], fill=(0, 0, 0, 0))
    d.arc([5, 5, 20, 20], 200, 260, fill=rgba(shade(green, 1.4)))
    if t >= 2:
        d.ellipse([11, 2, 15, 6], fill=rgba(m))
    if t == 3:
        d.ellipse([11, 19, 15, 23], fill=(230, 60, 80, 255))
    return img


def veil(t):
    img, d = new()
    c = {1: (200, 210, 235), 2: (170, 160, 230), 3: (230, 230, 255)}[t]
    d.polygon([(13, 1), (22, 10), (21, 24), (17, 21), (13, 25), (9, 21), (5, 24), (4, 10)], fill=rgba(c, 220))
    d.polygon([(13, 4), (19, 11), (18, 20), (13, 17), (8, 20), (7, 11)], fill=rgba(shade(c, 1.15), 200))
    d.ellipse([9, 9, 12, 12], fill=(40, 40, 70, 255))
    d.ellipse([14, 9, 17, 12], fill=(40, 40, 70, 255))
    if t == 3:
        d.point([(10, 10), (15, 10)], fill=(150, 230, 255, 255))
    return img


BUILDS = [
    ('KeenLens', lambda: lens(1)), ('HonedLens', lambda: lens(2)), ('LensOfTheLastCut', lambda: lens(3)),
    ('SteadyGrip', lambda: grip(1)), ('IronGrip', lambda: grip(2)), ('UnwaveringGrip', lambda: grip(3)),
    ('FirstLightCharm', lambda: charm(1, 'sun', 'holy')), ('AmbushSigil', lambda: charm(2, 'arrow', 'star')), ('OvertureCrest', lambda: charm(3, 'star', 'star')),
    ('HeadsmansToken', lambda: token(1, 'skull', 'bone')), ('GallowsBrand', lambda: token(2, 'skull', 'blood')), ('FinalVerdict', lambda: token(3, 'blade', 'blood')),
    ('BriarBand', lambda: thorns(1)), ('ThornmailClasp', lambda: thorns(2)), ('HeartOfTheBramble', lambda: thorns(3)),
    ('WispVeil', lambda: veil(1)), ('PhantomShroud', lambda: veil(2)), ('VeilOfTheUnseen', lambda: veil(3)),
]


# ------------------------------------------------------------------ glyphs and splitters

def tablet(tier, icon, tint):
    img, d = new()
    rim = {0: STONE, 1: (150, 120, 190), 2: (210, 190, 120)}[tier]
    d.rounded_rectangle([3, 2, 22, 23], 4, fill=rgba(shade(rim, 0.6)))
    d.rounded_rectangle([4, 3, 21, 22], 3, fill=rgba(rim))
    d.rounded_rectangle([6, 5, 19, 20], 2, fill=(44, 40, 56, 255))
    glyph(d, icon, rgba(TINT[tint]), 13, 13)
    d.point([(5, 4), (20, 21)], fill=rgba(shade(rim, 1.3)))
    return img


def prism(kind):
    img, d = new()
    c = (150, 220, 255)
    if kind == 'twin':
        for ox in (-4, 4):
            d.polygon([(13 + ox, 3), (18 + ox, 13), (13 + ox, 23), (8 + ox, 13)], fill=rgba(shade(c, 0.9 if ox < 0 else 1.1), 230))
    elif kind == 'fan':
        for k, a in enumerate((-35, 0, 35)):
            r = math.radians(a - 90)
            x, y = 13 + math.cos(r) * 11, 20 + math.sin(r) * 11
            d.line([(13, 20), (x, y)], fill=rgba(shade(c, 0.8 + k * 0.15)), width=3)
        d.ellipse([10, 17, 16, 23], fill=(255, 230, 150, 255))
    else:
        d.polygon([(13, 2), (23, 20), (3, 20)], fill=rgba(c, 230))
        d.polygon([(13, 7), (18, 17), (8, 17)], fill=(230, 245, 255, 230))
        for (x, y) in [(4, 23), (22, 23), (13, 24)]:
            d.point((x, y), fill=(255, 255, 255, 255))
    return img


GLYPHS = [
    ('HelixGlyph', 0, 'swirl', 'water'), ('ReboundGlyph', 0, 'arrow', 'petal'), ('ReturnGlyph', 0, 'arrow', 'leaf'),
    ('SpiralGlyph', 0, 'swirl', 'petal'), ('MineGlyph', 0, 'orb', 'fire'), ('SeekingGlyph', 0, 'eye', 'star'),
    ('ZigzagGlyph', 0, 'bolt', 'electric'), ('TideGlyph', 0, 'drop', 'water'), ('RicochetGlyph', 0, 'spike', 'fire'),
    ('ApexGlyph', 1, 'star', 'brass'), ('GravityGlyph', 1, 'orb', 'void'), ('SurgeGlyph', 1, 'bolt', 'star'),
    ('ShardGlyph', 1, 'gem', 'ice'), ('EchoGlyph', 2, 'swirl', 'lunar'),
]


# ------------------------------------------------------------------ alchemy

def flask(liquid, cork=(150, 110, 70), tall=False):
    img, d = new()
    if tall:
        d.rectangle([10, 1, 15, 4], fill=rgba(cork))
        d.rectangle([10, 5, 15, 9], fill=(200, 220, 235, 200))
        d.rounded_rectangle([6, 9, 19, 24], 4, fill=(200, 220, 235, 200))
        d.rounded_rectangle([7, 13, 18, 23], 3, fill=rgba(liquid))
    else:
        d.rectangle([10, 1, 15, 4], fill=rgba(cork))
        d.rectangle([10, 5, 15, 9], fill=(200, 220, 235, 200))
        d.ellipse([3, 8, 22, 25], fill=(200, 220, 235, 200))
        d.ellipse([4, 12, 21, 24], fill=rgba(liquid))
    d.line([(8, 14), (8, 18)], fill=(255, 255, 255, 220))
    return img


def stone_charm(c, icon, tint):
    img, d = new()
    d.line([(13, 0), (13, 4)], fill=(200, 180, 120, 255))
    d.polygon([(13, 3), (22, 12), (13, 24), (4, 12)], fill=rgba(shade(c, 0.6)))
    d.polygon([(13, 5), (20, 12), (13, 22), (6, 12)], fill=rgba(c))
    glyph(d, icon, rgba(TINT[tint]), 13, 13)
    return img


def censer():
    img, d = new()
    d.line([(13, 0), (13, 6)], fill=(160, 160, 170, 255))
    d.ellipse([5, 6, 20, 22], fill=(90, 70, 110, 255))
    d.rectangle([5, 12, 20, 14], fill=(140, 120, 160, 255))
    for (x, y) in [(8, 9), (12, 8), (16, 9)]:
        d.point((x, y), fill=(140, 230, 90, 255))
    d.ellipse([9, 15, 16, 20], fill=(120, 200, 80, 255))
    return img


ALCHEMY = [
    ('EmberAlembic', lambda: flask((255, 110, 40))), ('RimeAlembic', lambda: flask((140, 210, 255))),
    ('VenomAlembic', lambda: flask((150, 70, 200))), ('BlightAlembic', lambda: flask((180, 230, 60))),
    ('AntidoteVial', lambda: flask((120, 230, 140), tall=True)), ('LongBrewFlask', lambda: flask((240, 160, 220), tall=True)),
    ('SalamanderCharm', lambda: stone_charm((120, 50, 40), 'flame', 'fire')), ('HearthstoneCharm', lambda: stone_charm((90, 110, 140), 'snow', 'ice')),
    ('PlagueCenser', censer),
]


# ------------------------------------------------------------------ trials and aegis

def omen():
    img, d = new()
    d.polygon([(13, 0), (25, 13), (13, 25), (1, 13)], fill=(90, 20, 30, 255))
    d.polygon([(13, 3), (22, 13), (13, 22), (4, 13)], fill=(170, 40, 50, 255))
    d.ellipse([7, 9, 19, 17], fill=(255, 220, 170, 255))
    d.ellipse([10, 10, 16, 16], fill=(200, 30, 40, 255))
    d.ellipse([12, 12, 14, 14], fill=(20, 0, 0, 255))
    return img


def shield(c, gold=False):
    img, d = new()
    d.polygon([(4, 3), (22, 3), (22, 12), (13, 24), (4, 12)], fill=rgba(shade(c, 0.6)))
    d.polygon([(6, 5), (20, 5), (20, 12), (13, 21), (6, 12)], fill=rgba(c))
    d.line([(13, 6), (13, 19)], fill=rgba(shade(c, 1.3)))
    d.line([(7, 10), (19, 10)], fill=rgba(shade(c, 1.3)))
    if gold:
        d.ellipse([10, 7, 16, 13], fill=(255, 230, 120, 255))
    return img


def band():
    img, d = new()
    d.ellipse([3, 6, 22, 21], fill=(100, 110, 130, 255))
    d.ellipse([7, 9, 18, 18], fill=(0, 0, 0, 0))
    d.ellipse([10, 3, 16, 9], fill=(80, 140, 255, 255))
    d.point((12, 5), fill=(220, 240, 255, 255))
    return img


def chalice(liquid, metal):
    img, d = new()
    d.polygon([(4, 3), (21, 3), (18, 12), (7, 12)], fill=rgba(metal))
    d.polygon([(6, 4), (19, 4), (17, 9), (8, 9)], fill=rgba(liquid))
    d.rectangle([11, 12, 14, 19], fill=rgba(shade(metal, 0.8)))
    d.rectangle([7, 19, 18, 22], fill=rgba(metal))
    return img


AEGIS = [
    ('AegisBand', band), ('BrimmingChalice', lambda: chalice((220, 50, 70), (200, 170, 90))),
    ('AegisBulwark', lambda: shield((120, 180, 230))), ('SanguineReliquary', lambda: chalice((170, 20, 50), (230, 200, 120))),
    ('BastionOfTheLastLight', lambda: shield((240, 220, 150), True)),
]

EMPOWER = [
    (1, 'BrimmingHeart', 'heart', 'blood'), (1, 'RazorFocus', 'blade', 'steel'), (1, 'FeatherweightWings', 'wing', 'light'),
    (1, 'MagnetPalm', 'ring', 'steel'), (1, 'BloodTithe', 'drop', 'blood'),
    (2, 'AegisCore', 'shield', 'ice'), (2, 'LingeringPain', 'skull', 'spore'), (2, 'LongGrace', 'clock', 'holy'), (2, 'ReapersToll', 'skull', 'void'),
    (3, 'TwinEcho', 'arrow', 'star'),
]


def main():
    done = []
    for name, fn in BUILDS:
        save(fn(), 'Accessories/Builds/' + name)
        done.append('Accessories/Builds/' + name)
    for name, tier, icon, tint in GLYPHS:
        save(tablet(tier, icon, tint), 'Accessories/Glyphs/' + name)
        done.append('Accessories/Glyphs/' + name)
    for name, kind in [('TwinSplitter', 'twin'), ('FanSplitter', 'fan'), ('ShatterPrism', 'shatter')]:
        save(prism(kind), 'Accessories/Glyphs/' + name)
        done.append('Accessories/Glyphs/' + name)
    for name, fn in ALCHEMY:
        save(fn(), 'Accessories/Alchemy/' + name)
        done.append('Accessories/Alchemy/' + name)
    save(omen(), 'Consumables/OmenOfTrials')
    done.append('Consumables/OmenOfTrials')
    for name, fn in AEGIS:
        save(fn(), 'Accessories/Aegis/' + name)
        done.append('Accessories/Aegis/' + name)
    for tier, name, icon, tint in EMPOWER:
        sigil(tier, icon, tint).save(R + f'Empowerments/Tier{tier}/{name}.png')
        done.append(f'Empowerments/Tier{tier}/{name}')
    sheet = Image.new('RGBA', (12 * 30, (len(done) + 11) // 12 * 30), (34, 32, 44, 255))
    for i, rel in enumerate(done):
        im = Image.open(R + rel + '.png')
        sheet.paste(im, ((i % 12) * 30 + 2, (i // 12) * 30 + 2), im)
    sheet.resize((sheet.width * 3, sheet.height * 3), Image.NEAREST).save('/tmp/gen13.png')
    print(len(done))


if __name__ == '__main__':
    main()
