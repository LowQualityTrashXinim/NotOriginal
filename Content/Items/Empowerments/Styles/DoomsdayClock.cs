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
	/// <summary>Every 6s, detonates all afflictions within 50 tiles, dealing 150% of their remaining damage at once.</summary>
	public class DoomsdayClock : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Debuffer;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.2f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 6f, () => Kit.DetonateAll(p, 50f, 1.5f));
		}
	}
}
