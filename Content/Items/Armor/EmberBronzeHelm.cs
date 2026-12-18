using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class EmberBronzeHelm : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<EmberBronzeMail>() && legs.type == ModContent.ItemType<EmberBronzeGreaves>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().emberBronzeSet = true;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Orange;
			Item.defense = 5;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Melee) += 0.05f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EmberBronze>(10)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
