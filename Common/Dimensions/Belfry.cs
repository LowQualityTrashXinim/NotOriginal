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
using NotOriginal.Content.NPCs.Cinderbell;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// Cinderbell's dimension. Its one rule: every few seconds the bell tolls, and whoever it can see gets hurt. Stand where something
	/// solid is between you and the bell. In the fight she is the bell, and each toll breaks the slab that took it.
	/// </summary>
	public class Belfry : HallDimension
	{
		protected override string[] Kinds => new[] { "March", "Tower", "Hush", "Pack" };
		public override int Boss => ModContent.NPCType<Cinderbell>();
		public override Color Tint => new(255, 150, 70);
		public override Motif Shape => Motif.Flame;
		public override int Music => MusicID.Hell;
		public override ushort Brick => TileID.ObsidianBrick;
		protected override ushort Wall => WallID.ObsidianBrick;
		protected override ushort RegionBlock => TileID.HellstoneBrick;
		protected override Vector3 Light => new(0.6f, 0.42f, 0.34f);
		protected override int[] Foes => new[] { ModContent.NPCType<SlagHound>(), ModContent.NPCType<BellclapperImp>(), ModContent.NPCType<Magmite>() };

		/// <summary>Ticks between two tolls in the halls and in the fight, how long the warning is, and how long a broken slab stays away.</summary>
		public const int Every = 360, FightEvery = 480, Warn = 120, Back = 1800;

		/// <summary>Slabs that are gone, and for how long.</summary>
		static readonly Dictionary<Rectangle, int> broken = new();
		static Vector2 bell, rung;
		static int left = 9999, ring;
		static bool seen;

		protected override void Clear() {
			broken.Clear();
			(left, ring) = (9999, 0);
		}

		public override bool Locks(Hall hall) => hall.Kind == "Pack" || hall.Kind == "Hush" && Own(hall).Count > 0;

		protected override void Arrange(Hall hall, UnifiedRandom rand) {
			if (hall.Kind == "Hush") foreach (Vector2 at in hall.Spots) AddThing(hall, at);
		}

		public override void Update(Hall hall, Player p) {
			base.Update(hall, p);
			if (ring > 0) ring--;
			if (HallSystem.Fighting) return;
			left = 9999;
			// A quiet hall is quiet.
			if (hall.Air.Count > 0 && !(hall.Solved && Locks(hall))) Swing(hall, p, hall.Air[0], Every - hall.Clock % Every);
		}

		public override void Fight(Hall arena, Player p, NPC boss, int ticks) {
			Swing(arena, p, boss.Center, FightEvery - ticks % FightEvery);
			foreach (Rectangle r in broken.Keys.ToList()) {
				if (--broken[r] > 0 || ToWorld(r).Intersects(p.Hitbox)) continue;
				broken.Remove(r);
				Fill(r, RegionBlock);
				Fx.Arrive(ToWorld(r).Center.ToVector2(), 50f, Tint, Shape);
			}
		}

		public override void FightEnds(Hall arena, Player p) {
			foreach (Rectangle r in broken.Keys) if (!ToWorld(r).Intersects(p.Hitbox)) Fill(r, RegionBlock);
			broken.Clear();
			left = 9999;
		}

		/// <summary>One tick of a bell that rings when this reaches 1.</summary>
		void Swing(Hall hall, Player p, Vector2 from, int until) {
			(bell, left) = (from, until);
			seen = Sees(from, p.Center, out Point hit);
			if (until % 40 == 0 && until <= Warn) SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.35f, Pitch = 0.5f }, p.Center);
			if (until != 1) return;
			(rung, ring) = (from, 40);
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.8f }, p.Center);
			Fx.Burst(from, 160f, Tint, Shape);
			Fx.Shake(p.Center, 4f);
			if (seen) Sting(p, 0.35f);
			else if (HallSystem.Fighting && hall.Regions.Find(r => r.Contains(hit)) is { Width: > 0 } slab) {
				Fill(slab, -1);
				broken[slab] = Back;
				Rectangle at = ToWorld(slab);
				for (int i = 0; i < 40; i++) Dust.NewDust(at.TopLeft(), at.Width, at.Height, DustID.Torch, 0f, 2f);
				SoundEngine.PlaySound(SoundID.Item14, at.Center.ToVector2());
			}
		}

		/// <summary>Nothing solid on the way. Platforms don't count. Otherwise hit is the block that is in it.</summary>
		public static bool Sees(Vector2 from, Vector2 to, out Point hit) {
			Vector2 step = to - from;
			int n = Math.Max(1, (int)(step.Length() / 4f));
			step /= n;
			hit = default;
			// From your side, so the nearest cover is the one that takes it.
			for (int i = 0; i <= n; i++) {
				Point at = (to - step * i).ToTileCoordinates();
				if (!WorldGen.InWorld(at.X, at.Y)) continue;
				Tile t = Main.tile[at.X, at.Y];
				if (!t.HasTile || !Main.tileSolid[t.TileType] || Main.tileSolidTop[t.TileType]) continue;
				hit = at;
				return false;
			}
			return true;
		}

		public override bool Use(Thing t, Player p) {
			if (t.Kind != ThingKind.Own) return false;
			t.Used = true;
			SoundEngine.PlaySound(SoundID.LiquidsWaterLava with { Volume = 0.6f }, t.Feet);
			for (int i = 0; i < 20; i++) Dust.NewDust(t.Feet - new Vector2(12f, 40f), 24, 20, DustID.Smoke, 0f, -2f);
			if (Own(t.Hall).All(o => o.Used)) Solve(t.Hall);
			return true;
		}

		public override string Prompt(Thing t) => t.Kind == ThingKind.Own ? Text("Snuff") : "";

		public override void Draw(SpriteBatch sb, Rectangle view) {
			Texture2D tex = HallSystem.Art("BelfryBell");
			foreach (Hall h in Halls) {
				foreach (Vector2 at in h.Air) {
					if (!view.Contains(at.ToPoint())) continue;
					float swing = at == bell && left <= Warn ? 0.25f * (float)Math.Sin(left * 0.16f) : 0f;
					Fx.DrawGlow(sb, at, 70f, Tint, at == bell && left <= Warn ? 0.7f : 0.3f);
					sb.Draw(tex, at - new Vector2(0f, tex.Height / 2) - Main.screenPosition, null, Color.White, swing, new Vector2(tex.Width / 2, 0f), 1f, SpriteEffects.None, 0f);
				}
			}
			if (left <= Warn) {
				// Red: it sees you. Blue: something is in the way.
				Color c = seen ? new Color(255, 70, 50) : new Color(110, 200, 255);
				W5.DrawLine(bell, Main.LocalPlayer.Center, c * (0.25f + 0.55f * (1f - left / (float)Warn)), seen ? 4f : 2f);
			}
			if (ring > 0) {
				float r = (40 - ring) * 34f;
				for (int i = 0; i < 64; i++) W5.DrawLine(rung + (MathHelper.TwoPi * i / 64f).ToRotationVector2() * r, rung + (MathHelper.TwoPi * (i + 1) / 64f).ToRotationVector2() * r, Tint * (ring / 80f), 5f);
			}
		}

		public override void DrawThing(SpriteBatch sb, Thing t, Color light) {
			Texture2D tex = HallSystem.Art("BelfryBrazier");
			HallSystem.Stand(sb, tex, t.Feet, light, new Rectangle(0, t.Used ? tex.Height / 2 : 0, tex.Width, tex.Height / 2));
			if (!t.Used) Fx.DrawGlow(sb, t.Feet - new Vector2(0f, 40f), 40f, Tint, 0.6f);
		}
	}
}
