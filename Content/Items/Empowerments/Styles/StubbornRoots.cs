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
	/// <summary>While standing still: +6 defense.</summary>
	public class StubbornRoots : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.Tank;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
			if (Kit.Still(p)) Kit.Give(p, Stat.Defense, 6f);
		}
	}
}
