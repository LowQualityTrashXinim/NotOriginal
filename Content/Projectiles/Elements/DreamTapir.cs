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
	/// <summary>Drowsy Pillow Book's burst: a small tapir that eats bad dreams and leaves sweets for 12 seconds.</summary>
	public class DreamTapir : ArmEntity
	{
		protected override int Life => 720;

		protected override void Step(Player p, int t) {
			Follow(p, 50f, -20f, 0.08f);
			if (t % 90 == 30 && Mine) Spawn<DreamSnack>(Projectile.Center, new Vector2(Main.rand.NextFloat(-3f, 3f), -5f));
		}
	}
}
