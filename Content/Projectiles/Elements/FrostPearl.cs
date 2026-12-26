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
	/// <summary>Frostlotus's burst: hangs in the air for 15 seconds and rains icicles on enemies within 22 tiles.</summary>
	public class FrostPearl : ArmEntity
	{
		public const float Radius = 22f;
		protected override int Life => 900;

		protected override void Step(Player p, int t) {
			Edge(Radius, 2);
			if (t % 18 != 0 || !Mine) return;
			var near = Near(Projectile.Center, Radius);
			if (near.Count == 0) return;
			NPC n = Main.rand.Next(near);
			Projectile s = Projectile.NewProjectileDirect(p.GetSource_Misc("Element"), n.Center + n.velocity * 12f - new Vector2(Main.rand.NextFloat(-30f, 30f), 300f), new Vector2(0f, 20f), ModContent.ProjectileType<ArmBolt>(),
				Math.Max(1, (int)(Tag.power * 0.7f)), 1f, Projectile.owner, (int)Look.Icicle, (int)Fly.Straight, 2f);
			s.tileCollide = false;
			s.timeLeft = 24;
			s.DamageType = Projectile.DamageType;
			((ArmBolt)s.ModProjectile).burstMult = 0.3f;
			s.GetGlobalProjectile<ElementShot>().Copy(Tag).strong = false;
		}
	}
}
