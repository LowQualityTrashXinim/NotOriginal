using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Rimeglass
{
	[AutoloadEquip(EquipType.Body)]
	public class RimeglassRobe : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 4);
			Item.rare = ItemRarityID.Pink;
			Item.defense = 16;
		}

		public override void UpdateEquip(Player player) {
			player.GetCritChance(DamageClass.Magic) += 8f;
			player.manaCost -= 0.1f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.RimeShard>(16)
				.AddIngredient(ItemID.HallowedBar, 10)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
