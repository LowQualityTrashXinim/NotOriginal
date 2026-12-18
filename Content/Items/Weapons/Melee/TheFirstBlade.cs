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
using Terraria.GameContent;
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
	/// The First Blade's swing crescent, drawn like the Terra Blade and True Excalibur swings: one crescent sprite that pivots on
	/// the hand (where the sword is held), is as long as the blade, follows the blade's real angle and trails behind its edge.
	/// It hits everything the blade has swept through in the last few ticks, once. Fades out when the swing ends.
	/// </summary>
	public class FirstArc : ModProjectile
	{
		private const float Span = 1.9f;   // how far (radians) the crescent trails behind the blade
		private float lastAngle;
		private float fade = 1f;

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

		/// <summary>Where the blade points: sword sprites point up-right and are mirrored when the player faces left.</summary>
		private static float BladeAngle(Player p) =>
			p.direction == 1 ? p.itemRotation - MathHelper.PiOver4 : p.itemRotation + MathHelper.Pi + MathHelper.PiOver4;

		private float BladeLength(Player p) {
			Main.instance.LoadItem(p.HeldItem.type);
			return TextureAssets.Item[p.HeldItem.type].Value.Size().Length() * p.GetAdjustedItemScale(p.HeldItem) * 0.95f;
		}

		private bool Swinging(Player p) => p.itemAnimation > 0 && !p.dead && p.HeldItem.type == ModContent.ItemType<TheFirstBlade>();

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (Swinging(owner)) {
				Projectile.Center = owner.itemLocation;
				lastAngle = BladeAngle(owner);
				Projectile.timeLeft = 8;
				fade = 1f;
				Vector2 tip = Projectile.Center + lastAngle.ToRotationVector2() * BladeLength(owner);
				Lighting.AddLight(tip, 0.5f, 0.5f, 0.6f);
				if (Main.rand.NextBool(2)) {
					Dust.NewDustPerfect(tip, DustID.RainbowMk2, Main.rand.NextVector2Circular(1.5f, 1.5f), 100, Main.hslToRgb(Main.rand.NextFloat(), 0.8f, 0.8f), 1f).noGravity = true;
				}
			}
			else {
				fade = Projectile.timeLeft / 8f;
			}
		}

		public override bool? CanDamage() => Swinging(Main.player[Projectile.owner]) ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Player owner = Main.player[Projectile.owner];
			float len = BladeLength(owner);
			float point = 0f;
			int back = -owner.direction * (int)owner.gravDir;
			for (int k = 0; k <= 4; k++) {
				Vector2 d = (lastAngle + back * Span * 0.6f * k / 4f).ToRotationVector2();
				if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + d * 20f, Projectile.Center + d * len, 24f, ref point)) {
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
			Player owner = Main.player[Projectile.owner];
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			float scale = BladeLength(owner) / 78f;
			// Facing right the swing turns clockwise, so the crescent trails at smaller angles (as drawn); facing left it's mirrored.
			SpriteEffects flip = owner.direction * owner.gravDir < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
			Color tint = Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.5f % 1f, 0.75f, 0.7f) * 0.85f * fade;
			tint.A = 0;
			Main.EntitySpriteDraw(tex, pos, null, tint, lastAngle, tex.Size() / 2f, scale, flip, 0);
			Main.EntitySpriteDraw(tex, pos, null, new Color(255, 255, 255, 0) * 0.45f * fade, lastAngle, tex.Size() / 2f, scale * 0.97f, flip, 0);
			return false;
		}
	}
}
