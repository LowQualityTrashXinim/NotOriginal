using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class PrimordialHelm : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<PrimordialPlate>() && legs.type == ModContent.ItemType<PrimordialGreaves>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().primordialSet = true;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 20);
			Item.rare = ItemRarityID.Purple;
			Item.defense = 26;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.14f;
			player.GetCritChance(DamageClass.Generic) += 8f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<OriginFragment>(10)
				.AddIngredient(ItemID.LunarBar, 6)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
