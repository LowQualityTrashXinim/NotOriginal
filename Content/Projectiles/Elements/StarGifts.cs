using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Dropped by some 4 star weapons. Walk into it to get what the weapon gives.</summary>
	public class GiftLeaf : ArmEntity
	{
		protected override int Life => 600;
		protected override int Size => 22;

		protected override void Step(Player p, int t) {
			Projectile.velocity = new Vector2(0.6f * (float)System.Math.Sin(t * 0.05f), Collision.SolidCollision(Projectile.position, 22, 26) ? 0f : 1f);
			float far = p.Distance(Projectile.Center);
			if (t < 20 || far > 110f) return;
			Projectile.velocity = (p.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f;
			if (far > 26f) return;
			(ItemLoader.GetItem(Tag.arm) as StarArm)?.Gift(p, p.GetModPlayer<ElementPlayer>().State(Tag.arm));
			Terraria.Audio.SoundEngine.PlaySound(SoundID.Grab, p.Center);
			Projectile.Kill();
		}
	}

	/// <summary>Catch of the Day: a very large fish, dropped from above.</summary>
	public class BigTuna : ArmEntity
	{
		protected override int Life => 90;
		protected override int Size => 60;
		protected override bool Bob => false;
		/// <summary>The height it lands at.</summary>
		public float ground;

		protected override void Step(Player p, int t) {
			Projectile.velocity.Y += 0.9f;
			Projectile.rotation = MathHelper.PiOver2 - 0.25f;
			if (Projectile.Center.Y >= ground) Projectile.Kill();
		}

		public override void OnKill(int timeLeft) {
			Blast(6f, 2f, 9f);
			Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.4f }, Projectile.Center);
			for (int i = 0; i < 24; i++) Dust.NewDustPerfect(Projectile.Center, DustID.DungeonWater, Main.rand.NextVector2Circular(8f, 6f), 0, default, 1.6f);
		}
	}

	/// <summary>Greenwood Hunt: a small whirl that draws ordinary enemies in.</summary>
	public class HuntWhirl : ArmEntity
	{
		protected override int Life => 240;
		protected override int Size => 48;
		protected override bool Bob => false;

		protected override void Step(Player p, int t) {
			Projectile.rotation -= 0.25f;
			ElementalArm.Pull(Projectile.Center, 9f, 5f);
			if (t % 30 == 0) Blast(5f, 0.4f, 0f, false);
		}
	}
}
