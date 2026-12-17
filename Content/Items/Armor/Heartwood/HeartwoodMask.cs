using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor.Heartwood
{
	[AutoloadEquip(EquipType.Head)]
	public class HeartwoodMask : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<HeartwoodTunic>() && legs.type == ModContent.ItemType<HeartwoodLeggings>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().heartwoodSet = true;
			player.thorns += 0.4f;
			player.lifeRegen += 2;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.defense = 2;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.03f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.Heartwood>(8)
				.AddRecipeGroup(RecipeGroupID.Wood, 10)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
