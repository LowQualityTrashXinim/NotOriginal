using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Scrivener
{
	[AutoloadEquip(EquipType.Legs)]
	public class ScrivenerLeggings : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Yellow;
			Item.defense = 12;
		}

		public override void UpdateEquip(Player player) {
			player.maxMinions += 1;
			player.whipRangeMultiplier += 0.15f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.ArchiveFragment>(12)
				.AddIngredient(ItemID.Ectoplasm, 5)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
