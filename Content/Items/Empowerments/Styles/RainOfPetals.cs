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
	/// <summary>Every 1.4s, fires 6 petal bolts in every direction, dealing X damage each.</summary>
	public class RainOfPetals : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.6f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.4f, () => Kit.Ring(p, Kit.Power(p, Kit.WorldTier(), 0.6f, W5Style.Petal), 6));
		}
	}
}
