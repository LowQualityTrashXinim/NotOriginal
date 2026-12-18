using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class Encore : ModItem
	{
		private int shotCount;

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 54;
			Item.damage = 85;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 14f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			shotCount++;
			if (shotCount >= 4) {
				shotCount = 0;
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Item105 with { Volume = 0.6f }, player.Center);
				for (int i = -2; i <= 2; i++) {
					Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.18f) * 0.8f, ModContent.ProjectileType<EchoArrow>(),
						(int)(damage * 0.6f), knockback * 0.5f, player.whoAmI);
				}
			}
			return true; // the normal arrow fires too
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 12)
				.AddIngredient(ItemID.FragmentVortex, 10)
				.AddIngredient<SirenScale>(10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
