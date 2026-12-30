using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Dimensions;

namespace NotOriginal.Content.Items.Dimensions
{
	/// <summary>The Mirage Matriarch's.</summary>
	public class MirageDoorknob : DimensionKey
	{
		protected override string To => nameof(MirageHall);
		protected override void Open() => SubworldSystem.Enter<MirageHall>();
		protected override bool InTime => NPC.downedBoss2;
		protected override bool InPlace(Player player) => player.ZoneDesert || player.ZoneUndergroundDesert;
		protected override int Rarity => ItemRarityID.Green;

		public override void AddRecipes() {
			foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
				CreateRecipe().AddIngredient(bar, 5).AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.Glass, 10).AddTile(TileID.Anvils).Register();
			}
		}
	}
}
