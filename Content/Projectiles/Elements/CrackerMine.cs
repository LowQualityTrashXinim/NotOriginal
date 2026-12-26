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
	/// <summary>A small cracker left by <see cref="BounceCracker"/>: waits 10 seconds for an enemy to come near.</summary>
	public class CrackerMine : ArmEntity
	{
		protected override int Life => 600;
		protected override int Size => 12;
		protected override bool Bob => false;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.tileCollide = true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.velocity = Vector2.Zero;
			return false;
		}

		protected override void Step(Player p, int t) {
			Projectile.velocity.Y = Math.Min(8f, Projectile.velocity.Y + 0.3f);
			if (t < 25 || Near(Projectile.Center, 2.5f).Count == 0) return;
			Blast(3f, 0.45f, 2f, false);
			Projectile.Kill();
		}
	}
}
