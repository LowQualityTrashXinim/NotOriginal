using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.Templates
{
	/// <summary>Shared ground sentry: falls to rest and never deals contact damage.</summary>
	public abstract class W5GroundSentry : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
			Projectile.friendly = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) => false;

		protected void Settle() {
			Projectile.velocity.X = 0f;
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 10f);
		}

		protected NPC SentryTarget(float range) {
			Player owner = Main.player[Projectile.owner];
			if (owner.HasMinionAttackTargetNPC) {
				NPC npc = Main.npc[owner.MinionAttackTargetNPC];
				if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, Projectile.Center) < range) {
					return npc;
				}
			}
			return TargetingHelper.ClosestTarget(Projectile.Center, range, true);
		}
	}
}
