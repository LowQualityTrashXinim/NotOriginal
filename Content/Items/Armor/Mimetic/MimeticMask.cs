using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor.Mimetic
{
	[AutoloadEquip(EquipType.Head)]
	public class MimeticMask : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<MimeticPlate>() && legs.type == ModContent.ItemType<MimeticGreaves>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().mimeticSet = true;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 12);
			Item.rare = ItemRarityID.Purple;
			Item.defense = 23;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.12f;
			player.GetCritChance(DamageClass.Generic) += 10f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<MirrorEssence>(10)
				.AddIngredient(ItemID.LunarBar, 8)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
