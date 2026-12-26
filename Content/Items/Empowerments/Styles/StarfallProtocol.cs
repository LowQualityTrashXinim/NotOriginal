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
	/// <summary>Every 1.4s, drops 4 star beams from the sky on random enemies, dealing X damage each.</summary>
	public class StarfallProtocol : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.7f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.4f, () => Kit.Skyfall(p, Kit.Power(p, Kit.WorldTier(), 0.7f, W5Style.Star), 4));
		}
	}
}
