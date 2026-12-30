using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Structures;

/// <summary>
/// Saves and places structures in game, for building rooms. Single player.
/// /room a and /room b set two corners at the cursor, /room save Name writes what is between them, /room load Name places it at the
/// cursor, with h, v or b at the end to mirror it.
/// </summary>
public class RoomCommand : ModCommand {
	static Point? a, b;

	public override string Command => "room";
	public override CommandType Type => CommandType.Chat;
	public override string Usage => "/room a | b | save Name | load Name [h|v|b]";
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
				GenerationHelper.SaveToFile(Area, Path.GetFileName(args[1]) + ".txt");
				return;
			case "load" when args.Length > 1:
				Load(caller, args[1], args.Length > 2 ? args[2].ToLower() : "", here);
				return;
		}
		throw new UsageException(Usage);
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
