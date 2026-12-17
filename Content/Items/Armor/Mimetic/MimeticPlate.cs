using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor.Mimetic
{
	[AutoloadEquip(EquipType.Body)]
	public class MimeticPlate : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 12);
			Item.rare = ItemRarityID.Purple;
			Item.defense = 33;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.12f;
			player.GetCritChance(DamageClass.Generic) += 10f;
			player.endurance += 0.05f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<MirrorEssence>(16)
				.AddIngredient(ItemID.LunarBar, 14)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
