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
	/// <summary>Lotus Dancer's dance, ended with a turn: a wheel of water around you for 12 seconds.</summary>
	public class LotusWheel : ArmEntity
	{
		protected override int Life => 720;
		protected override int Size => 96;
		protected override bool Bob => false;

		protected override void Step(Player p, int t) {
			if (t == 1 && Star(1)) Projectile.timeLeft += 360;
			Projectile.Center = p.Center;
			Projectile.rotation += 0.05f;
			if (t % 30 == 0) Blast(6.5f, 0.3f, 1f, t % 60 == 0);
		}
	}
}
