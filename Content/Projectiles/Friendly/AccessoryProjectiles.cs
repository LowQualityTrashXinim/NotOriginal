using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Seedling Pouch sapling. Shoots seeds at nearby enemies and withers when its owner walks away.</summary>
	public class SaplingTurret : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 28;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = true;
			Projectile.timeLeft = 2;
			Projectile.netImportant = true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			bool keep = owner.active && !owner.dead && owner.GetModPlayer<AccessoryPlayer>().seedlingPouch
				&& Vector2.Distance(owner.Center, Projectile.Center) < 140f;
			if (keep) {
				Projectile.timeLeft = 2;
			}
			Projectile.velocity.X = 0f;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.4f, 8f);
			Projectile.ai[0]++;
			Projectile.scale = System.Math.Min(1f, Projectile.ai[0] / 20f);
			if (Projectile.ai[0] >= 40 && Projectile.owner == Main.myPlayer) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 500f, true);
				if (target != null) {
					Projectile.ai[0] = 20;
					Vector2 vel = (target.Center - Projectile.Top).SafeNormalize(Vector2.UnitX) * 10f;
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, vel, ModContent.ProjectileType<SproutSeed>(),
						Projectile.damage, 1f, Projectile.owner);
					p.DamageType = DamageClass.Generic;
					SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.4f }, Projectile.Center);
				}
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Grass);
			}
		}
	}

	/// <summary>Mycelial Locket spore: hunts the nearest enemy.</summary>
	public class SeekerSpore : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/SporeBullet";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 10) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
				if (target != null) {
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.08f);
				}
			}
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.4f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}

	/// <summary>Frostbite Spurs patch: chills enemies that walk through it. Deals no damage.</summary>
	public class FrostPatch : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 10;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Projectile.timeLeft < 30 ? Projectile.timeLeft / 30f : 0.85f;
			if (Projectile.owner == Main.myPlayer && Projectile.timeLeft % 10 == 0) {
				Rectangle area = Projectile.Hitbox;
				area.Inflate(4, 12);
				foreach (NPC npc in Main.ActiveNPCs) {
					if (!npc.friendly && npc.Hitbox.Intersects(area)) {
						npc.AddBuff(ModContent.BuffType<Chilled>(), 120);
					}
				}
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f) * Projectile.Opacity;
	}

	/// <summary>Comet Tail stardust: hits each enemy it touches once, then fades.</summary>
	public class CometDust : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity *= 0.9f;
			Projectile.Opacity = Projectile.timeLeft / 30f;
			Projectile.rotation += 0.15f;
			Lighting.AddLight(Projectile.Center, 0.4f * Projectile.Opacity, 0.35f * Projectile.Opacity, 0.15f * Projectile.Opacity);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}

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
