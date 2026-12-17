using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Sporeweave
{
	[AutoloadEquip(EquipType.Body)]
	public class SporeweaveRobe : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(silver: 60);
			Item.rare = ItemRarityID.Green;
			Item.defense = 4;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Magic) += 0.06f;
			player.manaCost -= 0.06f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.GlowcapFiber>(12)
				.AddIngredient(ItemID.Silk, 10)
				.AddTile(TileID.Loom)
				.Register();
		}
	}
}
