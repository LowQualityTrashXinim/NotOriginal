using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using NotOriginal.Common.Effects;
using NotOriginal.Common.Roguelike;
using NotOriginal.Common.Structures;
using NotOriginal.Content.NPCs.Enemies;
using NotOriginal.Content.NPCs.Matriarch;
using NotOriginal.Content.Tiles.MirageHall;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// The Mirage Matriarch's dimension. Its one rule is her own tell: only what is real casts a shadow. Doors, chests, floors and
	/// enemies all come with copies, and whoever has learned to look for the shadow on the way knows how to fight her.
	/// <para>The only one whose halls lie side by side with openings between them.</para>
	/// </summary>
	public class MirageHall : HallDimension
	{
		public override int Width => 680;
		public override int Height => 240;
		const int FloorY = 150;

		protected override string[] Kinds => new[] { "Doors", "Floor", "Treasury", "Pack", "Wall" };
		public override int Boss => ModContent.NPCType<MirageMatriarch>();
		public override Color Tint => new(255, 215, 120);
		public override Motif Shape => Motif.Sand;
		public override int Music => MusicID.UndergroundDesert;
		public override ushort Brick => TileID.SandstoneBrick;
		protected override ushort Wall => WallID.SandstoneBrick;
		protected override int Gap => 0;
		protected override int[] Foes => Main.hardMode
			? new[] { ModContent.NPCType<VeilAssassin>(), ModContent.NPCType<MirageDancer>(), ModContent.NPCType<Fossilhound>() }
			: new[] { ModContent.NPCType<Scorpling>(), ModContent.NPCType<Sunbleached>(), ModContent.NPCType<Fossilhound>() };

		public static readonly List<Stretch> Stretches = new();
		static int reroll;

		public static ushort Real => (ushort)ModContent.TileType<HallStone>();
		public static ushort False => (ushort)ModContent.TileType<MirageStone>();

		static IEnumerable<Stretch> Of(Hall hall) => Stretches.Where(s => s.Hall == hall);
		static List<Thing> Of(Hall hall, ThingKind kind) => Things.Where(t => t.Hall == hall && t.Kind == kind).ToList();

		// ------------------------------------------------------------------ building

		protected override void Clear() => Stretches.Clear();

		/// <summary>These three work the same from either side.</summary>
		protected override bool CanFlip(string kind) => kind is "Floor" or "Treasury" or "Pack";

		/// <summary>Rooms line up at the floor of their openings.</summary>
		protected override int Top(Structure_XinimVer room) {
			int floor = OpeningFloor(room, 0);
			return FloorY - (floor >= 0 ? floor : OpeningFloor(room, room.Width - 1));
		}

		/// <summary>The row under the opening in this column, or -1 if it is closed.</summary>
		static int OpeningFloor(Structure_XinimVer room, int column) {
			for (int y = room.Height - 1; y >= 0; y--) if (room.Get_CurrentTileData(column * room.Height + y).Tile_Air) return y + 1;
			return -1;
		}

		protected override void Marker(Hall hall, ushort type, int x, int y) {
			if (type == TileID.SapphireGemspark) {
				Stretch s = new() { Hall = hall, Tiles = Region(hall, x, y, t => t.TileType = Real) };
				Stretches.Add(s);
				return;
			}
			if (type == TileID.TopazGemspark) Things.Add(new Thing { Kind = ThingKind.Chest, Feet = new Vector2(x * 16 + 8, y * 16), Hall = hall });
			base.Marker(hall, type, x, y);
		}

		protected override void Doors(Hall hall, UnifiedRandom rand) {
			List<Thing> doors = Of(hall, ThingKind.Door);
			if (hall.Kind == "Arena") {
				base.Doors(hall, rand);
				return;
			}
			if (doors.Count == 0) return;
			int real = rand.Next(doors.Count);
			for (int i = 0; i < doors.Count; i++) {
				doors[i].Real = i == real;
				doors[i].Leaves = hall.Kind == "Entrance" && i == real;
			}
		}

		protected override void Arrange(Hall hall, UnifiedRandom rand) {
			if (hall.Kind != "Entrance") hall.Enter = new Point(hall.Area.X + 2, FloorY);
			List<Thing> chests = Of(hall, ThingKind.Chest);
			if (chests.Count > 0) {
				int real = rand.Next(chests.Count);
				for (int i = 0; i < chests.Count; i++) chests[i].Real = i == real;
			}
			List<Stretch> mine = Of(hall).OrderBy(s => s.Tiles.Left).ToList();
			if (hall.Kind == "Wall" && mine.Count > 0) mine[rand.Next(mine.Count)].Set(false);
			if (hall.Kind == "Floor" && mine.Count > 0) {
				// Never two in a row, so whoever sees them can always jump.
				int first = rand.Next(2);
				for (int i = first; i < mine.Count; i++) {
					if ((i == first || rand.NextBool(3, 5)) && (i == 0 || mine[i - 1].Real)) mine[i].Set(false);
				}
			}
			if (Gated(hall)) Gate(hall, true);
		}

		static bool Gated(Hall hall) => hall.Kind is "Doors" or "Treasury" or "Pack";

		/// <summary>Closes or opens the way out of a hall, on its right side.</summary>
		public static void Gate(Hall hall, bool closed) => Fill(new Rectangle(hall.Area.Right - 3, FloorY - 5, 2, 5), closed ? TileID.GoldBrick : -1);

		// ------------------------------------------------------------------ halls

		public override bool Locks(Hall hall) => false;

		public override void Update(Hall hall, Player p) {
			if (hall.Kind == "Pack" && !hall.Solved && !Alive(hall)) Solve(hall);
		}

		protected override void OnSolve(Hall hall) {
			Gate(hall, false);
			Vector2 gate = new((hall.Area.Right - 2) * 16, (FloorY - 2.5f) * 16);
			SoundEngine.PlaySound(SoundID.Item37, gate);
			Fx.Burst(gate, 70f, Tint, Shape);
		}

		/// <summary>Real enemies left.</summary>
		static bool Alive(Hall hall) => hall.Foes.Any(i => Main.npc[i].active && Main.npc[i].GetGlobalNPC<HallNPC>().leads);

		/// <summary>One real enemy and two copies of it, in any order.</summary>
		protected override void Pack(Hall hall, Vector2 at) {
			int type = Main.rand.Next(Foes), real = Main.rand.Next(3);
			NPC[] pack = new NPC[3];
			for (int i = 0; i < 3; i++) {
				pack[i] = Spawn(hall, type, at + new Vector2((i - 1) * 40f, 0f));
				if (pack[i] == null) return;
			}
			for (int i = 0; i < 3; i++) {
				HallNPC h = pack[i].GetGlobalNPC<HallNPC>();
				(h.leads, h.copy, h.leader, h.kind) = (i == real, i != real, pack[real].whoAmI, type);
			}
			Fx.Burst(at - new Vector2(0f, 24f), 60f, Tint, Shape);
		}

		public override bool Use(Thing t, Player p) {
			if (t.Kind == ThingKind.Chest) {
				Chest(t, p);
				return true;
			}
			if (t.Kind != ThingKind.Door || t.Leaves) return false;
			if (t.Real) {
				Solve(t.Hall);
				return false;
			}
			CombatText.NewText(p.getRect(), Color.White, Text("FalseDoor"));
			if (t.Hall.Kind == "Entrance") {
				HallSystem.Vanish(this, t);
				return true;
			}
			// Back to the start of the hall with a pack at your heels, and the doors trade places.
			List<Thing> doors = Of(t.Hall, ThingKind.Door);
			Thing real = Main.rand.Next(doors);
			foreach (Thing d in doors) d.Real = d == real;
			Fx.Burst(t.Feet - new Vector2(0f, 24f), 80f, Tint, Shape);
			HallSystem.Move(this, p, t.Hall.Enter);
			if (t.Hall.Foes.Count(i => Main.npc[i].active && Main.npc[i].GetGlobalNPC<HallNPC>().leads) < 2) Pack(t.Hall, new Vector2(t.Hall.Area.Center.X * 16, FloorY * 16));
			return true;
		}

		void Chest(Thing t, Player p) {
			IEntitySource source = new EntitySource_WorldEvent("Dimension");
			if (!t.Real) {
				CombatText.NewText(p.getRect(), Color.White, Text("FalseChest"));
				HallSystem.Vanish(this, t);
				for (int i = 0; i < 3; i++) {
					// Hostile projectiles deal double: 10 here is 20 in Normal mode, as in her fight.
					Projectile.NewProjectile(source, t.Feet - new Vector2(0f, 24f), new Vector2(4f, 0f).RotatedBy(-0.6f - i), ModContent.ProjectileType<HomingScarab>(), 10, 0f, Main.myPlayer, 0f, p.whoAmI);
				}
				return;
			}
			t.Used = true;
			SoundEngine.PlaySound(SoundID.Unlock, t.Feet);
			Fx.Burst(t.Feet - new Vector2(0f, 20f), 60f, Tint, Motif.Coin);
			int tier = DimensionReward.Tier;
			p.QuickSpawnItem(source, RunLoot.HealPotion(tier, Main.rand), 5);
			for (int i = 0; i < 2; i++) p.QuickSpawnItem(source, RunLoot.BuffPotion(tier, Main.rand), 2);
			p.QuickSpawnItem(source, ItemID.GoldCoin, 2 + tier);
			foreach (Thing other in Of(t.Hall, ThingKind.Chest)) if (!other.Used) HallSystem.Vanish(this, other);
			Solve(t.Hall);
		}

		// ------------------------------------------------------------------ the fight

		/// <summary>Every 8 seconds half of the platforms trade places with mirages. The ones about to change shimmer for a second.</summary>
		public override void Fight(Hall hall, Player p, NPC boss, int ticks) {
			const int Every = 480;
			if (ticks == 1) reroll = 0;
			reroll++;
			if (reroll == Every - 60) foreach (Stretch s in Of(hall)) s.Next = Main.rand.NextBool();
			if (reroll > Every - 60 && reroll % 4 == 0) {
				foreach (Stretch s in Of(hall)) {
					if (s.Next != s.Real) Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(s.World), DustID.Sand, new Vector2(0f, -0.6f), 80).noGravity = true;
				}
			}
			if (reroll < Every) return;
			reroll = 0;
			foreach (Stretch s in Of(hall)) {
				// Not while you are inside it.
				if (s.Next != s.Real && !(s.Next && s.World.Intersects(p.Hitbox))) s.Set(s.Next);
			}
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.4f, Pitch = 0.4f }, p.Center);
		}

		public override void FightEnds(Hall hall, Player p) {
			foreach (Stretch s in Of(hall)) if (!s.Real && !s.World.Intersects(p.Hitbox)) s.Set(true);
		}

		// ------------------------------------------------------------------ drawing

		/// <summary>The same shadow the real Matriarch has.</summary>
		public static void Shadow(SpriteBatch sb, Vector2 bottom, float width) =>
			sb.Draw(TextureAssets.MagicPixel.Value, bottom - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.Black * 0.4f, 0f, new Vector2(0.5f, 0.5f), new Vector2(width, 6f), SpriteEffects.None, 0f);

		public override void Draw(SpriteBatch sb, Rectangle view) {
			foreach (Stretch s in Stretches) {
				Rectangle w = s.World;
				if (!s.Real || !view.Intersects(w)) continue;
				// Floors throw it down, plugs in a tunnel to the side you come from.
				if (s.Tiles.Width >= s.Tiles.Height) Shadow(sb, new Vector2(w.Center.X, w.Bottom + 5), w.Width - 6);
				else Shadow(sb, new Vector2(w.Left - 26, w.Bottom - 2), 48f);
			}
			foreach (Thing t in Things) if (t.Real && !t.Hidden && !(t.Used && t.Kind != ThingKind.Chest)) Shadow(sb, t.Feet + new Vector2(0f, 3f), t.Kind == ThingKind.Door ? 52f : 40f);
		}

		/// <summary>Chests. The second frame is an open one.</summary>
		public override void DrawThing(SpriteBatch sb, Thing t, Color light) {
			if (t.Used && !t.Real) return;
			Texture2D tex = HallSystem.Art("HallChest");
			HallSystem.Stand(sb, tex, t.Feet, light, new Rectangle(0, t.Used ? tex.Height / 2 : 0, tex.Width, tex.Height / 2));
		}
	}

	/// <summary>Stone that may not be there: HallStone holds you, MirageStone doesn't, and they look the same.</summary>
	public class Stretch
	{
		public Hall Hall;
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
