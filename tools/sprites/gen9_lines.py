"""v0.9 progression line sprites: keys, cores, Attunements, the twelve line weapons, whip sheets and tag icons.
Run from the mod root: python3 tools/sprites/gen9_lines.py"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from pixel import *  # noqa: F401,F403,E402
from generate import save, gun, buff_icon, STEEL, DARK, GOLD  # noqa: E402
from generate_wave2 import whip_sheet, whip_icon, bow, book, INK  # noqa: E402
from generate_wave3 import EMBER, ICE, EMBER_OUT, ICE_OUT, sparkle, bell_shape  # noqa: E402
from gen6_items import sw, MOSS, BRASS, PETAL, ECLIPSE, CHART, MOSS_OUT, BRASS_OUT, PETAL_OUT, ECLIPSE_OUT, CHART_OUT, gear  # noqa: E402
from gen7_summon import whip_tip  # noqa: E402

L = 'Content/Items/Lines/'
W = 'Content/Items/Weapons/'
SOUND = ramp('4a1e08', '8a3e10', 'd0762a', 'ffb060', 'ffe8c0')
SOUND_OUT = hexc('2a0e02')
INKR = INK[1:]
INK_OUT = hexc('0a0612')
SPORE = ramp('0e2a18', '1e4a2a', '3a8a4a', '78d070', 'd0ffc0')
SPORE_OUT = hexc('06140a')
SEA = ramp('041a2a', '0a3a5a', '1a6a98', '3aa8d0', 'a0e8ff')
SAND = ramp('5a4420', '8a6e3a', 'c0a060', 'e8d090', 'fff0c8')
PAPER = ramp('6a6050', '9a8e78', 'c8bca0', 'e8e0c8', 'fffaf0')
LINE_COLORS = {'Resonant': SOUND, 'Recorded': INKR, 'Wild': SPORE}


def round_item(size, rampc, out):
    img = canvas(size, size)
    ellipse(img, (2, 2, size - 3, size - 3), rampc[2])
    shade_by_light(img, rampc)
    return img, out


# ------------------------------------------------------------------ keys and cores
def tuning_fork():
    img = canvas(24, 24)
    line(img, [(11, 22), (11, 13)], SOUND[2], 2)
    line(img, [(8, 13), (8, 2)], SOUND[3], 2)
    line(img, [(14, 13), (14, 2)], SOUND[3], 2)
    rect(img, (8, 12, 15, 13), SOUND[2])
    for (x, y) in [(4, 4), (19, 6), (3, 9), (20, 11)]:
        put(img, x, y, SOUND[4])
    outline(img, SOUND_OUT)
    return glow(img, SOUND[3], 1, 0.3)


def drowned_hymnal():
    def emblem(img, x, y):
        line(img, [(x - 3, y + 3), (x - 3, y - 4), (x + 3, y - 5), (x + 3, y + 2)], SEA[4])
        put(img, x - 4, y + 3, SEA[4]); put(img, x + 2, y + 2, SEA[4])
    return book(SEA, hexc('d8c070'), emblem, hexc('021018'), 24, 26)


def frozen_echo():
    img = canvas(24, 24)
    for r, c in [(10, ICE[1]), (7, ICE[2]), (4, ICE[4])]:
        for a in range(0, 360, 6):
            put(img, 11.5 + math.cos(math.radians(a)) * r, 11.5 + math.sin(math.radians(a)) * r, c)
    put(img, 11, 11, hexc('ffffff')); put(img, 12, 12, hexc('ffffff'))
    return glow(img, ICE[3], 1, 0.35)


def perfect_pitch():
    img = bell_shape(22, 24, SOUND, SOUND_OUT)
    sparkle(img, 11, 4, hexc('fff4d0'), 2)
    return glow(img, SOUND[4], 1, 0.4)


def mirage_page():
    img = canvas(22, 24)
    poly(img, [(3, 2), (18, 2), (19, 21), (4, 22)], SAND[3])
    for y in (6, 10, 14, 18):
        line(img, [(6, y), (16, y)], SAND[1])
    outline(img, hexc('3a2a10'))
    return glow(img, SAND[4], 1, 0.25)


def annotated_index():
    def emblem(img, x, y):
        for k in range(-4, 5, 2):
            line(img, [(x - 4, y + k), (x + 4, y + k)], INK[4])
        put(img, x + 4, y - 4, hexc('ff6060'))
    return book(INK, hexc('c8a050'), emblem, INK_OUT, 24, 26)


def royal_seal():
    img = canvas(24, 24)
    ellipse(img, (2, 2, 21, 21), hexc('b02020'))
    shade_by_light(img, ramp('4a0808', '7a1010', 'b02020', 'e04848', 'ff9090'))
    poly(img, [(7, 14), (8, 8), (11, 11), (12, 7), (13, 11), (16, 8), (17, 14)], GOLD[3])
    outline(img, hexc('2a0404'))
    return img


def last_page():
    img = canvas(22, 26)
    poly(img, [(2, 2), (19, 2), (19, 23), (2, 23)], PAPER[3])
    for y in (6, 10, 14):
        line(img, [(5, y), (16, y)], INK[3])
    line(img, [(5, 18), (10, 18)], INK[3])
    sparkle(img, 15, 19, hexc('fff4c0'), 2)
    outline(img, INK_OUT)
    return glow(img, hexc('d8c8ff'), 1, 0.35)


def spore_heart():
    img = canvas(22, 22)
    poly(img, [(11, 20), (2, 10), (4, 4), (8, 3), (11, 6), (14, 3), (18, 4), (20, 10)], SPORE[2])
    shade_by_light(img, SPORE)
    for (x, y) in [(7, 8), (14, 9), (10, 13)]:
        put(img, x, y, hexc('90b0ff'))
    outline(img, SPORE_OUT)
    return glow(img, hexc('90b0ff'), 1, 0.3)


def moss_heartstone():
    img = canvas(22, 22)
    ellipse(img, (2, 3, 19, 19), STEEL[1])
    shade_by_light(img, ramp('1a1a20', '3a3a44', '5a5a68', '8a8a98', 'c0c0cc'))
    for x in range(3, 19):
        for y in range(3, 9):
            if get(img, x, y)[3] and (x + y) % 3:
                put(img, x, y, MOSS[3 if (x * y) % 4 else 4])
    outline(img, MOSS_OUT)
    return img


def wild_heart():
    img = canvas(24, 24)
    poly(img, [(12, 22), (2, 10), (4, 3), (9, 2), (12, 6), (15, 2), (20, 3), (22, 10)], ECLIPSE[2])
    shade_by_light(img, ECLIPSE)
    for side in (-1, 1):
        poly(img, [(12, 12), (12 + 9 * side, 6), (12 + 10 * side, 14)], SPORE[3])
    outline(img, ECLIPSE_OUT)
    return glow(img, SPORE[4], 1, 0.4)


def attunement(rampc, emblem):
    img = canvas(28, 28)
    for a in range(0, 360, 4):
        for r in (12, 11):
            put(img, 13.5 + math.cos(math.radians(a)) * r, 13.5 + math.sin(math.radians(a)) * r, rampc[2 if r == 12 else 3])
    ellipse(img, (6, 6, 21, 21), rampc[1])
    shade_by_light(img, rampc)
    emblem(img)
    outline(img, DARK)
    return glow(img, rampc[4], 1, 0.4)


def note_emblem(img):
    line(img, [(15, 9), (15, 17)], hexc('fff0d0'))
    ellipse(img, (11, 16, 15, 19), hexc('fff0d0'))
    line(img, [(15, 9), (18, 11)], hexc('fff0d0'))


def quill_emblem(img):
    line(img, [(10, 18), (17, 9)], hexc('f0e8ff'), 2)
    put(img, 9, 19, INK[5])


def leaf_emblem(img):
    poly(img, [(9, 18), (12, 10), (18, 8), (16, 15)], hexc('d0ffc0'))
    line(img, [(9, 18), (16, 10)], SPORE[2])


# ------------------------------------------------------------------ weapons
def bellringer():
    img = sw(54, SOUND, ramp('2a1608', '4e2c12', '7a4a22', 'a66e3a'), GOLD, SOUND_OUT, 7, SOUND[3])
    b = bell_shape(12, 12, GOLD, SOUND_OUT)
    img.alpha_composite(b, (36, 2))
    return img


def final_chapter():
    def fuller(u):
        return INK[5] if int(u * 10) % 2 else INK[3]
    return sw(60, INKR, ramp('3a2a1a', '5a442a', '7a6040', '9a7a56'), PAPER, INK_OUT, 7, INK[4], fuller)


def mothwing_scythe():
    img = canvas(58, 58)
    line(img, [(6, 54), (40, 8)], ramp('1a1008', '3a2a14', '5a4024', '7a5a34')[2], 3)
    for t in range(0, 40):
        a = math.radians(200 + t * 3.2)
        r = 22 - t * 0.25
        x = 40 + math.cos(a) * r
        y = 18 + math.sin(a) * r * 0.9
        for k in range(3):
            put(img, x - k, y + k, SPORE[3 - (k // 2)])
    poly(img, [(38, 6), (50, 2), (46, 12)], ECLIPSE[3])
    shade_by_light(img, SPORE)
    outline(img, SPORE_OUT)
    return glow(img, SPORE[4], 1, 0.3)


def harmonic_repeater():
    img = gun(54, 22, BRASS, SOUND, BRASS_OUT, 20, double=True)
    g = gear(10, BRASS, BRASS[4], SOUND[3], 7)
    img.alpha_composite(g, (14, 10))
    return img


def redacted_rifle():
    img = gun(62, 22, INKR, PAPER, INK_OUT, 26)
    rect(img, (20, 7, 34, 9), hexc('0a0a0a'))
    return img


def sporestorm_bow():
    img = bow(58, SPORE, hexc('e0ffd0'), SPORE_OUT)
    for y in (10, 28, 46):
        put(img, 4, y, ECLIPSE[3])
    return glow(img, SPORE[4], 1, 0.25)


def score_of_hours():
    def emblem(img, x, y):
        line(img, [(x, y - 5), (x, y + 3)], SOUND[4])
        ellipse(img, (x - 4, y + 2, x, y + 5), SOUND[4])
        line(img, [(x, y - 5), (x + 3, y - 3)], SOUND[4])
    return book(SOUND, GOLD[3], emblem, SOUND_OUT)


def last_edition():
    def emblem(img, x, y):
        line(img, [(x - 3, y + 4), (x + 3, y - 4)], PAPER[4], 2)
        put(img, x - 4, y + 5, INK[5])
    return book(INK, hexc('d0b060'), emblem, INK_OUT)


def overgrowth_codex():
    def emblem(img, x, y):
        poly(img, [(x - 4, y + 4), (x, y - 5), (x + 4, y + 4)], SPORE[3])
        line(img, [(x, y - 4), (x, y + 4)], SPORE[1])
    img = book(ramp('1a1008', '2e1e10', '4a3418', '6a4c24', '8a6a34'), SPORE[3], emblem, SPORE_OUT)
    for x in range(4, 24, 3):
        put(img, x, 2, SPORE[3])
    return img


WHIPS = {
    'MetronomeLash': ('Summon/', BRASS, SOUND, SOUND[4], SOUND_OUT),
    'BookbindersLash': ('Summon/', ramp('2a1a0a', '4a3018', '6a4828', '8a6438', 'aa8450'), INKR, PAPER[4], INK_OUT),
    'MothsilkLash': ('Summon/', ECLIPSE, SPORE, SPORE[4], SPORE_OUT),
}


def main():
    items = {
        'EmberTuningFork': tuning_fork(), 'DrownedHymnal': drowned_hymnal(), 'FrozenEcho': frozen_echo(), 'PerfectPitch': perfect_pitch(),
        'MiragePage': mirage_page(), 'AnnotatedIndex': annotated_index(), 'RoyalSeal': royal_seal(), 'LastPage': last_page(),
        'SporeHeart': spore_heart(), 'MossHeartstone': moss_heartstone(), 'WildHeart': wild_heart(),
        'ResonantAttunement': attunement(SOUND, note_emblem), 'RecordedAttunement': attunement(INKR, quill_emblem),
        'WildAttunement': attunement(SPORE, leaf_emblem),
    }
    for name, img in items.items():
        save(img, L + name)
    weapons = {
        'Melee/Bellringer': bellringer(), 'Melee/FinalChapter': final_chapter(), 'Melee/MothwingScythe': mothwing_scythe(),
        'Ranged/HarmonicRepeater': harmonic_repeater(), 'Ranged/RedactedRifle': redacted_rifle(), 'Ranged/SporestormBow': sporestorm_bow(),
        'Magic/ScoreOfHours': score_of_hours(), 'Magic/LastEdition': last_edition(), 'Magic/OvergrowthCodex': overgrowth_codex(),
    }
    for name, img in weapons.items():
        save(img, W + name)
    for name, (folder, handle, body, tipc, o) in WHIPS.items():
        icon = whip_icon(handle, body, tipc, o)
        save(icon, W + folder + name)
        save(whip_sheet(handle, body, whip_tip(tipc), o), W + folder + name + 'Projectile')
        save(buff_icon(icon), W + folder + name + 'Tag')
    # Annotated: an ink mark
    mark = canvas(20, 20)
    line(mark, [(3, 16), (16, 3)], INK[4], 2)
    line(mark, [(3, 10), (10, 3)], INK[3], 1)
    outline(mark, INK_OUT)
    save(buff_icon(mark), 'Content/Buffs/Annotated')


if __name__ == '__main__':
    main()
