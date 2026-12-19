using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>
	/// Remembers which item a friendly projectile came from (passed down to projectiles it spawns, so minion shots
	/// count too) and applies that item's faction bonus.
	/// </summary>
	public class FactionGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public int sourceItem;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is IEntitySource_WithStatsFromItem withItem) {
				sourceItem = withItem.Item.type;
			}
			else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out FactionGlobalProjectile g)) {
				sourceItem = g.sourceItem;
			}
		}

		public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
			if (sourceItem > 0) {
				modifiers.SourceDamage *= FactionSystem.Multiplier(sourceItem, target);
			}
		}
	}
}
