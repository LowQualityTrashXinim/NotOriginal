using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor.Heartwood
{
	[AutoloadEquip(EquipType.Legs)]
	public class HeartwoodLeggings : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.defense = 2;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.03f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.Heartwood>(10)
				.AddRecipeGroup(RecipeGroupID.Wood, 12)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
