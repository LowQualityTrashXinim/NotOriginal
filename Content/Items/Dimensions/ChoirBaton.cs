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
	/// <summary>The Cantor's.</summary>
	public class ChoirBaton : DimensionKey
	{
		protected override string To => nameof(DrownedChoir);
		protected override void Open() => SubworldSystem.Enter<DrownedChoir>();
		protected override bool InTime => Main.hardMode;
		protected override bool InPlace(Player player) => player.ZoneBeach;
		protected override SoundStyle Sound => SoundID.Item26;
		protected override int Rarity => ItemRarityID.LightRed;

		public override void AddRecipes() {
			foreach (int bar in new[] { ItemID.CobaltBar, ItemID.PalladiumBar }) {
				CreateRecipe().AddIngredient(bar, 5).AddIngredient(ItemID.Coral, 5).AddIngredient(ItemID.Seashell, 3)
					.AddCondition(ProgressionLines.Holding(ModContent.ItemType<EmberTuningFork>())).AddTile(TileID.Anvils).Register();
			}
		}
	}
}
