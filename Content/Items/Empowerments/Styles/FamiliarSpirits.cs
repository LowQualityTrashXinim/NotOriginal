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
	/// <summary>Every 4s, summons 3 moon spirits that hunt for 4s, dealing X damage.</summary>
	public class FamiliarSpirits : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.6f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.Spirits(p, Kit.Power(p, Kit.WorldTier(), 0.6f, W5Style.Lunar), 3, 4f));
		}
	}
}
