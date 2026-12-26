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
	/// <summary>Survives a killing blow with 40% life and releases a light blast around you, dealing (X + 450% of your defense) damage within 20 tiles (CD: 180s, shared by everything that does this).</summary>
	public class LastOneStanding : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 1.5f };

		public override bool PreKill(Player p) {
			if (Kit.LastStand(p, 0.4f, 180f)) { Kit.Nova(p, Kit.Thorn(p, Kit.WorldTier(), 3f, W5Style.Light), 20f); return false; }
			return true;
		}
	}
}
