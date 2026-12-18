using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Content.Items.Weapons;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class Barkbow : ModItem
	{
		public override void SetDefaults() {
			Item.width = 18;
			Item.height = 40;
			Item.damage = 11;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1.5f;
			Item.value = Item.sellPrice(silver: 50);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 8.5f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.WoodenArrowFriendly) {
				type = ModContent.ProjectileType<SplinterArrow>();
			}
		}

		/// <summary>Every fifth shot is a heavy log arrow: double damage, pierces, and bursts into six splinters.</summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.barkShots % 5 != 0) {
				return true;
			}
			Projectile log = Projectile.NewProjectileDirect(source, position, velocity * 1.1f, ModContent.ProjectileType<SplinterArrow>(), damage * 2, knockback * 2f, player.whoAmI);
			log.scale = 1.5f;
			log.penetrate = 3;
			SoundEngine.PlaySound(SoundID.Item5 with { Pitch = -0.4f }, position);
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-2f, 0f);

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Heartwood>(14)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
