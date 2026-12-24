# Roguelike run database

The roguelike mode (world creation: **Roguelike Run**) reads everything in this folder. These JSON files are the source of
truth: edit them, then run `python3 tools/roguelike_db.py` from the mod root to rebuild
`Common/Roguelike/RunDatabase.Generated.cs`. Vanilla names become `NPCID`/`ItemID`/`TileID`/`WallID` constants, so a typo
fails the build; this mod's NPC names (`Mod:Name` in bosses, plain names in enemies) are looked up at load time.

| File | What it holds |
|---|---|
| `bosses.json` | The progression: one boss per depth, in run order (38 depths, Rootwarden to The Unwritten), with its theme, where its room goes, time of day, layer, loot tier and room size. |
| `themes.json` | The look of each theme: blocks, grass, background wall, platform/torch/chest styles. A boss's theme is what makes the dungeon count as its biome. |
| `enemies.json` | The enemies of each depth, keyed by boss: this mod's boss-themed and biome enemies, vanilla enemies, and rare minibosses. Spawn rules at the top. |
| `loot.json` | Loot tiers (rarity range, card and potion weights, buff count, shop prices), the combat buff potion pool, chest and shop layout, boss rewards and the starting kit. |
| `rooms.json` | Room templates (Dead Cells style), 2x2 tiles per character. |

## Depths

Place: where the boss room goes (`top` = space, `bottom` = underworld, `edge` = ocean, `any` = far side); the player spawns
on the opposite side. Enemies: normal pool + minibosses.

| Depth | Boss | Theme | Place | Time | Layer | Tier | Enemies |
|---|---|---|---|---|---|---|---|
| 0 | Rootwarden | Forest | any | day | surface | 0 | 13 + 2 |
| 1 | KingSlime | Forest | any | day | surface | 0 | 12 + 2 |
| 2 | Burrowmother | Underground | any | any | underground | 1 | 18 + 3 |
| 3 | EyeOfCthulhu | Forest | any | night | surface | 1 | 19 + 4 |
| 4 | Gloomcap | Mushroom | any | any | underground | 1 | 10 + 1 |
| 5 | Corruption / Crimson | Corruption / Crimson | any | any | surface | 2 | 7 + 1 |
| 6 | Matriarch | Desert | any | day | surface | 2 | 11 + 1 |
| 7 | QueenBee | Jungle | any | any | underground | 2 | 9 + 1 |
| 8 | Lanternkeeper | Forest | any | night | surface | 2 | 20 + 4 |
| 9 | Skeletron | Dungeon | any | night | underground | 3 | 15 + 3 |
| 10 | Cinderbell | Underworld | bottom | any | underground | 3 | 11 + 1 |
| 11 | Colossus | Jungle | any | any | surface | 3 | 10 + 1 |
| 12 | Deerclops | Snow | any | any | surface | 3 | 10 + 1 |
| 13 | WallOfFlesh | Underworld | bottom | any | underground | 3 | 10 + 1 |
| 14 | Cantor | Ocean | edge | any | surface | 4 | 10 + 2 |
| 15 | Mirrin | Underground | any | any | underground | 4 | 16 + 2 |
| 16 | Refractor | Hallow | any | day | surface | 4 | 14 + 1 |
| 17 | QueenSlime | Hallow | any | any | surface | 4 | 13 + 1 |
| 18 | Twins | Forest | any | night | surface | 5 | 18 + 2 |
| 19 | Clockwork | Forest | any | night | surface | 5 | 19 + 2 |
| 20 | Rimeheart | Snow | any | any | underground | 5 | 11 + 1 |
| 21 | Destroyer | Forest | any | night | surface | 5 | 18 + 2 |
| 22 | Prime | Forest | any | night | surface | 5 | 19 + 2 |
| 23 | Plantera | Jungle | any | any | underground | 6 | 11 + 1 |
| 24 | Archivist | Dungeon | any | any | underground | 6 | 14 + 1 |
| 25 | Heartbloom | Jungle | any | any | underground | 6 | 12 + 1 |
| 26 | Golem | Temple | any | any | underground | 7 | 8 + 1 |
| 27 | Sovereign | Desert | any | day | surface | 7 | 11 + 1 |
| 28 | Herald | Space | top | any | surface | 7 | 7 + 1 |
| 29 | Fishron | Ocean | edge | any | surface | 7 | 9 + 2 |
| 30 | Empress | Hallow | any | night | surface | 7 | 16 + 1 |
| 31 | Cultist | Dungeon | any | night | surface | 8 | 20 + 2 |
| 32 | Penumbra | Forest | any | night | surface | 8 | 28 + 4 |
| 33 | Cartographer | Forest | any | any | surface | 8 | 20 + 3 |
| 34 | MoonLord | Forest | any | night | surface | 8 | 25 + 3 |
| 35 | Mimesis | Forest | any | night | surface | 9 | 29 + 4 |
| 36 | Original | Forest | any | night | surface | 9 | 29 + 4 |
| 37 | Unwritten | Forest | any | night | surface | 9 | 29 + 4 |

## Loot tiers

Each chest: healing potions, mana potions, 1 spell card, the tier's buff potions, 1 weapon (plus ammo if it uses any), an
armor piece or accessory, a Life Crystal (Life Fruit from tier 5 on) and a Mana Crystal. Potion weights are Lesser/normal/Greater/Super (Lesser always the most common, Super the rarest),
the same for healing and mana. Card weights are card rarity 0/1/2/3. Weapon, armor and accessory pools are built at load
time from every item in the game (vanilla, this mod, other mods) by rarity.

| Tier | Item rarity | Card weights | Potion weights | Buff potions | Shop prices |
|---|---|---|---|---|---|
| 0 | 0-1 | 90/10/0/0 | 85/15/0/0 | 1-2 | x1.0 |
| 1 | 1-2 | 75/25/0/0 | 75/22/3/0 | 1-2 | x1.2 |
| 2 | 1-3 | 60/35/5/0 | 65/28/6/1 | 1-3 | x1.4 |
| 3 | 2-3 | 45/45/10/0 | 55/32/10/3 | 1-3 | x1.6 |
| 4 | 4-5 | 25/50/25/0 | 45/32/18/5 | 2-3 | x2.0 |
| 5 | 4-6 | 15/45/35/5 | 42/30/20/8 | 2-3 | x2.4 |
| 6 | 6-7 | 5/35/45/15 | 40/30/20/10 | 2-3 | x2.8 |
| 7 | 7-8 | 0/25/50/25 | 38/30/20/12 | 2-3 | x3.2 |
| 8 | 8-10 | 0/15/45/40 | 36/29/21/14 | 3-3 | x3.6 |
| 9 | 10-11 | 0/5/40/55 | 34/28/22/16 | 3-3 | x4.0 |

The shop (one Wandering Peddler per depth) sells 1 weapon (with its ammo, restockable),
2 armor pieces or accessories, 1 card and 3 potions,
each once. With a 12% chance it also has an Empowerment, for
40/90/180 gold by cost plus
15 gold per tier.

Runes are sold only by the shop, never found in chests: 2 per depth, up to rune tier 1/1/2/2/3/3/4/4/5/5 by loot tier, for 3/8/18/35/60 gold by rune tier (times the tier's shop multiplier). The Runebreaker Chisel is always for sale (50 silver) so you can swap runes.

The buff potion pool holds the vanilla combat potions and flasks plus this mod's 40 combat potions (`Mod:ClassName` entries in `buffPotions`, each with the first tier it can appear at).
