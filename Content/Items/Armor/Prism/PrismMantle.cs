using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Prism
{
	[AutoloadEquip(EquipType.Body)]
	public class PrismMantle : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 2);
			Item.rare = ItemRarityID.LightRed;
			Item.defense = 13;
		}

		public override void UpdateEquip(Player player) {
			player.maxMinions += 1;
			player.GetDamage(DamageClass.Summon) += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.PrismShard>(16)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
