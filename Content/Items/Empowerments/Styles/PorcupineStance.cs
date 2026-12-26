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
	/// <summary>Getting hit fires 12 bone bolts in every direction, dealing (X + 120% of your defense) damage each, inflicting 1 Bleed (CD: 1s).</summary>
	public class PorcupineStance : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 0.4f };

		protected override void Update(Player p) {
			if (Kit.Still(p)) Kit.Give(p, Stat.Thorns, 0.3f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1f)) Kit.Ring(p, Kit.Thorn(p, Kit.WorldTier(), 0.8f, W5Style.Bone, Affliction.Bleed, 1), 12);
		}
	}
}
