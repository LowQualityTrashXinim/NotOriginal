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
	/// <summary>Every 6th weapon hit releases a steel blast around you, dealing (X + 150% of your defense) damage within 6 tiles and throwing enemies back and gives you +5 defense for 4s.</summary>
	public class ShieldBash : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 0.5f };

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 6)) { Kit.Nova(p, Kit.Thorn(p, Kit.WorldTier(), 1f, W5Style.Steel), 6f, 5f); Kit.Boost(p, Stat.Defense, 5f, 4f); }
		}
	}
}
