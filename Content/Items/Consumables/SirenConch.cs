using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Lines;
using NotOriginal.Content.NPCs.Cantor;

namespace NotOriginal.Content.Items.Consumables
{
	public class SirenConch : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<CantorOfTheDeep>();
		protected override bool ValidSpot(Player player) => Main.hardMode && player.ZoneBeach;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.Coral, 5)
				.AddIngredient(ItemID.Seashell, 3)
				.AddIngredient(ItemID.SoulofLight, 4)
				.AddIngredient(ItemID.SoulofNight, 4)
				.AddCondition(ProgressionLines.Holding(ModContent.ItemType<EmberTuningFork>()))
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
