using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Scrivener
{
	[AutoloadEquip(EquipType.Body)]
	public class ScrivenerRobe : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Yellow;
			Item.defense = 18;
		}

		public override void UpdateEquip(Player player) {
			player.maxMinions += 1;
			player.GetDamage(DamageClass.Summon) += 0.1f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.ArchiveFragment>(16)
				.AddIngredient(ItemID.Ectoplasm, 6)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
