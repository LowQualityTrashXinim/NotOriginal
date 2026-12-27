using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Outlander's Ember: a halo of fire. It burns by itself, or answers your hits.</summary>
	public class ScorchHalo : Familiar
	{
		protected override int Life => 780;
		protected override Way Way => Way.Self;
		protected override int Every => 0;
		protected override int Size => 70;

		/// <summary>Answers hits instead of burning by itself.</summary>
		public bool answers;

		protected override void Tick(Player p, int t) {
			Projectile.rotation += 0.05f;
			if (!answers && t % 90 == 0 && Near(p.Center, 7f).Count > 0) Blast(7f, 0.6f, 1f);
		}

		public override void Struck(NPC n, ElementShot s) {
			if (answers && Answers(s, 120)) BlastAt(n.Center, 4f, 1.1f, 2f);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Star(1)) p.GetDamage(DamageClass.Generic) += p.HasBuff(BuffID.OnFire) ? 0.15f : 0.08f;
		}
	}
}
