using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Dimensions;

namespace NotOriginal.Content.Items.Dimensions
{
	/// <summary>Penumbra's.</summary>
	public class DarkroomLantern : DimensionKey
	{
		protected override string To => nameof(Totality);
		protected override void Open() => SubworldSystem.Enter<Totality>();
		protected override bool InTime => NPC.downedAncientCultist;
		protected override bool InPlace(Player player) => !Main.dayTime;
		protected override int Rarity => ItemRarityID.Cyan;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Glass, 20).AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.ChlorophyteBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
