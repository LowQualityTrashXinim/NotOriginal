using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Foxfire Folio's skill: a small shrine for 14 seconds that strikes an enemy every 2.5 seconds. Up to 3 strengthen each other.</summary>
	public class FoxShrine : ArmEntity
	{
		protected override int Life => 840;
		public int Others => Owner.ownedProjectileCounts[Type];

		protected override void Step(Player p, int t) {
			if ((t + Projectile.whoAmI * 13) % 150 != 0 || !Mine) return;
			var near = Near(Projectile.Center, Star(2) ? 42f : 27f);
			if (near.Count == 0) return;
			ElementPlayer e = p.GetModPlayer<ElementPlayer>();
			int level = Math.Min(3, Others) + (Star(2) ? 1 : 0);
			NPC n = Main.rand.Next(near);
			Arms.Beam(Projectile, n.Center - new Vector2(Main.rand.NextFloat(-30f, 30f), 420f), n.Center, (0.45f + 0.3f * level) * (1f + 0.0015f * e.mastery), true);
			SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.4f }, n.Center);
			if (Star(4)) e.Favor(Element.Lightning, 0.2f, 300);
		}
	}
}
