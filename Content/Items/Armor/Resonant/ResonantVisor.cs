using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor.Resonant
{
	[AutoloadEquip(EquipType.Head)]
	public class ResonantVisor : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<ResonantChestplate>() && legs.type == ModContent.ItemType<ResonantGreaves>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().resonantSet = true;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 4);
			Item.rare = ItemRarityID.Pink;
			Item.defense = 11;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.07f;
			player.GetCritChance(DamageClass.Generic) += 5f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EchoCrystal>(10)
				.AddIngredient(ItemID.HallowedBar, 8)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
