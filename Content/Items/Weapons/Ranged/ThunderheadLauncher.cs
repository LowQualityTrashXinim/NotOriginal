using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class ThunderheadLauncher : ModItem
	{
		public override void SetDefaults() {
			Item.width = 56;
			Item.height = 26;
			Item.damage = 40;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 40;
			Item.useAnimation = 40;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item61;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<StormCloud>();
			Item.shootSpeed = 12f;
		}

		// Right-click conducts the storm: every cloud you have out strikes the enemy nearest the cursor at once, then dissipates.
		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) => player.altFunctionUse == 2 ? player.ownedProjectileCounts[Item.shoot] > 0 : player.ownedProjectileCounts[Item.shoot] < 2;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				NPC n = TargetingHelper.ClosestTarget(Main.MouseWorld, 500f);
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == type && p.owner == player.whoAmI) {
						if (n != null) {
							W5.Beam(source, p.Center, n.Center, damage * 3, player.whoAmI, W5Style.Electric, DamageClass.Ranged, 16);
						}
						p.Kill();
					}
				}
				SoundEngine.PlaySound(SoundID.Thunder with { Volume = 0.6f }, Main.MouseWorld);
				return false;
			}
			Vector2 target = Main.MouseWorld + new Vector2(0, -180f);
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, target.X, target.Y);
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(10).AddIngredient(ItemID.SoulofFlight, 10).AddIngredient(ItemID.HallowedBar, 8)
				.AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Thunderhead Launcher cloud: drifts to (ai[0], ai[1]), then rains lightning.</summary>
	public class StormCloud : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 30;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override void AI() {
			Vector2 target = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			Vector2 to = target - Projectile.Center;
			if (to.Length() > 12f && Projectile.localAI[0] == 0f) {
				Projectile.velocity = to.SafeNormalize(Vector2.Zero) * 12f;
			}
			else {
				Projectile.localAI[0] = 1f;
				Projectile.velocity *= 0.8f;
				Projectile.localAI[1]++;
				if (Projectile.localAI[1] % 10 == 0 && Projectile.owner == Main.myPlayer) {
					Vector2 from = Projectile.Bottom + new Vector2(Main.rand.NextFloat(-26f, 26f), -4f);
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, new Vector2(0, 16f), ModContent.ProjectileType<LightningBolt>(),
						Projectile.damage, 2f, Projectile.owner);
				}
				if (Projectile.localAI[1] >= 180) {
					Projectile.Kill();
				}
			}
			Projectile.Opacity = Projectile.timeLeft < 20 ? Projectile.timeLeft / 20f : 0.9f;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(150, 150, 170), 0.5f) * Projectile.Opacity;
	}

	public class LightningBolt : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 50;
			Projectile.extraUpdates = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.8f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 0, 0, 100, default, 0.7f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
