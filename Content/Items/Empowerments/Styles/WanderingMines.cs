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
	/// <summary>Every 15 tiles you move, drops a fire mine that bursts when an enemy comes near, dealing X damage within 7 tiles, inflicting 2 Burn.</summary>
	public class WanderingMines : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 1.6f };

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 15f)) Kit.Mine(p, Kit.Power(p, Kit.WorldTier(), 1.6f, W5Style.Fire, Affliction.Burn, 2), 7f);
		}
	}
}
