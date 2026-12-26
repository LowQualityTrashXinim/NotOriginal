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
	/// <summary>Killing an enemy spreads 100% of its afflictions to enemies within 22 tiles and heals 4 life.</summary>
	public class PatientZero : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Debuffer;

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 22f, 1f); Kit.Heal(p, 4);
		}
	}
}
