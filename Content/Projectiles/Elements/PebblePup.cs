using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Naturalist's Field Bow's skill: a stone puppy that jumps on enemies for 20 seconds. Feed it 3 times for a big one.</summary>
	public class PebblePup : ArmEntity
	{
		protected override int Life => 1200;
		protected override int Size => 34;
		protected override bool Bob => false;
		int fed, grown;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.tileCollide = true;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.velocity.X != oldVelocity.X && Projectile.velocity.Y == 0f) Projectile.velocity.Y = -8f;
			return false;
		}

		public void Renew() => Projectile.timeLeft = Life;

		/// <summary>A treat. The third makes it leap at the nearest enemy.</summary>
		public void Feed() {
			CombatText.NewText(Projectile.Hitbox, new Color(255, 220, 140), ++fed);
			SoundEngine.PlaySound(SoundID.Item2, Projectile.Center);
			if (fed < 3) return;
			fed = 0;
			grown = 40;
			var near = Near(Projectile.Center, 40f);
			if (near.Count > 0) Projectile.Center = near[0].Center - new Vector2(0f, 60f);
			Projectile.velocity.Y = 12f;
		}

		protected override void Step(Player p, int t) {
			Projectile.scale = grown > 0 ? 2f : 1f;
			if (grown > 0 && --grown == 24) {
				Blast(8f, Star(6) ? 6.5f : 4.5f, 9f);
				SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
			}
			if (p.Distance(Projectile.Center) > 1000f) Projectile.Center = p.Center;
			var near = Near(Projectile.Center, 26f);
			Vector2 to = near.Count > 0 ? near[0].Center : p.Center - new Vector2(p.direction * 40f, 0f);
			float dx = to.X - Projectile.Center.X;
			Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, Math.Abs(dx) < 20f ? 0f : Math.Sign(dx) * 6f, 0.12f);
			Projectile.velocity.Y = Math.Min(14f, Projectile.velocity.Y + 0.4f);
			if (Math.Abs(dx) > 8f) Projectile.spriteDirection = Math.Sign(dx);
			if (to.Y < Projectile.Center.Y - 60f && t % 50 == 0) Projectile.velocity.Y = -11f;
			if (t % 95 == 0 && near.Count > 0 && Projectile.Distance(near[0].Center) < 140f) Blast(5f, 1f, 4f);
		}
	}
}
