using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Dimensions;

namespace NotOriginal.Content.Items.Dimensions
{
	/// <summary>The Cartographer's.</summary>
	public class BlankMap : DimensionKey
	{
		protected override string To => nameof(BlankPage);
		protected override void Open() => SubworldSystem.Enter<BlankPage>();
		protected override bool InTime => NPC.downedTowers;
		protected override int Rarity => ItemRarityID.Red;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 2).AddIngredient(ItemID.FragmentVortex, 2).AddIngredient(ItemID.FragmentNebula, 2)
				.AddIngredient(ItemID.FragmentStardust, 2).AddIngredient(ItemID.Book).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
