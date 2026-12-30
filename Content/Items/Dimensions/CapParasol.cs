using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Dimensions;

namespace NotOriginal.Content.Items.Dimensions
{
	/// <summary>The Gloomcap Sovereign's.</summary>
	public class CapParasol : DimensionKey
	{
		protected override string To => nameof(Undercap);
		protected override void Open() => SubworldSystem.Enter<Undercap>();
		protected override bool InTime => NPC.downedBoss1;
		protected override bool InPlace(Player player) => player.ZoneGlowshroom;
		protected override SoundStyle Sound => SoundID.Item56;
		protected override int Rarity => ItemRarityID.Green;

		public override void AddRecipes() {
			foreach (int bar in new[] { ItemID.IronBar, ItemID.LeadBar }) {
				CreateRecipe().AddIngredient(bar, 5).AddIngredient(ItemID.GlowingMushroom, 20).AddTile(TileID.WorkBenches).Register();
			}
		}
	}
}
