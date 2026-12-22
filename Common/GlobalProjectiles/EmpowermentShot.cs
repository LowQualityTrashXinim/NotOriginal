using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>
	/// Marks projectiles made by Empowerments (so their hits don't set off more Empowerment attacks), and lets weapon
	/// projectiles bounce off walls once with Rubber Rounds.
	/// </summary>
	public class EmpowermentShot : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public bool fromEmpowerment, bounced;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source?.Context == "Empowerment") {
				fromEmpowerment = true;
			}
			else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out EmpowermentShot s)) {
				fromEmpowerment = s.fromEmpowerment;
			}
		}

		public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
			if (bounced || fromEmpowerment || !projectile.friendly || projectile.minion || projectile.sentry || projectile.owner < 0 || projectile.owner >= Main.maxPlayers
				|| projectile.aiStyle == Terraria.ID.ProjAIStyleID.Spear || !Main.player[projectile.owner].GetModPlayer<EmpowermentPlayer>().Has<Content.Items.Empowerments.Tier2.RubberRounds>()) {
				return true;
			}
			bounced = true;
			if (projectile.velocity.X != oldVelocity.X) projectile.velocity.X = -oldVelocity.X;
			if (projectile.velocity.Y != oldVelocity.Y) projectile.velocity.Y = -oldVelocity.Y;
			projectile.damage = (int)(projectile.damage * 1.15f);
			return false;
		}
	}
}
