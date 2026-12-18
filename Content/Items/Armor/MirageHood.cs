using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class MirageHood : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<MirageWraps>() && legs.type == ModContent.ItemType<MirageSandals>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().mirageSet = true;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(silver: 80);
			Item.rare = ItemRarityID.Green;
			Item.defense = 4;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Ranged) += 0.06f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<MirageSilk>(8)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
