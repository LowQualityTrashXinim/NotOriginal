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

/// <summary>
/// Loads every structure in Assets/Structures. By LowQualityTrashXinim, from the Roguelike mod. How to make one: docs/STRUCTURES.md.
/// </summary>
public class StructureSystem : ModSystem {

	public List<GenPassData> list_genPass = new();
	public List<Structure_XinimVer> list_Structure = new();
	/// <summary>
	/// This dictionary only load file in folder "Assets/Structures/..." so make sure you got the naming right<br/>
	/// You can ignore inputing "Assets/Structures/..." 
	/// </summary>
	public Dictionary<string, List<GenPassData>> dict_Struture = new();
	public const string FileDestination = "Assets/Structures/";
	public override void Unload() {
		list_genPass = null;
		dict_Struture = null;
		list_Structure = null;
	}
	public override void PostSetupContent() {
		Stopwatch watch = new();
		try {
			watch.Start();
			string fileName = "";
			foreach (string filenamepath in Mod.GetFileNames()) {
				// Skipped without a word: a log line for every sound and sprite was nearly all of the loading time.
				if (!filenamepath.StartsWith(FileDestination)) {
					continue;
				}
				fileName = Path.ChangeExtension(filenamepath.Substring(FileDestination.Length), null);
				// One broken file no longer takes the ones after it along.
				try {
					using StreamReader r = new(Mod.GetFileStream(filenamepath));
					LoadStructure(fileName, r);
				}
				catch (Exception e) {
					Mod.Logger.Error($"Failed to load structure {fileName}: {e}");
				}
			}
		}
		catch (Exception e) {
			Mod.Logger.Error(e.Message);
		}
		finally {
			watch.Stop();
			string result = $"{Mod.Name} : Time it take to load structure dictionary : {watch.ToString()}";
			Mod.Logger.Info(result);
			Console.WriteLine(result);
		}
	}
	readonly Dictionary<string, Structure_XinimVer> byName = new();
	public Structure_XinimVer Get_Structure(string fileName) => byName.GetValueOrDefault(fileName);
	public void LoadStructure(string fileName, StreamReader r) {
		list_genPass.Clear();
		marks.Clear();
		StringBuilder strbld = new();
		TileData tile = TileData.Default;
		ushort amount = 1;
		int width = 0, height = 0;
		int currentchar = r.Peek();
		if (currentchar == '2') {
			r.Read();
			// New files say how large they are: 2(68x30)a{...
			if (r.Peek() == '(') {
				r.Read();
				while (r.Peek() != ')') {
					if (r.Peek() == 'x') {
						width = int.Parse(strbld.ToString());
						strbld.Clear();
						r.Read();
					}
					else {
						strbld.Append((char)r.Read());
					}
				}
				r.Read();
				height = int.Parse(strbld.ToString());
				strbld.Clear();
			}
			FileFormatVer2(ref currentchar, r, ref strbld, ref tile);
		}
		else {
			if (currentchar == '1') {
				r.Read();
			}
			FileFormatVer1(ref currentchar, r, ref strbld, ref amount, ref tile);
		}
		Structure_XinimVer structure = new(fileName, list_genPass, width, height, marks);
		// Loading one again, as /room load does, replaces it.
		list_Structure.RemoveAll(s => s.Get_FilePath == fileName);
		list_Structure.Add(structure);
		byName[fileName] = structure;
		dict_Struture[fileName] = new(list_genPass);
		list_genPass.Clear();
	}
	readonly List<Marker> marks = new();
	/// <summary>The end of a file: |door:36,20|mirage:48,7,3,5</summary>
	void ReadMarks(StreamReader r) {
		foreach (string text in r.ReadToEnd().Split('|')) {
			if (Marker.TryParse(text.Trim(), out Marker marker)) {
				marks.Add(marker);
			}
			else {
				throw new FormatException($"Not a mark: {text}");
			}
		}
	}
	/// <summary>A key character means something else in each layer: a is layer 0, @1a is layer 1, and so on.</summary>
	Dictionary<(int layer, char key), TileData> data = new();
	/// <summary>Reads the rest of @1a after the @. It only counts for this one key, the next one without @ is layer 0 again.</summary>
	static (int layer, char key) ReadLayeredKey(StreamReader r) {
		int layer = 0;
		while (char.IsAsciiDigit((char)r.Peek())) {
			layer = checked(layer * 10 + r.Read() - '0');
		}
		return (layer, (char)r.Read());
	}
	public void FileFormatVer2(ref int currentchar, StreamReader r, ref StringBuilder strbld, ref TileData tile) {
		bool SwitchToTileMap = false;
		bool DataTileSaving = true;
		(int layer, char key) cached = (0, ' ');
		//Since the format is like a{}b{}c{}d{}
		//We can safely assumed there are no missing symbol
		while (currentchar != -1) {
			currentchar = r.Read();
			char c = (char)currentchar;
			//This mean the upcoming next tile data is definitely gonna be number or another new tile data
			if (!SwitchToTileMap) {
				//Checking whenever or not we are reaching the new tile data
				if (c == '}') {
					//Skip over the current value because it is not needed
					currentchar = r.Read();
					//if skipping over somehow ended up in -1, break the operation, since this is a indicator that the reader has reach the end of the file
					if (currentchar == -1) {
						break;
					}
					//Updating char reader
					c = (char)currentchar;
					//Creating tiledata
					tile = new(strbld.ToString());
					//Resetting

					if (!data.ContainsKey(cached)) {
						//Add data
						data.Add(cached, tile);
					}
					//Resetting
					tile = TileData.Default;

					strbld.Clear();
					DataTileSaving = true;
				}
				//This mean we are entering a new tile data
				else if (c == '{') {
					//Check in case the previous check if tile data is present or not
					strbld.Clear();
					continue;
				}
				if (c == '>') {
					SwitchToTileMap = true;
					DataTileSaving = true;
					strbld.Clear();
					continue;
				}
			}
			else {
				//Check current iteration is a character or not
				//If true then check the previous iteration contain number data or not
				if (!char.IsNumber(c)) {
					if (ushort.TryParse(strbld.ToString(), out ushort result)) {
						list_genPass.Add(new(data[cached], result));
						DataTileSaving = true;
						strbld.Clear();
					}
					if (c == '|') {
						ReadMarks(r);
						break;
					}
				}
			}
			//Checking if the currentchar value is not equal to -1, -1 dictate that the reader has reach the end of the file
			//This also act as our actual reader, while currentchar is more like iterator
			if (currentchar != -1) {
				//Is in file saving part
				//This should be handle delicately
				//To ensure correct data enter
				if (DataTileSaving) {
					cached = c == '@' ? ReadLayeredKey(r) : (0, c);
					DataTileSaving = false;
				}
				else {
					strbld.Append(c);
				}
			}
		}
		if (strbld.Length > 0) {
			if (ushort.TryParse(strbld.ToString(), out ushort result)) {
				list_genPass.Add(new(data[cached], result));
			}
		}
		data.Clear();
	}
	public void FileFormatVer1(ref int currentchar, StreamReader r, ref StringBuilder strbld, ref ushort amount, ref TileData tile) {
		// {tile} or {tile}amount, again and again. Counting from the braces keeps the last tile and runs of plain dirt.
		bool open = false;
		while ((currentchar = r.Read()) != -1) {
			char c = (char)currentchar;
			if (c != '{') {
				if (c != '}') {
					strbld.Append(c);
				}
				else {
					tile = new(strbld.ToString());
					strbld.Clear();
				}
				continue;
			}
			if (open) {
				list_genPass.Add(new(tile, strbld.Length > 0 ? ushort.Parse(strbld.ToString()) : (ushort)1));
			}
			open = true;
			strbld.Clear();
		}
		if (open) {
			list_genPass.Add(new(tile, ushort.TryParse(strbld.ToString(), out ushort last) ? last : (ushort)1));
		}
		strbld.Clear();
	}
}
/// <summary>
/// Caution !!!<br/>
/// <br/>
/// Use <see cref="Structure_XinimVer"/> if you are developing the mod and want to use a template structure<br/>
/// Otherwise, use <see cref="Structure_Local"/> if you just want to save locally or cahce a structure during in-game.
/// </summary>
public class Structure_Local {
	public int Width, Height;
	// Not Tile[]: a Tile is only a place in the world, so an array of them changes when the world does.
	public TileData[] tile = null;
	public Structure_Local(int w, int h, TileData[] data) => Set_Structure(w, h, data);
	public void Set_Structure(Structure_Local local) => Set_Structure(local.Width, local.Height, local.tile);
	public void Set_Structure(int w, int h, TileData[] data) {
		Width = w;
		Height = h;
		tile = data;
	}
	public void GenerateStructure(int X, int Y) => Generate(X, Y, false, false);
	public void GenerateStructureFlipHorizontal(int X, int Y) => Generate(X, Y, true, false);
	public void GenerateStructureFlipVertical(int X, int Y) => Generate(X, Y, false, true);
	public void GenerateStructureFlipBoth(int X, int Y) => Generate(X, Y, true, true);
	void Generate(int X, int Y, bool horizontal, bool vertical) {
		if (tile == null) {
			return;
		}
		for (int i = 0; i < Width; i++) {
			for (int j = 0; j < Height; j++) {
				if (WorldGen.InWorld(X + i, Y + j)) {
					tile[(horizontal ? Width - 1 - i : i) * Height + (vertical ? Height - 1 - j : j)].Mirrored(horizontal, vertical).PlaceTile(X + i, Y + j);
				}
			}
		}
		// Only once everything stands, or furniture breaks for want of a floor. Furniture keeps the frames it was saved with.
		for (int i = 0; i < Width; i++) {
			for (int j = 0; j < Height; j++) {
				if (!WorldGen.InWorld(X + i, Y + j, 1)) {
					continue;
				}
				if (!Main.tileFrameImportant[Main.tile[X + i, Y + j].TileType]) {
					WorldGen.SquareTileFrame(X + i, Y + j);
				}
				WorldGen.SquareWallFrame(X + i, Y + j);
			}
		}
	}
	public void Dispose() {
		tile = null;
	}
}
/// <summary>
/// Caution !!!<br/>
/// <br/>
/// Use <see cref="Structure_Local"/> in the case you are dynamic saving and loading structure in game<br/>
/// Otherwise, use <see cref="Structure_XinimVer"/> if you have the structure file already created.
/// </summary>
public class Structure_XinimVer {
	private string filePath = "";
	private GenPassData[] data = null;
	// Which run each tile belongs to, so finding one is a single step in any order.
	private readonly int[] runOf;
	/// <summary>0 for files from before the size was saved.</summary>
	public readonly int Width, Height;
	public string Get_FilePath => filePath;
	private readonly Marker[] marks;
	/// <summary>Its marks when it is placed with its top left corner here.</summary>
	public Marker[] Get_Marks(Point at, GenerateStyle style = GenerateStyle.None) =>
		Array.ConvertAll(marks, m => m.Mirrored(Width, Height, style).Moved(at.X, at.Y));
	public Structure_XinimVer(string path, List<GenPassData> gendata, int width = 0, int height = 0, List<Marker> marks = null) {
		filePath = path;
		data = gendata.ToArray();
		this.marks = marks?.ToArray() ?? Array.Empty<Marker>();
		Width = width;
		Height = height;
		int total = 0;
		foreach (GenPassData g in data) {
			total += g.Count;
		}
		runOf = new int[total];
		for (int i = 0, at = 0; i < data.Length; i++) {
			Array.Fill(runOf, i, at, data[i].Count);
			at += data[i].Count;
		}
	}
	/// <summary>
	/// It is highly recommended to cached this result
	/// </summary>
	/// <returns></returns>
	public int Get_TotalLength() => runOf.Length;
	/// <summary>A copy each time: keep it in a variable instead of asking again in a loop.</summary>
	public GenPassData[] Get_Data => (GenPassData[])data.Clone();

	/// <summary>
	/// The current index of 1d array, the function will simulated a tile map
	/// </summary>
	/// <param name="index"></param>
	/// <returns></returns>
	public TileData Get_CurrentTileData(int index) => (uint)index < (uint)runOf.Length ? data[runOf[index]].tileData : new();
}
/// <summary>
/// A light weight container for structure
/// </summary>
public struct GenPassData {
	public TileData tileData { get; private set; }
	public ushort Count { get; private set; }
	public GenPassData() {

	}
	public GenPassData(TileData tileData, ushort count) {
		this.tileData = tileData;
		Count = count;
	}
	public void Default_Set(TileData data, ushort count) {
		Count = count;
		tileData = data;
	}
	public void Clear() {
		Count = 0;
		tileData = new();
	}
}
