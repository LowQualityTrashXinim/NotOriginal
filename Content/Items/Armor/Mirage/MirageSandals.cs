using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Mirage
{
	[AutoloadEquip(EquipType.Legs)]
	public class MirageSandals : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(silver: 80);
			Item.rare = ItemRarityID.Green;
			Item.defense = 4;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Ranged) += 0.04f;
			player.moveSpeed += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.MirageSilk>(10)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
