using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Structures;

/// <summary>
/// Saves and places structures in game, for building rooms. Single player.
/// /room a and /room b set two corners at the cursor, /room save Name writes what is between them, /room load Name places it at the
/// cursor, with h, v or b at the end to mirror it. /room mark Note sets a mark there, or takes it away again.
/// </summary>
public class RoomCommand : ModCommand {
	static Point? a, b;

	public override string Command => "room";
	public override CommandType Type => CommandType.Chat;
	public override string Usage => "/room a | b | save Name | load Name [h|v|b] | mark Note [3x5] | clear";
	public override string Description => "Save and place structures (Land of Original)";
	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	static string Folder => Path.Join(Program.SavePathShared, "NotOriginalStructures");
	static Rectangle Area => new(Math.Min(a.Value.X, b.Value.X), Math.Min(a.Value.Y, b.Value.Y), Math.Abs(a.Value.X - b.Value.X), Math.Abs(a.Value.Y - b.Value.Y));

	public override void Action(CommandCaller caller, string input, string[] args) {
		if (Main.netMode != NetmodeID.SinglePlayer) {
			throw new UsageException("Single player only");
		}
		if (args.Length == 0) {
			throw new UsageException(Usage);
		}
		Point here = Main.MouseWorld.ToTileCoordinates();
		switch (args[0].ToLower()) {
			case "a":
			case "b":
				if (args[0].ToLower() == "a") a = here;
				else b = here;
				if (a == null || b == null) {
					caller.Reply($"Corner {args[0]}: {here.X}, {here.Y}");
					return;
				}
				caller.Reply($"{Area.Width + 1} x {Area.Height + 1} tiles");
				Outline();
				return;
			case "save" when args.Length > 1:
				if (a == null || b == null) {
					throw new UsageException("Set both corners first: /room a and /room b");
				}
				GenerationHelper.SaveToFile(Area, Path.GetFileName(args[1]) + ".txt", RoomMarks.List);
				Rectangle whole = new(Area.X, Area.Y, Area.Width + 1, Area.Height + 1);
				caller.Reply($"{RoomMarks.List.Count(m => whole.Contains(m.Area))} of {RoomMarks.List.Count} marks are in it");
				return;
			case "mark" when args.Length > 1:
				Mark(caller, args[1..], here);
				return;
			case "clear":
				caller.Reply($"{RoomMarks.List.Count} marks gone");
				RoomMarks.List.Clear();
				return;
			case "load" when args.Length > 1:
				Load(caller, args[1], args.Length > 2 ? args[2].ToLower() : "", here);
				return;
		}
		throw new UsageException(Usage);
	}

	/// <summary>door, light 2, or with a size at the end: mirage 3x5. The cursor is its top left corner.</summary>
	static void Mark(CommandCaller caller, string[] words, Point here) {
		int width = 1, height = 1;
		string[] size = words[^1].ToLower().Split('x');
		if (words.Length > 1 && size.Length == 2 && int.TryParse(size[0], out int w) && int.TryParse(size[1], out int h) && w > 0 && h > 0) {
			(width, height) = (w, h);
			words = words[..^1];
		}
		Marker mark = new(here, string.Join(' ', words), width, height);
		if (RoomMarks.List.RemoveAll(m => m.point == here && m.note == mark.note) > 0) {
			caller.Reply($"Mark {mark.note} is gone");
			return;
		}
		RoomMarks.List.Add(mark);
		caller.Reply($"Mark {mark}");
	}

	/// <summary>Your own saves come first, then the ones in the mod (with their folder: MirageHall/Doors1).</summary>
	static void Load(CommandCaller caller, string name, string mirror, Point here) {
		StructureSystem system = ModContent.GetInstance<StructureSystem>();
		string file = Path.Combine(Folder, Path.GetFileName(name) + ".txt");
		if (File.Exists(file)) {
			name = "saved/" + Path.GetFileName(name);
			using StreamReader r = new(file);
			system.LoadStructure(name, r);
		}
		Structure_XinimVer room = system.Get_Structure(name);
		if (room == null || room.Height == 0) {
			throw new UsageException($"No structure called {name}");
		}
		GenerateStyle style = mirror switch { "h" => GenerateStyle.FlipHorizon, "v" => GenerateStyle.FlipVertical, "b" => GenerateStyle.FlipBoth, _ => GenerateStyle.None };
		Rectangle rect = new(here.X, here.Y, room.Width, room.Height);
		GenerationHelper.PlaceStructure(name, rect, style);
		// Its marks come along, so a room can be changed and saved again.
		RoomMarks.List.RemoveAll(m => rect.Contains(m.point));
		RoomMarks.List.AddRange(room.Get_Marks(here, style));
		WorldGen.RangeFrame(rect.Left - 1, rect.Top - 1, rect.Right, rect.Bottom);
		caller.Reply($"{name}: {room.Width} x {room.Height} tiles");
	}

	static void Outline() {
		Rectangle r = new(Area.X * 16, Area.Y * 16, (Area.Width + 1) * 16, (Area.Height + 1) * 16);
		void Dot(int x, int y) => Dust.NewDustPerfect(new Vector2(x, y), DustID.GemDiamond, Vector2.Zero, 0, default, 1.6f).noGravity = true;
		for (int x = r.Left; x <= r.Right; x += 8) {
			Dot(x, r.Top);
			Dot(x, r.Bottom);
		}
		for (int y = r.Top; y <= r.Bottom; y += 8) {
			Dot(r.Left, y);
			Dot(r.Right, y);
		}
	}
}

/// <summary>The marks set with /room mark, in world tiles, and their picture.</summary>
public class RoomMarks : ModSystem {
	public static readonly List<Marker> List = new();
	public override void ClearWorld() => List.Clear();
	public override void PostDrawTiles() {
		if (List.Count == 0) {
			return;
		}
		SpriteBatch sb = Main.spriteBatch;
		sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		foreach (Marker mark in List) {
			Rectangle r = new(mark.point.X * 16 - (int)Main.screenPosition.X, mark.point.Y * 16 - (int)Main.screenPosition.Y, mark.size.X * 16, mark.size.Y * 16);
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Rectangle one = new(0, 0, 1, 1);
			sb.Draw(pixel, r, one, Color.Red * 0.25f);
			foreach (Rectangle side in new Rectangle[] { new(r.X, r.Y, r.Width, 2), new(r.X, r.Bottom - 2, r.Width, 2), new(r.X, r.Y, 2, r.Height), new(r.Right - 2, r.Y, 2, r.Height) }) {
				sb.Draw(pixel, side, one, Color.Red);
			}
			Terraria.Utils.DrawBorderString(sb, mark.note, new Vector2(r.X, r.Y - 18), Color.White, 0.8f);
		}
		sb.End();
	}
}
