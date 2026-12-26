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
	/// <summary>Heals back 20% of the damage you take from hits over 5s.</summary>
	public class PainTolerance : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.Tank;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Mend(p, info.Damage * 0.2f, 5f);
		}
	}
}
