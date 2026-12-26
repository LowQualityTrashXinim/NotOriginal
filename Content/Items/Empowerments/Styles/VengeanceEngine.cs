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
	/// <summary>Getting hit gives you +15% damage and +20% Thorns for 5s.</summary>
	public class VengeanceEngine : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Tank;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Boost(p, Stat.Damage, 0.15f, 5f); Kit.Boost(p, Stat.Thorns, 0.2f, 5f);
		}
	}
}
