using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Utilities;

namespace NotOriginal.Common.Roguelike
{
	/// <summary>Where things ended up after generating a depth.</summary>
	public class DungeonLayout
	{
		public Rectangle Arena;
		public Rectangle Seal;
		public Point Spawn;
		public Point Shop;
		public readonly List<Point> Chests = new();
		/// <summary>Spawn and shop rooms: no enemy spawns while you stand in them.</summary>
		public readonly List<Rectangle> SafeRooms = new();
	}

	/// <summary>
	/// Builds one depth, Dead Cells style:
	/// <list type="number">
	/// <item>A concept graph on a grid of room cells: a main path of N rooms from the spawn room to the last room before the
	/// boss, then branches off the path that end in the shop (1) and the treasure rooms (exactly 3), plus a few extra
	/// combat rooms and loops.</item>
	/// <item>The boss room goes where the boss needs to be (top for space, bottom for the underworld, a world edge for the ocean,
	/// otherwise the far side) and the spawn room on the opposite side.</item>
	/// <item>Each cell gets a hand-made room template of its kind (docs/roguelike/rooms.json), mirrored at random, in the
	/// depth's theme. Doors are cut between linked cells: side doors at floor level, up/down doors with a platform ladder.</item>
	/// </list>
	/// Everything outside the rooms is solid theme block. Used both by world creation and by the in-place rebuild.
	/// </summary>
	public static class DungeonGenerator
	{
		const int IW = RunDatabase.RoomWidth, IH = RunDatabase.RoomHeight, W = RunDatabase.RoomWall;
		const int PX = IW + W, PY = IH + W;

		enum Kind { None, Combat, Spawn, Shop, Chest, End }

		class Cell
		{
			public Kind Kind;
			public bool Left, Right, Up, Down;
		}

		public static DungeonLayout Generate(int depth, UnifiedRandom rand) {
			BossDef boss = RunDatabase.BossAt(depth);
			ThemeDef theme = boss.ThemeDef;
			DungeonLayout layout = new DungeonLayout();
			int maxX = Main.maxTilesX, maxY = Main.maxTilesY;

			// ---------------------------------------------------------- grid size and placement
			int n = 8 + Math.Min(depth / 3, 6);
			bool vertical = boss.Place == "top" || boss.Place == "bottom";
			int cols, rows;
			if (vertical) {
				rows = Math.Max(5, n - 2);
				cols = Math.Max(5, (int)Math.Ceiling((n + 12) * 2.2 / rows));
			}
			else {
				cols = Math.Max(6, n - 2);
				rows = Math.Max(5, (int)Math.Ceiling((n + 12) * 2.2 / cols));
			}
			int aw = Math.Min(boss.ArenaWidth, maxX - 200), ah = boss.ArenaHeight;
			int gridW = cols * PX + W, gridH = rows * PY + W;
			// Keep the grid inside the world.
			while (vertical && gridH + ah + 140 > maxY - 60 && rows > 5) {
				rows--;
				gridH = rows * PY + W;
			}
			while (!vertical && gridW + aw + 160 > maxX && cols > 6) {
				cols--;
				gridW = cols * PX + W;
			}

			int gx, gy;
			Point start, end;
			bool arenaRight = false;
			if (boss.Place == "bottom") {
				int arenaY = maxY - 40 - ah;
				gy = arenaY - 14 - gridH;
				gx = maxX / 2 - gridW / 2;
				start = new Point(rand.Next(cols), 0);
				end = new Point(cols / 2, rows - 1);
			}
			else if (boss.Place == "top") {
				gy = 40 + ah + 14;
				gx = maxX / 2 - gridW / 2;
				start = new Point(rand.Next(cols), rows - 1);
				end = new Point(cols / 2, 0);
			}
			else if (boss.Place == "edge") {
				arenaRight = rand.NextBool();
				gy = (int)(maxY * 0.28f) - gridH / 2;
				gx = arenaRight ? maxX - 60 - aw - 14 - gridW : 60 + aw + 14;
				start = new Point(arenaRight ? 0 : cols - 1, rand.Next(rows));
				end = new Point(arenaRight ? cols - 1 : 0, rand.Next(rows));
			}
			else {
				arenaRight = rand.NextBool();
				int total = gridW + 14 + aw;
				int x0 = maxX / 2 - total / 2;
				gx = arenaRight ? x0 : x0 + aw + 14;
				float center = boss.Layer == "underground" ? 0.5f : 0.33f;
				gy = (int)(maxY * center) - gridH / 2;
				start = new Point(arenaRight ? 0 : cols - 1, rand.Next(rows));
				end = new Point(arenaRight ? cols - 1 : 0, rand.Next(rows));
			}
			if (!vertical) {
				gy = Math.Clamp(gy, 50, Math.Max(50, maxY - 260 - gridH));
				// The boss room's floor lines up with the last room's floor, so that room must be low enough for the arena to fit above it.
				int minRow = (int)Math.Ceiling((44.0 + ah - gy - W - IH + 2) / PY);
				if (end.Y < minRow) end.Y = Math.Min(rows - 1, minRow);
				if (start == end) start.Y = end.Y == 0 ? rows - 1 : 0;
			}

			// ---------------------------------------------------------- concept graph
			Cell[,] cells = new Cell[cols, rows];
			for (int c = 0; c < cols; c++) for (int r = 0; r < rows; r++) cells[c, r] = new Cell();
			List<Point> path = MainPath(cols, rows, start, end, n, rand);
			for (int i = 0; i < path.Count; i++) {
				cells[path[i].X, path[i].Y].Kind = i == 0 ? Kind.Spawn : i == path.Count - 1 ? Kind.End : Kind.Combat;
				if (i > 0) Link(cells, path[i - 1], path[i]);
			}
			var specials = new List<Kind> { Kind.Shop, Kind.Chest, Kind.Chest, Kind.Chest };
			int extra = 2 + depth / 8;
			for (int i = 0; i < extra; i++) specials.Add(Kind.Combat);
			foreach (Kind k in specials) {
				bool placed = false;
				for (int tries = 0; tries < 400 && !placed; tries++) {
					placed = Branch(cells, cols, rows, path, k, k == Kind.Combat ? rand.Next(1, 4) : rand.Next(1, 3), rand);
				}
				if (!placed && k != Kind.Combat) {
					// Last resort: a one-room branch anywhere along the path.
					for (int tries = 0; tries < 400 && !placed; tries++) placed = Branch(cells, cols, rows, path, k, 1, rand);
				}
				if (!placed && k != Kind.Combat) {
					// Grid full: turn a combat room into it, a dead end if there is one (there are always 3 chests and 1 shop).
					Point? pick = null;
					for (int c = 0; c < cols && pick == null; c++) {
						for (int r = 0; r < rows; r++) {
							Cell cell = cells[c, r];
							int links = (cell.Left ? 1 : 0) + (cell.Right ? 1 : 0) + (cell.Up ? 1 : 0) + (cell.Down ? 1 : 0);
							if (cell.Kind == Kind.Combat && links == 1) {
								pick = new Point(c, r);
								break;
							}
						}
					}
					if (pick == null) {
						for (int i = path.Count - 2; i >= 1 && pick == null; i--) {
							if (cells[path[i].X, path[i].Y].Kind == Kind.Combat) pick = path[i];
						}
					}
					if (pick is Point p) cells[p.X, p.Y].Kind = k;
				}
			}
			// A couple of loops between neighbouring combat rooms, so it's not a pure tree.
			for (int loops = 0, tries = 0; loops < 2 && tries < 60; tries++) {
				int c = rand.Next(cols - 1), r = rand.Next(rows);
				if (cells[c, r].Kind == Kind.Combat && cells[c + 1, r].Kind == Kind.Combat && !cells[c, r].Right) {
					Link(cells, new Point(c, r), new Point(c + 1, r));
					loops++;
				}
			}

			// ---------------------------------------------------------- fill and carve
			Fill(theme, rand);
			for (int c = 0; c < cols; c++) {
				for (int r = 0; r < rows; r++) {
					if (cells[c, r].Kind == Kind.None) continue;
					Rectangle room = Interior(gx, gy, c, r);
					CarveRoom(room, cells[c, r].Kind, theme, layout, rand);
				}
			}
			for (int c = 0; c < cols; c++) {
				for (int r = 0; r < rows; r++) {
					Cell cell = cells[c, r];
					if (cell.Kind == Kind.None) continue;
					if (cell.Right) SideDoor(Interior(gx, gy, c, r), Interior(gx, gy, c + 1, r), theme);
					if (cell.Down) Ladder(Interior(gx, gy, c, r), Interior(gx, gy, c, r + 1), theme);
				}
			}

			// ---------------------------------------------------------- boss room and the way in
			Rectangle last = Interior(gx, gy, end.X, end.Y);
			int floor = last.Bottom - 2;
			Rectangle arena;
			if (boss.Place == "bottom") {
				arena = new Rectangle(Math.Clamp(last.Center.X - aw / 2, 40, maxX - 40 - aw), maxY - 40 - ah, aw, ah);
				CarveArena(arena, boss, theme, rand);
				Shaft(last.Center.X, floor, arena.Top, arena.Bottom, theme);
				layout.Seal = new Rectangle(last.Center.X - 3, arena.Top - 3, 6, 2);
			}
			else if (boss.Place == "top") {
				arena = new Rectangle(Math.Clamp(last.Center.X - aw / 2, 40, maxX - 40 - aw), 40, aw, ah);
				CarveArena(arena, boss, theme, rand);
				Shaft(last.Center.X, arena.Bottom - 1, last.Top, last.Bottom - 2, theme);
				layout.Seal = new Rectangle(last.Center.X - 3, arena.Bottom + 1, 6, 2);
			}
			else {
				int ax = arenaRight ? gx + gridW + 14 - W : gx - 14 - aw + W;
				if (boss.Place == "edge") ax = arenaRight ? maxX - 60 - aw : 60;
				arena = new Rectangle(ax, floor - ah, aw, ah);
				CarveArena(arena, boss, theme, rand);
				int x0 = arenaRight ? last.Right - 2 : arena.Right - 2;
				int x1 = arenaRight ? arena.Left + 2 : last.Left + 2;
				Carve(new Rectangle(x0, floor - 8, x1 - x0, 8), theme.Wall);
				layout.Seal = arenaRight ? new Rectangle(arena.Left - 4, floor - 8, 2, 8) : new Rectangle(arena.Right + 2, floor - 8, 2, 8);
			}
			layout.Arena = arena;

			if (theme.Grass >= 0) Grass(theme, new Rectangle(Math.Min(gx, arena.Left) - 4, Math.Min(gy, arena.Top) - 4,
				Math.Max(gx + gridW, arena.Right) - Math.Min(gx, arena.Left) + 8, Math.Max(gy + gridH, arena.Bottom) - Math.Min(gy, arena.Top) + 8));

			// ---------------------------------------------------------- world lines
			int top = Math.Min(gy, arena.Top), bottom = Math.Max(gy + gridH, arena.Bottom);
			double surface = boss.Layer == "underground" ? Math.Max(60, top - 40) : Math.Min(maxY - 300, bottom + 40);
			if (boss.Place == "top") surface = Math.Max(surface, (arena.Bottom + 10) / 0.35 + 5);
			Main.worldSurface = surface;
			Main.rockLayer = Math.Min(maxY - 230, surface + 30);
			Main.spawnTileX = layout.Spawn.X;
			Main.spawnTileY = layout.Spawn.Y;
			return layout;
		}

		static Rectangle Interior(int gx, int gy, int c, int r) => new Rectangle(gx + c * PX + W, gy + r * PY + W, IW, IH);

		static void Link(Cell[,] cells, Point a, Point b) {
			if (a.X > b.X || a.Y > b.Y) (a, b) = (b, a);
			if (a.Y == b.Y) {
				cells[a.X, a.Y].Right = true;
				cells[b.X, b.Y].Left = true;
			}
			else {
				cells[a.X, a.Y].Down = true;
				cells[b.X, b.Y].Up = true;
			}
		}

		static readonly Point[] Dirs = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

		/// <summary>A simple path of exactly <paramref name="n"/> cells (or the shortest that parity allows) from start to end.</summary>
		static List<Point> MainPath(int cols, int rows, Point start, Point end, int n, UnifiedRandom rand) {
			int dist = Math.Abs(start.X - end.X) + Math.Abs(start.Y - end.Y);
			n = Math.Max(n, dist + 1);
			if ((n - 1 - dist) % 2 != 0) n++;
			n = Math.Min(n, cols * rows);
			var path = new List<Point> { start };
			var seen = new HashSet<Point> { start };
			int budget = 20000;
			bool Walk(Point cur) {
				if (--budget < 0) return false;
				if (path.Count == n) return cur == end;
				int left = n - path.Count;
				Point[] order = (Point[])Dirs.Clone();
				for (int i = order.Length - 1; i > 0; i--) {
					int j = rand.Next(i + 1);
					(order[i], order[j]) = (order[j], order[i]);
				}
				foreach (Point d in order) {
					Point nx = new Point(cur.X + d.X, cur.Y + d.Y);
					if (nx.X < 0 || nx.Y < 0 || nx.X >= cols || nx.Y >= rows || seen.Contains(nx)) continue;
					int rest = Math.Abs(nx.X - end.X) + Math.Abs(nx.Y - end.Y);
					if (rest > left - 1) continue;
					if (nx == end && left != 1) continue;
					path.Add(nx);
					seen.Add(nx);
					if (Walk(nx)) return true;
					path.RemoveAt(path.Count - 1);
					seen.Remove(nx);
				}
				return false;
			}
			if (Walk(start)) return path;
			// Fallback: straight-ish L path.
			path.Clear();
			Point p = start;
			path.Add(p);
			while (p != end) {
				if (p.X != end.X) p.X += Math.Sign(end.X - p.X);
				else p.Y += Math.Sign(end.Y - p.Y);
				path.Add(p);
			}
			return path;
		}

		static bool Branch(Cell[,] cells, int cols, int rows, List<Point> path, Kind kind, int length, UnifiedRandom rand) {
			if (path.Count < 3) return false;
			Point at = path[rand.Next(1, path.Count - 1)];
			var branch = new List<Point>();
			Point cur = at;
			for (int i = 0; i < length; i++) {
				var free = new List<Point>();
				foreach (Point d in Dirs) {
					Point nx = new Point(cur.X + d.X, cur.Y + d.Y);
					if (nx.X < 0 || nx.Y < 0 || nx.X >= cols || nx.Y >= rows || cells[nx.X, nx.Y].Kind != Kind.None || branch.Contains(nx)) continue;
					free.Add(nx);
				}
				if (free.Count == 0) return false;
				cur = free[rand.Next(free.Count)];
				branch.Add(cur);
			}
			Point prev = at;
			for (int i = 0; i < branch.Count; i++) {
				cells[branch[i].X, branch[i].Y].Kind = i == branch.Count - 1 ? kind : Kind.Combat;
				Link(cells, prev, branch[i]);
				prev = branch[i];
			}
			return true;
		}

		// ------------------------------------------------------------------ tiles

		static void Fill(ThemeDef theme, UnifiedRandom rand) {
			int seed = rand.Next();
			for (int x = 0; x < Main.maxTilesX; x++) {
				for (int y = 0; y < Main.maxTilesY; y++) {
					Tile t = Main.tile[x, y];
					t.ClearEverything();
					t.HasTile = true;
					int h = ((x >> 3) * 73856093) ^ ((y >> 3) * 19349663) ^ seed;
					t.TileType = (ushort)((h & 7) == 0 ? theme.Accent : theme.Block);
				}
			}
		}

		static void Carve(Rectangle r, int wall) {
			for (int x = r.Left; x < r.Right; x++) {
				for (int y = r.Top; y < r.Bottom; y++) {
					if (!WorldGen.InWorld(x, y, 2)) continue;
					Tile t = Main.tile[x, y];
					t.HasTile = false;
					t.WallType = (ushort)Math.Max(0, wall);
				}
			}
		}

		static void Solid(int x, int y, int type) {
			if (!WorldGen.InWorld(x, y, 2)) return;
			Tile t = Main.tile[x, y];
			t.HasTile = true;
			t.TileType = (ushort)type;
			t.IsHalfBlock = false;
			t.Slope = SlopeType.Solid;
		}

		static void Platform(int x, int y, ThemeDef theme) {
			if (!WorldGen.InWorld(x, y, 2)) return;
			Tile t = Main.tile[x, y];
			t.HasTile = true;
			t.TileType = TileID.Platforms;
			t.TileFrameY = (short)(theme.PlatformStyle * 18);
			t.TileFrameX = 0;
		}

		static void Torch(int x, int y, ThemeDef theme) {
			if (!WorldGen.InWorld(x, y, 2) || Main.tile[x, y].HasTile) return;
			WorldGen.PlaceTile(x, y, TileID.Torches, true, false, -1, theme.TorchStyle);
		}

		static RoomTemplate Pick(string kind, UnifiedRandom rand) {
			var list = new List<RoomTemplate>();
			int total = 0;
			foreach (RoomTemplate t in RunDatabase.Rooms) {
				if (t.Kind != kind) continue;
				list.Add(t);
				total += t.Weight;
			}
			int roll = rand.Next(total);
			foreach (RoomTemplate t in list) {
				roll -= t.Weight;
				if (roll < 0) return t;
			}
			return list[0];
		}

		static void CarveRoom(Rectangle room, Kind kind, ThemeDef theme, DungeonLayout layout, UnifiedRandom rand) {
			string k = kind switch { Kind.Spawn => "spawn", Kind.Shop => "shop", Kind.Chest => "chest", _ => "combat" };
			RoomTemplate tpl = Pick(k, rand);
			bool mirror = rand.NextBool();
			Carve(room, theme.Wall);
			var torches = new List<Point>();
			for (int row = 0; row < 14; row++) {
				string line = tpl.Rows[row];
				for (int col = 0; col < 24; col++) {
					char ch = line[mirror ? 23 - col : col];
					int x = room.X + col * 2, y = room.Y + row * 2;
					switch (ch) {
						case '#':
							for (int dx = 0; dx < 2; dx++) for (int dy = 0; dy < 2; dy++) Solid(x + dx, y + dy, row == 13 ? theme.Block : theme.Accent);
							break;
						case '=':
							Platform(x, y + 1, theme);
							Platform(x + 1, y + 1, theme);
							break;
						case 'T':
							torches.Add(new Point(x, y));
							break;
						case 'C':
							layout.Chests.Add(new Point(x, y + 1));
							break;
						case 'S':
							layout.Shop = new Point(x, room.Bottom - 2);
							layout.SafeRooms.Add(room);
							break;
						case 'P':
							layout.Spawn = new Point(x, room.Bottom - 2);
							layout.SafeRooms.Add(room);
							break;
					}
				}
			}
			foreach (Point t in torches) Torch(t.X, t.Y, theme);
		}

		static void SideDoor(Rectangle a, Rectangle b, ThemeDef theme) {
			int floor = a.Bottom - 2;
			Carve(new Rectangle(a.Right - 4, floor - 8, b.Left + 4 - (a.Right - 4), 8), theme.Wall);
		}

		/// <summary>Opening between a room and the one below it, with a platform ladder from the lower floor up to the upper floor.</summary>
		static void Ladder(Rectangle upper, Rectangle lower, ThemeDef theme) {
			int cx = upper.Center.X;
			Carve(new Rectangle(cx - 3, upper.Bottom - 2, 6, lower.Bottom - 2 - (upper.Bottom - 2)), theme.Wall);
			for (int y = upper.Bottom - 2; y < lower.Bottom - 3; y += 5) {
				for (int x = cx - 3; x < cx + 3; x++) Platform(x, y, theme);
			}
		}

		/// <summary>A vertical shaft with a platform ladder (way to a top or bottom boss room).</summary>
		static void Shaft(int cx, int fromY, int toY, int stopY, ThemeDef theme) {
			int a = Math.Min(fromY, toY), b = Math.Max(fromY, toY);
			Carve(new Rectangle(cx - 3, a, 6, b - a), theme.Wall);
			int s = Math.Min(fromY, stopY), e = Math.Max(fromY, stopY);
			for (int y = s; y < e; y += 5) {
				for (int x = cx - 3; x < cx + 3; x++) {
					if (!Main.tile[x, y].HasTile) Platform(x, y, theme);
				}
			}
		}

		static void CarveArena(Rectangle arena, BossDef boss, ThemeDef theme, UnifiedRandom rand) {
			bool space = boss.Place == "top";
			Carve(arena, space ? 0 : theme.Wall);
			// Rows of platforms every 12 tiles, in staggered pieces.
			int row = 0;
			for (int y = arena.Bottom - 12; y > arena.Top + 8; y -= 12, row++) {
				int off = row % 2 == 0 ? 6 : 19;
				for (int x = arena.Left + off; x < arena.Right - 6; x += 26) {
					for (int i = 0; i < 16 && x + i < arena.Right - 4; i++) Platform(x + i, y, theme);
				}
			}
			if (space) {
				for (int x = arena.Left; x < arena.Right; x++) Platform(x, arena.Bottom - 1, theme);
			}
			for (int x = arena.Left + 10; x < arena.Right - 10; x += 22) {
				Torch(x, arena.Top + 4, theme);
			}
			if (boss.Theme == RunDatabase.ThemeIndex("Ocean")) {
				for (int x = arena.Left; x < arena.Right; x++) {
					for (int y = arena.Bottom - 12; y < arena.Bottom; y++) {
						Tile t = Main.tile[x, y];
						if (t.HasTile) continue;
						t.LiquidType = LiquidID.Water;
						t.LiquidAmount = 255;
					}
				}
			}
		}

		static void Grass(ThemeDef theme, Rectangle area) {
			int soil = theme.Grass == TileID.JungleGrass || theme.Grass == TileID.MushroomGrass ? TileID.Mud : TileID.Dirt;
			for (int x = Math.Max(1, area.Left); x < Math.Min(Main.maxTilesX - 1, area.Right); x++) {
				for (int y = Math.Max(1, area.Top); y < Math.Min(Main.maxTilesY - 1, area.Bottom); y++) {
					Tile t = Main.tile[x, y];
					if (t.HasTile && t.TileType == soil && !Main.tile[x, y - 1].HasTile) t.TileType = (ushort)theme.Grass;
				}
			}
		}
	}
}
