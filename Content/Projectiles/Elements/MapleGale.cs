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
	/// <summary>Wandering Maple's burst: an autumn wind that cuts every 2 seconds for 8 seconds, together with an element it finds.</summary>
	public class MapleGale : ArmEntity
	{
		protected override int Life => 482;
		Element taken;

		protected override void Step(Player p, int t) {
			if (taken == Element.None && t % 10 == 0) taken = Absorb(11f);
			Projectile.rotation += 0.04f;
			if (Main.rand.NextBool(2)) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(160f, 90f), DustID.Pumpkin, new Vector2(Main.rand.NextFloat(-3f, 3f), -0.5f), 60).noGravity = true;
			if (t % 120 != 0 || !Mine) return;
			Blast(11f, 1.3f, 2f);
			if (taken != Element.None) Arms.Blast(p, Projectile.Center, 11f, Tag, 0.45f, taken, Attack.Burst, 0f);
		}
	}
}
