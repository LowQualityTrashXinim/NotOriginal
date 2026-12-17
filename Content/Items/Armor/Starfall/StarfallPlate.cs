using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Starfall
{
	[AutoloadEquip(EquipType.Body)]
	public class StarfallPlate : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 7);
			Item.rare = ItemRarityID.Yellow;
			Item.defense = 24;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Ranged) += 0.1f;
			player.ammoCost80 = true;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.StarlitPlume>(16)
				.AddIngredient(ItemID.BeetleHusk, 5)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
