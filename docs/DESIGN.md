# Not Original — Design Document

*Living document. Updated as content is built.*

## Theme: Echoes

Everything in this world is a copy of something older. The mod follows that idea from start to finish:

- **The Rootwarden** is the forest's first guardian, the last thing in the world that is truly *original*. It's an early, pre-King Slime fight.
- In Hardmode, the clash of Light and Night souls leaves **Echo Crystals** behind. These are resonating shards that repeat whatever touches them, so Hardmode gear *echoes* its hits.
- After the Moon Lord falls, something that has watched every battle wakes up: **Mimesis, the Hollow Reflection**. It fights with imitations of the bosses you've already beaten, and once hurt it splits off a mirror-image that copies its attacks.

The name "Un-original" is a nod to that: the final boss is literally unoriginal.

## Progression overview

| Stage | Boss / gate | Material | Weapons | Armor |
|---|---|---|---|---|
| Pre-Hardmode (before King Slime) | **Rootwarden** | Heartwood | Thornlash (melee), Barkbow (ranged), Sproutling Staff (summon) | Heartwood |
| Hardmode, after any mech boss | — | Echo Crystal | Echo Cleaver (melee), Twin Refrain (ranged), Resonance Tome (magic) | Resonant |
| Post-Moon Lord | — | Echo Crystal + fragments | Paradox Lens (magic), Doppelganger (ranged) | — |
| Post-Moon Lord endgame | **Mimesis** | Mirror Essence | Mirrorbreaker (melee), Reflection Scepter (summon) | Mimetic |

Class split: 3 melee, 3 ranged, 2 magic, 2 summon = 10 weapons.

## Materials

| Item | Source | Use |
|---|---|---|
| Heartwood | Rootwarden (12–18, or from the bag) | Heartwood armor, Rootwarden weapons re-craft |
| Echo Crystal | Crafted at a Mythril/Orichalcum Anvil: 2 Hallowed Bar + Crystal Shard + Soul of Light + Soul of Night → 3 | Hardmode gear, post-ML gear, Mimesis summon |
| Mirror Essence | Mimesis (20–28, or from the bag) | Mimetic armor |

## Bosses

### The Rootwarden (pre-King Slime)
- **Summon:** *Ancient Acorn* (5 Acorn + 20 Wood + 1 Daybloom at a Work Bench). Use it on the **surface during the day**, anywhere that isn't the Corruption, Crimson, Hallow, desert, snow or jungle.
- **Stats (Normal):** 1,400 HP, 5 defense, 15 contact damage. Vanilla Expert/Master scaling applies.
- **Phase 1 attacks** (in a loop):
  1. *Seed Volley* hovers above you and fires 3 fans of 3 thorn seeds.
  2. *Bark Charge* telegraphs with a green glow, then dashes at you twice.
  3. *Root Eruption* marks 3 spots on the ground near you with rising dust. After a short delay, a root spike erupts from each one.
- **Phase 2 (below 50% HP):** gets faster. Fans become 5 seeds, charges become 3 dashes, and 5 roots erupt. Adds *Leaf Storm*, where sharp leaves drift down from above for 3 seconds.
- **Drops:** Heartwood, one of Thornlash / Barkbow / Sproutling Staff (in Expert, the bag gives one), Trophy (10%), Lesser Healing Potions.
- **Music:** vanilla Boss 1.

### Mimesis, the Hollow Reflection (post-Moon Lord)
- **Summon:** craft the *Altar of Reflection* (12 Luminite Bar + 15 Echo Crystal + Magic Mirror or Ice Mirror at the Ancient Manipulator) and place it. At **night**, right-click it while carrying a *Mirror Sigil* (1 Luminite Bar + 2 of each Lunar Fragment + 3 Echo Crystal). The sigil is used up and Mimesis rises from the altar. The altar only works after the Moon Lord has been defeated.
- **Stats (Normal):** 220,000 HP, 80 defense, 160 contact damage.
- **Attacks** ("echoes" of vanilla bosses):
  1. *Echo of the Eye* shows a telegraph line, then 3 fast dashes.
  2. *Echo of the Twins* circles you and fires fast mirror bolts.
  3. *Echo of the Moon* fires 3 rotating rings of accelerating phantasm orbs.
  4. *Shatter Walls* sends walls of shards in from the left and right of the screen, each with a gap you have to find.
- **Phase 2 (below 60%) — "The Reflection":** a mirror-image appears at the point opposite Mimesis across the player. Every projectile attack is also fired from the reflection, and the reflection mirrors dashes with its own hitbox.
- **Phase 3 (below 25%) — "Original Sin":** faster timings, and a burst of homing shards after every attack.
- **Dialogue** at spawn, at each phase change, and on death.
- **Drops:** Mirror Essence, one of Mirrorbreaker / Reflection Scepter, Trophy (10%), Super Healing Potions, Expert bag.
- **Music:** vanilla Lunar Boss.

## Weapons

| # | Name | Class | Tier | Dmg | Use time | Gimmick |
|---|---|---|---|---|---|---|
| 1 | Thornlash | Melee sword | Rootwarden | 16 | 22 | Each swing fires a thorn seed |
| 2 | Barkbow | Ranged bow | Rootwarden | 11 | 26 | Wooden arrows become Splinter Arrows that burst into 3 splinters on hit |
| 3 | Sproutling Staff | Summon | Rootwarden | 8 | 36 | Summons a sapling that shoots seeds |
| 4 | Echo Cleaver | Melee sword | Post-mech | 62 | 20 | Hits echo: an echo strike hits the same target again a moment later for 50% damage |
| 5 | Twin Refrain | Ranged gun | Post-mech | 36 | 14 | Each shot also fires a translucent, gently homing echo bullet for 60% damage |
| 6 | Resonance Tome | Magic book | Post-mech | 48 | 18 | Resonant bolts split into 2 homing echoes when they hit |
| 7 | Paradox Lens | Magic staff | Post-ML | 120 | 22 | Fires a lens orb that bursts into 6 mirrored, homing shards |
| 8 | Doppelganger | Ranged gun | Post-ML | 72 | 8 | Every bullet also fires from the mirrored point across the cursor, so shots converge |
| 9 | Mirrorbreaker | Melee sword | Mimesis | 255 | 18 | Swing throws a shatter blade; hits call 3 mirror shards down on the target from mirrored angles |
| 10 | Reflection Scepter | Summon | Mimesis | 120 | 30 | Summons a mirror shard that dashes through enemies and leaves damaging afterimages |

## Armor

All three sets are **multi-class** (generic damage), so any class can use them.

| Set | Pieces (defense) | Per-piece bonuses | Set bonus |
|---|---|---|---|
| **Heartwood** (pre-HM) | Mask 2, Tunic 3, Leggings 2 | +3% damage each | *Thornskin:* attackers take thorn damage, +1 life regeneration |
| **Resonant** (post-mech) | Visor 11, Chestplate 18, Greaves 13 | +7% damage / +5% crit / +6% move speed | *Resonance:* 20% chance for any hit to echo for 40% damage |
| **Mimetic** (post-Mimesis) | Mask 23, Plate 33, Greaves 24 | +12% damage / +10% crit / +12% move speed | *Mirror Ward:* every 25 seconds, the next hit is fully negated and bursts into shards that hit nearby enemies |

## Technical notes
- Targets **tModLoader stable** (uses `IsArmorSet` / `UpdateArmorSet(Player)`).
- Boss AI runs on the server and syncs with `netUpdate`. Projectiles are spawned only where `Main.netMode != MultiplayerClient`.
- Boss Checklist support is optional (detected at runtime via `ModLoader.TryGetMod`).
- Sprites are generated with Python/Pillow (`tools/sprites/`). Armor equip sheets recolor tModLoader ExampleMod's MIT-licensed layout templates.

## Build log

**v0.1 (first playable build)**
- All content above is implemented. It compiles cleanly against the installed tModLoader (stable).
- Left out for now (possible later additions): Master Mode relics and pets, boss masks, custom music, gore sprites.

### How to test quickly
1. Rootwarden: craft an **Ancient Acorn** (5 Acorn + 20 Wood + 1 Daybloom at a Work Bench). Use it on the forest surface during the day.
2. Echo gear: craft **Echo Crystals** at a Mythril/Orichalcum Anvil from Hallowed Bars, a Crystal Shard and Souls of Light and Night.
3. Mimesis: needs Moon Lord defeated in the world. Craft and place the **Altar of Reflection**, craft a **Mirror Sigil**, then right-click the altar at night.

### Things to watch when playtesting
- Rootwarden balance: about 1,400 HP in Normal. It's meant to be beatable with wooden or copper gear, but not trivial.
- Mimesis: 220,000 HP / 80 defense. Tuned for endgame Moon Lord gear, so check fight length in Expert.
- Mirror Ward (Mimetic set) only plays its dodge effects on the dodging player's own client in multiplayer.

---

# Wave 2

## Updated progression

| Stage | Boss | Material | Melee | Ranged | Magic | Summon | Armor |
|---|---|---|---|---|---|---|---|
| Pre-King Slime | Rootwarden | Heartwood | Thornlash, **Thornpike** | Barkbow, **Acorn Slingshot** | **Verdant Wand** | Sproutling Staff, **Briar Whip** | Heartwood |
| Post-Eye of Cthulhu | **Gloomcap Sovereign** | Glowcap Fiber | **Mycelium** (yoyo) | **Shroomshot** | **Spore Wand** | **Glowcap Staff** | **Sporeweave** (magic) |
| Early Hardmode (post-WoF) | **Cantor of the Deep** | Siren Scale | **Tidebreaker** | **Siren's Call** | **Tidal Hymn** | **Coral Spire Staff** (sentry) | **Tidecaller** (melee) |
| Post-mech | — | Echo Crystal | Echo Cleaver | Twin Refrain | Resonance Tome | — | Resonant |
| Post-Plantera | **The Archivist** | Archive Fragment | **Lexicon Glaive** | **Quill Repeater** | **Unfinished Manuscript** | **Erratum** (whip) | **Scrivener** (summon) |
| Post-Golem | — | — | **Reverb Hammer** | — | — | — | — |
| Post-Moon Lord | — | — | — | Doppelganger, **Encore** | Paradox Lens | **Conductor's Baton** | — |
| Post-Mimesis | Mimesis | Mirror Essence | Mirrorbreaker | — | **Last Word** | Reflection Scepter | Mimetic |

New items are in **bold**. In total: 30 weapons (8 melee, 8 ranged, 7 magic, 7 summon), 5 bosses, 6 armor sets and 5 potions.

## New bosses

### Gloomcap Sovereign (post-Eye of Cthulhu)
- **Summon:** *Luminous Spore Bulb* (15 Glowing Mushroom + 2 Lens at a Work Bench). Use it inside a **Glowing Mushroom biome**.
- **Stats (Normal):** 3,800 HP, 10 defense, 24 contact damage.
- **Attacks:**
  1. *Spore Rain:* hovers above you and drops slow, lingering spore clouds.
  2. *Cap Slam:* rises, shakes, slams down, then bursts into arcing spores.
  3. *Mycelium Bolts:* fires short-lived homing bolts.
  4. *Bloom (below 50%):* plants spore mines around you that burst after a delay.
- **Drops:** Glowcap Fiber, plus one of Mycelium, Shroomshot, Spore Wand or Glowcap Staff.

### Cantor of the Deep (early Hardmode)
- **Summon:** *Siren Conch* (5 Coral + 3 Seashell + 4 Soul of Light + 4 Soul of Night at an anvil). Use it at the **Ocean** in Hardmode.
- **Stats:** 24,000 HP, 22 defense, 55 contact damage.
- **Attacks:**
  1. *Sonic Rings:* expanding rings of sound that you have to jump through or outrun.
  2. *Tidal Lances:* a column of bubbles warns you, then water lances shoot up from below.
  3. *Siren Dash:* dashes that leave a trail of slowly rising bubbles.
  4. *Whirlpool (below 50%):* pulls you toward it while firing spiralling bubbles. Rings also come in pairs.
- **Drops:** Siren Scale, plus one of Tidebreaker, Siren's Call, Tidal Hymn or Coral Spire Staff.

### The Archivist (post-Plantera)
- **Summon:** *Forbidden Index* (3 Book + 6 Ectoplasm + 5 Echo Crystal at a Bookcase). Use it in the **Dungeon** after Plantera.
- **Stats:** 46,000 HP, 34 defense, 85 contact damage.
- **Attacks:**
  1. *Page Storm:* fans of fast pages.
  2. *Ink Lines:* faint lines cross the screen, then turn into ink beams.
  3. *Rewrite:* vanishes, reappears beside you and releases a ring of glyphs.
- **Phase 2 (below 50%), "Recollection":** every attack is remembered and replays itself, as a purple echo, a little over a second later.
- **Drops:** Archive Fragment, plus one of Lexicon Glaive, Quill Repeater, Unfinished Manuscript or Erratum.

## New weapons

| Name | Class | Dmg | Use | Gimmick |
|---|---|---|---|---|
| Thornpike | Melee spear | 14 | 24 | Poisons on hit |
| Acorn Slingshot | Ranged | 9 | 22 | No ammo needed; acorns bounce twice |
| Verdant Wand | Magic | 12 | 24 | Gently homing leaves |
| Briar Whip | Summon whip | 10 | 30 | Tag: minions deal +3 damage to the struck enemy |
| Mycelium | Melee yoyo | 20 | 25 | Leaves damaging spore puffs |
| Shroomshot | Ranged gun | 18 | 30 | Musket Balls become spore rounds that burst into 3 spores |
| Spore Wand | Magic | 17 | 28 | Creates a lingering spore cloud at the cursor |
| Glowcap Staff | Summon | 11 | 36 | Floating mushroom minion that shoots spores |
| Tidebreaker | Melee sword | 48 | 22 | Swings send out a piercing water wave |
| Siren's Call | Ranged bow | 38 | 22 | Arrows become piercing sonic arrows |
| Tidal Hymn | Magic tome | 40 | 26 | A growing bubble that pops into droplets |
| Coral Spire Staff | Summon sentry | 36 | 30 | Coral sentry that fires water bolts |
| Lexicon Glaive | Melee boomerang | 80 | 15 | Up to 2 out at once; hits echo for 40% damage |
| Quill Repeater | Ranged repeater | 62 | 16 | Arrows become ink quills that splash on hit |
| Unfinished Manuscript | Magic tome | 70 | 20 | 3 pages circle you, then fly to the cursor |
| Erratum | Summon whip | 70 | 30 | Tag: +12 minion damage, and the whip hit itself echoes |
| Reverb Hammer | Melee | 105 | 28 | Hits send out a shockwave that damages nearby enemies |
| Encore | Ranged bow | 85 | 18 | Every 4th shot adds a volley of 5 homing echo arrows |
| Conductor's Baton | Summon | 85 | 30 | A Chorister minion that fires piercing sound notes |
| Last Word | Magic | 300 | 30 | Marks the cursor; a huge glyph detonates there, then echoes |

## New armor sets (class-focused)

| Set | Class | Pieces (defense) | Set bonus |
|---|---|---|---|
| Sporeweave | Magic | Hood 3, Robe 4, Pants 3 | *Spore Bloom:* magic hits sometimes release a lingering spore cloud |
| Tidecaller | Melee | Helm 12, Breastplate 16, Greaves 11 | *Undertow:* every 6th melee hit sends out a tidal wave |
| Scrivener | Summon | Hood 6, Robe 18, Leggings 12 | *Annotate:* minion hits inscribe enemies, so your minions deal +10 damage to them |

## Potions (effects, not stat buffs)

| Potion | Tier | Effect |
|---|---|---|
| Echolocation Potion | Pre-HM | Every 3 seconds a pulse reveals nearby enemies, which glow even in darkness |
| Quakestep Potion | Pre-HM | No fall damage; landing from a long fall releases a damaging shockwave |
| Sporeburst Potion | Post-Gloomcap | Enemies you kill burst into damaging spore clouds |
| Mirrorglass Potion | Early HM | 15% chance to deflect an enemy projectile and fire a shard back |
| Encore Potion | Post-Plantera | Once every 2 minutes, a fatal blow leaves you at 25% life instead |

## Build log: wave 2 (v0.2)
- Added 3 bosses, 20 weapons, 3 class armor sets, 5 effect potions and their materials, bags, trophies and Boss Checklist entries.
- Shared boss plumbing now lives in `Content/NPCs/BossBase.cs`; tag damage and the Echolocation glow are in `Content/Buffs/TagBuffs.cs`; potion effects are in `Common/Players/PotionPlayer.cs`.
- Sprites: `tools/sprites/generate_wave2.py` (it reuses `generate.py`). `tools/list_textures.py` lists any texture the code expects but that doesn't exist yet.

### Playtest checklist (wave 2)
- **Gloomcap Sovereign:** should take roughly 1–2 minutes with post-Eye of Cthulhu gear (gold/platinum tier). Spore clouds linger, so check they don't fill the arena.
- **Cantor of the Deep:** the paired rings in phase two need a dodge window. If it feels unfair, raise the 18-tick gap in `CantorOfTheDeep.SonicRings`.
- **Archivist:** in phase two every attack replays about 1.25 s later. Ink Lines are the attack most likely to stack up, so watch them.
- **Encore Potion:** it shouldn't trigger while the cooldown debuff is active, and it shouldn't stack with other revive effects.
- **Multiplayer:** the Whirlpool pull runs on each client for its own player. Mirrorglass and Mirror Ward dodge effects only show on the dodging player's own screen.

---

# Wave 3

## Updated boss order

Rootwarden (pre-King Slime) → Gloomcap Sovereign (post-Eye) → **Cinderbell** (post-Skeletron) → Cantor of the Deep (early HM) → **Rimeheart** (post-mech) → The Archivist (post-Plantera) → **Starfall Herald** (post-Golem) → Mimesis (post-Moon Lord)

## New bosses

### Cinderbell (post-Skeletron, Underworld)
- **Summon:** *Tarnished Clapper* (6 Hellstone Bar + 20 Bone at an anvil). Use it in the **Underworld** after Skeletron.
- **Stats:** 6,000 HP, 14 defense, 35 contact damage. Material: **Ember Bronze**.
- **Attacks:**
  1. *Toll:* swings and rings, sending out an expanding ring of heat.
  2. *Pendulum:* swings in an arc above you, shedding embers.
  3. *Bell Drop:* rises, then slams down and bursts into embers.
- **Phase 2 (below 50%), "Cracked Bell":** every toll also sprays embers, and *Resonance Cascade* adds three rings in quick succession.

### Rimeheart (post-mech, Snow biome)
- **Summon:** *Frigid Locket* (30 Ice Block + 5 Hallowed Bar + 3 Soul of Light + 3 Soul of Night at a Mythril/Orichalcum Anvil). Use it in the **Snow biome**.
- **Stats:** 36,000 HP, 28 defense, 70 contact damage. Material: **Rime Shard**.
- **Attacks:**
  1. *Icicle Rain:* warning streaks, then icicles drop from above.
  2. *Frost Beams:* three beams sweep slowly around the boss after a short telegraph.
  3. *Shard Orbit:* a ring of shards forms, freezes in place, then launches at you one by one.
- **Phase 2 (below 50%), "Refraction":** four beams turning in alternating directions, and denser icicles.

### Starfall Herald (post-Golem, Space)
- **Summon:** *Herald's Beacon* (15 Fallen Star + 10 Echo Crystal + 3 Beetle Husk at a Mythril/Orichalcum Anvil). Use it at **Space height** after Golem.
- **Stats:** 70,000 HP, 45 defense, 100 contact damage. Material: **Starlit Plume**.
- **Attacks:**
  1. *Constellation:* star nodes appear around you, then the lines between them ignite.
  2. *Star Lances:* three dashes that leave lingering stars behind.
  3. *Meteor Shower:* meteors fall at an angle, each with a warning streak.
- **Phase 2 (below 50%), "Supernova":** every attack ends with a ring of stars, and constellations get more nodes.
- **Dialogue** at spawn, at the phase change and on death.

## New weapons

| Name | Class | Tier | Mechanic |
|---|---|---|---|
| Firefly Jar | Magic | Pre-King Slime | Releases fireflies that seek enemies |
| Bramble Blowpipe | Ranged | Post-Gloomcap | Seeds and darts become bramble darts that stick and poison |
| Lantern Moth Staff | Summon | Post-Gloomcap | A moth minion that circles you and dives at enemies |
| Ember Rapier | Melee (shortsword) | Cinderbell | Ignites; every 5th hit bursts into embers |
| Bellmouth Blunderbuss | Ranged | Cinderbell | Fires 4 pellets plus a molten slug |
| Molten Chime | Magic | Cinderbell | Hangs a chime at the cursor that tolls 3 ember rings |
| Cinder Chime Rod | Summon (sentry) | Cinderbell | A bell sentry that tolls damaging shockwaves |
| Rhythm Blade | Melee | Post-Skeletron | Swing again right as the last swing ends to build up to 5 stacks of damage |
| Rimecleaver | Melee | Rimeheart | Hits chill enemies; hitting a chilled enemy shatters it for bonus damage and shards |
| Hailstorm Repeater | Ranged | Rimeheart | Arrows become icicles that split into shards on hit |
| Shatterglass Wand | Magic | Rimeheart | Ice crystal: double damage on a direct hit, shatters into 5 shards on walls |
| Frostling Staff | Summon | Rimeheart | An ice wisp that dashes at enemies and chills them |
| Starsplitter | Melee | Starfall Herald | Swings call 3 falling stars at the cursor |
| Astrolabe Rifle | Ranged | Starfall Herald | Bullet hits leave star points, and each new point links to the last with a damaging line |
| Orrery Staff | Magic | Starfall Herald | A planet that orbits the cursor point, grinding enemies |
| Starlace Whip | Summon (whip) | Starfall Herald | Tag: minion hits on the target call down small stars |
| Coda | Melee | Post-Moon Lord | Swings release a wave of five notes |
| Metronome | Ranged | Post-Moon Lord | Fires faster and faster the longer you hold it, up to 4x |
| Requiem | Magic | Post-Moon Lord | Five notes in a staff line that converge on the cursor |
| Grand Pendulum | Summon (sentry) | Post-Moon Lord | A huge pendulum that swings through enemies below it |

## New armor sets

| Set | Class | Tier | Set bonus |
|---|---|---|---|
| Ember Bronze | Melee | Post-Cinderbell | *Toll:* every 10th melee hit sends a shockwave out from you |
| Rimeglass | Magic | Post-Rimeheart | *Shatter:* magic critical hits burst into 3 ice shards |
| Starfall | Ranged | Post-Herald | *Starfall:* every 5th ranged hit calls a falling star onto the target |

All three classes now have a class-specific set, and there are three general-purpose sets as well.

## New potions (effects only)

| Potion | Tier | Effect |
|---|---|---|
| Harvest Potion | Pre-HM | Kills have a 15% chance to drop a heart |
| Blink Potion | Post-Cinderbell | Double-tap left or right to blink up to 10 tiles (1.5 s cooldown) |
| Bounty Potion | Post-Cinderbell | A nearby enemy is marked; killing it drops bonus coins and moves the mark |
| Ricochet Potion | Post-Rimeheart | Your ranged projectiles bounce off walls once |
| Stormlink Potion | Post-Rimeheart | Critical hits arc lightning to another nearby enemy |

## Accessories (10)

Each one has a unique mechanic and is not an upgrade or downgrade of anything in vanilla or in this mod.

| Accessory | Tier | Effect |
|---|---|---|
| Seedling Pouch | Pre-King Slime | Stand still for 1.5 s to plant a sapling turret that shoots seeds; it withers if you walk away |
| Mycelial Locket | Post-Gloomcap | Kills release a spore that hunts down another enemy |
| Tolling Charm | Post-Cinderbell | Every 8 s your next hit tolls: a shockwave plus a brief daze on non-boss enemies |
| Siren's Lullaby | Post-Cantor | Every 15 s a song puts nearby non-boss enemies to sleep for 3 s; damage wakes them |
| Resonant Tuning Fork | Post-mech | Every 5th consecutive hit on the same enemy resonates through all enemies near it |
| Frostbite Spurs | Post-Rimeheart | Your footsteps leave frost that chills enemies walking over it |
| Marginalia Bookmark | Post-Archivist | Every 4th weapon use is repeated a moment later at half damage |
| Comet Tail | Post-Herald | While moving very fast, you leave stardust that damages enemies |
| Deferred Hourglass | Post-Moon Lord | Half of each hit is postponed for 3 s; land 3 hits in that time and it is forgiven |
| Fractured Self | Post-Mimesis | Your reflection, mirrored across the cursor, copies your shots at 30% damage |

## Build log: wave 3 (v0.3)
- Added 3 bosses (Cinderbell, Rimeheart, Starfall Herald), 20 weapons, 3 class armor sets (Ember Bronze for melee, Rimeglass for magic, Starfall for ranged), 5 potions and 10 accessories.
- New code: potion effects are in `Common/Players/PotionPlayer.cs`; accessory effects are in `Common/Players/AccessoryPlayer.cs`; the Chilled, Dazed, Lulled, Bounty and Starlace debuffs are in `Content/Buffs/Wave3Debuffs.cs`; Ricochet is a `GlobalProjectile` in `AccessoryProjectiles.cs`.
- Sprites are in `tools/sprites/generate_wave3.py`.

### Playtest checklist (wave 3)
- **Rimeheart's Frost Beams** last 150 ticks and turn 0.011 rad/tick, so a full sweep is about 95°. If they feel inescapable in phase 2, lower the turn speed.
- **Starfall Herald's Constellation** links each node to the one two steps ahead, so watch for the star shape and step outside it.
- **Siren's Lullaby and Tolling Charm** only affect non-boss enemies.
- **Deferred Hourglass** halves every hit up front, and the other half arrives 3 s later unless you land 3 hits first. It can kill you when the debt comes due, which is intended.
- **Marginalia Bookmark and Fractured Self** skip summons, channelled weapons and held-projectile weapons (spears, yoyos, rapiers, whips, boomerangs).
- **Blink Potion** is disabled while a vanilla dash accessory (Tabi, Shield of Cthulhu) is equipped, so the double-taps don't clash.
