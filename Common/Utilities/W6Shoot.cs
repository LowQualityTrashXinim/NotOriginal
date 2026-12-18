using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Utilities
{
	/// <summary>Spawning helpers and per-player state for wave 6 weapons.</summary>
	public static class W6Shoot
	{
		public static Projectile Bolt(IEntitySource source, Vector2 pos, Vector2 vel, int damage, float kb, int owner, int color, int behaviour = 0, int split = 0, bool shard = false) {
			return Projectile.NewProjectileDirect(source, pos, vel, shard ? ModContent.ProjectileType<FShard>() : ModContent.ProjectileType<FOrb>(), damage, kb, owner, color, behaviour, split);
		}
	}
}
