using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Tycoon's Abacus: a screen of jade. Hostile shots that touch it are gone.</summary>
	public class JadeScreen : Familiar
	{
		protected override int Life => 900;
		protected override Way Way => Way.Stay;
		protected override int Every => 0;
		protected override int Size => 80;

		protected override bool Bob => false;

		protected override void Tick(Player p, int t) {
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (!o.hostile || o.damage <= 0 || o.width > 60 || !o.Hitbox.Intersects(Projectile.Hitbox)) continue;
				for (int i = 0; i < 5; i++) Dust.NewDustPerfect(o.Center, Terraria.ID.DustID.GoldFlame, Main.rand.NextVector2Circular(2f, 2f)).noGravity = true;
				o.Kill();
			}
		}
	}
}
