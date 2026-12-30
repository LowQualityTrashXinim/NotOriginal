# Structures and rooms (v0.36.1)

The structure code is LowQualityTrashXinim's, from the Roguelike mod, with fixes: `Common/Structures/`. A structure is a text file in `Assets/Structures/`. Its name in code is the path without the ending, like `MirageHall/Doors1`.

## Make one in game

Single player, in any world. Commands use the tile under the cursor.

| Command | What it does |
|---|---|
| `/room a`, `/room b` | Set two opposite corners. After the second one you see the size and an outline |
| `/room save Name` | Writes everything between the corners to `NotOriginalStructures/Name.txt`, in tModLoader's save folder. The chat shows the full path |
| `/room load Name` | Places it with its top left corner at the cursor. Add `h`, `v` or `b` to mirror it left-right, up-down or both |

It saves blocks, walls, furniture, slopes, half blocks, wires, actuators, liquids, paint and coatings, also of other mods. Not what is inside chests, and mirroring breaks furniture larger than one tile.

To put it in the mod, move the file into a folder in `Assets/Structures/` and build.

## The file

```
2(4x2)a{T1X0Y0W0}b{NW34}@1a{T5X0Y0W0}>a1@1a2b1a4
```

`2` is the version, then width x height. Before the `>`, every kind of tile gets a key character. After it, each key is followed by how many of that tile come in a row, column by column from the top left.

**Layers** are for when the letters run out. `@1a` is key `a` of layer 1, and has nothing to do with plain `a`. The `@1` counts for that one key only, so `@1a2b1` is two of layer 1's `a` and one of layer 0's `b`. Saving fills 50 letters per layer and adds as many layers as it needs, with the most used kinds in layer 0 to keep the file short.

## Rooms of the Mirage Hall

Files in `Assets/Structures/MirageHall/`. **The start of the name decides what a room is for, and every file with that start is in the draw.** So `Doors3.txt` joins in without any code.

| Name starts with | Rule there | Has a gate |
|---|---|---|
| `Entrance` | Two doors: one leads home, one is a mirage | no |
| `Doors` | One door is real. A false one sends you back and wakes a pack | yes |
| `Floor` | Some stretches of the floor aren't there, never two in a row | no |
| `Treasury` | One chest is real. False ones hold scarabs | yes |
| `Pack` | A fight. In each pack one enemy is real | yes |
| `Wall` | Plugged tunnels. One plug isn't there | no |
| `Arena` | The Matriarch, then the reward | no |

**Openings:** 5 high, on the left and right edge, with the floor at the same height on both. `Entrance` only opens to the right and `Arena` only to the left. A gate fills the opening on the right, so keep it at least 4 deep.

**Size:** the ones there are 72 x 36. Others work too. All seven together may be up to 560 wide, 60 high above the floor and 60 deep below it.

**Markers** are gemspark blocks. They turn into sandstone brick when the hall is built:

| Block | Means |
|---|---|
| Ruby | A door stands on this block |
| Topaz | A chest stands on it |
| Amethyst | A pack appears on it (needs 5 blocks of room, 3 high) |
| Sapphire | Stone that may be a mirage. Every rectangle of touching sapphire is one stretch |
| Emerald | A reward pedestal (only `Arena`, three of them) |
| Diamond | Where you arrive (only `Entrance`) |

Use sandstone brick around sapphire, or it will stand out. `Floor`, `Treasury` and `Pack` rooms are sometimes mirrored left-right.

The first rooms were written by `tools/structures/mirage_hall.py`. Running it again overwrites them.

## Rooms of the other dimensions

Folders `Undercap`, `Belfry`, `DrownedChoir`, `EndlessArchive`, `Totality` and `BlankPage`. These rooms are closed: no openings, you leave through a door. **Every room needs a diamond** (where you arrive, on the floor) **and a ruby** (the door). `Entrance` has two rubies, and the left one leads home. `Arena` has one, and three emeralds. Amethyst is a pack everywhere. A room may be up to 200 high. All six together may be up to 700 wide.

| Folder | Names (besides `Entrance`, `Pack`, `Arena`) | Sapphire | Topaz (on the ground) | Amber (in the air) |
|---|---|---|---|---|
| Undercap | `Climb`, `Gulf`, `Pods` | A cap, 5 wide and 1 high | | `Pods`: a pod |
| Belfry | `March`, `Tower`, `Hush` | `Arena`: a slab that breaks | `Hush`: a brazier | The bell (also in `Pack`) |
| DrownedChoir | `Verse`, `Round`, `Undertow` | | A shell, 2 to 5. The arena needs 5 | |
| EndlessArchive | `Plates`, `Gate`, `Pages` | `Gate`: a gate, opened by the plate with the same place in the row | A plate. In `Gate` keep it 14 to 30 blocks from its gate | `Pages`: a page |
| Totality | `Procession`, `Lamps`, `Crossing` | | A lamp (also in `Arena`) | `Procession`: the way of the light, from left to right. `Crossing`: a blinking light, at most 12 apart |
| BlankPage | `Survey`, `Seals`, `Drift` | | | `Seals`: places for a seal, 3 are used |

In `Survey` every ruby is a place where the door could be. In `Gulf` the low floor has to be exactly 6 below the diamond.

They were written by `tools/structures/dimensions.py`. Running it again overwrites them.

## In code

```csharp
GenerationHelper.PlaceStructure("MirageHall/Doors1", new Rectangle(x, y, 0, 0), GenerateStyle.FlipHorizon);
```

The size only matters for files from before v0.34, which don't have their own.
