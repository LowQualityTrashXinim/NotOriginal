using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Empowerments.Styles
{
	/// <summary>Hitting an enemy with 18 or more affliction stacks spreads 30% of its afflictions to enemies within 12 tiles and detonates its afflictions, dealing 100% of their remaining damage at once (CD: 4s).</summary>
	public class CriticalCondition : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Debuffer;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Stacks(target) >= 18 && Kit.Ready(p, this, 0, 4f)) { Kit.Spread(p, target, 12f, 0.3f); Kit.Detonate(p, target, 1f); }
		}
	}
}
