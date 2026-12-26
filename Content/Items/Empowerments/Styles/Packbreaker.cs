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
	/// <summary>Getting hit releases a bone blast around you, dealing (X + 105% of your defense) damage within 6 tiles and throwing enemies back (CD: 2s).</summary>
	public class Packbreaker : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 0.35f };

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 1f * Math.Min(8, Kit.Near(p.Center, 25f).Count));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Nova(p, Kit.Thorn(p, Kit.WorldTier(), 0.7f, W5Style.Bone), 6f, 6f);
		}
	}
}
