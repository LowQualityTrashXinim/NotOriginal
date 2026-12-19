using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Lanternkeeper;

namespace NotOriginal.Content.Items.Consumables
{
	public class UnlitLantern : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Lanternkeeper>();
		protected override bool ValidSpot(Player player) => (NPC.downedBoss2) && !Main.dayTime && player.ZoneOverworldHeight;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Green;
		}

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.IronBar, 6).AddIngredient(ItemID.Glass, 5).AddIngredient<WispCinder>(3).AddIngredient(ItemID.Torch, 5)
				.AddTile(TileID.Anvils).Register();
		}
	}
}
