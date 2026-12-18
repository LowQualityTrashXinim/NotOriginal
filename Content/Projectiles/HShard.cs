using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>A pointed shard that faces its direction of travel. Same ai[] as <see cref="HOrb"/>.</summary>
	public class HShard : HOrb
	{
		public override void AI() {
			base.AI();
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}
}
