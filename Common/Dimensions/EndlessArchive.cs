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
using NotOriginal.Content.NPCs.Archivist;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// The Archivist's dimension. Its one rule: everything you do is written down and read out again 3 seconds later. Your echo walks
	/// your own way behind you. It hurts you if you move into it, it hurts everyone else, and it can stand where you stood.
	/// </summary>
	public class EndlessArchive : HallDimension
	{
		protected override string[] Kinds => new[] { "Plates", "Gate", "Pages", "Pack" };
		public override int Boss => ModContent.NPCType<Archivist>();
		public override Color Tint => new(185, 130, 255);
		public override Motif Shape => Motif.Ink;
		public override int Music => MusicID.Dungeon;
		public override ushort Brick => TileID.BlueDungeonBrick;
		protected override ushort Wall => WallID.BlueDungeon;
		protected override ushort RegionBlock => TileID.CrystalBlock;
		protected override Vector3 Light => new(0.46f, 0.43f, 0.6f);
		protected override int[] Foes => new[] { ModContent.NPCType<Bookwing>(), ModContent.NPCType<InkScribe>(), ModContent.NPCType<MarginGhoul>() };

		public const int Delay = 180;

		struct Step
		{
			public Vector2 At;
			public int Dir;
			public Rectangle Body, Legs;
		}

		static readonly List<Step> steps = new();
		static int still, strike;

		/// <summary>Who you were 3 seconds ago, if anyone was here.</summary>
		static bool Echo(out Step s) {
			s = steps.Count > Delay ? steps[0] : default;
			return steps.Count > Delay;
		}

		protected override void Clear() => steps.Clear();
		public override void Moved(Player p) => steps.Clear();
		public override bool Locks(Hall hall) => hall.Kind is "Plates" or "Pages" or "Pack";

		protected override void Arrange(Hall hall, UnifiedRandom rand) {
			// Sorted along the way: a plate opens the gate with the same number.
			float Along(float x) => hall.Flipped ? -x : x;
			int n = 0;
			foreach (Vector2 at in hall.Spots.OrderBy(s => Along(s.X))) AddThing(hall, at, n++);
			hall.Regions = hall.Regions.OrderBy(r => Along(r.X)).ToList();
			foreach (Vector2 at in hall.Air) AddThing(hall, at, -1);
		}

		static bool On(Thing plate, Vector2 bottom) => Math.Abs(bottom.X - plate.Feet.X) < 28f && Math.Abs(bottom.Y - plate.Feet.Y) < 8f;

		public override void Update(Hall hall, Player p) {
			base.Update(hall, p);
			still = p.velocity.LengthSquared() < 0.01f ? still + 1 : 0;
			steps.Add(new Step { At = p.position, Dir = p.direction, Body = p.bodyFrame, Legs = p.legFrame });
			if (steps.Count > Delay + 1) steps.RemoveAt(0);
			bool echo = Echo(out Step s);
			Vector2 feet = s.At + new Vector2(p.width / 2, p.height);
			if (echo) {
				Rectangle box = new((int)s.At.X, (int)s.At.Y, p.width, p.height);
				Rectangle narrow = box;
				narrow.Inflate(-4, -6);
				// It only knows where you were: hold still and it walks through you.
				if (still < 20 && narrow.Intersects(p.Hitbox)) Sting(p, 0.12f);
				if (--strike <= 0) Strike(p, box);
			}
			foreach (Thing t in Own(hall)) {
				if (t.Item >= 0) {
					bool was = t.Used;
					t.Used = On(t, p.Bottom) || echo && On(t, feet);
					if (t.Used && !was) SoundEngine.PlaySound(SoundID.Mech, t.Feet);
				}
				else if (!t.Used && p.Distance(t.Feet) < 40f) {
					t.Used = true;
					SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.4f, Pitch = 0.5f }, t.Feet);
					Fx.Burst(t.Feet, 50f, Tint, Shape);
				}
			}
			if (hall.Kind is "Plates" or "Pages" && Own(hall).All(t => t.Used)) Solve(hall);
			if (hall.Kind == "Gate") {
				List<Thing> plates = Own(hall);
				for (int i = 0; i < hall.Regions.Count; i++) {
					Rectangle r = hall.Regions[i];
					bool open = !Main.tile[r.X, r.Y].HasTile;
					// Never shuts on you.
					// A gate without a plate stays open.
					bool should = i >= plates.Count || plates[i].Used;
					if (should != open && (should || !ToWorld(r).Intersects(p.Hitbox))) Fill(r, should ? -1 : RegionBlock);
				}
			}
		}

		/// <summary>Three times a second it hits what it touches as hard as what you hold. A boss loses a share of its life instead.</summary>
		static void Strike(Player p, Rectangle box) {
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.friendly || npc.dontTakeDamage || !npc.Hitbox.Intersects(box)) continue;
				int damage = npc.boss ? npc.lifeMax / 250 + npc.defense / 2 : Math.Max(40, p.GetWeaponDamage(p.HeldItem) * 2);
				npc.SimpleStrikeNPC(damage, npc.Center.X > box.Center.X ? 1 : -1);
				Fx.Burst(npc.Center, 40f, new Color(185, 130, 255), Motif.Ink);
				strike = 20;
			}
		}

		public override bool Usable(Thing t) => t.Kind != ThingKind.Own;

		public override void DrawThing(SpriteBatch sb, Thing t, Color light) {
			if (t.Item >= 0) {
				Fx.DrawGlow(sb, t.Feet, 34f, Tint, t.Used ? 0.9f : 0.25f);
				HallSystem.Stand(sb, HallSystem.Art("EndlessArchivePlate"), t.Feet + new Vector2(0f, t.Used ? 4f : 0f), t.Used ? Color.White : light);
			}
			else if (!t.Used) {
				Texture2D page = HallSystem.Art("EndlessArchivePage");
				Fx.DrawGlow(sb, t.Feet, 34f, Tint, 0.5f);
				HallSystem.Stand(sb, page, t.Feet + new Vector2(0f, page.Height / 2 + 3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f + t.Feet.X)), Color.White);
			}
		}

		public override void Draw(SpriteBatch sb, Rectangle view) {
			if (!Echo(out Step s) || Main.LocalPlayer.dead) return;
			Player p = Main.LocalPlayer;
			Fx.DrawGlow(sb, s.At + p.Size / 2f, 50f, Tint, 0.7f);
			var (dir, body, legs) = (p.direction, p.bodyFrame, p.legFrame);
			(p.direction, p.bodyFrame, p.legFrame) = (s.Dir, s.Body, s.Legs);
			// Players bring their own shaders, which need a batch that draws at once.
			sb.End();
			sb.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
			try {
				Main.PlayerRenderer.DrawPlayer(Main.Camera, p, s.At, p.fullRotation, p.fullRotationOrigin, 0.45f);
			}
			finally {
				(p.direction, p.bodyFrame, p.legFrame) = (dir, body, legs);
				sb.End();
				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
			}
		}
	}
}
