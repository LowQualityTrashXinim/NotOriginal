using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;
using NotOriginal.Common.Effects;
using NotOriginal.Common.Structures;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// A dimension made of rooms: an entrance, halls and the boss's arena, each from a structure file (docs/STRUCTURES.md).
	/// This part builds them and knows about doors, packs, the fight and the reward; <see cref="HallSystem"/> runs it. A dimension
	/// adds its one rule by overriding what it needs.
	/// </summary>
	public abstract class HallDimension : Dimension
	{
		public static readonly List<Hall> Halls = new();
		public static readonly List<Thing> Things = new();

		public static HallDimension Here => SubworldSystem.Current as HallDimension;

		// ------------------------------------------------------------------ what it is

		// Terraria keeps track of a world in sections of 200 x 150.
		public override int Width => 1000;
		public override int Height => 300;
		public override List<GenPass> Tasks => new() { new Pass(this) };

		/// <summary>The halls between the entrance and the arena. A room file belongs to the hall its name starts with.</summary>
		protected abstract string[] Kinds { get; }
		public abstract int Boss { get; }
		public abstract Color Tint { get; }
		public abstract Motif Shape { get; }
		public abstract int Music { get; }
		public abstract ushort Brick { get; }
		protected abstract ushort Wall { get; }
		/// <summary>Enemies of its packs.</summary>
		protected abstract int[] Foes { get; }
		/// <summary>Blocks between two halls: enough that you never see the next one.</summary>
		protected virtual int Gap => 14;

		protected virtual IEnumerable<string> Route(UnifiedRandom rand) => Kinds.OrderBy(_ => rand.Next());
		protected virtual bool CanFlip(string kind) => true;

		public string Text(string key) => Language.GetTextValue($"Mods.NotOriginal.Dimensions.{Name}.{key}");
		public static string Common(string key) => Language.GetTextValue("Mods.NotOriginal.Dimensions." + key);

		// ------------------------------------------------------------------ building

		class Pass : GenPass
		{
			readonly HallDimension d;
			public Pass(HallDimension d) : base(d.Name, 1) => this.d = d;

			protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
				progress.Message = d.DisplayName.Value;
				Main.worldSurface = 20;
				Main.rockLayer = 30;
				Main.dayTime = false;
				Main.time = 12000;
				// Subworld Library seeds its dice with the world's seed, which would build the same halls every time.
				d.Build(new UnifiedRandom());
			}
		}

		public void Build(UnifiedRandom rand) {
			Halls.Clear();
			Things.Clear();
			Clear();
			for (int x = 0; x < Main.maxTilesX; x++) {
				for (int y = 0; y < Main.maxTilesY; y++) {
					Tile t = Main.tile[x, y];
					t.HasTile = true;
					t.TileType = Brick;
					t.WallType = Wall;
				}
			}
			int at = 60;
			foreach (string kind in new[] { "Entrance" }.Concat(Route(rand)).Append("Arena").ToArray()) Place(kind, ref at, rand);
		}

		/// <summary>Any file whose name starts with the kind will do, so new ones join in by themselves.</summary>
		void Place(string kind, ref int x, UnifiedRandom rand) {
			List<Structure_XinimVer> rooms = ModContent.GetInstance<StructureSystem>().list_Structure.Where(s => s.Get_FilePath.StartsWith($"{Name}/{kind}") && s.Width > 0).ToList();
			if (rooms.Count == 0) {
				Mod.Logger.Error($"{Name} has no room for {kind}. Did its file fail to load?");
				return;
			}
			Structure_XinimVer room = rooms[rand.Next(rooms.Count)];
			Hall hall = new() { Kind = kind, Area = new Rectangle(x, Top(room), room.Width, room.Height) };
			hall.Enter = new Point(x + 2, hall.Area.Bottom - 6);
			hall.Flipped = kind != "Entrance" && CanFlip(kind) && rand.NextBool();
			GenerateStyle style = hall.Flipped ? GenerateStyle.FlipHorizon : GenerateStyle.None;
			GenerationHelper.PlaceStructure(room.Get_FilePath, hall.Area, style);
			Halls.Add(hall);
			foreach (Marker m in room.Get_Marks(hall.Area.Location, style).OrderBy(m => m.Number).ThenBy(m => m.point.X).ThenBy(m => m.point.Y)) Mark(hall, m);
			if (Closed) Rescue(hall, room.Get_FilePath);
			if (kind == "Entrance") (Main.spawnTileX, Main.spawnTileY) = (hall.Enter.X, hall.Enter.Y);
			Doors(hall, rand);
			Arrange(hall, rand);
			x += room.Width + Gap;
		}

		/// <summary>The row its top goes to.</summary>
		protected virtual int Top(Structure_XinimVer room) => 230 - room.Height;

		/// <summary>Marked stretches (cap, slab, gate) are made of this block. <see cref="Hall.Regions"/> has them.</summary>
		protected virtual ushort RegionBlock => Brick;

		/// <summary>Marks in a room file say what belongs there (docs/STRUCTURES.md).</summary>
		protected virtual void Mark(Hall hall, Marker mark) {
			(int x, int y) = (mark.point.X, mark.point.Y);
			// Most things stand on their block, others hang in the middle of it.
			Vector2 on = new(x * 16 + 8, y * 16), inside = on + new Vector2(0f, 8f);
			switch (mark.Name) {
				case "door": Things.Add(new Thing { Kind = ThingKind.Door, Feet = on, Hall = hall }); break;
				case "pack": hall.Packs.Add(mark.point); break;
				case "pedestal": Things.Add(new Thing { Kind = ThingKind.Pedestal, Feet = on, Hall = hall, Hidden = true }); break;
				case "arrive":
					hall.Enter = mark.point;
					hall.HasEnter = true;
					break;
				case "brazier" or "shell" or "plate" or "lamp": hall.Spots.Add(on); break;
				case "bell" or "pod" or "page" or "light" or "seal":
					hall.Air.Add(inside);
					hall.Numbered |= mark.Number > 0;
					break;
				case "cap" or "slab" or "gate":
					Fill(mark.Area, RegionBlock);
					hall.Regions.Add(mark.Area);
					break;
				default: Mod.Logger.Warn($"{Name}, {hall.Kind}: nothing is called \"{mark.note}\""); break;
			}
		}

		/// <summary>Halls are apart from each other, and doors are the only way on.</summary>
		protected virtual bool Closed => true;

		/// <summary>A room without arrive or door would trap you. It gets them somewhere, and the log says so.</summary>
		void Rescue(Hall hall, string file) {
			Rectangle a = hall.Area;
			bool Solid(int x, int y) => Main.tile[x, y].HasTile && Main.tileSolid[Main.tile[x, y].TileType];
			bool Stands(int x, int y) => Solid(x, y) && Enumerable.Range(1, 3).All(up => Enumerable.Range(-1, 3).All(side => !Solid(x + side, y - up)));
			if (!hall.HasEnter) {
				Mod.Logger.Warn($"{file} has no mark called arrive");
				for (int i = 0; i < a.Width * a.Height; i++) {
					(int x, int y) = (a.X + i / a.Height, a.Bottom - 1 - i % a.Height);
					if (x <= a.Left || x >= a.Right - 1 || y < a.Top + 3 || !Stands(x, y)) continue;
					hall.Enter = new Point(x, y);
					break;
				}
			}
			if (Things.Any(t => t.Hall == hall && t.Kind == ThingKind.Door)) return;
			Mod.Logger.Warn($"{file} has no mark called door");
			Things.Add(new Thing { Kind = ThingKind.Door, Feet = hall.Enter.ToWorldCoordinates(8f, 0f), Hall = hall });
		}

		/// <summary>In the entrance the door on the left leads home. In the arena the only one does, once the fight is won.</summary>
		protected virtual void Doors(Hall hall, UnifiedRandom rand) {
			List<Thing> doors = Things.Where(t => t.Hall == hall && t.Kind == ThingKind.Door).OrderBy(t => t.Feet.X).ToList();
			foreach (Thing d in doors) {
				d.Leaves = hall.Kind == "Arena" || hall.Kind == "Entrance" && d == doors[0];
				d.Hidden = hall.Kind == "Arena";
			}
		}

		/// <summary>Fills a rectangle with a block, or empties it. While playing.</summary>
		protected static void Fill(Rectangle r, int type) {
			for (int i = r.Left; i < r.Right; i++) {
				for (int j = r.Top; j < r.Bottom; j++) {
					Tile t = Main.tile[i, j];
					t.HasTile = type >= 0;
					if (type < 0) continue;
					t.TileType = (ushort)type;
					t.Slope = SlopeType.Solid;
					t.IsHalfBlock = false;
				}
			}
			if (!WorldGen.generatingWorld) WorldGen.RangeFrame(r.Left - 1, r.Top - 1, r.Right, r.Bottom);
		}

		protected static Rectangle ToWorld(Rectangle r) => new(r.X * 16, r.Y * 16, r.Width * 16, r.Height * 16);

		// ------------------------------------------------------------------ for the rule of each dimension

		/// <summary>Forget everything about the last visit.</summary>
		protected virtual void Clear() { }
		/// <summary>After a room's marks were read.</summary>
		protected virtual void Arrange(Hall hall, UnifiedRandom rand) { }
		/// <summary>You came into a hall for the first time.</summary>
		public virtual void Enter(Hall hall, Player p) {
			foreach (Point at in hall.Packs) Pack(hall, at.ToWorldCoordinates(8f, 0f));
		}
		/// <summary>Every tick, for the hall you are in.</summary>
		public virtual void Update(Hall hall, Player p) {
			if (hall.Kind == "Pack" && hall.Clock > 30 && !hall.Solved && !AnyFoes(hall)) Solve(hall);
		}
		/// <summary>Every tick of the fight. ticks counts from its start.</summary>
		public virtual void Fight(Hall arena, Player p, NPC boss, int ticks) { }
		/// <summary>The fight is over, won or not: put the arena back in order.</summary>
		public virtual void FightEnds(Hall arena, Player p) { }
		/// <summary>You were moved: a door, a respawn.</summary>
		public virtual void Moved(Player p) { }
		/// <summary>A door that has to be opened by solving its hall first.</summary>
		public virtual bool Locks(Hall hall) => hall.Kind is not ("Entrance" or "Arena");
		/// <summary>Whether Down does something here. Some things only have to be touched or stood on.</summary>
		public virtual bool Usable(Thing t) => true;
		/// <summary>Something was used with Down. True if that was all there is to it.</summary>
		public virtual bool Use(Thing t, Player p) => false;
		/// <summary>Down, with nothing to use nearby.</summary>
		public virtual void Press(Hall hall, Player p) { }
		/// <summary>Behind projectiles and players, in front of enemies.</summary>
		public virtual void Draw(SpriteBatch sb, Rectangle view) { }
		public virtual void DrawThing(SpriteBatch sb, Thing t, Color light) { }
		public virtual string Prompt(Thing t) => "";

		/// <summary>Two enemies at once.</summary>
		protected virtual void Pack(Hall hall, Vector2 at) {
			for (int i = -1; i <= 1; i += 2) Spawn(hall, Main.rand.Next(Foes), at + new Vector2(i * 24f, 0f));
			Fx.Burst(at - new Vector2(0f, 24f), 60f, Tint, Shape);
		}

		/// <summary>This source never becomes an elite: a special look would give away which one is real in the Mirage Hall.</summary>
		protected static NPC Spawn(Hall hall, int type, Vector2 at) {
			int id = NPC.NewNPC(new EntitySource_WorldEvent("EliteGhost"), (int)at.X, (int)at.Y, type);
			if (id >= Main.maxNPCs) return null;
			hall.Foes.Add(id);
			Main.npc[id].GetGlobalNPC<HallNPC>().mine = true;
			return Main.npc[id];
		}

		public static bool AnyFoes(Hall hall) => hall.Foes.Any(i => Main.npc[i].active && Main.npc[i].TryGetGlobalNPC(out HallNPC h) && h.mine);

		public void Solve(Hall hall) {
			if (hall.Solved) return;
			hall.Solved = true;
			OnSolve(hall);
			CombatText.NewText(Main.LocalPlayer.getRect(), Tint, Common("Opens"));
		}

		protected virtual void OnSolve(Hall hall) {
			foreach (Thing d in Things) if (d.Hall == hall && d.Kind == ThingKind.Door) Fx.Arrive(d.Feet - new Vector2(0f, 28f), 44f, Tint, Shape);
			Terraria.Audio.SoundEngine.PlaySound(SoundID.Unlock, Main.LocalPlayer.Center);
		}

		protected static Thing AddThing(Hall hall, Vector2 feet, int number = 0) {
			Thing t = new() { Kind = ThingKind.Own, Feet = feet, Hall = hall, Item = number };
			Things.Add(t);
			return t;
		}

		protected static List<Thing> Own(Hall hall) => Things.Where(t => t.Hall == hall && t.Kind == ThingKind.Own).ToList();

		/// <summary>A strike of the place itself against a boss: a share of its life, and it stands still for a while.</summary>
		protected void Stagger(NPC boss, float share, int ticks) {
			boss.SimpleStrikeNPC((int)(boss.lifeMax * share) + boss.defense / 2, 0);
			if (boss.active) boss.GetGlobalNPC<HallNPC>().stunned = ticks;
			Fx.Burst(boss.Center, 150f, Tint, Shape);
			Fx.Shake(boss.Center, 5f);
		}

		/// <summary>Damage of the place itself: a share of max life that ignores defense and can't be dodged. Hits once per immunity.</summary>
		protected bool Sting(Player p, float share) {
			if (p.immune || p.dead) return false;
			p.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral(string.Format(Text("Death"), p.name))), Math.Max(1, (int)(p.statLifeMax2 * share)), 0, dodgeable: false, armorPenetration: 9999f, knockback: 0f);
			return true;
		}
	}

	public class Hall
	{
		public string Kind;
		public Rectangle Area;
		/// <summary>The floor block you stand on when you come in.</summary>
		public Point Enter;
		public List<Point> Packs = new();
		public bool Entered, Solved, Flipped;
		/// <summary>The lights have numbers, and are in that order already.</summary>
		public bool Numbered;
		/// <summary>Its room says where you arrive.</summary>
		public bool HasEnter;
		/// <summary>Ticks since you came in. Stands still while you are elsewhere.</summary>
		public int Clock;
		/// <summary>What was marked: stretches (in blocks), spots on the ground and in the air (in the world).</summary>
		public List<Rectangle> Regions = new();
		public List<Vector2> Spots = new(), Air = new();
		/// <summary>Npc numbers of its enemies.</summary>
		public List<int> Foes = new();
	}

	public enum ThingKind { Door, Chest, Pedestal, Own }

	/// <summary>Something that stands in a hall and is used with Down.</summary>
	public class Thing
	{
		public ThingKind Kind;
		public Vector2 Feet;
		public Hall Hall;
		/// <summary>In the Mirage Hall only real things cast a shadow. Elsewhere everything is real.</summary>
		public bool Real = true;
		public bool Hidden, Used;
		/// <summary>A door out of the dimension.</summary>
		public bool Leaves;
		/// <summary>What lies on a pedestal, or a number of the dimension's own.</summary>
		public int Item;
	}
}
