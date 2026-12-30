# Structures and rooms (v0.36.3)

The structure code is LowQualityTrashXinim's, from the Roguelike mod, with fixes: `Common/Structures/`. A structure is a text file in `Assets/Structures/`. Its name in code is the path without the ending, like `MirageHall/Doors1`.

## Make one in game

Single player, in any world. Commands use the tile under the cursor.

| Command | What it does |
|---|---|
| `/room a`, `/room b` | Set two opposite corners. After the second one you see the size and an outline |
| `/room save Name` | Writes everything between the corners to `NotOriginalStructures/Name.txt`, in tModLoader's save folder. The chat shows the full path |
| `/room load Name` | Places it with its top left corner at the cursor. Add `h`, `v` or `b` to mirror it left-right, up-down or both. Its marks come along, so you can change a room and save it again |
| `/room mark Note` | Sets a mark at the cursor, or takes it away if the same one is there. Add a size at the end for an area: `/room mark mirage 3x5`, with the cursor on its top left corner |
| `/room clear` | Takes all marks away |

It saves blocks, walls, furniture, slopes, half blocks, wires, actuators, liquids, paint and coatings, also of other mods. Not what is inside chests: they are placed empty. Mirroring breaks furniture larger than one tile, so don't mirror a room with a chest.

**Marks** say what belongs in a place, like a door. They lie on top of the tiles, change none of them, and several can share a spot. You see them as red boxes with their note. `/room save` writes the ones between the corners into the file. They are based on LowQualityTrashXinim's MarkerWand.

To put it in the mod, move the file into a folder in `Assets/Structures/` and build.

## The file

```
2(4x2)a{T1X0Y0W0}b{NW34}@1a{T5X0Y0W0}>a1@1a2b1a4
```

`2` is the version, then width x height. Before the `>`, every kind of tile gets a key character. After it, each key is followed by how many of that tile come in a row, column by column from the top left.

**Layers** are for when the letters run out. `@1a` is key `a` of layer 1, and has nothing to do with plain `a`. The `@1` counts for that one key only, so `@1a2b1` is two of layer 1's `a` and one of layer 0's `b`. Saving fills 50 letters per layer and adds as many layers as it needs, with the most used kinds in layer 0 to keep the file short.

**Marks** come at the very end, counted from the top left corner: `|door:36,20|mirage:48,7,3,5` is a door, and an area 3 wide and 5 high. A number at the end of a note gives an order: `light 1`, `light 2`.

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

**Marks:**

| Note | Means |
|---|---|
| `door` | A door stands on this block |
| `chest` | A chest stands on it |
| `pack` | A pack appears on it (needs 5 blocks of room, 3 high) |
| `mirage`, with a size | Stone that may be a mirage. Whatever you build there is replaced by it |
| `pedestal` | A reward pedestal (only `Arena`, three of them) |
| `arrive` | The block you arrive on (only `Entrance`) |

Use sandstone brick around a `mirage`, or it will stand out. A note nobody knows is reported in the log. `Floor`, `Treasury` and `Pack` rooms are sometimes mirrored left-right.

The first rooms were written by `tools/structures/mirage_hall.py`. Running it again overwrites them.

## Rooms of the other dimensions

Folders `Undercap`, `Belfry`, `DrownedChoir`, `EndlessArchive`, `Totality` and `BlankPage`. These rooms are closed: no openings, you leave through a door. **Every room needs `arrive`** (on the floor) **and a `door`**. If one is missing, the game puts it somewhere on the floor and says so in the log. `Entrance` has two doors, and the left one leads home. `Arena` has one, and three `pedestal`. `pack` works everywhere. A room may be up to 200 high. All six together may be up to 700 wide.

| Folder | Names (besides `Entrance`, `Pack`, `Arena`) | Marks |
|---|---|---|
| Undercap | `Climb`, `Gulf`, `Pods` | `cap`: an area 5x1. In `Pods`, `pod` in the air |
| Belfry | `March`, `Tower`, `Hush` | `bell` in the air (also in `Pack`). In `Hush`, `brazier`. In `Arena`, `slab`: an area that breaks |
| DrownedChoir | `Verse`, `Round`, `Undertow` | `shell`, 2 to 5. The arena needs 5 |
| EndlessArchive | `Plates`, `Gate`, `Pages` | `plate`. In `Gate`, `gate`: an area, opened by the plate with the same place in the row, 14 to 30 blocks from it. In `Pages`, `page` in the air |
| Totality | `Procession`, `Lamps`, `Crossing` | `lamp` (also in `Arena`). In the air, `light 1`, `light 2` and so on: in `Procession` the way of the light, in `Crossing` lights that take turns, at most 12 apart |
| BlankPage | `Survey`, `Seals`, `Drift` | In `Seals`, `seal` in the air: 3 of them are used |

`door`, `chest`, `brazier`, `shell`, `plate` and `lamp` go on the block they stand on. In `Survey` every `door` is a place where the door could be. In `Gulf` the low floor has to be exactly 6 below `arrive`.

They were written by `tools/structures/dimensions.py`. Running it again overwrites them.

## In code

```csharp
GenerationHelper.PlaceStructure("MirageHall/Doors1", new Rectangle(x, y, 0, 0), GenerateStyle.FlipHorizon);
```

The size only matters for files from before v0.34, which don't have their own.
