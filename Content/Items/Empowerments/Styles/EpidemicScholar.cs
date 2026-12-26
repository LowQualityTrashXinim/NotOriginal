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
	/// <summary>+4% Potency for each afflicted enemy within 40 tiles, up to 10 enemies.</summary>
	public class EpidemicScholar : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Debuffer;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.04f * Math.Min(10, Kit.Afflicted(p, 40f)));
			Kit.Give(p, Stat.Damage, 0.015f * Math.Min(10, Kit.Afflicted(p, 40f)));
		}
	}
}
