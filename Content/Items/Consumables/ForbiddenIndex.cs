using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Lines;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Archivist;

namespace NotOriginal.Content.Items.Consumables
{
	public class ForbiddenIndex : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Archivist>();
		protected override bool ValidSpot(Player player) => NPC.downedPlantBoss && player.ZoneDungeon;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 3);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.Book, 3)
				.AddIngredient(ItemID.Ectoplasm, 6)
				.AddIngredient<EchoCrystal>(5)
				.AddCondition(ProgressionLines.Holding(ModContent.ItemType<MiragePage>()))
				.AddTile(TileID.Bookcases)
				.Register();
		}
	}
}
