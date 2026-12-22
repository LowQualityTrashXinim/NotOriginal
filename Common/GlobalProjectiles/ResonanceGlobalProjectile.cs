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
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>Remembers which item a projectile came from, so its hits can use that item's Resonance.</summary>
	public class ResonanceGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public int sourceItem;
		bool bounce;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_ItemUse use && use.Item != null) {
				sourceItem = use.Item.type;
				// Shots fired straight from the weapon (not their splits) get Gale, Pierce and Bounce.
				Player owner = projectile.owner >= 0 && projectile.owner < Main.maxPlayers ? Main.player[projectile.owner] : null;
				if (owner != null && projectile.friendly && !projectile.minion && !projectile.sentry && Resonance.Table.ContainsKey(sourceItem)) {
					if (Resonance.Active(owner, sourceItem, ResonancePerk.Gale)) {
						projectile.velocity *= 1.3f;
						projectile.damage = (int)(projectile.damage * 1.08f);
					}
					if (Resonance.Active(owner, sourceItem, ResonancePerk.Pierce) && projectile.penetrate > 0) {
						projectile.penetrate++;
						if (!projectile.usesLocalNPCImmunity && !projectile.usesIDStaticNPCImmunity) {
							projectile.usesLocalNPCImmunity = true;
							projectile.localNPCHitCooldown = 10;
						}
					}
					bounce = Resonance.Active(owner, sourceItem, ResonancePerk.Bounce);
				}
			}
			else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out ResonanceGlobalProjectile g)) {
				sourceItem = g.sourceItem;
			}
		}
	
		public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
			if (!bounce) {
				return true;
			}
			bounce = false;
			if (projectile.velocity.X != oldVelocity.X) projectile.velocity.X = -oldVelocity.X;
			if (projectile.velocity.Y != oldVelocity.Y) projectile.velocity.Y = -oldVelocity.Y;
			return false;
		}
	}
}
