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
	/// <summary>Every 9s, places a brass turret that fires bolts every 0.75s for 7s, dealing X damage.</summary>
	public class SentryProtocol : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.8f, 0.8f };

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 9f, () => Kit.Turret(p, Kit.Power(p, Kit.WorldTier(), 0.8f, W5Style.Brass), 0, 7f));
			Kit.Every(p, this, 1, 9f, () => Kit.Turret(p, Kit.Power(p, Kit.WorldTier(), 0.8f, W5Style.Electric), 1, 7f));
		}
	}
}
