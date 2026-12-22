# v0.16 minibosses (30). Same format; members hold the attack Pattern (and Phase2), Rate and anything else.
from gen10_spec import prop
def pattern(*attacks, phase2=None, rate=150):
    s = '\t\tprotected override Action<Player>[] Pattern => new Action<Player>[] {\n'
    s += ''.join(f'\t\t\tp => {a},\n' for a in attacks) + '\t\t};\n'
    if phase2: s += f'\t\tprotected override Action<Player> Phase2 => p => {phase2};\n'
    s += f'\t\tprotected override int Rate => {rate};\n'
    return s
D = 'NPC.damage'
def aim(n, spread, speed, color, beh=0, shard=False): return f'Aim(p, {n}, {spread}f, {speed}f, {D}, {color}, {beh}, {str(shard).lower()})'
def ring(color, g=5, m=340): return f'Ring({D}, {color}, {g}f, {m}f)'
def waves(color, sp=8): return f'Waves({D} * 3 / 4, {color}, {sp}f)'
def fallrow(n, sp, color): return f'FallRow(p, {n}, {sp}f, {D}, {color})'
def zone(color, r=70): return f'Zone(p.Center, {D}, {color}, {r}f, 50)'
def summon(t, n=3): return f'Summon<{t}>({n})'
def beams(n, gap, color): return '{ for (int i = 0; i < ' + str(n) + '; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - ' + str((n - 1) / 2) + f'f) * {gap}f, {D}, {color}); }}'
def snipe(color): return f'Snipe(p, {D}, {color})'
def lunge(sp=11): return f'Lunge(p, {sp}f, 4f)'
def dash(sp=13): return f'Dash(p, {sp}f)'
def blink_aim(n, color): return '{ Blink(p); ' + aim(n, 0.6, 8, color) + '; }'
def burst(n, color): return f'Burst({n}, 7f, {D}, {color}, true)'

E = [
('Thornmother', 'Thornmother', 'Forest2', 'Fighter', (40, 56), 3, 12, prop('bool', 'FrontArmor', 'true') + pattern(waves('HColor.Leaf'), aim(5, 0.8, 8, 'HColor.Leaf', 0, True), summon('AcornSlinger')),
 ('hum', 'BARK', 'LEAF', 'DARK'), "The oldest tree in the forest, walking at last. It calls seedlings to defend it."),
('TheGravekeeper', 'The Gravekeeper', 'Graveyard', 'Caster', (34, 56), 3, 11, pattern(summon('RestlessCorpse', 4), aim(3, 0.4, 7, 'HColor.Eclipse', 1), zone('HColor.Eclipse'), phase2=fallrow(3, 80, 'HColor.Eclipse')),
 ('hum', 'SHADOW', 'BONE', 'DARK', True), "It tends the graves, and the graves answer it."),
('GraniteColossus', 'Granite Colossus', 'Granite', 'Fighter', (44, 60), 3, 13, prop('bool', 'FrontArmor', 'true') + pattern(waves('HColor.Ice'), lunge(), aim(6, 1.2, 8, 'HColor.Ice', 0, True), phase2=ring('HColor.Ice')),
 ('hum', 'GRANITE', 'GRANITE', 'DARK'), "The core of the granite caves, glowing blue with stored lightning."),
('MarbleMedusa', 'Marble Medusa', 'Marble', 'Caster', (34, 56), 3, 11, prop('int', 'ContactDebuff', 'BuffID.Stoned') + prop('int', 'ContactTicks', '60') + pattern(aim(5, 0.8, 8, 'HColor.Leaf'), beams(1, 0, 'HColor.Leaf'), blink_aim(3, 'HColor.Leaf'), phase2=burst(12, 'HColor.Leaf')),
 ('hum', 'MARBLE', 'MOSS', 'DARK'), "Her gaze lights a beam; her touch turns you to stone."),
('BloodMatriarch', 'Blood Matriarch', 'BloodMoon', 'Flier', (44, 40), 2, 11, pattern(summon('Clotspawn'), aim(4, 0.8, 7, 'HColor.Blood', 1), dash(), phase2=ring('HColor.Blood')),
 ('spirit', 'FLESH', 'DARK', 'ff4040'), "The Blood Moon's mother. It births clots and dives at you."),
('SandTyrant', 'Sand Tyrant', 'Desert2', 'Fighter', (44, 36), 3, 12, pattern(waves('HColor.Sand'), fallrow(3, 80, 'HColor.Sand'), summon('Sandling', 4), phase2=lunge(12)),
 ('quad', 'GILT', 'SAND_OUT', 6), "A huge antlion that buries the desert in falling sand."),
('FrostMatron', 'Frost Matron', 'Snow2', 'Flier', (40, 40), 2, 11, pattern(aim(5, 0.9, 7, 'HColor.Ice', 0, True), fallrow(4, 70, 'HColor.Ice'), ring('HColor.Ice'), phase2=summon('Frostkite')),
 ('wing', 'ICE', 'ICEC', 'ICE_OUT'), "Queen of the snow birds. Ice falls wherever she looks."),
('HiveOverseer', 'Hive Overseer', 'Jungle2', 'Flier', (40, 36), 2, 11, prop('int', 'ContactDebuff', 'BuffID.Poisoned') + pattern(summon('Stinglet', 4), aim(3, 0.4, 8, 'HColor.Leaf'), dash(), phase2=zone('HColor.Leaf', 90)),
 ('wing', 'BEE', 'HONEY', 'DARK'), "A hive's guard captain. It sends stinglets ahead and dives after them."),
('BoneWarden', 'Bone Warden', 'Dungeon2', 'Fighter', (40, 58), 3, 12, prop('bool', 'FrontArmor', 'true') + pattern(aim(3, 0.6, 6, 'HColor.Steel', 1), waves('HColor.Steel'), summon('RestlessCorpse', 4), phase2='Blink(p)'),
 ('hum', 'BONE', 'STEEL', 'DARK'), "The dungeon's jailer. Skulls follow its command and its shield faces forward."),
('EmberTyrant', 'Ember Tyrant', 'Hell2', 'Caster', (36, 56), 3, 11, pattern(ring('HColor.Brass'), fallrow(3, 80, 'HColor.Brass'), aim(6, 1.2, 8, 'HColor.Brass'), phase2=waves('HColor.Brass')),
 ('hum', 'EMBER', 'FIRE', 'EMBER_OUT', True), "A lord of the ash plains who rains embers and shakes the ground."),
('StormHerald', 'Storm Herald', 'Rain', 'Flier', (40, 40), 2, 11, pattern(snipe('HColor.Star'), fallrow(3, 90, 'HColor.Star'), ring('HColor.Star'), phase2=aim(8, 2.0, 7, 'HColor.Star')),
 ('spirit', 'RAIN', 'DARK', 'c0d0ff'), "It rides in on the rain and brings lightning with it."),
('ShroomKing', 'Shroom King', 'Mushroom2', 'Hopper', (44, 40), 2, 12, pattern(summon('Capling', 4), zone('HColor.Wisp', 80), aim(5, 1.0, 6, 'HColor.Wisp'), phase2=ring('HColor.Wisp')),
 ('slime', 'GLOW', 'GLOW_OUT', True), "The biggest cap in the cave. Its spores fill the air."),
('ReefTyrant', 'Reef Tyrant', 'Beach2', 'Fighter', (48, 34), 3, 12, pattern(lunge(), aim(4, 0.8, 7, 'HColor.Ice', 3), waves('HColor.Ice'), phase2=ring('HColor.Ice')),
 ('quad', 'CORAL', 'DARK', 6), "A giant crab that has never lost a fight on its beach."),
('NightTerror', 'Night Terror', 'Night2', 'Flier', (40, 40), 2, 11, prop('bool', 'Phased', 'Timer % 400 < 120') + pattern(dash(), aim(3, 0.5, 7, 'HColor.Eclipse', 1), 'Blink(p)', phase2=ring('HColor.Eclipse')),
 ('spirit', 'SHADOW', 'DARK', '8060c0'), "A bad dream that stays after you wake up."),
('CavernWarlord', 'Cavern Warlord', 'Cavern2', 'Fighter', (40, 56), 3, 12, pattern(lunge(), waves('HColor.Earth'), aim(5, 0.8, 7, 'HColor.Earth', 3), phase2=summon('FuseMiner')),
 ('hum', 'STONE', 'LEATHER', 'DARK'), "A miner king who leads fuse miners into battle."),
('CrystalHydra', 'Crystal Hydra', 'HHallow', 'Turret', (44, 50), 2, 12, pattern(beams(3, 0.5, 'HColor.Petal'), aim(8, 1.6, 8, 'HColor.Petal', 0, True), summon('PixieMote', 6), phase2=ring('HColor.Petal')),
 ('crystal', 'CRYSTAL', 'DARK', 'f0c8ff'), "Three crystal heads that fire beams in a fan."),
('CursedJuggernaut', 'Cursed Juggernaut', 'HCorrupt', 'Fighter', (44, 56), 3, 12, prop('bool', 'FrontArmor', 'true') + prop('int', 'ContactDebuff', 'BuffID.CursedInferno') + pattern(lunge(12), zone('HColor.Leaf', 80), waves('HColor.Leaf'), phase2=aim(6, 1.0, 7, 'HColor.Leaf', 1)),
 ('hum', 'SHADOW', 'CURSE', 'DARK'), "Corruption grown into armor and given legs."),
('IchorSovereign', 'Ichor Sovereign', 'HCrimson', 'Flier', (40, 40), 2, 11, prop('int', 'ContactDebuff', 'BuffID.Ichor') + pattern(aim(7, 1.4, 8, 'HColor.Brass', 3), summon('Clotspawn'), dash(), phase2=ring('HColor.Brass')),
 ('crystal', 'FLESH', 'DARK', 'ffc040'), "A heart full of ichor that rains it down."),
('PyreKnight', 'Pyre Knight', 'HHell', 'Fighter', (40, 58), 3, 12, prop('bool', 'FrontArmor', 'true') + pattern(waves('HColor.Brass'), fallrow(4, 70, 'HColor.Brass'), lunge(), phase2=ring('HColor.Brass')),
 ('hum', 'EMBER', 'STEEL', 'EMBER_OUT'), "A knight who keeps a funeral pyre burning inside its armor."),
('LeviathanCalf', 'Leviathan Calf', 'HOcean', 'Flier', (56, 30), 2, 12, pattern(dash(14), ring('HColor.Ice'), aim(5, 0.8, 8, 'HColor.Ice'), phase2=fallrow(5, 70, 'HColor.Ice')),
 ('eel', 'SEA', 'SEA_OUT'), "A young sea serpent that has learned to swim through the air."),
('SkyTyrant', 'Sky Tyrant', 'HSky', 'Flier', (48, 36), 2, 12, pattern(dash(14), snipe('HColor.Star'), aim(6, 1.0, 8, 'HColor.Star'), phase2=summon('WyvernHatchling')),
 ('wing', 'GOLD', 'HOLY', 'DARK'), "The eldest of the sky's beasts. It calls its young when hurt."),
('GlacialTitan', 'Glacial Titan', 'HSnow', 'Fighter', (44, 62), 3, 13, prop('bool', 'FrontArmor', 'true') + pattern(waves('HColor.Ice'), fallrow(5, 64, 'HColor.Ice'), aim(5, 0.8, 8, 'HColor.Ice', 0, True), phase2=ring('HColor.Ice')),
 ('hum', 'ICE', 'ICEC', 'ICE_OUT'), "A giant made of an entire glacier."),
('DjinnSultan', 'Djinn Sultan', 'HDesert', 'Caster', (36, 56), 3, 11, pattern(fallrow(4, 80, 'HColor.Sand'), beams(1, 0, 'HColor.Sand'), blink_aim(5, 'HColor.Sand'), phase2=summon('Sandling', 5)),
 ('hum', 'TURQ', 'GOLD', 'SAND_OUT', True), "The ruler of the sandstorm. It never stays in one place."),
('NightSovereign', 'Night Sovereign', 'HNight', 'Flier', (44, 44), 2, 12, prop('bool', 'Phased', 'Timer % 400 < 120') + pattern(dash(14), beams(1, 0, 'HColor.Eclipse'), aim(5, 0.8, 7, 'HColor.Eclipse', 1), phase2=ring('HColor.Eclipse')),
 ('spirit', 'SHADOW', 'DARK', '6040a0'), "The night itself, given a shape and a temper."),
('JungleBehemoth', 'Jungle Behemoth', 'HJungle', 'Fighter', (48, 40), 3, 13, pattern(lunge(12), f'{{ for (int i = -1; i <= 1; i++) Zone(p.Center + new Vector2(i * 120f, 0f), {D}, HColor.Leaf, 60f, 50); }}', summon('Stinglet', 5), phase2=waves('HColor.Leaf')),
 ('quad', 'CHLORO', 'DARK', 4), "A beast the size of a house, covered in moss and hornet nests."),
('LichLord', 'Lich Lord', 'HDungeon', 'Caster', (36, 58), 3, 12, pattern(summon('RestlessCorpse', 5), beams(3, 0.4, 'HColor.Eclipse'), aim(5, 0.8, 7, 'HColor.Eclipse', 1), phase2=fallrow(5, 70, 'HColor.Eclipse')),
 ('hum', 'CULT', 'BONE', 'DARK', True), "It ruled the dungeon before the Cultists came and never stopped."),
('SunIdol', 'Sun Idol', 'HTemple', 'Turret', (40, 50), 2, 13, pattern(beams(4, 1.57, 'HColor.Brass'), ring('HColor.Brass'), aim(8, 2.0, 8, 'HColor.Brass'), phase2=fallrow(4, 80, 'HColor.Brass')),
 ('turret', 'LIHZ', 'DARK'), "A temple idol that fires beams in four directions."),
('EclipseReaper', 'Eclipse Reaper', 'Eclipse', 'Flier', (40, 52), 2, 12, pattern(dash(14), aim(6, 1.0, 8, 'HColor.Eclipse'), ring('HColor.Eclipse'), phase2=beams(3, 0.5, 'HColor.Eclipse')),
 ('spirit', 'SHADOW', 'DARK', '4020a0'), "Death's own scythe, swinging by itself under the black sun."),
('CelestialTitan', 'Celestial Titan', 'PostML', 'Fighter', (48, 66), 3, 13, prop('bool', 'FrontArmor', 'true') + pattern(waves('HColor.Star', 10), fallrow(5, 70, 'HColor.Star'), beams(1, 0, 'HColor.Star'), phase2=aim(6, 1.0, 8, 'HColor.Star', 1)),
 ('hum', 'LUNAR', 'STAR', 'DARK'), "Made from what was left of the Moon Lord's power."),
('VoidLeviathan', 'Void Leviathan', 'PostMLDeep', 'Flier', (60, 34), 2, 13, prop('bool', 'PhaseThrough', 'true') + pattern(beams(5, 0.35, 'HColor.Wisp'), ring('HColor.Wisp'), summon('StardustMote', 6), phase2=burst(16, 'HColor.Wisp')),
 ('eel', 'VORTEX', 'DARK'), "Something that swims between the stars, deep below the world."),
]
