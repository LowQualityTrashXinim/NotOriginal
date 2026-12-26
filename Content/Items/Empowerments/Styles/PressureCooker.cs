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
	/// <summary>Every 7s, detonates all afflictions within 30 tiles, dealing 100% of their remaining damage at once.</summary>
	public class PressureCooker : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Debuffer;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 7f, () => Kit.DetonateAll(p, 30f, 1f));
		}
	}
}
