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
using NotOriginal.Content.Buffs;
using NotOriginal.Content.NPCs.Penumbra;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// Penumbra's dimension. Its one rule is her dark half, all the time: only light is safe. Some lights move, some blink, some have to
	/// be lit and burn down.
	/// </summary>
	public class Totality : HallDimension
	{
		protected override string[] Kinds => new[] { "Procession", "Lamps", "Crossing", "Pack" };
		public override int Boss => ModContent.NPCType<Penumbra>();
		public override Color Tint => new(255, 205, 120);
		public override Motif Shape => Motif.Moon;
		public override int Music => MusicID.Eclipse;
		public override ushort Brick => TileID.GraniteBlock;
		protected override ushort Wall => WallID.GraniteBlock;
		protected override int[] Foes => new[] { ModContent.NPCType<DuskStalker>(), ModContent.NPCType<UmbraBat>(), ModContent.NPCType<CoronaWisp>() };

		/// <summary>Every light: x, y and radius. A new array each time, because lighting reads it from other threads.</summary>
		static Vector3[] lights = Array.Empty<Vector3>();
		static readonly List<Vector3> next = new();
		static int darkFor;

		public const int LampBurns = 1200, FightLampBurns = 1500, Blink = 150, Overlap = 45;

		/// <summary>In this dimension, and inside a light.</summary>
		public static bool Lit(Vector2 at) => Here is Totality && In(at);
		static bool In(Vector2 at) => lights.Any(l => Vector2.DistanceSquared(at, new Vector2(l.X, l.Y)) < l.Z * l.Z);

		public override bool GetLight(Tile tile, int x, int y, ref FastRandom rand, ref Vector3 color) {
			float best = 0f;
			foreach (Vector3 l in lights) {
				float dx = x * 16 + 8 - l.X, dy = y * 16 + 8 - l.Y, d = dx * dx + dy * dy;
				// Clearly brighter inside than out, so the edge can be seen.
				if (d < l.Z * l.Z) best = Math.Max(best, 1f - 0.4f * d / (l.Z * l.Z));
			}
			color = best > 0f ? new Vector3(0.95f, 0.85f, 0.65f) * best : new Vector3(0.12f, 0.1f, 0.2f);
			return true;
		}

		protected override void Clear() {
			lights = Array.Empty<Vector3>();
			darkFor = 0;
		}

		public override bool Locks(Hall hall) => hall.Kind is "Lamps" or "Pack";
		public override void Moved(Player p) => darkFor = -60;

		protected override void Arrange(Hall hall, UnifiedRandom rand) {
			if (!hall.Numbered) hall.Air = hall.Air.OrderBy(a => hall.Flipped ? -a.X : a.X).ToList();
			foreach (Vector2 at in hall.Spots) AddThing(hall, at, hall.Kind == "Arena" ? 1 : 0);
		}

		static void Shine(Vector2 at, float radius) => next.Add(new Vector3(at, radius));

		public override void Update(Hall hall, Player p) {
			base.Update(hall, p);
			next.Clear();
			Vector2 start = hall.Enter.ToWorldCoordinates(8f, -30f);
			bool safe = hall.Kind == "Entrance" || hall.Kind == "Arena" && !HallSystem.Fighting || hall.Solved;
			if (safe) Shine(p.Center, 3000f);
			else if (hall.Kind != "Arena") Shine(start, 150f);
			foreach (Thing t in Things) if (t.Hall == hall && t.Kind == ThingKind.Door && !t.Hidden) Shine(t.Feet - new Vector2(0f, 30f), 90f);
			switch (hall.Kind) {
				case "Procession" when hall.Air.Count > 0: Shine(Walk(hall, hall.Clock), 140f); break;
				case "Crossing":
					for (int i = 0; i < hall.Air.Count; i++) if (Blinks(i, hall.Clock)) Shine(hall.Air[i], 130f);
					break;
				case "Pack":
					for (int i = 0; i < 2; i++) Shine(Wander(hall, hall.Clock, i), 160f);
					break;
				case "Lamps" when !hall.Solved: Lamps(hall, LampBurns); break;
				case "Arena" when HallSystem.Fighting: Lamps(hall, FightLampBurns); break;
			}
			if (hall.Kind == "Lamps" && !hall.Solved && Own(hall).All(t => t.Item > 0)) Solve(hall);
			if (HallSystem.Fighting) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.ModNPC is not Penumbra her) continue;
					Shine(npc.Center, 120f);
					next.AddRange(her.Circles);
				}
			}
			lights = next.ToArray();
			// Half a second to get back in.
			darkFor = In(p.Center) ? Math.Min(darkFor, 0) : darkFor + 1;
			if (darkFor > 30) p.AddBuff(ModContent.BuffType<Umbral>(), 2);
		}

		void Lamps(Hall hall, int burns) {
			foreach (Thing t in Own(hall)) {
				if (t.Item <= 0) continue;
				t.Item--;
				Shine(t.Feet - new Vector2(0f, 40f), 100f + 110f * t.Item / burns);
			}
		}

		public override void Fight(Hall arena, Player p, NPC boss, int ticks) {
			// They start out lit, and not all go out at once.
			if (ticks == 1) {
				List<Thing> lamps = Own(arena);
				for (int i = 0; i < lamps.Count; i++) lamps[i].Item = FightLampBurns - i * 200;
			}
		}

		/// <summary>There and back along its points, with a rest at both ends.</summary>
		public static Vector2 Walk(Hall hall, int clock) {
			const float Speed = 2.2f;
			const int Rest = 150;
			List<Vector2> way = hall.Air;
			float length = 0f;
			for (int i = 1; i < way.Count; i++) length += Vector2.Distance(way[i - 1], way[i]);
			int walk = (int)(length / Speed), t = clock % (2 * (walk + Rest));
			float along = (t < Rest ? 0 : t < Rest + walk ? t - Rest : t < 2 * Rest + walk ? walk : 2 * (Rest + walk) - t) * Speed;
			for (int i = 1; i < way.Count; i++) {
				float d = Vector2.Distance(way[i - 1], way[i]);
				if (along <= d) return Vector2.Lerp(way[i - 1], way[i], along / d);
				along -= d;
			}
			return way[^1];
		}

		/// <summary>Neighbours take turns, and both burn for a moment in between.</summary>
		public static bool Blinks(int i, int clock) {
			int t = (clock + i % 2 * Blink) % (2 * Blink);
			return t < Blink + Overlap;
		}

		static Vector2 Wander(Hall hall, int clock, int i) {
			Rectangle a = ToWorld(hall.Area);
			float t = clock * 0.008f + i * MathHelper.Pi;
			return new Vector2(a.Center.X + (float)Math.Sin(t) * (a.Width / 2 - 200), hall.Enter.Y * 16 - 90f + (float)Math.Sin(t * 1.7f) * 60f);
		}

		public override bool Use(Thing t, Player p) {
			if (t.Kind != ThingKind.Own) return false;
			t.Item = t.Hall.Kind == "Arena" ? FightLampBurns : LampBurns;
			SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.6f }, t.Feet);
			Fx.Burst(t.Feet - new Vector2(0f, 40f), 70f, Tint, Motif.Flame);
			return true;
		}

		public override string Prompt(Thing t) => t.Kind == ThingKind.Own ? Text("Light") : "";

		public override void Draw(SpriteBatch sb, Rectangle view) {
			foreach (Vector3 l in lights) {
				if (l.Z > 1000f) continue;
				Vector2 at = new(l.X, l.Y);
				for (int i = 0; i < 40; i++) W5.DrawLine(at + (MathHelper.TwoPi * i / 40f).ToRotationVector2() * l.Z, at + (MathHelper.TwoPi * (i + 1) / 40f).ToRotationVector2() * l.Z, Tint * 0.35f, 2f);
			}
			foreach (Hall h in Halls) {
				if (h.Kind != "Crossing" || h.Solved) continue;
				// Where the next one will be.
				foreach (Vector2 at in h.Air) if (view.Contains(at.ToPoint())) Fx.DrawGlow(sb, at, 26f, Tint, 0.5f);
			}
		}

		public override void DrawThing(SpriteBatch sb, Thing t, Color light) {
			Texture2D tex = HallSystem.Art("TotalityLamp");
			bool on = t.Item > 0 || t.Hall.Solved;
			HallSystem.Stand(sb, tex, t.Feet, Color.Lerp(light, Color.White, 0.3f), new Rectangle(0, on ? 0 : tex.Height / 2, tex.Width, tex.Height / 2));
			if (on) Fx.DrawGlow(sb, t.Feet - new Vector2(0f, 44f), 40f, Tint, 0.8f);
		}
	}
}
