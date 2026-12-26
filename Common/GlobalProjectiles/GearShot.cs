using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>
	/// Marks projectiles made by effects (accessories, runes, relics, empowerments: anything from GetSource_Misc) and what
	/// those projectiles spawn, so their hits don't count as yours for <see cref="Templates.IGear"/>. Also carries the
	/// affliction an effect's projectile leaves on what it hits.
	/// </summary>
	public class GearShot : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public bool proc;
		public Taint taint;
		public int tier;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_Misc) proc = true;
			else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out GearShot s)) {
				proc = s.proc;
				taint = s.taint;
				tier = s.tier;
			}
		}

		// Many small hits would be eaten by defense, so playstyle attacks pierce some of it.
		public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
			if (proc && tier > 0) modifiers.ArmorPenetration += 5 * tier;
		}

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
			if (taint.Count > 0 && projectile.owner == Main.myPlayer) Kit.Afflict(Main.player[projectile.owner], target, taint.Kind, taint.Count, tier);
		}
	}
}
