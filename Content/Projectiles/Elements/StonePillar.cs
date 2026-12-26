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
	/// <summary>Bedrock Contract's skill: a pillar that stands for 30 seconds and rings every 2 seconds.</summary>
	public class StonePillar : ArmEntity
	{
		protected override int Life => 1800;
		protected override int Size => 48;
		protected override bool Bob => false;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.height = 80;
			Projectile.tileCollide = true;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (oldVelocity.Y > 6f) SoundEngine.PlaySound(SoundID.Item70, Projectile.Center);
			Projectile.velocity = Vector2.Zero;
			return false;
		}

		protected override void Step(Player p, int t) {
			Projectile.velocity.Y = Math.Min(14f, Projectile.velocity.Y + 0.8f);
			if (t % 120 != 0) return;
			Blast(10f, 0.6f, 1f);
			Edge(10f, 40);
		}
	}
}
