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
	/// <summary>Killing an enemy heals 4 life.</summary>
	public class BloodPrice : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Tank;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Damage, 0.015f * Kit.Missing(p));
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Heal(p, 4);
		}
	}
}
