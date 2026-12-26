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
	/// <summary>Every 1.6s, fires 2 homing steel bolts at the nearest enemies, dealing X damage each.</summary>
	public class RestlessArsenal : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.55f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.6f, () => Kit.Volley(p, Kit.Power(p, Kit.WorldTier(), 0.55f, W5Style.Steel), 2));
		}
	}
}
