using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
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
			CreateRecipe().AddIngredient<BurrowTuft>(3).AddIngredient(ItemID.Worm).AddIngredient(ItemID.DirtBlock, 25).AddTile(TileID.WorkBenches).Register();
		}
	}
}
