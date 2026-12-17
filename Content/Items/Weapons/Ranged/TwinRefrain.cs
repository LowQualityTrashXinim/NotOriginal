using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class TwinRefrain : ModItem
	{
		public override void SetDefaults() {
			Item.width = 50;
			Item.height = 24;
			Item.damage = 36;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 14;
			Item.useAnimation = 14;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 11f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 muzzle = velocity.SafeNormalize(Vector2.UnitX) * 40f;
			if (Collision.CanHit(position, 0, 0, position + muzzle, 0, 0)) {
				position += muzzle;
			}
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
			Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.12f) * 0.85f, ModContent.ProjectileType<EchoBullet>(), (int)(damage * 0.6f), knockback * 0.5f, player.whoAmI);
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EchoCrystal>(12)
				.AddIngredient(ItemID.HallowedBar, 10)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
