using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class StarfallVisor : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<StarfallPlate>() && legs.type == ModContent.ItemType<StarfallGreaves>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<ArmorSetPlayer>().starfallSet = true;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 20;
			Item.value = Item.sellPrice(gold: 7);
			Item.rare = ItemRarityID.Yellow;
			Item.defense = 16;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Ranged) += 0.12f;
			player.GetCritChance(DamageClass.Ranged) += 6f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<StarlitPlume>(10)
				.AddIngredient(ItemID.BeetleHusk, 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
