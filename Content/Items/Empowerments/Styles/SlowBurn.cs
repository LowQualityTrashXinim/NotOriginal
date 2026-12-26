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
	/// <summary>+30% Lasting.</summary>
	public class SlowBurn : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.Debuffer;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.3f);
		}
	}
}
