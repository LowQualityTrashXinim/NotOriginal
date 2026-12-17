using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.Tidecaller
{
	[AutoloadEquip(EquipType.Body)]
	public class TidecallerBreastplate : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 2);
			Item.rare = ItemRarityID.LightRed;
			Item.defense = 16;
		}

		public override void UpdateEquip(Player player) {
			player.GetAttackSpeed(DamageClass.Melee) += 0.07f;
			player.GetCritChance(DamageClass.Melee) += 4f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.SirenScale>(16)
				.AddIngredient(ItemID.Coral, 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
