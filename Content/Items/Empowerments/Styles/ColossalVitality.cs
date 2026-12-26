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
	/// <summary>+80 max life.</summary>
	public class ColossalVitality : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Tank;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 80f);
			Kit.Give(p, Stat.Defense, 1f * (Kit.Style(p).life / 100));
		}
	}
}
