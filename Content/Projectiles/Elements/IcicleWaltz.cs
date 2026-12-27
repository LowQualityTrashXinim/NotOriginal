using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Frostbitten Saber: an icicle that circles you.</summary>
	public class IcicleWaltz : Familiar
	{
		protected override int Life => 480;
		protected override Way Way => Way.Orbit;
		protected override int Every => 0;
		protected override int Size => 30;

		protected override bool Contact => true;
		protected override bool Bob => false;
		/// <summary>Where on the circle it is.</summary>
		public float turn;

		protected override void Tick(Player p, int t) {
			float a = t * 0.1f + turn;
			Projectile.Center = p.Center + a.ToRotationVector2() * 70f;
			Projectile.rotation = a + MathHelper.PiOver2;
		}
	}
}
