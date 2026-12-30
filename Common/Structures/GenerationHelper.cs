using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Structures;

public enum GenerateStyle : byte {
	None,
	FlipHorizon,
	FlipVertical,
	FlipBoth
}
/// <summary>Places and saves structures. By LowQualityTrashXinim, from the Roguelike mod.</summary>
public static class GenerationHelper {
	/// <summary>
	/// Places a structure, mirrored if asked. rect only needs a size for files that don't have one of their own.
	/// </summary>
	public static void PlaceStructure(string FileName, Rectangle rect, GenerateStyle style = GenerateStyle.None) {
		StructureSystem modsystem = ModContent.GetInstance<StructureSystem>();
		Structure_XinimVer structure = modsystem.Get_Structure(FileName);
		if (structure == null) {
			Console.WriteLine($"Structure not found: {FileName}");
			return;
		}
		int length = structure.Get_TotalLength(), height = structure.Height > 0 ? structure.Height : rect.Height, width = (length + height - 1) / height;
		bool horizontal = style is GenerateStyle.FlipHorizon or GenerateStyle.FlipBoth, vertical = style is GenerateStyle.FlipVertical or GenerateStyle.FlipBoth;
		int index = 0;
		List<Point> chests = new();
		foreach (GenPassData run in structure.Get_Data) {
			TileData data = run.tileData.Mirrored(horizontal, vertical);
			// The first tile of a run is built, the others get the same numbers.
			bool built = false;
			// The top left piece of a chest. Without a Chest behind the tiles it could never be opened.
			bool chest = !data.Tile_Air && data.Tile_Type < TileLoader.TileCount && TileID.Sets.BasicChest[data.Tile_Type] && data.Tile_FrameX % 36 == 0 && data.Tile_FrameY == 0;
			TileTypeData type = default;
			WallTypeData wall = default;
			LiquidData liquid = default;
			TileWallWireStateData state = default;
			TileWallBrightnessInvisibilityData coating = default;
			for (int l = 0; l < run.Count; l++, index++) {
				int x = index / height, y = index % height;
				int holdX = rect.X + (horizontal ? width - 1 - x : x), holdY = rect.Y + (vertical ? height - 1 - y : y);
				if (!WorldGen.InWorld(holdX, holdY)) {
					continue;
				}
				if (chest) {
					chests.Add(new Point(holdX, holdY));
				}
				Tile tile = Main.tile[holdX, holdY];
				if (built) {
					tile.Get<TileTypeData>() = type;
					tile.Get<WallTypeData>() = wall;
					tile.Get<LiquidData>() = liquid;
					tile.Get<TileWallWireStateData>() = state;
					tile.Get<TileWallBrightnessInvisibilityData>() = coating;
					continue;
				}
				data.PlaceTile(tile);
				type = tile.Get<TileTypeData>();
				wall = tile.Get<WallTypeData>();
				liquid = tile.Get<LiquidData>();
				state = tile.Get<TileWallWireStateData>();
				coating = tile.Get<TileWallBrightnessInvisibilityData>();
				built = true;
			}
		}
		foreach (Point at in chests) {
			// Not in a mirror: there its pieces are in the wrong order.
			if (style == GenerateStyle.None && Chest.FindChest(at.X, at.Y) < 0) {
				Chest.CreateChest(at.X, at.Y);
			}
		}
	}
	/// <summary>The same as PlaceStructure, which checks the world's edge itself now.</summary>
	public static void Safe_PlaceStructure(string FileName, Rectangle rect) => PlaceStructure(FileName, rect);
	/// <summary>
	/// Saves a given region of the world as a structure file
	/// </summary>
	/// <param name="target">The region of the world to save, in tile coordinates</param>
	/// <param name="targetPath">The name of the file to save. Automatically defaults to a file named after the date in the SavedStructures folder</param>
	public static void SaveToFile(Rectangle target, string name = "unnamed structure", IEnumerable<Marker> marks = null) {
		if (name == "")
			name = "unnamed structure";

		string path = Path.Join(Program.SavePathShared, "NotOriginalStructures");

		if (!Directory.Exists(path))
			Directory.CreateDirectory(path);
		SaveStructureV2(target, path, name, marks);
		Main.NewText("Structure saved as " + Path.Combine(path, name), Color.Yellow);
	}
	private const string Keys = "abcdefghijklmnopqstuvwxyzABCDEFGHIJKLMNOPQSTUVWXYZ";
	/// <summary>The key of the nth kind of tile in a file: 50 letters, then the same letters again in layer 1 (@1a), layer 2 (@2a) and so on.</summary>
	private static string KeyOf(int n) => (n < Keys.Length ? "" : "@" + n / Keys.Length) + Keys[n % Keys.Length];
	/// <summary>
	/// Attempt to save a structure into a file. Width and Height count from 0, as before: 63 by 31 saves 64x32 tiles.
	/// </summary>
	/// <param name="target">The region to transform</param>
	/// <param name="path">Path to save</param>
	/// <param name="name">File's name</param>
	/// <param name="marks">Marks in the world. The ones inside the region are saved with it</param>
	public static void SaveStructureV2(Rectangle target, string path, string name, IEnumerable<Marker> marks = null) {
		try {
			// Which kinds of tile there are and how many runs each has.
			Dictionary<TileData, int> kinds = new();
			List<int> uses = new();
			List<(int kind, int count)> runs = new();
			int running = -1, distance = 0;
			for (int x = target.X; x <= target.X + target.Width; x++) {
				for (int y = target.Y; y <= target.Y + target.Height; y++) {
					TileData tile = new(Framing.GetTileSafely(x, y));
					if (!kinds.TryGetValue(tile, out int kind)) {
						kind = kinds.Count;
						kinds.Add(tile, kind);
						uses.Add(0);
					}
					// The reader keeps amounts in a ushort and drops larger ones.
					if (kind != running || distance == ushort.MaxValue) {
						if (distance > 0) {
							runs.Add((running, distance));
						}
						uses[kind]++;
						running = kind;
						distance = 0;
					}
					distance++;
				}
			}
			runs.Add((running, distance));
			// Keys in order of appearance. If one layer isn't enough, the most used kinds get the short keys without @.
			TileData[] tiles = kinds.Keys.ToArray();
			int[] order = Enumerable.Range(0, tiles.Length).ToArray();
			if (tiles.Length > Keys.Length) {
				order = order.OrderByDescending(k => uses[k]).ToArray();
			}
			string[] keys = new string[tiles.Length];
			StringBuilder td = new(), structureData = new();
			for (int i = 0; i < order.Length; i++) {
				keys[order[i]] = KeyOf(i);
				td.Append(KeyOf(i)).Append(tiles[order[i]].ToString());
			}
			foreach ((int kind, int count) in runs) {
				structureData.Append(keys[kind]).Append(count);
			}
			Rectangle whole = new(target.X, target.Y, target.Width + 1, target.Height + 1);
			foreach (Marker mark in marks ?? Array.Empty<Marker>()) {
				if (whole.Contains(mark.Area)) {
					structureData.Append('|').Append(mark.Moved(-target.X, -target.Y));
				}
			}
			File.WriteAllText(Path.Combine(path, name), $"2({target.Width + 1}x{target.Height + 1}){td}>{structureData}");
		}
		catch (Exception ex) {
			Console.WriteLine(ex.ToString());
			throw;
		}
	}
	public static Structure_Local SaveStructure_Local(Rectangle target) {
		List<TileData> tiles = new();
		for (int x = target.X; x <= target.X + target.Width; x++) {
			for (int y = target.Y; y <= target.Y + target.Height; y++) {
				//Since this just saving, it is completely fine to be slow
				tiles.Add(new(Framing.GetTileSafely(x, y)));
			}
		}
		Structure_Local local = new(target.Width + 1, target.Height + 1, tiles.ToArray());
		return local;
	}
}
