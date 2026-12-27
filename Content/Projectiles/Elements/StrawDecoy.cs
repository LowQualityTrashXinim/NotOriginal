using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Redribbon Recurve: a straw figure that holds ordinary enemies back, then goes up in flames.</summary>
	public class StrawDecoy : Familiar
	{
		protected override int Life => 480;
		protected override Way Way => Way.Stay;
		protected override int Every => 0;

		protected override void Tick(Player p, int t) {
			foreach (NPC n in Near(Projectile.Center, 5f)) if (!n.boss && n.knockBackResist > 0f) n.velocity *= 0.9f;
			if (t == 479) Blast(6f, 2.2f, 8f);
		}
	}
}
