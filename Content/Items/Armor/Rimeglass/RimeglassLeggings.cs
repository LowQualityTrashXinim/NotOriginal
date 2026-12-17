using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Rimeglass
{
	[AutoloadEquip(EquipType.Legs)]
	public class RimeglassLeggings : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 4);
			Item.rare = ItemRarityID.Pink;
			Item.defense = 11;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Magic) += 0.07f;
			player.moveSpeed += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.RimeShard>(12)
				.AddIngredient(ItemID.HallowedBar, 8)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
