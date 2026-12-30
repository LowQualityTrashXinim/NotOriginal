using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;
using NotOriginal.Common.Structures;
using NotOriginal.Content.Tiles.MirageHall;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// The Mirage Matriarch's dimension. Its one rule is her own tell: only what is real casts a shadow. Doors, chests, floors and
	/// enemies all come with copies, and whoever has learned to look for the shadow on the way knows how to fight her.
	/// <para>An entrance, one hall of each kind in random order and her arena, side by side. The rooms are structure files,
	/// see docs/STRUCTURES.md for how to build more.</para>
	/// </summary>
	public class MirageHall : Dimension
	{
		public override int Width => 680;
		public override int Height => 240;
		public override List<GenPass> Tasks => new() { new Pass() };

		class Pass : GenPass
		{
			public Pass() : base("Mirage Hall", 1) { }

			protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
				progress.Message = ModContent.GetInstance<MirageHall>().DisplayName.Value;
				Main.worldSurface = 20;
				Main.rockLayer = 30;
				// Subworld Library seeds its dice with the world's seed, which would build the same halls every time.
				Build(new UnifiedRandom());
			}
		}

		const string Folder = "MirageHall/";
		const int FloorY = 150, Left = 60;
		public static readonly string[] Kinds = { "Doors", "Floor", "Treasury", "Pack", "Wall" };

		public static readonly List<Hall> Halls = new();
		public static readonly List<Thing> Things = new();
		public static readonly List<Stretch> Stretches = new();

		public static ushort Real => (ushort)ModContent.TileType<HallStone>();
		public static ushort False => (ushort)ModContent.TileType<MirageStone>();

		public static void Build(UnifiedRandom rand) {
			Halls.Clear();
			Things.Clear();
			Stretches.Clear();
			for (int x = 0; x < Main.maxTilesX; x++) {
				for (int y = 0; y < Main.maxTilesY; y++) {
					Tile t = Main.tile[x, y];
					t.HasTile = true;
					t.TileType = TileID.SandstoneBrick;
					t.WallType = WallID.SandstoneBrick;
				}
			}
			int at = Left;
			Place("Entrance", ref at, rand);
			foreach (string kind in Kinds.OrderBy(_ => rand.Next())) Place(kind, ref at, rand);
			Place("Arena", ref at, rand);
		}

		/// <summary>Any file whose name starts with the kind will do, so new ones join in by themselves.</summary>
		static void Place(string kind, ref int x, UnifiedRandom rand) {
			List<Structure_XinimVer> rooms = ModContent.GetInstance<StructureSystem>().list_Structure.Where(s => s.Get_FilePath.StartsWith(Folder + kind) && s.Width > 0).ToList();
			if (rooms.Count == 0) return;
			Structure_XinimVer room = rooms[rand.Next(rooms.Count)];
			// These three work the same from either side.
			bool flip = kind is "Floor" or "Treasury" or "Pack" && rand.NextBool();
			int w = room.Width, h = room.Height, opening = OpeningFloor(room, 0);
			if (opening < 0) opening = OpeningFloor(room, w - 1);
			Hall hall = new() { Kind = kind, Area = new Rectangle(x, FloorY - opening, w, h), Enter = new Point(x + 2, FloorY) };
			GenerationHelper.PlaceStructure(room.Get_FilePath, hall.Area, flip ? GenerateStyle.FlipHorizon : GenerateStyle.None);
			Halls.Add(hall);
			ReadMarkers(hall, rand);
			if (kind is "Doors" or "Treasury" or "Pack") Gate(hall, true);
			x += w;
		}

		/// <summary>The row under the opening in this column, or -1 if it is closed.</summary>
		static int OpeningFloor(Structure_XinimVer room, int column) {
			for (int y = room.Height - 1; y >= 0; y--) if (room.Get_CurrentTileData(column * room.Height + y).Tile_Air) return y + 1;
			return -1;
		}

		/// <summary>Gemspark blocks in a room file say what belongs there.</summary>
		static void ReadMarkers(Hall hall, UnifiedRandom rand) {
			Rectangle a = hall.Area;
			List<Thing> doors = new(), chests = new();
			List<Stretch> mine = new();
			for (int x = a.Left; x < a.Right; x++) {
				for (int y = a.Top; y < a.Bottom; y++) {
					Tile t = Main.tile[x, y];
					if (!t.HasTile) continue;
					Vector2 on = new(x * 16 + 8, y * 16);
					switch (t.TileType) {
						case TileID.SapphireGemspark: mine.Add(Fill(x, y, a)); continue;
						case TileID.RubyGemspark: doors.Add(new Thing { Kind = ThingKind.Door, Feet = on, Hall = hall }); break;
						case TileID.TopazGemspark: chests.Add(new Thing { Kind = ThingKind.Chest, Feet = on, Hall = hall }); break;
						case TileID.AmethystGemspark: hall.Packs.Add(new Point(x, y)); break;
						case TileID.EmeraldGemspark: Things.Add(new Thing { Kind = ThingKind.Pedestal, Feet = on, Hall = hall, Real = true, Hidden = true }); break;
						case TileID.DiamondGemspark:
							hall.Enter = new Point(x, y);
							Main.spawnTileX = x;
							Main.spawnTileY = y;
							break;
						default: continue;
					}
					t.TileType = TileID.SandstoneBrick;
				}
			}
			if (hall.Kind == "Arena") foreach (Thing d in doors) (d.Real, d.Hidden, d.Leaves) = (true, true, true);
			else if (doors.Count > 0) {
				Thing real = doors[rand.Next(doors.Count)];
				real.Real = true;
				real.Leaves = hall.Kind == "Entrance";
			}
			if (chests.Count > 0) chests[rand.Next(chests.Count)].Real = true;
			Things.AddRange(doors);
			Things.AddRange(chests);

			mine = mine.OrderBy(s => s.Tiles.Left).ToList();
			if (hall.Kind == "Wall" && mine.Count > 0) mine[rand.Next(mine.Count)].Real = false;
			if (hall.Kind == "Floor" && mine.Count > 0) {
				// Never two in a row, so whoever sees them can always jump.
				int first = rand.Next(2);
				for (int i = first; i < mine.Count; i++) {
					if ((i == first || rand.NextBool(3, 5)) && (i == 0 || mine[i - 1].Real)) mine[i].Real = false;
				}
			}
			foreach (Stretch s in mine) s.Set(s.Real);
			Stretches.AddRange(mine);
			hall.Stretches = mine;
		}

		/// <summary>A block of touching sapphire: a stretch of floor, a platform or a plug in a tunnel. Taken as a rectangle.</summary>
		static Stretch Fill(int x, int y, Rectangle area) {
			int w = 1, h = 1;
			bool Sapphire(int i, int j) => area.Contains(i, j) && Main.tile[i, j].HasTile && Main.tile[i, j].TileType == TileID.SapphireGemspark;
			while (Sapphire(x + w, y)) w++;
			while (Sapphire(x, y + h)) h++;
			Stretch s = new() { Tiles = new Rectangle(x, y, w, h) };
			s.Set(true);
			return s;
		}

		/// <summary>Closes or opens the way out of a hall, on its right side.</summary>
		public static void Gate(Hall hall, bool closed) {
			Rectangle a = hall.Area;
			for (int x = a.Right - 3; x < a.Right - 1; x++) {
				for (int y = FloorY - 5; y < FloorY; y++) {
					Tile t = Main.tile[x, y];
					t.HasTile = closed;
					if (closed) t.TileType = TileID.GoldBrick;
					if (!WorldGen.generatingWorld) WorldGen.SquareTileFrame(x, y);
				}
			}
		}
	}

	public class Hall
	{
		public string Kind;
		public Rectangle Area;
		/// <summary>The floor block you stand on when you come in.</summary>
		public Point Enter;
		public List<Point> Packs = new();
		public List<Stretch> Stretches = new();
		public bool Entered, Solved;
		/// <summary>The real enemies of its packs.</summary>
		public List<int> Leaders = new();
	}

	public enum ThingKind { Door, Chest, Pedestal }

	/// <summary>Something that stands in a hall and is used with Down.</summary>
	public class Thing
	{
		public ThingKind Kind;
		public Vector2 Feet;
		public Hall Hall;
		public bool Real, Hidden, Used;
		/// <summary>A door out of the dimension.</summary>
		public bool Leaves;
		/// <summary>What lies on a pedestal.</summary>
		public int Item;
	}

	/// <summary>Stone that may not be there: HallStone holds you, MirageStone doesn't, and they look the same.</summary>
	public class Stretch
	{
		public Rectangle Tiles;
		public bool Real = true;
		/// <summary>What it will be after the arena's next change.</summary>
		public bool Next = true;

		public Rectangle World => new(Tiles.X * 16, Tiles.Y * 16, Tiles.Width * 16, Tiles.Height * 16);

		public void Set(bool real) {
			Real = real;
			for (int x = Tiles.Left; x < Tiles.Right; x++) {
				for (int y = Tiles.Top; y < Tiles.Bottom; y++) {
					Tile t = Main.tile[x, y];
					t.HasTile = true;
					t.TileType = real ? MirageHall.Real : MirageHall.False;
				}
			}
		}
	}
}
