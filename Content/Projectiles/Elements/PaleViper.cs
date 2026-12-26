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
	/// <summary>White Viper Pharmacopeia's skill: bites 3 times, then comes back to heal you.</summary>
	public class PaleViper : ArmEntity
	{
		protected override int Life => 420;
		protected override int Size => 26;
		protected override bool Contact => true;
		protected override bool Bob => false;
		int bites, rest;

		protected override void Step(Player p, int t) {
			if (rest > 0) rest--;
			var near = Near(Projectile.Center, 32f);
			bool home = bites >= 3 || near.Count == 0 || Projectile.timeLeft < 60;
			Vector2 to = home ? p.Center : near[0].Center;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (to - Projectile.Center).SafeNormalize(Vector2.UnitX) * 13f, 0.12f);
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.velocity.X < 0f ? MathHelper.Pi : 0f);
			Projectile.spriteDirection = Projectile.velocity.X < 0f ? -1 : 1;
			if (!home || p.Distance(Projectile.Center) > 30f || t < 20) return;
			p.GetModPlayer<ElementPlayer>().Heal(5f + p.statLifeMax2 * 0.04f);
			Projectile.Kill();
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			bites++;
			Projectile.velocity = -Projectile.velocity;
			if (Star(6)) Owner.GetModPlayer<ElementPlayer>().Shield(8 + Owner.statLifeMax2 / 12, 240);
		}

		public override void Struck(NPC n, ElementShot s) {
			if (!Star(2) || rest > 0 || s.arm == Tag.arm && s.kind == Attack.Skill) return;
			rest = 240;
			BlastAt(n.Center, 3f, 1.5f, 1f);
			Owner.GetModPlayer<ElementPlayer>().Heal(Owner.statLifeMax2 * 0.015f);
		}
	}
}
