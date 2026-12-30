using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Dimensions;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Items.Lines;

namespace NotOriginal.Content.Items.Dimensions
{
	/// <summary>The Archivist's.</summary>
	public class LibraryCard : DimensionKey
	{
		protected override string To => nameof(EndlessArchive);
		protected override void Open() => SubworldSystem.Enter<EndlessArchive>();
		protected override bool InTime => NPC.downedPlantBoss;
		protected override bool InPlace(Player player) => player.ZoneDungeon;
		protected override int Rarity => ItemRarityID.Yellow;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Book, 5).AddIngredient(ItemID.ChlorophyteBar, 5).AddCondition(ProgressionLines.Holding(ModContent.ItemType<MiragePage>())).AddTile(TileID.Bookcases).Register();
		}
	}
}
