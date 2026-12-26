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
	/// <summary>Every 3s, sends a water tornado at the nearest enemy that drags enemies along, dealing X damage 4 times per second for 3s.</summary>
	public class EyeOfTheHurricane : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override float[] Shares => new[] { 0.7f };

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.15f);
			Kit.Give(p, Stat.Might, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Twister(p, Kit.Power(p, Kit.WorldTier(), 0.7f, W5Style.Water)));
		}
	}
}
