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
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Up to two gears at once. Gears that pass close to each other arc sparks between them.
	/// Right-click detonates every gear you have out into a spray of cog shrapnel.
	/// </summary>
	public class Gearsaw : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 30;
			Item.damage = 60;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item23;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<GearsawProj>();
			Item.shootSpeed = 15f;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				return player.ownedProjectileCounts[Item.shoot] > 0;
			}
			return player.ownedProjectileCounts[Item.shoot] < 2;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse != 2) {
				return true;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI) {
					for (int i = 0; i < 6; i++) {
						Projectile.NewProjectile(source, p.Center, (i * MathHelper.TwoPi / 6 + Main.rand.NextFloat(0.3f)).ToRotationVector2() * 9f,
							ModContent.ProjectileType<CogShrapnel>(), damage / 2, 2f, player.whoAmI);
					}
					W5.Burst(source, p.Center, 70f, damage, 4f, player.whoAmI, W5Style.Brass, DamageClass.Melee);
					p.Kill();
				}
			}
			SoundEngine.PlaySound(SoundID.Item14, player.Center);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Gearsaw: a thrown gear that grinds through enemies and comes back.</summary>
	public class GearsawProj : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenBoomerang);
			AIType = ProjectileID.WoodenBoomerang;
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 8;
		}

		public override void PostAI() {
			Projectile.rotation += 0.4f;
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Copper, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}
	}
}
