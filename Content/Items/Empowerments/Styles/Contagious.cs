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
	/// <summary>Killing an enemy spreads 60% of its afflictions to enemies within 14 tiles.</summary>
	public class Contagious : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Debuffer;

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 14f, 0.6f);
		}
	}
}
