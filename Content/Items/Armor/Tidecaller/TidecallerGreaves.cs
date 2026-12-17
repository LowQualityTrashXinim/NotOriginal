using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Tidecaller
{
	[AutoloadEquip(EquipType.Legs)]
	public class TidecallerGreaves : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 2);
			Item.rare = ItemRarityID.LightRed;
			Item.defense = 11;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Melee) += 0.05f;
			player.moveSpeed += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.SirenScale>(12)
				.AddIngredient(ItemID.Coral, 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
