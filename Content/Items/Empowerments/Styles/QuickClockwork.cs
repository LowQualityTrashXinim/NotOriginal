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
	/// <summary>+12% Tempo.</summary>
	public class QuickClockwork : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.LivingWeapon;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.12f);
		}
	}
}
