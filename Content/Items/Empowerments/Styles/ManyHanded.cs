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
	/// <summary>+2 Amount.</summary>
	public class ManyHanded : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.LivingWeapon;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Amount, 2f);
			Kit.Give(p, Stat.Tempo, 0.1f);
		}
	}
}
