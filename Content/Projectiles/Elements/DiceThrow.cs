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
	/// <summary>Loaded Dice's burst: dice at your side for 15 seconds. They throw water with your normal attacks, and your damage climbs.</summary>
	public class DiceThrow : ArmEntity
	{
		protected override int Life => 900;
		int rest, age;

		protected override void Step(Player p, int t) {
			age = t;
			if (rest > 0) rest--;
			Projectile.Center = Vector2.Lerp(Projectile.Center, p.Center + new Vector2(-p.direction * 34f, -30f), 0.2f);
			Projectile.rotation += 0.06f;
		}

		public override void Struck(NPC n, ElementShot s) {
			if (rest > 0 || s.kind != Attack.Normal) return;
			rest = 60;
			Throw(n, Star(2) ? 4 : 3);
		}

		public void Throw(NPC n, int count) {
			if (!Mine) return;
			for (int i = 0; i < count; i++) {
				Projectile b = Projectile.NewProjectileDirect(Owner.GetSource_Misc("Element"), Projectile.Center, new Vector2(Owner.direction * 8f, (i - 1) * 4f), ModContent.ProjectileType<ArmBolt>(), Math.Max(1, (int)(Tag.power * 0.5f)), 1f, Projectile.owner, (int)Look.Splash, (int)Fly.Homing);
				b.tileCollide = false;
				b.DamageType = Projectile.DamageType;
				((ArmBolt)b.ModProjectile).prey = n;
				b.GetGlobalProjectile<ElementShot>().Copy(Tag).strong = false;
			}
		}

		public override void Support(Player p, ElementPlayer e) => p.GetDamage(DamageClass.Generic) += Math.Min(0.4f, 0.01f + 0.03f * (age / 60));
	}
}
