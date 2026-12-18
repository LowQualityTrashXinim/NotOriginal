using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.Templates
{
	/// <summary>Shared floating sentry: stays where it was placed and calls <see cref="Fire"/> at the nearest enemy every <see cref="Rate"/> ticks.</summary>
	public abstract class W6AirSentry : ModProjectile
	{
		protected abstract int Rate { get; }
		protected virtual float Range => 600f;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 30;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
		}

		public override bool? CanDamage() => false;

		protected abstract void Fire(NPC target);

		protected virtual void Idle() { }

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.ai[0]++;
			Player owner = Main.player[Projectile.owner];
			NPC target = null;
			if (owner.HasMinionAttackTargetNPC && Vector2.Distance(Main.npc[owner.MinionAttackTargetNPC].Center, Projectile.Center) < Range) {
				target = Main.npc[owner.MinionAttackTargetNPC];
			}
			target ??= TargetingHelper.ClosestTarget(Projectile.Center, Range, true);
			if (target != null && Projectile.ai[0] >= Rate) {
				Projectile.ai[0] = 0;
				if (Projectile.owner == Main.myPlayer) {
					Fire(target);
				}
			}
			Idle();
			Projectile.position.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + Projectile.whoAmI) * 0.2f;
		}
	}
}
