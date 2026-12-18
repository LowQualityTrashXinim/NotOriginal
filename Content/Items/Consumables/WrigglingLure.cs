using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.NPCs.Burrowmother;

namespace NotOriginal.Content.Items.Consumables
{
	public class WrigglingLure : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Burrowmother>();
		protected override bool ValidSpot(Player player) => NPC.downedSlimeKing && (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight);

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Blue;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Worm, 3).AddIngredient(ItemID.DirtBlock, 25).AddRecipeGroup(RecipeGroupID.IronBar, 3).AddTile(TileID.WorkBenches).Register();
		}
	}
}
