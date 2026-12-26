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
	/// <summary>Getting hit bursts into 8 fire rays 18 tiles long, dealing (X + 150% of your defense) damage each (CD: 1.5s).</summary>
	public class AvatarOfSpite : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 0.5f };

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Thorns, 0.05f * (Kit.Style(p).defense / 10));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1.5f)) Kit.Star(p, Kit.Thorn(p, Kit.WorldTier(), 1f, W5Style.Fire), 8, 18f);
		}
	}
}
