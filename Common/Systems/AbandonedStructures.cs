using System;
using System.Collections.Generic;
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

		enum Ground { Forest, Desert, Snow, Jungle }

		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
			int i = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
			tasks.Insert(i >= 0 ? i : tasks.Count, new PassLegacy("Land of Original: Abandoned Structures", Generate));
		}

		public override void ClearWorld() => sealedReliquaries.Clear();

		void Generate(GenerationProgress progress, GameConfiguration config) {
			progress.Message = Language.GetTextValue("Mods.NotOriginal.Progression.WorldGen");
			sealedReliquaries.Clear();
			Try(Key.Rootwarden, () => Surface(Key.Rootwarden, Ground.Forest, TileID.LivingWood, WallID.LivingWoodUnsafe, 12));
			Try(Key.Lanternkeeper, () => Surface(Key.Lanternkeeper, Ground.Forest, TileID.GrayBrick, WallID.GrayBrick, 0, graves: true));
			Try(Key.Matriarch, () => Surface(Key.Matriarch, Ground.Desert, TileID.SandstoneBrick, WallID.SandstoneBrick, 1));
			Try(Key.Burrowmother, () => Burrow());
			Try(Key.Refractor, () => Surface(Key.Refractor, Ground.Forest, TileID.Marble, WallID.MarbleBlock, -1));
			Try(Key.Mirrin, () => Surface(Key.Mirrin, Ground.Forest, TileID.StoneSlab, WallID.StoneSlab, -1));
			Try(Key.Rimeheart, () => Surface(Key.Rimeheart, Ground.Snow, TileID.IceBrick, WallID.IceBrick, -1));
			Try(Key.Heartbloom, () => Surface(Key.Heartbloom, Ground.Jungle, TileID.RichMahogany, WallID.RichMaogany, -1));
			Try(Key.Herald, () => Surface(Key.Herald, Ground.Forest, TileID.Sunplate, WallID.DiscWall, -1));
		}

		void Try(Key key, Func<bool> build) {
			for (int attempt = 0; attempt < 400; attempt++) {
				if (build()) {
					return;
				}
			}
			Mod.Logger.Warn($"No room found for the {key} structure in this world.");
		}

		// ------------------------------------------------------------------ surface structures

		static ushort GroundTile(Ground g) => g switch {
			Ground.Desert => TileID.Sand,
			Ground.Snow => TileID.SnowBlock,
			Ground.Jungle => TileID.JungleGrass,
			_ => TileID.Grass
		};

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

		/// <summary>A small ruined shrine: floor, two pillars, a broken roof and back wall, a chest or reliquary inside.</summary>
		bool Surface(Key key, Ground ground, ushort block, ushort wall, int chestStyle, bool graves = false) {
			const int W = 11, H = 6;
			int x0 = WorldGen.genRand.Next(150, Main.maxTilesX - 150 - W);
			if (Math.Abs(x0 + W / 2 - Main.spawnTileX) < 70) {
				return false;
			}
			int floor = SurfaceY(x0 + W / 2);
			if (floor < 0 || Main.tile[x0 + W / 2, floor].TileType != GroundTile(ground)) {
				return false;
			}
			for (int x = x0; x < x0 + W; x++) {
				int y = SurfaceY(x);
				if (y < 0 || Math.Abs(y - floor) > 3) {
					return false;
				}
			}
			// The space above has to be open (grass and plants are fine), so nothing gets cut in half.
			for (int x = x0 - 1; x <= x0 + W; x++) {
				for (int y = floor - H - 1; y < floor; y++) {
					Tile t = Main.tile[x, y];
					if ((t.HasTile && !Main.tileCut[t.TileType] && t.TileType != GroundTile(ground) && t.TileType != TileID.Dirt
						&& t.TileType != TileID.Sand && t.TileType != TileID.Mud) || t.LiquidAmount > 0) {
						return false;
					}
				}
			}
			if (TooClose(x0, floor)) {
				return false;
			}

			// Clear, then lay the floor and fill under it so it doesn't float.
			for (int x = x0; x < x0 + W; x++) {
				for (int y = floor - H; y < floor; y++) {
					WorldGen.KillTile(x, y, noItem: true);
					WorldGen.KillWall(x, y);
				}
				WorldGen.KillTile(x, floor, noItem: true);
				WorldGen.PlaceTile(x, floor, block, mute: true, forced: true);
				for (int y = floor + 1; y < floor + 8 && !Main.tile[x, y].HasTile; y++) {
					WorldGen.PlaceTile(x, y, TileID.Dirt, mute: true, forced: true);
				}
			}
			for (int y = floor - 4; y < floor; y++) {
				WorldGen.PlaceTile(x0, y, block, mute: true, forced: true);
				WorldGen.PlaceTile(x0 + W - 1, y, block, mute: true, forced: true);
			}
			for (int x = x0; x < x0 + W; x++) {
				if (WorldGen.genRand.NextBool(4) && x != x0 && x != x0 + W - 1) {
					continue; // fallen-in roof
				}
				WorldGen.PlaceTile(x, floor - 5, block, mute: true, forced: true);
			}
			for (int x = x0 + 1; x < x0 + W - 1; x++) {
				for (int y = floor - 4; y < floor; y++) {
					if (!WorldGen.genRand.NextBool(3)) {
						WorldGen.PlaceWall(x, y, wall, mute: true);
					}
				}
			}
			int cx = x0 + W / 2 - 1;
			if (graves) {
				WorldGen.PlaceObject(x0 + 2, floor - 1, TileID.Tombstones, mute: true, style: 0);
				WorldGen.PlaceObject(x0 + W - 4, floor - 1, TileID.Tombstones, mute: true, style: 1);
			}
			if (chestStyle >= 0) {
				return PlaceChest(cx, floor - 1, chestStyle, key);
			}
			WorldGen.PlaceObject(cx, floor - 1, ModContent.TileType<SealedReliquary>(), mute: true);
			if (Main.tile[cx, floor - 1].TileType != ModContent.TileType<SealedReliquary>()) {
				return false;
			}
			sealedReliquaries.Add((new Point16(cx, floor - 1), key));
			return true;
		}

		// ------------------------------------------------------------------ Burrowmother's collapsed burrow

		bool Burrow() {
			const int W = 16, H = 7;
			int x0 = WorldGen.genRand.Next(200, Main.maxTilesX - 200 - W);
			int top = WorldGen.genRand.Next((int)Main.worldSurface + 25, (int)Main.rockLayer - H - 5);
			if (TooClose(x0, top)) {
				return false;
			}
			// Mostly plain dirt and stone, away from the Dungeon, the Jungle, evil biomes and other structures.
			int solid = 0;
			for (int x = x0 - 2; x < x0 + W + 2; x++) {
				for (int y = top - 2; y < top + H + 2; y++) {
					Tile t = Main.tile[x, y];
					if (Main.wallHouse[t.WallType] || t.LiquidAmount > 0) {
						return false;
					}
					if (t.HasTile) {
						if (t.TileType != TileID.Dirt && t.TileType != TileID.Stone && t.TileType != TileID.ClayBlock
							&& t.TileType != TileID.Copper && t.TileType != TileID.Tin && t.TileType != TileID.Iron && t.TileType != TileID.Lead) {
							return false;
						}
						solid++;
					}
				}
			}
			if (solid < (W + 4) * (H + 4) * 3 / 4) {
				return false;
			}
			// Carve a flat-bottomed oval room.
			int floor = top + H - 1;
			for (int x = x0; x < x0 + W; x++) {
				double dx = (x - (x0 + W / 2.0)) / (W / 2.0);
				int height = (int)(H * Math.Sqrt(Math.Max(0, 1 - dx * dx))) + 1;
				for (int y = floor - height; y < floor; y++) {
					WorldGen.KillTile(x, y, noItem: true);
					WorldGen.PlaceWall(x, y, WallID.DirtUnsafe, mute: true);
				}
				if (!Main.tile[x, floor].HasTile) {
					WorldGen.PlaceTile(x, floor, TileID.Dirt, mute: true, forced: true);
				}
			}
			// Old wooden supports.
			for (int bx = x0 + 3; bx < x0 + W - 3; bx += 5) {
				for (int y = floor - 1; y > floor - H && !Main.tile[bx, y].HasTile; y--) {
					WorldGen.PlaceTile(bx, y, TileID.WoodenBeam, mute: true, forced: true);
				}
			}
			return PlaceChest(x0 + W / 2 - 1, floor - 1, 0, Key.Burrowmother);
		}

		// ------------------------------------------------------------------ chests and loot

		static bool TooClose(int x, int y) {
			for (int c = 0; c < Main.maxChests; c++) {
				Chest chest = Main.chest[c];
				if (chest != null && Math.Abs(chest.x - x) < 25 && Math.Abs(chest.y - y) < 20) {
					return true;
				}
			}
			foreach (var (pos, _) in sealedReliquaries) {
				if (Math.Abs(pos.X - x) < 60) {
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
		}

		public override void LoadWorldData(TagCompound tag) {
			sealedReliquaries.Clear();
			foreach (TagCompound t in tag.GetList<TagCompound>("reliquaries")) {
				if (Enum.TryParse(t.GetString("key"), out Key key)) {
					sealedReliquaries.Add((new Point16(t.GetShort("x"), t.GetShort("y")), key));
				}
			}
		}
	}
}
