using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Starfall
{
	[AutoloadEquip(EquipType.Legs)]
	public class StarfallGreaves : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 7);
			Item.rare = ItemRarityID.Yellow;
			Item.defense = 17;
		}

		public override void UpdateEquip(Player player) {
			player.GetCritChance(DamageClass.Ranged) += 8f;
			player.moveSpeed += 0.12f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.StarlitPlume>(12)
				.AddIngredient(ItemID.BeetleHusk, 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
