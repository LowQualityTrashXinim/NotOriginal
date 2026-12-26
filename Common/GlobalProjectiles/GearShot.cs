using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>
	/// Marks projectiles made by effects (accessories, runes, relics, empowerments: anything from GetSource_Misc) and what
	/// those projectiles spawn, so their hits don't count as yours for <see cref="Templates.GearAccessory"/>.
	/// </summary>
	public class GearShot : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public bool proc;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_Misc) proc = true;
			else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out GearShot s)) proc = s.proc;
		}
	}
}
