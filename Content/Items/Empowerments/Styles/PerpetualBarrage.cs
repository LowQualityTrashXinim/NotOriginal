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
	/// <summary>Every 0.8s, fires 3 homing light bolts at the nearest enemies, dealing X damage each.</summary>
	public class PerpetualBarrage : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.5f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 0.8f, () => Kit.Volley(p, Kit.Power(p, Kit.WorldTier(), 0.5f, W5Style.Light), 3));
		}
	}
}
