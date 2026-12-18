using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class SporeweaveHood : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<SporeweaveRobe>() && legs.type == ModContent.ItemType<SporeweavePants>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().sporeweaveSet = true;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(silver: 60);
			Item.rare = ItemRarityID.Green;
			Item.defense = 3;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Magic) += 0.06f;
			player.statManaMax2 += 20;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<GlowcapFiber>(8)
				.AddIngredient(ItemID.Silk, 6)
				.AddTile(TileID.Loom)
				.Register();
		}
	}
}
