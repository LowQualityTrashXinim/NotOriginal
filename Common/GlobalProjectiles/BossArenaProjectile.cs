using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;

namespace NotOriginal.Common.GlobalProjectiles
{
	public class BossArenaProjectile : GlobalProjectile
	{
		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (projectile.hostile && source is EntitySource_Parent { Entity: NPC npc } && npc.TryGetGlobalNPC(out BossArena arena) && arena.enraged) {
				projectile.damage = (int)(projectile.damage * 1.5f);
			}
		}
	}
}
