using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Lines;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Rimeheart;

namespace NotOriginal.Content.Items.Consumables
{
	public class FrigidLocket : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Rimeheart>();
		protected override bool ValidSpot(Player player) => Main.hardMode && player.ZoneSnow;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 2);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.IceBlock, 30)
				.AddIngredient(ItemID.HallowedBar, 5)
				.AddIngredient<RimeSplinter>(3)
				.AddCondition(ProgressionLines.Holding(ModContent.ItemType<DrownedHymnal>()))
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
