using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Every swing draws a rainbow arc that follows the blade (it hits everything it sweeps through), and fires 2 to 5 of the
	/// signature attacks of the swords that came after it, each picked at random.
	/// </summary>
	public class TheFirstBlade : ModItem
	{
		public override void SetDefaults() {
			Item.width = 72;
			Item.height = 72;
			Item.damage = 330;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 7f;
			Item.value = Item.sellPrice(gold: 30);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.3f;
			Item.shoot = ModContent.ProjectileType<FirstArc>();
			Item.shootSpeed = 12f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<FirstArc>(), damage, knockback, player.whoAmI,
				player.direction * player.gravDir, player.itemAnimationMax, player.GetAdjustedItemScale(Item));
			SoundEngine.PlaySound(SoundID.Item60 with { Volume = 0.6f, Pitch = 0.2f }, player.Center);
			int part = (int)(damage * 0.4f);
			int count = Main.rand.Next(2, 6);
			for (int n = 0; n < count; n++) {
				Vector2 v = velocity.RotatedByRandom(0.25f);
				switch (Main.rand.Next(5)) {
					case 0:
						for (int i = -1; i <= 1; i++) {
							SpawnMelee(source, player, position, v.RotatedBy(i * 0.15f) * 0.8f, ModContent.ProjectileType<ThornSeed>(), part / 2, knockback);
						}
						break;
					case 1:
						SpawnMelee(source, player, position, v, ModContent.ProjectileType<WaterWave>(), part, knockback);
						break;
					case 2:
						SpawnMelee(source, player, position, v * 1.2f, ModContent.ProjectileType<MirrorbreakerBlade>(), part, knockback);
						break;
					case 3:
						for (int i = -1; i <= 1; i++) {
							SpawnMelee(source, player, position, v.RotatedBy(i * 0.12f), ModContent.ProjectileType<SonicNote>(), part / 2, knockback);
						}
						break;
					default:
						FriendlyFallingStar.CallOn(source, Main.MouseWorld + new Vector2(Main.rand.NextFloat(-90f, 90f), 0f), part, player.whoAmI, DamageClass.Melee);
						break;
				}
			}
			return false;
		}

		private static void SpawnMelee(IEntitySource source, Player player, Vector2 pos, Vector2 vel, int type, int damage, float kb) {
			Projectile p = Projectile.NewProjectileDirect(source, pos, vel, type, damage, kb, player.whoAmI);
			p.DamageType = DamageClass.Melee;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.RainbowMk2, 0, 0, 100, Main.hslToRgb(Main.rand.NextFloat(), 0.8f, 0.75f), 1.1f).noGravity = true;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}

	/// <summary>
	/// The First Blade's swing arc. It follows the player and the blade's actual angle for the whole swing, remembers the angles it
	/// swept, and draws them as a fading rainbow crescent. ai[0] = direction, ai[1] = swing length, ai[2] = item scale.
	/// Hits everything inside the swept crescent once.
	/// </summary>
	public class FirstArc : ModProjectile
	{
		private const float Inner = 40f;
		private readonly List<float> swept = new();

		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ownerHitCheck = true;
			Projectile.timeLeft = 60;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private float Outer => 150f * Math.Max(1f, Projectile.ai[2]);

		/// <summary>The direction the blade points this tick (sword sprites point up-right; flipped when facing left).</summary>
		private static float BladeAngle(Player p) =>
			p.direction == 1 ? p.itemRotation - MathHelper.PiOver4 : p.itemRotation + MathHelper.Pi + MathHelper.PiOver4;

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (Projectile.localAI[0]++ == 0) {
				Projectile.timeLeft = (int)Math.Max(8, Projectile.ai[1]) + 10;
			}
			Projectile.Center = owner.MountedCenter;
			if (owner.itemAnimation > 0 && !owner.dead) {
				swept.Add(BladeAngle(owner));
				if (swept.Count > 24) {
					swept.RemoveAt(0);
				}
			}
			else if (swept.Count > 0 && Main.GameUpdateCount % 2 == 0) {
				swept.RemoveAt(0);
			}
			if (swept.Count > 0) {
				Vector2 tip = Projectile.Center + swept[^1].ToRotationVector2() * Outer;
				Dust.NewDustPerfect(tip, DustID.RainbowMk2, Main.rand.NextVector2Circular(2f, 2f), 100, Main.hslToRgb(Main.rand.NextFloat(), 0.8f, 0.8f), 1.2f).noGravity = true;
				Lighting.AddLight(tip, 0.6f, 0.6f, 0.7f);
			}
		}

		public override bool? CanDamage() => swept.Count > 1 && Main.player[Projectile.owner].itemAnimation > 0 ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			int from = Math.Max(0, swept.Count - 6);
			for (int i = from; i < swept.Count; i++) {
				Vector2 d = swept[i].ToRotationVector2();
				if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + d * Inner, Projectile.Center + d * Outer, 26f, ref point)) {
					return true;
				}
			}
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDustPerfect(target.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(5f, 5f), 100, Main.hslToRgb(Main.rand.NextFloat(), 0.8f, 0.8f), 1.3f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			if (swept.Count < 2) {
				return false;
			}
			float hue = Main.GlobalTimeWrappedHourly * 0.6f;
			for (int i = 1; i < swept.Count; i++) {
				float age = i / (float)(swept.Count - 1);
				float a0 = swept[i - 1];
				float a1 = swept[i];
				float diff = MathHelper.WrapAngle(a1 - a0);
				for (int k = 0; k < 8; k++) {
					float a = a0 + diff * k / 8f;
					Vector2 d = a.ToRotationVector2();
					Color c = Main.hslToRgb((hue + age * 0.5f + k * 0.01f) % 1f, 0.85f, 0.65f) * (age * 0.8f);
					c.A = 0;
					W5.DrawLine(Projectile.Center + d * Inner, Projectile.Center + d * Outer, c, 4f);
					W5.DrawLine(Projectile.Center + d * (Outer - 14f), Projectile.Center + d * Outer, new Color(255, 255, 255, 0) * age, 3f);
				}
			}
			return false;
		}
	}
}
