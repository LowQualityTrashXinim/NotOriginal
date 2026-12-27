using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Thirteenth Venture: warm ground. It heals you while you are hurt, and drives you on while you are not.</summary>
	public class EmberCircle : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Stay;
		protected override int Every => 0;
		protected override int Size => 60;

		public const float Radius = 9f;

		protected override void Tick(Player p, int t) {
			Edge(9f, 2);
			if (t % 60 == 0 && Inside(p, Radius) && p.statLife < p.statLifeMax2 * 0.7f) Holder.Heal(p.statLifeMax2 * 0.04f);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (!Inside(p, 9f)) return;
			if (p.statLife >= p.statLifeMax2 * 0.7f) p.GetDamage(DamageClass.Generic) += 0.2f;
		}
	}
}
