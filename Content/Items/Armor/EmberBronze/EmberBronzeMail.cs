using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Armor.EmberBronze
{
	[AutoloadEquip(EquipType.Body)]
	public class EmberBronzeMail : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Orange;
			Item.defense = 6;
		}

		public override void UpdateEquip(Player player) {
			player.GetAttackSpeed(DamageClass.Melee) += 0.06f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.EmberBronze>(16)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
