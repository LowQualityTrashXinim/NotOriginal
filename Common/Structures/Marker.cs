using Microsoft.Xna.Framework;
using Terraria;

namespace NotOriginal.Common.Structures;

/// <summary>
/// A named place in a structure, counted from its top left corner. It lies on top of the tiles and changes none of them.
/// By LowQualityTrashXinim, from the Roguelike mod's MarkerWand. New here: a size, and it is saved in the structure's own file.
/// </summary>
public struct Marker {
	public Point point;
	/// <summary>What belongs there, like door. A number at the end gives an order: light 1, light 2.</summary>
	public string note;
	public Point size;
	public Marker(Point newpoint, string Note = "", int width = 1, int height = 1) {
		point = newpoint;
		// A | starts the next one in the file.
		note = Note.Replace('|', ' ').ReplaceLineEndings(" ").Trim();
		size = new Point(width, height);
	}
	public readonly Rectangle Area => new(point.X, point.Y, size.X, size.Y);
	/// <summary>The note without its number.</summary>
	public readonly string Name => Number > 0 ? note[..note.LastIndexOf(' ')] : note;
	/// <summary>0 if there is none.</summary>
	public readonly int Number => note.LastIndexOf(' ') is > 0 and int at && int.TryParse(note[(at + 1)..], out int n) && n > 0 ? n : 0;
	public readonly Marker Moved(int x, int y) => this with { point = new Point(point.X + x, point.Y + y) };
	/// <summary>Where it is when a structure of this size is placed in a mirror.</summary>
	public readonly Marker Mirrored(int width, int height, GenerateStyle style) => this with {
		point = new Point(
			style is GenerateStyle.FlipHorizon or GenerateStyle.FlipBoth ? width - point.X - size.X : point.X,
			style is GenerateStyle.FlipVertical or GenerateStyle.FlipBoth ? height - point.Y - size.Y : point.Y)
	};
	/// <summary>As in a file: door:36,20 or, if it is larger than one tile, mirage:48,7,3,5.</summary>
	public override readonly string ToString() => $"{note}:{point.X},{point.Y}" + (size == new Point(1, 1) ? "" : $",{size.X},{size.Y}");
	public static bool TryParse(string text, out Marker marker) {
		marker = default;
		int at = text.LastIndexOf(':');
		if (at < 0) {
			return false;
		}
		string[] parts = text[(at + 1)..].Split(',');
		int[] n = new int[parts.Length];
		for (int i = 0; i < parts.Length; i++) {
			if (!int.TryParse(parts[i], out n[i])) {
				return false;
			}
		}
		if (n.Length is not (2 or 4)) {
			return false;
		}
		marker = new Marker(new Point(n[0], n[1]), text[..at], n.Length == 4 ? n[2] : 1, n.Length == 4 ? n[3] : 1);
		return true;
	}
}
