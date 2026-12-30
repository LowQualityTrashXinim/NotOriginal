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
using NotOriginal.Content.NPCs.Gloomcap;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// The Gloomcap Sovereign's dimension. Its one rule is his jump, turned around: mushroom caps throw you, and the deeper you fall
	/// onto one the higher it goes. In the fight the floor rots away and the caps are where you want to be.
	/// </summary>
	public class Undercap : HallDimension
	{
		protected override string[] Kinds => new[] { "Climb", "Gulf", "Pods", "Pack" };
		public override int Boss => ModContent.NPCType<GloomcapSovereign>();
		public override Color Tint => new(110, 150, 255);
		public override Motif Shape => Motif.Bubble;
		public override int Music => MusicID.Mushrooms;
		public override ushort Brick => TileID.Mudstone;
		protected override ushort Wall => WallID.Mushroom;
		protected override ushort RegionBlock => TileID.MushroomBlock;
		protected override Vector3 Light => new(0.36f, 0.42f, 0.66f);
		protected override int[] Foes => new[] { ModContent.NPCType<Capling>(), ModContent.NPCType<CapHopper>(), ModContent.NPCType<Mycowalker>() };

		/// <summary>Every throw goes this much higher than you fell, up to the most, in blocks.</summary>
		public const float Gain = 5f, Most = 22f;
		static float peak;

		/// <summary>Rotten floor of the arena, in blocks, and when it started.</summary>
		static readonly List<(Rectangle area, int since)> rot = new();
		const int Warn = 90;

		protected override void Clear() => rot.Clear();
		public override void Moved(Player p) => peak = p.position.Y;
		public override bool Locks(Hall hall) => hall.Kind is "Pods" or "Pack";

		protected override void Arrange(Hall hall, UnifiedRandom rand) {
			if (hall.Kind == "Pods") foreach (Vector2 at in hall.Air) AddThing(hall, at);
		}

		public override void Update(Hall hall, Player p) {
			base.Update(hall, p);
			Bounce(hall, p);
			// Falling is the point here, so it never hurts.
			p.fallStart = (int)(p.position.Y / 16f);
			if (hall.Kind == "Gulf" && p.velocity.Y == 0f && p.Bottom.Y > hall.Enter.Y * 16 + 40 && !OnCap(hall, p, out _)) Sting(p, 0.1f);
			if (hall.Kind != "Pods" || hall.Solved) return;
			foreach (Thing t in Own(hall)) {
				if (t.Used || p.Distance(t.Feet) > 40f) continue;
				t.Used = true;
				Fx.Burst(t.Feet, 70f, Tint, Motif.Bubble);
				SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = 0.4f }, t.Feet);
			}
			if (Own(hall).All(t => t.Used)) Solve(hall);
		}

		static bool OnCap(Hall hall, Player p, out Rectangle cap) {
			foreach (Rectangle r in hall.Regions) {
				cap = ToWorld(r);
				if (Math.Abs(p.Bottom.Y - cap.Y) < 3f && p.Right.X > cap.Left && p.Left.X < cap.Right) return true;
			}
			cap = default;
			return false;
		}

		void Bounce(Hall hall, Player p) {
			if (p.velocity.Y != 0f && p.grapCount == 0) {
				peak = Math.Min(peak, p.position.Y);
				return;
			}
			float fell = (p.position.Y - peak) / 16f;
			peak = p.position.Y;
			if (fell < 1.5f || p.controlDown || !OnCap(hall, p, out Rectangle cap)) return;
			float height = Math.Min(fell + Gain, Most) * 16f;
			p.velocity.Y = -(float)Math.Sqrt(2f * Math.Max(p.gravity, 0.1f) * height);
			p.jump = 0;
			Fx.Burst(new Vector2(p.Center.X, cap.Y), 30f + height / 6f, Tint, Motif.Bubble);
			SoundEngine.PlaySound(SoundID.Item56 with { Volume = 0.6f, Pitch = height / 700f - 0.3f }, p.Center);
		}

		/// <summary>Every 8 seconds another stretch of floor rots, until only three of eight are left. Then the oldest heals.</summary>
		public override void Fight(Hall arena, Player p, NPC boss, int ticks) {
			if (ticks % 480 == 240) {
				int wide = (arena.Area.Width - 8) / 8, floor = arena.Enter.Y;
				List<Rectangle> free = Enumerable.Range(0, 8).Select(i => new Rectangle(arena.Area.X + 4 + i * wide, floor, wide, 1)).Where(r => rot.All(o => o.area != r)).ToList();
				if (rot.Count == 5) rot.RemoveAt(0);
				rot.Add((Main.rand.Next(free), ticks));
			}
			foreach ((Rectangle area, int since) in rot) {
				Rectangle at = ToWorld(area);
				if (ticks - since >= Warn && p.velocity.Y == 0f && Math.Abs(p.Bottom.Y - at.Y) < 3f && p.Center.X > at.Left && p.Center.X < at.Right) Sting(p, 0.12f);
			}
			now = ticks;
		}

		static int now;
		public override void FightEnds(Hall arena, Player p) => rot.Clear();

		public override void Draw(SpriteBatch sb, Rectangle view) {
			Texture2D cap = HallSystem.Art("UndercapCap");
			foreach (Hall hall in Halls) {
				if (!view.Intersects(ToWorld(hall.Area))) continue;
				foreach (Rectangle r in hall.Regions) {
					Rectangle at = ToWorld(r);
					sb.Draw(cap, new Vector2(at.Center.X, at.Y - 6) - Main.screenPosition, null, Color.White * 0.95f, 0f, new Vector2(cap.Width / 2, 0f), 1f, SpriteEffects.None, 0f);
				}
				if (hall.Kind == "Gulf") Rot(sb, Pit(hall), 1f);
			}
			foreach ((Rectangle area, int since) in rot) Rot(sb, ToWorld(area), Math.Min(1f, (now - since) / (float)Warn));
		}

		/// <summary>The low floor between the two banks of a gulf.</summary>
		static Rectangle Pit(Hall hall) {
			int left = hall.Regions.Min(r => r.Left) - 3, right = hall.Regions.Max(r => r.Right) + 3;
			return ToWorld(new Rectangle(left, hall.Enter.Y + 6, right - left, 1));
		}

		static void Rot(SpriteBatch sb, Rectangle at, float done) {
			float pulse = 0.75f + 0.25f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 5f);
			sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle(at.X - (int)Main.screenPosition.X, at.Y - (int)Main.screenPosition.Y - 4, (int)(at.Width * done), 10), new Rectangle(0, 0, 1, 1), new Color(200, 60, 170) * (0.75f * pulse));
			if (Main.rand.NextBool(3)) Dust.NewDustDirect(new Vector2(at.X, at.Y - 8), Math.Max(1, (int)(at.Width * done)), 4, DustID.CorruptGibs, 0f, -1.5f, 120).noGravity = true;
		}

		public override void DrawThing(SpriteBatch sb, Thing t, Color light) {
			if (t.Used) return;
			Texture2D tex = HallSystem.Art("UndercapPod");
			Fx.DrawGlow(sb, t.Feet, 40f, Tint, 0.6f);
			HallSystem.Stand(sb, tex, t.Feet + new Vector2(0f, tex.Height / 2 + 3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f + t.Feet.X)), Color.White);
		}

		public override bool Usable(Thing t) => t.Kind != ThingKind.Own;
	}
}
