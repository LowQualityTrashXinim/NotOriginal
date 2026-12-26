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
	/// <summary>4 steel orbs circle you at 7 tiles, dealing (X + 150% of your defense) damage, inflicting 2 Bleed.</summary>
	public class HaloOfNails : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 0.5f };

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Thorns, 0.2f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Thorn(p, Kit.WorldTier(), 1f, W5Style.Steel, Affliction.Bleed, 2), 4, 7f));
		}
	}
}
