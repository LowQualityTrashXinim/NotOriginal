using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class ScrivenerHood : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<ScrivenerRobe>() && legs.type == ModContent.ItemType<ScrivenerLeggings>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().scrivenerSet = true;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Yellow;
			Item.defense = 6;
		}

		public override void UpdateEquip(Player player) {
			player.maxMinions += 1;
			player.GetDamage(DamageClass.Summon) += 0.1f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<ArchiveFragment>(10)
				.AddIngredient(ItemID.Ectoplasm, 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
