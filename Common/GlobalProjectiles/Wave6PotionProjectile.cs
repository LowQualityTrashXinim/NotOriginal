using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>Homing and Lumina potions act on every projectile the player fires.</summary>
	public class Wave6PotionProjectile : GlobalProjectile
	{
		public override void AI(Projectile projectile) {
			if (!projectile.friendly || projectile.hostile || projectile.owner < 0 || projectile.owner >= Main.maxPlayers || projectile.npcProj) {
				return;
			}
			Player owner = Main.player[projectile.owner];
			if (!owner.active) {
				return;
			}
			Wave6Player w6 = owner.GetModPlayer<Wave6Player>();
			if (w6.lumina && projectile.damage > 0) {
				Lighting.AddLight(projectile.Center, 0.5f, 0.45f, 0.3f);
			}
			if (w6.homing && projectile.damage > 0 && !projectile.minion && !projectile.sentry && projectile.velocity.LengthSquared() > 4f
				&& (projectile.DamageType.CountsAsClass(DamageClass.Ranged) || projectile.DamageType.CountsAsClass(DamageClass.Magic))
				&& projectile.aiStyle != ProjAIStyleID.Boomerang && !Main.projPet[projectile.type]) {
				NPC t = TargetingHelper.ClosestTarget(projectile.Center, 300f);
				if (t != null) {
					float speed = projectile.velocity.Length();
					projectile.velocity = Vector2.Lerp(projectile.velocity, (t.Center - projectile.Center).SafeNormalize(Vector2.Zero) * speed, 0.03f);
				}
			}
		}
	}
}
