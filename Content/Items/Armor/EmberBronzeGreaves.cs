using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Legs)]
	public class EmberBronzeGreaves : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Orange;
			Item.defense = 5;
		}

		public override void UpdateEquip(Player player) {
			player.GetCritChance(DamageClass.Melee) += 4f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EmberBronze>(12)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
