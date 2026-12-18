using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class TidecallerHelm : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<TidecallerBreastplate>() && legs.type == ModContent.ItemType<TidecallerGreaves>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().tidecallerSet = true;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 2);
			Item.rare = ItemRarityID.LightRed;
			Item.defense = 12;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Melee) += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<SirenScale>(10)
				.AddIngredient(ItemID.Coral, 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
