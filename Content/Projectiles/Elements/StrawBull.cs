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
	/// <summary>Oni's Cudgel's skill: a stuffed bull. Lands with a thump, stays for 6 seconds and gives strength when it arrives and leaves.</summary>
	public class StrawBull : ArmEntity
	{
		protected override int Life => 400;
		protected override int Size => 40;
		protected override bool Bob => false;
		bool landed;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.tileCollide = true;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (!landed && oldVelocity.Y > 2f) Land();
			Projectile.velocity = Vector2.Zero;
			return false;
		}

		void Land() {
			landed = true;
			Blast(5.5f, 1.8f, 7f);
			Strength(1);
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.3f }, Projectile.Center);
		}

		void Strength(int n) {
			ArmState s = Owner.GetModPlayer<ElementPlayer>().State(Tag.arm);
			s.stacks = Math.Min(5, s.stacks + n);
		}

		protected override void Step(Player p, int t) {
			Projectile.velocity.Y = Math.Min(14f, Projectile.velocity.Y + 0.45f);
			if (Projectile.velocity.X != 0f) Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
			Projectile.rotation = landed ? 0f : Projectile.velocity.X * 0.04f;
			if (!landed && Near(Projectile.Center, 2.2f).Count > 0) {
				Land();
				Projectile.velocity.X *= 0.2f;
			}
		}

		public override void OnKill(int timeLeft) {
			Blast(5f, 0.9f, 5f);
			if (Mine) Strength(1);
		}
	}
}
