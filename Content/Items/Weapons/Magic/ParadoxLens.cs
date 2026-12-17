using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class ParadoxLens : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.damage = 120;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 14;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 4f;
			Item.value = Item.sellPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item72;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ParadoxOrb>();
			Item.shootSpeed = 13f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 12)
				.AddIngredient(ItemID.FragmentNebula, 10)
				.AddIngredient<EchoCrystal>(10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
