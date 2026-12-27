"""The elemental weapons of v0.29 (26 five-stars, 33 four-stars) and what they summon. All designs are original, drawn from each kit's theme.
Uses the helpers of gen23 to gen25. Run from the mod root, after gen25_stars.py."""
import json, math, os, sys
sys.path.insert(0, os.path.dirname(__file__))
from PIL import Image
from pixel import canvas, line, outline, poly, put, rect, ellipse  # noqa: E402
from gen25_stars import sword, great, spear, bowed, book, BLADE
from gen24_elements2 import star, arc, shaft
from gen23_elements import M, G, W, OUT, Pen, art, bow, tome, lit, petals, with_a


# ------------------------------------------------------------------ swords
def forgebeat():  # a smith's blade: tuning pegs down the grip, a turntable for a guard, hammered edge
    p = Pen(52); L = p.len; shaft(p, 13, 'rust'); [p.disc(u, 3 * s, 1.4, M['brass']) for u, s in ((4, 1), (7, -1), (10, 1))]; p.poly([(18, -3), (30, -5), (L - 8, -5), (L, 2), (L - 14, 6), (18, 4)], M['sand']); p.line([(22, 4), (L - 13, 5), (L - 2, 2)], W)
    [p.line([(u, -4), (u + 3, 1)], G['stone'][0]) for u in (28, 36, 44, 52)]; p.disc(16, 0, 7, M['obsidian']); p.disc(16, 0, 4, M['brass']); p.gem(16, 0, G['stone'], 1); return p.done()
def voidfin():  # a long fin of dark glass with a cold seam and gill cuts
    p = Pen(56); L = p.len; shaft(p, 13, 'obsidian'); p.poly([(15, -3), (30, -4), (L - 6, -9), (L, -10), (L - 5, 0), (36, 6), (15, 3)], M['violet']); p.poly([(32, 5), (24, 13), (40, 5)], M['obsidian']); p.line([(17, 0), (34, 1), (L - 4, -8)], G['ice'][1], 2)
    [p.line([(u, -4), (u + 2, 0)], OUT) for u in (22, 25, 28)]; [p.poly([(12, 0), (16, 8 * s), (19, 3 * s)], M['ice']) for s in (-1, 1)]; p.gem(14, 0, G['violet'], 2); return p.done()
def twinwyrm():  # a blade split down the middle, bone white and ember dark, on a two-winged guard
    p = Pen(52); L = p.len; shaft(p, 13, 'char'); p.poly([(17, -5), (L - 10, -5), (L, 0), (17, 0)], M['bone']); p.poly([(17, 0), (L, 0), (L - 10, 5), (17, 5)], M['obsidian']); p.line([(19, 0), (L - 4, 0)], G['fire'][1], 2)
    p.poly([(16, -2), (10, -8), (13, -13), (19, -11), (18, -5)], M['bone']); p.poly([(16, 2), (10, 8), (13, 13), (19, 11), (18, 5)], M['obsidian']); p.gem(15, 0, G['fire'], 3); p.disc(0, 0, 2.5, M['blood']); return p.done()
def whitesteed():  # a rider's saber: horseshoe guard, long white plume, moon notch near the tip
    p = Pen(54); L = p.len; p.line([(4, 1), (6, 7), (12, 10), (12, 15)], M['ivory'][3], 3); p.line([(5, 2), (8, 7), (13, 11)], M['ivory'][4], 1); shaft(p, 13, 'plum'); p.poly(BLADE['saber'](17, L, 3), M['ivory']); p.line([(20, 3), (38, 4), (L - 5, -1)], G['stone'][1])
    x, y = p.at(15, 0); arc(p.img, (x - 8, y - 8, x + 8, y + 8), 0, 270, M['gold'][3], 3); p.gem(15, 0, G['stone'], 2); x, y = p.at(L - 14, 0); arc(p.img, (x - 4, y - 4, x + 4, y + 4), 80, 290, G['gold'][2], 2); return p.done()
def swanfoil():  # a thin foil of ice; the guard is one curled wing
    p = Pen(56); L = p.len; shaft(p, 11, 'azure', 1.5); p.poly([(15, -1.8), (L - 5, -1), (L, 0), (L - 5, 1), (15, 1.8)], M['ice']); p.line([(16, 0), (L - 2, 0)], W); [p.poly([(14, 0), (24 - 5 * k, 5 + 2 * k), (20 - 5 * k, 9 + 2 * k), (12 - 2 * k, 4 + k)], M['ivory']) for k in (0, 1, 2)]
    p.poly([(13, 0), (18, -5), (14, -8)], M['azure']); p.gem(14, 0, G['ice'], 2); [p.gem(u, v, G['ice'], 1) for u, v in ((30, 4), (42, -4))]; return p.done()
def banquet():  # a parade sword with a tray-round guard, green sash and a stepped, windblown edge
    p = Pen(54); L = p.len; p.poly([(13, 2), (6, 6), (-1, 13), (7, 14), (15, 8)], M['wind']); shaft(p, 13, 'char'); p.poly([(17, -3), (L - 8, -3), (L, 0), (L - 14, 2), (L - 16, 5), (36, 3), (34, 6), (17, 3)], M['silver']); p.line([(19, -1), (L - 6, -1)], G['wind'][1])
    p.disc(15, 0, 6.5, M['gold']); p.disc(15, 0, 4, M['ivory']); p.gem(15, 0, G['wind'], 2); p.disc(0, 0, 2.5, M['gold']); return p.done()


# ------------------------------------------------------------------ greatswords
def noonfall():  # a slab of basalt with a half sun rising from its guard
    p = Pen(70); L = p.len; shaft(p, 18, 'char', 2.5); p.poly([(22, -7), (L - 14, -10), (L, -3), (L - 8, 9), (22, 8)], M['obsidian']); p.poly([(24, 3), (L - 10, 5), (L - 2, -2), (L - 9, 8), (24, 7)], M['sun'])
    [p.poly([(24, 2.5 * a), (36 - abs(a) * 3, 5.5 * a), (26, 4.5 * a)], M['sun']) for a in (-2.4, -1.4, 1.4, 2.4)]; p.poly([(24, -1), (46, 0), (24, 1)], M['sun']); p.disc(23, 0, 6, M['gold']); p.gem(23, 0, G['fire'], 3); [p.line([(u, -7), (u + 5, -2)], G['fire'][0], 2) for u in (50, 60, 70)]; p.disc(0, 0, 3, M['sun']); return p.done()
def northwind():  # two blades on one spine that part toward the tip, wind running between them
    p = Pen(70); L = p.len; shaft(p, 19, 'azure', 2.5); p.poly([(22, -8), (L - 16, -13), (L - 2, -10), (L - 18, -4), (34, -1), (22, -1)], M['steel']); p.poly([(22, 8), (L - 16, 13), (L - 2, 10), (L - 18, 4), (34, 1), (22, 1)], M['steel']); p.line([(28, 0), (L - 22, 0)], G['wind'][1], 2)
    [p.line([(a, -2), (a + 6, 2)], G['wind'][2]) for a in (44, 56)]; [p.poly([(20, 0), (15, 12 * s), (23, 14 * s), (26, 5 * s)], M['wind']) for s in (-1, 1)]; p.gem(21, 0, G['wind'], 3); p.line([(3, 2), (-1, 9), (5, 12)], M['azure'][3], 2); return p.done()
def windingkey():  # a clockwork key big enough to hit people with
    p = Pen(68); L = p.len; x, y = p.at(9, 0); [arc(p.img, (x + a - 6, y + b - 6, x + a + 6, y + b + 6), 0, 360, M['brass'][3], 3) for a, b in ((-5, -5), (5, 5))]; p.poly([(10, -3), (L - 4, -3), (L, 0), (L - 4, 3), (10, 3)], M['brass']); p.line([(12, -1), (L - 4, -1)], M['brass'][4])
    p.poly([(L - 26, 2), (L - 26, 15), (L - 18, 15), (L - 18, 9), (L - 14, 9), (L - 14, 17), (L - 5, 17), (L - 5, 2)], M['ice']); p.poly([(L - 24, -3), (L - 20, -9), (L - 8, -9), (L - 5, -3)], M['ice']); [p.disc(u, 0, 4, M['steel']) for u in (28, 42)]; [p.gem(u, 0, G['ice'], 1) for u in (28, 42)]; return p.done()
def anchor():  # a broad blade ending in anchor flukes, with a storm-lit chain
    p = Pen(70); L = p.len; x, y = p.at(3, 0); arc(p.img, (x - 6, y - 6, x + 6, y + 6), 0, 360, M['silver'][3], 3); p.poly([(7, -2.5), (22, -2.5), (22, 2.5), (7, 2.5)], M['lapis']); p.poly([(22, -5), (L - 10, -7), (L, 0), (L - 10, 7), (22, 5)], M['steel'])
    [p.poly([(L - 4, 2 * s), (L - 16, 15 * s), (L - 27, 17 * s), (L - 22, 11 * s), (L - 16, 5 * s)], M['lapis']) for s in (-1, 1)]; p.line([(26, 0), (40, -2), (38, 2), (L - 8, 0)], G['volt'][1], 2); p.poly([(19, -11), (23, -11), (23, 11), (19, 11)], M['silver']); p.gem(21, 0, G['volt'], 2); [p.disc(21, 11 * s, 2, M['gold']) for s in (-1, 1)]; return p.done()


# ------------------------------------------------------------------ spears and gauntlets
def skewer():  # a skewer: berries, a slice of ice and a whipped-cream crown before the point
    p = Pen(76); L = p.len; shaft(p, L - 20, 'silver', 1.5); p.poly([(L - 20, -2.5), (L, 0), (L - 20, 2.5)], M['ice']); p.disc(L - 23, 0, 5, M['ivory']); p.disc(L - 31, 0, 4.5, M['rose']); p.poly([(L - 43, -6), (L - 37, -6), (L - 37, 6), (L - 43, 6)], M['ice']); p.disc(L - 48, 0, 4, M['blood']); p.gem(L - 23, 0, G['rose'], 1)
    p.disc(3, 0, 3.5, M['gold']); p.gem(3, 0, G['ink'], 1); [p.line([(u, -2), (u + 3, 2)], M['azure'][3]) for u in (14, 19, 24)]; return p.done()
def stormpole():  # a mop at heart: a head of twisted sparks under a brass collar, broom-square and tidy
    p = Pen(76); L = p.len; shaft(p, L - 24, 'teal', 1.8); [p.poly([(L - 23, v * .5), (L - 10, v * 1.3), (L - 3 - abs(v) * .5, v * 1.5), (L - 12, v * .9 + 1.5)], M['volt']) for v in (-7, 7, -3.5, 3.5)]; p.poly([(L - 22, -2), (L, 0), (L - 22, 2)], M['ivory']); p.poly([(L - 28, -6), (L - 21, -7), (L - 21, 7), (L - 28, 6)], M['brass']); p.gem(L - 24, 0, G['volt'], 2)
    [p.poly([(u, -2.6), (u + 3, -2.6), (u + 3, 2.6), (u, 2.6)], M['brass']) for u in (4, 34)]; p.line([(L - 28, 5), (L - 34, 9), (L - 31, 13)], M['silver'][3], 2); return p.done()
def halberd():  # a graveyard lamp caged between an axe blade and its spike
    p = Pen(78); L = p.len; shaft(p, L - 26, 'obsidian'); p.poly([(L - 12, -2.5), (L, 0), (L - 12, 2.5)], M['silver']); p.poly([(L - 26, 4), (L - 32, 13), (L - 20, 18), (L - 9, 13), (L - 14, 4)], M['steel']); p.line([(L - 31, 13), (L - 20, 17), (L - 10, 13)], W); x, y = map(int, p.at(L - 19, 0)); ellipse(p.img, (x - 6, y - 6, x + 6, y + 6), M['lapis'][1]); ellipse(p.img, (x - 4, y - 4, x + 4, y + 4), G['violet'][1]); star(p.img, x, y, 4, 4, 1.5, W)
    p.poly([(L - 24, -5), (L - 20, -11), (L - 16, -5)], M['obsidian']); [p.disc(u, 0, 2.4, M['silver']) for u in (3, L - 28)]; p.line([(L - 30, -2), (L - 36, -7)], G['violet'][1], 2); return p.done()
def engraver():  # a burin for giants: faceted ice point, a round wooden heel, curls of shaving
    p = Pen(78); L = p.len; p.disc(4, 0, 5, M['wood']); shaft(p, L - 24, 'steel'); p.poly([(7, -3), (14, -3), (14, 3), (7, 3)], M['brass']); p.poly([(L - 26, -4), (L - 10, -5), (L, 2), (L - 14, 5), (L - 26, 4)], M['ice']); p.line([(L - 24, 0), (L - 11, 0), (L - 2, 2)], W); p.poly([(L - 32, -5), (L - 26, -6), (L - 26, 6), (L - 32, 5)], M['blood'])
    [p.line([(u, -2), (u + 4, 2)], M['azure'][3]) for u in (22, 28, 34)]; x, y = p.at(L - 14, 10); arc(p.img, (x - 4, y - 4, x + 4, y + 4), 30, 300, M['ice'][4], 1); p.gem(L - 29, 0, G['ice'], 1); return p.done()
def bullrush():  # a padded gauntlet with two stubby horns and a rosette
    p = Pen(44); L = p.len - 4; p.poly([(0, -7), (11, -8), (11, 8), (0, 7)], M['rose']); p.poly([(9, -9), (14, -10), (14, 10), (9, 9)], M['ivory']); p.poly([(14, -8), (26, -10), (L - 6, -7), (L - 3, 0), (L - 6, 7), (26, 10), (14, 8)], M['violet']); [p.poly([(L - 24, 8 * s), (L - 20, 14 * s), (L - 9, 13 * s), (L - 15, 7 * s)], M['bone']) for s in (-1, 1)]
    x, y = map(int, p.at(23, 0)); petals(p.img, (x, y), 6, 7, .5, [G['volt'][1], G['volt'][2]], .2); ellipse(p.img, (x - 2, y - 2, x + 2, y + 2), G['gold'][1]); p.line([(4, -5), (4, 5)], G['gold'][1]); return p.done()


# ------------------------------------------------------------------ bows
def highrider():  # a revolver's drum for a grip, a rider's two long feathers
    def tips(t): poly(t, [(2, 6), (0, 0), (12, 3), (9, 9)], W); poly(t, [(2, 53), (0, 59), (12, 56), (9, 50)], W)
    def ex(i): ellipse(i, (14, 22, 29, 37), M['iron'][1]); ellipse(i, (15, 23, 28, 36), M['iron'][3]); [ellipse(i, (int(21 + 4 * math.cos(a)) - 1, int(29 + 4 * math.sin(a)) - 1, int(21 + 4 * math.cos(a)) + 1, int(29 + 4 * math.sin(a)) + 1), G['wind'][1] if k % 2 else OUT) for k, a in enumerate(math.tau * j / 6 for j in range(6))]; poly(i, [(14, 12), (26, 6), (22, 15)], M['blood'][3]); poly(i, [(16, 16), (29, 13), (23, 20)], M['wind'][3])
    return bow(M['wood'], G['wind'], tips, M['iron'][1], M['wind'][4], ex)
def fieldbow():  # a walking stick bent into a bow: a pencil, a pressed flower, a chip of amber
    def tips(t): arc(t, (1, 0, 12, 11), 90, 360, W, 3); poly(t, [(2, 52), (10, 50), (6, 59)], W)
    def ex(i): line(i, [(16, 16), (27, 8)], M['gold'][3], 3); put(i, 28, 7, OUT); put(i, 27, 8, M['wood'][4]); petals(i, (20, 43), 5, 6, .5, [M['rose'][4], M['rose'][3]], .3); ellipse(i, (19, 42, 21, 44), G['gold'][1]); poly(i, [(18, 25), (25, 27), (24, 33), (18, 34)], G['stone'][1]); line(i, [(20, 27), (22, 32)], G['stone'][2])
    return bow(M['wood'], G['stone'], tips, M['moss'][2], M['sand'][4], ex)
def crown():  # two frozen branches that close over the grip like a crown
    def tips(t): [poly(t, [(x, f(5)), (x + d, f(0)), (x + 5, f(6))], W) for f in ((lambda y: y), (lambda y: 59 - y)) for x, d in ((1, 0), (6, 4), (11, 8))]
    def ex(i): [poly(i, [(15, y), (x, y - 4), (17, y + 4)], M['ice'][3 + k % 2]) for k, (x, y) in enumerate(((27, 14), (30, 21), (30, 38), (27, 46)))]; star(i, 21, 30, 8, 8, 3, G['ice2'][1]); star(i, 21, 30, 4, 4, 1.5, W)
    return bow(M['ivory'], G['ice2'], tips, M['azure'][1], M['ice'][4], ex)


# ------------------------------------------------------------------ tomes
def psalter():
    def f(i): poly(i, [(17, 7), (25, 15), (22, 28), (12, 28), (9, 15)], M['obsidian'][1]); poly(i, [(17, 7), (17, 28), (9, 15)], M['obsidian'][3]); [(ellipse(i, (x - 3, 14, x + 2, 19), G['ice'][2]), put(i, x, 16, OUT), put(i, x - 1, 17, OUT)) for x in (14, 21)]; poly(i, [(16, 19), (19, 19), (17, 23)], G['gold'][1])
    return tome(M['lapis'], G['ice'], f)
def pillowbook():
    def f(i): i.alpha_composite(lit(34, 38, lambda t: (poly(t, [(8, 21), (25, 18), (27, 27), (10, 30)], W)), M['ivory'])); arc(i, (10, 7, 22, 19), 40, 290, G['gold'][1], 3); [star(i, x, y, 4, 3, 1, G['rose'][2]) for x, y in ((22, 12), (25, 16))]; line(i, [(12, 26), (23, 24)], M['rose'][3])
    return tome(M['rose'], G['wind'], f)
def hymnal():
    def f(i): [(line(i, [(17, 26), (17 + 5 * s, 18), (17 + 9 * s, 9)], M['bone'][4], 2), line(i, [(17 + 5 * s, 18), (17 + 11 * s, 16)], M['bone'][3], 2), line(i, [(17 + 7 * s, 13), (17 + 3 * s, 8)], M['bone'][3], 1)) for s in (-1, 1)]; arc(i, (12, 8, 22, 18), 30, 300, G['gold'][2], 2); ellipse(i, (15, 25, 19, 29), G['grass'][1])
    return tome(M['grass'], G['grass'], f)
def wager():
    def f(i): line(i, [(10, 26), (22, 27), (25, 22), (13, 18), (12, 13), (21, 9)], M['teal'][2], 4); line(i, [(10, 26), (22, 27), (25, 22), (13, 18), (12, 13), (21, 9)], G['grass'][1], 2); poly(i, [(20, 6), (27, 9), (21, 13)], G['grass'][2]); put(i, 23, 9, G['blood'][1]); ellipse(i, (18, 18, 24, 24), M['gold'][3]); put(i, 21, 21, M['gold'][4])
    return tome(M['obsidian'], G['gold'], f)
def lullaby():
    def f(i): ellipse(i, (9, 9, 25, 25), M['azure'][1]); arc(i, (9, 9, 25, 25), 0, 360, M['ivory'][4], 2); [arc(i, (11 - k, 20 + k * 3, 23 + k, 26 + k * 3), 180, 360, M['water'][3 + k % 2], 1) for k in range(3)]; [line(i, [(x, 15), (x + 2, 16), (x + 4, 15)], W) for x in (12, 18)]
    return tome(M['ivory'], G['water'], f)
def stairway():
    def f(i): [rect(i, (9 + k * 4, 26 - k * 4, 25, 29 - k * 4), M['ivory'][2 + k % 3]) for k in range(4)]; star(i, 21, 10, 8, 6, 2.5, G['fire'][1]); star(i, 21, 10, 4, 4, 1.5, W)
    return tome(M['blood'], G['fire'], f)
def songbook():
    def f(i): poly(i, [(8, 20), (13, 17), (18, 20), (26, 17), (26, 30), (8, 30)], M['water'][2]); line(i, [(8, 20), (13, 17), (18, 20), (26, 17)], M['ice'][4], 2); line(i, [(13, 17), (12, 9), (21, 7), (22, 16)], M['ivory'][4], 2); ellipse(i, (9, 15, 14, 19), M['ivory'][4]); poly(i, [(20, 29), (17, 23), (23, 25), (26, 22), (24, 28)], M['teal'][4])
    return tome(M['lapis'], G['ice'], f)
def theorem():
    def f(i): line(i, [(9, 27), (25, 27)], M['ivory'][3]); line(i, [(9, 27), (9, 9)], M['ivory'][3]); line(i, [(10, 25), (15, 23), (19, 18), (23, 9)], G['volt'][1], 2); poly(i, [(12, 9), (17, 9), (14, 14)], G['volt'][2]); [put(i, x, y, W) for x, y in ((15, 23), (19, 18), (23, 10))]
    return tome(M['iron'], G['volt'], f)


FIVE = dict(ForgebeatBlade=forgebeat, HighridersBow=highrider, NoonfallGreatsword=noonfall, ObsidianPsalter=psalter, DrowsyPillowBook=pillowbook, BullrushGauntlets=bullrush, FrostedChefsSkewer=skewer, VoidfinLongsword=voidfin, HousekeepersStormPole=stormpole, MoonhornHymnal=hymnal,
            LampkeepersHalberd=halberd, SerpentsWager=wager, TwinWyrmVow=twinwyrm, NewmoonLullaby=lullaby, WhiteSteedSaber=whitesteed, NorthwindTwinblade=northwind, NaturalistsFieldBow=fieldbow, StairwayOfEmbers=stairway, EngraversLance=engraver, GreatWindingKey=windingkey, SwanIceFoil=swanfoil,
            BanquetBlade=banquet, SongbookUnderIce=songbook, GradientTheorem=theorem, EverwinterCrown=crown, PalaceAnchor=anchor)


def femur():
    p = Pen(48); L = p.len; p.poly([(4, -2), (L - 12, -3), (L - 12, 3), (4, 2)], M['bone']); [p.disc(L - 8, v, 4.2, M['bone']) for v in (-4, 4)]; [p.disc(2, v, 3, M['bone']) for v in (-2.5, 2.5)]; [p.line([(u, -2), (u + 3, 2)], G['red'][1], 2) for u in (10, 14, 18)]; p.line([(24, 1), (L - 12, 1)], M['bone'][4]); return p.done()
def shovel():
    p = Pen(74); L = p.len; p.poly([(0, -6), (4, -6), (4, 6), (0, 6)], M['wood']); shaft(p, L - 20, 'wood'); p.poly([(L - 22, -7), (L - 8, -8), (L, 0), (L - 8, 8), (L - 22, 7)], M['iron']); p.line([(L - 20, 0), (L - 12, -3), (L - 11, 2), (L - 3, 0)], G['volt'][1], 2); p.poly([(L - 25, -3), (L - 20, -3), (L - 20, 3), (L - 25, 3)], M['brass']); return p.done()
def key():
    p = Pen(62); L = p.len; x, y = p.at(6, 0); arc(p.img, (x - 9, y - 9, x + 9, y + 9), 0, 360, M['bone'][3], 4); p.poly([(13, -3), (L, -3), (L, 3), (13, 3)], M['iron']); p.poly([(L - 20, 3), (L - 20, 12), (L - 14, 12), (L - 14, 7), (L - 9, 7), (L - 9, 14), (L - 2, 14), (L - 2, 3)], M['iron']); p.line([(15, -1), (L - 2, -1)], M['iron'][4]); p.disc(15, 0, 4, M['bone']); p.gem(15, 0, G['red'], 2); return p.done()
def lute():
    i = canvas(44, 44); i.alpha_composite(lit(44, 44, lambda t: (ellipse(t, (3, 18, 26, 41), W), poly(t, [(18, 20), (35, 3), (41, 8), (24, 26)], W)), M['wood'])); ellipse(i, (10, 25, 18, 33), OUT); [line(i, [(9 + k * 2, 35 + k), (35 + k * 2, 5 + k)], G['violet'][2]) for k in range(3)]; ellipse(i, (34, 1, 42, 9), M['violet'][3]); return outline(i, OUT)
def horn():
    i = canvas(40, 38); i.alpha_composite(lit(40, 38, lambda t: poly(t, [(2, 6), (16, 2), (20, 14), (30, 22), (38, 21), (30, 32), (16, 30), (7, 20)], W), M['char'])); poly(i, [(2, 6), (16, 2), (17, 7), (4, 11)], M['brass'][3]); line(i, [(9, 17), (20, 14)], M['brass'][3], 2); line(i, [(18, 29), (26, 20)], M['brass'][3], 2); [star(i, x, y, 4, 3, 1, G['fire'][1]) for x, y in ((9, 5), (16, 21))]; return outline(i, OUT)
def lamp():
    i = canvas(30, 40); arc(i, (10, 0, 19, 9), 180, 360, M['bone'][3], 2); i.alpha_composite(lit(30, 40, lambda t: (poly(t, [(4, 13), (25, 13), (20, 6), (9, 6)], W), rect(t, (6, 31, 23, 36), W)), M['char'])); rect(i, (7, 13, 22, 31), M['moss'][1]); ellipse(i, (9, 15, 20, 29), G['grass'][1]); ellipse(i, (12, 19, 17, 26), G['grass'][2]); [line(i, [(x, 13), (x, 31)], M['bone'][3]) for x in (6, 14, 23)]; return outline(i, OUT)


FOUR = dict(PaperAegisBlade=sword('broad', 'paper', 'disc', 'rust', 'wood', 'red', 'rings'), StoutFemur=femur(), CallOfCalm=sword('leaf', 'teal', 'petal', 'ivory', 'moss', 'water', 'line'), Dawnweaver=sword('needle', 'lapis', 'wing', 'silver', 'violet', 'white', 'stars', 4), Emberspring=sword('taper', 'rust', 'hook', 'brass', 'char', 'fire', 'line'),
    ApostatesMoltenEdge=sword('jag', 'char', 'cross', 'blood', 'obsidian', 'fire', 'gems'), FreshBough=sword('leaf', 'moss', 'petal', 'grass', 'wood', 'grass', 'leafy'), Silverglint=sword('straight', 'silver', 'wing', 'silver', 'azure', 'white', 'edge', 2.6, 52),
    ForgefireInsight=great('cleaver', 'iron', 'gear', 'brass', 'wood', 'fire', 'edge'), SkeletonKey=key(), Penance=great('fork', 'steel', 'cross', 'ivory', 'char', 'violet', 'line'), GoldenCadenza=great('leaf', 'gold', 'wing', 'ivory', 'plum', 'gold', 'holes', 6), HomecomingFang=great('jag', 'coral', 'petal', 'gold', 'rust', 'sun', 'line'),
    FiresideTale=spear('needle', 'ivory', 'petal', 'rust', 'wood', 'red', 'tassel'), StormdiggersShovel=shovel(), OfferingStaff=spear('fork', 'gold', 'disc', 'violet', 'char', 'violet', 'gems'), VigilHymn=spear('leaf', 'silver', 'wing', 'lapis', 'lapis', 'white', 'bell'), Rimebreath=spear('jag', 'ice', 'hook', 'azure', 'steel', 'ice', 'line'),
    GarlandedFeathers=bowed('moss', 'rose', 'wing', 'wood', M['ivory'][4], 'flower'), SolitaryRefrain=bowed('violet', 'violet', 'curl', 'char', M['violet'][4], 'moon'), SnareLine=bowed('wood', 'teal', 'hook', 'iron', M['silver'][4], 'chain'), RainbowSnakebow=bowed('coral', 'teal', 'horn', 'grass', M['volt'][4], 'spots'),
    FrostpactBow=bowed('silver', 'ice', 'horn', 'azure', M['ice'][4], 'star'), Jadeview=bowed('wind', 'gold', 'block', 'wood', M['gold'][4], 'sight'), BreezeRefrain=bowed('ivory', 'wind', 'curl', 'wind', M['wind'][4], 'feather'),
    WavecrestWhirl=book('azure', 'water', 'wind'), EmberetchedHorn=horn(), Marrowlight=lamp(), SpindleLute=lute(), Frostdawn=book('steel', 'ice', 'orb'), HeartsongEcho=book('rose', 'violet', 'note'), KingsAtOdds=book('blood', 'gold', 'crown'), HeavyheartedWinter=book('obsidian', 'ice', 'cup'))


# ------------------------------------------------------------------ what they summon
def entities():
    o = {}; ring = lambda i, a, r, c: (c + r * math.cos(a), c + r * math.sin(a))
    i = canvas(48, 48); star(i, 24, 24, 8, 22, 6, with_a(M['ice'][3], 150)); star(i, 24, 24, 4, 20, 4, M['ice'][4]); ellipse(i, (20, 20, 27, 27), W); o['StarField'] = i
    i = canvas(32, 32); ellipse(i, (1, 1, 30, 30), M['obsidian'][1]); [arc(i, (k, k, 31 - k, 31 - k), 0, 360, M['obsidian'][2 + k // 3 % 2], 1) for k in (3, 6, 9)]; arc(i, (4, 4, 27, 27), 200, 250, W, 2); ellipse(i, (10, 10, 21, 21), G['stone'][1]); ellipse(i, (14, 14, 17, 17), OUT); line(i, [(12, 13), (12, 18)], W); o['BeatDisc'] = i
    i = canvas(100, 100); arc(i, (6, 6, 93, 93), 0, 360, M['fire'][2], 4); arc(i, (9, 9, 90, 90), 0, 360, M['fire'][4], 1); [poly(i, [ring(i, a - .13, 42, 50), ring(i, a + .05, 50, 50), ring(i, a + .13, 42, 50)], M['fire'][3]) for a in [math.tau * k / 12 for k in range(12)]]; [ellipse(i, (x - 3, y - 3, x + 3, y + 3), G['sun'][2]) for x, y in [ring(i, math.tau * k / 4, 43, 50) for k in range(4)]]; o['SunRing'] = i
    i = canvas(40, 42); i.alpha_composite(lit(40, 42, lambda t: (ellipse(t, (8, 6, 31, 37), W), poly(t, [(8, 12), (8, 1), (17, 8)], W), poly(t, [(31, 12), (31, 1), (22, 8)], W), poly(t, [(9, 16), (1, 32), (12, 32)], W), poly(t, [(30, 16), (38, 32), (27, 32)], W)), M['lapis'])); [(ellipse(i, (x, 11, x + 9, 20), M['ice'][4]), ellipse(i, (x + 3, 14, x + 6, 17), OUT)) for x in (10, 20)]; poly(i, [(18, 19), (22, 19), (20, 24)], G['gold'][1]); [line(i, [(x, y), (x + 3, y + 2), (x + 6, y)], M['ice'][3]) for x, y in ((13, 26), (20, 26), (16, 31))]; o['FrostOwl'] = i
    i = canvas(50, 34); i.alpha_composite(lit(50, 34, lambda t: (ellipse(t, (4, 7, 36, 28), W), ellipse(t, (28, 6, 44, 21), W), poly(t, [(40, 13), (48, 18), (47, 24), (43, 22), (38, 19)], W), *[rect(t, (x, 24, x + 5, 32), W) for x in (8, 15, 25, 31)]), M['violet'])); i.alpha_composite(lit(50, 34, lambda t: poly(t, [(14, 8), (25, 7), (26, 27), (15, 27)], W), M['ivory'])); ellipse(i, (31, 3, 36, 9), M['violet'][3]); line(i, [(36, 12), (39, 12)], OUT); [star(i, x, y, 4, 3, 1, G['wind'][2]) for x, y in ((10, 14), (44, 5))]; o['DreamTapir'] = i
    i = canvas(22, 22); i.alpha_composite(lit(22, 22, lambda t: ellipse(t, (2, 4, 19, 20), W), M['rose'])); poly(i, [(2, 10), (6, 5), (16, 5), (19, 10), (15, 12), (11, 9), (7, 13)], M['ivory'][4]); star(i, 11, 4, 4, 4, 1.5, G['wind'][1]); o['DreamSnack'] = i
    i = canvas(44, 42); i.alpha_composite(lit(44, 42, lambda t: (rect(t, (6, 20, 37, 32), W), ellipse(t, (8, 30, 17, 39), W), ellipse(t, (26, 30, 35, 39), W)), M['azure'])); [line(i, [(x, 21), (x, 31)], M['ivory'][4], 2) for x in (12, 21, 30)]; i.alpha_composite(lit(44, 42, lambda t: poly(t, [(14, 20), (12, 8), (31, 8), (29, 20)], W), M['ice'])); ellipse(i, (13, 2, 22, 11), M['ivory'][4]); ellipse(i, (21, 2, 30, 11), M['rose'][4]); ellipse(i, (19, 0, 24, 5), G['blood'][1]); [ellipse(i, (x, 33, x + 3, 36), M['gold'][3]) for x in (11, 29)]; o['ParfaitCart'] = i
    i = canvas(34, 34); poly(i, [(17, 0), (22, 10), (33, 14), (24, 20), (20, 33), (13, 23), (1, 20), (11, 12)], M['violet'][2]); poly(i, [(17, 5), (20, 12), (27, 15), (21, 19), (18, 27), (14, 20), (7, 18), (13, 13)], M['obsidian'][0]); star(i, 17, 16, 4, 6, 1.6, G['ice'][1]); o['VoidRift'] = i
    i = canvas(38, 36); [poly(i, [(19, 6), (19 + 17 * s, 1), (19 + 17 * s, 5), (19, 9)], M['silver'][3]) for s in (-1, 1)]; i.alpha_composite(lit(38, 36, lambda t: ellipse(t, (8, 8, 29, 28), W), M['brass'])); rect(i, (12, 14, 25, 20), OUT); [rect(i, (x, 16, x + 2, 18), G['volt'][1]) for x in (14, 21)]; [line(i, [(x, 28), (x + d, 34)], M['volt'][c], 2) for x, d, c in ((13, -2, 2), (17, -1, 3), (21, 1, 3), (25, 2, 2))]; o['DusterDrone'] = i
    i = canvas(64, 64); arc(i, (3, 3, 60, 60), 0, 360, M['grass'][3], 2); petals(i, (32, 32), 6, 25, .25, [M['grass'][2], M['grass'][3]]); arc(i, (18, 18, 45, 45), 30, 300, G['gold'][2], 4); [ellipse(i, (x - 2, y - 2, x + 2, y + 2), G['gold'][1]) for x, y in [ring(i, math.tau * k / 6 + .5, 24, 32) for k in range(6)]]; o['MoonGlade'] = i
    s = canvas(52, 80)
    for r, (m, e, h) in enumerate((('ivory', 'gold', 'rose'), ('obsidian', 'fire', 'blood'))):
        t = lit(52, 40, lambda t: (ellipse(t, (12, 15, 34, 33), W), ellipse(t, (29, 8, 45, 23), W), poly(t, [(42, 13), (50, 17), (43, 22)], W), poly(t, [(14, 26), (2, 34), (6, 22)], W), rect(t, (16, 29, 20, 36), W), rect(t, (27, 29, 31, 36), W)), M[m]); poly(t, [(20, 18), (8, 2), (19, 6), (25, 2), (27, 17)], M[h][3]); line(t, [(20, 17), (11, 4)], M[h][1]); [poly(t, [(x, 9), (x - 4, 1), (x + 3, 8)], M['gold'][3]) for x in (33, 38)]; rect(t, (39, 13, 40, 15), G[e][1]); s.alpha_composite(outline(t, OUT), (0, 40 * r))
    i = canvas(96, 96); [arc(i, (k, k, 95 - k, 95 - k), 20 * k, 20 * k + 300, with_a(M['water'][3 + j % 2], 220 - 30 * j), 3) for j, k in enumerate((3, 14, 25))]; arc(i, (34, 34, 61, 61), 40, 310, G['gold'][2], 4); [star(i, *ring(i, a, 39, 48), 4, 5, 1.6, W) for a in (.4, 2.5, 4.6)]; o['MoonRipple'] = i
    i = canvas(72, 72); ellipse(i, (4, 4, 67, 67), with_a(M['lapis'][2], 120)); ellipse(i, (12, 12, 59, 59), M['ivory'][3]); ellipse(i, (14, 12, 58, 56), M['ivory'][4]); [ellipse(i, (x, y, x + r, y + r), M['ivory'][3]) for x, y, r in ((22, 22, 10), (40, 30, 7), (28, 42, 8), (44, 18, 5))]; arc(i, (4, 4, 67, 67), 0, 360, G['water'][1], 2); o['MoonDomain'] = i
    i = canvas(40, 34); i.alpha_composite(lit(40, 34, lambda t: (ellipse(t, (3, 11, 27, 29), W), ellipse(t, (18, 4, 37, 21), W), *[rect(t, (x, 25, x + 5, 33), W) for x in (6, 13, 20)], poly(t, [(5, 16), (0, 6), (10, 13)], W)), M['stone'])); poly(i, [(20, 8), (17, 18), (24, 14)], M['stone'][1]); [put(i, x, 11, OUT) for x in (29, 30)]; put(i, 29, 12, OUT); rect(i, (35, 12, 37, 14), OUT); poly(i, [(8, 13), (13, 7), (18, 13)], G['stone'][1]); [line(i, [(x, 18), (x + 4, 22)], M['stone'][1]) for x in (10, 18)]; line(i, [(29, 17), (34, 17)], M['stone'][0]); o['PebblePup'] = i
    i = canvas(40, 48); [poly(i, [(20, 24), (20 + 18 * s, 8), (20 + 16 * s, 20), (20 + 11 * s, 28)], M['ivory'][3]) for s in (-1, 1)]; [line(i, [(20 + 5 * s, 22), (20 + 16 * s, 11)], M['ivory'][4]) for s in (-1, 1)]; i.alpha_composite(lit(40, 48, lambda t: (poly(t, [(12, 18), (27, 18), (23, 12), (16, 12)], W), poly(t, [(13, 34), (26, 34), (20, 42)], W)), M['gold'])); rect(i, (13, 18, 26, 34), G['fire'][0]); ellipse(i, (14, 19, 25, 33), G['fire'][1]); ellipse(i, (17, 23, 22, 31), W); arc(i, (13, 0, 26, 7), 0, 360, G['gold'][1], 2); o['SeraphLamp'] = i
    i = canvas(56, 46); i.alpha_composite(lit(56, 46, lambda t: (rect(t, (28, 13, 53, 18), W), rect(t, (28, 21, 50, 25), W), rect(t, (51, 11, 55, 20), W)), M['steel'])); i.alpha_composite(lit(56, 46, lambda t: (ellipse(t, (8, 6, 33, 31), W), poly(t, [(14, 28), (4, 45), (10, 45), (20, 31), (30, 45), (36, 45), (26, 28)], W)), M['brass'])); ellipse(i, (13, 11, 28, 26), M['ivory'][4]); line(i, [(20, 18), (20, 13)], OUT, 2); line(i, [(20, 18), (25, 20)], OUT, 2); [ellipse(i, (x, y, x + 2, y + 2), G['ice'][1]) for x, y in ((40, 14), (46, 14), (40, 22))]; line(i, [(8, 18), (2, 18)], M['brass'][3], 2); ellipse(i, (0, 13, 4, 22), M['brass'][3]); o['ClockTurret'] = i
    i = canvas(40, 50); i.alpha_composite(lit(40, 50, lambda t: (ellipse(t, (15, 2, 25, 13), W), poly(t, [(17, 12), (23, 12), (24, 23), (35, 31), (24, 33), (5, 31), (16, 23)], W), rect(t, (18, 32, 20, 48), W), poly(t, [(21, 31), (31, 41), (28, 43), (20, 34)], W)), M['ice'])); line(i, [(17, 15), (8, 9), (12, 1)], M['ice'][3], 2); line(i, [(23, 15), (32, 9), (28, 1)], M['ice'][3], 2); [line(i, [(20, 25), (x, 31)], W) for x in (9, 16, 25, 31)]; ellipse(i, (14, 1, 18, 5), M['ice'][2]); o['SwanDouble'] = i
    i = canvas(44, 32); i.alpha_composite(lit(44, 32, lambda t: (poly(t, [(2, 14), (14, 13), (26, 9), (38, 1), (43, 5), (43, 27), (38, 31), (26, 22), (14, 18), (2, 18)], W)), M['teal'])); ellipse(i, (36, 3, 43, 28), M['lapis'][1]); [line(i, [(x, 10), (x, 21)], M['gold'][3], 2) for x in (16, 26)]; [arc(i, (30 - k, 10, 36 - k, 20), 300, 420, W, 1) for k in (0, 5)]; o['SirenHorn'] = i
    i = canvas(42, 42); arc(i, (2, 10, 39, 31), 0, 360, M['volt'][3], 2); arc(i, (10, 2, 31, 39), 0, 360, M['volt'][2], 2); i.alpha_composite(lit(42, 42, lambda t: poly(t, [(21, 11), (30, 16), (30, 26), (21, 31), (12, 26), (12, 16)], W), M['iron'])); ellipse(i, (16, 16, 25, 25), G['volt'][1]); ellipse(i, (19, 19, 22, 22), W); o['ProbeCore'] = i
    i = canvas(48, 40); i.alpha_composite(lit(48, 40, lambda t: poly(t, [(6, 34), (2, 13), (13, 23), (16, 5), (24, 19), (32, 5), (35, 23), (45, 13), (41, 34)], W), M['ivory'])); line(i, [(7, 31), (40, 31)], M['ice'][2], 3); [ellipse(i, (x - 2, 29, x + 2, 33), G['ice2'][1]) for x in (13, 24, 35)]; [star(i, x, y, 4, 4, 1.4, G['ice'][2]) for x, y in ((2, 11), (16, 4), (32, 4), (45, 11))]; o['PaleCrown'] = i
    i = canvas(48, 56); arc(i, (17, 0, 30, 13), 0, 360, M['silver'][3], 3); i.alpha_composite(lit(48, 56, lambda t: (rect(t, (21, 11, 26, 48), W), rect(t, (11, 16, 36, 20), W), poly(t, [(21, 54), (8, 48), (2, 34), (0, 38), (1, 28), (10, 34), (7, 35), (13, 44), (21, 47), (26, 47), (34, 44), (40, 35), (37, 34), (46, 28), (47, 38), (45, 34), (39, 48), (26, 54)], W)), M['lapis'])); line(i, [(25, 20), (21, 28), (26, 32), (22, 42)], G['volt'][1], 2); [ellipse(i, (x, 15, x + 5, 21), M['silver'][3]) for x in (8, 34)]; o['StormAnchor'] = i
    o = {k: outline(v, OUT) for k, v in o.items()}; o['TwinWyrm'] = s; return o


# Artifact themes of v0.30: metal or cloth, and gem.
TH3 = {'cloudroad': ('azure', 'sun'), 'kestrel': ('rust', 'teal'), 'gale': ('teal', 'gold'), 'rime': ('obsidian', 'ice2'), 'gossamer': ('silver', 'violet'), 'witch': ('violet', 'gold'), 'hoar': ('lapis', 'ice'), 'hearth': ('sun', 'red'), 'ruby': ('blood', 'white'), 'matins': ('ivory', 'violet'),
       'winter': ('ice', 'ice2'), 'zenith': ('iron', 'white')}


def artifacts():
    out = []
    for k, x in enumerate(json.load(open('tools/sprites/artifacts.json'))):
        if x['theme'] not in TH3: continue
        m, g = M[TH3[x['theme']][0]], G[TH3[x['theme']][1]]
        for p in ('Bloom', 'Plume', 'Hourglass', 'Chalice', 'Crown'): i = art(p, m, g, k); i.save(f"Content/Items/Artifacts/{x['cls']}{p}.png"); out.append(i)
    assert len(out) == 60
    S = Image.new('RGBA', (12 * 32, 5 * 32), (52, 48, 66, 255)); [S.alpha_composite(i, (2 + k // 5 * 32, 2 + k % 5 * 32)) for k, i in enumerate(out)]; S.resize((1536, 640), Image.NEAREST).save('/tmp/art3.png')


def wave():
    """The slash that flies out of a cut: a white crescent, tinted in game. Bright at the front, fading toward the back."""
    w, h = 48, 112; i = canvas(w, h)
    for y in range(h):
        v = (y + .5 - h / 2) / (h / 2); front = 46 - 24 * v * v; back = front - 25 * (1 - v * v) ** .8
        for x in range(w):
            if back <= x + .5 <= front: k = (x + .5 - back) / max(.01, front - back); a = k ** 1.6 * min(1, (front - x) / 1.5 + .35) * min(1, (1 - abs(v)) * 5); a = int(a * 255); i.putpixel((x, y), (255, 255, 255, a))
    return i


def main():
    wave().save('Content/Projectiles/Elements/ArmWave.png'); artifacts()
    out = {k: f() for k, f in FIVE.items()}; assert len(out) == 26 and len(FOUR) == 33
    ent = entities(); assert len(ent) == 21
    for k, v in {**out, **FOUR}.items(): v.save(f'Content/Items/Weapons/Elemental/{k}.png')
    for k, v in ent.items(): v.save(f'Content/Projectiles/Elements/{k}.png')
    print(len(out), len(FOUR), len(ent))
    S = Image.new('RGBA', (820, 640), (52, 48, 66, 255)); x = y = 4; row = 0
    for im in list(out.values()) + list(FOUR.values()) + list(ent.values()):
        if x + im.width > 816: x = 4; y += row + 4; row = 0
        S.alpha_composite(im, (x, y)); x += im.width + 5; row = max(row, im.height)
    S.resize((1640, 1280), Image.NEAREST).save('/tmp/elements3.png'); print(y + row)


if __name__ == '__main__': main()
