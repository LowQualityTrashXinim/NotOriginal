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
	/// <summary>Every 2.2s, fires 2 rolling steel bolts at the nearest enemies, dealing X damage each, inflicting 1 Bleed.</summary>
	public class RollingSaws : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 1f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.2f, () => Kit.Volley(p, Kit.Power(p, Kit.WorldTier(), 1f, W5Style.Steel, Affliction.Bleed, 1), 2, Flight.Saw));
		}
	}
}
