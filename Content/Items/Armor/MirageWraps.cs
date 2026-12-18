using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Body)]
	public class MirageWraps : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(silver: 80);
			Item.rare = ItemRarityID.Green;
			Item.defense = 5;
		}

		public override void UpdateEquip(Player player) {
			player.GetCritChance(DamageClass.Ranged) += 5f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<MirageSilk>(12)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
