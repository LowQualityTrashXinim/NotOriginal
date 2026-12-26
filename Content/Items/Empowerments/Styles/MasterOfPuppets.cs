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
	/// <summary>Every 8s, places an ink drone that follows you and fires bolts every 0.75s for 8s, dealing X damage.</summary>
	public class MasterOfPuppets : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.9f };

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.2f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 8f, () => Kit.Turret(p, Kit.Power(p, Kit.WorldTier(), 0.9f, W5Style.Ink), 3, 8f));
		}
	}
}
