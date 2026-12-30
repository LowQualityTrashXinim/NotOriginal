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
using NotOriginal.Common.Utilities;
using NotOriginal.Content.NPCs.Enemies;
using NotOriginal.Content.NPCs.Cartographer;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// The Cartographer's dimension. Its one rule is his triangulation in your hands: Down sets a pin, each pin says how far the nearest
	/// undrawn thing is, and what three pins enclose becomes real. Around him, it pins him to the map.
	/// </summary>
	public class BlankPage : HallDimension
	{
		protected override string[] Kinds => new[] { "Survey", "Seals", "Drift", "Pack" };
		public override int Boss => ModContent.NPCType<Cartographer>();
		public override Color Tint => new(70, 150, 235);
		public override Motif Shape => Motif.Star;
		public override int Music => MusicID.Space;
		public override ushort Brick => TileID.MarbleBlock;
		protected override ushort Wall => WallID.MarbleBlock;
		protected override Vector3 Light => new(0.66f, 0.7f, 0.78f);
		// None that fly through walls: nobody can set a pin in there.
		protected override int[] Foes => new[] { ModContent.NPCType<Surveyor>(), ModContent.NPCType<Mapwraith>(), ModContent.NPCType<Riftweaver>() };

		/// <summary>Two pins can't be further apart than this, in blocks: you have to know where to put them.</summary>
		public const float Reach = 26f;
		const int Drifts = 3;

		static readonly List<Vector2> pins = new();
		static Vector2[] drawn = Array.Empty<Vector2>();
		static int fresh, rest;
		static Hall current;

		protected override void Clear() => Lift();
		public override void Moved(Player p) => Lift();

		static void Lift() {
			pins.Clear();
			(fresh, rest) = (0, 0);
		}

		public override bool Locks(Hall hall) => hall.Kind is "Drift" or "Pack" || hall.Kind == "Seals" && Own(hall).Count > 0;

		protected override void Doors(Hall hall, UnifiedRandom rand) {
			base.Doors(hall, rand);
			if (hall.Kind != "Survey") return;
			// One of the places it could be.
			List<Thing> doors = Things.Where(t => t.Hall == hall && t.Kind == ThingKind.Door).ToList();
			Thing real = doors[rand.Next(doors.Count)];
			Things.RemoveAll(t => doors.Contains(t) && t != real);
			real.Hidden = true;
		}

		protected override void Arrange(Hall hall, UnifiedRandom rand) {
			if (hall.Kind == "Seals") foreach (Vector2 at in hall.Air.OrderBy(_ => rand.Next()).Take(3).ToList()) AddThing(hall, at).Hidden = true;
			if (hall.Kind == "Drift") AddThing(hall, hall.Area.Center.ToWorldCoordinates()).Hidden = true;
		}

		protected override void Pack(Hall hall, Vector2 at) {
			int before = hall.Foes.Count;
			base.Pack(hall, at);
			for (int i = before; i < hall.Foes.Count; i++) Main.npc[hall.Foes[i]].GetGlobalNPC<HallNPC>().unmapped = true;
		}

		public override void Update(Hall hall, Player p) {
			base.Update(hall, p);
			current = hall;
			if (fresh > 0) fresh--;
			if (rest > 0) rest--;
			if (hall.Kind != "Drift" || hall.Solved) return;
			Thing star = Own(hall)[0];
			star.Feet = Star(hall, hall.Clock, star.Item);
			// It shows itself for a moment every time it was drawn.
			star.Hidden = fresh == 0;
		}

		/// <summary>Where the wandering star is. Each time it was caught it starts from somewhere else.</summary>
		public static Vector2 Star(Hall hall, int clock, int caught) {
			Rectangle a = ToWorld(hall.Area);
			float t = clock * 0.0035f + caught * 2.4f;
			return new Vector2(a.Center.X + (float)Math.Sin(t) * (a.Width / 2 - 160), hall.Enter.Y * 16 - 170f + (float)Math.Sin(t * 2.3f) * 110f);
		}

		/// <summary>Places still to be drawn in this hall.</summary>
		static IEnumerable<Vector2> Undrawn(Hall hall) => Things.Where(t => t.Hall == hall && t.Hidden && hall.Kind != "Arena").Select(t => t.Kind == ThingKind.Door ? t.Feet - new Vector2(0f, 30f) : t.Feet);

		public override void Press(Hall hall, Player p) {
			if (pins.Count > 0 && pins.Any(q => Vector2.Distance(q, p.Center) > Reach * 16f)) {
				pins.Clear();
				CombatText.NewText(p.getRect(), Color.White, Text("TooFar"));
			}
			pins.Add(p.Center);
			SoundEngine.PlaySound(SoundID.Item149 with { Pitch = pins.Count * 0.2f }, p.Center);
			Fx.Burst(p.Center, 30f, Tint, Shape);
			if (pins.Count < 3) return;
			drawn = pins.ToArray();
			pins.Clear();
			fresh = 60;
			for (int i = 0; i < 3; i++) Fx.Ray(drawn[i], drawn[(i + 1) % 3], Tint, Shape);
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f }, p.Center);
			Draw(hall, p);
		}

		/// <summary>Whatever lies inside the three pins is on the map now.</summary>
		void Draw(Hall hall, Player p) {
			foreach (Thing t in Things) {
				if (t.Hall != hall || !t.Hidden || hall.Kind == "Arena") continue;
				if (!Holds(drawn, t.Kind == ThingKind.Door ? t.Feet - new Vector2(0f, 30f) : t.Feet, 24f)) continue;
				Fx.Arrive(t.Feet, 60f, Tint, Shape);
				if (hall.Kind == "Drift") {
					if (++t.Item >= Drifts) Solve(hall);
					else CombatText.NewText(p.getRect(), Tint, $"{t.Item}/{Drifts}");
				}
				else t.Hidden = false;
			}
			if (hall.Kind == "Seals" && Own(hall).All(t => !t.Hidden)) Solve(hall);
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.friendly || !Holds(drawn, npc.Center, npc.width / 2f + 8f)) continue;
				HallNPC h = npc.GetGlobalNPC<HallNPC>();
				if (h.unmapped) {
					(h.unmapped, npc.dontTakeDamage) = (false, false);
					Fx.Burst(npc.Center, 60f, Tint, Shape);
				}
				else if (npc.type == Boss && rest == 0) {
					rest = 600;
					Stagger(npc, 0.04f, 180);
					CombatText.NewText(npc.getRect(), Tint, Text("Pinned"));
				}
				else if (!npc.boss) npc.SimpleStrikeNPC(Math.Max(1, npc.lifeMax / 5), 0);
			}
		}

		/// <summary>Inside, or so close to an edge that it sticks out over it. In a corner of a room there is no space for pins around it.</summary>
		static bool Holds(Vector2[] t, Vector2 at, float reach) {
			for (int i = 0; i < 3; i++) if (Vector2.Distance(at, at.ClosestPointOnLine(t[i], t[(i + 1) % 3])) < reach) return true;
			return Inside(t, at);
		}

		public static bool Inside(Vector2[] t, Vector2 at) {
			float Side(Vector2 a, Vector2 b) => (b.X - a.X) * (at.Y - a.Y) - (b.Y - a.Y) * (at.X - a.X);
			float a = Side(t[0], t[1]), b = Side(t[1], t[2]), c = Side(t[2], t[0]);
			return a > 0f && b > 0f && c > 0f || a < 0f && b < 0f && c < 0f;
		}

		/// <summary>A locked door has nothing to say here: Down next to it sets a pin like anywhere else.</summary>
		public override bool Usable(Thing t) => t.Kind != ThingKind.Own && (t.Kind != ThingKind.Door || !Locks(t.Hall) || t.Hall.Solved);

		public override void Draw(SpriteBatch sb, Rectangle view) {
			Texture2D pin = HallSystem.Art("BlankPagePin");
			for (int i = 0; i < pins.Count; i++) {
				Vector2 at = pins[i];
				for (int j = 0; j < i; j++) W5.DrawLine(pins[j], at, Tint * 0.8f, 2f);
				Fx.DrawGlow(sb, at, 30f, Tint, 0.5f);
				HallSystem.Stand(sb, pin, at + new Vector2(0f, 4f), Color.White);
				List<Vector2> left = current == null ? new() : Undrawn(current).ToList();
				if (left.Count > 0) HallSystem.Say(sb, $"{left.Min(u => Vector2.Distance(u, at)) / 16f:F0}", at - new Vector2(0f, 58f), Color.White, 1.1f);
			}
			// The third side, while you walk to the last corner. Red when it is too far.
			if (pins.Count > 0) {
				Vector2 me = Main.LocalPlayer.Center;
				Color c = pins.Any(q => Vector2.Distance(q, me) > Reach * 16f) ? new Color(255, 90, 80) : Tint;
				foreach (Vector2 q in pins) W5.DrawLine(q, me, c * 0.35f, 2f);
			}
			if (fresh > 0) for (int i = 0; i < 3; i++) W5.DrawLine(drawn[i], drawn[(i + 1) % 3], Tint * (fresh / 60f), 5f);
		}

		public override void DrawThing(SpriteBatch sb, Thing t, Color light) {
			Texture2D tex = HallSystem.Art("BlankPageSeal");
			Fx.DrawGlow(sb, t.Feet, 44f, Tint, 0.7f);
			HallSystem.Stand(sb, tex, t.Feet + new Vector2(0f, tex.Height / 2), Color.White);
		}
	}
}
