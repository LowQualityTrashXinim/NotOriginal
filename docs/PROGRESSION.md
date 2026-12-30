# Progression (v0.36.0)

This is the progression map for Land of Original. Several of the mod's bosses hold the key to a biome, and every boss's gear is strongest in its own territory. Vanilla bosses are tougher to match, and the vanilla bosses that had no material of their own drop one. For life, defense and summon of every boss, see the table in `DESIGN.md`.

Everything here can be tuned in the **Progression** config (server side): biome gates on/off, faction bonus %, and vanilla boss scaling %.

## Primal Gems and the Echo Well

Every boss, vanilla or from this mod, drops 1 to 3 Primal Gems. After 5 different bosses the Echo Well opens (right-click a gem, or K) and turns each gem into a random elemental weapon. They start with early Hardmode power, so a pull before Hardmode is ahead of its time. After that, stars decide how far one grows with the bosses you beat:

| Beaten in this world | 3 stars | 4 stars | 5 stars |
|---|---|---|---|
| no mechanical boss yet | x1 | x1 | x1 |
| a mechanical boss | x1 | x1.2 | x1.2 |
| Plantera | x1 | x1.5 | x1.5 |
| Golem | x1 | x1.5 | x1.75 |
| Lunatic Cultist | x1 | x1.5 | x2.4 |
| Moon Lord | x1 | x1.5 | x3.2 |
| The Unwritten | x1 | x1.5 | x4.5 |

## The main path

Arrows mean "needs". Mod bosses are in **bold**; *(gate)* marks a biome that rejects you until that boss is beaten.

```
Pre-Hardmode
  **Rootwarden** (daytime forest)  ──opens──▶  Corruption / Crimson  ──▶  Eater of Worlds / Brain of Cthulhu
  King Slime ──▶ **Burrowmother** (underground) ──opens──▶  Underworld  ──▶  Wall of Flesh
  evil boss ──▶ **Lanternkeeper** (night surface) ──opens──▶  Underground Jungle  ──▶  Queen Bee, later Plantera
  Eye of Cthulhu ──▶ **Gloomcap Sovereign** (Glowing Mushroom)
  evil boss ──▶ **Mirage Matriarch** (desert surface) ──opens──▶  Underground Desert
  Skeletron ──▶ Dungeon (vanilla) ; **Cinderbell** (Underworld) ; Gloomcap's key + Skeletron ──▶ **Verdant Colossus** (Jungle)

Hardmode
  **Refractor** (Hallow) ──opens──▶  Underground Hallow  ──▶  Souls of Light, Queen Slime's crystal  ──▶  Twins, Prime
  **Ser Mirrin** (underground) ──opens──▶  the corrupted depths  ──▶  Souls of Night  ──▶  Destroyer, Prime
  Cinderbell ──▶ **Cantor of the Deep** (ocean) ; + Hallowed Bars ──▶ **Rimeheart** (snow) ──opens──▶  the frozen depths (Hardmode underground snow)
  Plantera ──▶ **Heartbloom** (underground jungle) ──opens──▶  Lihzahrd Temple  ──▶  Golem
  any mechanical boss ──▶ **Tick & Tock** (night) ; Matriarch's key + Plantera ──▶ **The Archivist** (Dungeon)
  Golem ──▶ **Starfall Herald** (space) ──opens──▶  Celestial Pillars  ──▶  Moon Lord
  Archivist's key + Golem ──▶ **The Dune Sovereign** (desert, day)
  Lunatic Cultist ──▶ **Penumbra** (night) ; Celestial Pillars ──▶ **The Cartographer**

After the Moon Lord
  **Mimesis** (Altar of Reflection) ──▶ **The Original** ──▶ **The Unwritten**
```

So a full run has to go through Rootwarden, Burrowmother, Lanternkeeper, Refractor, Ser Mirrin, Heartbloom and Starfall Herald. Matriarch and Rimeheart gate optional areas, and the rest stay optional but give faction bonuses and the materials for their gear.

Seven optional bosses can also be fought in a **dimension** of their own. It counts the same and ends with a choice of 1 of 3 items. The items aren't used up.

| Boss | Dimension | Item | Made from | Use it |
|---|---|---|---|---|
| Gloomcap Sovereign | Undercap | Cap Parasol | 5 iron or lead bars, 20 glowing mushrooms (Work Bench) | Glowing Mushroom biome, after the Eye |
| Mirage Matriarch | Mirage Hall | Mirage Doorknob | 5 gold or platinum bars, 50 sand, 10 glass (Anvil) | Desert, after the evil boss |
| Cinderbell | Belfry | Belfry Rope | 5 hellstone bars, 50 rope, 10 obsidian (Anvil) | Underworld, after Skeletron |
| Cantor of the Deep | Drowned Choir | Choirmaster's Baton | 5 cobalt or palladium bars, 5 coral, 3 seashells, with the Ember Tuning Fork (Anvil) | Ocean, Hardmode |
| Archivist | Endless Archive | Library Card | 5 books, 5 chlorophyte bars, with the Mirage Page (Bookcase) | Dungeon, after Plantera |
| Penumbra | Totality | Darkroom Lantern | 20 glass, 20 obsidian, 10 chlorophyte bars (Ancient Manipulator) | At night, after the Lunatic Cultist |
| Cartographer | Blank Page | Blank Map | 2 of each lunar fragment, 1 book (Ancient Manipulator) | Anywhere, after the pillars |

## Biome gates

| Gate | Opened by | Biome | Already open in old worlds if |
|---|---|---|---|
| Evil | Rootwarden | Corruption and Crimson, any depth | evil boss beaten or Hardmode |
| Underworld | Burrowmother | the Underworld | Hardmode |
| Underground Desert | Mirage Matriarch | Underground Desert (the surface desert stays open, so her summon still works) | Skeletron beaten or Hardmode |
| Underground Jungle | Lanternkeeper | Jungle below the surface | Queen Bee or Skeletron beaten, or Hardmode |
| Underground Hallow | Refractor | Hardmode Hallow below the surface | any mechanical boss beaten |
| Corrupted depths | Ser Mirrin | Hardmode Corruption/Crimson below the surface | any mechanical boss beaten |
| Frozen depths | Rimeheart | Hardmode snow below the surface | any mechanical boss beaten |
| Lihzahrd Temple | Heartbloom | the Temple | Golem beaten |
| Celestial Pillars | Starfall Herald | inside a pillar's area | Lunatic Cultist beaten |

**How a closed gate feels (the "hazard" option):**
- On entering, a chat line says where you are and who to beat: *"You are not welcome in the Underworld. Defeat Burrowmother first."*
- You get the **Unwelcome** debuff. The first 3 seconds are free, so a fall into a chasm or a quick dash through is fine.
- After that you lose 3% of your max life per second, rising by 1.5% every second, up to 25% per second. Life regeneration stops. From full life, staying in for about 13 seconds kills you.
- Leaving lets the exposure fade twice as fast as it built up.
- Because it's a share of max life, it bites the same at 100 life and at 500.

**Old worlds.** The first time a world is loaded with v0.8, each gate it has obviously already passed (the right-hand column) stays open for good. A fresh world starts with every gate closed.

**Circular gates I avoided.** Every gate above was checked against the summon conditions so that no boss needs its own locked biome:
- Matriarch is summoned in the surface desert, so only the *Underground* Desert is gated.
- Gloomcap (mushroom biome), Cantor (beach), Archivist (Dungeon) and Herald (space) can't gate their own biome, so they don't gate anything; Herald gates the pillars instead.

## Factions

A weapon made from a key boss's material, or dropped by that boss (bag included), deals **+20% damage** (config: 0–50%) to creatures of that boss's faction. The tooltip says so, for example *"Rootwarden's favour: +20% damage to Corruption and Crimson creatures"*. Projectiles, minions and sentries carry the bonus of the item that made them.

A creature's faction comes from its Bestiary entry (biome and event tags), so it covers vanilla enemies, other mods' enemies and vanilla bosses (the Eater of Worlds is Corruption, the Wall of Flesh is Underworld).

| Boss | Material | Faction |
|---|---|---|
| Rootwarden | Heartwood | Corruption and Crimson |
| Burrowmother | Loamhide | Underworld |
| Gloomcap Sovereign | Glowcap Fiber | glowing mushroom |
| Mirage Matriarch | Mirage Silk | desert |
| Lanternkeeper | Wisp Wax | night |
| Cinderbell | Ember Bronze | Underworld |
| Verdant Colossus | Thornhide | jungle |
| Ser Mirrin | Valor Shard | Corruption and Crimson |
| Cantor of the Deep | Siren Scale | ocean |
| Refractor | Prism Shard | Hallow |
| Rimeheart | Rime Shard | snow, Frost Legion, Frost Moon |
| Tick & Tock | Cog Alloy | invasions (goblins, pirates, Martians, Old One's Army) |
| Archivist | Archive Fragment | Dungeon |
| Heartbloom | Bloom Core | jungle and Temple |
| Dune Sovereign | Pharaoh's Gilt | desert |
| Starfall Herald | Starlit Plume | sky and Celestial Pillars |
| Penumbra | Penumbral Silk | Solar Eclipse and Blood Moon |
| Cartographer | Starchart Vellum | Celestial Pillars and sky |

Mimesis, The Original and The Unwritten are endgame and have no faction.

## Vanilla boss scaling

Players now reach each vanilla boss with key-boss gear on, so vanilla bosses get more life and damage. Their projectiles get the damage multiplier too. The config's **Vanilla boss scaling** sets how much of the extra applies: 100% is as listed, 0% is vanilla.

| Boss (all parts) | Life | Damage |
|---|---|---|
| King Slime, Eye of Cthulhu | ×1.40 | ×1.15 |
| Eater of Worlds, Brain of Cthulhu | ×1.35 | ×1.15 |
| Queen Bee, Skeletron, Deerclops | ×1.30 | ×1.15 |
| Wall of Flesh | ×1.35 | ×1.15 |
| Queen Slime, the mechanical bosses, Plantera | ×1.30 | ×1.15 |
| Golem | ×1.35 | ×1.15 |
| Duke Fishron, Empress of Light | ×1.20 | ×1.10 |
| Lunatic Cultist | ×1.40 | ×1.15 |
| Moon Lord | ×1.25 | ×1.10 |

These stack with Expert/Master scaling. Duke and the Empress get less because they're already the hardest fights of their stage.

## Vanilla boss materials

Ten vanilla bosses that have no material of their own drop one (in the treasure bag in Expert/Master; the Cultist has no bag, so it always drops it, and drops enough for all four of its weapons). Bosses that already have an exclusive material (Eater of Worlds, Brain of Cthulhu, Queen Bee, the mechs, Golem, Moon Lord) get nothing.

| Boss | Material | Drops | Weapons it moves there (old → new damage) |
|---|---|---|---|
| King Slime | Crowned Gel | 8–12 | Slimesplitter 18→22, Sap Flinger 10→14, Gelshot Blaster 12→15, Morning Dew Wand 9→13 |
| Eye of Cthulhu | Watcher's Iris | 8–12 | Tinkerer's Scattergun 8→10, Firefly Jar 8→13, Owlet Staff 9→12, Woodpecker Repeater (stats unchanged: moved later as a nerf; keeps 6 Heartwood) |
| Deerclops | Shadow Antler | 8–12 | Frostbite Blowgun 14→22, Sickle Pair 15→24, Leather Lash 14→20 |
| Skeletron | Cursed Marrow | 8–12 | Ossuary Pike 24→32, Necromancer's Primer 26→32, Skull Lantern Staff 20→26 |
| Wall of Flesh | Fleshbound Sinew | 10–14 | Undertow 45→50, Nightjar Rifle 38→44, Twilight Duality 38→44, Chainmail Whip 48→52 |
| Queen Slime | Royal Gelatin | 10–14 | Glimmer Saber 46→52, Kaleidoscope 30→38, Geomancer's Prism 40→46, Unicorn Foal Staff 40→46 |
| Plantera | Bulb Petal | 10–14 | Mossheart Claymore 70→80, Overgrowth Shotgun 16→22, Photosynthesis Tome 60→70, Flytrap Staff 60→68 |
| Duke Fishron | Tempest Fin | 10–14 | Riptide Trident 42→72, Leviathan Harpoon 48→78, Bubble Prison 40→66, Anglerfish Staff 36→60 |
| Empress of Light | Radiant Wingscale | 10–14 | Spectrum Katana 50→85, Refraction Longbow 46→74, Spectral Lattice 44→72, Prism Familiar Staff 34→60 |
| Lunatic Cultist | Eldritch Sigil | 18–22 | Wraith Reaver 78→120, Spectral Arbalest 58→94, Séance Tome 64→100, Haunted Lantern Staff 58→92 |

Each recipe keeps its old ingredients and adds 4–6 of the new material. The Duke weapons now need a Mythril/Orichalcum Anvil, and the Cultist weapons the Ancient Manipulator. Rarities went up where the step did.

**Heartwood bloat.** Sap Flinger, Morning Dew Wand, Firefly Jar, Owlet Staff and Sickle Pair no longer use Heartwood, and Woodpecker Repeater needs less of it, so Heartwood now feeds 12 weapons instead of 17, and the first boss's window is less crowded. The vanilla-only weapons that gained a boss material (Slimesplitter, Gelshot Blaster, Frostbite Blowgun and others) are no longer vanilla-only.

## Finding the bosses (v0.8.2)

The mod now tells you who to fight and how:
- **Gate messages** name the boss, its summon item and where to use it: *"You are not welcome in the Underworld. Defeat Burrowmother first: use a Wriggling Lure underground."* The Unwelcome debuff's tooltip says the same.
- **Announcements:** each gate boss gets a one-time chat line when it can first be summoned (Rootwarden a few seconds into a new world, Burrowmother after King Slime, and so on). The pre-Hardmode lines hint at the boss's abandoned structure.
- **Abandoned structures** (new worlds only), one per gate boss plus one for Gloomcap Sovereign, each holding its summon item, the summon material for a second one, and a few potions. The Mirage Matriarch's and Gloomcap's hold the way into their dimension instead (**Mirage Doorknob**, **Cap Parasol**) and the materials for one summon item to fight them outside. Since v0.8.3 each has its own shape and materials, and its own bright accent blocks so it stands out on the map. Once you've seen a structure's spot, the map shows the item it holds there; hover it for the name.

| Boss | Structure | Where |
|---|---|---|
| Rootwarden | hollow living wood stump with a leaf crown and roots | forest surface, 45–220 tiles from spawn |
| Lanternkeeper | grey brick chapel with a bell tower, side room, fence and lamp posts | forest surface |
| Mirage Matriarch | sandstone step pyramid with gold floor, flanked by two obelisks | desert surface |
| Burrowmother | a warren: a 56-wide den with beams, platforms and topaz lamps, plus five winding tunnels running sideways and down into the caverns, each ending in a chamber with pots | straight under spawn, near the bottom of the underground layer |
| Gloomcap Sovereign | mushroom house under a wide mushroom cap with sapphire lights | one house, in the glowing mushroom biome nearest the middle of the world (searched left and right in turn) |
| Refractor | marble pavilion with a glass dome and a gemspark floor | forest surface |
| Ser Mirrin | stone slab keep with two crenellated towers | forest surface |
| Rimeheart | tall ice brick spire with a sapphire light | snow surface |
| Heartbloom | mahogany shrine under living mahogany canopies | jungle surface |
| Starfall Herald | sunplate observatory dome with cloud tufts, on its own floating island | the sky (space height, so the Herald's Beacon works right there) |

  Placement keeps trying until each structure fits: strict rules first, then it may clear trees and accept rougher ground, then looser rules, and finally it sweeps every column of the world. Deserts are told apart from beaches by the hardened sand and sandstone under them, and floating islands are never mistaken for the ground.

  The layouts are drawn as text in `Common/Systems/StructureBlueprints.cs` (legend at the top of the file), so they're easy to edit.
  A Sealed Reliquary can't be opened, mined or blown up before Hardmode. When Hardmode starts, every reliquary becomes a gold chest and the chat says *"You can hear sealed chests open on the surface, somewhere inside your head."*
- **Mob drops:** creatures of each gate boss's area drop its summon material, so old worlds and repeat fights work too (1 in 5 for this mod's creatures, 1 in 10 for vanilla ones):

| Summon | New material (3 per summon) | Dropped by |
|---|---|---|
| Ancient Acorn | Rootknot (2) | Mossback Beetle, Sapling Sprite |
| Wriggling Lure | Burrow Tuft | Burrowling, Cobble Crawler, Giant Worm |
| Shimmering Scarab | Antlion Mandible (vanilla) | also Mirage Jackal, Dune Skipper (1 in 4) |
| Unlit Lantern | Wisp Cinder | Lamp Wisp, Candlewick |
| Prismatic Lens | Prism Mote | Prism Moth, Pixie, Unicorn |
| Duelist's Gauntlet | Tarnished Crest | Echo Knight, Echo Archer |
| Frigid Locket | Rime Splinter | Frost Revenant, Rime Elemental, Wolf |
| Withered Bloom | Withered Petal | Bloom Mantis, Pollen Drifter, Derpling |
| Herald's Beacon | Starshard | Star Hound, Wyvern (1 in 2) |

- **Summon tooltips** all use the same three lines: Where, When, Requires.

**Fixes found while doing this.** v0.8.0 left three summons that couldn't be crafted in the intended order:
- The Prismatic Lens needed Souls of Light and Crystal Shards, which come from the Underground Hallow that Refractor himself opens. It now needs Prism Motes, Pixie Dust and Glass.
- The Duelist's Gauntlet needed Souls of Light and Night and Echo Crystals. Souls of Night come from the corrupted depths that Ser Mirrin opens. It now needs iron bars and Tarnished Crests.
- The Unlit Lantern needed Bones, which effectively come from the Dungeon after Skeletron, though Lanternkeeper is meant to come before the Underground Jungle. Bones were replaced by Wisp Cinders.

Also: the Frigid Locket swaps its Souls for Rime Splinters, the Withered Bloom its Jungle Rose for Withered Petals, and the Herald's Beacon its Echo Crystals for Starshards.

**Requirement change:** Gloomcap Sovereign now needs the Eye of Cthulhu. I left Verdant Colossus after Skeletron: moving it earlier would also mean retuning the boss and its Thornhide gear (30–38 damage, a full step above the evil-boss weapons). That's your call.

## Progression lines (v0.9)

The eleven bosses that aren't on the main path (and aren't post-Moon Lord) now sit on three optional lines. A line is a chain:
- **Hard links:** every boss but the last drops a **key** (always, in every mode). The next boss's summon item can only be crafted with that key in your inventory; the key isn't used up.
- **Soft end:** the last boss of a line needs no key. It drops the line's **core** (2, or 1 each from Tick and Tock).
- **Gathering stages:** between two bosses there's usually a stretch where you gather the summon's other materials, like Hardmode before the mechanical bosses (Souls for the Siren Conch, Hallowed Bars and Rime Splinters for the Frigid Locket, Ectoplasm and Echo Crystals for the Forbidden Index, a Lihzahrd Power Cell for the Cartouche, jungle materials for the Mossy Effigy).
- **Rewards:** with every key of the line in your inventory, a core crafts one of four weapons (one per class) or the line's **Attunement**.

| Line | Bosses (key each drops) | Core | Reward station |
|---|---|---|---|
| Resonant | Cinderbell (Ember Tuning Fork) → Cantor of the Deep (Drowned Hymnal) → Rimeheart (Frozen Echo) → Tick & Tock | Perfect Pitch | Mythril Anvil |
| Recorded | Mirage Matriarch (Mirage Page) → Archivist (Annotated Index) → Dune Sovereign (Royal Seal) → Cartographer | Last Page | Ancient Manipulator |
| Wild | Gloomcap Sovereign (Spore Heart) → Verdant Colossus (Moss Heartstone) → Penumbra | Wild Heart | Ancient Manipulator |

Hard links in recipes: Siren Conch needs the Ember Tuning Fork, Frigid Locket the Drowned Hymnal, Forbidden Index the Mirage Page, Cartouche of Kings the Annotated Index, Mossy Effigy the Spore Heart. (So Rimeheart, and with her the frozen depths, now come after Cinderbell and Cantor.)

**Guidance:**
- Every key's tooltip says which line it belongs to, what it crafts and who comes next, where and when.
- After each line boss falls the first time, the chat says what comes next (once per world).
- Cinderbell, who starts the Resonant Line, is announced after Skeletron. Gloomcap and Matriarch were already announced.
- The summon tooltips and Boss Checklist entries name the key they need.

**Reward weapons** (one per class per line; each recipe: 1 core, 8 of the last boss's material, all keys held):

| Line | Melee | Ranged | Magic | Summon |
|---|---|---|---|---|
| Resonant (after the mechs) | Bellringer 64: hits ring a shockwave for half the damage | Harmonic Repeater 50: every 4th shot adds a piercing sound beam | Score of Hours 56: three homing notes | Metronome Lash 52: tag 8, every 4th minion hit crits |
| Recorded (after the pillars) | Final Chapter 175: hits tear out 3 seeking ink shards | Redacted Rifle 140: every shot adds an ink line for 40% | Last Edition 160: an ink orb that blinks behind the nearest enemy and splits | Bookbinder's Lash 150: tag 16, minion hits +6% |
| Wild (after the Cultist) | Mothwing Scythe 150: hits burst into spores | Sporestorm Bow 120: two homing seeds per shot | Overgrowth Codex 140: a heavy seed that bursts into 4 shards | Mothsilk Lash 125: tag 14, minion hits 15% crit |

**Attunements** (new Resonance perks): crafted from a core (plus 3 of the last boss's material). Using one unlocks its perk for good on every weapon of this mod; using it again switches the perk off or on. Unlocked perks are listed on every mod weapon's tooltip, lit when on.
- Rhythm (Resonant): every 4th hit rings a shockwave for 40% of the hit.
- Annotate (Recorded): hits mark the enemy for 5 seconds; marked enemies take 8% more damage from you.
- Spore (Wild): kills burst into a spore cloud for 50% of the hit and heal you 3 life.

## Side systems along the way

None of these is needed to progress. They unlock alongside the bosses.

| System | When it starts | How it grows |
|---|---|---|
| Trials (elite enemies) | From the start: new characters carry the Omen of Trials | 8% of normal enemies, 12% in Hardmode, sometimes with two affixes |
| Resonance | From the first weapon with a partner | New partners with each boss |
| Runes | Fallen Stars and an anvil for the Rune Etcher | Tiers 1 to 5 follow the materials: early, late pre-Hardmode, early Hardmode, mechanical bosses to Plantera, endgame |
| Relic weapons | As soon as you find a shrine in the caverns; there are 8 | One trophy at a time (1 in 10 per boss, as in vanilla) |
| Empowerments | First boss | Power goes up to 1 + different bosses beaten, 12 at most |
| Spell cards | First packet; the Copyist moves in once you carry a card or packet or have beaten an early boss | Fixed damage grows with the world, from x1 to x10 after the Moon Lord |
| Combat potions | Rootwarden (a few need only vanilla materials) | Mostly one or two per boss material |
| Ore and gem accessories, upgrade lines | First ore bars and gems, at an anvil | 4 upgrades: late pre-Hardmode, early Hardmode, mechanical bosses to Golem, after the Lunatic Cultist and Moon Lord (Luminite) |
| Build lines, glyphs, alchemy, Aegis | Pre-Hardmode at an anvil | Upgrades with Hardmode souls and post-Plantera materials |

**Enemies.** Most of this mod's enemies appear once their boss is beaten or their stage is reached, so each area keeps gaining new ones. Together they take at most 40% of spawns (v0.22.3), and only Dungeon enemies spawn in the Dungeon. Thirty minibosses are very rare and come one at a time.

**Roguelike Run** is a separate world option with its own order: 38 depths, one boss each. Biome gates, shrines and structures are off there. See `roguelike/README.md`.

**Living On Edge** is a harder world option with the same boss order. Closed biomes give 1 second of grace instead of 3, and most biomes have a hazard to prepare for: a campfire or Warmth Potion for the snow, water and Obsidian Skin for the heat, light underground, a Gills Potion or a Bezoar for the jungle, sunflowers for the evil biomes. Details in `DESIGN.md`, v0.23.0.

## Decided
- **Trophies stay at the vanilla rate of 1 in 10**, also for Relic weapons (v0.22.3).
- **Enemy share stays at 40% or less** of spawns (v0.22.3).
- **Barkbow** stays as it is (v0.8.1).
- **Woodpecker Repeater** keeps its stats but now also needs 6 Watcher's Iris, so it comes after the Eye of Cthulhu instead of competing with Barkbow (v0.8.1).

## Open points for our next discussion

- **More gates?** Candidates I left out: Ocean (Cantor would be circular), Dungeon after Plantera (Archivist would be circular), Space (it would lock floating islands before Hardmode).
