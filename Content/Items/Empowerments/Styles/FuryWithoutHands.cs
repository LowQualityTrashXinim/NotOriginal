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
	/// <summary>While you haven't attacked for 1s: +40% Might, +20% Tempo.</summary>
	public class FuryWithoutHands : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.7f };

		protected override void Update(Player p) {
			if (Kit.Idle(p)) { Kit.Give(p, Stat.Might, 0.4f); Kit.Give(p, Stat.Tempo, 0.2f); }
		}

		public override void Late(Player p) {
			if (Kit.Idle(p)) Kit.Every(p, this, 0, 1.2f, () => Kit.Volley(p, Kit.Power(p, Kit.WorldTier(), 0.7f, W5Style.Void), 2));
		}
	}
}
