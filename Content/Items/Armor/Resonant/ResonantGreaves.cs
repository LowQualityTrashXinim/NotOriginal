using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor.Resonant
{
	[AutoloadEquip(EquipType.Legs)]
	public class ResonantGreaves : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 4);
			Item.rare = ItemRarityID.Pink;
			Item.defense = 13;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.06f;
			player.moveSpeed += 0.06f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EchoCrystal>(12)
				.AddIngredient(ItemID.HallowedBar, 10)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
