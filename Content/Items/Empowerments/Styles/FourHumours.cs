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
	/// <summary>Every 3rd weapon hit inflicts 2 Bleed, 2 Burn, 2 Toxin and 2 Frost.</summary>
	public class FourHumours : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Debuffer;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 3)) { Kit.Afflict(p, target, Affliction.Bleed, 2, Kit.WorldTier()); Kit.Afflict(p, target, Affliction.Burn, 2, Kit.WorldTier()); Kit.Afflict(p, target, Affliction.Toxin, 2, Kit.WorldTier()); Kit.Afflict(p, target, Affliction.Frost, 2, Kit.WorldTier()); }
		}
	}
}
