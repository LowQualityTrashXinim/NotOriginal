using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// One abandoned structure per gate boss, generated with the world, holding that boss's summon item and the
	/// materials for a second one, or the way into its dimension and the materials for a summon item. Pre-Hardmode bosses get an open chest where they're summoned. Hardmode bosses get a
	/// Sealed Reliquary on the surface that can't be opened or broken until Hardmode starts; then it becomes a chest.
	/// </summary>
	public class AbandonedStructures : ModSystem
	{
		/// <summary>Sealed reliquaries still waiting for Hardmode, with the key whose loot they hold.</summary>
		static readonly List<(Point16 pos, Key key)> sealedReliquaries = new List<(Point16, Key)>();
		/// <summary>Every structure's chest cell and boss, for the map icons.</summary>
		public static readonly List<(Point16 pos, Key key)> structures = new List<(Point16, Key)>();

		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
			if (Roguelike.RunSystem.CreateNext) return; // roguelike worlds have no abandoned structures
			int i = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
			tasks.Insert(i >= 0 ? i : tasks.Count, new PassLegacy("Land of Original: Abandoned Structures", Generate));
		}

		public override void ClearWorld() {
			sealedReliquaries.Clear();
			structures.Clear();
		}

		void Generate(GenerationProgress progress, GameConfiguration config) {
			progress.Message = Language.GetTextValue("Mods.NotOriginal.Progression.WorldGen");
			sealedReliquaries.Clear();
			structures.Clear();
			// The first boss's shrine sits within walking distance of spawn; anywhere else only if there's no room there.
			if (!Stages(Key.Rootwarden, (stage, mid) => Surface(Key.Rootwarden, StructureBlueprints.Rootwarden, 12, stage, mid, nearSpawn: true), quiet: true)) {
				Stages(Key.Rootwarden, (stage, mid) => Surface(Key.Rootwarden, StructureBlueprints.Rootwarden, 12, stage, mid));
			}
			Stages(Key.Lanternkeeper, (stage, mid) => Surface(Key.Lanternkeeper, StructureBlueprints.Lanternkeeper, 0, stage, mid));
			Stages(Key.Matriarch, (stage, mid) => Surface(Key.Matriarch, StructureBlueprints.Matriarch, 1, stage, mid));
			// Burrowmother's warren is dug straight under spawn, low in the underground layer, with tunnels into the caverns.
			if (!Try(Key.Burrowmother, () => Warren(Key.Burrowmother, StructureBlueprints.Burrowmother, 0, force: false), quiet: true)) {
				Try(Key.Burrowmother, () => Warren(Key.Burrowmother, StructureBlueprints.Burrowmother, 0, force: true));
			}
			Mushroom(Key.Gloomcap, StructureBlueprints.Gloomcap, 0);
			Stages(Key.Refractor, (stage, mid) => Surface(Key.Refractor, StructureBlueprints.Refractor, -1, stage, mid));
			Stages(Key.Mirrin, (stage, mid) => Surface(Key.Mirrin, StructureBlueprints.Mirrin, -1, stage, mid));
			Stages(Key.Rimeheart, (stage, mid) => Surface(Key.Rimeheart, StructureBlueprints.Rimeheart, -1, stage, mid));
			Stages(Key.Heartbloom, (stage, mid) => Surface(Key.Heartbloom, StructureBlueprints.Heartbloom, -1, stage, mid));
			if (!Try(Key.Herald, () => SkyIsland(Key.Herald, StructureBlueprints.Herald, -1, relaxed: false), quiet: true)) {
				Try(Key.Herald, () => SkyIsland(Key.Herald, StructureBlueprints.Herald, -1, relaxed: true));
			}
		}

		bool Try(Key key, Func<bool> build, bool quiet = false) {
			for (int attempt = 0; attempt < 3000; attempt++) {
				if (build()) {
					return true;
				}
			}
			if (!quiet) {
				Mod.Logger.Warn($"No room found for the {key} structure in this world.");
			}
			return false;
		}

		/// <summary>
		/// Keeps trying until a structure fits, loosening the rules as it goes: random spots with strict rules, then random
		/// spots that may clear trees and rubble and accept rougher ground, then looser still, and finally every column of
		/// the world in turn, the second time over ponds too. Only if all of that fails is the structure left out (and the
		/// log says so).
		/// </summary>
		/// <param name="build">Takes the stage (0 to 4) and, on the last two, the column to try (-1 = pick at random).</param>
		bool Stages(Key key, Func<int, int, bool> build, bool quiet = false) {
			int[] attempts = { 1500, 2500, 4000 };
			for (int stage = 0; stage < attempts.Length; stage++) {
				for (int n = 0; n < attempts[stage]; n++) {
					if (build(stage, -1)) {
						return true;
					}
				}
			}
			int start = WorldGen.genRand.Next(160, Main.maxTilesX - 160);
			for (int stage = 3; stage <= 4; stage++) {
				for (int k = 0; k < Main.maxTilesX - 320; k++) {
					int mid = 160 + (start - 160 + k) % (Main.maxTilesX - 320);
					if (build(stage, mid)) {
						return true;
					}
				}
			}
			if (!quiet) {
				Mod.Logger.Warn($"No room found for the {key} structure in this world, even with the loosest rules.");
			}
			return false;
		}

		// ------------------------------------------------------------------ placing a blueprint

		/// <summary>
		/// The ground's surface in a column, or -1 if it's under water. Floating islands are skipped: a solid layer with
		/// a long drop of open air under it isn't the ground.
		/// </summary>
		/// <param name="wet">Look through water, at the bottom of a pond.</param>
		static int SurfaceY(int x, bool wet = false) {
			int y = 40;
			while (y < Main.worldSurface + 40) {
				Tile t = Main.tile[x, y];
				if (t.LiquidAmount > 0 && !wet) {
					return -1;
				}
				if (t.HasTile && Main.tileSolid[t.TileType] && !Main.tileSolidTop[t.TileType]) {
					int below = y + 1;
					while (below < y + 60 && Main.tile[x, below].HasTile) {
						below++;
					}
					int air = 0;
					while (air < 12 && !Main.tile[x, below + air].HasTile && Main.tile[x, below + air].LiquidAmount == 0) {
						air++;
					}
					// Only high up: a thin crust over a cave lower down is still the ground.
					if (air < 12 || below >= y + 60 || y > Main.worldSurface * 0.5) {
						return y;
					}
					y = below + air;
					continue;
				}
				y++;
			}
			return -1;
		}

		static bool Natural(ushort type) => type == TileID.Dirt || type == TileID.Stone || type == TileID.Grass || type == TileID.Sand
			|| type == TileID.Mud || type == TileID.JungleGrass || type == TileID.SnowBlock || type == TileID.IceBlock || type == TileID.ClayBlock
			|| type == TileID.HardenedSand || type == TileID.Sandstone || type == TileID.Copper || type == TileID.Tin || type == TileID.Iron
			|| type == TileID.Lead || type == TileID.Silver || type == TileID.Tungsten || type == TileID.Gold || type == TileID.Platinum
			|| type == TileID.MushroomGrass || type == TileID.Silt || type == TileID.Slush || type == TileID.CorruptGrass
			|| type == TileID.CrimsonGrass || type == TileID.DesertFossil || TileID.Sets.Corrupt[type] || TileID.Sets.Crimson[type] || Main.tileCut[type];

		/// <summary>Trees, cacti and giant mushrooms: things an axe takes down.</summary>
		static bool Tree(ushort type) => Main.tileAxe[type];

		/// <summary>Things that only lie or hang around: rubble, fallen leaves, shells, drips. They used to count as an obstacle, which could rule out a whole desert.</summary>
		static bool Rubble(Tile t) => t.TileType is TileID.SmallPiles or TileID.LargePiles or TileID.PlantDetritus or TileID.BeachPiles or TileID.OasisPlants
			or TileID.Bamboo or TileID.Stalactite or TileID.DyePlants or TileID.WaterDrip or TileID.LavaDrip or TileID.HoneyDrip or TileID.SandDrip
			// Not a sword in its stone.
			|| t.TileType == TileID.LargePiles2 && t.TileFrameX / 54 != 17;

		/// <summary>True if every cell the layout touches can be replaced: natural ground, plants or air, no liquid, no built walls.</summary>
		static bool Clear(Blueprint bp, int left, int top, bool cutTrees = false, bool wet = false) {
			for (int y = 0; y < bp.Rows.Length; y++) {
				for (int x = 0; x < bp.Rows[y].Length; x++) {
					if (bp.Rows[y][x] == ' ') {
						continue;
					}
					int i = left + x, j = top + y;
					if (!WorldGen.InWorld(i, j, 20)) {
						return false;
					}
					Tile t = Main.tile[i, j];
					bool removable = !t.HasTile || Natural(t.TileType) || (cutTrees && (Tree(t.TileType) || Rubble(t)));
					if (!removable || (t.LiquidAmount > 0 && !wet) || Main.wallHouse[t.WallType]) {
						return false;
					}
				}
			}
			return true;
		}

		/// <summary>Removes every whole tree, cactus or heap of rubble that reaches into the layout, so no stump or floating top is left.</summary>
		static void CutTrees(Blueprint bp, int left, int top) {
			Stack<Point16> open = new Stack<Point16>();
			for (int y = 0; y < bp.Rows.Length; y++) {
				for (int x = 0; x < bp.Rows[y].Length; x++) {
					if (bp.Rows[y][x] != ' ' && Main.tile[left + x, top + y] is { HasTile: true } t && (Tree(t.TileType) || Rubble(t))) {
						open.Push(new Point16(left + x, top + y));
					}
				}
			}
			int budget = 4000;
			while (open.Count > 0 && budget-- > 0) {
				Point16 p = open.Pop();
				Tile t = Main.tile[p.X, p.Y];
				if (!t.HasTile || !(Tree(t.TileType) || Rubble(t))) {
					continue;
				}
				t.ClearTile();
				open.Push(new Point16(p.X + 1, p.Y));
				open.Push(new Point16(p.X - 1, p.Y));
				open.Push(new Point16(p.X, p.Y + 1));
				open.Push(new Point16(p.X, p.Y - 1));
			}
		}

		/// <summary>The surface tiles that count as this layout's biome.</summary>
		static bool GroundMatches(ushort ground, ushort type) => ground switch {
			TileID.Grass => type == TileID.Grass,
			TileID.Sand => type == TileID.Sand || type == TileID.HardenedSand || type == TileID.Sandstone,
			TileID.SnowBlock => type == TileID.SnowBlock || type == TileID.IceBlock,
			TileID.JungleGrass => type == TileID.JungleGrass || type == TileID.Mud,
			_ => type == ground
		};

		/// <summary>A real desert, not a beach: deserts have hardened sand and sandstone under the sand.</summary>
		static bool IsDesert(int x, int surface) {
			int count = 0;
			for (int dx = -12; dx <= 12; dx += 6) {
				for (int y = surface; y < surface + 90; y++) {
					ushort type = Main.tile[x + dx, y].TileType;
					if (Main.tile[x + dx, y].HasTile && (type == TileID.HardenedSand || type == TileID.Sandstone)) {
						count++;
					}
				}
			}
			return count >= 25;
		}

		/// <param name="stage">0 strict, 1 may cut trees and accept rougher ground, 2 looser still, 3 the final sweep, 4 again with ponds.</param>
		/// <param name="fixedMid">The column to try on the final sweep, or -1 for a random one.</param>
		/// <param name="nearSpawn">Place it 45 to 220 tiles to either side of the spawn point instead of anywhere.</param>
		bool Surface(Key key, Blueprint bp, int chestStyle, int stage, int fixedMid, bool nearSpawn = false) {
			int w = bp.Width;
			int tolerance = stage switch { 0 => 4, 1 => 6, 2 => 10, _ => 14 };
			bool cutTrees = stage >= 1, wet = stage >= 4;
			int mid = fixedMid >= 0 ? fixedMid
				: nearSpawn ? Main.spawnTileX + WorldGen.genRand.Next(45, 221) * (WorldGen.genRand.NextBool() ? 1 : -1)
				: WorldGen.genRand.Next(160 + w / 2, Main.maxTilesX - 160 - w / 2);
			if (nearSpawn && fixedMid >= 0 && Math.Abs(fixedMid - Main.spawnTileX) is < 45 or > 220) {
				return false;
			}
			int left = mid - w / 2;
			if (left < 160 || left + w > Main.maxTilesX - 160 || (!nearSpawn && Math.Abs(mid - Main.spawnTileX) < 80)) {
				return false;
			}
			int floor = SurfaceY(mid);
			if (floor < 0 || !GroundMatches(bp.Ground, Main.tile[mid, floor].TileType)) {
				return false;
			}
			if (bp.Ground == TileID.Sand && !IsDesert(mid, floor)) {
				return false;
			}
			// Mostly the right biome and fairly level ground under the whole floor row.
			int columns = 0, matching = 0;
			for (int x = 0; x < bp.Rows[bp.FloorRow].Length; x++) {
				if (bp.At(x, bp.FloorRow) == ' ') {
					continue;
				}
				int y = SurfaceY(left + x, wet);
				if (y < 0 || Math.Abs(y - floor) > tolerance) {
					return false;
				}
				columns++;
				if (GroundMatches(bp.Ground, Main.tile[left + x, y].TileType)) {
					matching++;
				}
			}
			if (matching * 10 < columns * (stage >= 2 ? 5 : 7)) {
				return false;
			}
			int top = floor - bp.FloorRow;
			if ((stage < 2 ? TooClose(mid, floor) : Overlaps(mid, floor, w)) || !Clear(bp, left, top, cutTrees, wet)) {
				return false;
			}
			if (cutTrees) {
				CutTrees(bp, left, top);
			}
			return Finish(key, bp.Build(left, floor), chestStyle);
		}

		/// <summary>True if another structure's chest is close enough that the two would run into each other.</summary>
		static bool Overlaps(int x, int y, int width) {
			foreach (var (pos, _) in structures) {
				if (Math.Abs(pos.X - x) < width + 10 && Math.Abs(pos.Y - y) < 30) {
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Gloomcap Sovereign's mushroom house, built into a glowing mushroom biome (wherever its mushroom grass is),
		/// trying spot after spot until one fits.
		/// </summary>
		bool Mushroom(Key key, Blueprint bp, int chestStyle) {
			// Search outward from the middle of the world, one column left then one column right, so the nearest
			// glowing mushroom biome on either side is found first. A strict pass, then a looser one.
			int w = bp.Width;
			bool anyGrass = false;
			for (int pass = 0; pass < 2; pass++) {
				bool loose = pass == 1;
				for (int d = 0; d < Main.maxTilesX / 2; d += 3) {
					int[] columns = d == 0 ? new[] { Main.spawnTileX } : new[] { Main.spawnTileX - d, Main.spawnTileX + d };
					foreach (int x in columns) {
						if (x < 200 + w || x > Main.maxTilesX - 200 - w) {
							continue;
						}
						for (int y = (int)Main.worldSurface; y < Main.maxTilesY - 220; y += 2) {
							if (!Main.tile[x, y].HasTile || Main.tile[x, y].TileType != TileID.MushroomGrass) {
								continue;
							}
							anyGrass = true;
							if (MushroomFits(bp, x, y, loose)) {
								int left = x - w / 2, floor = y - 1, top = floor - bp.FloorRow;
								CutTrees(bp, left, top);
								return Finish(key, bp.Build(left, floor), chestStyle);
							}
						}
					}
				}
			}
			Mod.Logger.Warn(anyGrass
				? $"No room found for the {key} structure in this world's mushroom biomes."
				: $"No glowing mushroom biome found for the {key} structure.");
			return false;
		}

		/// <summary>Whether the mushroom house fits with its floor just above the mushroom grass at (x, y).</summary>
		static bool MushroomFits(Blueprint bp, int x, int y, bool loose) {
			int w = bp.Width;
			int left = x - w / 2, floor = y - 1, top = floor - bp.FloorRow;
			// The floor must rest mostly on mushroom grass and mud, inside the biome.
			int ground = 0;
			for (int i = 0; i < w; i++) {
				Tile t = Main.tile[left + i, floor + 1];
				if (t.HasTile && (t.TileType == TileID.MushroomGrass || t.TileType == TileID.Mud)) {
					ground++;
				}
			}
			return ground * 10 >= w * (loose ? 4 : 7) && !Overlaps(x, floor, w) && Clear(bp, left, top, cutTrees: true);
		}

		/// <summary>Raises a new floating island of dirt, grass and cloud high above the surface and builds on top of it.</summary>
		/// <param name="relaxed">Allow a lower island and a smaller clear margin.</param>
		bool SkyIsland(Key key, Blueprint bp, int chestStyle, bool relaxed) {
			int w = bp.Width;
			int radius = w / 2 + 7;
			int cx = WorldGen.genRand.Next(250, Main.maxTilesX - 250);
			int floor = WorldGen.genRand.Next(Math.Max(60, (int)(Main.worldSurface * 0.15)), (int)(Main.worldSurface * (relaxed ? 0.4 : 0.35)));
			int depth = 12;
			int top = floor - bp.Rows.Length;
			// The whole box (island, structure and some margin) must be open sky, well clear of the ground and other islands.
			for (int x = cx - radius - 6; x <= cx + radius + 6; x++) {
				if (SurfaceY(x) is int ground && ground >= 0 && ground < floor + depth + (relaxed ? 15 : 30)) {
					return false;
				}
				for (int y = top - 8; y <= floor + depth + 8; y++) {
					if (!WorldGen.InWorld(x, y, 30) || Main.tile[x, y].HasTile || Main.tile[x, y].WallType != 0 || Main.tile[x, y].LiquidAmount > 0) {
						return false;
					}
				}
			}
			if (TooClose(cx, floor)) {
				return false;
			}
			for (int x = cx - radius; x <= cx + radius; x++) {
				double dx = (x - cx) / (double)radius;
				int d = (int)(depth * Math.Sqrt(Math.Max(0, 1 - dx * dx))) + WorldGen.genRand.Next(-1, 2);
				for (int y = floor; y <= floor + d; y++) {
					// Grass on top, dirt inside, a skin of cloud underneath and round the rim.
					ushort type = y == floor ? TileID.Grass : (y >= floor + d - 2 || Math.Abs(dx) > 0.9 ? TileID.Cloud : TileID.Dirt);
					WorldGen.PlaceTile(x, y, type, mute: true, forced: true);
					if (y > floor && type == TileID.Dirt) {
						WorldGen.PlaceWall(x, y, WallID.DirtUnsafe, mute: true);
					}
				}
			}
			// A few cloud puffs hanging off the underside.
			for (int n = 0; n < 4; n++) {
				int px = cx + WorldGen.genRand.Next(-radius + 4, radius - 4);
				int py = floor + depth - 1 + WorldGen.genRand.Next(0, 3);
				for (int x = px - 2; x <= px + 2; x++) {
					for (int y = py; y <= py + 1; y++) {
						if (!Main.tile[x, y].HasTile) {
							WorldGen.PlaceTile(x, y, TileID.Cloud, mute: true, forced: true);
						}
					}
				}
			}
			return Finish(key, bp.Build(cx - w / 2, floor), chestStyle);
		}

		/// <summary>
		/// Burrowmother's warren: the den sits under the spawn point near the bottom of the underground layer, and
		/// winding tunnels run out of it, sideways and down into the caverns, each ending in a small chamber with pots.
		/// </summary>
		/// <param name="force">Build even if something other than natural ground is in the way (the last resort).</param>
		bool Warren(Key key, Blueprint bp, int chestStyle, bool force) {
			int w = bp.Width;
			int left = Main.spawnTileX - w / 2 + WorldGen.genRand.Next(-15, 16);
			int floor = WorldGen.genRand.Next((int)Main.rockLayer - 25, (int)Main.rockLayer - 3);
			int top = floor - bp.Rows.Length;
			if (top < Main.worldSurface + 8 || (!force && !Clear(bp, left, floor - bp.FloorRow))) {
				return false;
			}
			if (!Finish(key, bp.Build(left, floor), chestStyle)) {
				return false;
			}
			int mid = floor - bp.FloorRow / 2;
			Tunnel(left + 1, mid, -1f, 0.25f);
			Tunnel(left + w - 2, mid, 1f, 0.25f);
			Tunnel(left + 8, floor - 1, -0.6f, 0.8f);
			Tunnel(left + w - 9, floor - 1, 0.6f, 0.8f);
			Tunnel(left + w / 2 + 12, floor - 1, 0.1f, 1f);
			return true;
		}

		/// <summary>Digs a winding 3–5 tile wide tunnel and ends it in a small chamber with pots and a torch.</summary>
		static void Tunnel(int x, int y, float dx, float dy) {
			Vector2 pos = new Vector2(x, y);
			Vector2 dir = Vector2.Normalize(new Vector2(dx, dy));
			int length = WorldGen.genRand.Next(50, 91);
			for (int step = 0; step < length; step++) {
				Carve((int)pos.X, (int)pos.Y, WorldGen.genRand.Next(1, 3));
				dir = Vector2.Normalize(dir.RotatedBy(WorldGen.genRand.NextFloat(-0.35f, 0.35f)) + new Vector2(0f, 0.04f));
				pos += dir;
				if (!WorldGen.InWorld((int)pos.X, (int)pos.Y, 40) || pos.Y > Main.rockLayer + 60) {
					break;
				}
			}
			Chamber((int)pos.X, (int)pos.Y);
		}

		static void Carve(int cx, int cy, int r) {
			for (int x = cx - r; x <= cx + r; x++) {
				for (int y = cy - r; y <= cy + r; y++) {
					if ((x - cx) * (x - cx) + (y - cy) * (y - cy) > r * r + 1 || !WorldGen.InWorld(x, y, 30)) {
						continue;
					}
					Tile t = Main.tile[x, y];
					if (t.HasTile && !Natural(t.TileType)) {
						continue;
					}
					WorldGen.KillTile(x, y, noItem: true);
					if (t.WallType == 0) {
						WorldGen.PlaceWall(x, y, WallID.DirtUnsafe, mute: true);
					}
				}
			}
		}

		static void Chamber(int cx, int cy) {
			for (int x = cx - 6; x <= cx + 6; x++) {
				for (int y = cy - 4; y <= cy + 2; y++) {
					float ex = (x - cx) / 6f, ey = (y - cy) / 4f;
					if (ex * ex + ey * ey <= 1f) {
						Carve(x, y, 0);
					}
				}
			}
			// Level floor under the middle, then pots on it and a torch on the wall.
			int floorY = cy + 3;
			for (int x = cx - 4; x <= cx + 4; x++) {
				if (!Main.tile[x, floorY].HasTile) {
					WorldGen.PlaceTile(x, floorY, TileID.Dirt, mute: true, forced: true);
				}
			}
			WorldGen.PlacePot(cx - 3, floorY - 1, TileID.Pots, WorldGen.genRand.Next(4));
			WorldGen.PlacePot(cx + 2, floorY - 1, TileID.Pots, WorldGen.genRand.Next(4));
			WorldGen.PlaceTile(cx, floorY - 3, TileID.Torches, mute: true);
		}

		/// <summary>Puts the chest (or a Sealed Reliquary for a Hardmode boss) at the layout's chest cell and records the structure.</summary>
		bool Finish(Key key, Point16 at, int chestStyle) {
			if (at.X < 0) {
				return false;
			}
			// The structure is already built at this point, so this always counts as done: returning false here would
			// make the caller build a second copy somewhere else.
			if (!PlaceContainer(at, chestStyle, key)) {
				// Something blocked the spot: empty the 2x2, give it a solid floor and try once more.
				for (int x = at.X; x < at.X + 2; x++) {
					for (int y = at.Y - 1; y <= at.Y; y++) {
						Main.tile[x, y].ClearTile();
					}
					Tile floor = Main.tile[x, at.Y + 1];
					if (!floor.HasTile || !Main.tileSolid[floor.TileType]) {
						floor.ClearTile();
						WorldGen.PlaceTile(x, at.Y + 1, TileID.Dirt, mute: true, forced: true);
					}
				}
				if (!PlaceContainer(at, chestStyle, key)) {
					Mod.Logger.Warn($"The {key} structure was built, but its chest couldn't be placed.");
				}
			}
			structures.Add((at, key));
			return true;
		}

		static bool PlaceContainer(Point16 at, int chestStyle, Key key) {
			if (chestStyle >= 0) {
				return PlaceChest(at.X, at.Y, chestStyle, key);
			}
			WorldGen.PlaceObject(at.X, at.Y, ModContent.TileType<SealedReliquary>(), mute: true);
			if (Main.tile[at.X, at.Y].TileType != ModContent.TileType<SealedReliquary>()) {
				return false;
			}
			sealedReliquaries.Add((at, key));
			return true;
		}

		// ------------------------------------------------------------------ chests and loot

		static bool TooClose(int x, int y) {
			for (int c = 0; c < Main.maxChests; c++) {
				Chest chest = Main.chest[c];
				if (chest != null && Math.Abs(chest.x - x) < 25 && Math.Abs(chest.y - y) < 20) {
					return true;
				}
			}
			foreach (var (pos, _) in structures) {
				if (Math.Abs(pos.X - x) < 60 && Math.Abs(pos.Y - y) < 60) {
					return true;
				}
			}
			return false;
		}

		static bool PlaceChest(int x, int y, int style, Key key) {
			int index = WorldGen.PlaceChest(x, y, TileID.Containers, false, style);
			if (index < 0) {
				return false;
			}
			Fill(Main.chest[index], key);
			return true;
		}

		/// <summary>The summon item or the way into the boss's dimension, the materials to craft a summon item, and a little help for the fight.</summary>
		static void Fill(Chest chest, Key key) {
			int slot = 0;
			void Put(int type, int stack = 1) {
				if (slot < Chest.maxItems) {
					chest.item[slot].SetDefaults(type);
					chest.item[slot].stack = stack;
					slot++;
				}
			}
			Put(ProgressionKeys.StructureItem(key));
			switch (key) {
				case Key.Rootwarden:
					Put(ModContent.ItemType<Rootknot>(), 2); Put(ItemID.Acorn, 5); Put(ItemID.LesserHealingPotion, 5); Put(ItemID.Daybloom, 2);
					break;
				case Key.Burrowmother:
					Put(ModContent.ItemType<BurrowTuft>(), 3); Put(ItemID.Worm, 2); Put(ItemID.MiningPotion, 2); Put(ItemID.Bomb, 8);
					break;
				case Key.Matriarch:
					Put(ItemID.AntlionMandible, 3); Put(ItemID.SandBlock, 25); Put(ItemID.LesserHealingPotion, 5); Put(ItemID.BuilderPotion, 2);
					break;
				case Key.Gloomcap:
					Put(ItemID.GlowingMushroom, 15); Put(ItemID.Lens, 2); Put(ItemID.LesserHealingPotion, 5); Put(ItemID.SpelunkerPotion, 2);
					break;
				case Key.Lanternkeeper:
					Put(ModContent.ItemType<WispCinder>(), 3); Put(ItemID.Glass, 5); Put(ItemID.Torch, 10); Put(ItemID.NightOwlPotion, 2);
					break;
				case Key.Refractor:
					Put(ModContent.ItemType<PrismMote>(), 3); Put(ItemID.PixieDust, 10); Put(ItemID.Glass, 10); Put(ItemID.GreaterHealingPotion, 5);
					break;
				case Key.Mirrin:
					Put(ModContent.ItemType<TarnishedCrest>(), 3); Put(ItemID.IronBar, 10); Put(ItemID.GreaterHealingPotion, 5); Put(ItemID.IronskinPotion, 2);
					break;
				case Key.Rimeheart:
					Put(ModContent.ItemType<RimeSplinter>(), 3); Put(ItemID.IceBlock, 30); Put(ItemID.GreaterHealingPotion, 5); Put(ItemID.WarmthPotion, 2);
					break;
				case Key.Heartbloom:
					Put(ModContent.ItemType<WitheredPetal>(), 3); Put(ItemID.GreaterHealingPotion, 5); Put(ItemID.RegenerationPotion, 2);
					break;
				case Key.Herald:
					Put(ModContent.ItemType<Starshard>(), 3); Put(ItemID.FallenStar, 15); Put(ItemID.GreaterHealingPotion, 5); Put(ItemID.GravitationPotion, 2);
					break;
			}
		}

		// ------------------------------------------------------------------ opening the reliquaries in Hardmode

		public override void PostUpdateWorld() {
			if (!Main.hardMode || sealedReliquaries.Count == 0 || Roguelike.RunSystem.Active) {
				return;
			}
			bool opened = false;
			foreach (var (pos, key) in sealedReliquaries) {
				Tile t = Main.tile[pos.X, pos.Y];
				if (!t.HasTile || t.TileType != ModContent.TileType<SealedReliquary>()) {
					continue;
				}
				// Find the reliquary's bottom-left tile from its frame, remove it and put a chest in its place.
				int left = pos.X - t.TileFrameX / 18 % 2;
				int bottom = pos.Y - t.TileFrameY / 18 % 2 + 1;
				for (int x = left; x < left + 2; x++) {
					for (int y = bottom - 1; y <= bottom; y++) {
						Main.tile[x, y].ClearTile();
					}
				}
				if (PlaceChest(left, bottom, 1, key)) {
					opened = true;
				}
				if (Main.netMode == NetmodeID.Server) {
					NetMessage.SendTileSquare(-1, left, bottom - 1, 2, 2);
				}
			}
			sealedReliquaries.Clear();
			if (opened) {
				BossAnnouncements.Broadcast("Mods.NotOriginal.Progression.ReliquariesOpen", BossAnnouncements.Color);
			}
		}

		public override void SaveWorldData(TagCompound tag) {
			List<TagCompound> list = new List<TagCompound>();
			foreach (var (pos, key) in sealedReliquaries) {
				list.Add(new TagCompound { ["x"] = pos.X, ["y"] = pos.Y, ["key"] = key.ToString() });
			}
			tag["reliquaries"] = list;
			List<TagCompound> all = new List<TagCompound>();
			foreach (var (pos, key) in structures) {
				all.Add(new TagCompound { ["x"] = pos.X, ["y"] = pos.Y, ["key"] = key.ToString() });
			}
			tag["structures"] = all;
		}

		public override void LoadWorldData(TagCompound tag) {
			sealedReliquaries.Clear();
			foreach (TagCompound t in tag.GetList<TagCompound>("reliquaries")) {
				if (Enum.TryParse(t.GetString("key"), out Key key)) {
					sealedReliquaries.Add((new Point16(t.GetShort("x"), t.GetShort("y")), key));
				}
			}
			structures.Clear();
			foreach (TagCompound t in tag.GetList<TagCompound>("structures")) {
				if (Enum.TryParse(t.GetString("key"), out Key key)) {
					structures.Add((new Point16(t.GetShort("x"), t.GetShort("y")), key));
				}
			}
			foreach (var (pos, key) in structures) {
				RefreshChest(pos, key);
			}
		}

		/// <summary>Worlds from before a boss got its dimension: its chest swaps the summon item for the entrance, unless someone has been in it.</summary>
		static void RefreshChest(Point16 pos, Key key) {
			int entrance = ProgressionKeys.EntranceItem(key), summon = ProgressionKeys.SummonItem(key);
			if (entrance <= 0) {
				return;
			}
			// pos is the chest's bottom left tile, the chest itself counts from the top.
			int index = Chest.FindChest(pos.X, pos.Y - 1);
			if (index < 0) {
				return;
			}
			Item first = Main.chest[index].item[0], second = Main.chest[index].item[1];
			if (first.type == summon && first.stack == 1 && !second.IsAir) {
				first.SetDefaults(entrance);
			}
		}

		public override void NetSend(BinaryWriter writer) {
			writer.Write((byte)structures.Count);
			foreach (var (pos, key) in structures) {
				writer.Write(pos.X);
				writer.Write(pos.Y);
				writer.Write((byte)key);
			}
		}

		public override void NetReceive(BinaryReader reader) {
			structures.Clear();
			int n = reader.ReadByte();
			for (int i = 0; i < n; i++) {
				structures.Add((new Point16(reader.ReadInt16(), reader.ReadInt16()), (Key)reader.ReadByte()));
			}
		}
	}
}
