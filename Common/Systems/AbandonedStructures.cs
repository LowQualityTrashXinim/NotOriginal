using System;
using System.Collections.Generic;
using System.IO;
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
	/// materials for a second one. Pre-Hardmode bosses get an open chest where they're summoned. Hardmode bosses get a
	/// Sealed Reliquary on the surface that can't be opened or broken until Hardmode starts; then it becomes a chest.
	/// </summary>
	public class AbandonedStructures : ModSystem
	{
		/// <summary>Sealed reliquaries still waiting for Hardmode, with the key whose loot they hold.</summary>
		static readonly List<(Point16 pos, Key key)> sealedReliquaries = new List<(Point16, Key)>();
		/// <summary>Every structure's chest cell and boss, for the map icons.</summary>
		public static readonly List<(Point16 pos, Key key)> structures = new List<(Point16, Key)>();

		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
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
			if (!Try(Key.Rootwarden, () => Surface(Key.Rootwarden, StructureBlueprints.Rootwarden, 12, nearSpawn: true), quiet: true)) {
				Try(Key.Rootwarden, () => Surface(Key.Rootwarden, StructureBlueprints.Rootwarden, 12));
			}
			Try(Key.Lanternkeeper, () => Surface(Key.Lanternkeeper, StructureBlueprints.Lanternkeeper, 0));
			Try(Key.Matriarch, () => Surface(Key.Matriarch, StructureBlueprints.Matriarch, 1));
			Try(Key.Burrowmother, () => Underground(Key.Burrowmother, StructureBlueprints.Burrowmother, 0));
			Try(Key.Refractor, () => Surface(Key.Refractor, StructureBlueprints.Refractor, -1));
			Try(Key.Mirrin, () => Surface(Key.Mirrin, StructureBlueprints.Mirrin, -1));
			Try(Key.Rimeheart, () => Surface(Key.Rimeheart, StructureBlueprints.Rimeheart, -1));
			Try(Key.Heartbloom, () => Surface(Key.Heartbloom, StructureBlueprints.Heartbloom, -1));
			Try(Key.Herald, () => SkyIsland(Key.Herald, StructureBlueprints.Herald, -1));
		}

		bool Try(Key key, Func<bool> build, bool quiet = false) {
			for (int attempt = 0; attempt < 1500; attempt++) {
				if (build()) {
					return true;
				}
			}
			if (!quiet) {
				Mod.Logger.Warn($"No room found for the {key} structure in this world.");
			}
			return false;
		}

		// ------------------------------------------------------------------ placing a blueprint

		static int SurfaceY(int x) {
			for (int y = 40; y < Main.worldSurface + 40; y++) {
				Tile t = Main.tile[x, y];
				if (t.HasTile && Main.tileSolid[t.TileType] && !Main.tileSolidTop[t.TileType]) {
					return y;
				}
				if (t.LiquidAmount > 0) {
					return -1;
				}
			}
			return -1;
		}

		static bool Natural(ushort type) => type == TileID.Dirt || type == TileID.Stone || type == TileID.Grass || type == TileID.Sand
			|| type == TileID.Mud || type == TileID.JungleGrass || type == TileID.SnowBlock || type == TileID.IceBlock || type == TileID.ClayBlock
			|| type == TileID.HardenedSand || type == TileID.Sandstone || type == TileID.Copper || type == TileID.Tin || type == TileID.Iron
			|| type == TileID.Lead || type == TileID.Silver || type == TileID.Tungsten || Main.tileCut[type];

		/// <summary>True if every cell the layout touches can be replaced: natural ground, plants or air, no liquid, no built walls.</summary>
		static bool Clear(Blueprint bp, int left, int top) {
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
					if ((t.HasTile && !Natural(t.TileType)) || t.LiquidAmount > 0 || Main.wallHouse[t.WallType]) {
						return false;
					}
				}
			}
			return true;
		}

		/// <param name="nearSpawn">Place it 45 to 220 tiles to either side of the spawn point instead of anywhere.</param>
		bool Surface(Key key, Blueprint bp, int chestStyle, bool nearSpawn = false) {
			int w = bp.Width;
			int mid = nearSpawn
				? Main.spawnTileX + WorldGen.genRand.Next(45, 221) * (WorldGen.genRand.NextBool() ? 1 : -1)
				: WorldGen.genRand.Next(160 + w / 2, Main.maxTilesX - 160 - w / 2);
			int left = mid - w / 2;
			if (left < 160 || left + w > Main.maxTilesX - 160 || (!nearSpawn && Math.Abs(mid - Main.spawnTileX) < 80)) {
				return false;
			}
			int floor = SurfaceY(mid);
			if (floor < 0 || Main.tile[mid, floor].TileType != bp.Ground) {
				return false;
			}
			// Fairly level ground under the whole floor row.
			for (int x = 0; x < bp.Rows[bp.FloorRow].Length; x++) {
				if (bp.At(x, bp.FloorRow) == ' ') {
					continue;
				}
				int y = SurfaceY(left + x);
				if (y < 0 || Math.Abs(y - floor) > 4) {
					return false;
				}
			}
			if (TooClose(mid, floor) || !Clear(bp, left, floor - bp.FloorRow)) {
				return false;
			}
			return Finish(key, bp.Build(left, floor), chestStyle);
		}

		/// <summary>Raises a new floating island of dirt, grass and cloud high above the surface and builds on top of it.</summary>
		bool SkyIsland(Key key, Blueprint bp, int chestStyle) {
			int w = bp.Width;
			int radius = w / 2 + 7;
			int cx = WorldGen.genRand.Next(250, Main.maxTilesX - 250);
			int floor = WorldGen.genRand.Next(Math.Max(60, (int)(Main.worldSurface * 0.15)), (int)(Main.worldSurface * 0.35));
			int depth = 12;
			int top = floor - bp.Rows.Length;
			// The whole box (island, structure and some margin) must be open sky, well clear of the ground and other islands.
			for (int x = cx - radius - 6; x <= cx + radius + 6; x++) {
				if (SurfaceY(x) is int ground && ground >= 0 && ground < floor + depth + 30) {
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

		bool Underground(Key key, Blueprint bp, int chestStyle) {
			int w = bp.Width;
			int left = WorldGen.genRand.Next(200, Main.maxTilesX - 200 - w);
			int floor = WorldGen.genRand.Next((int)Main.worldSurface + 30, (int)Main.rockLayer - 5);
			int top = floor - bp.FloorRow;
			if (TooClose(left + w / 2, floor) || !Clear(bp, left, top)) {
				return false;
			}
			// Mostly solid rock and dirt around it, so it reads as a dug-out den rather than part of a cave.
			int solid = 0, cells = 0;
			for (int x = -2; x < w + 2; x++) {
				for (int y = -2; y < bp.Rows.Length + 2; y++) {
					cells++;
					if (Main.tile[left + x, top + y].HasTile) {
						solid++;
					}
				}
			}
			if (solid < cells * 3 / 4) {
				return false;
			}
			return Finish(key, bp.Build(left, floor), chestStyle);
		}

		/// <summary>Puts the chest (or a Sealed Reliquary for a Hardmode boss) at the layout's chest cell and records the structure.</summary>
		bool Finish(Key key, Point16 at, int chestStyle) {
			if (at.X < 0) {
				return false;
			}
			if (chestStyle >= 0) {
				if (!PlaceChest(at.X, at.Y, chestStyle, key)) {
					return false;
				}
			}
			else {
				WorldGen.PlaceObject(at.X, at.Y, ModContent.TileType<SealedReliquary>(), mute: true);
				if (Main.tile[at.X, at.Y].TileType != ModContent.TileType<SealedReliquary>()) {
					return false;
				}
				sealedReliquaries.Add((at, key));
			}
			structures.Add((at, key));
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

		/// <summary>The summon item, the boss's summon material for a second one, and a little help for the fight.</summary>
		static void Fill(Chest chest, Key key) {
			int slot = 0;
			void Put(int type, int stack = 1) {
				if (slot < Chest.maxItems) {
					chest.item[slot].SetDefaults(type);
					chest.item[slot].stack = stack;
					slot++;
				}
			}
			Put(ProgressionKeys.SummonItem(key));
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
			if (!Main.hardMode || sealedReliquaries.Count == 0) {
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
