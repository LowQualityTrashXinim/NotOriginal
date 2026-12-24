using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.GameContent.Generation;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;
using NotOriginal.Content.Items.Relics;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Eight Relic shrines per world, one for each Relic weapon, deep in the caverns and spread across the map. Each is a
	/// small sealed room with a chest holding the weapon and a Relic Altar (where trophies are installed). Worlds made
	/// before the shrines existed get them the first time they are loaded.
	/// </summary>
	public class RelicShrines : ModSystem
	{
		static bool placed, placedSecond;

		struct Style
		{
			public ushort Block;
			public ushort Wall;
			public int Weapon;
			public int Torch;
		}

		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
			if (Roguelike.RunSystem.CreateNext) return; // roguelike worlds have no shrines
			int i = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
			tasks.Insert(i >= 0 ? i : tasks.Count, new PassLegacy("Land of Original: Relic Shrines", (progress, config) => {
				progress.Message = "Hiding the Relics";
				BuildAll(false);
				BuildSecond(false);
			}));
		}

		public override void ClearWorld() => placed = placedSecond = false;

		public override void SaveWorldData(TagCompound tag) {
			tag["relicShrines"] = placed;
			tag["relicShrines2"] = placedSecond;
		}

		public override void LoadWorldData(TagCompound tag) {
			placed = tag.GetBool("relicShrines");
			placedSecond = tag.GetBool("relicShrines2");
		}

		public override void PostUpdateWorld() {
			// Older worlds: build the shrines once, on the first tick after loading.
			if (!placed && !Roguelike.RunSystem.Active && Main.netMode != NetmodeID.MultiplayerClient) {
				BuildAll(true);
			}
			if (!placedSecond && !Roguelike.RunSystem.Active && Main.netMode != NetmodeID.MultiplayerClient) {
				BuildSecond(true);
			}
		}

		static Style[] Styles => new[] {
			new Style { Block = TileID.GrayBrick, Wall = WallID.GrayBrick, Weapon = ModContent.ItemType<OathboundBlade>(), Torch = 0 },
			new Style { Block = TileID.LivingWood, Wall = WallID.LivingWood, Weapon = ModContent.ItemType<HorizonBow>(), Torch = 3 },
			new Style { Block = TileID.PearlstoneBrick, Wall = WallID.PearlstoneBrick, Weapon = ModContent.ItemType<FirstCodex>(), Torch = 9 },
			new Style { Block = TileID.GoldBrick, Wall = WallID.GoldBrick, Weapon = ModContent.ItemType<ShrineBell>(), Torch = 8 },
		};

		/// <summary>The second set of relics (v0.22).</summary>
		static Style[] SecondStyles => new[] {
			new Style { Block = TileID.CobaltBrick, Wall = WallID.CobaltBrick, Weapon = ModContent.ItemType<SkyrendHalberd>(), Torch = 9 },
			new Style { Block = TileID.CopperBrick, Wall = WallID.CopperBrick, Weapon = ModContent.ItemType<ThunderclapRevolver>(), Torch = 0 },
			new Style { Block = TileID.SnowBrick, Wall = WallID.SnowBrick, Weapon = ModContent.ItemType<AuroraScepter>(), Torch = 9 },
			new Style { Block = TileID.SandstoneBrick, Wall = WallID.SandstoneBrick, Weapon = ModContent.ItemType<VerdictLash>(), Torch = 8 },
		};

		static void BuildSecond(bool live) {
			placedSecond = true;
			Build(SecondStyles, live);
		}

		static void BuildAll(bool live) {
			placed = true;
			Build(Styles, live);
		}

		static void Build(Style[] styles, bool live) {
			int[] order = { 0, 1, 2, 3 };
			// Shuffle which band of the world gets which shrine.
			for (int i = 3; i > 0; i--) {
				int j = WorldGen.genRand.Next(i + 1);
				(order[i], order[j]) = (order[j], order[i]);
			}
			int left = 250, right = Main.maxTilesX - 250, band = (right - left) / 4;
			for (int b = 0; b < 4; b++) {
				Style s = styles[order[b]];
				bool done = false;
				for (int attempt = 0; attempt < 800 && !done; attempt++) {
					int x = WorldGen.genRand.Next(left + b * band + 20, left + (b + 1) * band - 40);
					int y = WorldGen.genRand.Next((int)Main.rockLayer + 30, Main.maxTilesY - 260);
					done = TryBuild(x, y, s, live, attempt > 600);
				}
				if (!done) ModContent.GetInstance<NotOriginal>().Logger.Warn("No room found for a Relic shrine.");
			}
		}

		const int W = 19, H = 11;

		static bool TryBuild(int x0, int y0, Style s, bool live, bool relaxed) {
			for (int x = x0 - 2; x < x0 + W + 2; x++) {
				for (int y = y0 - 2; y < y0 + H + 2; y++) {
					if (!WorldGen.InWorld(x, y, 10)) return false;
					Tile t = Main.tile[x, y];
					if (t.HasTile && (Main.tileDungeon[t.TileType] || t.TileType == TileID.LihzahrdBrick || Main.tileContainer[t.TileType] || TileID.Sets.BasicChest[t.TileType]
						|| !relaxed && (t.TileType == TileID.Hive || t.TileType == TileID.Crimstone || t.TileType == TileID.Ebonstone))) return false;
					if (t.WallType == WallID.LihzahrdBrickUnsafe || Main.wallDungeon[t.WallType]) return false;
				}
			}
			// Shell, room and walls.
			for (int x = x0; x < x0 + W; x++) {
				for (int y = y0; y < y0 + H; y++) {
					Tile t = Main.tile[x, y];
					bool shell = x == x0 || x == x0 + W - 1 || y <= y0 + 1 || y >= y0 + H - 2;
					t.LiquidAmount = 0;
					if (shell) {
						t.HasTile = true;
						t.TileType = s.Block;
						t.Slope = SlopeType.Solid;
						t.IsHalfBlock = false;
					}
					else {
						t.HasTile = false;
					}
					if (x > x0 && x < x0 + W - 1 && y > y0 && y < y0 + H - 1) t.WallType = s.Wall;
				}
			}
			int floor = y0 + H - 3; // last open row
			// Pillars.
			for (int y = y0 + 2; y <= floor; y++) {
				Pillar(x0 + 2, y, s);
				Pillar(x0 + W - 3, y, s);
			}
			// Altar on the left, chest on the right, torches between.
			WorldGen.PlaceTile(x0 + 6, floor, ModContent.TileType<RelicAltar>(), true, true);
			int chest = WorldGen.PlaceChest(x0 + 12, floor, TileID.Containers, false, 1);
			if (chest < 0) chest = WorldGen.PlaceChest(x0 + 12, floor, TileID.Containers, true, 1);
			if (chest >= 0) Fill(Main.chest[chest], s);
			WorldGen.PlaceTile(x0 + 4, floor - 2, TileID.Torches, true, true, -1, s.Torch);
			WorldGen.PlaceTile(x0 + W - 5, floor - 2, TileID.Torches, true, true, -1, s.Torch);
			WorldGen.PlaceTile(x0 + 9, y0 + 2, TileID.Chandeliers, true, true, -1, 2);
			if (live) {
				WorldGen.RangeFrame(x0 - 1, y0 - 1, x0 + W + 1, y0 + H + 1);
				if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, x0 - 1, y0 - 1, W + 2, H + 2);
			}
			return chest >= 0;
		}

		static void Pillar(int x, int y, Style s) {
			Tile t = Main.tile[x, y];
			t.HasTile = false;
			t.WallType = WallID.MarbleBlock;
		}

		static void Fill(Chest c, Style s) {
			int i = 0;
			c.item[i++].SetDefaults(s.Weapon);
			c.item[i].SetDefaults(ItemID.GoldCoin);
			c.item[i++].stack = WorldGen.genRand.Next(3, 8);
			c.item[i].SetDefaults(ItemID.LesserHealingPotion);
			c.item[i++].stack = WorldGen.genRand.Next(3, 6);
			c.item[i].SetDefaults(ModContent.ItemType<Content.Items.SpellCards.SpellCardPacket>());
			c.item[i++].stack = 1;
		}
	}
}
