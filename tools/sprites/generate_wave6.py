"""
Wave 6 textures: 10 bosses, 40 enemies, 50 weapons, 40 accessories, 20 potions, and their
projectiles, buffs, bags, summons, materials and trophies.
Run:  python3 tools/sprites/generate_wave6.py
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from generate import save, trophy_item  # noqa: E402
from gen6_npcs import *  # noqa: F401,F403,E402

W = 'Content/Items/Weapons/'
ACC = 'Content/Items/Accessories/'
CON = 'Content/Items/Consumables/'
MAT = 'Content/Items/Materials/'
BUFF = 'Content/Buffs/'
FP = 'Content/Projectiles/Friendly/'
HP = 'Content/Projectiles/Hostile/'


# ------------------------------------------------------------------ small glyphs for buff icons
def g_heart(c):
    def d(img):
        ellipse(img, (8, 9, 16, 17), c)
        ellipse(img, (15, 9, 23, 17), c)
        poly(img, [(8, 14), (23, 14), (15, 24)], c)
    return d


def g_bolt(c):
    return lambda img: poly(img, [(18, 6), (10, 17), (15, 17), (12, 26), (22, 13), (16, 13)], c)


def g_star(c):
    def d(img):
        pts = []
        for i in range(10):
            a = -math.pi / 2 + i * math.pi / 5
            r = 10 if i % 2 == 0 else 4
            pts.append((15.5 + math.cos(a) * r, 16 + math.sin(a) * r))
        poly(img, pts, c)
    return d


def g_ring(c, r=8):
    def d(img):
        for rr in (r, r - 1):
            for a in range(0, 360, 4):
                put(img, round(15.5 + math.cos(math.radians(a)) * rr), round(15.5 + math.sin(math.radians(a)) * rr), c)
    return d


def g_rings(c):
    def d(img):
        g_ring(c, 10)(img)
        g_ring(c, 5)(img)
    return d


def g_coin(c):
    def d(img):
        ellipse(img, (8, 8, 23, 23), c)
        rect(img, (14, 11, 17, 20), DARK)
    return d


def g_drop(c):
    def d(img):
        poly(img, [(15, 5), (21, 16), (10, 16)], c)
        ellipse(img, (9, 12, 22, 25), c)
    return d


def g_flake(c):
    def d(img):
        for i in range(3):
            a = i * math.pi / 3
            line(img, [(15.5 - math.cos(a) * 10, 15.5 - math.sin(a) * 10), (15.5 + math.cos(a) * 10, 15.5 + math.sin(a) * 10)], c, 2)
    return d


def g_shield(c):
    return lambda img: poly(img, [(8, 7), (23, 7), (23, 16), (15, 25), (8, 16)], c)


def g_arrow(c):
    def d(img):
        line(img, [(7, 24), (22, 9)], c, 2)
        poly(img, [(24, 7), (16, 9), (22, 15)], c)
    return d


def g_skull(c):
    def d(img):
        ellipse(img, (8, 6, 23, 20), c)
        rect(img, (11, 19, 20, 24), c)
        ellipse(img, (10, 11, 14, 15), DARK)
        ellipse(img, (17, 11, 21, 15), DARK)
    return d


def g_sun(c):
    def d(img):
        ellipse(img, (10, 10, 21, 21), c)
        for i in range(8):
            a = i * math.pi / 4
            line(img, [(15.5 + math.cos(a) * 8, 15.5 + math.sin(a) * 8), (15.5 + math.cos(a) * 12, 15.5 + math.sin(a) * 12)], c)
    return d


def g_pick(c):
    def d(img):
        line(img, [(8, 24), (20, 12)], WOOD[3], 2)
        for t in range(14):
            a = math.pi * 0.25 + (t / 13 - 0.5) * 1.8
            put(img, round(18 + math.cos(a + math.pi) * 8), round(14 - math.sin(a + math.pi) * 8), c)
    return d


def g_cloud(c):
    def d(img):
        for (x, y, r) in [(11, 14, 5), (17, 11, 6), (22, 15, 4)]:
            ellipse(img, (x - r, y - r, x + r, y + r), c)
        poly(img, [(15, 18), (11, 25), (14, 25), (12, 29), (19, 21), (15, 21)], hexc('fff070'))
    return d


def g_fish(c):
    def d(img):
        ellipse(img, (7, 11, 21, 20), c)
        poly(img, [(20, 15), (26, 10), (26, 21)], c)
        put(img, 10, 14, DARK)
    return d


def g_swap(c):
    def d(img):
        line(img, [(7, 11), (22, 11)], c, 2)
        poly(img, [(24, 11), (19, 7), (19, 15)], c)
        line(img, [(9, 20), (24, 20)], c, 2)
        poly(img, [(7, 20), (12, 16), (12, 24)], c)
    return d


def g_hourglass(c):
    def d(img):
        poly(img, [(9, 6), (22, 6), (15, 15)], c)
        poly(img, [(9, 25), (22, 25), (15, 16)], c)
    return d


def g_spikes(c):
    def d(img):
        for x in range(6, 26, 5):
            poly(img, [(x, 24), (x + 2, 8), (x + 4, 24)], c)
    return d


def g_wind(c):
    def d(img):
        for y, l in ((10, 18), (16, 22), (22, 14)):
            line(img, [(6, y), (6 + l, y)], c)
            put(img, 6 + l + 1, y - 1, c)
    return d


def g_bomb(c):
    def d(img):
        ellipse(img, (7, 10, 22, 25), c)
        line(img, [(18, 11), (22, 6)], WOOD[3])
        put(img, 23, 5, hexc('ffd860'))
        put(img, 24, 4, hexc('fff4c0'))
    return d


def g_eye(c):
    def d(img):
        ellipse(img, (6, 11, 25, 21), c)
        ellipse(img, (12, 12, 19, 20), DARK)
    return d


def g_fangs(c):
    def d(img):
        poly(img, [(8, 8), (14, 8), (11, 22)], c)
        poly(img, [(17, 8), (23, 8), (20, 22)], c)
    return d


def g_pinata(c):
    def d(img):
        for i, col in enumerate((hexc('ff6a8a'), hexc('ffd860'), hexc('6ad0ff'), hexc('8ef25a'))):
            rect(img, (8, 8 + i * 4, 22, 11 + i * 4), col)
        rect(img, (21, 6, 24, 10), c)
    return d


# name: (liquid light, liquid dark, background ramp, glyph, glyph colour)
POTIONS = {
    'Kindred': ('ffb0c8', 'e05880', PINK, g_heart, 'ffe0ea'),
    'Static': ('fff6a0', 'e0c020', GOLD, g_bolt, 'fff6a0'),
    'Pinata': ('ffd0f0', 'e070c0', PINK, g_pinata, 'f0d070'),
    'LastBreath': ('d0e8ff', '6a8ab8', MIRROR, g_skull, 'f4f8ff'),
    'Gambler': ('fff0a0', 'c09a30', GOLD, g_coin, 'fff0a0'),
    'Vampire': ('ff8a8a', '901818', BLOOD, g_fangs, 'ffffff'),
    'ChillAura': ('e0f8ff', '58a8e0', ICE, g_flake, 'ffffff'),
    'Guard': ('d8e0f6', '5e6c92', KNIGHT, g_shield, 'd8e0f6'),
    'Homing': ('ffb0a0', 'd05030', CORAL, g_arrow, 'ffe0d0'),
    'Bloodlust': ('ff6060', '700a10', BLOOD, g_drop, 'ff9a8a'),
    'Prospector': ('f0d8a0', '8a6030', LOAM, g_pick, 'c8c8d0'),
    'Lumina': ('fffcd0', 'f0c040', SUN, g_sun, 'fff6c0'),
    'Stormcall': ('c0d0ff', '4060c0', NIGHT, g_cloud, 'c8d0e8'),
    'AnglersLuck': ('a0f0f0', '1f7f9a', SEA, g_fish, 'e0ffff'),
    'Rebound': ('c0ffc0', '3a9a2a', CHLORO, g_swap, 'e8ffd0'),
    'Echo': ('e0d0ff', '6a50c0', ECHO, g_rings, 'efe8ff'),
    'Quickdraw': ('fae29a', 'a8742a', BRASS, g_hourglass, 'fff4c0'),
    'Spite': ('d0b0ff', '4a2a80', ECLIPSE, g_spikes, 'e8d8ff'),
    'Gale': ('e8fff8', '6ac0a8', WISP, g_wind, 'ffffff'),
    'Fuse': ('ffc080', 'c05010', EMBER, g_bomb, '2a2a2a'),
}


def potion_icon(light, dark):
    return potion((hexc(light), hexc(dark)))


def potions():
    for name, (lt, dk, bg, glyph, gc) in POTIONS.items():
        save(potion_icon(lt, dk), CON + name + 'Potion')
        save(symbol_buff(bg, glyph(hexc(gc)), DARK), BUFF + name + 'Buff')


# ------------------------------------------------------------------ materials
def material(shape, r, out, glow_c=None, accent=None):
    img = canvas(22, 22)
    if shape == 'hide':
        poly(img, [(3, 5), (10, 2), (19, 4), (20, 13), (14, 20), (4, 17)], r[3])
    elif shape == 'wax':
        ellipse(img, (3, 8, 18, 20), r[3])
        poly(img, [(9, 8), (11, 1), (13, 8)], r[4])
    elif shape == 'shard':
        poly(img, [(11, 1), (18, 10), (11, 21), (4, 10)], r[3])
    elif shape == 'ingot':
        poly(img, [(2, 14), (7, 7), (20, 7), (16, 14)], r[3])
        rect(img, (2, 14, 16, 18), r[2])
    elif shape == 'orb':
        ellipse(img, (3, 3, 18, 18), r[3])
    elif shape == 'cloth':
        poly(img, [(2, 4), (19, 2), (17, 19), (4, 17)], r[3])
    elif shape == 'scroll':
        rect(img, (5, 3, 16, 18), r[3])
        rect(img, (3, 2, 18, 4), r[2])
        rect(img, (3, 17, 18, 19), r[2])
    shade_by_light(img, r, (-1, -1))
    if accent:
        accent(img)
    outline(img, out)
    return glow(img, glow_c, 1, 0.35) if glow_c else img


def materials():
    save(material('hide', LOAM, LOAM_OUT, accent=lambda im: [put(im, x, y, LOAM[1]) for (x, y) in [(8, 8), (13, 12), (10, 15)]]), MAT + 'Loamhide')
    save(material('wax', WISP, WISP_OUT, hexc('6ae6c8')), MAT + 'WispWax')
    save(material('hide', MOSS, MOSS_OUT, accent=lambda im: [put(im, x, y, BONE[4]) for (x, y) in [(7, 6), (14, 9), (9, 14)]]), MAT + 'Thornhide')
    save(material('shard', KNIGHT, KNIGHT_OUT, hexc('bca8ff')), MAT + 'ValorShard')
    save(material('ingot', BRASS, BRASS_OUT), MAT + 'CogAlloy')
    save(material('orb', PETAL, PETAL_OUT, hexc('f494c0'), lambda im: ellipse(im, (8, 8, 13, 13), BLOOD[3])), MAT + 'BloomCore')
    save(material('ingot', GILT, GILT_OUT, hexc('f0d050')), MAT + 'PharaohsGilt')
    save(material('cloth', ECLIPSE, ECLIPSE_OUT, hexc('d8b0ff'), lambda im: line(im, [(4, 16), (17, 4)], SUN[3])), MAT + 'PenumbralSilk')
    save(material('scroll', PARCH, CHART_OUT, accent=lambda im: (line(im, [(7, 7), (14, 14)], CHART[3]), put(im, 13, 7, BLOOD[3]))), MAT + 'StarchartVellum')
    gs = material('shard', HOLY, HOLY_OUT, hexc('ffffff'))
    sparkle(gs, 11, 10, WHITE, 3)
    save(gs, MAT + 'Godspark')


# ------------------------------------------------------------------ summons & bags
def summons():
    lure = canvas(24, 26)
    line(lure, [(12, 0), (12, 8)], STEEL[3])
    for t in range(14):
        put(lure, round(12 + math.sin(t * 0.7) * 3), 8 + t, PINK[2])
        put(lure, round(13 + math.sin(t * 0.7) * 3), 8 + t, PINK[3])
    for a in range(200, 360, 10):
        put(lure, round(12 + math.cos(math.radians(a)) * 4), round(22 + math.sin(math.radians(a)) * -4), STEEL[4])
    outline(lure, DARK)
    save(lure, CON + 'WrigglingLure')

    unlit = wisp_lantern()
    save(desaturate(unlit), CON + 'UnlitLantern')

    eff = canvas(24, 30)
    rect(eff, (8, 10, 16, 26), STRAW[2])
    ellipse(eff, (6, 2, 18, 13), STRAW[3])
    line(eff, [(3, 14), (21, 14)], STRAW[2], 2)
    shade_by_light(eff, STRAW, (-1, -1))
    for (x, y) in [(8, 4), (15, 8), (10, 20), (14, 16)]:
        ellipse(eff, (x - 2, y - 1, x + 2, y + 1), MOSS[3])
    outline(eff, MOSS_OUT)
    save(eff, CON + 'MossyEffigy')

    gl = canvas(26, 26)
    poly(gl, [(5, 10), (17, 6), (22, 12), (20, 23), (7, 23)], KNIGHT[3])
    for k in range(4):
        rect(gl, (6 + k * 4, 3 + (k % 2), 8 + k * 4, 10), KNIGHT[4])
    shade_by_light(gl, KNIGHT, (-1, -1))
    rect(gl, (6, 21, 21, 24), GOLD[2])
    outline(gl, KNIGHT_OUT)
    save(gl, CON + 'DuelistsGauntlet')

    key = canvas(28, 28)
    line(key, [(6, 22), (20, 8)], BRASS[3], 2)
    for a in range(0, 360, 6):
        for r in (5, 6):
            put(key, round(21 + math.cos(math.radians(a)) * r), round(7 + math.sin(math.radians(a)) * r), BRASS[3])
    rect(key, (4, 19, 8, 25), BRASS[2])
    outline(key, BRASS_OUT)
    save(key, CON + 'WindingKey')

    wb = canvas(24, 28)
    line(wb, [(12, 27), (12, 12)], hexc('5a4a30'), 2)
    for i in range(5):
        a = i / 5 * math.tau
        ellipse(wb, (12 + math.cos(a) * 5 - 3, 9 + math.sin(a) * 5 - 3, 12 + math.cos(a) * 5 + 3, 9 + math.sin(a) * 5 + 3), hexc('8a5a6a'))
    ellipse(wb, (10, 7, 14, 11), hexc('5a3a2a'))
    outline(wb, PETAL_OUT)
    save(wb, CON + 'WitheredBloom')

    save(sovereigns_cartouche(), CON + 'CartoucheOfKings')

    sg = canvas(26, 26)
    rect(sg, (3, 3, 22, 22), with_alpha(ECLIPSE[1], 220))
    ellipse(sg, (8, 8, 17, 17), SUN[3])
    ellipse(sg, (11, 7, 19, 15), with_alpha(ECLIPSE[0], 255))
    rect(sg, (3, 3, 22, 4), GOLD[2])
    outline(sg, ECLIPSE_OUT)
    save(sg, CON + 'SmokedGlass')

    mp = canvas(28, 24)
    poly(mp, [(2, 4), (10, 2), (18, 4), (26, 2), (26, 21), (18, 23), (10, 21), (2, 23)], PARCH[3])
    for x in (10, 18):
        line(mp, [(x, 2), (x, 22)], PARCH[2])
    line(mp, [(5, 18), (9, 12), (14, 15), (20, 7)], BLOOD[2])
    poly(mp, [(20, 5), (23, 7), (20, 9), (17, 7)], BLOOD[3])
    outline(mp, CHART_OUT)
    save(mp, CON + 'UnchartedMap')

    pr = canvas(24, 30)
    poly(pr, [(4, 4), (20, 4), (20, 26), (12, 22), (4, 26)], HOLY[3])
    shade_by_light(pr, HOLY, (-1, -1))
    for y in (9, 13, 17):
        line(pr, [(7, y), (17, y)], HOLY[1])
    rect(pr, (11, 0, 13, 6), GOLD[3])
    rect(pr, (9, 2, 15, 3), GOLD[3])
    outline(pr, HOLY_OUT)
    save(glow(pr, hexc('fff4d0'), 1, 0.35), CON + 'UnansweredPrayer')


STRAW = ramp('3a2a10', '6a5020', 'a08040', 'd0b070', 'f0dca8')


def desaturate(img):
    out = img.copy()
    px = out.load()
    for y in range(out.height):
        for x in range(out.width):
            r, g, b, a = px[x, y]
            l = int(0.3 * r + 0.5 * g + 0.2 * b) * 3 // 4
            px[x, y] = (l, l, l + 6 if l < 250 else l, a)
    return out


BAGS = {
    'Burrowmother': (LOAM, PINK[2], PINK[3], LOAM_OUT),
    'Lanternkeeper': (STONE, GOLD[2], WISP[4], WISP_OUT),
    'Colossus': (MOSS, WOOD[3], LIFE[1], MOSS_OUT),
    'Mirrin': (KNIGHT, GOLD[2], ECHO[4], KNIGHT_OUT),
    'Clockwork': (BRASS, STEEL[3], hexc('ff6060'), BRASS_OUT),
    'Heartbloom': (PETAL, CHLORO[3], BLOOD[3], PETAL_OUT),
    'Sovereign': (GILT, TURQ[3], TURQ[4], GILT_OUT),
    'Penumbra': (ECLIPSE, SUN[3], SUN[4], ECLIPSE_OUT),
    'Cartographer': (CHART, GOLD[2], BLOOD[3], CHART_OUT),
    'Unwritten': (HOLY, GOLD[3], VOID[3], HOLY_OUT),
}


# ------------------------------------------------------------------ weapons
def weapons():
    melee = dict(Clawpick=clawpick, Wickblade=wickblade, Mossmaul=mossmaul, Riposte=riposte, Gearsaw=gearsaw,
                 Petalstorm=petalstorm, KhopeshOfKings=khopesh_kings, UmbraEdge=umbra_edge, Meridian=meridian,
                 Apotheosis=apotheosis, ShamblersClub=shamblers_club, EchoKnightsBlade=echo_knight_blade)
    ranged = dict(PebbleShotsling=pebble_shotsling, WispfireBow=wispfire_bow, Thornspitter=thornspitter,
                  DuelistsLongbow=duelists_longbow, Escapement=escapement, PollenCannon=pollen_cannon,
                  SunbargeBow=sunbarge_bow, CoronaRifle=corona_rifle, SextantGun=sextant_gun, LastRites=last_rites,
                  JackalFangs=jackal_fangs, HollowLongbow=hollow_longbow)
    magic = dict(GeodeWand=geode_wand, WispLantern=wisp_lantern, WildgrowthTome=wildgrowth_tome, FeintTome=feint_tome,
                 ChronoSpark=chrono_spark, BloomheartStaff=bloomheart_staff, BookOfTheDead=book_of_dead,
                 DuskflareTome=duskflare_tome, AtlasOfElsewhere=atlas_elsewhere, ScriptureOfSilence=scripture,
                 TwigsnapWand=twigsnap_wand, PhantomQuill=phantom_quill, Sunstaff=sunstaff)
    summon = dict(BurrowlingStaff=burrowling_staff, KeepersCenser=keepers_censer, MosslingStaff=mossling_staff,
                  SquiresBanner=squires_banner, ClockworkSentryRod=clockwork_rod, PodStaff=pod_staff,
                  CanopicStaff=canopic_staff, MothlightStaff=mothlight_staff, CompassRoseStaff=compass_rose_staff,
                  ChoirOfTheForsaken=choir_staff, Wraithbell=wraithbell, DroneRemote=drone_remote)
    for folder, table in (('Melee', melee), ('Ranged', ranged), ('Magic', magic), ('Summon', summon)):
        for name, fn in table.items():
            save(fn(), W + folder + '/' + name + '')
    shade_handle = ramp('08040e', '1a0e2e', '3a1e60', '6a3aa0', 'a070e0')
    save(whip_icon(shade_handle, MIRROR, MIRROR[4], VOID_OUT), W + 'Summon/ShadeWhip')
    save(whip_sheet(shade_handle, MIRROR, shade_whip_tip, VOID_OUT), FP + 'ShadeWhipProjectile')


# ------------------------------------------------------------------ accessories
def accessories():
    A = dict(HeartwoodSeed=heartwood_seed, SporeSac=spore_sac, MatriarchsVeil=matriarchs_veil, CrackedBell=cracked_bell,
             SirensHeart=sirens_heart, PrismCore=prism_core, FrozenHeart=frozen_heart, AnnotatedCodex=annotated_codex,
             HeraldsFeather=heralds_feather, HollowMirror=hollow_mirror, FirstPage=first_page, LoamHeart=loam_heart,
             KeepersWick=keepers_wick, ColossusBark=colossus_bark, RiposteCharm=riposte_charm, Mainspring=mainspring,
             BloomSeed=bloom_seed, SovereignsCartouche=sovereigns_cartouche, EclipseScale=eclipse_scale,
             CartographersCompass=cartographers_compass, HaloOfTheForsaken=halo_forsaken)
    # upgrades: a framed medallion of one of their parts
    A.update(
        PyromancersKit=lambda: upgrade(cracked_bell, EMBER, EMBER_OUT, hexc('ff8030')),
        LivingEcosystem=lambda: upgrade(heartwood_seed, LEAF, MOSS_OUT, hexc('8ef25a')),
        CarillonOfRest=lambda: upgrade(lambda: wraithbell(), WISP, WISP_OUT, hexc('c8fff0')),
        CometStompers=lambda: upgrade(heralds_feather, STAR, STAR_OUT, hexc('ffe9a0')),
        WardensChains=lambda: upgrade(lambda: gear(26, STEEL, DARK, STEEL[1], 8), STEEL, DARK, hexc('c8d0de')),
        ReapersLedger=lambda: upgrade(annotated_codex, BLOOD, hexc('1a0406'), hexc('ff6a5a')),
        DuelistsThornguard=lambda: upgrade(riposte_charm, MOSS, KNIGHT_OUT, hexc('bca8ff')),
        GlacialCore=lambda: upgrade(frozen_heart, ICE, ICE_OUT, hexc('c4ecff')),
        VigilOfTwo=lambda: upgrade(eclipse_scale, ECLIPSE, ECLIPSE_OUT, hexc('d8b0ff')),
        GrandLedger=lambda: upgrade(first_page, GOLD, GILT_OUT, hexc('fff4b0')),
    )
    A.update(
        BurrowlingPaw=lambda: acc_generic('gem', LOAM, LOAM_OUT, lambda im: [line(im, [(9 + k * 3, 6), (8 + k * 3, 2)], BONE[4]) for k in range(3)]),
        WispInAJar=wisp_jar,
        GearworkGauntlet=lambda: acc_generic('round', BRASS, BRASS_OUT, lambda im: im.alpha_composite(gear(12, BRASS, BRASS_OUT, STEEL[3], 6), (7, 7))),
        MirageMirrorShard=lambda: glow(rainbowize(acc_generic('gem', MIRROR, MIRROR_OUT), 0.3), hexc('f0dca8'), 1, 0.3),
        EchoKnightsCrest=lambda: acc_generic('charm', KNIGHT, KNIGHT_OUT, lambda im: poly(im, [(9, 9), (16, 9), (16, 15), (12, 20), (9, 15)], ECHO[4])),
        PollenSachet=lambda: acc_generic('round', ramp('5a5010', '9a8a20', 'e8d040', 'fff080', 'fffcd0'), DARK, lambda im: rect(im, (9, 2, 16, 5), PETAL[3])),
        SunDiskAmulet=lambda: acc_generic('charm', SUN, GILT_OUT, lambda im: ellipse(im, (9, 11, 16, 18), WHITE), hexc('ffd860')),
        MothDustPouch=lambda: acc_generic('round', ECLIPSE, ECLIPSE_OUT, lambda im: [put(im, x, y, SUN[4]) for (x, y) in [(8, 8), (16, 10), (11, 15), (15, 17)]], hexc('d8b0ff')),
        AtlasFragment=lambda: acc_generic('gem', CHART, CHART_OUT, lambda im: line(im, [(7, 14), (12, 9), (17, 13)], GOLD[3]), hexc('c4e2ff')),
    )
    for name, fn in A.items():
        save(fn(), ACC + name + '')
    return A


def wisp_jar():
    img = canvas(20, 26)
    rect(img, (3, 6, 16, 24), with_alpha(hexc('c8dce8'), 160))
    rect(img, (5, 2, 14, 5), WOOD[3])
    ellipse(img, (6, 11, 13, 19), WISP[4])
    put(img, 9, 14, WHITE)
    outline(img, DARK)
    return glow(img, hexc('6ae6c8'), 1, 0.4)


# ------------------------------------------------------------------ projectiles, minions, minion buffs
def projectiles():
    save(h_orb(), HP + 'HOrb')
    save(h_shard(), HP + 'HShard')
    save(h_wave(), HP + 'HWave')
    save(thorn_bush(), FP + 'ThornBush')
    save(gearsaw(), FP + 'GearsawProj')
    save(flip(burrowling_creature()), FP + 'BurrowlingMinion')
    save(mossling(), FP + 'MosslingMinion')
    save(squire(), FP + 'SquireMinion')
    save(sheet([moth(0), moth(1)]), FP + 'MothMinion')
    save(choir_angel(), FP + 'ChoirAngel')
    save(keeper_lantern(), FP + 'KeeperLantern')
    save(compass_sentry(), FP + 'CompassSentry')
    save(glow(wraithbell(), hexc('c8fff0'), 1, 0.3), FP + 'WraithbellSentry')
    save(clock_sentry(), FP + 'ClockSentry')
    save(pod_sentry(), FP + 'PodSentry')
    save(canopic_jar(), FP + 'CanopicJar')

    def small(img):
        s = 26 / max(img.width, img.height)
        return img.resize((max(1, int(img.width * s)), max(1, int(img.height * s))), 0)
    for name, img in (('BurrowlingBuff', burrowling_creature()), ('MosslingBuff', mossling()), ('SquireBuff', squire()),
                      ('MothBuff', moth(0)), ('ChoirBuff', choir_angel()), ('RemoteDroneBuff', drone(0))):
        save(buff_icon(small(img)), BUFF + name + '')
    save(symbol_buff(MIRROR, g_eye(MIRROR[4]), VOID_OUT, debuff=True), BUFF + 'ShadeTag')
    save(symbol_buff(ECLIPSE, lambda im: (ellipse(im, (8, 8, 23, 23), ECLIPSE[3]), ellipse(im, (12, 6, 26, 21), hexc('3a1420'))), ECLIPSE_OUT, debuff=True), BUFF + 'Umbral')


# ------------------------------------------------------------------ bosses
def bosses():
    B = {
        'Burrowmother': ('Burrowmother', burrowmother()),
        'Lanternkeeper': ('Lanternkeeper', lanternkeeper()),
        'VerdantColossus': ('Colossus', verdant_colossus()),
        'SerMirrin': ('Mirrin', ser_mirrin()),
        'ClockworkTick': ('Clockwork', clockwork_tick()),
        'ClockworkTock': (None, clockwork_tock()),
        'Heartbloom': ('Heartbloom', heartbloom()),
        'DuneSovereign': ('Sovereign', dune_sovereign()),
        'Penumbra': ('Penumbra', penumbra()),
        'Cartographer': ('Cartographer', cartographer()),
        'TheUnwritten': ('Unwritten', unwritten()),
    }
    sheets = {}
    for cls, (short, sh) in B.items():
        save(sh, 'Content/NPCs/Wave6/' + cls + '')
        save(head_icon_of(sh, 4), 'Content/NPCs/Wave6/' + cls + '_Head_Boss')
        sheets[cls] = sh
        if short:
            src = sh
            if cls == 'ClockworkTick':
                src = B['ClockworkTock'][1]
            tr = trophy_from(src, 4)
            save(tr, 'Content/Tiles/' + short + 'Trophy')
            save(trophy_item(tr), 'Content/Items/Placeable/' + short + 'TrophyItem')
            ramp_, tie, gem, out = BAGS[short]
            save(bag(ramp_, tie, gem, out), CON + short + 'Bag')
    save(sheet([pollen_pod(0), pollen_pod(1)]), 'Content/NPCs/Wave6/PollenPod')
    save(shade(), 'Content/NPCs/Wave6/UnwrittenShade')
    return sheets


def enemy_sprites():
    E = enemies()
    for name, img in E.items():
        save(img, 'Content/NPCs/Enemies/' + name + '')
    return E


def main():
    weapons()
    accessories()
    potions()
    materials()
    summons()
    projectiles()
    bosses()
    enemy_sprites()
    print('wave 6 textures written')


if __name__ == '__main__':
    main()
