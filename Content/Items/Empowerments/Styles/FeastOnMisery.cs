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
	/// <summary>Every 2s, heals 1 life for each afflicted enemy within 28 tiles, up to 6.</summary>
	public class FeastOnMisery : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Debuffer;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 1f * Math.Min(8, Kit.Afflicted(p, 40f)));
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Feed(p, 28f, 6));
		}
	}
}
