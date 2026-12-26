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
	/// <summary>Killing an enemy gives you +20% Tempo and +10% Might for 5s.</summary>
	public class KillingRhythm : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.LivingWeapon;

		public override void OnSlay(Player p, NPC target) {
			Kit.Boost(p, Stat.Tempo, 0.2f, 5f); Kit.Boost(p, Stat.Might, 0.1f, 5f);
		}
	}
}
