using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Primordial
{
	[AutoloadEquip(EquipType.Body)]
	public class PrimordialPlate : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 20);
			Item.rare = ItemRarityID.Purple;
			Item.defense = 38;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.14f;
			player.GetCritChance(DamageClass.Generic) += 8f;
			player.endurance += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.OriginFragment>(16)
				.AddIngredient(ItemID.LunarBar, 10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
