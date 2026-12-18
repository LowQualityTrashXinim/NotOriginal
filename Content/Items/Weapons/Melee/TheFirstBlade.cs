using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Each swing fires the signature projectile of a random earlier sword in the mod.</summary>
	public class TheFirstBlade : ModItem
	{
		public override void SetDefaults() {
			Item.width = 72;
			Item.height = 72;
			Item.damage = 330;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 16;
			Item.useAnimation = 16;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 7f;
			Item.value = Item.sellPrice(gold: 30);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.3f;
			Item.shoot = ModContent.ProjectileType<ThornSeed>();
			Item.shootSpeed = 12f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			int part = (int)(damage * 0.5f);
			switch (Main.rand.Next(5)) {
				case 0:
					for (int i = -1; i <= 1; i++) {
						SpawnMelee(source, player, position, velocity.RotatedBy(i * 0.15f) * 0.8f, ModContent.ProjectileType<ThornSeed>(), part, knockback);
					}
					break;
				case 1:
					SpawnMelee(source, player, position, velocity, ModContent.ProjectileType<WaterWave>(), part, knockback);
					break;
				case 2:
					SpawnMelee(source, player, position, velocity * 1.2f, ModContent.ProjectileType<MirrorbreakerBlade>(), part, knockback);
					break;
				case 3:
					for (int i = -2; i <= 2; i++) {
						SpawnMelee(source, player, position, velocity.RotatedBy(i * 0.12f), ModContent.ProjectileType<SonicNote>(), part / 2, knockback);
					}
					break;
				default:
					for (int i = 0; i < 3; i++) {
						FriendlyFallingStar.CallOn(source, Main.MouseWorld + new Vector2(Main.rand.NextFloat(-60f, 60f), 0f), part, player.whoAmI, DamageClass.Melee);
					}
					break;
			}
			return false;
		}

		private static void SpawnMelee(IEntitySource source, Player player, Vector2 pos, Vector2 vel, int type, int damage, float kb) {
			Projectile p = Projectile.NewProjectileDirect(source, pos, vel, type, damage, kb, player.whoAmI);
			p.DamageType = DamageClass.Melee;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}
}
