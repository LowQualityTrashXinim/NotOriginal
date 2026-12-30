# Not Original — Design Document

*Living document. Updated as content is built.*

**Current as of v0.37.0.** Part 1 describes the mod as it is now and was checked against the code. Part 2 is the history: each wave as it was written, kept for the details of its bosses and items. Where they disagree, Part 1 is right.

Related: `PROGRESSION.md` (gates, lines, boss order in play), `CLASS_GUIDE.md` (gear per stage), `ELEMENTAL_ITEMS.md` (every elemental weapon and set, and what it is based on), `PLAYTEST.md` (what to test), `LOCALIZATION.md` (tooltip rules), `STRUCTURES.md` (building rooms and structures), `roguelike/README.md` (run database).

# Part 1: the current build

## Theme: Echoes

Everything in this world is a copy of something older. The True God made this land as a prototype and abandoned it; its residents can only copy, and they take the player for their God come back to judge them.

- **The Rootwarden** is the forest's first guardian and the first boss.
- In Hardmode, **Echo Crystals** repeat whatever touches them, so gear made from them echoes its hits.
- After the Moon Lord come **Mimesis**, who fights with copies of the bosses you've beaten, **The Original**, and **The Unwritten**, the god the residents wrote for themselves: an unfinished copy, not the True God.

## What's in it

| Content | Count |
|---|---|
| Bosses | 21 (Tick & Tock count as one) |
| Weapons | 292, 73 per class, plus 8 Relic weapons (2 per class) and 299 elemental weapons (79 five-star, 196 four-star, 24 three-star) |
| Armor sets | 12 |
| Accessories | 675: 139 standalone, 200 for the three playstyles, 200 in upgrade lines, 50 ore and gem, 37 template combos, 18 build line, 17 glyphs and splitters, 9 alchemy, 5 Aegis |
| Spell cards | 295, plus 140 accessories that only change spell cards |
| Empowerments | 185 (74 cost 1 power, 64 cost 2, 47 cost 3) |
| Held items | 75 |
| Artifacts | 240 (48 sets of 5) |
| Runes | 250 (tier 1 to 5: 50 / 50 / 53 / 55 / 42) |
| Potions | 40 effect potions and 115 combat potions |
| Enemies | 390, 30 of them minibosses |
| Roguelike Run | 38 depths, one boss each |
| Living On Edge | harder world option: 1 extra attack for each of 41 bosses, 5 hazards, 7 debuffs |

## Bosses, in order

Normal mode numbers. "Needs" is what must be beaten, plus any line key you must hold to craft the summon.

| Boss | Needs | Where | Summon | Material | Life | Defense | Damage | Role |
|---|---|---|---|---|---|---|---|---|
| Rootwarden | nothing | forest surface, day | Ancient Acorn | Heartwood | 1,400 | 5 | 15 | opens the Corruption/Crimson |
| Burrowmother | King Slime | underground | Wriggling Lure | Loamhide | 2,600 | 8 | 22 | opens the Underworld |
| Gloomcap Sovereign | Eye of Cthulhu | Glowing Mushroom biome | Luminous Spore Bulb | Glowcap Fiber | 3,800 | 10 | 24 | Wild Line 1 |
| Mirage Matriarch | evil boss | Desert | Shimmering Scarab | Mirage Silk | 4,500 | 12 | 28 | Recorded Line 1; opens the Underground Desert |
| The Lanternkeeper | evil boss | surface, night | Unlit Lantern | Wisp Wax | 5,200 | 10 | 26 | opens the Underground Jungle |
| Cinderbell | Skeletron | Underworld | Tarnished Clapper | Ember Bronze | 6,000 | 14 | 35 | Resonant Line 1 |
| Verdant Colossus | Skeletron, Spore Heart | Jungle | Mossy Effigy | Thornhide | 8,500 | 16 | 34 | Wild Line 2 |
| Cantor of the Deep | Hardmode, Ember Tuning Fork | Ocean | Siren Conch | Siren Scale | 24,000 | 22 | 55 | Resonant Line 2 |
| Ser Mirrin | Hardmode | underground | Duelist's Gauntlet | Valor Shard | 26,000 | 26 | 60 | opens the corrupted depths |
| Refractor | Hardmode | Hallow | Prismatic Lens | Prism Shard | 28,000 | 24 | 60 | opens the Underground Hallow |
| Tick & Tock (each) | any mech boss | anywhere, night | Winding Key | Cog Alloy | 22,000 | 30 | 55 | Resonant Line 4 (core) |
| Rimeheart | Hallowed Bars, Drowned Hymnal | Snow | Frigid Locket | Rime Shard | 36,000 | 28 | 70 | Resonant Line 3; opens the frozen depths |
| The Archivist | Plantera, Mirage Page | Dungeon | Forbidden Index | Archive Fragment | 46,000 | 34 | 85 | Recorded Line 2 |
| Heartbloom | Plantera | Underground Jungle | Withered Bloom | Bloom Core | 52,000 | 34 | 80 | opens the Temple |
| The Dune Sovereign | Golem, Annotated Index | Desert, day | Cartouche of Kings | Pharaoh's Gilt | 72,000 | 40 | 95 | Recorded Line 3 |
| Starfall Herald | Golem | space | Herald's Beacon | Starlit Plume | 70,000 | 45 | 100 | opens the Celestial Pillars |
| Penumbra | Lunatic Cultist | anywhere, night | Smoked Glass | Penumbral Silk | 110,000 | 50 | 110 | Wild Line 3 (core) |
| The Cartographer | Celestial Pillars | anywhere | Uncharted Map | Starchart Vellum | 160,000 | 60 | 130 | Recorded Line 4 (core) |
| Mimesis | Moon Lord | Altar of Reflection, night | Mirror Sigil | Mirror Essence | 220,000 | 80 | 160 | endgame |
| The Original | Mimesis | anywhere, night | Blank Page | Origin Fragment | 480,000 | 100 | 200 | endgame |
| The Unwritten | The Original | anywhere, night | Unanswered Prayer | Godspark | 900,000 | 120 | 240 | final boss |

Seven of them are needed for a full run (Rootwarden, Burrowmother, Lanternkeeper, Refractor, Ser Mirrin, Heartbloom, Starfall Herald). The rest are optional.

## Build systems

| System | How you use it | Where it comes from |
|---|---|---|
| **Resonance** | Carry or equip a weapon's partner item. Every one of the 292 weapons and 79 five-star elemental weapons has 2 links | The partners themselves: trophies, materials, sister weapons |
| **Attunements** | Use once to unlock a perk for all of this mod's weapons, again to switch it | Cores of the three progression lines |
| **Empowerments** | Favorite them in the inventory; each takes 1 to 3 power (12 at most, and at most 1 + different bosses beaten) | Empowerment Orbs from every boss, rarely elites and minibosses |
| **Runes** | Etch up to 3 different ones into a weapon by right-clicking; they work while it's held | Crafted only, at the Rune Etcher |
| **Elemental weapons** | 5-stars, and the 4-stars based on characters, have a combo, charged attack, skill and burst, and seven elements that react on enemies; the other 4-stars and the 3-stars have one passive. All start as strong as an early Hardmode weapon. 3-stars stay there, 4-stars grow until Plantera, 5-stars to the end | Only from the Echo Well |
| **Echo Well** | Spends Primal Gems on random elemental weapons, 1 gem per pull. Open after 5 different bosses | Primal Gems, 1 to 3 from every boss |
| **Constellations** | Six partner items for every 5-star elemental weapon, each switching on one effect. See `CONSTELLATIONS.md` | Carrying or wearing the partner |
| **Artifacts** | Accessories with random stats and set bonuses, leveled with Gilded Dust | Artifact Caches from every boss, or crafted |
| **Relic weapons** | Install up to 40 boss trophies into each | Eight shrines in the caverns |
| **Spell cards** | Reusable, no mana, one shared cooldown | Packets (every boss, 1% from enemies), 30% of world chests, the Copyist |
| **Upgrade lines** | 45 accessories (25 ore and gem, 20 for the playstyles), each with 4 upgrades that keep every earlier effect. The tooltip names the next one. One item per line can be worn | Anvil, then Tinkerer's Workshop or a Hardmode anvil, then Ancient Manipulator |
| **Playstyles** | Tank, Living Weapon and Debuffer: 600 accessories, held items, potions, Empowerments and cards that raise each other. Hold Left Shift on a tooltip to read its keywords | Crafted, except Empowerments and cards |
| **Held items** | Hold one for its effect (it lasts 5s after you switch away), use it for its power | Crafted |
| **Combos** | One accessory with both parts' effects plus its own | Tinkerer's Workshop |
| **Build lines** | Six lines of three tiers, one item per line: Precision, Steady Hand, Opener, Executioner, Bramble, Phantom | Anvil, then Tinkerer's Workshop |
| **Glyphs and splitters** | Change how a weapon's shots fly or how many there are; one of each works at a time | Crafted |
| **Alchemy and Aegis** | Change debuffs and potions; barrier and overheal | Crafted |
| **Trials** | The Omen of Trials switches elite enemies on or off | Every new character starts with it |

## Effects

Every item of the mod shows something when it works, through one place: `Common/Effects/`.

- `Fx.cs` holds up to 1400 short-lived shapes. They are drawn **above enemies and below every projectile and player**, so an effect can be large and never hides a hostile shot.
- `Palette.cs` gives each item a color (read from its sprite) and one of 24 shapes (from its name, or its color if the name says nothing). `Palette.Fixed` overrides a wrong guess.
- `FxProjectile.cs` (trail, hit, end), `FxItem.cs` (wearing, using, swinging, dropping) and `FxPlayer.cs` (swing arcs, healing, shields, buffs, armor sets) cover items by themselves. A new item needs no code for it.
- `Fx.As(player, item, true, target)` around a hook notices when that item did something: a projectile, healing, mana, barrier, a buff, or damage or a debuff on the target. Its picture then pops up above the player.
- `DustArt.cs` draws pictures with dust: stars (2 to 8 arms, straight or curved, single or double), 7 ring layouts and 6 blasts. `LookOf` picks an item's combination from its shape and its name, so it needs no code and never changes. The dust is real dust (`LightDust`, `CrossDust`), but the mod draws it below projectiles like everything else here. At most 1800 at once, since Terraria drops dust from 3000.
- `VisualConfig` is each player's own: strength from 0 to 150%, and a switch for each part.

## Dimensions

An optional boss can have a small world of its own (Subworld Library). Seven do. Their summon items still work outside.

| Dimension | Boss | The rule | In the fight |
|---|---|---|---|
| Mirage Hall | Mirage Matriarch | Only what is real casts a shadow | Platforms trade places with mirages |
| Undercap | Gloomcap Sovereign | Caps throw you, higher the deeper you fall | The floor rots in patches, up to five of eight |
| Belfry | Cinderbell | Every 6 seconds the bell tolls and hurts whoever it can see | She is the bell (every 8 seconds), and the slab that took a toll breaks for 30 seconds |
| Drowned Choir | Cantor of the Deep | The sea sings notes on shells, you sing them back | He sings every 20 seconds. Answer in 15: he is stunned and loses 5% life. Don't: you lose 30% |
| Endless Archive | Archivist | An echo walks your way 3 seconds behind you. It hurts you if you move into it, hurts enemies, and holds plates down | It hits him for 0.4% of his life, three times a second |
| Totality | Penumbra | Only light is safe | Five lamps burn down and have to be lit again. Her own circles count as light |
| Blank Page | Cartographer | Three pins (Down) make a triangle, and what is inside becomes real | A triangle around him stuns him for 3 seconds and takes 4%, every 10 seconds |

- **Abandoned structures hold the entrance** of a boss that has a dimension, and the materials for a summon item. For a new dimension, add its item to `ProgressionKeys.EntranceItem`; the chest and the map icon follow, also in old worlds.

- **Each dimension has one rule that exists nowhere else, taken from the boss's own fight and used in it.**
- An entrance, four or five halls in random order and the arena. In each, one hall is a plain fight and the others ask for the rule in a different way. A visit should take 5 to 10 minutes.
- The way in costs nothing that has to drop, and the item isn't used up.
- At the end you choose 1 of 3 items: a weapon of the class you use, an accessory, and a rune, Empowerment or card, as strong as the world is far (`DimensionReward`).
- It is built again on every visit. Boss kills and announcements come back with you, everything else stays (`DimensionData`). A new system that saves world data and matters in there has to be added to its lists.
- Biome gates and the world hazards of Living On Edge are off in there. The bosses' extra attacks stay.
- Damage from the place is a share of max life (10 to 35%) and ignores defense, so a rule matters at every stage.
- Single player only: nothing inside is synced.
- **Code:** `HallDimension` builds the rooms and has a hook for everything a rule might need, `HallSystem` runs it, and each dimension is one class. A new one needs that class, rooms, a door and a pedestal in `Common/Dimensions/Art/`, a `DimensionKey` item, texts under `Dimensions.<Name>`, and its line in `ProgressionKeys.EntranceItem`.

## Balance rules
- **Trophies drop 1 in 10, like vanilla. This is intended**, for relics too: a fully upgraded relic is a long hunt.
- **Relics** start at 11 to 16 damage. Trophies add 3 / 5 / 7 / 9 / 12 / 16 by stage (+285 with all 40), and each also gives +1% critical strike chance and an effect of its own.
- **Timed runes** ("while attacking, fires...") hit for a share of weapon damage on a fixed timer, whatever the weapon's speed. As a guide, total weapon damage per second if everything hits is about 40 to 90% at tier 1 and up to 100% at tier 2, 110% at tier 3, 120% at tier 4 and 150% at tier 5. Check new ones against this.
- **Effects don't chain.** Attacks made by runes, relics, empowerments and Resonance use their own source, so they never set off more of the same.
- **Enemy shots:** what a regular enemy shoots or places hits for 2/3 of its touch (minibosses 80%) on every difficulty, and nothing it does reaches through a wall. Use the `W6Enemy` helpers, which check for walls (`Sees`) and take the Expert and Master increase out of `NPC.damage` (`Harm`), because the game adds it to projectiles again. Write fixed damage as `Flat(n)`. `WalledShot` stops the projectiles at walls. Bosses don't follow any of this.
- **Enemy spawns:** this mod's enemies take at most 40% of spawns (`Common/GlobalNPCs/SpawnShare.cs`). An enemy's own weight (0.08 for the first 40, usually 0.025 or 0.018 for later ones, 0.004 for minibosses) sets how common it is next to the others. In the Dungeon, only enemies made for the Dungeon spawn.
- **Losing everything on death in a Roguelike Run is intended.**
- **Living On Edge** makes the game harder with rules, attacks and places, not with more enemy life. New content should work under its healing rule: anything that heals does nothing above half life there.

## Materials made by crafting
**Echo Crystal:** 2 Hallowed Bar + Crystal Shard + Soul of Light + Soul of Night make 3, at a Mythril/Orichalcum Anvil. Every other material of the mod is dropped by a boss, or by the creatures around it (summon materials).

## Technical notes
- Targets **tModLoader stable** (uses `IsArmorSet` / `UpdateArmorSet(Player)`).
- Multiplayer has never been tested. Roguelike Runs don't support it.
- Boss AI runs on the server and syncs with `netUpdate`. Projectiles are spawned only where `Main.netMode != MultiplayerClient`.
- Boss Checklist support is optional (detected at runtime via `ModLoader.TryGetMod`).
- Sprites are generated with Python/Pillow (`tools/sprites/`). Armor equip sheets recolor tModLoader ExampleMod's MIT-licensed layout templates.

## File layout (since v0.6.6)
The source follows ExampleMod's layout: the folder is the namespace, and each file is named after the class it holds.
- `Content/Items/Weapons/{Melee,Ranged,Magic,Summon}`: one file per weapon. A projectile or buff that only that weapon uses lives in the weapon's file, after the weapon (for example `Riposte.cs` holds `Riposte` and `RiposteSlash`). Sprites sit next to the file.
- `Content/Items/{Accessories,Consumables,Materials,Placeable,Armor}`: one file per item. A potion's buff lives in the potion's file; boss bags and summon items are consumables; trophies are placeable. Armor is flat, like ExampleMod.
- `Content/NPCs/<Boss>/`: one folder per boss, with the projectiles only that boss fires in the boss's file. Clockwork (Tick and Tock), Heartbloom (with Pollen Pod) and the Unwritten (with its Shade) share a folder. `Content/NPCs/Enemies`: one file per enemy.
- `Content/Items/Accessories/{Combos,Builds,Glyphs,Alchemy,Aegis,Ores,Gems,Upgrades}`, `Empowerments/Tier1-3`, `Lines`, `Potions` (combat potions), `Relics`, `Runes`, `Runes/Echoes`, `SpellCards`: one folder per system.
- `Common/Roguelike`: the Roguelike Run mode. `Common/Global`: the author's own stat system. `Common/UI`: the relic panel.
- `Content/Projectiles` and `Content/Buffs`: projectiles and buffs used by more than one item or NPC (or only by hooks), each in its own file with its sprite.
- `Content/Tiles`: trophies, relics and other tiles.
- `Common/Players`, `Common/GlobalNPCs`, `Common/GlobalItems`, `Common/GlobalProjectiles`, `Common/Systems`, `Common/ItemDropRules`: hook classes, one per file.
- `Common/Templates`: abstract base classes (sword, gun, minion, whip, boss bases and so on). `Common/Utilities`: static helpers, enums and structs.
- The build logs below name the old wave files (`Wave5Weapons.cs` and so on); those classes now live in the files above, under the same class names, so saves and localization are unchanged.
- `tools/sprites/texture_moves.json` maps the old sprite paths to the new ones; the generators' `save()` uses it, so they still write to the right place.

# Part 2: history

Everything below was written when that wave or version was made. Item numbers were corrected where they changed, but progression tables here show the mod at that time.

# Wave 1

## Bosses

### The Rootwarden (pre-King Slime)
- **Summon:** *Ancient Acorn* (5 Acorn + 20 Wood + 2 Rootknot at a Work Bench). Use it on the **surface during the day**, anywhere that isn't the Corruption, Crimson, Hallow, desert, snow or jungle.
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
| 1 | Thornlash | Melee sword | Rootwarden | 16 | 22 | Each swing fires a thorn seed. Rework: seeds that land take root and burst into thorns |
| 2 | Barkbow | Ranged bow | Rootwarden | 11 | 26 | Wooden arrows become Splinter Arrows that burst into 3 splinters on hit. Rework: every fifth shot is a heavy log arrow (×2, pierces, seven splinters) |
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

## Build log

**v0.1 (first playable build)**
- All content above is implemented. It compiles cleanly against the installed tModLoader (stable).
- Left out for now (possible later additions): Master Mode relics and pets, boss masks, custom music, gore sprites.

### How to test quickly
1. Rootwarden: craft an **Ancient Acorn** (5 Acorn + 20 Wood + 2 Rootknot at a Work Bench). Use it on the forest surface during the day.
2. Echo gear: craft **Echo Crystals** at a Mythril/Orichalcum Anvil from Hallowed Bars, a Crystal Shard and Souls of Light and Night.
3. Mimesis: needs Moon Lord defeated in the world. Craft and place the **Altar of Reflection**, craft a **Mirror Sigil**, then right-click the altar at night.

# Wave 2

## Updated progression

*As of v0.2. The current order is in Part 1.*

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
- **Summon:** *Luminous Spore Bulb* (15 Glowing Mushroom + 2 Lens at a Work Bench). Use it inside a **Glowing Mushroom biome** after the Eye of Cthulhu.
- **Stats (Normal):** 3,800 HP, 10 defense, 24 contact damage.
- **Attacks:**
  1. *Spore Rain:* hovers above you and drops slow, lingering spore clouds.
  2. *Cap Slam:* rises, shakes, slams down, then bursts into arcing spores.
  3. *Mycelium Bolts:* fires short-lived homing bolts.
  4. *Bloom (below 50%):* plants spore mines around you that burst after a delay.
- **Drops:** Glowcap Fiber, plus one of Mycelium, Shroomshot, Spore Wand or Glowcap Staff.

### Cantor of the Deep (early Hardmode)
- **Summon:** *Siren Conch* (5 Coral + 3 Seashell + 4 Soul of Light + 4 Soul of Night at an anvil, holding the Ember Tuning Fork). Use it at the **Ocean** in Hardmode.
- **Stats:** 24,000 HP, 22 defense, 55 contact damage.
- **Attacks:**
  1. *Sonic Rings:* expanding rings of sound that you have to jump through or outrun.
  2. *Tidal Lances:* a column of bubbles warns you, then water lances shoot up from below.
  3. *Siren Dash:* dashes that leave a trail of slowly rising bubbles.
  4. *Whirlpool (below 50%):* pulls you toward it while firing spiralling bubbles. Rings also come in pairs.
- **Drops:** Siren Scale, plus one of Tidebreaker, Siren's Call, Tidal Hymn or Coral Spire Staff.

### The Archivist (post-Plantera)
- **Summon:** *Forbidden Index* (3 Book + 6 Ectoplasm + 5 Echo Crystal at a Bookcase, holding the Mirage Page). Use it in the **Dungeon** after Plantera.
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
| Thornpike | Melee spear | 14 | 26 | Poisons on hit. Rework: Tipper: hits at full reach deal 50% more |
| Acorn Slingshot | Ranged | 9 | 22 | No ammo needed; acorns bounce twice. Rework: Each bounce before a hit adds 40% |
| Verdant Wand | Magic | 12 | 24 | Gently homing leaves. Rework: Four leaves on one enemy in 3 s: leaf burst, +2 life |
| Briar Whip | Summon whip | 10 | 30 | Tag: minions deal +3 damage to the struck enemy. Rework: Hits shed two splinters at nearby enemies |
| Mycelium | Melee yoyo | 20 | 25 | Leaves damaging spore puffs |
| Shroomshot | Ranged gun | 18 | 30 | Musket Balls become spore rounds that burst into 3 spores. Rework: Every eighth round is giant and leaves a spore cloud |
| Spore Wand | Magic | 17 | 28 | Creates a lingering spore cloud at the cursor. Rework: Casting inside your own cloud consumes it for five seeker spores |
| Glowcap Staff | Summon | 11 | 36 | Floating mushroom minion that shoots spores |
| Tidebreaker | Melee sword | 48 | 22 | Swings send out a piercing water wave. Rework: Every third swing fans out three waves |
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

# Wave 3

## Updated boss order

*As of v0.3. The current order is in Part 1.*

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
- **Summon:** *Frigid Locket* (30 Ice Block + 5 Hallowed Bar + 3 Rime Splinter at a Mythril/Orichalcum Anvil, holding the Drowned Hymnal). Use it in the **Snow biome**.
- **Stats:** 36,000 HP, 28 defense, 70 contact damage. Material: **Rime Shard**.
- **Attacks:**
  1. *Icicle Rain:* warning streaks, then icicles drop from above.
  2. *Frost Beams:* three beams sweep slowly around the boss after a short telegraph.
  3. *Shard Orbit:* a ring of shards forms, freezes in place, then launches at you one by one.
- **Phase 2 (below 50%), "Refraction":** four beams turning in alternating directions, and denser icicles.

### Starfall Herald (post-Golem, Space)
- **Summon:** *Herald's Beacon* (15 Fallen Star + 3 Starshard + 3 Beetle Husk at a Mythril/Orichalcum Anvil). Use it at **Space height** after Golem.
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
| Bellmouth Blunderbuss | Ranged | Cinderbell | Fires 4 pellets plus a molten slug. Rework: Point blank: +50% within 140 px of the muzzle |
| Molten Chime | Magic | Cinderbell | Hangs a chime at the cursor that tolls 3 ember rings |
| Cinder Chime Rod | Summon (sentry) | Cinderbell | A bell sentry that tolls damaging shockwaves |
| Rhythm Blade | Melee | Post-Skeletron | Swing again right as the last swing ends to build up to 5 stacks of damage |
| Rimecleaver | Melee | Rimeheart | Hits chill enemies; hitting a chilled enemy shatters it for bonus damage and shards |
| Hailstorm Repeater | Ranged | Rimeheart | Arrows become icicles that split into shards on hit. Rework: Every sixth arrow calls a column of hail on the cursor |
| Shatterglass Wand | Magic | Rimeheart | Ice crystal: double damage on a direct hit, shatters into 5 shards on walls |
| Frostling Staff | Summon | Rimeheart | An ice wisp that dashes at enemies and chills them |
| Starsplitter | Melee | Starfall Herald | Swings call 3 falling stars at the cursor. Rework: Every fourth swing calls a star on every enemy near the cursor |
| Astrolabe Rifle | Ranged | Starfall Herald | Bullet hits leave star points, and each new point links to the last with a damaging line |
| Orrery Staff | Magic | Starfall Herald | A planet that orbits the cursor point, grinding enemies |
| Starlace Whip | Summon (whip) | Starfall Herald | Tag: minion hits on the target call down small stars |
| Coda | Melee | Post-Moon Lord | Swings release a wave of five notes. Rework: Four unbroken swings build to a nine-note piercing finale |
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

# Wave 4

## Boss order

*As of v0.4. The current order is in Part 1.*

Rootwarden (pre-King Slime) → Gloomcap Sovereign (post-Eye) → **Mirage Matriarch** (post-evil boss) → Cinderbell (post-Skeletron) → Cantor of the Deep / **Refractor** (early HM) → Rimeheart (post-mech) → The Archivist (post-Plantera) → Starfall Herald (post-Golem) → Mimesis (post-Moon Lord) → **The Original** (post-Mimesis, final boss)

## New bosses

### Mirage Matriarch (post-Eater of Worlds / Brain of Cthulhu, Desert)
- **Summon:** *Shimmering Scarab* (3 Antlion Mandible + 25 Sand Block at an anvil). Use it in the **Desert** after the evil boss.
- **Stats:** 4,500 HP, 12 defense, 28 contact damage. Material: **Mirage Silk**.
- **Mechanic:** two mirages (four in phase 2) circle you alongside the real Matriarch, and they all attack. Only the real one can be hurt, and it is the only one that casts a shadow.
- **Attacks:**
  1. *Sand Lances:* every copy throws lances at you.
  2. *Shuffle:* all of them fade out and the real one swaps places with a mirage.
  3. *Dune Sweep:* a horizontal dash that leaves lingering sand.
  4. *Scarab Swarm (below 50%):* homing scarabs.

### Refractor (early Hardmode, Hallow)
- **Summon:** *Prismatic Lens* (3 Prism Mote + 10 Pixie Dust + 10 Glass at an anvil). Use it in the **Hallow**.
- **Stats:** 28,000 HP, 24 defense, 60 contact damage. Material: **Prism Shard**.
- **Attacks:**
  1. *Refraction:* a warning line, then a laser that splits into two refracted lasers where it ends.
  2. *Prism Spin:* rotating rings of coloured bolts.
  3. *Rainbow Dash:* dashes that leave bolts behind.
- **Phase 2 (below 50%):** more lasers, and every refraction splits into three.

### The Original (post-Mimesis, final boss)
- **Summon:** *Blank Page* (10 Mirror Essence plus one of each other boss material, at the Ancient Manipulator). It works anywhere, but only at night and only after Mimesis has been defeated.
- **Stats:** 480,000 HP, 100 defense, 200 contact damage. Material: **Origin Fragment**.
- **Mechanic:** every other boss in the mod was copied from this one, so it fights with the "originals" of their signature attacks: Root Eruption, Sonic Rings, Ink Lines, Frost Beams, Constellations and Mirror Walls.
- **Phases:** below 50% it uses two originals at once. Below 15% comes *First Sin*: faster, with homing shards after every attack.
- **Dialogue** at spawn, at each phase change and on death.

## New weapons (30): 7 melee, 7 ranged, 8 magic, 8 summon

| Name | Class | Tier | Mechanic |
|---|---|---|---|
| Sickle Pair | Melee | Pre-HM (Heartwood + Iron/Lead) | Every other swing throws a returning sickle. Rework: Every third throw sends both sickles out in a crossing X |
| Mirage Khopesh | Melee | Matriarch | Each swing leaves a sand crescent that appears and flies a moment later. Rework: Swinging while moving fast leaves three crescents along your path |
| Prism Lance | Melee (spear) | Refractor | Hits split into three coloured bolts. Rework: Every fourth thrust fires a long prism ray |
| Reverberating Chakram | Melee | Post-mech | Bounces between up to 4 enemies, then returns. Rework: Right-click while it's out: a ring of sound bursts from it (once per throw) |
| Overgrowth | Melee | Post-Plantera | Hits make vines erupt from the ground under the target. Rework: Three vines on one enemy in 2 s snare it |
| Epilogue | Melee | Post-Moon Lord | Hits write chapters; at 5, the next swing releases a giant wave |
| The First Blade | Melee | The Original | Each swing fires the signature projectile of a random earlier mod sword |
| Sap Flinger | Ranged | Pre-King Slime | Lobbed sap globs that slow enemies. Rework: Landed globs leave slowing sap puddles (up to 3) |
| Mirage Longbow | Ranged | Matriarch | Arrows split into three mirages mid-flight |
| Spectrum Repeater | Ranged | Refractor | Bullets cycle red/green/blue: burn, poison, chill. Rework: All three colours on one enemy in 2 s: white burst |
| Thunderhead Launcher | Ranged | Post-mech | Fires a storm cloud that rains lightning at the cursor. Rework: Right-click: every cloud strikes the enemy nearest the cursor, then fades |
| Spiral Shot | Ranged | Post-Plantera | Fires two bullets that spiral around each other. Rework: Continuous fire widens the helix (3 steps, +15% each) |
| Crescendo | Ranged | Post-Moon Lord | Consecutive hits build up to +50% damage; a miss resets it |
| Primordial Bow | Ranged | The Original | Fires a random earlier mod arrow every shot |
| Morning Dew Wand | Magic | Pre-King Slime | Dewdrops sometimes heal you 1 life on hit |
| Dune Tome | Magic | Matriarch | A sand tornado at the cursor that pulls in non-boss enemies. Rework: Tornadoes grow with every new enemy they grind |
| Refraction Staff | Magic | Refractor | A fast beam that bounces off walls up to 3 times. Rework: Each bounce: +25% damage and a prism bolt at the nearest enemy |
| Soul Lantern | Magic | Post-Wall of Flesh | A lantern circles you, firing at enemies for 5 seconds. Rework: Kills while it circles you add 1 s and a burst of soul bolts |
| Chain Codex | Magic | Post-mech | A bolt that chains between up to 5 enemies. Rework: The last link bursts, bigger for longer chains |
| Bloom Sceptre | Magic | Post-Plantera | A bud at the cursor that blooms into homing petals. Rework: Casting on your bud feeds it (up to twice, +4 petals each) |
| Aria | Magic | Post-Moon Lord | Notes add verses to an enemy; the 4th verse detonates |
| Codex of Firsts | Magic | The Original | Casts a random earlier mod spell |
| Pinecone Sentry Staff | Summon (sentry) | Pre-King Slime | A small tree that lobs pinecones. Rework: Every fifth pinecone is a cluster of four |
| Scarab Staff | Summon | Matriarch | A scarab minion that rams enemies |
| Prism Whip | Summon (whip) | Refractor | Tag: minion hits fire a prism bolt at another enemy |
| Gyro Drone Staff | Summon | Post-mech | An orbiting drone that fires lasers |
| Mandrake Staff | Summon (sentry) | Post-Plantera | Screams a shockwave that dazes non-boss enemies |
| Sunfire Whip | Summon (whip) | Post-Golem | Tag: +15 minion damage, and minion hits set enemies ablaze |
| Echo Legion Staff | Summon | Post-Moon Lord | Echo knights that dash at whatever you last hit |
| First Summoning | Summon | The Original | A minion that cycles through the forms of earlier mod minions |

## New armor sets

| Set | Class | Tier | Set bonus |
|---|---|---|---|
| Mirage | Ranged | Post-Matriarch | *Mirage Shot:* every 6th ranged shot is fired twice |
| Prism | Summon | Post-Refractor | *Prismatic:* every 4 s each minion fires a prism bolt |
| Primordial | All classes | Post-Original | *Origin:* every 8 s, your next hit triggers a burst from all four classes (wave, volley, orb, strike) |

## New potions (effects only)

| Potion | Effect |
|---|---|
| Second Wind | Dropping below 25% life after a hit gives a burst of fast regeneration (30 s cooldown) |
| Equilibrium | Hearts you pick up also restore 20 mana; mana stars also heal 10 life |
| Undertow | Your hits pull non-boss enemies toward you instead of pushing them away |
| Recoil | Ranged shots push you backward, so you can rocket-jump |
| Afterimage | Getting hurt leaves an afterimage that explodes a second later |

## New accessories (10)

| Accessory | Tier | Effect |
|---|---|---|
| Ant Colony Jar | Pre-King Slime | Kills release two ants that bite nearby enemies |
| Ambusher's Veil | Post-Matriarch | After 3 seconds without attacking, your next hit deals double damage |
| Grave Lantern | Post-Skeletron | Kills near you add a soul (up to 5); every 2 s each soul fires a homing bolt |
| Refracting Lens | Post-Refractor | Your projectile hits have a 10% chance to split into two prism bolts |
| Appraiser's Monocle | Post-mech | Hover the cursor over an enemy for 1 s to mark it; you deal 15% more damage to the marked enemy |
| Pressure Valve | Post-mech | Damage you take builds pressure; at 120 it vents as a steam explosion |
| Thornheart | Post-Plantera | After you are hit, your next 3 hits poison and envenom |
| Gyroscope | Post-Golem | Reversing direction at speed releases a spin slash (2 s cooldown) |
| Echo Ledger | Post-Moon Lord | Every 5 s, 10% of the damage you dealt in that time strikes your last target again |
| Polymath's Spark | Post-Original | Hitting with a different class than your last hit echoes the hit for 50% |

## Build log: wave 4 (v0.4)
- Added Mirage Matriarch, Refractor and The Original; 30 weapons (which brings every class to 20); the Mirage (ranged), Prism (summon) and Primordial (all classes) armor sets; 5 potions; 10 accessories.
- New code: `Content/Buffs/Wave4Buffs.cs` (Sapped, Appraised, Prism/Sunfire tags, Aria verses); wave 4 accessory hooks are in `AccessoryPlayer.Wave4Tick`/`Wave4OnHit`; `Common/Utilities/WorldHelper.cs` holds the ground finder.
- **Fix during review:** `NPC.NewNPC` overwrites `ai[]` after `SetDefaults`, so The Original now enters its intro on its first AI tick instead of in `SetDefaults`.
- Sprites are in `tools/sprites/generate_wave4.py`.

# Wave 5

No new bosses this wave. Instead, every stage of the mod's progression gets new gear: 50 weapons, 5 potions and 20 accessories.

## Tiers used in this wave

| Tier | Gate | Material |
|---|---|---|
| T0 | Pre-King Slime | Heartwood |
| T1 | Post-Eye of Cthulhu | Glowcap Fiber |
| T2 | Post-evil boss | Mirage Silk |
| T3 | Post-Skeletron | Ember Bronze |
| T4 | Early Hardmode | Siren Scale / Prism Shard |
| T5 | Post-mech | Echo Crystal / Rime Shard |
| T6 | Post-Plantera | Archive Fragment |
| T7 | Post-Golem | Starlit Plume |
| T8 | Post-Moon Lord | Luminite + lunar fragments |
| T9 | Post-Mimesis | Mirror Essence |
| T10 | Post-Original | Origin Fragment |

## New weapons (50): 13 melee, 13 ranged, 12 magic, 12 summon

### Melee
| Name | Tier | Mechanic |
|---|---|---|
| Heartwood Splitter | T0 | The longer you wait between swings (up to 2 s), the harder the next one hits, up to double damage |
| Glowcap Mace | T1 | Hits knock loose a glowing mushroom that bounces along the ground three times. Rework: Swing through a bouncing cap to bat it at the nearest enemy (double damage) |
| Sandstride Scimitar | T2 | Each swing lunges you forward; hits during the lunge deal 30% more |
| Forgebrand | T3 | Hits heat the blade; at 6 heat the next swing hurls a molten arc |
| Riptide Trident | T4 | Spear; hits open a small whirlpool that drags non-boss enemies in and grinds them. Rework: Every third thrust surges you forward, briefly untouchable |
| Glimmer Saber | T4 | Each swing adds a pixie mote that circles you (up to 5); with 5 motes, the next swing launches them all at the cursor |
| Hoarfrost | T5 | Yoyo; leaves icicles hanging in the air that drop on enemies passing beneath |
| Returning Refrain | T5 | Boomerang; when it comes back, an echo of it flies the same path again |
| Palimpsest | T6 | Kills ink the blade: the next 3 swings send out ink waves |
| Skyfall Maul | T7 | Hurls the maul high into the air; it crashes down like a meteor and explodes |
| Eventide | T8 | Fires sun discs by day and crescent moons by night |
| Mirrorpike | T9 | Spear; every thrust is mirrored behind you |
| Genesis | T10 | Swings place points of light at the cursor; every third swing joins the three points into a burning triangle |

### Ranged
| Name | Tier | Mechanic |
|---|---|---|
| Woodpecker Repeater | T0 | Fires 3-arrow bursts; each consecutive hit on the same target adds +2 damage (up to +10) |
| Spore Mortar | T1 | No ammo; lobs bouncing mushroom bombs that burst into spore clouds. Rework: Right-click detonates every bomb you have out |
| Sidewinder | T2 | Arrows become sand serpents that weave as they fly and pierce twice. Rework: Three bites on one enemy in 3 s constrict it |
| Cinderspitter | T3 | Uses gel; sprays sticky embers that cling to the ground and keep burning |
| Leviathan Harpoon | T4 | Fires a harpoon that sticks in an enemy, then rips back out a second later for a second hit, dragging non-boss enemies toward you |
| Kaleidoscope | T4 | Each shot fires three bullets in a turning triangle that meets at the cursor. Rework: All three bullets on one enemy burst into a prism |
| Frostbore Rifle | T5 | Bullets leave a frozen trail that damages and chills enemies crossing it. Rework: Bullets crossing another bullet's trail are frostbitten (+35%, freeze) |
| Echo Chamber | T5 | When a bullet kills, a copy of it bursts out of the body toward the nearest enemy |
| Typesetter | T6 | Fires a sentence of glyphs; every fifth shot is a heavy full stop that explodes |
| Comet Caller | T7 | Arrows fly up out of sight and fall as comets on the cursor. Rework: Comets landing on the last crater chain; the fourth calls three more |
| Overture | T8 | After a 1 s pause, the next shot is a huge piercing blast |
| Seven Years | T9 | Shotgun; pellets that strike a wall shatter into shards that seek enemies |
| Firstlight | T10 | Arrows become light that grows faster, larger and stronger the farther it travels |

### Magic
| Name | Tier | Mechanic |
|---|---|---|
| Dandelion Wand | T0 | A drifting dandelion puff that bursts into seeds when an enemy comes near |
| Lumen Lamp | T1 | Hold to shine a cone of light that burns enemies inside it |
| Hourglass of Sand | T2 | Pours a stream of sand down from above the cursor. Rework: Landed grains pile up; right-click collapses the pile into a sandstorm |
| Kindling Tome | T3 | Ignites enemies; enemies killed while burning explode and spread the fire |
| Bubble Prison | T4 | Bubbles trap non-boss enemies and float them upward; popping hurts. Rework: A bubble on a trapped enemy pops it at once, ×3 |
| Stasis Shard | T5 | A frozen zone at the cursor that chills non-boss enemies and pulses ice shards |
| Recall Scepter | T5 | Each bolt is fired again a second later from wherever you were standing |
| Inkwell | T6 | Throws a pot of ink that leaves a sticky, damaging puddle. Rework: Pots landing on your puddle feed it (up to 3) |
| Nova Tome | T7 | A star that swells as it flies, then goes supernova. Rework: Two touching stars fuse into a bigger one |
| Gravity Well | T8 | A black hole at the cursor that pulls in non-boss enemies and crushes them |
| Shard Storm | T9 | Eight mirror shards ring the cursor, then collapse inward |
| Ex Nihilo | T10 | A void at the cursor swallows enemy projectiles, then explodes harder for each one it ate |

### Summon
| Name | Tier | Mechanic |
|---|---|---|
| Owlet Staff | T0 | An owl that swoops at enemies in arcs |
| Mycelial Lash | T1 | Whip; tag: minion hits on the target shed homing spores |
| Sun Obelisk Rod | T2 | Sentry; sweeps a beam of sunlight back and forth |
| Ember Bat Staff | T3 | Bats that flit around enemies and set them on fire |
| Jellyfish Staff | T4 | A jellyfish that drifts near enemies and zaps everything around it |
| Chorus Lash | T5 | Whip; tag: minion hits on the target also strike another nearby enemy for half damage |
| Cryo Totem Rod | T5 | Sentry; sends out freezing pulses that chill non-boss enemies |
| Paper Crane Staff | T6 | Origami cranes that fly in formation, then dive |
| Starling Staff | T7 | A star bird that leaves a damaging trail of stardust |
| Fortissimo | T8 | Whip; tag: minion hits build notes on the target; at 8, a crescendo blast goes off |
| Twin Mirror Staff | T9 | Two mirror halves (one slot) that strike from opposite sides at the same time |
| Progenitor Staff | T10 | A minion that grows every 10 s it stays out (4 stages), hitting harder at each stage |

## New potions (effects only)

| Potion | Tier | Effect |
|---|---|---|
| Breadcrumb Potion | T0 | You drop a glowing breadcrumb every few tiles; crumbs last 2 minutes, so you can find your way back |
| Shroud Potion | T2 | Standing still for 1 s fades you out: non-boss enemies lose track of you until you act |
| Overkill Potion | T3 | Damage beyond what it takes to kill an enemy is stored, and added to your next hit |
| Ripple Potion | T4 | Your hits splash 15% of their damage to enemies near the target |
| Rewind Potion | T6 | A hit that leaves you under 30% life rewinds you to where you were 3 s ago (45 s cooldown) |

## New accessories (20)

Each one has its own mechanic and isn't an upgrade or downgrade of anything in vanilla or in the mod.

| Accessory | Tier | Effect |
|---|---|---|
| Tinder Box | T0 | Your first hit on each enemy sets it on fire |
| Magpie Feather | T0 | Picking up coins flings coin shards at nearby enemies |
| Bouncecap | T1 | Landing on an enemy while falling stomps it and bounces you back up |
| Hunter's Snare | T1 | Every 10 s, the next non-boss enemy to touch you is snared in place for 2 s |
| Chainlink Sash | T2 | Your last two targets are linked: when you hit one, the other takes 20% |
| Execution Scroll | T3 | Hitting a non-boss enemy below 8% life finishes it off |
| Bone Rattle | T3 | Kills raise a skeletal hand that punches up under the nearest enemy |
| Duelist's Glove | T4 | A contact hit taken just as you start an attack is parried and countered (4 s cooldown) |
| Lamp Oil Flask | T4 | Hitting a burning enemy makes the fire flare up in a small burst |
| Frozen Tear | T5 | Big hits freeze you solid for a second: you can't move, can't be hurt, and burst into ice shards |
| Retribution Coil | T5 | Damage you take is stored; your next hit within 3 s deals twice that as bonus damage |
| Puppeteer's Strings | T6 | Non-boss enemies you kill sometimes rise as a ghostly puppet that fights for you for 5 s |
| Errata Slip | T6 | Your projectiles that run out without hitting anything are rewritten: they fire again at the nearest enemy |
| Meteor Anklet | T7 | Hitting a non-boss enemy while you're above it slams it into the ground |
| Watcher's Eye | T7 | An eye orbits you and shoots at the enemy nearest the cursor while you're not attacking |
| Celestial Abacus | T8 | Every 100th hit calls a pillar of lunar light down on the target |
| Event Horizon | T8 | Enemy projectiles that come near you slow to a crawl |
| Twin Soul | T9 | A shadow of you retraces your steps 1.5 s behind, hurting enemies it passes through |
| Mimic's Mask | T9 | Any debuff an enemy gives you is given back to that enemy |
| Point of Origin | T10 | Marks where you stood 5 s ago; each hit you land fires a beam from that point to the target |

## Build log: wave 5 (v0.5)
- Added 50 weapons (13 melee, 13 ranged, 12 magic, 12 summon), 5 potions and 20 accessories, spread across every tier from pre-King Slime to post-Original. Every class now has 33 or 32 weapons.
- New code:
  - `Common/Players/Wave5Player.cs`: weapon state, potion and accessory effects, and a 5-second position history (used by Rewind, Twin Soul and Point of Origin).
  - `Content/Buffs/Wave5Buffs.cs`: the Inked, Snared, Bubbled and Slammed debuffs, three whip tags, minion and potion buffs, and `Wave5NPC`.
  - `Content/Projectiles/Friendly/Wave5Shared.cs`: `W5Burst` (circular burst) and `W5Beam` (line hit), shared by many effects, plus the `W5Spear` base.
  - `Wave5GlobalProjectile` (in `Wave5Ranged.cs`): Woodpecker, Frostbore, Echo Chamber, Seven Years and Errata Slip, which keep your ammo but add an effect.
- Enemy pulls (Riptide Trident, Gravity Well) move enemies on the server only, so they stay in sync in multiplayer.
- Sprites are in `tools/sprites/generate_wave5.py`.

# Wave 6

The biggest wave so far: 10 bosses, 40 enemies, 50 weapons, 20 potions and 40 accessories. Existing content gets adjusted too.

Some ideas were inspired by the author's other mod (Everlasting / Roguelike). They are reimplemented from scratch here and don't depend on that mod:
- **Resonance** (inspired by its synergy weapons): a weapon gains an extra effect while a specific partner item is in your inventory. The tooltip shows the partner's icon, lit up when the bonus is active.
- **Boss accessories that grow** (inspired by its Evil Eye): every boss now has an Expert-mode accessory, and carrying that boss's trophy wakes up a second effect on it.
- **Trial-style humanoid enemies** that fight with real weapons.

## Final boss order (21 bosses)

| Weight | Boss | Gate | Where / when |
|---|---|---|---|
| 0.5 | Rootwarden | — | Forest surface, day |
| **1.5** | **Burrowmother** | after King Slime | Underground |
| 2.5 | Gloomcap Sovereign | after Eye of Cthulhu | Glowing Mushroom biome |
| 3.5 | Mirage Matriarch | after the evil boss | Desert |
| **4.5** | **The Lanternkeeper** | after the evil boss | Surface, night |
| 5.5 | Cinderbell | after Skeletron | Underworld |
| **5.8** | **Verdant Colossus** | after Skeletron | Jungle |
| 6.5 | Cantor of the Deep | Hardmode | Ocean |
| **6.8** | **Ser Mirrin, the Echo Duelist** | Hardmode | Underground |
| 7.5 | Refractor | Hardmode | Hallow |
| **8.5** | **Tick & Tock** | after one mech boss | Anywhere, night |
| 9.5 | Rimeheart | after a mech boss | Snow |
| 10.5 | The Archivist | after Plantera | Dungeon |
| **10.8** | **Heartbloom** | after Plantera | Underground Jungle |
| **11.5** | **The Dune Sovereign** | after Golem | Desert, day |
| 12.5 | Starfall Herald | after Golem | Space |
| **14** | **Penumbra, the Eclipse Moth** | after Lunatic Cultist | Surface, night |
| **17.5** | **The Cartographer** | after the Celestial Pillars | Anywhere |
| 18.5 | Mimesis | after Moon Lord | Altar of Reflection, night |
| 19 | The Original | after Mimesis | Night |
| **20** | **The Unwritten** | after The Original | Night |

The Unwritten is the god the residents wrote for themselves, an unfinished copy and not the True God (since v0.9.13). You summon it with a prayer built around the Note.

## Adjustments to existing content
- **Arena enrage (all bosses):** if you leave a boss's home biome mid-fight, its projectiles hit 50% harder and it glows red until you come back.
- **Expert accessories:** all 11 earlier bosses now drop an Expert accessory from their treasure bag, like the 10 new bosses do.
- **Resonance:** earlier boss weapons gain Resonance partners (usually the boss's trophy, a material or a related weapon).

Full details of each boss, enemy and item are in the sections below.

## New bosses (10)

Every new boss has its own material, a treasure bag (material, one of its weapons, its Expert accessory, coins), a trophy, a Boss Checklist entry and an arena: leave the home biome and it enrages.

| Boss | Summon | HP | Mechanic |
|---|---|---|---|
| Burrowmother | Wriggling Lure | 2,600 | Tunnels under you, charges, calls burrowling broods |
| The Lanternkeeper | Unlit Lantern | 5,200 | Wisp volleys, a swinging lantern pendulum, and Blackout (Darkness on you) |
| Verdant Colossus | Mossy Effigy | 8,500 | Walks; stomps send ground waves; vine-whip beams; seed mortars; leaps in phase 2 |
| Ser Mirrin | Duelist's Gauntlet | 26,000 | Mirrors the class you're holding; its Guard stance takes 20% damage and hitting it then triggers a Counter |
| Tick & Tock | Winding Key | 22,000 each | Twin fight on a beat clock: Tick dashes, Tock rings out shockwaves each beat; the survivor overwinds to a double-time beat |
| Heartbloom | Withered Bloom | 52,000 | Shielded (10% damage) while pollen pods orbit it; pods return at 66% and 33% |
| The Dune Sovereign | Cartouche of Kings | 72,000 | Sandstorm wind that pushes you, scarab plague, curse glyphs, Sun Judgment in phase 2 |
| Penumbra | Smoked Glass | 110,000 | Alternates light and dark halves; in the dark, stand in one of two safe circles or take Umbral |
| The Cartographer | Uncharted Map | 160,000 | Checkerboard grid zones, meridian beams, compass sweeps |
| The Unwritten | Unanswered Prayer | 900,000 | Spears, Judgment, Prayers, Spiral; at 70% it abandons the fight to three shades; at 15% its Last Prayer |

## New weapons (50): 12 melee, 12 ranged, 13 magic, 13 summon

Boss weapons are crafted from their boss's material, and each one resonates with that boss's trophy. Enemy-drop weapons have no recipe.

### Melee
| Weapon | Effect |
|---|---|
| Clawpick | Doubles as a pickaxe; Swings fling pebbles that ricochet off the ground; Every third swing hurls a rolling boulder |
| Wickblade | Swings stoke up to three wisps that circle you; Right-click to fling them at your enemies |
| Mossmaul | Doubles as a hammer; Hits send mossy shockwaves both ways, raising thorns as they go; Swing while falling fast to slam: bigger waves, bigger thorns |
| Riposte | Right-click to parry for a third of a second; A parried hit deals you no damage and is answered with a counter-slash; Your next blade hit after a parry ripostes for triple damage |
| Gearsaw | Throws a grinding gear that comes back to you, up to two at once; Right-click to detonate every gear you have out into cog shrapnel |
| Petalstorm | Swings scatter spiralling petals that seek enemies; Petal hits build bloom; at full bloom, the next swing releases a petal vortex |
| Khopesh of Kings | Swings summon spectral khopeshes that circle you, up to three; Right-click to hurl them all at the cursor |
| Umbra Edge | Swings alternate between a slow sun disc and a fast crescent moon; When a moon catches a sun, they merge into an eclipse |
| Meridian | Swings draw a line of starlight through the cursor, alternating across and down; Where two lines cross, a star node bursts into eight shards |
| Apotheosis | Swings call three holy spears down on the cursor; Spear hits build Ascension; At full Ascension, right-click to call Judgment |
| Shambler's Club | Hits plant glowing spores in enemies; The fourth spore in one enemy bursts them all |
| Echo Knight's Blade | Hits in quick succession build a combo of up to five; Each hit echoes, growing stronger with the combo |

### Ranged
| Weapon | Effect |
|---|---|
| Pebble Shotsling | Hold to wind up, release to fling two to six pebbles; A full wind-up adds a heavy stone that shatters into gravel; Needs no ammo |
| Wispfire Bow | Arrows become wispfire arrows that brand enemies; The third brand on one enemy detonates and frees three wisp motes |
| Thornspitter | Bullets become seeds that grow thorn bushes where they land; Bushes near each other lash vines between them |
| Duelist's Longbow | Stand still to focus; A focused shot fires a piercing duel arrow that always crits |
| Escapement | Shots on the beat deal double damage and wind the spring; Four on-beat shots in a row fire a ricocheting round that sheds gears; Watch for the ticking sparks |
| Pollen Cannon | Lobs pollen shells that plant flowers, up to three; Flowers shoot petals at nearby enemies; Right-click to detonate them; Needs no ammo |
| Sunbarge Bow | Hold to draw; A full draw looses a sun arrow that calls sunbeams down along its flight |
| Corona Rifle | Firing heats the rifle; hot rounds burn in a ring on hit; At full heat it overheats, bursting in a nova around you and locking for a moment |
| Sextant Gun | Bullets bounce on to the next nearest enemy; A bullet that strikes three enemies joins them in a triangle of starlight |
| Last Rites | Bullets become holy shards that split on impact; Every seventh shot is a bell of light that tolls three times |
| Jackal Fangs | Throws three fangs that lodge in enemies; Right-click to rip every lodged fang out for extra damage and bleeding; Needs no ammo |
| Hollow Longbow | Each shot is replayed twice by echo arrows from where you stood |

### Magic
| Weapon | Effect |
|---|---|
| Geode Wand | Crystals shatter into seeking shards when they hit an enemy; On walls they embed as clusters that shoot shards for 5 seconds |
| Wisp Lantern | Hold to gather up to five wisps around the cursor, costing mana for each; Release to send them hunting |
| Wildgrowth Tome | A vine crawls along the ground toward the cursor; It plants three blooms that burst when enemies come near |
| Feint Tome | Casts gather blades around the cursor, up to six; Right-click to launch them all at the enemy nearest the cursor; Each blade in the volley adds 10% damage |
| Chrono Spark | Bolts fly out, then rewind back along their path; On the way back they hit again for double damage and slow |
| Bloomheart Staff | Petals heal you 1 life when they hit; At full life they store overgrowth instead; Right-click to release it as a bloom burst |
| Book of the Dead | Bandaged hands burst from the ground under the cursor; Enemies they kill rise as mummies that fight for you, up to three |
| Duskflare Tome | Casts alternate between dawn and dusk flares; An enemy struck by both within 2 seconds is eclipsed for a heavy hit |
| Atlas of Elsewhere | Right-click to open a portal at the cursor, up to two; Bolts that enter one portal leave the other, aimed at an enemy and 60% stronger |
| Scripture of Silence | Writes a sigil at the cursor; Casting on a sigil adds a verse instead, up to five; It goes off 1.5 seconds after its last verse, stronger with each |
| Twigsnap Wand | Twigs snap in two when they hit an enemy; On the ground they become snares that snap at whatever crosses them |
| Phantom Quill | Quills pass through walls; Half a second after a quill ends, the line it wrote strikes along its whole length |
| Sunstaff | Hold to grow a sun at the staff's tip; mana drains while it grows; Release to fling it: bigger suns hit harder and wider |

### Summon
| Weapon | Effect |
|---|---|
| Burrowling Staff | Summons a burrowling that bursts up beneath enemies; Each eruption flings dirt clods |
| Keeper's Censer | Places a lantern that shoots homing flames; Its glow sets nearby enemies alight |
| Mossling Staff | Summons a poisonous mossling; Every fourth bite spits a moss glob that roots its target |
| Squire's Banner | Summons a squire that charges with a lance; When you hit an enemy yourself, your squires rally and all charge it at once, harder |
| Clockwork Sentry Rod | Places a clockwork sentry that fires brass bolts; On every fourth beat, all your clock sentries fire a synchronized volley |
| Pod Staff | Places a pod sentry that stockpiles seed pods while nothing is near, up to six; It fires the whole stock as a salvo at the first enemy |
| Canopic Staff | Places a canopic jar that lobs seeking curse orbs; Enemies that die near it fill it with souls; at four, it releases a homing spirit |
| Mothlight Staff | Summons a moth that changes form every few seconds; Sun moths shed burning scales; eclipse moths dive through enemies |
| Compass Rose Staff | Places a compass that fires four needles of light; The needles swing round to converge on its target |
| Choir of the Forsaken | Summons an angel that sings notes at enemies; Every 3 seconds your angels sing together: a hymn ring that grows with the choir |
| Wraithbell | Places a bell that tolls when enemies come close; Each toll adds a knell; the third knell dooms an enemy for a heavy hit |
| Drone Remote | Summons a drone that fires lasers; Right-click to mark the enemy nearest the cursor; Drones focus a marked enemy and fire joined beams at it |
| Shade Whip | Hits add a shade to the enemy; The third hit within 2 seconds tears the shades loose in a burst |

## New enemies (40)

Six reusable archetypes (fighter, flier, hopper, caster, swimmer, turret) gated by progression and biome.

| Tier | Enemies |
|---|---|
| T0 pre-boss | Sapling Sprite, Mossback Beetle, Burrowling, Cobble Crawler |
| T1 after Eye of Cthulhu | Glowcap Shambler, Spore Bat, Lamp Wisp, Candlewick |
| T2 after the evil boss | Mirage Jackal, Dune Skipper, Dust Devil, Scarab Swarmer |
| T3 after Skeletron | Bell Wraith, Cinder Slug, Thornback Toad, Vine Lurker |
| T4 Hardmode | Siren Eel, Prism Moth, Echo Knight, Echo Archer, Coral Crab |
| T5 after a mech boss | Frost Revenant, Rime Elemental, Clockwork Drone, Gear Spider |
| T6 after Plantera | Ink Phantom, Paper Golem, Bloom Mantis, Pollen Drifter |
| T7 after Golem | Sun Priest, Mummy Sentinel, Star Hound, Meteor Wisp |
| T8 after the Lunatic Cultist | Eclipse Moth |
| T8b after Moon Lord | Void Watcher, Cartograph Sentry |
| T9 after Mimesis | Mirror Shade, Shattered Echo |
| T10 after The Original | Unwritten Acolyte, Fallen Seraph |

## New potions (20): effects, not stat boosts

| Potion | Effect |
|---|---|
| Kindred Potion | Your summons' hits sometimes heal you |
| Static Potion | Moving builds static charge |
| Piñata Potion | Hits sometimes knock loose a coin |
| Last Breath Potion | You'll explode when you die |
| Gambler's Potion | Your hits are a gamble |
| Vampire Potion | Kills heal you |
| Chill Aura Potion | Enemies near you are chilled |
| Guard Potion | The first hit after a quiet moment is halved |
| Homing Potion | Your shots home in on enemies |
| Bloodlust Potion | Kills send you into a frenzy |
| Prospector Potion | Enemies underground may drop ore |
| Lumina Potion | Your projectiles glow |
| Stormcall Potion | Lightning answers you in the rain |
| Angler's Luck Potion | Fish sometimes come in pairs |
| Rebound Potion | Attackers are knocked back |
| Echo Potion | Every 6th hit echoes |
| Quickdraw Potion | Your first hit after switching weapons is doubled |
| Spite Potion | Getting hurt fires back |
| Gale Potion | Jumping makes a gust |
| Fuse Potion | Every 8th shot leaves a bomb |

## New accessories (40)

As requested for this wave, the no-upgrades rule is lifted. Every Expert boss accessory gets +6% damage and +4 defense while you own that boss's trophy.

### Expert boss accessories (21: one per boss, old and new)
| Accessory | Effect |
|---|---|
| Heartwood Seed | +2 life regeneration on the surface during the day; Every 6th hit makes roots burst up under the target |
| Spore Sac | Releases a spore cloud around you every 4 seconds |
| Matriarch's Veil | 12% chance to dodge a hit in a puff of sand |
| Cracked Bell | Getting hurt sends out a ring of embers |
| Siren's Heart | Lets you breathe and swim freely underwater; 15% more damage while in water |
| Prism Core | Every 5 seconds, fires a beam of light at the nearest enemy |
| Frozen Heart | +6 defense; Enemies that touch you are chilled |
| Annotated Codex | Your magic and ranged shots sometimes fire an extra copy |
| Herald's Feather | Jumping calls three falling stars down around you |
| Hollow Mirror | 25% chance that a projectile hitting you fires a mirror shard back for twice the damage |
| First Page | Your first hit on each enemy deals triple damage |
| Loam Heart | While you're on the ground, a tremor knocks nearby enemies back every 4 seconds |
| Keeper's Wick | You glow with wisp light; Enemies close to you take 8% more damage from you |
| Colossus Bark | While standing still, you take 20% less damage and attackers take thorn damage |
| Riposte Charm | After you're hit, your next three hits are critical |
| Mainspring | Winds up every 10 seconds; your next shot fires twice |
| Bloom Seed | Below half life: +6 life regeneration, and a homing petal flies out every 2 seconds |
| Sovereign's Cartouche | Every 6 seconds, if enemies are close, a sand burst erupts around you |
| Eclipse Scale | Turns every 8 seconds: day gives 12% more damage, night gives 12 defense |
| Cartographer's Compass | Every 5 seconds, the map square under the cursor detonates |
| Halo of the Forsaken | Once every 3 minutes, a fatal hit leaves you at 1 life instead; You're briefly invincible afterwards |

### Upgrades (10)
| Accessory | Effect |
|---|---|
| Pyromancer's Kit | Tinder Box and Lamp Oil Flask in one; You deal 10% more damage to burning enemies |
| Living Ecosystem | Seedling Pouch and Ant Colony Jar in one; +1 minion slot |
| Carillon of Rest | Tolling Charm and Siren's Lullaby in one; Sleeping enemies take 20% more damage |
| Comet Stompers | Bouncecap and Meteor Anklet in one; Hitting an enemy while falling onto it bursts into stars |
| Warden's Chains | Hunter's Snare and Chainlink Sash in one; Snared enemies take 15% more damage |
| Reaper's Ledger | Execution Scroll and Grave Lantern in one; Executions heal you 10 life |
| Duelist's Thornguard | Duelist's Glove and Thornheart in one; +4 defense, and attackers take thorn damage |
| Glacial Core | Frozen Tear and Pressure Valve in one; Chilled enemies take 10% more damage |
| Vigil of Two | Watcher's Eye and Twin Soul in one; 8% more damage |
| Grand Ledger | Echo Ledger, Marginalia Bookmark and Celestial Abacus in one; 5% more critical strike chance |

### Standalone (9)
| Accessory | Effect |
|---|---|
| Burrowling Paw | 25% faster mining |
| Wisp in a Jar | You glow, and a wisp fires at nearby enemies |
| Gearwork Gauntlet | 8% faster melee; Every 6th melee hit fires a gear at another enemy |
| Mirage Mirror Shard | 8% chance to dodge a hit |
| Echo Knight's Crest | +8 defense; Getting hurt sends out four echo blades |
| Pollen Sachet | Kills heal you 2 life |
| Sun Disk Amulet | 10% more damage during the day; 5% more critical strike chance at night |
| Moth Dust Pouch | Critical hits confuse enemies that aren't bosses |
| Atlas Fragment | +1 minion slot and +1 sentry slot; 5% more damage |

## Resonance

Inspired by the synergy idea in LowQualityTrashXinim's Roguelike-Mod and rebuilt from scratch: a weapon resonates when you carry (or equip) its partner item. The tooltip names the partner and turns gold when the perk is on. Perks: Echo, Ignite, Frost, Shards, Volley, Vamp, Crit, Haste, Slots.

**v0.14.0 rework:** every one of the 292 weapons now has 2 links (584 in all), listed in `Common/Systems/ResonanceLinks.cs` as `L<Weapon>(partner, effect)`; edit that file to change them.
- Partners follow what the weapon is: its boss's trophy, or its crafting material (or, with no mod material, its main vanilla ingredient or a fitting item by name), and a sister weapon made from the same thing (preferring another damage class).
- 42 effects (`ResonancePerk`), each tied to an element: fire (Ignite, Flashpoint), ice (Frost, Shatter), nature (Thornbind, Bloom), spore (Sporeburst, Contagion), sand (Sandblast, Gilded), water (Undertow, Tidal), electric (Arc), star (Starfall, Comet), light (Refract, Radiance), void (Umbral, Rift), steel (Sunder, Crit), clock (Tick, Haste), bone (Reaper, Grave), echo (Echo, Shards), ink (Inkmark, Shards), blood (Vamp), gel (Bounce, Sticky), lunar (Ascend, Overtune), earth (Quake, Heft), mirror (Mirror, Echo), wind (Gale, Pierce); plus Volley, Slots, Swarm, and Duet (first hit after switching from the sister weapon deals +40%). The material link uses the element's effect; the sister link uses the element's other effect, a class effect, or Duet. Effects that can't work for a class are swapped (summons get Slots/Swarm/Overtune instead of Crit, Haste or shot changes).
- Code: `ResonancePlayer` (stats, damage changes, hit effects; extra attacks use the "Resonance" source so they don't count as the weapon), `ResonanceNPC` (hit counters, Inkmark), `ResonanceGlobalItem` (Volley, Mirror, tooltips), `ResonanceGlobalProjectile` (Gale, Pierce, Bounce on shots fired straight from the weapon). The old `RegisterResonance` in `Wave6Registry` is gone.

**Empowerment power limit (v0.14.0):** an Empowerment Orb can only raise power to 1 + the number of different bosses the player has defeated (`EmpowermentPlayer.bossesBeaten`, saved per player; Eater of Worlds segments and the Twins count as one boss each). At 12 power, orbs overempower as before.

## Build log: wave 6 (v0.6)
- Framework: `Common/Systems/Wave6Framework.cs` (downed flags, arenas and enrage, Resonance), `W6BossBase`, shared hostile projectiles (`HOrb`, `HShard`, `HBeam`, `HZone`, `HRing`, `HFalling`, `HWave`), and the `W6Enemy` archetype base.
- Content: 10 bosses, 40 enemies, 50 weapons, 20 potions, 40 accessories, 10 materials, 10 summons, 10 bags, 10 trophies, plus localization for all of it.
- Sprites: `tools/sprites/generate_wave6.py` (with `gen6_items.py` and `gen6_npcs.py`), 269 textures. A new `layer()` helper shades each part separately so one part's shading can't recolor its neighbors.
- Multiplayer: attack selection is server-only (`Next()` returns early on clients); the Dune Sovereign's wind direction comes from synced positions.
- Compiles with 0 errors and 0 warnings; `tools/list_textures.py` reports only known false positives.

# Weapon rework

Goal: every weapon gets its own projectile (no more shared bolts) and a mechanic beyond "on swing, also shoot X": combos, charge-ups, right-click alt-fire, meters and stacking effects. It's done in batches, with a playtest between each:

1. Wave 6 melee and ranged (24): done in v0.6.1
2. Wave 6 magic and summon (26): done in v0.6.2
3. Wave 5 (50): reviewed in v0.6.3. Every weapon already had its own projectile; the 11 shallowest got a second mechanic
4. Wave 4 (31): reviewed in v0.6.4. All had their own projectiles; the 15 shallowest got a second mechanic
5. Waves 1–3 (50): reviewed in v0.6.5; the 13 shallowest got a second mechanic
6. The 11 original bosses' attack patterns: first four (pre-Hardmode) done in v0.6.2, next four (early Hardmode) in v0.6.3, the last three in v0.6.4

## Shared tools (in `Wave6Rework.cs`)
- `ChargeHeld`: hold to charge, release to fire. The item sets `channel` and spawns it with the ammo type in ai[0].
- `StickingProjectile`: lodges in an NPC at the hit offset (synced) and stops dealing contact damage. `CountIn` counts how many are stuck in one NPC.
- `ReworkNPC`: per-NPC marks, such as Wispfire brands.
- Right-click alt-fire: `AltFunctionUse` plus per-use `useStyle`/`noMelee` switches in `CanUseItem`.
- Resonance's Volley perk skips charged shots and right-click uses.

## Batch 1: wave 6 melee and ranged
| Weapon | Mechanic type | New projectiles |
|---|---|---|
| Clawpick | 3-swing combo | ClawPebble, ClawBoulder |
| Wickblade | build-up + right-click release | WickWisp |
| Mossmaul | falling slam | MossWave, MossSpike |
| Riposte | right-click parry (FreeDodge) + counter | RiposteSlash |
| Gearsaw | gear links + right-click detonate | CogShrapnel (gear arcs use beams) |
| Petalstorm | bloom meter finisher | StormPetal, PetalVortex |
| Khopesh of Kings | orbit build-up + right-click hurl | RoyalKhopesh |
| Umbra Edge | projectile merge | UmbraSun, UmbraMoon, EclipseBurst |
| Meridian | line intersections | StarNode, MeridianShard |
| Apotheosis | Ascension meter + right-click Judgment | HolySpear |
| Shambler's Club | per-enemy stacking | StickySpore |
| Echo Knight's Blade | timed hit combo | EchoSlash |
| Pebble Shotsling | charge | ShotslingCharge, SlingPebble |
| Wispfire Bow | per-enemy brands | WispArrow, WispMote |
| Thornspitter | linked hazards | BushSeed (ThornBush now links vines) |
| Duelist's Longbow | stand-still focus | DuelArrow |
| Escapement | rhythm streak | EscapementRound |
| Pollen Cannon | planted turrets + right-click detonate | PollenShell, PollenFlower |
| Sunbarge Bow | charge | SunbargeCharge, SunbargeArrow |
| Corona Rifle | heat / overheat | CoronaBullet |
| Sextant Gun | 3-target triangle | SextantBullet |
| Last Rites | every 7th shot | RiteShard, RiteBell |
| Jackal Fangs | lodge + right-click rip | JackalFang |
| Hollow Longbow | delayed replay | HollowEcho |

Removed (replaced by the above): SeedRound, OrbitingKhopesh, SunArrow, CoronaRound, SextantRound. Sprites: `tools/sprites/generate_rework1.py`.

## Batch 2: wave 6 magic and summon
| Weapon | Mechanic type | New projectiles |
|---|---|---|
| Geode Wand | shatter / wall clusters | GeodeCrystal, GeodeShard |
| Wisp Lantern | channel: gather, release | LanternChannel, LanternWisp |
| Wildgrowth Tome | ground crawler + proximity mines | GrowthVine, VineBloom |
| Feint Tome | build-up + right-click volley | FeintBlade |
| Chrono Spark | rewind along its path | ChronoBolt |
| Bloomheart Staff | heal / overgrowth meter + right-click | HeartPetal, BloomBurst |
| Book of the Dead | kills raise allies | TombHand, RisenMummy |
| Duskflare Tome | alternating marks, combo proc | DuskFlare, DuskMoth |
| Atlas of Elsewhere | right-click portals | AtlasPortal, AtlasBolt |
| Scripture of Silence | stack verses on one sigil | ScriptureSigil |
| Twigsnap Wand | split / ground snares | SnapTwig |
| Phantom Quill | delayed line strike | PhantomQuillBolt, DelayedLine |
| Sunstaff | channel: grow, fling | HeldSun |
| Burrowling Staff | eruption debris | DirtClod |
| Keeper's Censer | homing flames + burning aura | KeeperFlame |
| Mossling Staff | every 4th bite roots | MossGlob |
| Squire's Banner | your hits rally the squires | SquireLance |
| Clockwork Sentry Rod | synchronized volleys on the beat | ClockBolt |
| Pod Staff | stockpile, then salvo | PodSeed |
| Canopic Staff | soul collection → spirit | CanopicCurse, CanopicSpirit |
| Mothlight Staff | form swap: shooter / diver | MothScale |
| Compass Rose Staff | converging sweep needles | CompassNeedle |
| Choir of the Forsaken | choir-size hymn | ChoirNote, HymnRing |
| Wraithbell | knell stacks → doom | KnellRing |
| Drone Remote | right-click focus mark | RemoteLaser |
| Shade Whip | 3-hit shade burst | ShadeBurst |

Removed (replaced by the above): HealPetal, Duskflare, PulsingSun. The minion and sentry classes moved from `Wave6Friendly.cs` to `Wave6Rework2.cs` with the same names, so summoned minions and placed sentries carry over. Sprites: `tools/sprites/generate_rework2.py`.

## Batch 3: wave 5 (deepening pass)
Wave 5 already met the rework bar (every weapon has its own projectile; most have a real mechanic: wind-up, lunge, heat, motes, replays, growth stages). The 11 that only fired something got a second layer:

| Weapon | Added |
|---|---|
| Glowcap Mace | Swing through a bouncing cap to bat it at the nearest enemy (double damage) |
| Riptide Trident | Every third thrust surges you forward, briefly untouchable |
| Spore Mortar | Right-click detonates every bomb you have out |
| Sidewinder | Three bites on one enemy in 3 s constrict it (slow + sand burst) |
| Kaleidoscope | All three bullets of a volley on one enemy burst into a prism |
| Comet Caller | Comets landing on the last crater chain; the fourth calls three more |
| Frostbore Rifle | Bullets crossing another bullet's frozen trail are frostbitten (+35%, freeze) |
| Hourglass of Sand | Landed grains pile up; right-click collapses the pile into a sandstorm |
| Nova Tome | Two touching stars fuse into a bigger one |
| Bubble Prison | A bubble on an already trapped enemy pops it at once, ×3 |
| Inkwell | Pots landing on your puddle feed it (wider, stronger, refreshed; up to 3) |

Left as they were: the whips (they already have tag mechanics: spores, chorus, Fortissimo's crescendo) and every other wave 5 weapon.

## Batch 4: wave 4 (deepening pass)
Like wave 5, wave 4 already had its own projectile on every weapon. Kept as they were: Epilogue (chapters), Crescendo, Aria (verses), the three "random earlier weapon" items, the whips (tag effects), Echo Legion and First Summoning. The other 15 got a second layer:

| Weapon | Added |
|---|---|
| Sickle Pair | Every third throw sends both sickles out in a crossing X |
| Mirage Khopesh | Swinging while moving fast leaves three crescents along your path |
| Prism Lance | Every fourth thrust fires a long prism ray |
| Reverberating Chakram | Right-click while it's out: a ring of sound bursts from it (once per throw) |
| Overgrowth | Three vines on one enemy in 2 s snare it |
| Sap Flinger | Landed globs leave slowing sap puddles (up to 3) |
| Spectrum Repeater | All three colours on one enemy in 2 s: white burst |
| Thunderhead Launcher | Right-click: every cloud strikes the enemy nearest the cursor, then fades |
| Spiral Shot | Continuous fire widens the helix (3 steps, +15% each) |
| Dune Tome | Tornadoes grow with every new enemy they grind |
| Refraction Staff | Each bounce: +25% damage and a prism bolt at the nearest enemy |
| Soul Lantern | Kills while it circles you add 1 s and a burst of soul bolts |
| Chain Codex | The last link bursts, bigger for longer chains |
| Bloom Sceptre | Casting on your bud feeds it (up to twice, +4 petals each) |
| Pinecone Sentry Staff | Every fifth pinecone is a cluster of four |

New projectile: SapPuddle (`tools/sprites/generate_rework4.py`).

## Batch 5: waves 1–3 (deepening pass)
These are the earliest weapons, and many already had a mechanic: Rhythm Blade's timing, Rimecleaver's shatter, Metronome, Requiem, Doppelganger's mirrored bullets, Astrolabe Rifle's star links, Ember Rapier, Mirrorbreaker, Paradox Lens, the Grand Pendulum, and the Erratum and Starlace whips. Those stay. The other 13 got a second layer:

| Weapon | Added |
|---|---|
| Thornlash | Seeds that land take root and burst into thorns |
| Barkbow | Every fifth shot is a heavy log arrow (×2, pierces, seven splinters) |
| Thornpike | Tipper: hits at full reach deal 50% more |
| Acorn Slingshot | Each bounce before a hit adds 40% |
| Verdant Wand | Four leaves on one enemy in 3 s: leaf burst, +2 life |
| Shroomshot | Every eighth round is giant and leaves a spore cloud |
| Spore Wand | Casting inside your own cloud consumes it for five seeker spores |
| Tidebreaker | Every third swing fans out three waves |
| Briar Whip | Hits shed two splinters at nearby enemies |
| Starsplitter | Every fourth swing calls a star on every enemy near the cursor |
| Coda | Four unbroken swings build to a nine-note piercing finale |
| Bellmouth Blunderbuss | Point blank: +50% within 140 px of the muzzle |
| Hailstorm Repeater | Every sixth arrow calls a column of hail on the cursor |

No new sprites (Thornlash uses the shared delayed burst; the rest use existing projectiles).

## Rework summary
All six weapon batches and all three boss batches are done (v0.6.1–v0.6.5).
- **Weapons:** wave 6 was rebuilt (50 weapons with their own projectiles and mechanics). Waves 1–5 already had their own projectiles, so the shallowest 50 of them got a second mechanic; the rest were already deep enough and stay as they were.
- **Bosses:** all 11 original bosses were reworked. Eight got random attack order, two new attacks, a desperation attack and locked, telegraphed dashes. Mimesis and The Original kept their own structure but gained a new echo and four new originals.

# Boss rework

The original bosses ran a fixed attack cycle with one phase change. Reworked bosses:
- **Random order:** the server picks each attack at random from the phase's pool, never repeating the last one.
- **New attacks:** two each, one from the start and one in phase two.
- **Desperation:** at 20% health they use a one-time signature attack (ai[3] / `Phase` = 2).
- **Fair telegraphs:** dashes and slams show a warning line first (`HTelegraph`, harmless). Rootwarden's dash direction is now locked when the line appears.

Shared tools live in `Content/NPCs/BossKit.cs` (server-side spawns, telegraphs, line beams, zones, rings, ground waves, falling hazards, `Pick`).

## Batch 1: pre-Hardmode bosses
| Boss | New attack | New phase-two attack | Desperation (20%) |
|---|---|---|---|
| Rootwarden | Thorn Lattice: three thorn beams cross where you stand | Canopy Slam: drops into the ground, shockwaves both ways | Overgrowth: root walls close in from both sides under seed rings |
| Gloomcap Sovereign | Fairy Ring: two rings of spore mines, each with one gap | Mycelium Spread: crawling ground waves and falling spores | Spore Bloom: three spinning spore arms and pulse rings |
| Mirage Matriarch | Quicksand: pits open where you're heading | Mirage Beams: every mirage aims a beam at you | Sandstorm: falling sand, sweeping lines, scarabs |
| Cinderbell | Ember Rain: warned droplets fall around you | Chime Cross: a turning cross of fire beams, twice | Death Knell: eight tolls with ember spirals |

Telegraphs added to old attacks: Rootwarden's Bark Charge, Gloomcap's Cap Slam, the Matriarch's Dune Sweep and Cinderbell's Bell Drop.

## Batch 2: early Hardmode bosses
| Boss | New attack | New phase-two attack | Desperation (20%) |
|---|---|---|---|
| Cantor of the Deep | Echo Chorus: sonic rings from three points around you | Tidal Surge: staggered horizontal water beams | Siren's Requiem: five warned dashes, each ending in a sonic ring |
| Refractor | Spectrum Lines: beams cut through you, each turned further round | Prism Cage: a box of light around you while prism bolts pour in | Total Internal Reflection: a spinning fan of three beams, twice, with prism rings |
| Rimeheart | Glacier Grid: a grid of ice beams over you | Frozen Charge: warned charges that leave dropping icicles | Absolute Zero: four turning frost beams, an icicle storm and a chilling aura |
| The Archivist | Margin Notes: ink zones written across two rows | Redaction: bars strike down the page, top to bottom | Burn the Archive: falling pages, crossed ink lines, page fans (plus a new dialogue line) |

Telegraphs added to old attacks: Cantor's Siren Dash and Refractor's Rainbow Dash (direction now locked when the line appears). Refractor and Rimeheart had only three attacks each; they now have five in phase two.

## Batch 3: the late bosses
- **Starfall Herald:** the full treatment.
  - New Starfall: columns of starlight fall from the outside in, the last on you.
  - New phase-two Supernova: three shock rings and a star burst after a visible charge-up.
  - Desperation, Last Light: meteors for five seconds while constellations form round you three times. It has its own dialogue line.
  - Star Lances dashes are locked and telegraphed.
- **Mimesis:** its design stays (echoes of vanilla bosses, then the mirror reflection, then Original Sin).
  - Attacks are now picked at random from its echoes, never twice in a row.
  - New echo, Probe Barrage (the Destroyer): probes blink in round you one by one and fire along their warning lines. The reflection mirrors them automatically.
- **The Original:** it now fights with the originals of all ten bosses, not six.
  - New originals: Fairy Ring (Gloomcap), Mirage Beams (Matriarch), Chime Cross (Cinderbell) and Prism Cage (Refractor).
  - Attacks are picked at random. Phase two still pairs each attack with another (index + 3), and First Sin still follows.
  - It has no separate desperation attack, because its First Sin phase (15%) already is one.

# v0.6.6: file restructure
- Split the 153 wave files into 675 files in ExampleMod's layout (see "File layout" near the top). No behaviour changed: same 970 classes, same class names, and the sprites regenerate pixel-identical.
- Single-use projectiles and buffs merged into their weapon's, item's or boss's file; shared ones moved to `Content/Projectiles` and `Content/Buffs`.
- Hook classes, templates and helpers moved to `Common/`.

# Wave 7 (v0.7)

100 weapons (25 per class) and 60 accessories, spread from the first day to after the Unwritten.
- Half the weapons (50) and half the accessories (30) are made from vanilla materials only; the rest use this mod's boss materials where they fit.
- Accessories are not upgrades of each other: each has its own mechanic.
- Shared state lives in `Common/Players/Wave7Player.cs` (per player) and `Common/GlobalNPCs/Wave7NPC.cs` (per-enemy marks, kept on the attacker's client).
- Sprites: `tools/sprites/gen7_*.py`.

## Melee (25)
V = vanilla materials only.

| Weapon | Tier | Recipe | Mechanic |
|---|---|---|---|
| Pebblebreaker | Start | V: stone, wood | Three hits crack an enemy; the third shatters it (150% burst and five bouncing pebbles) |
| Gale Saber | Pre-boss | V: copper or tin, feathers | Swings throw a gust that shoves enemies; hits stack Tailwind (5% melee speed, 6% move speed, up to 5; lost when hurt) |
| Slimesplitter | Pre-boss | V: gel, silver or tungsten | Hits may split off a slime glob that hops to another enemy; kills split two |
| Tremor Cleaver | Post-Burrowmother | Loamhide | Hits send ground tremors both ways that follow the terrain and toss enemies up |
| Waxwick Dirk | Post-Lanternkeeper | Wisp Wax | Three hits light an enemy's wicks: it ignites and four homing wisp flames fly out |
| Cratermaker | Post-evil boss | V: meteorite | Hits scale up to double while falling; right-click midair to dive and blast a crater on landing |
| Ossuary Pike | Post-Skeletron | V: bone, iron | Spear; hits may burst a bone hand under another enemy, kills burst three |
| Brimstone Disc | Post-Skeletron | V: hellstone | Returning disc that gets 15% stronger per hit; the fifth hit makes it erupt and return |
| Bramblespin | Post-Verdant Colossus | Thornhide | Yoyo that drops thorn caltrops (up to 6) |
| Barkbiter | Post-Verdant Colossus | Thornhide | Hits grow bark (+2 defense each, up to 5); at 5 the next swing sheds six bark shards |
| Undertow | Early Hardmode | V: cobalt or palladium, shark fins | A wave flies out and drags enemies back to you; caught enemies take 25% more from the blade |
| Coral Halberd | Post-Cantor | Siren Scale | Spear; hits raise a coral spike from the ground under the target |
| Spectrum Katana | Post-Refractor | Prism Shard | Swings cycle red, green, blue; all three colours on one enemy within 2 s cut a prismatic star through it |
| Penitent Blade | Post-mech | V: hallowed, souls of light | Hits start a 2 s judgment; then a light blade falls for 30% of all damage you dealt that enemy meanwhile |
| Clockhand Blade | Post-Tick & Tock | Cog Alloy | Alternating quick tick and heavy tock (150%); tick→tock hits wind it (6% melee speed each, up to 4); the fourth wind springs eight cogs |
| Glacier Maul | Post-Rimeheart | Rime Shard | Four hits freeze an enemy for 2 s; hitting a frozen enemy shatters it (200% burst and ice shards); bosses take the burst instead |
| Mossheart Claymore | Post-Plantera | V: chlorophyte | Swings lob two seeds that grow into brambles (up to 6) |
| Footnote | Post-Archivist | Archive Fragment | Hits add footnotes (up to 5); right-click bursts every footnoted enemy for 40% per note |
| Thornbloom Scythe | Post-Heartbloom | Bloom Core | Hold to spin; speeds up over 2 s and throws petals at full speed |
| Wraith Reaver | Post-Plantera | V: ectoplasm, souls of night | Hits reap orbiting souls (up to 5); right-click sends them as homing spirits |
| Sunspear | Post-Dune Sovereign | Pharaoh's Gilt | Spear; thrusts fire a sun ray by day or three moon shards by night |
| Lihzahrd Crusher | Post-Golem | V: lihzahrd bricks, beetle husks | Hits drop three bouncing temple spike balls around the target |
| Eclipse Rend | Post-Penumbra | Penumbral Silk | Alternating dark and light swings; dark hits mark (up to 3), light hits burst the marks for 80% each |
| Coronal Edge | Post-Moon Lord | V: luminite, solar fragments | Hits build heat; full heat fires solar crescents; right-click (40%+) vents a flare that grows with the heat |
| Unwritten Verdict | Post-Unwritten | Godspark, luminite | Swings write "Thou" (beam), "Shalt" (star burst) and "Not" (freezes enemies and drops five judgment pillars) |

## Ranged (25)
Weapons that fire real ammo hook into the bullets and arrows they shoot through `IAmmoHooks` (`Common/Templates`) and `Wave7AmmoProjectile` (`Common/GlobalProjectiles`), so each weapon's effect stays in its own file.

| Weapon | Tier | Recipe | Mechanic |
|---|---|---|---|
| Farshot Sling | Start | V: wood, cobwebs | Stones deal 10% more per 8 tiles flown, up to double |
| Gelshot Blaster | Start | V: gel, iron | Uses gel; blobs stick and slow; every 5th shot is a spark that ignites and cashes in the gel (+20% per glob) |
| Tinkerer's Scattergun | Pre-boss | V: iron, lenses | Four pellets; +50% within 10 tiles |
| Burrow Bow | Post-Burrowmother | Loamhide | Arrows that hit the ground burrow and burst up under the nearest enemy |
| Swarmstring | Post-Queen Bee | V: bee wax, stingers | Hits sting (+4% arrow damage each, up to 5) and may release a bee |
| Candlelight Pistol | Post-Lanternkeeper | Wisp Wax | Bullets drop up to three wisp embers that hover, then seek enemies |
| Frostbite Blowgun | Pre-boss (snow) | V: ice, flinx fur | Uses seeds; chills; three hits in 3 s freeze for 1 s |
| Magma Repeater | Post-Skeletron | V: hellstone | Wooden arrows become fire arrows; floor hits leave magma pools |
| Bellows Cannon | Post-Cinderbell | Ember Bronze | Right-click pumps (up to 5); the slug deals +30% per pump and bursts at 3+ |
| Briarlash Crossbow | Post-Verdant Colossus | Thornhide | Hits with a wall right behind the enemy pin it for 1 s and deal +50% |
| Nightjar Rifle | Early Hardmode | V: cobalt or palladium, souls of night | +20% at night; every 6th night shot adds a homing moon bolt |
| Riptide Speargun | Post-Cantor | Siren Scale | Tethered harpoon; right-click reels light enemies in for 200% or pulls you to heavy ones |
| Refraction Longbow | Post-Refractor | Prism Shard | Right-click places a prism; arrows through it split into three bolts |
| Gatling Crank | Post-mech | V: mythril or orichalcum, illegal gun parts | Spins up to 4x fire rate over 3 s; overheats after 6 s for 2 s |
| Pocketwatch Revolver | Post-Tick & Tock | Cog Alloy | Six shots then a reload; shots on the watch's tick crit; the 6th pierces |
| Avalanche Launcher | Post-Rimeheart | Rime Shard | Shell breaks into five snowballs that grow as they roll (up to 3x) |
| Seraph Longbow | Post-mech | V: hallowed, souls of light | Three halos on an enemy call a light pillar (150%) |
| Overgrowth Shotgun | Post-Plantera | V: chlorophyte | Pellets plant seeds; 2 s after the last, they sprout in a thorn burst |
| Marginalia Crossbow | Post-Archivist | Archive Fragment | Hits annotate; hitting an annotated enemy sends an ink bolt to another annotated one |
| Nectar Sprayer | Post-Heartbloom | Bloom Core | Gel spray; coated enemies take +15% ranged; puddles heal you while you stand in them |
| Spectral Arbalest | Post-Plantera | V: ectoplasm, souls of fright | Arrows pass through walls and drift toward enemies |
| Sandstorm Rifle | Post-Dune Sovereign | Pharaoh's Gilt | Hits pack sand (slows); 10 layers bury the enemy for 300% |
| Mycelial Sniper | Post-Plantera | V: shroomite | Bullets leave a 2 s spore trail that bursts on contact |
| Longitude | Post-Cartographer | Starchart Vellum | Hits plot points; the 4th joins all four with beams (150%) |
| Vortex Cascade | Post-Moon Lord | V: luminite, vortex fragments | Hits split into two seeking shards, which split again when they break |

## Magic (25)
Held (channelled) spells share `W7.Channel` and `W7.Cursor` (`Common/Utilities/W7.cs`): they drain mana while held and sync the cursor in multiplayer.

| Weapon | Tier | Recipe | Mechanic |
|---|---|---|---|
| Tinderwand | Start | V: wood, torches | Bouncing sparks ignite; +15% vs burning; burning kills scatter three sparks |
| Glass Wand | Start | V: glass, fallen star | Glass bolt shatters into four shards on any impact |
| Wishing Wand | Post-Eye of Cthulhu | V: fallen stars, gold or platinum | Stars circle the cursor (up to 5); right-click launches them as homing stars |
| Loamcaller | Post-Burrowmother | Loamhide | An earth pillar rises under the cursor and throws enemies up |
| Candlelight Codex | Post-Lanternkeeper | Wisp Wax | Held wisp-fire stream that lengthens from 6 to 30 tiles over 2 s |
| Siphon Rod | Post-evil boss | V: demonite or crimtane, shadow scales or tissue | Held tether to the enemy near the cursor; ramps 50%→200% over 3 s; heals 1 life every half second |
| Heatshimmer Tome | Post-Matriarch | Mirage Silk | Each cast leaves a mirage that recasts the bolt half a second later |
| Necromancer's Primer | Post-Skeletron | V: bones, book | Bouncing skulls; kills raise a homing skull |
| Brimfire Censer | Post-Skeletron | V: hellstone | Lingering fire clouds; +50% per overlapping cloud |
| Carillon Staff | Post-Cinderbell | Ember Bronze | Bells hang where cast (up to 4); each new bell rings the others for shockwaves |
| Twilight Duality | Early Hardmode | V: spell tome, souls of light and night | Alternating light and dark orbs; when opposites touch they fuse for 300% |
| Abyssal Conch | Post-Cantor | Siren Scale | Bubbles trap light enemies and float them up (2 s, +20% magic damage); bosses take 150% |
| Spectral Lattice | Post-Refractor | Prism Shard | Bolt jumps three times, cycling burn, poison and chill |
| Geomancer's Prism | Early Hardmode | V: crystal shards, mythril or orichalcum | Plants crystals (up to 3) that shoot shards for 5 s |
| Fairy Ring Staff | Post-mech | V: hallowed, pixie dust | A ring that shrinks over 3 s; damage rises from 60% to 200% as it closes |
| Repeating Hymn | Post-mech | Echo Crystal | Each cast also re-fires your last three casts at 50% |
| Blizzard Codex | Post-Rimeheart | Rime Shard | Held blizzard at the cursor that widens over 3 s and chills |
| Photosynthesis Tome | Post-Plantera | V: chlorophyte, spell tome | Three leaves; damage follows the light around you (70%–140%) |
| Erasure | Post-Archivist | Archive Fragment | Held beam that erases up to 30 defense (as armor penetration for all your hits) |
| Séance Tome | Post-Plantera | V: ectoplasm, spell tome | Wall-passing bolts; magic kills while held release a hunting spirit |
| Sun Disc Scepter | Post-Dune Sovereign | Pharaoh's Gilt | Hold to grow a sun at the cursor (up to 3x); release to drop it (up to 300%) |
| Moth Lantern Tome | Post-Penumbra | Penumbral Silk | A lantern with five moths that dive at enemies near it |
| Cartographer's Quill | Post-Cartographer | Starchart Vellum | Hold to draw a line with the cursor; release to burn it (150%) |
| Nebula Cradle | Post-Moon Lord | V: luminite, nebula fragments | A galaxy that pulls enemies in for 3 s, then collapses (250%) |
| Amen | Post-Unwritten | Godspark, luminite | A verse drifts to the cursor, rings three light waves, then detonates (300%) |

## Summon (25)
Minions use `W7Minion` (`Common/Templates`), a shared follow/target/attack loop on top of `FloatingMinion`. Whip tags implement `ISummonTag`, so each tag's effect lives in its whip's file; `Wave7NPC` calls it for every minion or sentry hit. Enemy marks from sentries (webbed, lured, cursed, pinned) each add their bonus to summon damage.

| Weapon | Tier | Recipe | Mechanic |
|---|---|---|---|
| Acorn Squirrel Staff | Start | V: acorns, wood | A flying squirrel lobs bouncing acorns |
| Dragonfly Staff | Start | V: wood, fallen stars | A dragonfly darts straight through enemies |
| Leather Lash | Post-evil boss | V: leather, rope | Whip; tag +4, summon hits on tagged enemies crit 10% of the time |
| Mole Whistle | Post-Burrowmother | Loamhide | A mole tunnels unseen and bursts up under enemies |
| Candle Sentry Staff | Post-Lanternkeeper | Wisp Wax | Floating candle sentry; fires twice as fast while you're within 10 tiles |
| Apiary Staff | Post-Queen Bee | V: bee wax, hive blocks | Hive sentry that releases bees |
| Meteor Shard Staff | Post-evil boss | V: meteorite | A meteor shard circles above enemies and crashes down in a fire burst |
| Skull Lantern Staff | Post-Skeletron | V: bones, torches | A burning skull charges through enemies and sets them on fire |
| Magma Wisp Staff | Post-Skeletron | V: hellstone | A wisp hovers over enemies and rains molten drops |
| Bellrope Whip | Post-Cinderbell | Ember Bronze | Whip; tag +6, every 5th summon hit on a tagged enemy rings a shockwave |
| Silkspinner Staff | Early Hardmode | V: spider fangs, cobwebs | Spider sentry; webs slow and add +15% summon damage taken |
| Anglerfish Staff | Post-Cantor | Siren Scale | Biting anglerfish; enemies near its lure take +10% summon damage |
| Prism Familiar Staff | Post-Refractor | Prism Shard | A floating prism fires beams that split in three on hit |
| Unicorn Foal Staff | Post-mech | V: hallowed, unicorn horns | A charging foal that leaves a damaging rainbow trail |
| Chainmail Whip | Post-mech | V: mythril or orichalcum, chains | Whip; tag +8, spread to every enemy within 8 tiles of the one you hit |
| Pendulum Sentry Staff | Post-Tick & Tock | Cog Alloy | Floating sentry that swings a heavy blade beneath it |
| Snowman Sentry Staff | Post-Rimeheart | Rime Shard | Snowman throws chilling snowballs; every 4th is a big bursting one |
| Flytrap Staff | Post-Plantera | V: chlorophyte, vines | Flytrap sentry snaps at enemies within reach; kills heal you 5 |
| Thornbloom Lash | Post-Heartbloom | Bloom Core | Whip; tag +10, summon hits on tagged enemies may throw a petal |
| Haunted Lantern Staff | Post-Plantera | V: ectoplasm, souls of night | A ghost sweeps back and forth through enemies, ignoring walls |
| Sphinx Sentry Staff | Post-Dune Sovereign | Pharaoh's Gilt | Sphinx sentry fires glyphs that curse (+10% summon damage taken) |
| Duskwing Staff | Post-Penumbra | Penumbral Silk | A light-and-shadow moth pair; hits from both sides within a second deal +50% |
| Surveyor Sentry Staff | Post-Cartographer | Starchart Vellum | Drone sentry beams enemies and pins them (+15% summon damage taken) |
| Constellation Staff | Post-Moon Lord | V: luminite, stardust fragments | Star minions shoot star shards and are linked by burning constellation lines |
| Prime Seed Staff | Post-Original | Origin Fragment | Cycles every 5 s between dashing, shooting and bursting at enemies |

## Accessories (60)
Accessories set a flag on `Wave7AccessoryPlayer` (`Common/Players`), which holds all their effects; each accessory is its own small file (base class `W7Accessory`).

| Accessory | Rarity | Recipe | Effect |
|---|---|---|---|
| Lucky Pebble | White | V | 3% chance for any hit to deal double damage |
| Feather Anklet | Blue | V | Hold Up while falling to glide down slowly; You take no fall damage while gliding |
| Static Coil | Blue | V | Running builds a static charge over 3 seconds; Your next hit at full charge arcs lightning to another enemy |
| Bandolier | Blue | V | 15% chance not to consume ammo |
| Mana Thimble | Blue | V | Your first spell after 3 seconds without casting costs no mana |
| Hunter's Whistle | Blue | V | Whip hits make your summons deal 10% more damage for 3 seconds |
| Mushroom Charm | White | V | +3 life regeneration while standing still |
| Sandbag Belt | White | V | Immune to knockback; 5% slower movement |
| Firefly Locket | Blue | V | Critical hits release a firefly that seeks out another enemy |
| Bone Dice | Green | V | Every hit rolls a die: a six deals 50% more damage, a one deals 20% less |
| Heartbeat Drum | Blue | V | Every 15th hit heals you 5 life |
| Obsidian Heart | Orange | V | Enemies that touch you catch fire; Getting hurt gives you 10% more damage for 2 seconds |
| Granite Core | Blue | V | After 5 seconds without attacking, your next hit is a critical hit for 50% more damage |
| Cactus Shell | White | V | Enemies that touch you are pricked: you deal 8% more damage to them for 4 seconds |
| Gold Tooth | Blue | V | Enemies you kill drop 25% more coins |
| Marble Laurel | Blue | V | 1% more damage for every 5% of life you're missing, up to 15% |
| Rooted Sandals | White | Heartwood | While standing on grass: +2 life regeneration and +4 defense |
| Acorn Locket | White | Heartwood | Kills have a 10% chance to drop a heart |
| Quake Boots | Green | Loamhide | Landing after a fall of more than 10 tiles sends out a quake; The longer the fall, the bigger the quake |
| Mycelial Network | Green | GlowcapFiber | Your hits plant spores in enemies, up to 5; Each spore deals 3 damage per second |
| Wisp Ward | Green | WispWax | A wisp circles you and burns away one enemy projectile every 10 seconds |
| Mirage Cloak | Green | MirageSilk | After you're hurt, enemies lose track of you for 2 seconds |
| Ember Pouch | Orange | EmberBronze | Burning enemies that die spread hellfire to the enemies around them |
| Briar Mantle | Orange | Thornhide | Below half life: +8 defense, and your hits poison enemies |
| Crystal Heart Locket | LightRed | V | Once every 20 seconds, a hit on you is halved and shatters into crystal shards |
| Pixie Charm | Pink | V | 20% longer flight time |
| Venom Gland | LightRed | V | Melee and whip hits inflict Venom |
| Titan Grip | Pink | V | 12% more melee damage and 25% more melee knockback; 10% slower melee attacks |
| Retaliation Spring | Pink | V | After you're hurt, your next hit within 3 seconds deals 30% more damage |
| Arcane Prism | Pink | V | Killing an enemy with magic refunds half the mana cost of your weapon |
| Frost Core Pendant | LightPurple | V | Your hits have a 20% chance to chill enemies; Chilled enemies deal 10% less contact damage to you |
| Phoenix Plume | Pink | V | While flying, you leave a trail of fire |
| Sunleaf Bloom | Lime | V | +3 life regeneration in bright daylight on the surface |
| Turtle Shell Pendant | Lime | V | Falling below a quarter of your life grants 20 defense and 15% damage reduction for 5 seconds; Can only happen once a minute |
| Ectoplasm Veil | Yellow | V | 10% chance for an enemy projectile to pass through you harmlessly |
| Beetle Carapace | Yellow | V | Every hit you take hardens your shell: the next hits deal 15% less, stacking to 45%; The shell softens 5 seconds after your last hit |
| Lunar Compass | Red | V | 4% more damage for each class of weapon you've hit with in the last 5 seconds |
| Fragment Prism | Red | V | Every 10 seconds the light shifts: 15% more melee, then ranged, then magic, then summon damage |
| Tidepool Charm | Pink | SirenScale | In water or rain: 15% faster movement and +2 life regeneration |
| Duelist's Sash | Pink | ValorShard | While only one enemy is within 30 tiles: 12% more damage and +6 defense |
| Challenge Gauntlet | Pink | ValorShard | Bosses take 8% more damage from you; You take 8% more damage from bosses, and from enemy projectiles while a boss is alive |
| Spectrum Lens | Pink | PrismShard | Every third hit is prismatic: 25% more damage and ignores 10 defense |
| Gearbox | LightPurple | CogAlloy | 8% faster attacks for 3 seconds after you switch weapons |
| Echo Charm | LightPurple | EchoCrystal | Hits have a 1 in 7 chance to echo a moment later for 40% damage |
| Tuning Peg | LightPurple | EchoCrystal | Hitting the same enemy again within a second adds 2% damage, up to 20%; Switching targets starts over |
| Permafrost Band | LightPurple | RimeShard | Your first hit on each enemy chills it; Chilled enemies take 12% more damage from you |
| Snowglobe | LightPurple | RimeShard | Every 15 seconds, if enemies are close, a frost nova freezes them for 1 second; Bosses aren't frozen, but still take the hit |
| Index Card | Yellow | ArchiveFragment | 2% more damage for each kind of enemy you've hit in the last 10 seconds, up to 10% |
| Errant Quill | Yellow | ArchiveFragment | Critical hits leave an ink glyph that bursts a second later for 50% damage |
| Pollinator's Wreath | Yellow | BloomCore | Your summons' hits heal you 1 life, once per second |
| Thorny Corsage | Yellow | BloomCore | Healing 10 or more life at once throws out four petals |
| Scarab Brooch | Yellow | PharaohsGilt | Getting hurt sends three golden scarabs after your enemies |
| Sand Timer | Yellow | PharaohsGilt | Every 30 seconds, your attacks are 20% faster for 5 seconds |
| Comet Tail | Yellow | StarlitPlume | Falling fast leaves a trail of stardust that seeks out enemies |
| Plume Quill | Yellow | StarlitPlume | Magic critical hits throw a homing star |
| Penumbral Shroud | Cyan | PenumbralSilk | While you stand in darkness: 15% more damage and 5% more critical strike chance |
| Meridian Line | Red | StarchartVellum | Projectiles that have travelled more than 25 tiles deal 20% more damage |
| Looking Glass | Purple | MirrorEssence | Every 6 seconds, your next hit lands twice as hard |
| Primordial Ember | Purple | OriginFragment | 10% more damage; Your hits have a 20% chance to inflict a random debuff |
| Godspark Locket | Purple | Godspark | 12% more damage and 8% more critical strike chance; Every 10th hit calls down a godspark for triple damage |

# v0.7.1: fixes and Original-tier reworks
- **Beam fix (all beam attacks):** `W5Beam` limited its damage to "the first few ticks" by counting every collision check instead of every tick, so with several enemies, critters or many beams around, most of its hits were dropped. It now counts ticks.
- **Cartographer's Quill:** didn't deal damage. The drawn line itself is now the damaging projectile: on release it burns for 20 ticks, hits every enemy along it once (150%) and electrifies them.
- **The First Blade:** every swing sweeps a rainbow arc that follows the blade and cuts everything it passes through (like the Terra Blade and True Excalibur swings), and fires 2 to 5 random signature attacks of the later swords.
- **Primordial Bow:** 3 to 5 random mod arrows per shot; each of those that hits calls two more arrows down from the sky onto the target.
- **Codex of Firsts:** after the "Nature Selection" bow template in the author's Everlasting mod. Each cast (now slower, 36 ticks) calls 3 or 4 spectral copies of the mod's other tomes and staves. Each copy appears near you, aims at the cursor, casts its own spell twice (35%), then hurls itself at the cursor and breaks into a ring of four of that spell (20%).
- **First Summoning:** now a small copy of The Original running the boss's attack loop against enemies: all ten attacks (Root Eruption, Sonic Rings, Ink Lines, Frost Beams, Constellation, Fairy Ring, Mirage Beams, Chime Cross, Prism Cage, Mirror Walls), always two at once like phase two, with First Sin's homing shards after each. Idles beside you when no enemy is near. Uses two minion slots.
- **v0.7.2, The First Blade's swing:** the arc was centred on the player instead of the hand and reached past the blade tip, so part of it showed below the sword. It is now a single crescent sprite (like the Terra Blade and True Excalibur slashes) that pivots on the hand, is exactly as long as the blade, trails behind its edge and fades when the swing ends.
- **v0.7.3, sword slash template:** `Common/Templates/SwordSlash.cs` is a Terra Blade / Excalibur style energy slash (code and sprite `Content/Projectiles/SwordSlash.png` by the mod's author, from Everlasting's SlashProjectile, following vanilla's Excalibur drawing). Swords can opt in by subclassing it (colours, size and hit count are overridable) and calling `SwordSlash.Spawn` from Shoot. The First Blade uses it now: a True Excalibur sized slash whose colours cycle through the rainbow, with no hit limit. The previous crescent sprite was removed.
- **v0.7.4, slashes for 34 swords:** `SwordSlash` now has a registry: each subclass names its sword (`Sword`), and `SwordSlashGlobalItem` spawns that slash at the start of every normal swing (right-click specials don't slash), so no sword's own code changed. A slash hit runs the sword's own ModifyHitNPC/OnHitNPC, so cracks, frost, footnotes, combos and the like still build when the slash lands the hit (it shares the melee hit cooldown with the blade, like vanilla). Each sword's slash class sits in its own file and only sets colours, size and hit count.
  - Pre-Hardmode (smaller): Wickblade, Sandstride Scimitar, Forgebrand, Rhythm Blade, Barkbiter.
  - Hardmode: Echo Cleaver, Echo Knight's Blade, Undertow, Tidebreaker, Glimmer Saber, Spectrum Katana (red/green/blue with the swing), Clockhand Blade, Penitent Blade, Rimecleaver, Footnote, Wraith Reaver, Petalstorm, Mossheart Claymore, Overgrowth, Palimpsest, Khopesh of Kings, Starsplitter, Umbra Edge, Eclipse Rend (gold on light swings, violet on dark), Eventide (sun by day, moon by night).
  - Late game (True Excalibur size): Meridian, Coronal Edge (whitens with heat), Epilogue, Coda, Mirrorbreaker, Genesis, Unwritten Verdict, Apotheosis, The First Blade (rainbow). Genesis, Unwritten Verdict, Apotheosis and The First Blade hit without limit.
  - Not given one: clubs, hammers, maces, axes, cleavers, dirks, sickles and the earliest swords.

# v0.7.5: playtest feedback, first stretch (start to Rootwarden)
- **Bursts knock enemies away (all bursts):** `W5Burst` never set a hit direction, and since it doesn't move, Terraria knocked everything to the right, sometimes into the player (Pebblebreaker's shatter). It now pushes away from the burst's centre, or away from the player for an enemy at the centre. Pebblebreaker's pebbles also knock away from the player.
- **Enemy shots stop at walls:** regular enemies' shots (Sapling Sprite and 14 others) now collide with tiles. Enemies that phase through walls (Bell Wraith, Dust Devil, Fallen Seraph, Ink Phantom, Lamp Wisp, Meteor Wisp, Void Watcher) keep phasing shots. Boss projectiles are unchanged.
- **Farshot Sling:** held out and aimed like a gun (sprite turned to match) and uses the new **Stone Pebble** ammo (`Content/Items/Ammo`): 25 pebbles from one stone block, by hand.
- **Gale Saber:** Tailwind is now a buff (shows the time left and the stack count with its bonuses). Tooltip reformatted: "For each stack of Tailwind: 5% faster melee and 6% faster movement".
- **Pebblebreaker:** tooltip rewritten ("Hitting an enemy cracks it / The third crack shatters it...").
- **Acorn Squirrel:** only auto-targets enemies that it or you can see. If it loses sight of its target, it flies to the nearest open air with a clear throw (searching up to 30 tiles round the target, `W7.FindFiringSpot`); with no such spot it gives up for 1.5 s and returns to you. A commanded target is still chased through walls and pelted with acorns that pass through tiles. `W7Minion.PickTarget` lets other minions do the same later.

# v0.8.0: progression rework (biome gates, factions, vanilla scaling, vanilla boss materials)
From the playtest after the Eye of Cthulhu: the mod's bosses felt optional and too much gear landed after Rootwarden. The full map is in `docs/PROGRESSION.md`; this is the code side.
- **Config:** `Common/Configs/ProgressionConfig.cs` (server side): `BiomeGates` (on), `FactionBonus` (20%), `VanillaBossScaling` (100%).
- **Keys:** `Common/Systems/ProgressionKeys.cs` lists the 18 key bosses (`Key` enum) with their NPC, defeated flag, material and faction Bestiary tags.
- **Biome gates:** `Common/Systems/BiomeGateSystem.cs` (the nine gates, their zones, per-world "already past it" flags set on the first tick of an old world, saved and synced) and `Common/Players/BiomeGatePlayer.cs` (exposure, the Unwelcome debuff `Content/Buffs/Unwelcome.cs`, a share-of-max-life drain after a 3 s grace, custom death text).
- **Factions:** `Common/Systems/FactionSystem.cs` works out each weapon's keys from recipes (`PostAddRecipes`) and boss drops and bags (first world load), and each NPC's keys from its Bestiary entry (lazily). `FactionGlobalItem` (direct hits, tooltip line) and `FactionGlobalProjectile` (remembers the source item; projectiles spawned by projectiles inherit it, so minion and sentry shots count).
- **Vanilla boss scaling:** `Common/GlobalNPCs/VanillaBossScaling.cs` multiplies life and damage in `ApplyDifficultyAndPlayerScaling` for every part of each vanilla boss; `VanillaBossProjectileScaling` scales hostile projectiles whose source is a scaled boss.
- **Vanilla boss materials:** ten new materials in `Content/Items/Materials` (Crowned Gel, Watcher's Iris, Shadow Antler, Cursed Marrow, Fleshbound Sinew, Royal Gelatin, Bulb Petal, Tempest Fin, Radiant Wingscale, Eldritch Sigil), dropped by `Common/GlobalNPCs/VanillaBossMaterials.cs` (not in Expert) and added to the bags. Sprites: `tools/sprites/gen8_progression.py`.
- **Weapon moves:** 37 weapons gained one of those materials and the stats of their new step (table in PROGRESSION.md). Five of them dropped Heartwood, so Heartwood feeds 12 weapons, down from 17.
- Boss summoning is untouched; it's the next discussion.
- **v0.8.1:** Barkbow stays as it is. Woodpecker Repeater keeps its stats but its recipe now needs 6 Watcher's Iris (and 6 Heartwood instead of 10), so it's locked behind the Eye of Cthulhu.
- **v0.8.2, finding the bosses:** gate messages and the Unwelcome tooltip add the summon hint (`ProgressionKeys.SummonItem`/`SummonHint`). `Common/Systems/BossAnnouncements.cs` posts a one-time line when each gate boss becomes available (saved per world). `Common/Systems/AbandonedStructures.cs` adds a world generation pass (before Final Cleanup) with one structure per gate boss: open chests for the four pre-Hardmode ones, a `SealedReliquary` tile (unbreakable, right-click says it's sealed) for the five Hardmode ones, saved by position and turned into gold chests with the loot on the first tick in Hardmode. `Common/GlobalNPCs/SummonMaterialDrops.cs` gives eight new summon materials (Rootknot, Burrow Tuft, Wisp Cinder, Prism Mote, Tarnished Crest, Rime Splinter, Withered Petal, Starshard) to the creatures of each area. Summon recipes fixed so none depends on its own gate; Gloomcap now needs the Eye of Cthulhu. All summon tooltips are Where / When / Requires.
- **v0.8.3, structures redesigned:** each abandoned structure is now its own text blueprint in `Common/Systems/StructureBlueprints.cs` (blocks, walls, slopes, platforms, torches, gemspark accents, chest cell), built by `Blueprint.Build`. `AbandonedStructures` checks that every cell it touches is natural ground or air before building, and records every structure. `StructureMapLayer` draws the boss's summon item on the map at each structure (since v0.9.3 shown from the start, even on unexplored map).
- **v0.8.4:** Rootwarden's shrine is placed 45–220 tiles from spawn (anywhere else only if there's no room). The Starfall Herald's observatory now sits on its own floating island (grass, dirt, a cloud underside), generated at space height in open sky (`AbandonedStructures.SkyIsland`).
- **v0.8.5, Burrowmother's warren:** the den is now 56 tiles wide with two platform levels and topaz lamps, dug under the spawn point near the bottom of the underground layer (`AbandonedStructures.Warren`). Five tunnels wind out of it (two sideways, two diagonal, one down) into the caverns, each ending in a small chamber with two pots and a torch. If no spot there is clear of other structures and liquid, it's built anyway as a last resort.
- **v0.8.6, placement fixes and Gloomcap's house:** structures are placed in stages until they fit (`AbandonedStructures.Stages`): strict, then cutting whole trees (`CutTrees`) with rougher ground allowed, then looser biome and spacing rules, then a sweep of every column. `SurfaceY` skips floating islands (a solid layer high in the sky with open air under it), so surface structures can't land on them; the Matriarch's ruin checks for hardened sand and sandstone under the sand so beaches don't count as desert. New: Gloomcap Sovereign's mushroom house (`StructureBlueprints.Gloomcap`), built into a glowing mushroom biome, with the Luminous Spore Bulb, mushrooms, lenses and potions; Gloomcap is announced after the Eye of Cthulhu. The Herald's island retries lower if no high spot is free.
- **v0.8.7, one mushroom house:** the house was being built again and again because its chest couldn't be placed (the floor was mushroom grass placed over air, which Terraria refuses), and a failed chest made the placer try somewhere else. Now `Finish` always counts a built structure as done (it clears the spot and gives it a solid floor if the chest won't go in), the house's floor is mud, and the house is placed once, in the glowing mushroom biome nearest the spawn point, searching one column left then one column right outward from the middle.

# v0.9.0: progression lines
The eleven off-path bosses form three optional lines (map and tables in `docs/PROGRESSION.md`).
- **Data:** `Common/Systems/ProgressionLines.cs` (`Line` enum, bosses, keys, cores, the `Holding` / `HoldingAllKeys` recipe conditions, the `Reward` recipe helper) and `LineAnnouncements` (one-time chat line after each line boss; worlds from before v0.9 skip bosses already beaten).
- **Items:** `Content/Items/Lines`: eight keys and three cores (`LineItem` template), three Attunements (`AttunementItem` template). Drops: `Common/GlobalNPCs/LineDrops.cs`, in every mode.
- **Hard links:** Siren Conch, Frigid Locket, Forbidden Index, Cartouche of Kings and Mossy Effigy recipes need the previous boss's key held (`AddCondition`). The last boss of each line needs none.
- **Attunements:** `Common/Players/AttunementPlayer.cs` (unlock/toggle, saved per player; Rhythm, Annotate and Spore on hits by any of this mod's weapons and their projectiles, using `FactionGlobalProjectile.sourceItem`), `Common/GlobalItems/AttunementGlobalItem.cs` (tooltip lines), `Content/Buffs/Annotated.cs`.
- **Weapons:** twelve line rewards (Melee: Bellringer, Final Chapter, Mothwing Scythe; Ranged: Harmonic Repeater, Redacted Rifle, Sporestorm Bow; Magic: Score of Hours, Last Edition, Overgrowth Codex; Summon: Metronome Lash, Bookbinder's Lash, Mothsilk Lash). Sprites: `tools/sprites/gen9_lines.py`.
- Cinderbell joins the boss announcements (after Skeletron).
- **v0.9.1, tooltip and accessory pass:** every one-line accessory got a stronger effect, a stat bonus, or both (numbers in the item tooltips; added stats in `Common/GlobalItems/AccessoryBonuses.cs`). Reworks: Polymath's Spark (class switching strikes for 100% and gives Polymath Focus, all four classes within 8s release a 300% burst), Mimic's Mask (debuffs halved on you, copied back at 2x duration, x1.1 damage to debuffed enemies), Thornheart (5 charges, charged hits x1.25). Cooldown debuffs: Crystal Heart Locket, Wisp Ward, Polymath burst (`Content/Buffs/AccessoryCooldowns.cs`). All those tooltips, the line keys and cores, Blink Potion, Carillon of Rest, Living Ecosystem, Sunleaf Bloom and Annotated Codex now follow `docs/LOCALIZATION.md`.
- **v0.9.2, localization pass on every item:** all accessories, all 36 armor pieces and 12 set bonuses, all 39 buff potions (item and buff text), all 292 weapons and the three Attunements now follow `docs/LOCALIZATION.md`, with numbers read from the code (counters, chances, cooldowns, durations in seconds, ranges in tiles, "weapon damage" vs "the hit's damage", `+X%` additive vs `xN` multiplicative). No gameplay changed. Boss summons, bags, materials, trophies and line keys were already in the right format and were left as they were.
- **v0.9.4, accessory combos:** 18 new combos made at the Tinkerer's Workshop from two accessories plus one material (`Content/Items/Accessories/Combos`). Template `Common/Templates/ComboAccessory.cs` runs each part's own accessory code, stat bonuses and defense every tick, so the parts never drift from the originals, then adds a small synergy (`Common/Players/ComboPlayer.cs`). Holding Shift shows the parts' tooltips. Sprites are the two parts overlapped with a gold sparkle (`/home/claude/scripts/combos.py` lists names, parts, materials and synergies). Synergies that change a part: Gambler's Kit removes Bone Dice's bad roll; Miser's Tooth raises Gold Tooth to +50% coins.
- **v0.9.5, boss depth, first four:**
  - **Burrowmother:** before each tunnel she eats every living burrowling and heals 100 life per one (150 in Master Mode; v0.9.6, was 5%/8%). From 50% life (always in Master Mode), each landing drops a cave-in of 6 rocks over the player (8 in Master Mode). Phase 2 burrowlings throw dirt clods every 1.5s. Leaps per tunnel: 1, +1 in phase 2, +1 in Expert.
  - **Lanternkeeper:** Blackout hangs 3 Hanging Lanterns (`Content/NPCs/Lanternkeeper/HangingLantern.cs`, 150 life); while any is lit she takes 50% less damage. Phase 2, Last Light: a ring of light around her shrinks from 45 to 22 tiles over 12s (16 in Master Mode); outside it you are On Fire and in Darkness. Expert: 5-wisp volleys. Master: lanterns shoot a homing wisp every 2s.
  - **Tick & Tock** (`Common/Templates/ClockworkBase.cs`): Downbeat every 4th beat (every 3rd in Master Mode): Tick dashes at 19 speed while Tock fires a 24-bolt ring with a 3-bolt gap. Wind-down: the survivor below 25% stops the beat for 2s while gears rain, then fires 3 rapid ring beats. Beat length 60/30 ticks (normal/overwound), 50/26 Expert, 45/24 Master.
  - **Heartbloom:** pods already gave a 90% shield, unchanged. Full Bloom: below 33% with no pods left, a heartbeat shockwave every 1.5s down to 0.75s near death, plus roots bursting under the player every 0.67s (0.5s in Master Mode). Expert: pods regrow 10s after they're gone, once from the 66% wave on (twice in Master Mode). Master: pods have +50% life and fire twice as often.
- **v0.9.6:** Burrowmother's brood heal is a flat 100 life (150 in Master Mode). 19 more combos (`/home/claude/scripts/combos2.py`), all with the same template; Expert-only accessories are left out of combos. Master Mode twists for every other boss in `Common/GlobalNPCs/MasterModeTwists.cs` (one extra timed pattern each; Ser Mirrin instead counters 1 in 6 of your hits with 3 steel shards, at most once per 0.5s). The pattern list is in that file's summary.
- **v0.9.7, combo buff:** every template combo's bonus roughly doubled or tripled, and each now costs much more of its extra material (table in `/home/claude/scripts/combos_buff.py`). Examples: Chrono Gyre +18% attack speed for 25 Cog Alloy; Beekeeper's Whistle and Atlas Prism +2 minion slots; Shellguard and Collapsar 10% damage reduction; Hoarfrost Band x1.25, Venomous Grip x1.2, Stormfrost Spurs +15% damage while fast; Miser's Tooth +60% coins. `ComboAccessory.SetDefaults` (your fix) reads a modded part's value from `ItemLoader` when `ContentSamples` hasn't loaded it yet.
- **v0.9.8:** Atlas Prism no longer gives +2 minion slots. Instead it runs a second class cycle, +30% damage every 20s on the same world clock as Fragment Prism's 10s cycle (they line up on one class for 10s of every 40s), and summon damage ignores 10 defense (`ComboPlayer.atlasPrism`). Your idea.
- **v0.9.9, combo signature effects:** each of the 37 template combos now has an effect tied to its two parts instead of (or on top of a smaller) plain stat line. All of them live in `Common/Players/ComboPlayer.cs`; the per-combo stats and tooltip text are in `/home/claude/scripts/combos_sig.py`. Bolts the combos spawn are remembered by identity so they can't chain into more combo effects; bursts and beams (W5Burst/W5Beam) never trigger them either. Fixed damage numbers scale with generic damage bonuses. Kept as stats only: Atlas Prism (already had its own cycle).
- **v0.9.10, contact minions fix:** tModLoader minions only deal contact damage when `MinionContactDamage()` returns true (default false). Added it to the 10 contact minions that lacked it: Dragonfly, Anglerfish, Mole, Duskwing moths, Haunted Lantern, Meteor Shard, Constellation stars (this also turns on their constellation lines, which go through the star's `Colliding`), Unicorn Foal, Prime Seed (blade form) and Skull Lantern. Any new contact minion needs the same override.
- **v0.9.11:** Wishing Wand stars orbit the player instead of the cursor (parking them on a boss made it trivial).
- **v0.9.12, boss depth, second five** (their Master Mode twists moved out of `MasterModeTwists.cs` into their own files):
  - **Dune Sovereign:** new phase 2 attack Tomb Seal: four sand lines box the player in (smaller box in Master Mode) and the box fills with 6 curse glyphs that go off just after the lines; get out during the warning. Phase 2 Sandstorm: the wind turns halfway and he crosses to the other side. Expert: Sun Judgment fires a third volley. Master: Scarab Plague's charge sheds sand blades to both sides.
  - **Verdant Colossus:** Bark Shell: while rooted (Vine Whip, Seed Mortar) he takes 50% less damage from the front and x1.25 from behind; bark flakes mark the guarded side. New phase 2 attack Thorn Wall: 10 root spikes (14 in Master) march from his feet toward the player. Expert: leaps twice in a row. Master: 11-seed mortar, and every stomp flings 6 seeds.
  - **Penumbra:** phase 2 safe circles slowly orbit their midpoint, and a corona shockwave flares in the light half. Expert: safe circles 15% smaller. Master: halfway through each dark half one circle goes out over 1s (chosen from its position so every client agrees), and the dark-half fan has 9 bolts.
  - **Cartographer:** new phase 2 attack Triangulation: three survey points around the player are joined by lines, then the inside detonates (twice in Master). Phase 2 Compass needles turn two each way. Expert: a third Meridians volley. Master: every Grid wave also rules gridlines through the player.
  - **The Unwritten:** Abandon summons 4 shades in Expert, 5 in Master. Master: 7-bolt Prayers, one more Spiral arm, and Judgment adds two crossing horizontal lines.
- **v0.9.13, lore pass** (the user's lore: the True God made this land as a prototype by giving the Everchanging Gear a second turning, then abandoned it; the residents, born of the Gear, can only copy; they mistake the player for the returning God, and fighting them is the judgement they were made for). Don't add to Everlasting's own lore beyond that.
  - Existing boss dialogue rewritten to that voice (flat, literal, addressing "God"). The Unwritten is now the god the residents wrote for themselves, an unfinished copy, not the True God.
  - `Common/GlobalNPCs/BossLore.cs`: spawn and death lines for the 12 bosses without dialogue (keys `NPCs.{Name}.Lore.Spawn/Death`).
  - Bestiary: The Unwritten, The Original, Archivist, Cartographer, Fallen Seraph and Unwritten Acolyte updated. Line cores (Perfect Pitch, Last Page, Wild Heart) got flavor quotes.
  - `description.txt` / `description_workshop.txt` rewritten with the lore summary and current content counts.
- **v0.10.0, spell cards:** 120 reusable spell cards (`Content/Items/SpellCards`), defined in `/home/claude/scripts/cards/cards.py` (generator `gen.py` writes `SpellCardList.cs` and the localization; `sprites.py` draws `Cards/*.png`).
  - **Rules:** no mana; every card shares one cooldown (the `SpellCooldown` debuff, Nurse can't remove it, cleared on death and respawn). Types Offensive / Defensive / Utility, any combination. Rarity 0-3 (common, uncommon, rare, legendary) sets drop weight 60/28/10/2.
  - **Not progression-bound:** fixed damage is `base x SpellCardLoader.Scale()` (x1 at world start up to x10 after the Moon Lord; tooltips show the current number via `{0}`). Healing is a share of max life; most other effects are percentages or vanilla buffs.
  - **Template:** one `SpellCard` ModItem instance per `CardDef`, added by `SpellCardLoader` (ILoadable). Effects get a `CardCtx` (bolts, rain, rings, bursts, beams, chains, fields, orbiters, debuffs, teleport, timed effects). Timed self-effects are `CardFx` timers in `CardPlayer`, shown together in one `CardCharm` buff. Projectiles: `CardBolt`, `CardOrbiter`, `CardField` (heal, damage, vampire, ward, frost, pull, sanctuary, poison).
  - **Sources:** Spell Card Packet (3 weighted cards) from every boss (100%, last segment for worms) and ordinary enemies (1%); a random card in 30% of world-gen chests; the **Copyist** town NPC (moves in once anyone carries a card or packet, or any early boss is down) sells packets for 1 gold plus 6 cards that change daily.
  - Wild Card casts a random card; Copy Card repeats the last card used.
- **v0.11.0, 100 more spell cards** (`/home/claude/scripts/cards/cards2.py`; `gen.py` and `sprites.py` now build both lists, 220 in all). None repeats an effect of the first 120. New machinery:
  - `CardPlayer` is now partial (`CardPlayer2.cs`): delayed actions (`k.Later`), a 3s position/life history (Rewind), meta flags for the next card (Quickdraw halves its cooldown, Double Cast casts it twice, Amplify doubles its damage; handled in `SpellCard.UseItem`), and 28 more timed effects.
  - `Common/Systems/CardNPC.cs`: enemy statuses (root, fear, heavy, enfeeble, doom, agony, plague with spreading, sunder, pickpocketed), Time Stop (freezes non-boss enemies and enemy projectiles), Penetrator/Velocity for weapon projectiles, and the Workshop card's crafting stations (a GlobalTile `AdjTiles`).
  - `CardBolt` behaviours 4-10 (ricochet, fractal, sticky, sniper, gravity, saw, javelin); orbiters can block projectiles or launch as a crown; new field kinds (aura, stasis, light, telegraph, banner); new projectiles in `CardProjectiles2.cs`: `CardTurret` (sentry, lightning rod, prism pylon, drone), `CardMine`, `CardSpirit`, `CardTornado`, `CardWall`.
  - Fixed: the v0.10.0 card cleanup had deleted the Overgrowth and Gravity Well weapon text (same names as two cards); restored.
- **v0.12.0, spell card accessories** (`/home/claude/scripts/cards/gear.py` → `gear_gen.py` for code and text, `gear_sprites.py` for sprites). 50 level-1, 60 level-2 and 30 level-3 accessories that only change spell cards.
  - Level 1: 2 of any spell card (recipe group `NotOriginal:AnySpellCard`) + materials, at an anvil. Level 2: level-1 parts; level 3: level-2 parts; both at the Tinkerer's Workshop.
  - A higher level has every effect of its parts plus its own. `SpellGearPlayer.Enable` switches on the accessory's flag and its parts' flags each tick, so an effect is never applied twice (wearing a part next to its upgrade does nothing extra). Shift shows the whole part tree.
  - Hooks: `SpellCard.UseItem` → `SpellGearPlayer.UseCard` (cost, damage and cooldown changes, extra casts, casting during the cooldown); `CardCtx` reads `castMult`, the Expanding Lens radius and the Lasting Ink duration, and sends heals through `CardHeal`; `SpellGearShot` (GlobalProjectile) marks every projectile spawned with the "SpellCard" source, or by one, so `ModifyCardHit`/`OnCardHit` see all card damage; `CardCtx.Hit` goes through `SpellGearPlayer.DirectHit`. Attacks made by accessories are flagged `proc`: they get statuses (fire, chill, mark) but don't set off more on-hit attacks.
  - `SpellGearNPC`: chill, freeze, mark, exposed, stuck paper cards, paint colors. Kills by the player call `SpellGearPlayer.OnAnyKill`.
  - Pocket Bank card replaced by Pendulum (a giant blade that swings through 3 times).
- **v0.13.0, Empowerments.** 100 passive items you switch on by favoriting them in your inventory, paid for with power. Written as one class per item (no generated list, no loader), following the abstract-base design suggested by the mod's author:
  - `Content/Items/Empowerments/Empowerment.cs`: `abstract class Empowerment : ModItem`. `Cost` (1 to 3) is both the power it takes and its tier. Items override only the hooks they need (`UpdateEmpowered`, `PostUpdate`, `ModifyHit`, `OnHit`, `OnKill`, `ModifyHurt`, `OnHurt`, `FreeDodge`, `PreKill`, `ModifyWeaponDamage`, `OnShoot`, `ModifyHealLife`, `CanConsumeAmmo`, `OnCardCast`, `ModifyCardCooldown`, `ModifyCardDamage`, `OnRespawn`). Per-item state lives in fields. `ScaledDamage` lists base damage shown as `{0}`... in the tooltip.
  - Items live in `Tier1/` (45), `Tier2/` (33) and `Tier3/` (22); the namespace matches the folder so the texture path is automatic. To add one, copy any file.
  - `Common/Players/EmpowermentPlayer.cs`: picks the active ones each tick in `ResetEffects` (favorited, hotbar first, one of each kind, while power lasts) and forwards hooks to them. Power starts at 1, max 12, saved with the player.
  - `EmpowermentOrb`: every boss drops one. Use: +1 power (at 12: Overempowered, +1 power for 10 minutes, kept through death). Right-click: a random Empowerment (tier 1/2/3 weighted 6/3/1).
  - Hooks into the rest of the mod: spell cards (`SpellGearPlayer.UseCard` calls `CardDamage`, `CardCooldown`, `CardCast`), Resonance (`Resonance.Owns` checks Harmonic Soul and Distant Chord), weapon projectiles (`EmpowermentShot`: marks empowerment-made projectiles so they don't chain, and does Rubber Rounds' bounce).
  - Some buff specific content: 15 weapons (by their projectile types or `ResonanceGlobalProjectile.sourceItem`), the 12 armor sets (`ArmorSetPlayer` flags), combo accessories, line attunements, spell cards and spell card accessories.

## v0.15.0: 100 more enemies
- One class per enemy in `Content/NPCs/Enemies/`, all on `W6Enemy`. New helpers there: `Every`, `Zone`, `Ring`, `Waves`, `Fall`, `Beam`, `Aim`, `Lunge`, `Blink`, `HealAllies`, `Summon<T>`, and overridable `ContactDebuff`, `DeathBolts`, `AmbushRange` (waits, faded, until you come close), `StealthRange` (fades out at range).
- 63 are themed on the mod's 21 bosses (3 each), 27 on vanilla bosses and 10 are mechanical (Destroyer, Twins and Skeletron Prime remnants plus Mech Hound, Rocket Drone and the Overseer Unit, which builds Probe Swarmers). Each spawns where its boss lives, only after that boss is defeated, and drops that boss's material (vanilla ones drop a fitting vanilla item; mech ones drop souls or Hallowed Bars).
- Stats come from the theme's place in progression (7 tiers) times a per-archetype factor; attacks use the enemy's own contact damage, so they scale with it. Spawn chance is low (0.025, or 0.018 for heavies and turrets) so they mix in with vanilla spawns instead of replacing them (since v0.22.3 their total is also capped at 40%).
- Sprites: `tools/sprites/gen10_enemies.py` (reads `gen10_spec.py`, the list the enemies were first written from; the .cs files are what the game uses).

## v0.16.0: 100 more enemies and 30 minibosses
- Themed on biomes and world states rather than bosses: forest, night, caverns, granite and marble caves, graveyards, Blood Moon, rain, snow, desert, jungle, dungeon, underworld, sky, mushrooms, beach; Hardmode versions of most; the Jungle Temple, the Solar Eclipse, and after Moon Lord. Each spawns only in its place and stage (`gen11_spec.py` lists them).
- New `W6Enemy` options: `Reflecting` (shots that hit it fly back; usually on a timer, shown with silver sparks), `Phased` (can't be hit, faded), `Enrages` (faster below half life), auras (`AuraRange` + `AuraDebuff`), `ManaBurn`, `StealCoins` (steals on contact, runs, drops twice as much if killed), `SplitType`/`SplitCount`, and helpers `Fuse` (kamikaze), `Snipe` (red line, then a fast shot), `Tether` (a line between two of the same kind that hurts when crossed), `Dash`, `FallRow`.
- Linked enemies: Gravedigger and Necromancer Adept raise Restless Corpses; Mirage Nest and Antlion Pit send Sandlings; Hornet Matron sends Stinglets; Stardust Weaver spins Stardust Motes; Clotspawn, Blood Clot Mass, Cap Hopper and Pixie Swarm split.
- `Common/Templates/MiniBoss.cs`: a rare (0.004 chance, one at a time) tougher enemy with an attack cycle (`Pattern`, every `Rate` ticks) and a phase 2 below half life (a burst, 30% faster attacks, plus `Phase2`). Drops its material (8 to 14 by default, fewer for rare items), a Spell Card Packet, and 1 in 3 a random tier 1 Empowerment. Not a boss: no orb, no power-limit progress. 30 of them, from the Thornmother (forest, pre-boss) to the Void Leviathan (deep, after Moon Lord).
- Sprites: `tools/sprites/gen11_enemies.py` (minibosses get a faint golden rim).

## v0.17.0: Relic weapons
Four weapons, one per class, found once per world in Relic shrines. They don't grow with the world; they grow with the boss trophies installed into them (40 trophies: 19 vanilla, 21 from this mod).
- **Finding them:** `Common/Systems/RelicShrines.cs` builds 4 sealed rooms in the caverns, one in each quarter of the map (shuffled), each with a gold chest holding its relic and a Relic Altar. Worlds made before v0.17 get the shrines on their first load (`PostUpdateWorld`, saved flag `relicShrines`).
- **Upgrading:** at a Relic Altar, craft relic + trophy -> relic (`RelicWeapon.AddRecipes`, one recipe per trophy, hidden once installed). `OnCreated` copies the old upgrades from the consumed relic and adds the new trophy. Each trophy adds base damage by its boss's stage (`RelicTrophies.Power`: 3 / 5 / 7 / 9 / 12 / 16, about +285 with all 40), +1% critical strike chance, +1% knockback and +0.5% use speed, plus its own effect. Upgrades are saved and synced with the item.
- **Code:** `Common/Templates/RelicWeapon.cs` (base: upgrades, stats, tooltip, recipes, effect hooks and effect helpers), `Common/Players/RelicPlayer.cs` (routes hits, hurts and deaths to the relic that caused them; effect projectiles use the "Relic" source so they never set off more effects), `Common/Systems/RelicTrophy.cs` (the trophy list).
- **Oathbound Blade** (melee): held swing projectile `OathSwing` with afterimages and glow; down-slash, up-slash, thrust with an `OathWave`; right-click Vow spin and shockwave (CD 3s).
- **Horizon Bow** (ranged): hold to draw (`HorizonDraw`, three levels); full draw fires a piercing `HorizonArrow` with a light trail; right-click marks an enemy and arrows curve toward it (`RelicShot` handles homing, bounces and landing effects).
- **First Codex** (magic): writes `CodexGlyph`s at the cursor that fire `GlyphBolt`s; right-click Recites (every glyph beams at the cursor).
- **Shrine Bell** (summon): one `ShrineGuardian` that each extra cast empowers (`GuardianSlot` holds the minion slots); dashes and `GuardianOrb`s.
- **Relic panel** (`Common/UI/RelicPanel.cs`, v0.17.1): right-click a relic in the inventory, or a Relic Altar, to open it. Tabs for the relics (eight since v0.22), a header with the upgrade totals, and a 8x5 grid of all 40 trophies (installed ones glow; hover for the effect). Near an altar, clicking an empty slot while holding that trophy installs it (`RelicWeapon.Install`), as a shortcut to crafting. Drag it by the header; the X, Escape or closing the inventory hides it. The relic's own tooltip is now just the totals and a hint, since 40 effect lines didn't fit.
- Effect text: `Mods.NotOriginal.Relic.{Weapon}.{Trophy}` (160 lines). Sprites: `tools/sprites/gen12_relics.py`.

## v0.18.0: content on the imported stat system

Built on the author's stat tools (`Common/Global/PlayerStatsHandle.cs`, `RoguelikeGlobalNPC`, `RoguelikeGlobalProjectile`, `On_AddBuff_Type`, `ProjectileAIModify`). Those files are the author's; this content only reads and writes their fields.

- **Build lines** (`Common/Templates/BuildAccessory.cs`, `Common/Players/BuildPlayer.cs`, `Content/Items/Accessories/Builds/`): 6 lines x 3 tiers (pre-Hardmode at an anvil; tier 2 = tier 1 + 4 Souls of Light + 4 of Night + one item; tier 3 = tier 2 + a post-Plantera material, both at a Tinkerer's Workshop). One item per line; Precision and Steady Hand can't be worn together.
  - Precision (Lens): less crit chance, `UpdateCritDamage` +40/70/110%; III: +30% crit damage on enemies above 80% life.
  - Steady Hand (Grip): `AlwaysCritValue -= 1`; `NonCriticalDamage` +15/22/30% plus 0.25/0.4/0.6% per 1% crit chance of the held weapon's class.
  - Opener: `UpdateFullHPDamage` +60/100/150% for the first 1/2/3 hits (`HitCountIgnore`, set every tick because the stat system never resets it); III: the first hit always crits.
  - Executioner: +10/15/20% damage below half life; non-boss enemies below 8/12/15% die on hit (own code, so bosses are never executed); III: +15% to bosses below 20%.
  - Bramble: `UpdateThorn` +50/90/150%, `ThornAoE.Flat` 0/160/256 px, 3/6/10 defense; III: shots from an enemy (`RoguelikeGlobalProjectile.NPC_WhoAmI`) hurt that enemy back.
  - Phantom: own FreeDodge 6/10/14%; a dodge gives 1/1.5/2 s of phase (`Hide`, aggro dropped, next hit +50/75/100%); `Iframe` +10/20/30%.
- **Glyphs** (`Common/Templates/Glyph.cs`, `Common/GlobalProjectiles/InscribedShot.cs`, `GlyphModifiers.cs`, `Content/Items/Accessories/Glyphs/`): 14 accessories, one active. `InscribedShot.OnSpawn` adds the glyph's `ProjectileAIModify` to shots fired by the held weapon (`GlyphPlayer.Eligible`: not spell cards, summons, whips, channelled weapons; `CanInscribe` skips held, yoyo, spear, flail, boomerang... projectiles and slow ones). Uses the stat system's Helix and Ping-Pong plus 12 new modifiers (Return, Apex, Gravity, Spiral, Mine, Seek, Zigzag, Surge, Tide, Ricochet, Echo, Shard). Per-shot state lives on `InscribedShot` because modifiers are shared instances. Glyph children are marked `child` so they never split or echo again.
- **Splitters**: Twin (`Request_ShootExtra(1, 6)`, x0.65 damage), Fan (`Request_ShootSpreadExtra(2, 24)`: two copies plus the original, x0.5), Shatter Prism (`ScatterShot += 3`, which gives 2 shards because a shot starts at -1; x0.85). One active; only requested while holding an eligible weapon.
- **Alchemy** (`Common/Systems/AlchemyRules.cs`, `Content/Items/Accessories/Alchemy/`): 9 accessories. Rules are `On_AddBuff_Type` instances added to `list_AddBuff` each tick: Ember/Rime/Venom alembics upgrade the debuff you inflict, Blight doubles Cursed Inferno and Ichor, Antidote turns poison on you into Regeneration, Salamander/Hearthstone block fire/cold debuffs at a cost. Long Brew Flask (`BuffTime` +100%, `HealEffectiveness` -50%, and potions halved in `AlchemyPlayer`), Plague Censer (`DebuffTime` +50%, `DebuffDamage` +6%).
- **Trials / elites** (`Common/GlobalNPCs/EliteNPC.cs`, `Common/Players/TrialsPlayer.cs`, `Content/Items/Consumables/OmenOfTrials.cs`): opt-in. New characters start with the Omen of Trials (also craftable: 5 wood + a lens); using it switches Trials on or off for that character (saved, synced). While any player has it on, normal enemies have an 8% (Hardmode 12%) chance to be elite, with a 30% chance of a second affix in Hardmode. Elites: +60% life, +15% damage, x3 money, 1/8 Spell Card Packet, 1/30 tier 1 Empowerment; tinted and named after their affixes. Never bosses, minibosses, worms, critters, town NPCs, statue spawns.
  - Warded (`ResistHitCount`: the first 5 hits deal 1; recharges after 10 s), Bulwark (`MaxDamageTaken` 10% of max life per hit, 10% endurance), Hasted (`static_velocityMultiplier` 1.4), Evasive (25% on hit: blink away with `InvincibilityFrame`), Regenerating (`Static_PositiveLifeRegen` 2% per second), Shepherd (an unkillable ghost copy, `IsAGhostEnemy` + `BelongToWho`, that dies with it), Brutal (`Static_DamageIncrease` +35%), Volatile (8 hostile orbs on death).
- **Aegis** (`Common/Players/AegisPlayer.cs`, `Content/Items/Accessories/Aegis/`): barrier (own bar, since the stat system's shield fields were removed) soaks damage before life (down to 1), refills over 3 s after 5 s (4 s with Bulwark) without a hit; a thin bar is drawn under the player. Overheal: every heal goes through `On_Player.HealEffect`; healing past full life is added to `TemporaryLife` (capped) and the life itself is added the next tick, once the max has grown. Aegis Band, Brimming Chalice, Aegis Bulwark, Sanguine Reliquary (also 1.5% life steal through `LifeSteal`, which needs a small `Flat` to switch on), Bastion of the Last Light (barrier burst when it breaks).
- **Empowerments** (110 now): Brimming Heart, Razor Focus, Featherweight Wings (`WingUpTime`), Magnet Palm (`ItemRangeMultiplier`), Blood Tithe (tier 1); Aegis Core, Lingering Pain (`DebuffTime`), Long Grace (`Iframe`), Reaper's Toll (`OnKillHealing`) (tier 2); Twin Echo (tier 3: one extra shot, -25% damage).
- Sprites: `tools/sprites/gen13_stats.py` (icons from `tools/sprites/sigils.py`).

## v0.19.0: Roguelike Run mode

A world option. On the world creation screen, the **Roguelike Run** switch (top centre; `Common/Roguelike/RunUI.cs`, a hook on `UIWorldCreation.BuildPage` like Everlasting's mode buttons) makes the next world a run: every vanilla generation pass is turned off and `RunSystem` adds one pass that builds depth 0.

- **Database:** `docs/roguelike/` (bosses, themes, enemies, loot, rooms) is the source of truth; `tools/roguelike_db.py` turns it into `Common/Roguelike/RunDatabase.Generated.cs`. See `docs/roguelike/README.md`.
- **Depths:** one per boss, 38 in all (vanilla and this mod's bosses in the progression order, Rootwarden to The Unwritten; Eater of Worlds or Brain of Cthulhu by world evil). Main.hardMode follows the depth.
- **Generation** (`DungeonGenerator`): Dead Cells-style concept graph on a grid of 48x28 rooms: a main path of 8 to 14 rooms from the spawn room to the last room, branches that end in exactly 1 shop and 3 treasure rooms, a few extra combat rooms and loops. The boss room goes top (space), bottom (underworld), at a world edge (ocean) or on the far side, and the spawn room on the opposite side. Rooms come from the templates in `rooms.json` (mirrored), in the boss's theme, so you are in its biome. Side doors at floor level, up/down doors with platform ladders. Everything else is solid. The world surface line is moved around the dungeon so surface bosses count as surface and underground bosses as underground.
- **Boss room:** walking in seals the way in (`BossSeal` tile) and wakes the boss (spawned on the player, in the room centre, or `SpawnWOF`; anything that spawns outside the room is pulled in). Only the depth's boss can spawn, and only during its fight. Time is frozen per depth (night bosses get night). If the boss leaves without dying, the seal opens and you can try again.
- **Victory:** the seal opens and every player gets a **Descent Sigil**. (Life and mana crystals moved to the chests in v0.20.2; `bossReward` in loot.json can add more per boss.) Boss loot and bags drop as usual. The sigil rebuilds the world in place one depth deeper (new layout and theme) and moves everyone to the new spawn; after The Unwritten it starts a new run and you keep your gear.
- **Death:** the character loses everything (inventory, equipment, money, piggy bank and other storage, buffs, life and mana upgrades, Empowerment power and boss list), respawns with the starting kit (plus a random card, the Omen of Trials and a Grappling Hook in the hook slot; a character entering a run without any hook also gets one), and the world goes back to depth 0 with every boss forgotten (vanilla downed flags, Hardmode, and every one of this mod's world systems via `ClearWorld`). Entering a run with an existing character keeps its gear.
- **Rules:** all recipes get a "not in a roguelike run" condition; dungeon tiles and walls can't be mined, hammered, blown up or built on (torches can be placed; torches, pots and plants can be broken); no events, invasions, meteors, Hardmode stripes or Celestial Pillars; no Dungeon Guardian. Biome gates are off. Relic shrines, abandoned structures and the extra spell cards in world chests are skipped.
- **Enemies:** `EditSpawnPool` is replaced with the depth's pool from `enemies.json` (boss-themed and biome enemies from this mod, vanilla enemies of the theme), minibosses at 3%. No spawns in the spawn room, the shop or during a boss fight. Elites still work if the Trials are on.
- **Chests** (`RunLoot`): healing and mana potions, 1 card, 1-3 combat buff potions, 1 weapon (and ammo), an armor piece or accessory, a Life Crystal (Life Fruit from tier 5) and a Mana Crystal, from the loot tier of the boss you are about to fight.
- **Shop:** the **Wandering Peddler** (v0.21.1: also 2 runes per depth, by tier, and the Runebreaker Chisel; runes are shop-only in runs, never in chests) (`Content/NPCs/Roguelike`) stands in the shop room and sells the depth's stock; bought items are gone (`buyOnce` plus `PostBuyItem`). Rare Empowerments at a high price.
- **Multiplayer:** not supported yet; the in-place rebuild doesn't send the new world to clients.
- Sprites: `tools/sprites/gen14_roguelike.py`.

## v0.20.0: 40 combat potions

`Common/Templates/CombatPotion.cs` (`CombatPotion` item base, `CombatPotionBuff` buff base, `CombatPotionPlayer` for on-hit debuffs and bonus damage to enemies below 30% life). Each potion is one file in `Content/Items/Potions/` with its item and buff class. All are brewed at a placed bottle from Bottled Water, a vanilla herb and (mostly) a boss material from this mod, so each unlocks after its boss. Effects use the stat system (crit damage, non-crit damage, first-hit damage, thorns, dodge, life steal, iframes, debuff time and damage, true damage, on-kill healing) and the Aegis barrier/overheal.

- Pre-Hardmode (18): Heartwood Tonic, Rootbark Draught, Loamhide Brew, Burrower's Elixir, Glowcap Infusion, Sporeglow Philter, Mirage Essence, Lamp Oil, Wispfire Draught, Thornhide Tonic, Ember Bronze Elixir, First Blood Potion, Steady Aim Potion, Bloodthirst Potion, Swift Strike Potion, Overflow Potion, Bulwark Draught, Hunter's Mark Potion.
- Hardmode (14): Siren's Draught, Valor Elixir, Prism Philter, Rime Draught, Clockwork Oil, Archive Ink, Bloom Nectar, Executioner's Draught, Phantom Draught, Titanblood Potion, Venom Spit Potion, Sniper's Tonic, Conductor's Draught, Echo Draught.
- Late (8): Pharaoh's Elixir, Starlit Draught, Penumbral Draught, Cartographer's Ink, Godspark Elixir, Eldritch Draught, Original Essence, Radiant Elixir.
- Roguelike: all 40 are in the run's buff potion pool (`docs/roguelike/loot.json`), from the tier of the boss whose material they use.
- Sprites: `tools/sprites/gen15_potions.py` (reads `tools/sprites/potions.json`).

## v0.21.0: Runes (weapon enchantments) and 120 enemies

### Runes
Modelled on Everlasting's weapon enchantments (a ModType-like effect keyed to an item, a GlobalItem with slots on each weapon, a ModPlayer that runs the held weapon's effects), but the enchantment items are this mod's own **runes**, which are only crafted.

- `Common/Templates/Rune.cs`: abstract `Rune : ModItem` (tier 1-5) with hooks that only run while the weapon is held: `UpdateHeld`, `ModifyDamage`, `ModifyCrit`, `UseSpeed`, `ManaCost`, `SaveAmmo`, `ModifyHit`, `OnHit`, `OnKill`, `Shoot`, `ModifyHurt`, `OnHurt`. Each slot gets a `RuneState` (counters, per-enemy marks, orbiter indices), reset when you switch weapons. Helpers: `Burst`, `Beam`, `Bolt`, `Tornado`, `Strike` (direct hit, no chains), `Orbit` (keeps an orbiter alive while held), `Near`, `Status`.
- `Common/Systems/RuneSystem.cs`: `RuneGlobalItem` (3 slots on any weapon that isn't a tool, ammo, consumable or spell card; saved by full name, synced), `RuneEtching` (right-click a rune to etch it into the weapon in your selected hotbar slot; no duplicates; the Runebreaker Chisel takes them all out and gives them back), `RunePlayer` (dispatch; projectile hits count when the projectile's source item, from the stat system, is the held weapon), `RuneRecipeGroups` (any copper/gold/adamantite-tier bar).
- Rune attacks come from `GetSource_Misc("Rune")`, so they never trigger runes again.
- Crafting: **Rune Etcher** (3x2 station: wood, stone, Fallen Stars at an anvil) makes **Blank Runes** (stone and a Fallen Star, 3 at a time), the **Runebreaker Chisel**, and every rune (a Blank Rune plus materials from its stage of the game).
- 100 runes in `Content/Items/Runes/`, 20 per tier: on-hit debuffs and procs (arcs, bursts, bolts, beams, falling stars, tornadoes, chain lightning), on-kill effects (heals, explosions, souls, coins), counters (every Nth hit), orbiters, defensive effects when hit, conditional damage (low life, night, airborne, healthy or weakened enemies), and a few stat runes using the stat system (dodge, thorns, life steal, true damage, barrier).
- Sprites: `tools/sprites/gen16_runes.py` (reads `runes.json`).

### Enemies
120 more enemies (`tools/sprites/gen17_spec.py`, sprites `gen17_enemies.py`), about 4 per theme across the whole game: pre-boss surface and underground, ice caves, underground desert and jungle, the underground evils, the Aether, post-evil/Skeletron biomes, early Hardmode biomes (including the underground Hallow and Hardmode ice caves and underground desert), mech, post-Plantera, post-Golem, post-Cultist and post-Moon Lord. New spawn themes: Underground2, IceCaves, UGDesert, UGJungle, UGCorrupt, UGCrimson, Aether, HUGHallow, HIceCaves, HUGDesert, PostGolem, PostCultist. 109 of them were added to the roguelike enemy pools by biome and stage (`docs/roguelike/enemies.json`).

## v0.22.0: 150 echo runes and four more Relics

### Echo runes
Runes that follow Everlasting's enchantment philosophy (each one is inspired by a vanilla item: it fires that item's own projectile or copies its mechanic), but **without** Everlasting's requirement of a specific weapon: every echo rune works on any weapon, and is crafted at the Rune Etcher from a Blank Rune and ordinary materials (never the item itself). They have their own names (Swarmcall, Glintcutter, Threefold...): the vanilla item is only mentioned in each file's summary comment.

- `Content/Items/Runes/Echoes/`: 150 runes (tier 1: 30, 2: 30, 3: 33, 4: 35, 5: 22), one file each, each with its own name (`/gen/runes2_names.py`) and sigil sprite (`tools/sprites/gen18_echo_runes.py`, from `tools/sprites/runes2.json`: the tablet by tier, the sigil and tint from what the rune does).
- Effect kinds: while attacking (a projectile every N seconds), three-shot bursts, fans, on-hit procs, skyfall, on-kill, when hurt, on critical hit, debuffs, healing, coins, low-life/standing-still/moving/first-hit/healthy-enemy conditions, night bonuses, defense when hurt, and mark-and-detonate. Cooldowns use the new `RuneState.CD` (counted down by `RunePlayer` each tick) and the `Cool`, `Fire`, `Fan`, `Ring`, `FromSky`, `Aim`, `Attacking` helpers.
- Recipe groups added: `NotOriginal:EvilBar` (Demonite/Crimtane), `NotOriginal:EvilChunk` (Rotten Chunk/Vertebra).
- Roguelike: echo runes join the shop's rune pool by tier automatically (they are `Rune`s).
- Generators: `/gen/runes2.py` (spec) and `runes2_write.py` (code) are scratch scripts; the files are the source of truth.

### Relics, second set
Four more Relic weapons, one per class, each with 40 trophy effects, found in a second set of four shrines (older worlds get them on load; `relicShrines2` flag). The relic panel has 8 tabs.

- **Skyrend Halberd** (melee): thrust and sweep alternate; hits build Momentum (+2% damage a stack, up to 10). Right-click dashes toward the cursor spear first (3s cooldown). Pressing Down in the air plunges and slams on landing (no fall damage). Projectile `SkyrendStrike` (thrust, sweep, dash, plunge) is drawn from the item's own art with a longer handle, held at the grip.
- **Thunderclap Revolver** (ranged): 6-round cylinder, the last round deals +50%, 1s reload. Right-click fans the hammer (empties the cylinder, 80% damage a shot).
- **Aurora Scepter** (magic): bolts fly straight and weave around their line (a sideways offset added and taken back each tick, never bending the velocity); they cycle green (pierce), blue (chill), pink (seek). Right-click raises an Aurora Curtain (5s, 40 mana, 8s cooldown) that hurts enemies inside and empowers bolts passing through (+30% damage, split). Projectiles `AuroraBolt`, `AuroraCurtain` (drawn procedurally).
- **Verdict Lash** (summon whip): hits add Verdict (up to 5, 8s; +3 minion tag damage a stack, `VerdictNPC`). Right-click Judgment strikes every enemy with Verdict near the cursor for 60% weapon damage per stack, using the stacks (6s cooldown). Projectile `VerdictLashWhip` (vanilla whip AI).
- New `RelicWeapon` helpers: `Shot` (any projectile as a friendly effect), `Twister`, `Lightning`, `Strike`, `AimFrom`.
- Sprites: `tools/sprites/gen19_relics2.py`.

## v0.22.1: echo rune names, Aurora bolt path, halberd moves
- Echo runes renamed (classes and display names) to names of their own, with their own sigil sprites; tooltips use plain words instead of weapon names and round times to 2 decimals.
- Aurora bolts no longer drift to one side (the old wave bent the velocity every tick).
- Skyrend Halberd: held sprite of its own; right-click is now a thrust dash; the slam moved to pressing Down in the air.

## v0.22.2
- Skyrend Halberd: the held sprite is now the item's own art with a 20px longer handle (`halberd(extra)` in `gen19_relics2.py`), drawn diagonally from a grip point and mirrored when facing left.

## v0.22.3: spawn share, rune numbers, documents
- **Spawns:** `Common/GlobalNPCs/SpawnShare.cs` holds this mod's enemies to 40% of spawns, scaling them all by the same amount. Before, late-game places with many of them were at about 57% (caverns) to 68% (underground jungle). Early game was already around 20 to 25% and doesn't change. Roguelike Runs have their own pool and aren't affected.
- **Dungeon:** `W6Enemy.StrayInDungeon` keeps out enemies that only look at depth or time. In the late game 43 of the 60 that could spawn there were cavern enemies.
- **Runes:** four timed runes were far above their tier: Downpour 18% to 11%, Patter 15% to 10%, Clearbolt 50% to 38%, Crimsonbolt 48% to 39% (weapon damage per shot).
- **Documents:** this file split into the current build and history; `PROGRESSION.md`, `CLASS_GUIDE.md` and `PLAYTEST.md` brought up to this version.

## v0.23.0: Living On Edge
A harder world option, picked at world creation next to Roguelike Run (`Common/Edge/`). Saved with the world and can't be switched off. Nothing here runs in other worlds: everything checks `EdgeSystem.Active`, and the hazards check `EdgeSystem.Hazards`, which is off in roguelike dungeons.

- **The Edge** (`EdgePlayer`): half of max life. Above it, potions are blocked and anything else that raises life is taken back; instead, landing a hit gives 2% max life per second for 1.5s, whatever the weapon's speed. Below it: up to +30% damage as life drops, +15% damage taken, normal healing up to the Edge. A hit taken above the Edge can't kill (leaves 1 life, every 10s). No overheal; the barrier works. The Nurse can still fill you up, but not while a boss is alive. The Berserk rune gives half.
- **Debuffs:** running feeds fire (2% max life per second) and bleeding (1.5%), standing still smothers both. Chilled for 4s freezes you for under a second (every 15s at most). Poison and venom make potions heal 40% less. Every harmful debuff adds 4% damage taken, up to 20%. Touching a burning, poisoned or frozen enemy gives it to you. New: Open Wound (1 in 4 enemy touches; moving drains, standing still closes it) and Shaken (boss touches; no life from hits for 4s).
- **Enemy AI** (`EdgeNPC`): with half a second of red flashing as warning, walkers and slimes pounce at where you're heading, fliers dive, casters and rooted enemies fire 3 orbs. Below 30% life they turn desperate: 30% faster, 20% more contact damage, attacks twice as often, and their cry sets off everything within 30 tiles. They don't pounce during boss fights. Elites are always on, at 1.5x the usual chance.
- **Boss AI** (`EdgeBosses`): one extra attack each, every 4.5 to 6.5s, 30% faster below 35% life:
  - King Slime: waves run along the ground both ways and gel rains between them
  - Eye of Cthulhu: a fan of 5 shards from behind you
  - Eater of Worlds: three pits open along your path
  - Brain of Cthulhu: a ring closes in on you from outside
  - Queen Bee: four stingers drop in a row over you
  - Skeletron: skull orbs hang in the air, then rush you
  - Deerclops: the ground erupts ahead and behind you
  - Wall of Flesh: a beam sweeps up through your path
  - Queen Slime: crystals burst out and fall back down
  - Retinazer: a beam cuts off your escape
  - Spazmatism: cursed fire bursts along your path
  - The Destroyer: two beams fall either side of you
  - Skeletron Prime: bombs hang in the air, then rush you
  - Plantera: thorns burst in a ring around you
  - Golem: the temple shakes: a shock ring and falling stones
  - Duke Fishron: two waterspouts trap you
  - Empress of Light: three lines of light cross on you
  - Lunatic Cultist: lightning strikes you and the spot you run to
  - Moon Lord: a ring closes in while a beam crosses you
  - Rootwarden: the ground remembers: roots erupt three times on the same spots
  - Burrowmother: the burrow caves in ahead of you while waves run through the dirt
  - Gloomcap Sovereign: a ring of spore caps closes you in
  - Mirage Matriarch: two mirage lines cross on you
  - The Lanternkeeper: wisps hang in the air, then rush you
  - Cinderbell: the toll answers from your other side
  - Verdant Colossus: every step brings branches down
  - Cantor of the Deep: an echo of the song rises behind you
  - Ser Mirrin: blades from both sides at once
  - Refractor: three beams split from its heart around you
  - Tick: a row of gears drops from one side to the other
  - Tock: gears hang in the air, then rush you
  - Rimeheart: ice bursts along your path
  - The Archivist: three ruled lines cross the page
  - Heartbloom: petals burst in a ring around you
  - The Dune Sovereign: a wall of sand blades drops from one side to the other
  - Starfall Herald: stars fall on your path
  - Penumbra: moths close in on you from the dark
  - The Cartographer: a square of survey lines is ruled around you
  - Mimesis: you are attacked from both sides by the same fan
  - The Original: a closing ring, then the ground under you
  - The Unwritten: your place on the page is crossed out
- **World hazards** (`EdgeHazardPlayer`): a meter fills while you're unprotected, and its debuff stays until the meter is back under 60%. They stop filling during boss fights and never fill in town or in a biome whose gate is closed.

| Hazard | Where | Fills in | When full | Remedy |
|---|---|---|---|---|
| Cold | Snow biome at night, in rain or underground | 50s | slower, drains 1.5% per second | campfire, Warmth Potion |
| Heat | Desert surface by day, Underworld | 60s | -15% damage, drains 1.5% | water, shade; Obsidian Skin in the Underworld |
| Dark | Underground without light | 12s | a bite for 1/8 of max life every 2s | light |
| Spores | Underground Jungle, Glowing Mushroom | 90s | potions heal 40% less, drains 1% | immunity to Poisoned, Gills Potion |
| Blight | Corruption, Crimson | 90s | -25% max life | sunflower, immunity to Weak |

- **Strikes**, every 20 to 45s and always warned: cave-ins underground (digging can cause them too), lightning in the rain (twice as often), falling stars at night. None in town, indoors or during boss fights.
- **Also:** the ocean pulls you out to sea, air runs out faster, nights are more crowded, Blood Moons come on 1 night in 5 on top of the vanilla chance, and closed biomes give 1s of grace instead of 3.
- Icons: `tools/sprites/gen20_edge.py`.

## v0.24.0: ore and gem accessories, and 25 upgrade lines
50 pre-Hardmode accessories from ore bars (copper to platinum) and gems, half of which start an upgrade line; and 100 upgrades, 4 per line, that work like Mana Flower into Arcane Flower.

- **Ores (26):** a shield for each of the 8 ores (2 to 5 defense and an effect each, worn visibly) and 18 trinkets. **Gems (24):** a ring, pendant and brooch for each of the 7 gems (rings work on hits, pendants on you, brooches mostly on kills), plus Prospector's Loupe, Gemcutter's Bracelet and Jeweler's Crown.
- **Upgrades (100):** each is made from the item before it. Steps: late pre-Hardmode, early Hardmode, mechanical bosses to Golem, and Luminite with lunar fragments. Sixteen of the steps also absorb a vanilla accessory and take over what it does (Feral Claws, Pygmy Necklace, Mana Flower, Magic Cuffs, Cobalt Shield, Obsidian Shield, Cross Necklace and others).
- **Code:** `Common/Templates/GearAccessory.cs` is the base for all 150. An upgrade is a subclass of the item it is made from (`StormcopperTarge : CopperTarge`): it overrides properties to raise numbers and calls `base` to add to a hook. `Common/Players/GearPlayer.cs` forwards hooks to worn items, `GearNPC` holds rust, dents, charge and weight on enemies, and `GearShot` marks projectiles made by effects so they never set off more.
- **To add a step to a line:** copy the last item's file, extend it, add its text and sprite. The "Upgrades into" line appears by itself.
- **Balance:** damage bonuses add up with your other bonuses instead of multiplying. Attacks scale with the hit or the weapon, with a small minimum early on. Long cooldowns are debuffs (`Content/Buffs/Gear`).
- Not part of a line: Tin Buckler, Lead Pavise, Silver Heater Shield, Gilded Scutum, Copper Headlamp, Tin Soldier, Iron Spurs, Lead Slug Pouch, Silver Suture Ring, Tungsten Ballast, Gold Pocket Dial, Platinum Cufflinks, Amethyst Pendant, Amethyst Brooch, Topaz Pendant, Topaz Brooch, Sapphire Brooch, Emerald Brooch, Ruby Brooch, Diamond Pendant, Diamond Brooch, Amber Ring, Prospector's Loupe, Gemcutter's Bracelet, Miner's Keystone.
- Sprites: `tools/sprites/gen21_gear.py` (reads `gear.json`); worn shields are recoloured from ExampleMod's layout.

| Starts with | Upgrades | About |
|---|---|---|
| Verdigris Band | Patina Coil → Toxin Vambrace → Blightcopper Torc → Rust of Ages | poison, venom, armor-eating rust |
| Conductor's Cuff | Lodestar Cuff → Arcwire Gauntlet → Tesla Regalia → Heavenwire | every Nth hit arcs to other enemies |
| Tin Whistle | Drover's Whistle → Packmaster's Horn → Marshal's Clarion → Call of the Hosts | minions, focused on your target |
| Iron Knuckle | Brawler's Cestus → Gladiator's Cestus → Colossus Cestus → Worldbreaker | melee shockwaves |
| Lead Sinker | Plumb Weight → Gravity Anchor → Singularity Weight → Dead Star | slowing, pulling and crushing |
| Moonsilver Earring | Crescent Earring → Nightsilver Choker → Lunar Diadem → Moon Unending | critical hits at night |
| Tungsten Filament | Glowing Filament → Incandescent Coil → Arclight Filament → Unburning Star | damage that builds while you keep hitting |
| Midas Signet | Banker's Signet → Tycoon's Signet → Dragon's Signet → Signet of Endless Gold | damage from carried gold |
| Platinum Tiara | Runed Tiara → Archmage's Tiara → Astral Diadem → Crown of the Magus | cheaper, stronger magic |
| Amethyst Ring | Duskgem Ring → Voidgem Ring → Nightmare Ring → Ring of the Hollow Star | bolts every Nth hit |
| Topaz Ring | Sparkgem Ring → Ring of Sudden Weather → Stormgem Ring → Ring of the First Storm | sparks and lightning |
| Sapphire Ring | Tidegem Ring → Deepgem Ring → Ring of the Undertow → Ring of Endless Tides | mana from magic hits |
| Sapphire Pendant | Seer's Pendant → Oracle's Pendant → Astrologer's Pendant → Eye of the Deep Sky | maximum mana |
| Emerald Ring | Sprigstone Ring → Wildgem Ring → Ring of the Old Forest → Ring of Evergreen | homing leaves |
| Emerald Pendant | Galegem Pendant → Skygem Pendant → Pendant of Open Skies → Pendant of the Four Winds | speed and air |
| Ruby Ring | Bloodgem Ring → Heartgem Ring → Bloodsworn Ring → Ring of Living Blood | life from hits |
| Ruby Pendant | Hearthgem Pendant → Lifewarden's Pendant → Phoenixgem Pendant → Pendant of the Undying | maximum life |
| Diamond Ring | Clearcut Ring → Brilliant Ring → Flawless Ring → Ring of Perfect Light | critical strikes |
| Amber Pendant | Resin Pendant → Fossil Pendant → Eonstone Pendant → Pendant of Stilled Time | debuffs and stopped time |
| Amber Brooch | Mosquito Brooch → Hive Brooch → Queen's Brooch → Brooch of a Thousand Wings | insects |
| Jeweler's Crown | Regal Crown → Imperial Crown → Radiant Crown → Crown of All Colors | a bit of everything, gem bolts |
| Copper Targe | Stormcopper Targe → Galvanic Shield → Thunderhead Scutum → Stormwarden's Wall | zaps attackers |
| Iron Kite Shield | Rampart Kite → Citadel Shield → Bastille Shield → Worldwall | standing still |
| Tungsten Bulwark | Hardlight Bulwark → Prismatic Bulwark → Sanctum Bulwark → Eternal Bulwark | barrier |
| Platinum Rondache | Argent Rondache → Mirrored Rondache → Champion's Rondache → Infinite Rondache | counterattacks |

## v0.25.0: three playstyles, 600 items

200 accessories, 20 upgrade lines of 5 (100 accessories), 75 held items, 75 combat potions, 75 Empowerments and 75 spell cards, split evenly between three playstyles. Any of them can be mixed.

- **Tank:** defense, and hits that come back. Tank attacks deal half their tier's base damage plus 150% of your defense for each x1, raised by **Thorns** (which also raises vanilla thorns). Blocks stop a hit completely and share one cooldown (Guard Broken); last stands share another (Borrowed Time).
- **Living Weapon:** attacks that fire on their own. **Might** raises their damage, **Tempo** how often they happen, **Reach** their size and **Amount** how many bolts, orbs, beams or spirits come out. They don't need a weapon in hand, and some are better if you don't attack.
- **Debuffer:** seven stacking afflictions that deal damage per second, raised by **Potency** and **Lasting**. The numbers above an enemy are its stacks.

| Affliction | Stacks | Lasts | What it does |
|---|---|---|---|
| Bleed | 10 | 5s | +50% damage while the enemy moves |
| Burn | 10 | 5s | on death, half the stacks jump to enemies within 12 tiles |
| Toxin | 20 | 8s | the most stacks |
| Frost | 10 | 5s | 60% damage; each stack slows non-boss enemies by 4% |
| Shock | 10 | 5s | each second, half its damage also hits another enemy within 14 tiles |
| Rot | 10 | 5s | 60% damage; each stack takes 2 defense and 1% contact damage |
| Hex | 10 | 5s | nothing until it runs out, then x1.5 of all its damage at once |

- **Numbers:** base damage by tier is 14 / 28 / 52 / 90 / 170 (Green, Orange, Pink, Lime and Red rarity). One affliction stack deals 15% of the base per second. Empowerments and cards follow the world's progress instead of a tier.
- **Caps:** +40% damage reduction, +6 Amount and +150% Tempo from all playstyle items together.
- **Held items** (new type): they work while you hold them and for 5 seconds after you switch away, and using one sets off its power. All of them share one cooldown (Spent Relic).
- **Kills** made by passive attacks and afflictions count for "Killing an enemy" on playstyle items (not on the v0.24 accessories).
- **Where from:** accessories, held items and potions are crafted; Empowerments come from Empowerment Orbs and cards from packets, like the others. All of them can also turn up in the Roguelike Run.
- **Code:** `Common/Utilities/Kit.cs` (triggers, attacks and afflictions every item is built from), `Common/Players/StylePlayer.cs` (stats, timers, boosts), `Common/GlobalNPCs/AfflictionNPC.cs`, `Common/Templates/StyleItems.cs` (base classes), `Common/Templates/IGear.cs` (the hooks, called by `GearPlayer`). Sprites: `tools/sprites/gen22_style.py`.

| Playstyle | Starts with | Upgrades |
|---|---|---|
| Tank | Briar Bracer | Briarsteel Bracer → Bramblelord Bracer → Thornheart Bracer → Bracer of the World Bramble |
| Tank | Oaken Ward | Bonebound Ward → Paladin Ward → Ghostplate Ward → Ward Eternal |
| Tank | Troll Blood Flask | Hydra Blood Flask → Unicorn Blood Flask → Phoenix Blood Flask → Titan Blood Flask |
| Tank | Gong of Tin | Gong of Brimstone → Gong of Crystal → Gong of the Jungle Lord → Gong of the Heavens |
| Tank | Penitent's Cord | Flagellant's Cord → Martyr's Cord → Saint's Cord → Cord of the Last Martyr |
| Tank | Rampart Boots | Hellforged Rampart Boots → Adamant Rampart Boots → Beetle Rampart Boots → Rampart Boots of the Immovable |
| Tank | Duelist's Knuckle | Gladiator's Knuckle → Champion's Knuckle → Warlord's Knuckle → Godbreaker Knuckle |
| Living Weapon | Paper Star | Tin Star → Pixie Star → Hallowed Star → Star of the First Night |
| Living Weapon | Loose Blade Ring | Orbiting Blade Ring → Dancing Blade Ring → Storming Blade Ring → Ring of the Blade Halo |
| Living Weapon | Rain Stick | Squall Stick → Monsoon Stick → Typhoon Stick → Stick of the Endless Storm |
| Living Weapon | Matchstick Doll | Candlewax Doll → Emberheart Doll → Pyre Doll → Doll of the Burning Sun |
| Living Weapon | Clay Drone Core | Bronze Drone Core → Crystal Drone Core → Prime Drone Core → Martian Mothership Core |
| Living Weapon | Wisp in a Cage | Wisps in a Cage → Will-o'-Wisp Cage → Poltergeist Cage → Cage of the Wild Hunt |
| Living Weapon | Beggar's Hourglass | Merchant's Hourglass → Sorcerer's Hourglass → Pharaoh's Hourglass → Hourglass of Eons |
| Debuffer | Snake Tooth | Viper Tooth → Basilisk Tooth → Wyvern Tooth → Tooth of Jormungandr |
| Debuffer | Barber's Razor | Butcher's Razor → Surgeon's Razor → Headsman's Razor → Razor of the Red Moon |
| Debuffer | Pipe of Embers | Pipe of Brimstone → Pipe of Cursed Smoke → Pipe of the Pumpkin Moon → Pipe of Solar Ash |
| Debuffer | Mourning Locket | Widow's Locket → Banshee's Locket → Locket of the Drowned Bride → Locket of the Unwept |
| Debuffer | Icicle Pin | Hoarfrost Pin → Glacier Pin → Frost Queen's Pin → Pin of the Long Winter |
| Debuffer | Quack's Satchel | Herbalist's Satchel → Toxicologist's Satchel → Plaguebearer's Satchel → Satchel of the Final Cure |

## v0.26.0: elemental weapons and artifacts

17 weapons, each with a whole kit, 6 elements that react with each other, and 90 artifacts in 18 sets. The kits and set bonuses are adapted from Genshin Impact's version 1.0 to 2.0 characters and artifacts; names, art and numbers are this mod's own. Energy is gone (bursts only have a cooldown), and energy recharge became mana.

- **Controls:** attack for the combo, Down + attack for the charged attack (or a plunge in the air, melee only), right-click for the skill, and the Elemental Burst key (C by default) for the burst. Some skills change with Down held.
- **Switching:** every weapon keeps its own cooldowns, and what a skill leaves behind goes on working. Two weapons of different elements are the point.
- **Elements:** only these 17 weapons put elements on enemies or set off reactions. Skills and bursts always apply their element, other hits every 3rd time or 2.5 seconds per enemy. The icon over an enemy shows what's on it.
- **Resonance:** every elemental weapon has 2 links, one of them Duet with another elemental weapon. Runes work on them too.

| Reaction | Elements | Effect |
|---|---|---|
| Vaporize | Fire + Water | the hit deals x2 (Water on Fire) or x1.5 |
| Melt | Fire + Ice | the hit deals x2 (Fire on Ice) or x1.5 |
| Overload | Fire + Lightning | a blast for 160% weapon damage that throws enemies back |
| Superconduct | Ice + Lightning | a blast for 60%, and half defense for 8s |
| Electrocharge | Water + Lightning | 70% every second for 4s, also to another soaked enemy |
| Frozen | Water + Ice | stops ordinary enemies for 3s, slows bosses |
| Shatter | Stone or a greatsword on a frozen enemy | 140% |
| Swirl | Wind + any of the four | 70% of that element within 7 tiles, and spreads it |
| Crystallize | Stone + any of the four | a shard that gives a shield for 15s |

**Mastery** raises all of them, with diminishing returns: at 200, amplified hits deal x1.35 of what they would and blasts x2.5.

| Weapon | Type | Stage | Damage/use time | Kit | Kit based on |
|---|---|---|---|---|---|
| Mendfrost | Ice sword | 1 | 13/18 | a sprite of frost keeps you going, and marked enemies give life back. | Qiqi |
| Popcracker Primer | Fire tome | 2 | 20/28 | everything bounces, bursts and leaves more behind. | Klee |
| Westwind Oath | Wind sword | 3 | 25/20 | throws enemies about and keeps its bearer standing. | Jean |
| Violet Decree | Lightning sword | 4 | 28/16 | Lightning sword that marks a spot and blinks to it. | Keqing |
| Dawnwing | Fire greatsword | 4 | 44/32 | three burning slashes, and a firebird for a finish. | Diluc |
| Chalkbloom | Stone sword | 5 | 47/19 | every hit near it makes the ground bloom. | Albedo |
| Hymn of Breezes | Wind bow | 5 | 40/17 | Wind bow that lifts, gathers and scatters. Its great wind takes on the elements of others. | Venti |
| Tidereader's Almanac | Water tome | 5 | 47/22 | traps enemies in a bubble and makes them pay for the next hit. | Mona |
| Midsummer Flare | Fire bow | 6 | 46/14 | Fire bow that shoots fireworks, and gets hotter the longer the show goes on. | Yoimiya |
| Wandering Maple | Wind sword | 6 | 62/18 | gathers enemies, falls on them like a leaf, and carries their elements on. | Kazuha |
| Two-Faced Tide | Water bow | 7 | 62/17 | Water bow that turns into a pair of blades. Marks enemies with a riptide and rips it open. | Childe |
| Bedrock Contract | Stone spear | 8 | 94/22 | a pillar, a shield, and at last a falling mountain. | Zhongli |
| Winter's Grudge | Ice greatsword | 8 | 145/32 | Ice greatsword of a dancer. Collects every slight against it, and settles them all at once. | Eula |
| Nightbane Vigil | Wind spear | 9 | 122/18 | puts on a mask, pays in blood, and falls again and again. | Xiao |
| First Snow | Ice sword | 10 | 185/16 | Ice sword of quiet, precise cuts, and a storm that follows them. | Ayaka |
| The Last Usher | Fire spear | 10 | 265/19 | strongest when you are closest to it. | Hu Tao |
| Frostlotus | Ice bow | 11 | 300/20 | Ice bow for one perfect shot at a time. Each arrow blooms where it lands. | Ganyu |

- **Artifacts:** accessories in five pieces (Bloom, Plume, Hourglass, Chalice, Crown), one of each at a time, in normal accessory slots. Each has a random main stat and up to 4 random substats. 2 and 4 pieces of a set give its bonuses.
- **Getting them:** every boss drops an Artifact Cache (2 artifacts and some Gilded Dust). Any set's Bloom can be crafted from Gilded Dust at a Tinkerer's Workshop, and Shimmer turns a piece into the next one of its set with new stats.
- **Leveling:** Shift + right-click in the inventory, for Gilded Dust. Every 4 levels add or raise a substat. The highest level is 4, then 8 (evil boss), 12 (Hardmode), 16 (Plantera) and 20 (Moon Lord). Ctrl + right-click breaks one into dust and returns three quarters of what was spent.

| Set | Drops from | 2 pieces | 4 pieces | Based on |
|---|---|---|---|---|
| Arena Laurels | from the start | +8% damage | +25% normal attack damage with elemental swords, greatswords and spears | Gladiator's Finale |
| Vagabond Minstrel | from the start | +80 Mastery | +30% charged attack damage with elemental bows and tomes | Wanderer's Troupe |
| Gentle Rosary | from the start | +15% healing from elemental weapons | Using a skill or burst gives +25% more and +4 life regeneration per second for 10s | Maiden Beloved |
| Storm's Hush | from the start | +6 defense and immunity to Electrified | +25% damage to enemies with Lightning on them | Thundersoother |
| Ashen Pilgrim | from the start | +6 defense and immunity to On Fire! | +25% damage to enemies with Fire on them | Lavawalker |
| Courtly Etiquette | evil boss | +20% burst damage | Using a burst gives +12% damage for 12s | Noblesse Oblige |
| Evergreen Hunter | evil boss | +12% Wind damage | +60% Swirl damage; Swirled enemies take x1.25 damage of the swirled element for 10s | Viridescent Venerer |
| Tempest's Ire | evil boss | +12% Lightning damage | +40% Overload, Electrocharge and Superconduct damage; These reactions also take 1s off your skill's cooldown (CD: 0.8s) | Thundering Fury |
| Kindled Coven | Hardmode | +12% Fire damage | +40% Overload damage, +15% Vaporize and Melt; Using a skill gives +6% Fire damage for 10s, up to 3 times | Crimson Witch of Flames |
| Lost in Snow | Hardmode | +12% Ice damage | Elemental weapons get +15% critical strike chance against enemies with Ice on them, +25% if they are frozen | Blizzard Strayer |
| Crimson Errantry | Hardmode | +20% plain damage with elemental weapons | A kill with an elemental weapon makes charged attacks free and deal +40% damage for 10s | Bloodstained Chivalry |
| Weathered Strata | Hardmode | +12% Stone damage | Picking up a crystal shard gives +25% damage of its element for 10s | Archaic Petra |
| Homeward Meteor | Hardmode | +35% shield strength | +30% normal and charged attack damage while you have a shield from an elemental weapon | Retracing Bolide |
| Abyssal Mariner | Plantera | +12% Water damage | Using a skill gives +30% normal and charged attack damage for 15s | Heart of Depth |
| Thousandfold Garrison | Plantera | +10% max life | Skill hits give +10% damage and +30% shield strength for 3s | Tenacity of the Millelith |
| Wan Candle | Plantera | +20% plain damage with elemental weapons | Skill hits give +6% damage for 7s, up to 2 times (CD: 0.3s); At 2, the plain damage bonus is doubled | Pale Flame |
| Shrine Cord | Lunatic Cultist | +8% damage | Using a skill also spends 20 mana, if you have it: +40% normal, charged and plunge damage for 10s | Shimenawa's Reminiscence |
| Parted Threads | Lunatic Cultist | +50 max mana and faster mana regeneration | +1% burst damage for every 8 max mana, up to +60% | Emblem of Severed Fate |

- **Not included:** anything that needs Dendro (it came after 2.0), and extra copies of a character (constellations) as upgrades; a few of their effects are part of the kits.
- **Code:** `Common/Elements/` (`ElementNPC` holds auras and reactions, `ElementPlayer` stats and cooldowns, `ElementalArm` the weapon base, `Artifact` and `ArtifactSet`), `Content/Projectiles/Elements/`, sprites `tools/sprites/gen23_elements.py`.

## v0.27.0: more elemental weapons, Grass, constellations

29 more elemental weapons (46 in all), the element Grass with 7 reactions, 90 more artifacts (18 sets, 36 in all), and constellations for every elemental weapon. Kits and bonuses are adapted from Genshin Impact's 5-star characters after 2.0 up to 5.0 and that time's artifacts; names, art and numbers are this mod's own.

- **Constellations** work like Resonance: six partner items per weapon, vanilla or from this mod, each switching on one effect while you carry or wear it (an open Void Bag counts). C3 and C5 are always +25% skill and burst damage. The full list is in `CONSTELLATIONS.md`.
- **Gauge:** pips or a small bar under you show what the weapon in your hand saves up (Shells, Resolve, Bond and so on) and its skill charges.
- **Bond:** some weapons put a Bond on you. Healing from elemental weapons goes into it before you get any, and those weapons grow with it. It fades after 30s.

| Reaction | Elements | Effect |
|---|---|---|
| Burning | Fire + Grass | 35% weapon damage every 0.5s for 4s, and the enemy counts as having Fire on it |
| Bloom | Water + Grass | drops a seed that bursts after 6s for 120% within 5 tiles. Up to 5 seeds |
| Hyperbloom | Lightning near a seed | the seed becomes a homing dart for 180% |
| Burgeon | Fire near a seed | the seed bursts at once for 180% within 6 tiles |
| Quicken | Lightning + Grass | for 8s, enables the next two |
| Aggravate | Lightning on a quickened enemy | the hit deals +50%, 3 times a second at most |
| Spread | Grass on a quickened enemy | the hit deals +55%, 3 times a second at most |

| Weapon | Type | Stage | Damage/use time | Kit | Kit based on |
|---|---|---|---|---|---|
| Scraphunter's Bow | Ice bow | 2 | 15/20 | throws frost bombs, then shoots with frozen hands. | Aloy |
| Moonjelly Grimoire | Water tome | 3 | 21/26 | a moon jelly keeps watch, and a gown of tides turns attacks into care. | Kokomi |
| Thicket Warden | Grass bow | 3 | 22/20 | every careful shot opens into seeking buds. | Tighnari |
| White Viper Pharmacopeia | Grass tome | 4 | 26/24 | shields, small cures, and a bite for whatever interrupts. | Baizhu |
| Bubbling Dosage | Water bow | 4 | 27/19 | bubbles that bounce, burst and cure. | Sigewinne |
| Ember Lioness | Fire greatsword | 4 | 42/32 | stands in the coals, then throws the weapon aside and uses her fists. | Dehya |
| Oni's Cudgel | Stone greatsword | 5 | 60/32 | saves up strength and spends it all in one go. | Itto |
| Severed Crane | Ice spear | 5 | 46/21 | lends its cold to every Ice weapon you carry. | Shenhe |
| Foxfire Folio | Lightning tome | 5 | 45/24 | shrines that strike on their own, and a sky that takes them back. | Yae Miko |
| Lotus Dancer | Water sword | 5 | 47/18 | three steps, and the water around you starts to bloom. | Nilou |
| Cold Iron Knuckles | Ice gauntlets | 6 | 50/12 | punches faster than he can afford to, and gets it back with one blow. | Wriothesley |
| Jackal's Verdict | Lightning spear | 6 | 57/18 | takes on the jackal, and passes sentence when the eye opens. | Cyno |
| Sleight of Flame | Fire bow | 6 | 54/20 | pays with life, and pulls the finale out of a hat. | Lyney |
| Raincourt Blade | Water sword | 6 | 58/15 | a likeness takes the blow while the blade falls like rain. | Ayato |
| Dreamseed Codex | Grass tome | 7 | 63/22 | hurt one dreamer with a reaction, and all of them feel it. | Nahida |
| Drifter's Halo | Wind tome | 7 | 60/16 | Wind tome for someone who would rather not touch the ground. | Wanderer |
| Mirrored Syllogism | Grass sword | 7 | 75/17 | mirrors of light repeat every argument. | Alhaitham |
| Vinehook Cleaver | Grass greatsword | 7 | 108/30 | swings around its prey, then ends the hunt with one great shot. | Kinich |
| Loaded Dice | Water bow | 7 | 67/18 | threads, dice, and one shot that was never fair. | Yelan |
| Rosethorn Parasol | Stone greatsword | 8 | 125/32 | Stone greatsword that is also a parasol, and also a shotgun. | Navia |
| Cloudcrane Fan | Wind tome | 8 | 88/22 | leaps from cloud to cloud, and comes down hard. | Xianyun |
| Perfumer's Lamp | Grass spear | 8 | 92/20 | a lamp that drinks smoke and breathes it out as something sharper. | Emilie |
| Sharkwake Almanac | Water tome | 8 | 92/20 | rides a wave with a shark in it, and the shark is hungry. | Mualani |
| Silken Shears | Stone sword | 9 | 133/16 | folded dolls cut to measure, and defense is part of the pattern. | Chiori |
| Nightwatch Rapier | Lightning sword | 9 | 138/15 | borrows against its own life, and collects with interest. | Clorinde |
| Thunder's Repose | Lightning spear | 10 | 228/19 | gathers everyone's resolve, and lets it go in one cut. | Raiden |
| Encore of Tears | Water sword | 10 | 205/16 | the masks play for her, and every tear makes the house louder. | Furina |
| Sovereign Tidecall | Water tome | 10 | 255/26 | weighs, and then passes a sentence of pure water. | Neuvillette |
| Crimson Debt | Fire spear | 11 | 340/17 | marks what is owed, collects it in blood, and burns brighter the deeper the debt. | Arlecchino |

- Cold Iron Knuckles swing like a melee weapon but deal magic damage.
- Scraphunter's Bow has constellations of this mod's own, because its character has none.

| Set | Drops from | 2 pieces | 4 pieces | Based on |
|---|---|---|---|---|
| Heartwood Elegy | evil boss | +12% Grass damage | Skill and burst hits make enemies take x1.25 Grass damage for 8s | Deepwood Memories |
| Ballad of Yore | evil boss | +15% healing from elemental weapons | Healing from elemental weapons fills a song, up to 100 life; Hits with elemental weapons sing it: each uses up to 20 and deals 3 damage more for each | Song of Days Past |
| Hollowed Splendor | Hardmode | +8 defense | Stone hits give +4 defense and +6% Stone damage for 6s, up to 4 times (CD: 0.3s) | Husk of Opulent Dreams |
| Tidal Nacre | Hardmode | +15% healing from elemental weapons | Healing from elemental weapons gathers as foam, which bursts around you after 3s for 8 damage per life healed, up to 800 | Ocean-Hued Clam |
| Dreamer's Gilt | Hardmode | +80 Mastery | A reaction gives +100 Mastery and +7% damage for 8s | Gilded Dreams |
| Caravan of Ruins | Hardmode | +12% Wind damage | Charged hits give +10% attack speed and +35% normal, charged and plunge damage for 15s | Desert Pavilion Chronicle |
| Cinnabar Ascent | Plantera | +8% damage | Using a burst gives +8% damage for 16s, and +10% more each time you lose life during it, up to 4 times | Vermillion Hereafter |
| Incense for the Absent | Plantera | +8% damage | Normal hits with elemental weapons have a 36% chance to deal +70% damage. Each one that doesn't raises the chance by 20% | Echoes of an Offering |
| Lost Eden's Garland | Plantera | +80 Mastery | +40% Bloom, Hyperbloom and Burgeon damage, and +10% more for 10s each time one happens, up to 4 times | Flower of Paradise Lost |
| Naiad's Reverie | Plantera | +12% Water damage | Hits of 1, 2 or 3 different kinds (normal, charged, plunge, skill, burst) within 8s of each other give +7%, +15% or +25% damage | Nymph's Dream |
| Simurgh Nectar | Plantera | +10% max life | +10% skill and burst damage, and +8% more for 5s each time you get hit, up to 5 times | Vourukasha's Glow |
| Grand Tribunal | Plantera | +15% normal and charged attack damage | Every time your life goes up or down by 1% or more at once: +8% critical strike chance for 5s, up to 3 times | Marechaussee Hunter |
| Gilded Ensemble | Plantera | +20% skill damage | +25% skill damage, and +25% more while no normal, charged or plunge hit of yours has landed for 2s | Golden Troupe |
| Midnight Echo | Lunatic Cultist | +8% damage | Using a skill gives +20% Stone damage for 10s, +50% instead while you have a shield from an elemental weapon | Nighttime Whispers in the Echoing Woods |
| Whimsical Refrain | Lunatic Cultist | +8% damage | Every time your Bond changes: +12% damage for 6s, up to 3 times | Fragment of Harmonic Whimsy |
| Unspoken Smoulder | Lunatic Cultist | +8% damage | +35% damage to Burning enemies with elemental weapons | Unfinished Reverie |
| Hero's Chronicle | Lunatic Cultist | +50 max mana and faster mana regeneration | A reaction gives +22% damage for 12s, to the element that was on the enemy and to the one of the weapon you hold | Scroll of the Hero of Cinder City |
| Obsidian Vow | Lunatic Cultist | +15% damage while your elemental weapon is in its stance | Using a skill or burst gives +20% critical strike chance for 6s | Obsidian Codex |

- **Code:** `Common/Elements/Constellations.cs` and `ConstellationLinks.cs`, `ArmGauge.cs`, `Content/Projectiles/Elements/SeedCore.cs`, sprites `tools/sprites/gen24_elements2.py` (run after gen23).

## v0.28.0: the Echo Well

Elemental weapons no longer follow progression. All of them are as strong as an early Hardmode weapon, they differ in how they play, and they only come from the Echo Well. This replaces what v0.26 and v0.27 say about their stages, damage and recipes. 24 three-star and 111 four-star weapons join the 46, which are now the five-stars: 181 in all.

- **Primal Gems:** every boss drops 1 to 3, once per fight (pairs count as one). They can't be bought, sold or crafted.
- **Opening it:** right-click a gem, or press K. It works once 5 different bosses are beaten in the world, vanilla or from this mod.
- **Pulling:** 1 gem per pull, 1 or up to 10 at a time. 1% for a 5-star, 9% for a 4-star, 90% for a 3-star. A 4-star or better comes at least every 10 pulls, a 5-star at least every 80. No featured weapons and no 50/50: every weapon of a tier is equally likely. The counts belong to the character.
- **In numbers:** a 5-star takes 55 pulls on average, so about 28 boss fights at 2 gems each. Expect one or two in a normal playthrough, more with farming.
- **Collection:** the second tab shows all 181 and which ones this character has pulled.
- **Spares:** Ctrl + right-click breaks one into Gilded Dust for artifacts (3, 10 or 40). Favorited weapons are safe, and a 5-star only breaks if you carry a second copy.
- **Power:** damage = 12 + 31 x use time / 18, for every weapon. The 12 is what an enemy with 24 defense takes off a hit, so fast and slow weapons deal the same per second against early Hardmode enemies. Stars add effects, not damage. Nothing raises it later except artifacts, constellations, reactions and your other gear.
- **3 and 4 stars:** a combo, a charged attack, a plunge (melee) and one passive. No element, skill, burst or constellations. The passives come from the 3 and 4 star weapons of Genshin Impact up to version 5.0, rewritten for this game; names and art are this mod's own. Where the original asks for a skill, burst or team, these ask for a charged attack, a debuff or the weapons in your hotbar.
- **Resonance:** the 5-stars' Duet partners are ordinary weapons now, because another pull can't be planned for. The 3 and 4 stars have no links.
- **Roguelike Run:** elemental weapons are out of the chests; bosses there drop gems too.

| Style | Better | Worse |
|---|---|---|
| Duelist | +12% critical strike chance | -10% skill damage |
| Flurry, Barrage, Volley | fast; +15% normal damage | -15% charged damage |
| Crusher | slow; ignores 12 defense | -10% charged damage |
| Charger | +20% charged damage | -10% normal damage |
| Diver | +40% plunge damage | -15% charged damage |
| Guardian | +10 defense, +25% shield strength | -10% burst damage |
| Sniper | slow; +20% charged damage, +8% critical strike chance | -20% normal damage |
| Caller | +20% skill damage | -10% normal damage |
| Finisher | +20% burst damage | -10% normal damage |
| Reactor | +80 Mastery | -15% charged damage |
| Mender | +25% healing from elemental weapons | -10% damage |

| 5-star | Type | Style | Damage/use time |
|---|---|---|---|
| Mendfrost | Ice sword | Mender | 43/18 |
| Popcracker Primer | Fire tome | Charger | 58/27 |
| Westwind Oath | Wind sword | Mender | 46/20 |
| Violet Decree | Lightning sword | Duelist | 41/17 |
| Dawnwing | Fire greatsword | Crusher | 67/32 |
| Chalkbloom | Stone sword | Caller | 46/20 |
| Hymn of Breezes | Wind bow | Caller | 41/17 |
| Tidereader's Almanac | Water tome | Finisher | 50/22 |
| Midsummer Flare | Fire bow | Barrage | 31/11 |
| Wandering Maple | Wind sword | Diver | 45/19 |
| Two-Faced Tide | Water bow | Duelist | 41/17 |
| Bedrock Contract | Stone spear | Guardian | 50/22 |
| Winter's Grudge | Ice greatsword | Finisher | 67/32 |
| Nightbane Vigil | Wind spear | Diver | 43/18 |
| First Snow | Ice sword | Finisher | 40/16 |
| The Last Usher | Fire spear | Charger | 46/20 |
| Frostlotus | Ice bow | Sniper | 60/28 |
| Scraphunter's Bow | Ice bow | Barrage | 33/12 |
| Moonjelly Grimoire | Water tome | Mender | 53/24 |
| Thicket Warden | Grass bow | Sniper | 57/26 |
| White Viper Pharmacopeia | Grass tome | Mender | 53/24 |
| Bubbling Dosage | Water bow | Mender | 46/20 |
| Ember Lioness | Fire greatsword | Guardian | 67/32 |
| Oni's Cudgel | Stone greatsword | Charger | 67/32 |
| Severed Crane | Ice spear | Caller | 48/21 |
| Foxfire Folio | Lightning tome | Caller | 53/24 |
| Lotus Dancer | Water sword | Reactor | 43/18 |
| Cold Iron Knuckles | Ice gauntlets | Flurry | 33/12 |
| Jackal's Verdict | Lightning spear | Finisher | 43/18 |
| Sleight of Flame | Fire bow | Sniper | 57/26 |
| Raincourt Blade | Water sword | Flurry | 36/14 |
| Dreamseed Codex | Grass tome | Reactor | 50/22 |
| Drifter's Halo | Wind tome | Volley | 36/14 |
| Mirrored Syllogism | Grass sword | Reactor | 41/17 |
| Vinehook Cleaver | Grass greatsword | Caller | 64/30 |
| Loaded Dice | Water bow | Finisher | 43/18 |
| Rosethorn Parasol | Stone greatsword | Crusher | 67/32 |
| Cloudcrane Fan | Wind tome | Diver | 50/22 |
| Perfumer's Lamp | Grass spear | Caller | 46/20 |
| Sharkwake Almanac | Water tome | Crusher | 57/26 |
| Silken Shears | Stone sword | Caller | 40/16 |
| Nightwatch Rapier | Lightning sword | Flurry | 36/14 |
| Thunder's Repose | Lightning spear | Finisher | 45/19 |
| Encore of Tears | Water sword | Caller | 40/16 |
| Sovereign Tidecall | Water tome | Charger | 57/26 |
| Crimson Debt | Fire spear | Duelist | 41/17 |

| 4-star | Type | Style | Damage/use time | Passive | Based on |
|---|---|---|---|---|---|
| Cragborn Longsword | sword | Flurry | 34/13 | Killing an enemy, or 20 hits on a boss, gives +10% damage for 30s, up to 3 times | Blackcliff Longsword |
| Cragborn Slasher | greatsword | Crusher | 71/34 | Killing an enemy, or 20 hits on a boss, gives +10% damage for 30s, up to 3 times | Blackcliff Slasher |
| Cragborn Pole | spear | Charger | 50/22 | Killing an enemy, or 20 hits on a boss, gives +10% damage for 30s, up to 3 times | Blackcliff Pole |
| Cragborn Warbow | bow | Barrage | 29/10 | Killing an enemy, or 20 hits on a boss, gives +10% damage for 30s, up to 3 times | Blackcliff Warbow |
| Cragborn Agate | tome | Volley | 36/14 | Killing an enemy, or 20 hits on a boss, gives +10% damage for 30s, up to 3 times | Blackcliff Agate |
| Zephyr Guard Sword | sword | Duelist | 43/18 | Critical hits have a 60% chance to give back 20 mana and take 1.5s off the skills and bursts of all your elemental weapons (CD: 8s) | Favonius Sword |
| Zephyr Guard Greatsword | greatsword | Duelist | 60/28 | Critical hits have a 60% chance to give back 20 mana and take 1.5s off the skills and bursts of all your elemental weapons (CD: 8s) | Favonius Greatsword |
| Zephyr Guard Lance | spear | Duelist | 46/20 | Critical hits have a 60% chance to give back 20 mana and take 1.5s off the skills and bursts of all your elemental weapons (CD: 8s) | Favonius Lance |
| Zephyr Guard Warbow | bow | Duelist | 43/18 | Critical hits have a 60% chance to give back 20 mana and take 1.5s off the skills and bursts of all your elemental weapons (CD: 8s) | Favonius Warbow |
| Zephyr Guard Codex | tome | Duelist | 46/20 | Critical hits have a 60% chance to give back 20 mana and take 1.5s off the skills and bursts of all your elemental weapons (CD: 8s) | Favonius Codex |
| Crownguard Sword | sword | Duelist | 43/18 | Every hit that isn't critical gives +8% critical strike chance, up to 5 times. A critical hit uses them up | Royal Longsword |
| Crownguard Greatsword | greatsword | Crusher | 71/34 | Every hit that isn't critical gives +8% critical strike chance, up to 5 times. A critical hit uses them up | Royal Greatsword |
| Crownguard Spear | spear | Flurry | 38/15 | Every hit that isn't critical gives +8% critical strike chance, up to 5 times. A critical hit uses them up | Royal Spear |
| Crownguard Bow | bow | Sniper | 60/28 | Every hit that isn't critical gives +8% critical strike chance, up to 5 times. A critical hit uses them up | Royal Bow |
| Crownguard Grimoire | tome | Charger | 57/26 | Every hit that isn't critical gives +8% critical strike chance, up to 5 times. A critical hit uses them up | Royal Grimoire |
| Playwright's Sword | sword | Charger | 50/22 | Charged hits have a 40% chance to bring an encore: the next charged attack is free and twice as fast (CD: 5s) | Sacrificial Sword |
| Playwright's Greatsword | greatsword | Charger | 67/32 | Charged hits have a 40% chance to bring an encore: the next charged attack is free and twice as fast (CD: 5s) | Sacrificial Greatsword |
| Playwright's Bow | bow | Sniper | 60/28 | Charged hits have a 40% chance to bring an encore: the next charged attack is free and twice as fast (CD: 5s) | Sacrificial Bow |
| Playwright's Fragments | tome | Charger | 57/26 | Charged hits have a 40% chance to bring an encore: the next charged attack is free and twice as fast (CD: 5s) | Sacrificial Fragments |
| Seedcutter | sword | Charger | 50/22 | Critical hits plant a seed, up to 3 (CD: 1s); A charged attack harvests them: 12 mana and a strike for 50% weapon damage each | Amenoma Kageuchi |
| Vermilion Spindle | sword | Guardian | 50/22 | Charged hits deal 150% of your defense more (CD: 1.5s) | Cinnabar Spindle |
| Gnawing Desire | sword | Charger | 50/22 | +16% charged damage, and charged hits poison with venom for 6s; Venom makes your hits on that enemy 12% more likely to be critical | Festering Desire |
| Drowned Finale | sword | Charger | 50/22 | A charged attack puts a Bond of 12% max life on you, and hits pay off 1.5% each; Paying it off gives +22% damage for 12s | Finale of the Deep |
| Ash River Sabre | sword | Charger | 50/22 | Charged attacks have +16% critical strike chance and restore 5 mana a second for 5s | Fleuve Cendre Ferryman |
| War Flute | sword | Guardian | 50/22 | A charged attack gives +14 defense and +10% damage for 15s | Flute of Ezpitzal |
| Iron Wasp | sword | Flurry | 34/13 | Hitting an enemy with an element or a debuff on it gives +8% damage for 6s, up to 3 times (CD: 1s); Hits have a 20% chance to poison | Iron Sting |
| Cagebreaker | sword | Duelist | 43/18 | Hits let loose a gust for 180% weapon damage and give +15% damage for 8s (CD: 8s) | Kagotsurube Isshin |
| Lionthroat | sword | Duelist | 43/18 | +24% damage to burning or electrified enemies, by element or by debuff; Killing one of them roars: 80% weapon damage within 7 tiles | Lion's Roar |
| Draft: Rancor | sword | Guardian | 43/18 | Hits give +5% damage and +3 defense for 6s, up to 4 times (CD: 0.3s) | Prototype Rancour |
| Sapling Blade | sword | Duelist | 43/18 | Every 12s, a hit drops a leaf. Picking it up gives +80 Mastery and +12% damage for 12s | Sapwood Blade |
| Fallen Star Shortblade | sword | Flurry | 34/13 | Hits have a 50% chance to bring down a star for 200% weapon damage within 4 tiles (CD: 7s) | Sword of Descension |
| Order of Two Faces | sword | Duelist | 43/18 | Every 6s, a hit shows one of its faces in turn; [+] White heals 4% max life; [+] Black deals 240% weapon damage within 4 tiles | Sword of Narzissenkreuz |
| Backstreet Flash | sword | Flurry | 34/13 | +18% damage; [-] Getting hit switches this off for 5s | The Alley Flash |
| Nightblack Sword | sword | Duelist | 43/18 | +16% normal and charged damage; Critical hits heal 2% max life (CD: 4s) | The Black Sword |
| Dockhand's Gaff | sword | Charger | 50/22 | Getting hurt or healed by 2 or more life gives a mark, up to 3 (CD: 1s); A charged attack uses them for 10s. For each: 8 mana, +7% damage and +25 Mastery | The Dockhand's Assistant |
| Hollow Flute | sword | Flurry | 34/13 | Every 5th hit plays a note: 120% weapon damage within 5 tiles | The Flute |
| Rainshade Edge | sword | Duelist | 43/18 | A hit marks one enemy at a time for 10s: it takes 24% more damage from this weapon; If it dies marked, you get 30 mana and the next hit can mark at once | Toukabou Shigure |
| Wolfsbite | sword | Charger | 50/22 | +16% charged damage. Each hit gives charged attacks +6% critical strike chance for 10s, up to 4 times (CD: 0.2s) | Wolf-Fang |
| Moonlit Scimitar | sword | Duelist | 43/18 | Every 10s in your hand: restores 15 mana, 1 more for every 10 Mastery, and gives +15% damage for 5s | Xiphos' Moonlight |
| Redwave Cleaver | greatsword | Charger | 67/32 | +1% charged damage for every 8 max mana, up to +50% | Akuoumaru |
| Landsplitter | greatsword | Crusher | 71/34 | Hitting a burning enemy, by element or by debuff, gives +30% charged damage for 8s; Charged hits set enemies on fire for 4s | Earth Shaker |
| Woodland Regalia | greatsword | Duelist | 60/28 | Every 12s, a hit drops a leaf. Picking it up gives +80 Mastery and +12% damage for 12s | Forest Regalia |
| Orchard Hook | greatsword | Diver | 64/30 | Plunges have +20% critical strike chance and give +18% damage for 10s when they hit | Fruitful Hook |
| Orebound Longsteel | greatsword | Charger | 67/32 | +12% charged damage, and charged attacks restore 6 mana a second for 6s | Katsuragikiri Nagamasa |
| Stonepact Greatsword | greatsword | Duelist | 60/28 | +6% damage and +3% critical strike chance for each other elemental weapon of any star in your hotbar, up to 4 | Lithic Blade |
| Catch of the Day | greatsword | Charger | 67/32 | +10% charged damage. Charged hits drop a giant tuna on the enemy: 200% weapon damage within 6 tiles (CD: 10s) | Luxurious Sea-Lord |
| Armored Bloom | greatsword | Guardian | 69/33 | Charged hits, and hits on enemies with an element or a debuff, give +12% damage and +50 Mastery for 8s | Mailed Flower |
| Aquamarine Falx | greatsword | Crusher | 71/34 | Every 10s in your hand: +8% damage for 7s, and 0.15% more for each Mastery, up to +35% | Makhaira Aquamarine |
| Timberman's Saw | greatsword | Charger | 67/32 | Getting hurt or healed by 2 or more life gives a mark, up to 3 (CD: 1s); A charged attack uses them for 10s. For each: 8 mana, +7% damage and +25 Mastery | Portable Power Saw |
| Draft: Archaic | greatsword | Crusher | 71/34 | Hits have a 50% chance to deal 240% weapon damage more within 5 tiles (CD: 9s) | Prototype Archaic |
| Rainhewer | greatsword | Crusher | 71/34 | +24% damage to wet or electrified enemies, by element or by debuff | Rainslasher |
| Serpent's Backbone | greatsword | Crusher | 71/34 | Every 4s in your hand gives +6% damage, up to 5 times; [-] And 3% more damage taken each. Getting hit takes 1 away, putting it away takes all | Serpent Spine |
| Buried Starsilver | greatsword | Crusher | 71/34 | Hits have a 60% chance to drop an icicle for 110% weapon damage, 220% on frozen or frostburnt enemies (CD: 7s); It gives Frostburn for 4s | Snow-Tombed Starsilver |
| Speaking Stick | greatsword | Duelist | 60/28 | +20% damage while you have a debuff, and for 8s after getting hit | Talking Stick |
| Stillwater Bell | greatsword | Guardian | 69/33 | Getting hit gives a shield of 20% max life for 10s (CD: 25s); +14% damage while you have a shield from an elemental weapon | The Bell |
| Undertide | greatsword | Duelist | 60/28 | Charged hits heal 2% max life (CD: 3s); Being healed by 2 or more life at once gives +18% damage for 8s | Tidal Shadow |
| Grand Supreme Toy Sword | greatsword | Duelist | 60/28 | +1.5% damage for every townsperson living in your world, up to +24% | Ultimate Overlord's Mega Magic Sword |
| Sightless White | greatsword | Guardian | 69/33 | Hits give +6% damage and +4 defense for 6s, up to 4 times (CD: 0.5s) | Whiteblind |
| Fjordsong | spear | Duelist | 46/20 | +30 Mastery and +5% damage for each different element among the weapons in your hotbar, up to 4 | Ballad of the Fjords |
| Crescent Halfpike | spear | Flurry | 38/15 | For 5s after a charged hit, every hit cuts once more for 25% weapon damage | Crescent Pike |
| Arena Rule | spear | Duelist | 46/20 | 2 or more enemies within 20 tiles: +14% damage and +12 defense; Fewer: +24% damage | Deathmatch |
| Sandsage Dialogues | spear | Charger | 50/22 | Charged hits heal 1.5% max life and restore 12 mana (CD: 3s) | Dialogues of the Desert Sages |
| Fair Share | spear | Guardian | 50/22 | Getting hit restores 40 mana and heals 4% max life over 4s (CD: 8s) | Rightful Reward |
| Wyrmbane | spear | Duelist | 46/20 | +24% damage to wet or burning enemies, by element or by debuff | Dragon's Bane |
| Drakespine Lance | spear | Flurry | 38/15 | Hits have a 60% chance to drop an icicle for 110% weapon damage, 220% on frozen or frostburnt enemies (CD: 7s); It gives Frostburn for 4s | Dragonspine Spear |
| Iris Strider | spear | Guardian | 50/22 | A charged attack gives +12 defense and +15% movement speed for 15s, and leaps you out of the way | Footprint of the Rainbow |
| Crossed Kitespear | spear | Charger | 50/22 | +12% charged damage, and charged attacks restore 6 mana a second for 6s | Kitain Cross Spear |
| Stonepact Spear | spear | Flurry | 38/15 | +6% damage and +3% critical strike chance for each other elemental weapon of any star in your hotbar, up to 4 | Lithic Spear |
| Windborne Letter | spear | Duelist | 46/20 | Hitting an enemy with an element or a debuff on it gives +12% damage and +50 Mastery for 10s | Missive Windspear |
| Moonfang | spear | Duelist | 46/20 | Every 12s, a hit drops a leaf. Picking it up gives +20% damage for 12s | Moonpiercer |
| Cliffhold Bolt | spear | Charger | 50/22 | +12% charged damage, and +12% more for 10s after you switch to it from another elemental weapon; You slide down walls slowly | Mountain-Bracing Bolt |
| Miner's Drill | spear | Charger | 50/22 | Getting hurt or healed by 2 or more life gives a mark, up to 3 (CD: 1s); A charged attack uses them for 10s. For each: 8 mana, +9% damage and 5 defense ignored | Prospector's Drill |
| Draft: Starglitter | spear | Charger | 50/22 | A charged attack gives +10% normal and charged damage for 12s, up to 2 times | Prototype Starglitter |
| Fisher's Due | spear | Charger | 50/22 | +16% charged damage, and +1% for every fishing quest you have finished, up to +20% more | The Catch |
| Wavebreak Pike | spear | Charger | 50/22 | +1% charged damage for every 8 max mana, up to +50% | Wavebreaker's Fin |
| Back-Alley Hunter | bow | Sniper | 60/28 | Every second put away gives +2% damage, up to +24%. 4s after taking it out, it loses 4% a second | Alley Hunter |
| Chainsnapper | bow | Barrage | 29/10 | +5% damage for each other elemental weapon of any star in your hotbar, up to 4. With 3 or more, +30 Mastery too | Chain Breaker |
| Cloudwrought | bow | Sniper | 60/28 | A charged attack gives +40 Mastery and +7% damage for 18s, up to 2 times | Cloudforged |
| Pulley Bow | bow | Barrage | 29/10 | Hits give +3% damage and attack speed for 5s, up to 6 times (CD: 0.3s) | Compound Bow |
| Line's End | bow | Duelist | 43/18 | After a charged attack, the next 3 hits within 15s burst for 90% weapon damage within 3 tiles (CD: 12s) | End of the Line |
| Fading Afterglow | bow | Barrage | 29/10 | Its light changes every 7s when you hit: +8% damage, then +13%, then +18%, and around again | Fading Twilight |
| Warding Bow | bow | Duelist | 43/18 | +10% normal and charged damage, doubled above 90% mana | Hamayumi |
| Ibisbeak | bow | Sniper | 60/28 | A charged hit gives +40 Mastery and +8% charged damage for 6s, up to 2 times | Ibis Piercer |
| Squire of the Wood | bow | Duelist | 43/18 | A charged attack gives +60 Mastery and +8% damage for 12s (CD: 15s); When it ends, the nearest enemy takes 180% weapon damage | King's Squire |
| Midnight Waltz | bow | Duelist | 43/18 | Normal hits give +20% charged damage for 5s, and charged hits +20% normal damage for 5s | Mitternachts Waltz |
| Moonwave Bow | bow | Sniper | 60/28 | +1% charged damage for every 8 max mana, up to +50% | Mouun's Moon |
| Relentless Pursuer | bow | Barrage | 29/10 | Every hit on the same enemy gives +5% damage against it, up to 5 times. Hitting another starts over | Predator |
| Draft: Crescent | bow | Sniper | 60/28 | Charged hits on a weak spot (the top third of an enemy) give +28% damage and +15% movement speed for 10s | Prototype Crescent |
| Surveyor's Gauge | bow | Charger | 50/22 | Getting hurt or healed by 2 or more life gives a mark, up to 3 (CD: 1s); A charged attack uses them for 10s. For each: 8 mana, +9% damage and +4% critical strike chance | Range Gauge |
| Rustbucket | bow | Barrage | 29/10 | +25% normal damage; [-] -25% charged damage | Rust |
| Heir of the Noon Sun | bow | Sniper | 60/28 | A charged hit calls down a sun arrow for 120% weapon damage (CD: 8s); That enemy takes 24% more charged damage for 8s | Scion of the Blazing Sun |
| Hushed Song | bow | Duelist | 43/18 | Critical hits heal 1% max life (CD: 2s); Being healed by 2 or more life at once gives +14% damage for 8s | Song of Stillness |
| Unstrung | bow | Sniper | 60/28 | +24% charged damage. Charged arrows go through 3 more enemies | The Stringless |
| Greenwood Hunt | bow | Barrage | 29/10 | Hits have a 50% chance to leave a whirl for 4s that draws enemies in and deals 40% weapon damage twice a second (CD: 12s) | The Viridescent Hunt |
| Ode to Windflowers | bow | Charger | 50/22 | A charged attack gives +18% damage for 6s and scatters 3 homing petals for 25% weapon damage | Windblume Ode |
| Song of the Open Blue | tome | Volley | 36/14 | Normal and charged hits give +7% normal and charged damage for 6s, up to 3 times (CD: 0.3s) | Ballad of the Boundless Blue |
| Bangs and Buttons | tome | Charger | 57/26 | Normal hits give +24% charged damage for 6s, and charged hits +10% damage for 6s; Charged hits also throw 2 crackers for 40% weapon damage | Dodoco Tales |
| Marble Eye | tome | Duelist | 46/20 | Hits have a 50% chance to throw a marble that jumps to 4 other enemies for 90% weapon damage each (CD: 7s) | Eye of Perception |
| Pure Current | tome | Volley | 36/14 | A charged attack puts a Bond of 20% max life on you: +22% damage while it lasts; Each hit pays off 0.5% max life | Flowing Purity |
| Rimefruit Branch | tome | Duelist | 46/20 | Hits have a 60% chance to drop an icicle for 110% weapon damage, 220% on frozen or frostburnt enemies (CD: 7s); It gives Frostburn for 4s | Frostbearer |
| Ripening Fruit | tome | Charger | 57/26 | Normal hits ripen it, up to 5 times: +16 Mastery and -2% damage each (CD: 0.5s); A charged attack eats it: +25% damage for each on that attack | Fruit of Fulfillment |
| White Thunder Ring | tome | Duelist | 46/20 | Hits have a 20% chance to electrify for 4s; Hitting an electrified enemy gives +12% damage of every element for 8s, plain too | Hakushin Ring |
| Mapmaker's Sea | tome | Volley | 36/14 | Hitting a different enemy than the last one gives +7% damage for 10s, up to 3 times | Mappa Mare |
| Sworn Gaze | tome | Charger | 57/26 | A charged attack makes mana come back much faster for 10s, and gives +10% damage | Oathsworn Eye |
| Draft: Amber | tome | Charger | 57/26 | A charged attack heals 4% max life and restores 10 mana every 2s for 6s (CD: 18s) | Prototype Amber |
| Jade Court Ring | tome | Volley | 36/14 | A charged attack gives +1% normal damage for every 20 max life for 10s, up to +30% | Ring of Yaxche |
| Offered Jade | tome | Duelist | 46/20 | Put away for 5s or more, it comes back with +50 max life, +60 Mastery and +16% damage for 12s | Sacrificial Jade |
| Sunpearl | tome | Duelist | 46/20 | Normal hits give +20% charged damage for 5s, and charged hits +20% normal damage for 5s | Solar Pearl |
| The Troubadour's Debut | tome | Duelist | 46/20 | Taking it out plays one of three songs for 10s (CD: 25s); [+] Recitative: +35% damage; [+] Aria: +30% critical strike chance; [+] Interlude: +30% attack speed and +120 Mastery | The Widsith |
| Evening Star Lantern | tome | Volley | 36/14 | Every 10s in your hand: +8% damage for 7s, and 0.15% more for each Mastery, up to +35% | Wandering Evenstar |
| Drinking Song | tome | Volley | 36/14 | +20% damage and +15% movement speed while you are Tipsy or have Potion Sickness | Wine and Song |

| 3-star | Type | Style | Damage/use time | Passive | Based on |
|---|---|---|---|---|---|
| Tidewater Edge | sword | Duelist | 43/18 | +20% damage to wet or frozen enemies, by element or by debuff | Cool Steel |
| Blackiron Cutlass | sword | Duelist | 43/18 | Hitting an enemy with an element or a debuff on it gives +18% damage for 12s | Dark Iron Sword |
| Filleting Knife | sword | Flurry | 34/13 | Hits have a 50% chance to cut again for 240% weapon damage (CD: 8s) | Fillet Blade |
| Early Riser | sword | Flurry | 34/13 | +16% critical strike chance above 90% life | Harbinger of Dawn |
| Cloudrunner Saber | sword | Charger | 50/22 | Charged attacks give +12% damage and +20% movement speed for 12s | Skyrider Sword |
| Wayfarer's Sidearm | sword | Duelist | 43/18 | Every 5th hit heals 1.5% max life (CD: 1.5s) | Traveler's Handy Sword |
| Sootred Cleaver | greatsword | Crusher | 71/34 | +20% damage to burning or electrified enemies, by element or by debuff | Bloodtainted Greatsword |
| Final Argument | greatsword | Crusher | 71/34 | For 12s after a charged attack, hits strike the ground too: 80% weapon damage within 4 tiles, once every 2.5s | Debate Club |
| Iron Umbrage | greatsword | Charger | 67/32 | Below 70% life: charged attacks deal +35% damage, cost no mana, and nothing knocks you back | Ferrous Shadow |
| Cloudrunner Greatsword | greatsword | Duelist | 60/28 | Hits give +6% damage for 6s, up to 4 times (CD: 0.5s) | Skyrider Greatsword |
| Palegrip | greatsword | Guardian | 69/33 | Killing an enemy heals 6% max life (CD: 1s) | White Iron Greatsword |
| Slimebane Pike | spear | Duelist | 46/20 | +60% damage to slimes, and nothing knocks you back while one is close | Black Tassel |
| Militia Halberd | spear | Flurry | 38/15 | A normal hit deals 160% weapon damage more (CD: 5s) | Halberd |
| Pale Tassel Spear | spear | Flurry | 38/15 | +20% normal attack damage | White Tassel |
| Courier's Bow | bow | Sniper | 60/28 | Charged hits on a weak spot (the top third of an enemy) deal 100% weapon damage more (CD: 6s) | Messenger |
| Rookfeather Bow | bow | Duelist | 43/18 | +20% damage to wet or burning enemies, by element or by debuff | Raven Bow |
| Gamekeeper's Recurve | bow | Barrage | 29/10 | Killing an enemy heals 4% max life (CD: 1s), and your next charged attack is free | Recurve Bow |
| Marksman's Promise | bow | Sniper | 60/28 | +24% damage on weak spots (the top third of an enemy) | Sharpshooter's Oath |
| Forked Slingshot | bow | Barrage | 29/10 | +30% damage to enemies within 16 tiles; [-] 10% less to those further away | Slingshot |
| Verdigris Orb | tome | Volley | 36/14 | Hitting a wet enemy, by element or by debuff, gives +20% damage for 12s | Emerald Orb |
| Primer of Small Spells | tome | Duelist | 46/20 | +20% damage to wet or electrified enemies, by element or by debuff | Magic Guide |
| Tale From Elsewhere | tome | Volley | 36/14 | Hits have a 15% chance to give back 12 mana and heal 1% max life (CD: 1s) | Otherworldly Story |
| Dragonslayer's Serial | tome | Duelist | 46/20 | Switching to another weapon gives it +24% damage for 10s (CD: 20s) | Thrilling Tales of Dragon Slayers |
| Paired Jades | tome | Volley | 36/14 | Killing an enemy gives +12% damage and +20% movement speed for 15s | Twin Nephrite |

- **Code:** `Common/EchoWell/` (pulls, panel, drops), `Common/Elements/ArmStyle.cs`, `StarArm.cs` (base of the 3 and 4 stars), `Content/Items/Weapons/Elemental/StarFamilies.cs`, sprites `tools/sprites/gen25_stars.py`.

## v0.29.0: 59 more elemental weapons, moonlight and starlight

26 more five-stars and 33 more four-stars, so 240 in all: 72, 144 and 24. Their kits are adapted from Genshin Impact's 5-star characters after 5.0 up to 7.3, and from the 4-star weapons of that time, which brought no new 3-stars. Names, art and numbers are this mod's own. Everything v0.28 says about power, styles and the Echo Well holds for them.

- **Odds** stay the same, but the pools are bigger: one particular 5-star is now 1 in 72 instead of 1 in 46.
- **Moonlight and starlight:** 14 of the new weapons carry one. Reactions caused while one is in your hand, or within 15s after, change:

| Light | Reactions | Change |
|---|---|---|
| Moonlit | Electrocharge | +40% damage, and another blast for 60% within 4 tiles |
| Moonlit | Bloom | +40% damage, and 1 Dew (up to 3), which some weapons drink |
| Moonlit | Crystallize on Water | +40% damage, and a Stone blast for 90% within 5 tiles |
| Starlit | Superconduct | +60% damage, and a field of stars for 6s: +20% Ice and Lightning damage while you stand within 9 tiles |
| Starlit | Swirl on Ice | +60% damage, and an Ice blast for 70% within 7 tiles after 0.5s |

The light belongs to you, not to the weapon that hits, so a moon weapon also helps the 46 older ones. Dew is gone when the moonlight ends.

| 5-star | Type | Light | Style | Damage/use time | Kit | Kit based on |
|---|---|---|---|---|---|---|
| Forgebeat Blade | Stone sword | - | Caller | 41/17 | skates, a steady beat, and a record that opens enemies up. | Xilonen |
| Highrider's Bow | Wind bow | - | Barrage | 33/12 | rides the air and empties six chambers at once. | Chasca |
| Noonfall Greatsword | Fire greatsword | - | Crusher | 67/32 | Fire greatsword that gathers the spirit of a whole fight, and lets it fall like the sun at noon. | Mavuika |
| Obsidian Psalter | Ice tome | - | Reactor | 53/24 | a shield, a glass owl, and trouble for whoever is already frozen. | Citlali |
| Drowsy Pillow Book | Wind tome | - | Mender | 46/20 | drift through them, and leave something sweet. | Mizuki |
| Bullrush Gauntlets | Lightning gauntlets | - | Diver | 38/15 | charge, leap, and come down on them with everything. | Varesa |
| Frosted Chef's Skewer | Ice spear | - | Mender | 45/19 | cold sweets for the enemy, a warm meal for you. | Escoffier |
| Voidfin Longsword | Ice sword | - | Flurry | 34/13 | cold reactions tear holes, and she drinks them. | Skirk |
| Housekeeper's Storm Pole | Lightning spear | moon | Guardian | 46/20 | a shield, a brass helper, and a clean sweep. | Ineffa |
| Moonhorn Hymnal | Grass tome | moon | Reactor | 50/22 | every seed that opens, opens louder. | Lauma |
| Lampkeeper's Halberd | Lightning spear | moon | Finisher | 45/19 | the lamp goes out, and something older lights up. | Flins |
| Serpent's Wager | Grass tome | moon | Charger | 53/24 | deals in shadows, and always plays two moves ahead. | Nefer |
| Twin Wyrm Vow | Fire sword | - | Finisher | 43/18 | a white dragon for the crowd, a dark one for whoever is left. | Durin |
| Newmoon Lullaby | Water tome | moon | Caller | 50/22 | the tide follows, and the moon pulls at everything. | Columbina |
| White Steed Saber | Stone sword | moon | Duelist | 40/16 | hoofbeats, then a charge nobody hears coming. | Zibai |
| Northwind Twinblade | Wind greatsword | - | Crusher | 64/30 | fights with all four winds, and whatever they carry. | Varka |
| Naturalist's Field Bow | Stone bow | moon | Caller | 43/18 | Stone bow of a girl who writes everything down, and of the stone puppy that eats everything up. | Linnea |
| Stairway of Embers | Fire tome | - | Caller | 50/22 | a shield, courage, and a lamp that answers you. | Nicole |
| Engraver's Lance | Ice spear | - | Duelist | 43/18 | Ice lance of a man who smiles while he works, and signs every piece. | Lohen |
| Great Winding Key | Ice greatsword | star | Charger | 67/32 | let the clockwork do the shooting, and mind the heat. | Sandrone |
| Swan-Ice Foil | Ice sword | star | Caller | 41/17 | a double on the ice beside her, and a last turn that holds the whole house still. | Odette |
| Banquet Blade | Wind sword | star | Flurry | 36/14 | every toast is sharper than the last. | Vesna |
| Songbook Under Ice | Water tome | star | Mender | 50/22 | a song for you, a horn for the others. | Vodyanitsa |
| Gradient Theorem | Lightning tome | star | Charger | 53/24 | build it up, write it down, blow it up. | Mitya |
| Everwinter Crown | Ice bow | star | Finisher | 43/18 | loves from a distance, or fights with honor up close. | Anastasya |
| Palace Anchor | Lightning greatsword | star | Guardian | 65/31 | an anchor, a storm, and not one speck left behind. | Danica |

| 4-star | Type | Style | Damage/use time | Passive | Based on |
|---|---|---|---|---|---|
| Paper Aegis Blade | sword | Guardian | 50/22 | Charged hits give a shield of 8% max life for 8s (CD: 12s); While you have a shield from an elemental weapon: +18% normal and charged damage, and +8% critical strike chance | Calamity of Eshu |
| Stout Femur | sword | Flurry | 34/13 | +24% normal damage while you run fast or dash, and for 2s after | Sturdy Bone |
| Call of Calm | sword | Guardian | 50/22 | Hitting an enemy with an element or a debuff on it gives +50 max life and +12% damage for 12s | Serenity's Call |
| Dawnweaver | sword | Charger | 50/22 | +16% charged damage, and +20% more while you have less than half your mana | Moonweaver's Dawn |
| Emberspring | sword | Duelist | 43/18 | Hits have a 15% chance to set enemies on fire for 4s; Hitting an enemy with an element or a debuff on it gives +16% damage for 12s | Emberwell |
| Apostate's Molten Edge | sword | Charger | 50/22 | For 12s after a charged attack, every 8 tiles you move give +2% damage, up to +26% | Heretic's Molten Blade |
| Fresh Bough | sword | Flurry | 34/13 | For 12s after a charged attack, hits give +5% damage and +16 Mastery, up to 3 times (CD: 0.5s) | New Bough |
| Silverglint | sword | Charger | 50/22 | A charged attack gives +40 Mastery and +7% damage for 12s, up to 2 times | Silver Light |
| Forgefire Insight | greatsword | Duelist | 60/28 | Hitting a wet or electrified enemy, by element or by debuff, restores 24 mana and gives +100 Mastery and +14% damage for 12s (CD: 12s) | Flame-Forged Insight |
| Skeleton Key | greatsword | Duelist | 60/28 | Hitting an enemy with an element or a debuff on it gives +10% damage and +60 Mastery for 12s, doubled if it has 2 or more | Master Key |
| Penance | greatsword | Crusher | 71/34 | Hitting an enemy with an element or a debuff on it gives +70 Mastery for 12s; A critical hit on one gives +18% damage for 12s | Blade of Atonement |
| Golden Cadenza | greatsword | Duelist | 60/28 | Every 10s in your hand its tune changes: +20% damage, then +16% critical strike chance, then +120 Mastery and +8% damage | Forged by the Golden Melody |
| Homecoming Fang | greatsword | Crusher | 71/34 | Taking it out after 5s or more strikes around you for 280% weapon damage within 8 tiles, and gives +20% damage for 10s (CD: 14s) | Blazing Lionfang |
| Fireside Tale | spear | Charger | 50/22 | A charged attack gives +18% damage and +15% movement speed for 10s | Tamayuratei no Ohanashi |
| Stormdigger's Shovel | spear | Duelist | 46/20 | Hits have a 15% chance to electrify for 4s; Hitting an electrified enemy sends a spark to 2 others for 45% weapon damage (CD: 1s) | Prospector's Shovel |
| Offering Staff | spear | Charger | 50/22 | Charged hits give +8% damage and faster mana regeneration for 6s, up to 3 times | Sacrificer's Staff |
| Vigil Hymn | spear | Duelist | 46/20 | Hitting an enemy with an element or a debuff on it restores 10 mana (CD: 3s) and gives +14% critical strike chance for 12s | Song of the Vigil |
| Rimebreath | spear | Charger | 50/22 | Charged hits give Frostburn for 4s; Hitting a wet or frostburnt enemy gives +18% damage for 12s, and takes 1.5s off the skills and bursts of all your elemental weapons (CD: 12s) | Frostbreath |
| Garlanded Feathers | bow | Sniper | 60/28 | Every 0.5s without shooting gives +6% charged damage, up to 6 times. The next charged attack uses them up | Flower-Wreathed Feathers |
| Solitary Refrain | bow | Duelist | 43/18 | A hit lets loose a blast for 50% of your max life within 5 tiles (CD: 10s) | Sequence of Solitude |
| Snare Line | bow | Duelist | 43/18 | Charged hits root ordinary enemies for 1s (CD: 4s); Hitting an enemy with an element or a debuff on it gives +80 Mastery and +10% damage for 12s | Snare Hook |
| Rainbow Snakebow | bow | Barrage | 29/10 | Switching to it from another elemental weapon gives +28% damage for 8s (CD: 10s) | Rainbow Serpent's Rain Bow |
| Frostpact Bow | bow | Sniper | 60/28 | A charged attack gives +100 Mastery and +30% critical damage for 12s | Covenant of Frost and Snow |
| Jadeview | bow | Charger | 50/22 | For each other elemental weapon in your hotbar, up to 3: +35 Mastery if it has an element, +8% damage if it has none | Jade Vista |
| Breeze Refrain | bow | Barrage | 29/10 | Every critical hit adds a verse for 10s (CD: 0.5s). The 5th gives +18% damage for 12s, with any weapon | Breezeborne Refrain |
| Wavecrest Whirl | tome | Charger | 57/26 | You walk on water; A charged attack gives +60 max life and +14% damage for 10s | Waveriding Whirl |
| Emberetched Horn | tome | Duelist | 46/20 | A hit lets loose a blast for 60% of your max life within 5 tiles, setting enemies on fire for 4s (CD: 12s) | Ash-Graven Drinking Horn |
| Marrowlight | tome | Volley | 36/14 | Hits have a 15% chance to poison for 5s, and deal 14% more to poisoned enemies; In your hand: +60% Bloom, Hyperbloom and Burgeon damage | Blackmarrow Lantern |
| Spindle Lute | tome | Volley | 36/14 | A charged attack gives +100 Mastery for 20s; Every 4th normal hit plays a note for 70% weapon damage within 3 tiles | Etherlight Spindlelute |
| Frostdawn | tome | Charger | 57/26 | Charged hits give +60 Mastery and +8% damage for 10s, and normal hits +40 Mastery and +8% damage. Both can be on at once | Dawning Frost |
| Heartsong Echo | tome | Duelist | 46/20 | Hits have a 20% chance to echo after 0.5s for 80% weapon damage within 2 tiles; Hitting an enemy with an element or a debuff on it gives +70 Mastery for 12s | Echoes of the Heart |
| Kings at Odds | tome | Charger | 57/26 | A charged attack gives +26% damage and +100 Mastery for 6s (CD: 12s) | Clash of Kings |
| Heavyhearted Winter | tome | Volley | 36/14 | Hits have a 15% chance to give Frostburn for 4s; +7% damage and +20 Mastery for each frozen, frostburnt or electrified enemy within 30 tiles, up to 3 | Winter's Heavy Heart |

- **Not included:** the main character's own kits. The artifact sets of that time came with v0.30.
- **Collection tab:** taller, 18 to a row.
- **Code:** `Light` in `Common/Elements/Element.cs`, `Moonlit` and `Starlit` in `ElementNPC.cs`, `Content/Projectiles/Elements/StarField.cs`, sprites `tools/sprites/gen26_elements3.py` (run after gen25).

## v0.29.1: longer swords

Elemental swords and greatswords fought at 4 to 5 tiles, which is too close in Terraria. All 99 of them, and the blade of Two-Faced Tide, changed:

- **Blade:** 60% larger for swords, 45% for greatswords, with its slash and hitbox. They reach about 6 and 7.5 tiles.
- **Flying slash:** normal and charged cuts, but not spins, plunges and skills, send a slash 18 tiles far (16 and larger for greatswords). It deals 80% of the cut's damage, goes through enemies and stops at walls.
- **One hit per cut:** blade and slash share a list of enemies hit, and enemies in reach of the blade are left to it. So damage per second doesn't rise up close, only the distance does. On-hit passives work from both.
- **Color:** the element of the cut, or the blade's own color when it has none.
- **Where to change it:** `BladeSize` and `SlashTiles` in `ElementalArm.cs` (a weapon can override both), `Share` in `ArmWave.cs`.

## v0.30.0: 12 more artifact sets

The 5-star artifact sets after 5.0, 60 pieces, so 48 sets and 240 artifacts in all. Bonuses are adapted from Genshin Impact, names and art are this mod's own. They drop, level, craft and shimmer like the others.

| Set | Drops from | 2 pieces | 4 pieces | Based on |
|---|---|---|---|---|
| Cloudroad Journey | evil boss | +50 max mana and faster mana regeneration | +25% skill and burst damage | Empyrean Sojourn |
| Kestrel's Descent | evil boss | +25% plunge damage | +15% plunge damage for 6s, up to 5 times. Plunge hits add 1, charged and skill hits 2 (CD: 1s) | Long Night's Oath |
| Pastoral Gale | Hardmode | +8% damage | Hits with elemental weapons give +12% damage for 6s. A reaction during that time adds +12% critical strike chance until it ends | A Day Carved From Rising Winds |
| Umbral Rime | Hardmode | +8% damage | +80% Superconduct damage; Elemental weapons get +16% critical strike chance against enemies with halved defense, as Superconduct leaves them | Disenchantment in Deep Shadow |
| Gossamer Nocturne | Hardmode | +50 max mana and faster mana regeneration | Hits with an element give +100 Mastery for 8s; Moonlit reactions deal 10% more | Silken Moon's Serenade |
| Witch's Keepsake | Plantera | +50 max mana and faster mana regeneration | Using a skill gives +20% damage of its element for 20s, and +20% of the element of the weapon in your hand if that is another one | Celestial Gift |
| Curtain of Hoar | Plantera | +12% Ice damage | While your weapon's burst is on cooldown: normal hits give +40% normal damage for 6s, and burst hits +40% burst damage. Only the last of the two counts | Finale of the Deep Galleries |
| Hearth of Falling Stars | Plantera | +8% damage | Starlit reactions deal 50% more, and give +10% damage for 12s | Heart of the Furnace |
| Ruby Testament | Plantera | +8% damage | A starlit Swirl gives +16% critical strike chance and +40% Swirl damage for 10s | Scarlet Proof |
| Moonset Matins | Lunatic Cultist | +80 Mastery | Moonlit reactions deal 20% more, and another 40% while the weapon in your hand carries no moonlight itself | Aubade of Morningstar and Moon |
| Herald of Winter | Lunatic Cultist | +8% damage | Skills, bursts and normal hits (CD: 1s) light a spark for 3s, and more add to its time, up to 6s; While it burns: Ice hits get +20% critical strike chance, and starlit reactions deal 30% more | Epochal Advent |
| Silver Zenith | Lunatic Cultist | +80 Mastery | A moonlit reaction gives +20% critical strike chance for 4s; Moonlit reactions deal 10% more | Night of the Sky's Unveiling |

- **Moonlit:** Gossamer Nocturne, Moonset Matins, Silver Zenith. **Starlit:** Hearth of Falling Stars, Ruby Testament, Herald of Winter; Umbral Rime helps through Superconduct. They need a weapon with that light, but not in your hand all the time: it lasts 15s after switching.
- **What was translated:** "off the field" became "with another weapon in your hand" (Moonset Matins), "no energy" became "burst on cooldown" (Curtain of Hoar), and quests or party members became a reaction or your held weapon (Pastoral Gale, Witch's Keepsake).
- **Not included:** the 3 and 4 star artifact sets.
- **Sprites:** `artifacts()` in `tools/sprites/gen26_elements3.py`.

## v0.31.0: 52 four-star characters, the seven Outlander swords, and how long stars last

59 more elemental weapons, 299 in all: 79 five-star, 196 four-star and 24 three-star. Kits are adapted from Genshin Impact's 4-star characters and from the main character's seven elements; names, art and numbers are this mod's own.

**Growth.** All elemental weapons still start equally strong, but stars now decide how long one keeps up. Everything a weapon does, reactions included, is multiplied by a step that depends on the bosses beaten in the world. This replaces what v0.28 says about nothing raising their power later.

| Beaten in this world | 3 stars | 4 stars | 5 stars |
|---|---|---|---|
| no mechanical boss yet | x1 | x1 | x1 |
| a mechanical boss | x1 | x1.2 | x1.2 |
| Plantera | x1 | x1.5 | x1.5 |
| Golem | x1 | x1.5 | x1.75 |
| Lunatic Cultist | x1 | x1.5 | x2.4 |
| Moon Lord | x1 | x1.5 | x3.2 |
| The Unwritten | x1 | x1.5 | x4.5 |

- The steps follow the damage of the mod's other weapons by stage (120 a second in early Hardmode, 171 after a mechanical boss, 228 after Plantera, 262, 420, 581, and 1036 after The Unwritten), a little below it, because kits, constellations, artifacts and reactions come on top.
- So a 3-star is for the start of Hardmode, a 4-star lasts until about Golem, and a 5-star can be carried to the end. The tooltip says where a weapon stands.
- The base damage on the item doesn't change. The numbers are in `Common/Elements/ArmGrowth.cs`.

**Four-star kits.** A combo, a charged attack, an element, a skill, a burst and one more effect. No constellations and no Resonance links. They share the 4-star tier with the 144 four-star weapons, so one particular 4-star is 1 in 196.

**The seven Outlander swords** are five-stars with constellations and Resonance links. One particular 5-star is now 1 in 79.

| 5-star | Type | Style | Damage/use time | Kit | Kit based on |
|---|---|---|---|---|---|
| Outlander's Gale | Wind sword | Caller | 41/17 | Right-click: a vortex in your palm: 5 blasts for 35% weapon damage within 4 tiles, then 200% within 6 (CD: 8s); <burst>: a tornado wanders off for 6s and takes ordinary enemies along (CD: 16s); [+] 55% within 5 tiles every 0.5s, and 25% more of an element it finds; The last cut of a combo sends out a blade of wind for 60% | Traveler (Anemo) |
| Outlander's Bedrock | Stone sword | Duelist | 43/18 | Right-click: a boulder drops at the cursor for 220% weapon damage within 5 tiles, and stays for 20s (CD: 7s); <burst>: 4 quakes for 90% weapon damage within 9 tiles, and a ring of stone for 15s (CD: 17s); [+] Within 10 tiles: +10% critical strike chance, and enemies take 40% every 2s; The last cut of a combo adds a blast for 60% within 3 tiles | Traveler (Geo) |
| Outlander's Thunder | Lightning sword | Flurry | 38/15 | Right-click: 3 blades of lightning for 80% weapon damage, which leave 2 amulets with you (CD: 12s); [+] Each restores 25 mana when it goes off, after 1s and 3s, and gives faster mana regeneration for 6s; <burst>: a blast for 200% weapon damage within 7 tiles, and 12s of thunder (CD: 17s); [+] Normal and charged hits of any elemental weapon call it down for 65% within 3 tiles, twice a second, and restore 4 mana | Traveler (Electro) |
| Outlander's Verdure | Grass sword | Reactor | 43/18 | Right-click: a fan of blades for 230% weapon damage within 6 tiles ahead (CD: 9s); <burst>: a lamp of leaves at the cursor for 12s: 70% within 7 tiles every 1.1s, and +60 Mastery within 14 tiles (CD: 18s); [+] The first of these to hit near it changes it. Water: 11 tiles. Lightning: every 0.65s; [+] Fire: it goes up at once, for 360% within 9 tiles | Traveler (Dendro) |
| Outlander's Current | Water sword | Charger | 43/18 | Right-click: 8 drops for 32% weapon damage at the cursor over 1.5s, then a torrent for 200% through 4 enemies (CD: 11s); [+] Above half life, each drop costs 1% max life and deals twice as much. All of it comes back over 6s; <burst>: one large bubble drifts toward the cursor for 4.5s (CD: 17s); [+] 85% weapon damage within 5 tiles every 0.5s | Traveler (Hydro) |
| Outlander's Ember | Fire sword | Finisher | 43/18 | Right-click: a halo of fire for 13s. 60% weapon damage within 7 tiles every 1.5s (CD: 14s); [+] Down + right-click: it answers hits of any elemental weapon instead, for 110% within 4 tiles, every 2s; <burst>: a rising blow for 380% weapon damage within 8 tiles (CD: 18s); Fire reactions restore 6 mana, once a second | Traveler (Pyro) |
| Outlander's Frost | Ice sword | Finisher | 41/17 | Right-click: a thrust of freezing mist for 150% weapon damage within 5 tiles ahead, and a star of rime for 15s (CD: 14s); [+] Your hits with any elemental weapon knock a splinter off it once a second: 50% within 2.5 tiles, and 1 Frostglow; Charged attacks that hit an iced enemy give 1 Frostglow too. It holds 8; <burst>: a javelin of ice for 240% weapon damage within 8 tiles, + 30% for each Frostglow, which are used up (CD: 17s) | Traveler (Cryo) |

| 4-star | Type | Style | Damage/use time | Kit | Kit based on |
|---|---|---|---|---|---|
| Redribbon Recurve | Fire bow | Sniper | 50/22 | Right-click: throws a straw figure to the cursor for 8s, which slows ordinary enemies around it (CD: 14s); [+] Then it bursts for 220% weapon damage within 6 tiles; <burst>: arrows rain at the cursor for 2s, 10 blasts for 38% within 5 tiles (CD: 14s); Charged hits on the top third of an enemy always crit | Amber |
| Thirteenth Venture | Fire sword | Finisher | 43/18 | Right-click: a burning cut dealing 180% weapon damage within 4 tiles (CD: 6s, 3s on warm ground); <burst>: a blast for 220% weapon damage within 7 tiles, and warm ground for 12s (CD: 16s); [+] Within 9 tiles of its center: heals 4% max life every second below 70% life; [+] Above 70% life: +20% damage instead, with any weapon | Bennett |
| Constable's Musket | Fire spear | Mender | 46/20 | Right-click: a shot for 170% weapon damage that goes through 4 enemies, and 14% max life healed over 10s (CD: 14s); [+] Overload makes the next shot within 10s burst for 200% within 5 tiles; <burst>: a grenade for 240% weapon damage within 6 tiles, then 6 smaller ones for 40% (CD: 16s); Overload makes enemies take 25% more Fire damage for 6s | Chevreuse |
| Lantern Dance Cleaver | Fire greatsword | Diver | 64/30 | Right-click: a leap. The next plunge within 3s is Fire and deals 300% weapon damage within 7 tiles (CD: 6s); <burst>: a blast for 260% weapon damage within 7 tiles, heals 12% max life, and 12s of dance (CD: 15s); [+] Above 50% life during the dance, such a plunge readies the leap again | Gaming |
| Warden's Kindling | Fire spear | Guardian | 45/19 | Right-click: a kick of fire for 140% weapon damage, and a shield of 14% max life for 12s (CD: 14s); <burst>: a blast for 220% weapon damage within 7 tiles, and 15s of embers (CD: 17s); [+] Normal hits set them off for 60% within 3 tiles, once a second, and add a shield of 3% max life; +10% damage while you have a shield from an elemental weapon | Thoma |
| Chili-Oil Halberd | Fire spear | Caller | 45/19 | Right-click: a clay stove for 8s. Every 1.5s it spits fire for 80% weapon damage within 5 tiles (CD: 12s); [+] When it burns out within 60 tiles of you: +12% damage for 10s, with any weapon; <burst>: 3 sweeps of fire for 70% weapon damage within 6 tiles, and a wheel of fire circles you for 12s (CD: 18s); [+] It deals 65% to what it touches, up to 3 times a second | Xiangling |
| Riot of Strings | Fire greatsword | Guardian | 65/31 | Right-click: a sweep of fire for 170% weapon damage within 6 tiles (CD: 16s); [+] A shield of 12% max life for 12s, + 4% for each enemy hit, up to 24%; [+] While it holds, it beats: 50% weapon damage within 6 tiles every 2s; <burst>: a plain chord for 320% weapon damage within 7 tiles, then 4 blasts of Fire for 35% (CD: 15s); +15% plain damage while you have a shield | Xinyan |
| Letter of the Law | Fire tome | Charger | 53/24 | Normal hits stamp a Seal, up to 3, for 10s. Charged attacks use them up: +35% damage each, and free at 3; Right-click: a blast at the cursor for 170% weapon damage within 5 tiles, and 3 Seals (CD: 9s); <burst>: a blast for 220% weapon damage within 7 tiles, and 12s of closing arguments (CD: 16s); [+] A Seal every second, and +35% charged damage | Yanfei |
| Tinkerer's Spanner | Water greatsword | Reactor | 64/30 | Right-click: a throw for 100% weapon damage that pulls you along, then a blast for 160% within 5 tiles (CD: 10s); <burst>: a pump at the cursor for 14s. Every 1.5s it throws water for 55% weapon damage within 4 tiles (CD: 16s); [+] Every second instead while you have moonlight; Burst damage: +0.1% for each Mastery | Aino |
| Chorister's Score | Water tome | Mender | 50/22 | Right-click: a ring of notes around you for 15s (CD: 18s); [+] It heals 1.5% max life every 2s, and 0.6% with normal hits of any elemental weapon, once every 0.5s; [+] It deals 35% weapon damage within 5 tiles every 1.5s; <burst>: heals 30% max life at once (CD: 20s) | Barbara |
| Dune Warden's Bulwark | Water spear | Guardian | 46/20 | Right-click: takes guard with a shield of 12% max life for 3s, and strikes after 0.75s (CD: 10s); [+] It deals 200% weapon damage within 5 tiles, 280% if you were hit meanwhile; <burst>: a blast for 220% weapon damage within 8 tiles, and a banner for 12s (CD: 16s); [+] Under it: +20% normal damage with elemental weapons; [+] Switching to another elemental weapon sends out a wave for 120% within 6 tiles | Candace |
| Deacon's Psalm | Water sword | Guardian | 41/17 | Right-click: a shower at the cursor for 180% weapon damage within 5 tiles. It throws you up if you stand in it (CD: 10s); <burst>: a blast for 220% weapon damage within 7 tiles, and 12s of favor (CD: 18s); [+] A shield of 12% max life, and +12% attack speed with this weapon; [+] Every 4th normal hit gives a Blessing, up to 3. When the shield breaks, one brings back 8% | Dahlia |
| Bookshop Rapier | Water sword | Caller | 41/17 | Right-click: 2 cuts within 5 tiles for 120% and 150% weapon damage, and heals 5% max life (CD: 14s); [+] 12% less damage taken for 12s, while you hold it; <burst>: 15s in which normal hits with any elemental weapon bring down 2 swords of rain (CD: 17s); [+] Each deals 50% weapon damage within 2 tiles, once every 0.8s | Xingqiu |
| Front-Page Lens | Ice tome | Mender | 50/22 | Right-click: a flash at the cursor for 140% weapon damage within 5 tiles (CD: 12s); [+] Enemies caught in it take 40% every 1.5s, 4 times; <burst>: 5s of flashes at the cursor, for 32% weapon damage within 7 tiles every 0.4s (CD: 18s); [+] Heals 2% max life every second inside, and 10% at once | Charlotte |
| Exorcist's Icebrand | Ice greatsword | Crusher | 65/31 | Right-click: strikes the ground for 190% weapon damage within 6 tiles (CD: 13s); [+] For 10s attacks are Ice, and 10% faster. At the end, an ice blade falls for 150% within 4 tiles; <burst>: 3 blades of ice fall at the cursor for 130% weapon damage within 5 tiles (CD: 14s) | Chongyun |
| Sourwort Bow | Ice bow | Mender | 43/18 | Right-click: 3 homing claws of ice for 60% weapon damage, and a shield of 9% max life for 8s (CD: 9s); <burst>: a blast for 160% weapon damage within 6 tiles at the cursor, and a frozen keg for 12s (CD: 18s); [+] Within 8 tiles: 60% to enemies and 3% max life for you, every 2s; +10% movement speed while you have a shield | Diona |
| Diver's Pressure Hook | Ice greatsword | Crusher | 64/30 | Right-click: a thrust for 130% weapon damage, and 10s in which normal hits raise the pressure, up to 4 (CD: 10s); [+] Right-click again: lets it out within 6 tiles for 120% weapon damage, + 65% for each step; <burst>: a blast for 260% weapon damage within 8 tiles (CD: 15s); [+] Readies the skill, and for 10s the pressure rises twice as fast; Shatter gives +30% damage with this weapon for 5s | Freminet |
| Frostbitten Saber | Ice sword | Duelist | 43/18 | Right-click: a gust of frost ahead for 190% weapon damage within 5 tiles (CD: 6s); [+] Heals 2% max life for each enemy hit, up to 6%; <burst>: 3 icicles circle you for 8s and deal 50% weapon damage to what they touch, up to 3 times a second (CD: 14s); Freezing an enemy restores 8 mana | Kaeya |
| Stargazer's Drowse | Ice sword | Guardian | 43/18 | Right-click: a blast for 110% weapon damage within 5 tiles, and a shield of 16% max life for 12s (CD: 12s); [+] While it holds, a star lights up every 1.5s, and with every skill. At 4 they fly: 4 homing for 40%; <burst>: a slow star for 12s. Every 1.5s it drops on an enemy for 50% weapon damage within 3 tiles (CD: 14s); [+] It also lights a star every 1.5s, shield or not | Layla |
| Surveyor's Crossbolt | Ice spear | Mender | 43/18 | Right-click: a flare for 150% weapon damage that goes through everything, and 12s of tailwind (CD: 12s); [+] +15% attack speed with this weapon, and +4% critical strike chance for each enemy the flare hit, up to 5; <burst>: heals 12% max life, and for 15s hits heal 1.5%, once every 2s (CD: 18s) | Mika |
| Nightshift Lance | Ice spear | Finisher | 45/19 | Right-click: steps behind the enemy closest to the cursor within 20 tiles, if nothing is in the way, for 70% and 140% weapon damage (CD: 6s); [+] +12% critical strike chance for 5s; <burst>: a sweep and a stab for 120% and 170% weapon damage within 7 tiles, and leaves a lance of ice for 8s (CD: 15s); [+] 100% within 6 tiles every 2s, and +10% critical strike chance with any weapon while it stands | Rosaria |
| Trapper's Pike | Lightning spear | Caller | 45/19 | Right-click: a shot of lightning for 170% weapon damage that goes through 3 enemies (CD: 10s); [+] They take 25% more Lightning damage for 10s; <burst>: a blast for 180% weapon damage within 7 tiles, and a hound for 14s (CD: 16s); [+] It bites every 1.7s for 80% within 3.5 tiles, and heals 1.5% max life; [+] Starlit reactions deal 20% more while it is out | Alyosha |
| Stormkeel Cleaver | Lightning greatsword | Guardian | 67/32 | Right-click: takes guard for 0.75s with a shield of 12% max life, then strikes back (CD: 8s); [+] 200% weapon damage within 6 tiles, + 120% for each hit taken meanwhile, up to 2; <burst>: a blast for 200% weapon damage within 7 tiles, and a coat of storm for 15s (CD: 18s); [+] 15% less damage taken, and normal and charged hits of any elemental weapon jump to 3 others for 70%, once a second | Beidou |
| Haggler's Hammer | Lightning greatsword | Mender | 64/30 | Right-click: a shot for 150% weapon damage, and 2 homing sparks for 45% (CD: 9s); <burst>: a lamp on a cord for 12s (CD: 18s); [+] It heals 2.5% max life and restores 6 mana every 2s, and deals 35% weapon damage every second; Lightning reactions take 1s off the skill, once every 3s | Dori |
| Nightfeather Bow | Lightning bow | Caller | 43/18 | Right-click: a blast for 130% weapon damage within 4 tiles at the cursor, and a moth of sparks for 12s (CD: 16s); [+] It strikes an enemy for 60% weapon damage every second; <burst>: you become a streak of night for 1.5s: very fast, untouchable, 3 blasts for 90% within 5 tiles (CD: 15s); [+] The moth stays 12s more, or comes back; Lightning reactions make it strike for 80%, once every 0.5s | Fischl |
| Trainer's Barbell | Lightning spear | Charger | 45/19 | Right-click: a rush for 150% weapon damage. The next charged attack within 5s is free and a stomp for 280% within 6 tiles (CD: 13s); <burst>: a stomp for 240% weapon damage within 7 tiles, and +15% damage for 12s, with any weapon (CD: 18s); [+] +25% instead when the bar under you is full: move 60 tiles within 10s; You are faster for 8s after the skill | Iansan |
| Hundred Trades | Lightning sword | Mender | 41/17 | Right-click: costs 10% of your life, never the last 20%, and puts a ring around you for 12s (CD: 15s); [+] Every 1.5s it heals 2.5% max life and deals 40% weapon damage within 6 tiles; <burst>: 7 blasts for 38% weapon damage within 6 tiles, 12 if you are below half life (CD: 14s); Below half life: +15% healing from elemental weapons | Kuki Shinobu |
| Overdue Notice | Lightning tome | Charger | 55/25 | Charged attacks that hit give a mark for 12s, up to 3; Right-click: lightning on everything within 9 tiles for 100% weapon damage (CD: 11s); [+] + 80% for each mark, which are used up; <burst>: a lamp at the cursor for 15s that strikes for 38% weapon damage every 0.5s within 14 tiles (CD: 18s); [+] Enemies it strikes take 25% more Lightning damage for 2s | Lisa |
| Night Harvest | Lightning bow | Caller | 43/18 | Right-click: an orb of night that jumps between up to 5 enemies within 18 tiles, for 150% weapon damage each (CD: 14s); <burst>: a blast for 180% weapon damage within 6 tiles at the cursor, and a humming mask for 9s (CD: 17s); [+] 80% within 8 tiles every 1.3s; Electrocharge and starlit or moonlit reactions call 2 bolts for 60%, once every 2s | Ororon |
| Pack Claw | Lightning greatsword | Flurry | 53/24 | Right-click: a claw of thunder for 180% weapon damage within 5 tiles (CD: 7s); [+] Gives a Sigil for 18s, up to 3: faster mana regeneration each; <burst>: a blast for 220% weapon damage within 7 tiles, + 40% for each Sigil, and 12s with the pack (CD: 16s); [+] +30% attack speed, +8 defense, and normal hits are followed by a bite of Lightning for 35% | Razor |
| Crowfeather Warbow | Lightning bow | Finisher | 46/20 | Right-click: a leap back. The next charged attack within 10s leaves a feather where it hits (CD: 10s); [+] It bursts for 160% weapon damage within 5 tiles, and gives +20% damage for 6s, with any weapon; <burst>: a pillar at the cursor for 300% weapon damage within 5 tiles, then 4 around it for 70% (CD: 15s); [+] +20% damage for 6s, with any weapon | Sara |
| Acolyte's Silence | Lightning bow | Sniper | 52/23 | Right-click: a leap back and a blast for 130% weapon damage within 5 tiles. A hit restores 15 mana (CD: 8s); Charged attacks with 60 mana or more spend 25 of it: a beam for 380% weapon damage through everything; <burst>: for 8s, normal attacks are bolts of Lightning for 130% weapon damage (CD: 15s); Burst damage: +0.1% for each Mastery | Sethos |
| Grenadier's Bulwark | Lightning sword | Guardian | 45/19 | Right-click: a charge for 160% weapon damage, a shield of 14% max life for 10s, and 40 Momentum, up to 100 (CD: 12s); [+] Your Lightning hits, with this weapon, give 4 more, 5 times a second at most; Charged attacks with 40 Momentum use all of it: free, a mortar at the cursor within 6 tiles; [+] 150% weapon damage + 2% for each Momentum; <burst>: a blast for 200% weapon damage within 7 tiles, then 5 shells at the cursor for 60% (CD: 16s) | Valeriy |
| Thousand-Year Puzzle | Wind bow | Reactor | 45/19 | Right-click: a blast at the cursor for 150% weapon damage within 5 tiles (CD: 8s); [+] The next 2 charged hits within 15s draw enemies in and deal 100% within 6 tiles; <burst>: a blast for 180% weapon damage within 7 tiles, and a turning solid for 12s (CD: 18s); [+] 40% within 8 tiles every 2s, enemies hit take 25% more Wind damage for 3s, and +20% Wind damage | Faruzan |
| Sleuth's Knuckles | Wind gauntlets | Flurry | 34/13 | Every Swirl, and every 5th normal hit, gives a Clue for 20s, up to 4; Right-click: a punch for 160% weapon damage within 4 tiles, + 45% for each Clue, which are used up (CD: 9s); <burst>: draws enemies in for 230% weapon damage within 7 tiles (CD: 15s); [+] Up to 4 enemies with an element on them burst for 60% of it | Heizou |
| Beast Doctor's Notes | Wind tome | Mender | 46/20 | Right-click: a blast for 120% weapon damage, and 6s of flying (CD: 14s); [+] Up, Down and Jump steer you, and normal hits heal 1.5% max life, once a second; <burst>: draws enemies in for 220% weapon damage within 7 tiles at the cursor (CD: 16s); [+] If one has an element on it, another blast of it for 100% follows; +25% Swirl and Electrocharge damage in your hand | Ifa |
| Pickpocket's Bow | Wind bow | Caller | 41/17 | Right-click: a dash for 130% weapon damage, and fills a flask with an element found on enemies within 20 tiles (CD: 12s); [+] For 8s, normal attacks also throw a homing ball of it for 50%. Without one, a smoke bomb bursts for 120%; <burst>: a blast for 160% weapon damage within 6 tiles, and a mouse made of scrap for 13s (CD: 17s); [+] 45% within 3 tiles every 1.25s, of an element it finds, and heals 1.5% max life every 2s | Jahoda |
| Swallowtail Rings | Wind tome | Guardian | 50/22 | Right-click: a leap and rings that draw enemies in, for 140% weapon damage within 6 tiles (CD: 14s); [+] A shield of 14% max life for 12s. An element found on enemies adds a blast of it for 90%; <burst>: 3 turns of the rings within 8 tiles, for 80% weapon damage each (CD: 15s); Skill and burst damage: +0.05% for each max life above 100, up to +25% | Lan Yan |
| Vanishing Act | Wind sword | Duelist | 41/17 | Right-click: vanishes and comes out ahead, for 190% weapon damage (CD: 10s); [+] Heals 10% max life, once every 18s; <burst>: a blast for 150% weapon damage within 6 tiles, and a curious box for 10s (CD: 16s); [+] Every second it shoots for 50% within 3 tiles, and for 40% more of an element it finds; +3% damage for each different element among your hotbar's elemental weapons, up to +12% | Lynette |
| Witch-Hunter's Bell | Wind tome | Caller | 52/23 | Right-click: rings it for 160% weapon damage within 6 tiles (CD: 10s); [+] If that swirls an element, right-click again within 6s: a hammer of it for 230% at the cursor within 5 tiles; [+] The hammer gives +20% damage for 5s, with any weapon; <burst>: a blast for 170% weapon damage within 7 tiles, and a bell that follows you for 12s (CD: 18s); [+] It tolls for 70% within 7 tiles every 1.8s | Prune |
| Drowsing Leaf | Wind greatsword | Mender | 62/29 | Right-click: rolls up for 2.5s: fast, 25% less damage taken, and 45% weapon damage within 3 tiles every 0.3s (CD: 8s); [+] Ends with a kick for 180% within 5 tiles. Right-click again ends it early; <burst>: a blast for 160% weapon damage within 7 tiles, heals 8% max life, and a snoring gourd for 12s (CD: 18s); [+] Every 2s it heals 5% below 70% life, or deals 100% within 4 tiles above it | Sayu |
| Wind-Spirit Reagent | Wind tome | Reactor | 52/23 | Right-click: a wind spirit at the cursor draws enemies in, for 180% weapon damage within 6 tiles (CD: 12s); <burst>: a jar at the cursor for 8s (CD: 18s); [+] Every 2s it draws enemies in for 100% within 8 tiles, and 50% more of an element it finds; Swirl gives +80 Mastery for 8s, with any weapon | Sucrose |
| Field Marshal's Bow | Stone bow | Guardian | 43/18 | Right-click: a blast for 140% weapon damage + 100% of your defense within 5 tiles, and a standard for 12s (CD: 11s); [+] Within 11 tiles: +14 defense, +15% Stone damage, and nothing knocks you back; <burst>: 8s of falling stone: 60% weapon damage + 60% of your defense within 4 tiles, every second (CD: 17s); [+] +20% defense meanwhile | Gorou |
| Nightingale Lance | Stone spear | Reactor | 45/19 | Right-click: a bird of stone dives at an enemy, for 200% weapon damage within 3 tiles (CD: 11s); <burst>: a blast for 200% weapon damage within 7 tiles, and a bird that sings for 20s (CD: 17s); [+] It joins 21 Stone hits of any elemental weapon, for 40% + 0.08% for each Mastery; Skill and burst give +8% critical strike chance and +50 Mastery for 15s | Illuga |
| Turnstone Top | Stone spear | Caller | 46/20 | Right-click: lets go of the top for 14s. It hops at enemies for 75% weapon damage + 60% of your defense within 4.5 tiles, every 1.5s (CD: 14s); <burst>: a quake for 260% weapon damage within 9 tiles (CD: 17s); [+] The top hops every 0.9s until it stops, and comes back if it had; Crystallize gives +15% Stone damage for 10s | Kachina |
| Tycoon's Abacus | Stone tome | Finisher | 50/22 | Normal hits give a Star Jade, up to 3. Charged attacks throw them along: homing, for 70% weapon damage each; [+] With one or more, charged attacks are free; Right-click: a blast for 170% weapon damage within 5 tiles, and a screen of jade at the cursor for 15s (CD: 12s); [+] Hostile shots that touch it are gone; <burst>: 6 homing gems for 65% weapon damage, 12 with the screen out, which breaks (CD: 14s) | Ningguang |
| Rosecrest Oath | Stone greatsword | Guardian | 67/32 | Right-click: a blast for 130% weapon damage within 5 tiles, and a shield of 16% max life + twice your defense for 12s (CD: 18s); [+] While it holds, hits heal 1.5% max life, once a second. When you are hit below 30% life, it is ready at once; <burst>: 2 sweeps for 130% weapon damage within 8 tiles, and 15s in which attacks are Stone (CD: 17s); [+] They reach 25% further and add 60% of your defense; Every 4th normal hit takes 1s off the skill | Noelle |
| Curtain-Call Banner | Stone spear | Guardian | 45/19 | Right-click: takes guard for 0.75s with a shield of 10% max life, then a blast within 6 tiles (CD: 10s); [+] 180% weapon damage + 100% of your defense, or 270% if you were hit meanwhile; <burst>: a blast for 210% weapon damage within 8 tiles, and a banner for 12s (CD: 18s); [+] 20 normal hits of any elemental weapon deal 80% of your defense more within 2 tiles, 4 times a second at most | Yun Jin |
| Trainee Ranger's Bow | Grass bow | Reactor | 43/18 | Right-click: a ring of leaves flies out and comes back, for 140% weapon damage through everything each way (CD: 12s); <burst>: a blast for 180% weapon damage within 6 tiles at the cursor, and a hopping pod for 10s (CD: 15s); [+] 50% within 4 tiles every 0.8s; Burning, Bloom and Quicken leave sprouts on the enemy: 40% every second for 3s, once every 3s | Collei |
| Draftsman's Square | Grass greatsword | Reactor | 64/30 | Right-click: a blast for 190% weapon damage within 7 tiles (CD: 13s); [+] Sets off every Bloom seed within 20 tiles, for 180% within 5 tiles each; <burst>: a blast for 200% weapon damage within 7 tiles, and 12s in which attacks are Grass (CD: 17s); [+] Bloom, Hyperbloom and Burgeon deal 40% more, and hits give +20 Mastery each, up to 5 times; Bloom heals 2% max life, once every 2s | Kaveh |
| Parcel Cutter | Grass sword | Guardian | 41/17 | Right-click: a flying kick for 160% weapon damage, and a shield of 15% max life for 12s (CD: 10s); <burst>: a parcel at the cursor for 220% weapon damage within 6 tiles, which spills 6 thorny ones (CD: 15s); [+] They burst after 1s for 50% within 3 tiles; Skill damage: +0.04% for each max life above 100, up to +20% | Kirara |
| Herb-Picker's Pike | Grass spear | Mender | 45/19 | Right-click: puts down a basket for 10s that throws a root every 1.3s (CD: 14s); [+] 55% weapon damage within 3.5 tiles, and heals 1.2% max life, or 2.5% below 70% life; <burst>: a blast for 160% weapon damage within 7 tiles, and 6s of errands (CD: 18s); [+] You are faster, and the basket follows you and throws every 0.7s | Yaoyao |

- **Collection tab:** wider, 22 to a row.
- **Code:** `ArmGrowth.cs` in `Common/Elements/`, `Familiar.cs` in `Content/Projectiles/Elements/` (what most of the 41 new helpers are built on), sprites `tools/sprites/gen27_elements4.py` (run after gen26).

## v0.32.0: effects for everything

Only looks: no number, sprite or drop changed. The system is described in Part 1 under "Effects".

- **Area blasts** (`W5Burst`, used by about 280 files) were a few dust specks. Now a ring that stops at their real reach, a flash and shapes in their style. **Beams** have a soft light around them and a flash at both ends.
- **Projectiles:** all friendly ones have a glow, a trail, a hit and an end in their own color. Those that already had a trail get a thinner one. Whips trail at the tip.
- **Weapons:** a flash where shots leave, a rune circle for magic and for what is summoned, an arc behind swings that had none. Runes throw off sparks in their color on hits.
- **Accessories, runes, empowerments, held items:** their picture pops up above you when they go off. The roughly 225 oldest accessories set a flag on the player and don't know when they go off, so they only have their projectiles, their worn shapes and what the player shows (healing, buffs).
- **Spell cards, potions, held items, elemental skills and bursts:** a circle or rising shapes. Bursts shake the screen a little.
- **Reactions:** two rings, one for each element. Moonlit and starlit ones add a circle with moons or stars.
- **Player:** healing, mana, elemental shield and barrier (also when they break), new buffs, a finished armor set. **Dropped items** have a light under them.
- **Textures:** 8 white ones, `tools/sprites/gen28_effects.py`.

## v0.33.0: dust stars, rings and blasts

Built from four of LowQualityTrashXinim's own dust effects: `DustStar`, Annihiliation's purple rings, and the back blast and muzzle rings of the Sniper Rifle. Their fixed numbers became parameters. Only looks, like v0.32.

| Piece | Variants | Used for |
|---|---|---|
| Star | arms, turn and curve from the item's shape: a snowflake for frost, a pinwheel for leaves, a slanted cross for bolts; a third have a second star between the arms | small on hits, larger on critical hits and heavy weapons, with a ring on kills; behind the picture of an accessory or rune; large in bursts and area blasts |
| Rings | one, two, three getting smaller, three getting larger, opening, chasing, crossed | shots; flat ones around the feet for skills, climbing ones for drinks and summons; left in the air by heavy shots |
| Blast | tail, V, trident, fan of six, sideways, forward fork | slow weapons, small ones for the rest; shield breaks use eight short ones |
| Crosses | any of the rings, in small crosses with a trail | shadow, ink and blood weapons |

- **By speed:** under 0.27s a shot, one small ring every third shot. Under 0.63s, a small layout, with a blast every other shot. Slower ones and right-clicks get everything.
- **Limits:** one enemy shows at most about 8 stars a second. Dust thins out from 900 and stops at 1800.
- **Code:** `Common/Effects/DustArt.cs`, `LightDust.cs`; textures `tools/sprites/gen29_dust.py`.

## v0.34.0: the Mirage Hall, and structures

- **Structures:** LowQualityTrashXinim's structure code from the Roguelike mod, with its saving fixed (furniture, liquids, paint, half blocks, modded blocks), real mirroring and the size in the file. `/room` saves and places them in game. See `STRUCTURES.md`.
- **The Mirage Hall:** the first dimension, described in Part 1. 11 rooms, 2 blocks (`HallStone`, `MirageStone`), one item (Mirage Doorknob). Code in `Common/Dimensions/`, sprites `tools/sprites/gen30_mirage_hall.py`.
- **Subworld Library is now required.**
- Checked by building 400 halls outside the game with a simulated player with a normal jump and no gear: every door, chest and exit can be reached, gates and plugs hold.
- **v0.34.1:** the Underground Desert gate was closed in the hall and drained life. Gates are off in every subworld now.

## v0.35.0: structures lead to dimensions

The Mirage Matriarch's pyramid holds the Mirage Doorknob instead of a Shimmering Scarab, with the materials to craft one scarab. Untouched chests in existing worlds change too. Other bosses keep their summon item until they have a dimension.

## v0.36.0: six more dimensions

- **Undercap, Belfry, Drowned Choir, Endless Archive, Totality and Blank Page**, described in Part 1. 48 rooms (`tools/structures/dimensions.py`), 28 sprites (`tools/sprites/gen31_dimensions.py`).
- **Entrance items:** Cap Parasol, Belfry Rope, Choirmaster's Baton, Library Card, Darkroom Lantern, Blank Map. The baton and the card need the same line item in the inventory as the boss's summon item. Gloomcap's mushroom house holds the parasol.
- What the Mirage Hall was made of is shared now (`HallDimension`, `HallSystem`, `DimensionKey`). The hall itself plays as before.
- No boss is enraged inside a dimension.
- Checked by building 120 of each outside the game: every door, shell, plate, page, lamp and pod can be reached with a normal jump (and the caps), the Undercap's climbs need the caps, cover from the bell is always near, the walking light never leaves the floor, and every hidden place can be enclosed. How it feels is untested.
- **v0.36.1:** structure files have layers of keys (`@1a`), LowQualityTrashXinim's idea, so a structure can have any number of different tiles in plain letters. See `STRUCTURES.md`.
- **v0.36.2:** rooms say what belongs where with marks instead of gemspark blocks, after LowQualityTrashXinim's MarkerWand. Marks change no tile, have a note and a size, and are saved in the room's file. All 59 rooms are converted. The fifth shell in the Cantor's arena and the fifth lamp in Penumbra's were missing, because a pedestal's marker had taken their place.
- **v0.36.3:** fixes from testing the structures and dimensions in the real game code, without graphics: a bot played every dimension hundreds of times with the real bosses and enemies in Normal, Expert and Master.
  - **Abandoned structures:** about half of the small worlds were missing one, mostly the Matriarch's or Heartbloom's, because rubble, fallen leaves and drips counted as obstacles. 20 of 20 new worlds have all ten now.
  - **Dimensions:** no second boss after dying, no locked door that can't open in a room with missing marks, and no "[Down]" on things that only have to be touched. On the Blank Page a locked door no longer takes the Down press for a pin, triangles are more forgiving next to walls, and its packs no longer fly through walls.
  - **Structure files:** plain blocks are saved without their frames, which halves the number of keys. Chests in placed structures can be opened.
- **v0.37.0:** fairer regular enemies. Bosses are unchanged. Measured in the real game code with all 390 enemies.
  - **Walls:** circles, rings, beams, waves, falling hazards, snipes, tethers and auras only checked the distance, and ghosts' bolts flew through blocks. 126 enemies could attack a player in a closed room and 84 could hit them; now none can. If you get behind a wall after the attack started, it doesn't reach you either. Falling hazards start under the ceiling. Bolts of Volatile elites and the orbs in Living On Edge stop at walls too.
  - **Damage:** projectiles used `NPC.damage`, which already has the Expert and Master increase, and then the game added it again. An enemy's strongest shot, median before armor: Normal 49 to 32, Expert 196 to 72, Master 444 to 108. The hardest in Master went from 1392 to 456.
