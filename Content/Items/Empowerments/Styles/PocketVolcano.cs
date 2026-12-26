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
	/// <summary>Every 2.4s, releases a fire blast around you, dealing X damage within 7 tiles, inflicting 1 Burn.</summary>
	public class PocketVolcano : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.8f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.4f, () => Kit.Nova(p, Kit.Power(p, Kit.WorldTier(), 0.8f, W5Style.Fire, Affliction.Burn, 1), 7f));
		}
	}
}
