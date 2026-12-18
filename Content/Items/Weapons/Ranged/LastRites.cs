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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Bullets become holy shards that split on impact. Every seventh shot is a bell of light that tolls three times.</summary>
	public class LastRites : W5Gun
	{
		public override void SetDefaults() => Gun(330, 14, AmmoID.Bullet, 14f, ItemRarityID.Purple, Item.sellPrice(gold: 40), SoundID.Item92, 64, 28);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.riteCount >= 7) {
				w.riteCount = 0;
				Projectile.NewProjectile(source, position, velocity * 0.5f, ModContent.ProjectileType<RiteBell>(), damage, knockback, player.whoAmI);
				return false;
			}
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<RiteShard>(), damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Last Rites shard: splits into three smaller shards when it hits something.</summary>
	public class RiteShard : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.extraUpdates = 1;
		}

		/// <summary>ai[0] = 1 for the split children (no further split, shorter life).</summary>
		public override void OnSpawn(IEntitySource source) {
			if (Projectile.ai[0] == 1) {
				Projectile.scale = 0.7f;
				Projectile.timeLeft = 40;
			}
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.9f, 0.85f, 0.6f);
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[0] == 1 || Projectile.owner != Main.myPlayer || timeLeft == 0) {
				return;
			}
			for (int i = -1; i <= 1; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.oldVelocity.RotatedBy(i * 0.4f) * 0.6f, Type,
					Projectile.damage / 2, 0f, Projectile.owner, 1);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 250, 220, 150), 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>Last Rites' seventh shot: a slow bell of light that tolls three times (a widening ring each toll), then shatters.</summary>
	public class RiteBell : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 28;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 100;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity *= 0.95f;
			Projectile.rotation = (float)Math.Sin(Projectile.timeLeft * 0.2f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 1f, 0.95f, 0.75f);
			if (Projectile.timeLeft % 30 == 0 && Projectile.timeLeft < 100) {
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.5f }, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					float radius = 90f + (100 - Projectile.timeLeft) * 1.2f;
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, radius, Projectile.damage, 3f, Projectile.owner, W5Style.Light, DamageClass.Ranged);
				}
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 10; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (i * MathHelper.TwoPi / 10).ToRotationVector2() * 11f,
					ModContent.ProjectileType<RiteShard>(), Projectile.damage / 2, 0f, Projectile.owner, 1);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, new Color(255, 245, 200));
			return false;
		}
	}
}
