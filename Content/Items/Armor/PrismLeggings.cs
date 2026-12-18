using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Legs)]
	public class PrismLeggings : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 2);
			Item.rare = ItemRarityID.LightRed;
			Item.defense = 9;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Summon) += 0.06f;
			player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.1f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<PrismShard>(12)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
