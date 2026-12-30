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
/// One tile of a structure and how it is written in a file. By LowQualityTrashXinim, from the Roguelike mod.
/// {T1X0Y0W2} is stone with a stone wall, {NW2} only the wall. After that, if needed: L and D liquid and its amount, P and Q paint,
/// A actuator, F switched off, H half block, B and G glowing, E and O echo, x c d e slopes, r b y g wires, and M[Mod/Tile] and
/// U[Mod/Wall] for modded ones.
/// </summary>
public struct TileData : ICloneable {
	public ushort Tile_Type = 0;
	public short Tile_FrameX = 0;
	public short Tile_FrameY = 0;
	public ushort Tile_WallData = 0;
	public short Tile_WireData = 1;
	public byte Tile_LiquidData = byte.MaxValue;
	public byte Tile_Liquid = 0;
	public bool Tile_HasActuator = false;
	public bool Tile_Air = false;
	public bool Tile_Echo = false;
	public bool Tile_WallEcho = false;
	public SlopeType Tile_Slope = SlopeType.Solid;
	public bool IsATileObject = false;
	public bool Tile_Half = false;
	public bool Tile_Off = false;
	public bool Tile_Bright = false;
	public bool Tile_WallBright = false;
	public byte Tile_Paint = 0;
	public byte Tile_WallPaint = 0;
	public static TileData Default => new();
	public TileData() {
		Tile_Type = 0;
		Tile_FrameX = 0;
		Tile_FrameY = 0;
		Tile_WallData = 0;
		Tile_WireData = 1;
		Tile_LiquidData = byte.MaxValue;
		Tile_Liquid = 0;
		Tile_HasActuator = false;
		Tile_Air = false;
		Tile_Slope = SlopeType.Solid;
		Tile_WallEcho = false;
		Tile_Echo = false;
		IsATileObject = false;
	}
	public char Slope_Parser(SlopeType type) {
		switch (type) {
			case SlopeType.SlopeDownLeft:
				return 'x';
			case SlopeType.SlopeDownRight:
				return 'c';
			case SlopeType.SlopeUpLeft:
				return 'd';
			case SlopeType.SlopeUpRight:
				return 'e';
			default:
				return ' ';
		}
	}
	public SlopeType Slope_Parser(char type) {
		switch (type) {
			case 'x':
				return SlopeType.SlopeDownLeft;
			case 'c':
				return SlopeType.SlopeDownRight;
			case 'd':
				return SlopeType.SlopeUpLeft;
			case 'e':
				return SlopeType.SlopeUpRight;
			default:
				return SlopeType.Solid;
		}
	}
	public TileData(ushort tileType, short tileFrameX, short tileFrameY, ushort tile_WallData, short tile_WireData, bool tile_HasActuator) {
		Tile_Type = tileType;
		Tile_FrameX = tileFrameX;
		Tile_FrameY = tileFrameY;
		Tile_WallData = tile_WallData;
		Tile_WireData = tile_WireData;
		Tile_HasActuator = tile_HasActuator;
	}
	public TileData(Tile tile) {
		if (tile.Get<TileWallWireStateData>().HasTile) {
			Tile_Type = tile.TileType;
			// Only furniture and the like: the game works out the frames of plain blocks itself, and with them
			// one kind of dirt became dozens of kinds.
			if (Main.tileFrameImportant[tile.TileType]) {
				if (tile.TileFrameX != -1) {
					Tile_FrameX = tile.TileFrameX;
				}
				if (tile.TileFrameY != -1) {
					Tile_FrameY = tile.TileFrameY;
				}
			}
		}
		else {
			Tile_Air = true;
		}
		if (tile.WallType != WallID.None) {
			Tile_WallData = tile.WallType;
		}
		if (tile.RedWire) {
			Tile_WireData *= 3;
		}
		if (tile.BlueWire) {
			Tile_WireData *= 5;
		}
		if (tile.YellowWire) {
			Tile_WireData *= 7;
		}
		if (tile.GreenWire) {
			Tile_WireData *= 11;
		}
		Tile_HasActuator = tile.HasActuator;
		Tile_Off = tile.IsActuated;
		Tile_Half = tile.IsHalfBlock;
		Tile_Bright = tile.IsTileFullbright;
		Tile_WallBright = tile.IsWallFullbright;
		Tile_Paint = tile.TileColor;
		Tile_WallPaint = tile.WallColor;
		if (tile.LiquidAmount != 0) {
			Tile_Liquid = (byte)tile.LiquidType;
			Tile_LiquidData = tile.LiquidAmount;
			HasLiquid = true;
		}
		if (tile.IsTileInvisible) {
			Tile_Echo = true;
		}
		if (tile.IsWallInvisible) {
			Tile_WallEcho = true;
		}
		if (tile.Slope != SlopeType.Solid) {
			Tile_Slope = tile.Slope;
		}
	}
	/// <summary>
	/// Reverse the ToString back into a tile format
	/// </summary>
	/// <param name="Tile"></param>
	public TileData(string Tile) {
		int i = 0;
		while (i < Tile.Length) {
			char c = Tile[i++];
			// M[Mod/Tile] and U[Mod/Wall]: modded content by name, because its number changes when mods do.
			if (i < Tile.Length && Tile[i] == '[') {
				int end = Tile.IndexOf(']', i);
				ParseModded(c, Tile.Substring(i + 1, end - i - 1));
				i = end + 1;
				continue;
			}
			int start = i;
			while (i < Tile.Length && char.IsNumber(Tile[i])) {
				i++;
			}
			ParseStringData(c, Tile.Substring(start, i - start));
		}
	}
	private void ParseModded(char c, string name) {
		if (c == 'M') {
			if (ModContent.TryFind(name, out ModTile found)) {
				Tile_Type = found.Type;
			}
			else {
				Tile_Air = true;
			}
		}
		else if (c == 'U' && ModContent.TryFind(name, out ModWall wall)) {
			Tile_WallData = wall.Type;
		}
	}

	private void ParseStringData(char c, string str) {
		switch (c) {
			case 'T':
				Tile_Type = ushort.Parse(str); break;
			case 'X':
				Tile_FrameX = short.Parse(str); break;
			case 'Y':
				Tile_FrameY = short.Parse(str); break;
			case 'W':
				Tile_WallData = ushort.Parse(str); break;
			case 'L':
				Tile_Liquid = byte.Parse(str); break;
			case 'D':
				Tile_LiquidData = byte.Parse(str); HasLiquid = true; break;
			case 'P':
				Tile_Paint = byte.Parse(str); break;
			case 'Q':
				Tile_WallPaint = byte.Parse(str); break;
			case 'A':
				Tile_HasActuator = true; break;
			case 'F':
				Tile_Off = true; break;
			case 'H':
				Tile_Half = true; break;
			case 'B':
				Tile_Bright = true; break;
			case 'G':
				Tile_WallBright = true; break;
			case 'N':
				Tile_Air = true; break;
			case 'E':
				Tile_Echo = true; break;
			case 'O':
				Tile_WallEcho = true; break;
			case 'x':
			case 'c':
			case 'd':
			case 'e':
				// Only these letters: a wire after the slope used to set it back to solid.
				Tile_Slope = Slope_Parser(c); break;
		}
		Tile_WireData *= ParseStringToWireData(c);
	}
	/// <summary>No liquid is 255 with type 0 in this format, so the amount alone doesn't tell.</summary>
	public bool HasLiquid = false;
	/// <summary>
	/// Use this method during world gen is highly not advised<br/>
	/// Only use this if you know what you are doing
	/// </summary>
	public void PlaceTileSimple(Tile tile) {
		tile.TileType = Tile_Type;
		tile.Get<TileWallWireStateData>().HasTile = true;
		tile.WallType = Tile_WallData;
	}
	/// <summary>
	/// Use this method during world gen is advised<br/>
	/// But only if there are actually anything implemented into this method
	/// </summary>
	public void PlaceTile(Tile tile) {
		// Whatever was here before goes first: old half blocks, paint, liquid and wires used to stay.
		tile.ClearEverything();
		if (!Tile_Air) {
			tile.TileType = Tile_Type;
			tile.TileFrameX = Tile_FrameX;
			tile.TileFrameY = Tile_FrameY;
			tile.Get<TileWallWireStateData>().HasTile = true;
			tile.IsTileInvisible = Tile_Echo;
			tile.IsTileFullbright = Tile_Bright;
			tile.Slope = Tile_Slope;
			tile.IsHalfBlock = Tile_Half;
			tile.IsActuated = Tile_Off;
			tile.TileColor = Tile_Paint;
		}
		tile.HasActuator = Tile_HasActuator;
		tile.WallType = Tile_WallData;
		tile.IsWallInvisible = Tile_WallEcho;
		tile.IsWallFullbright = Tile_WallBright;
		tile.WallColor = Tile_WallPaint;
		if (HasLiquid) {
			tile.LiquidType = Tile_Liquid;
			tile.LiquidAmount = Tile_LiquidData;
		}
		if (Tile_WireData != 1) {
			tile.RedWire = Tile_WireData % 3 == 0;
			tile.BlueWire = Tile_WireData % 5 == 0;
			tile.YellowWire = Tile_WireData % 7 == 0;
			tile.GreenWire = Tile_WireData % 11 == 0;
		}
	}
	/// <summary>The same tile seen in a mirror. Slopes turn with it; furniture larger than one tile can't, its pieces only move.</summary>
	public TileData Mirrored(bool horizontal, bool vertical) {
		TileData d = this;
		if (horizontal) {
			d.Tile_Slope = d.Tile_Slope switch {
				SlopeType.SlopeDownLeft => SlopeType.SlopeDownRight,
				SlopeType.SlopeDownRight => SlopeType.SlopeDownLeft,
				SlopeType.SlopeUpLeft => SlopeType.SlopeUpRight,
				SlopeType.SlopeUpRight => SlopeType.SlopeUpLeft,
				_ => d.Tile_Slope
			};
		}
		if (vertical) {
			d.Tile_Slope = d.Tile_Slope switch {
				SlopeType.SlopeDownLeft => SlopeType.SlopeUpLeft,
				SlopeType.SlopeUpLeft => SlopeType.SlopeDownLeft,
				SlopeType.SlopeDownRight => SlopeType.SlopeUpRight,
				SlopeType.SlopeUpRight => SlopeType.SlopeDownRight,
				_ => d.Tile_Slope
			};
			// A half block upside down would float.
			d.Tile_Half = false;
		}
		return d;
	}
	/// <summary>
	/// Use this method during world gen is advised<br/>
	/// But only if there are actually anything implemented into this method
	/// </summary>
	public void PlaceTile(int X, int Y) => PlaceTile(Main.tile[X, Y]);
	public void PlaceWire(int X, int Y) {
		if (Tile_WireData != 0) {
			if (Tile_WireData % 3 == 0) {
				WorldGen.PlaceWire(X, Y);
			}
			if (Tile_WireData % 5 == 0) {
				WorldGen.PlaceWire2(X, Y);
			}
			if (Tile_WireData % 7 == 0) {
				WorldGen.PlaceWire3(X, Y);
			}
			if (Tile_WireData % 11 == 0) {
				WorldGen.PlaceWire4(X, Y);
			}
		}
	}
	public override string ToString() {
		StringBuilder sb = new StringBuilder();
		if (Tile_Air) {
			sb.Append('N');
		}
		else {
			if (Tile_Type < TileID.Count) {
				sb.Append('T').Append(Tile_Type);
			}
			else if (TileLoader.GetTile(Tile_Type) is ModTile modded) {
				sb.Append("M[").Append(modded.FullName).Append(']');
			}
			else {
				sb.Append('N');
			}
			sb.Append('X').Append(Tile_FrameX);
			sb.Append('Y').Append(Tile_FrameY);
		}
		if (Tile_WallData < WallID.Count) {
			sb.Append('W').Append(Tile_WallData);
		}
		else if (WallLoader.GetWall(Tile_WallData) is ModWall wall) {
			sb.Append("U[").Append(wall.FullName).Append(']');
		}
		if (HasLiquid) {
			sb.Append('L').Append(Tile_Liquid);
			sb.Append('D').Append(Tile_LiquidData);
		}
		if (Tile_Paint != 0) {
			sb.Append('P').Append(Tile_Paint);
		}
		if (Tile_WallPaint != 0) {
			sb.Append('Q').Append(Tile_WallPaint);
		}
		if (Tile_HasActuator) {
			sb.Append('A');
		}
		if (Tile_Off) {
			sb.Append('F');
		}
		if (Tile_Half) {
			sb.Append('H');
		}
		if (Tile_Bright) {
			sb.Append('B');
		}
		if (Tile_WallBright) {
			sb.Append('G');
		}
		if (Tile_Echo) {
			sb.Append('E');
		}
		if (Tile_WallEcho) {
			sb.Append('O');
		}
		if (Tile_Slope != SlopeType.Solid) {
			sb.Append(Slope_Parser(Tile_Slope));
		}
		if (Tile_WireData != 0) {
			sb.Append(TileWireToString(Tile_WireData));
		}
		return "{" + sb.ToString() + "}";
	}
	public string TileWireToString(short num) {
		string str = string.Empty;
		if (num % 3 == 0) {
			str += 'r';
		}
		if (num % 5 == 0) {
			str += 'b';
		}
		if (num % 7 == 0) {
			str += 'y';
		}
		if (num % 11 == 0) {
			str += 'g';
		}
		return str;
	}
	public short ParseStringToWireData(char c) {
		return (short)(c == 'r' ? 3 : c == 'b' ? 5 : c == 'y' ? 7 : c == 'g' ? 11 : 1);
	}
	public object Clone() {
		return this.MemberwiseClone();
	}
	public override bool Equals([NotNullWhen(true)] object obj) {
		if (obj is not TileData TD) {
			return false;
		}
		return TD.Tile_Type == this.Tile_Type
			&& TD.Tile_Liquid == this.Tile_Liquid
			&& TD.Tile_LiquidData == this.Tile_LiquidData
			&& TD.Tile_Air == this.Tile_Air
			&& TD.Tile_HasActuator == this.Tile_HasActuator
			&& TD.Tile_WallData == this.Tile_WallData
			&& TD.Tile_WireData == this.Tile_WireData
			&& TD.Tile_Echo == this.Tile_Echo
			&& TD.Tile_Slope == this.Tile_Slope
			// Without the frames, a chest was saved as four times its top left corner.
			&& TD.Tile_FrameX == this.Tile_FrameX
			&& TD.Tile_FrameY == this.Tile_FrameY
			&& TD.Tile_WallEcho == this.Tile_WallEcho
			&& TD.Tile_Half == this.Tile_Half
			&& TD.Tile_Off == this.Tile_Off
			&& TD.Tile_Bright == this.Tile_Bright
			&& TD.Tile_WallBright == this.Tile_WallBright
			&& TD.Tile_Paint == this.Tile_Paint
			&& TD.Tile_WallPaint == this.Tile_WallPaint
			&& TD.HasLiquid == this.HasLiquid;
	}

	public static bool operator ==(TileData left, TileData right) {
		return left.Equals(right);
	}

	public static bool operator !=(TileData left, TileData right) {
		return !(left == right);
	}

	public override int GetHashCode() {
		return HashCode.Combine(Tile_Type, Tile_FrameX, Tile_FrameY, Tile_WallData, Tile_WireData, Tile_Air, Tile_Slope, Tile_LiquidData);
	}
}
