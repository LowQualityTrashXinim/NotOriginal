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
	/// <summary>4 star orbs circle you at 8 tiles, dealing X damage.</summary>
	public class CelestialMechanism : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.8f, 0.8f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, Kit.WorldTier(), 0.8f, W5Style.Star), 4, 8f));
			Kit.Every(p, this, 1, 3f, () => Kit.Orbit(p, Kit.Power(p, Kit.WorldTier(), 0.8f, W5Style.Lunar), 4, 14f));
		}
	}
}
