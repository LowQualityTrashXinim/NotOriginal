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
	/// <summary>+1 Amount.</summary>
	public class OneMoreBolt : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.LivingWeapon;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Amount, 1f);
		}
	}
}
