using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>Ricochet Potion: your ranged projectiles bounce off tiles once.</summary>
	public class RicochetGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;
		private bool bounced;

		public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
			if (bounced || !projectile.friendly || projectile.minion || projectile.sentry || projectile.owner < 0 || projectile.owner >= Main.maxPlayers
				|| !projectile.DamageType.CountsAsClass(DamageClass.Ranged)) {
				return true;
			}
			Player owner = Main.player[projectile.owner];
			if (!owner.active || !owner.GetModPlayer<PotionPlayer>().ricochet) {
				return true;
			}
			bounced = true;
			if (projectile.velocity.X != oldVelocity.X) {
				projectile.velocity.X = -oldVelocity.X;
			}
			if (projectile.velocity.Y != oldVelocity.Y) {
				projectile.velocity.Y = -oldVelocity.Y;
			}
			SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.4f }, projectile.Center);
			return false;
		}
	}
}
