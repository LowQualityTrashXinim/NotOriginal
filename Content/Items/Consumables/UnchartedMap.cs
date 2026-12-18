using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.NPCs.Cartographer;

namespace NotOriginal.Content.Items.Consumables
{
	public class UnchartedMap : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Cartographer>();
		protected override bool ValidSpot(Player player) => NPC.downedTowers;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Red;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 3).AddIngredient(ItemID.FragmentVortex, 3).AddIngredient(ItemID.FragmentNebula, 3)
				.AddIngredient(ItemID.FragmentStardust, 3).AddIngredient(ItemID.Book).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
