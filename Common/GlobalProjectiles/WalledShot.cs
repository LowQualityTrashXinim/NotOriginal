using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.NPCs.Enemies;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>
	/// Everything a regular enemy or mini-boss shoots or places stops at walls: bolts break on them, and circles, rings
	/// and beams don't hurt anyone behind one. Bosses use the same projectiles and keep going through blocks.
	/// </summary>
	public class WalledShot : GlobalProjectile
	{
		bool walled;

		public override bool InstancePerEntity => true;

		public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
			lateInstantiation && entity.ModProjectile is HOrb or HShard or HZone or HRing or HBeam or HWave;

		public static bool Is(Projectile p) => p.TryGetGlobalProjectile(out WalledShot w) && w.walled;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_Parent { Entity: NPC { ModNPC: W6Enemy } }) Wall(projectile);
		}

		void Wall(Projectile projectile) {
			walled = true;
			if (projectile.ModProjectile is HOrb or HShard) projectile.tileCollide = true;
		}

		public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(walled);

		public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) {
			if (bitReader.ReadBit()) Wall(projectile);
		}

		// Beams are cut short at the wall and waves end there, so only the shapes with an area need the test.
		public override bool CanHitPlayer(Projectile projectile, Player target) =>
			!walled || projectile.ModProjectile is not (HZone or HRing) || Sight.Clear(projectile.Center, target.Hitbox);
	}
}
