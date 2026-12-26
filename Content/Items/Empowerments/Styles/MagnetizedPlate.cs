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
	/// <summary>While 5 or more enemies are within 25 tiles, every 5s, drags non-boss enemies within 26 tiles to you and gives you +8 defense for 3s.</summary>
	public class MagnetizedPlate : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Tank;

		public override void Late(Player p) {
			if (Kit.Swarmed(p)) Kit.Every(p, this, 0, 5f, () => Kit.Pull(p, 26f) | Kit.Boost(p, Stat.Defense, 8f, 3f));
		}
	}
}
