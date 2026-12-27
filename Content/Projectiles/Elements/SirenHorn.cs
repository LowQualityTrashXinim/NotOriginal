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
	/// <summary>Songbook Under Ice's skill: a horn that rushes at enemies for 14 seconds while the song heals you.</summary>
	public class SirenHorn : ArmEntity
	{
		protected override int Life => 840;
		protected override int Size => 30;
		protected override bool Contact => true;
		protected override bool Bob => false;
		int tired;

		protected override void Step(Player p, int t) {
			if (t == 1 && Star(2)) Projectile.timeLeft += 420;
			if (tired > 0) tired--;
			var near = Near(p.Center, 32f);
			bool go = near.Count > 0 && tired == 0;
			Vector2 to = go ? near[0].Center : p.Center + new Vector2(-p.direction * 50f, -50f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (to - Projectile.Center).SafeNormalize(Vector2.UnitX) * (go ? 15f : Math.Min(10f, Projectile.Distance(to) * 0.1f)), 0.13f);
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.velocity.X < 0f ? MathHelper.Pi : 0f);
			Projectile.spriteDirection = Projectile.velocity.X < 0f ? -1 : 1;
			if (t % 120 != 0) return;
			Holder.Heal(p.statLifeMax2 * 0.02f * (Star(4) && p.statLife < p.statLifeMax2 * 0.4f ? 1.5f : 1f));
			if (Star(1)) Holder.Rally(0.1f, 3f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			tired = 70;
			Weaken(target, ElementNPC.Of(target).aura == Element.Ice ? Element.Ice : Element.Water, 480);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (!Star(6)) return;
			e.element[(int)Element.Water] += 0.25f;
			e.element[(int)Element.Ice] += 0.25f;
			e.starBoost += 0.25f;
		}
	}
}
