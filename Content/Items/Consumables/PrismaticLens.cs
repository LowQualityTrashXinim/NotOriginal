using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Refractor;

namespace NotOriginal.Content.Items.Consumables
{
	public class PrismaticLens : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Refractor>();
		protected override bool ValidSpot(Player player) => Main.hardMode && player.ZoneHallow;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<PrismMote>(3)
				.AddIngredient(ItemID.PixieDust, 10)
				.AddIngredient(ItemID.Glass, 10)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
