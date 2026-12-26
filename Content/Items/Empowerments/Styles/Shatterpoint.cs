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
	/// <summary>Hitting an enemy with 12 or more affliction stacks bursts the enemy with ice, dealing X damage within 8 tiles, inflicting 2 Frost (CD: 3s).</summary>
	public class Shatterpoint : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override float[] Shares => new[] { 1.8f };

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Stacks(target) >= 12 && Kit.Ready(p, this, 0, 3f)) Kit.Blast(p, target, Kit.Power(p, Kit.WorldTier(), 1.8f, W5Style.Ice, Affliction.Frost, 2), 8f);
			if (Kit.Chance(0.2f)) Kit.Afflict(p, target, Affliction.Frost, 2, Kit.WorldTier());
		}
	}
}
