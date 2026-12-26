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
	/// <summary>Every 5th weapon hit releases a steel blast around you, dealing (X + 225% of your defense) damage within 10 tiles.</summary>
	public class WrathOfTheAnvil : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 0.75f };

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Damage, 0.012f * (Kit.Style(p).defense / 10));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 5)) Kit.Nova(p, Kit.Thorn(p, Kit.WorldTier(), 1.5f, W5Style.Steel), 10f);
		}
	}
}
