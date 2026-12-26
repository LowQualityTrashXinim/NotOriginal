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
	/// <summary>Every 2s, bursts into 6 star rays 16 tiles long, dealing X damage each.</summary>
	public class ConstellationWeaver : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.7f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Star(p, Kit.Power(p, Kit.WorldTier(), 0.7f, W5Style.Star), 6, 16f));
		}
	}
}
