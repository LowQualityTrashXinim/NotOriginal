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
	/// <summary>For every 20% of your max life lost to hits, releases a steel blast around you, dealing (X + 330% of your defense) damage within 12 tiles and throwing enemies back.</summary>
	public class KineticPlating : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 1.1f };

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Suffered(p, this, 0, info.Damage, 0.2f)) Kit.Nova(p, Kit.Thorn(p, Kit.WorldTier(), 2.2f, W5Style.Steel), 12f, 8f);
		}
	}
}
