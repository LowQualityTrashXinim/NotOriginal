using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor.Resonant
{
	[AutoloadEquip(EquipType.Body)]
	public class ResonantChestplate : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 4);
			Item.rare = ItemRarityID.Pink;
			Item.defense = 18;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.07f;
			player.GetCritChance(DamageClass.Generic) += 5f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EchoCrystal>(16)
				.AddIngredient(ItemID.HallowedBar, 14)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
