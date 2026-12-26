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
	/// <summary>Getting hit refills your Barrier and releases a light blast around you, dealing (X + 210% of your defense) damage within 12 tiles (CD: 9s).</summary>
	public class UnbrokenVow : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 0.7f };

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Barrier, 100f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 9f)) { Kit.Refill(p); Kit.Nova(p, Kit.Thorn(p, Kit.WorldTier(), 1.4f, W5Style.Light), 12f); }
		}
	}
}
