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

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>Remembers which item a projectile came from, so its hits can use that item's Resonance.</summary>
	public class ResonanceGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public int sourceItem;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_ItemUse use && use.Item != null) {
				sourceItem = use.Item.type;
			}
			else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out ResonanceGlobalProjectile g)) {
				sourceItem = g.sourceItem;
			}
		}
	}
}
