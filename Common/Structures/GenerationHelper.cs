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
		foreach (GenPassData run in structure.Get_Data) {
			TileData data = run.tileData.Mirrored(horizontal, vertical);
			// The first tile of a run is built, the others get the same numbers.
			bool built = false;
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
	}
	/// <summary>The same as PlaceStructure, which checks the world's edge itself now.</summary>
	public static void Safe_PlaceStructure(string FileName, Rectangle rect) => PlaceStructure(FileName, rect);
	/// <summary>
	/// Saves a given region of the world as a structure file
	/// </summary>
	/// <param name="target">The region of the world to save, in tile coordinates</param>
	/// <param name="targetPath">The name of the file to save. Automatically defaults to a file named after the date in the SavedStructures folder</param>
	public static void SaveToFile(Rectangle target, string name = "unnamed structure") {
		if (name == "")
			name = "unnamed structure";

		string path = Path.Join(Program.SavePathShared, "NotOriginalStructures");

		if (!Directory.Exists(path))
			Directory.CreateDirectory(path);
		SaveStructureV2(target, path, name);
		Main.NewText("Structure saved as " + Path.Combine(path, name), Color.Yellow);
	}
	/// <summary>Names for the kinds of tile in a file: the old 50 letters first, then thousands from other alphabets.</summary>
	private static IEnumerable<char> KindNames() {
		for (char c = 'a'; c <= 'z'; c++) if (c != 'r') yield return c;
		for (char c = 'A'; c <= 'Z'; c++) if (c != 'R') yield return c;
		for (char c = '\u0400'; c < '\ud7ff'; c++) if (char.IsLetter(c)) yield return c;
	}
	/// <summary>
	/// Attempt to save a structure into a file. Width and Height count from 0, as before: 63 by 31 saves 64x32 tiles.
	/// </summary>
	/// <param name="target">The region to transform</param>
	/// <param name="path">Path to save</param>
	/// <param name="name">File's name</param>
	public static void SaveStructureV2(Rectangle target, string path, string name) {
		try {
			Dictionary<TileData, char> kinds = new();
			using IEnumerator<char> names = KindNames().GetEnumerator();
			StringBuilder td = new(), structureData = new();
			char running = ' ';
			int distance = 0;
			for (int x = target.X; x <= target.X + target.Width; x++) {
				for (int y = target.Y; y <= target.Y + target.Height; y++) {
					TileData tile = new(Framing.GetTileSafely(x, y));
					if (!kinds.TryGetValue(tile, out char c)) {
						if (!names.MoveNext()) {
							throw new Exception("GenerationHelper.SaveStructureV2.ExceedTileVarityAllowing");
						}
						c = names.Current;
						kinds.Add(tile, c);
						td.Append(c).Append(tile.ToString());
					}
					// The reader keeps amounts in a ushort and drops larger ones.
					if (c != running || distance == ushort.MaxValue) {
						if (distance > 0) {
							structureData.Append(running).Append(distance);
						}
						running = c;
						distance = 0;
					}
					distance++;
				}
			}
			structureData.Append(running).Append(distance);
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
