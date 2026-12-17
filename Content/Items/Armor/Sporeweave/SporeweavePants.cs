using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Sporeweave
{
	[AutoloadEquip(EquipType.Legs)]
	public class SporeweavePants : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(silver: 60);
			Item.rare = ItemRarityID.Green;
			Item.defense = 3;
		}

		public override void UpdateEquip(Player player) {
			player.GetCritChance(DamageClass.Magic) += 5f;
			player.moveSpeed += 0.05f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.GlowcapFiber>(10)
				.AddIngredient(ItemID.Silk, 8)
				.AddTile(TileID.Loom)
				.Register();
		}
	}
}
