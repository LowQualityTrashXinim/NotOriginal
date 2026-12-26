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
	/// <summary>Every 3s, bursts up to 5 enemies that have both Burn and Toxin, dealing X damage within 7 tiles of each.</summary>
	public class ChemicalRomance : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override float[] Shares => new[] { 1.4f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.React(p, Affliction.Burn, Affliction.Toxin, Kit.Power(p, Kit.WorldTier(), 1.4f, W5Style.Fire), 7f));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.2f)) { Kit.Afflict(p, target, Affliction.Burn, 1, Kit.WorldTier()); Kit.Afflict(p, target, Affliction.Toxin, 1, Kit.WorldTier()); }
		}
	}
}
