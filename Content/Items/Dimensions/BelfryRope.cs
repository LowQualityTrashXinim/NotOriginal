using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Dimensions;

namespace NotOriginal.Content.Items.Dimensions
{
	/// <summary>Cinderbell's.</summary>
	public class BelfryRope : DimensionKey
	{
		protected override string To => nameof(Belfry);
		protected override void Open() => SubworldSystem.Enter<Belfry>();
		protected override bool InTime => NPC.downedBoss3;
		protected override bool InPlace(Player player) => player.ZoneUnderworldHeight;
		protected override SoundStyle Sound => SoundID.Item35;
		protected override int Rarity => ItemRarityID.Orange;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 5).AddIngredient(ItemID.Rope, 50).AddIngredient(ItemID.Obsidian, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
