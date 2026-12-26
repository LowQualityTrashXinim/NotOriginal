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
	/// <summary>Mendfrost's skill: circles you, chilling what it touches, and heals you every 2.5 seconds.</summary>
	public class FrostSprite : ArmEntity
	{
		protected override int Life => 900;
		protected override bool Contact => true;

		protected override void Step(Player p, int t) {
			Projectile.localNPCHitCooldown = 60;
			Projectile.Center = p.Center + (t * 0.05f).ToRotationVector2() * new Vector2(80f, 46f);
			Projectile.spriteDirection = Math.Cos(t * 0.05f + MathHelper.PiOver2) >= 0 ? 1 : -1;
			if (t % (Star(4) ? 75 : 150) == 0) p.GetModPlayer<ElementPlayer>().Heal(3 + p.statLifeMax2 * 0.01f);
		}
	}
}
