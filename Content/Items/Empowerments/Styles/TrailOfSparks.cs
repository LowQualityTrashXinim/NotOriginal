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
	/// <summary>Every 12 tiles you move, drops 1 lightning beam from the sky on random enemies, dealing X damage.</summary>
	public class TrailOfSparks : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 1.1f };

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 12f)) Kit.Skyfall(p, Kit.Power(p, Kit.WorldTier(), 1.1f, W5Style.Electric), 1);
		}
	}
}
