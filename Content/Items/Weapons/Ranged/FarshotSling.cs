using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Ammo;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Sling that fires Stone Pebbles. The stone gains 10% damage per 8 tiles flown (max +100%), see <see cref="FarshotStone"/>.</summary>
	public class FarshotSling : ModItem
	{
		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 24;
			Item.damage = 11;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.UseSound = SoundID.Item19;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<FarshotStone>();
			Item.useAmmo = ModContent.ItemType<StonePebble>();
			Item.shootSpeed = 13f;
			Item.rare = ItemRarityID.White;
			Item.value = Item.sellPrice(silver: 15);
		}

		public override Vector2? HoldoutOffset() => new Vector2(-2f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.Wood, 10).AddIngredient(ItemID.Cobweb, 8).AddTile(TileID.WorkBenches).Register();
		}
	}
}
