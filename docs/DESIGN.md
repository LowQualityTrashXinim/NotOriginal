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
