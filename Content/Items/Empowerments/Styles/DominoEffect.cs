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
	/// <summary>Killing an enemy fires 8 fire bolts in every direction, dealing X damage each.</summary>
	public class DominoEffect : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.8f };

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.12f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Ring(p, Kit.Power(p, Kit.WorldTier(), 0.8f, W5Style.Fire), 8);
		}
	}
}
