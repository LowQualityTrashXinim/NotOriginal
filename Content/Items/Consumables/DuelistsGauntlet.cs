using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.SerMirrin;

namespace NotOriginal.Content.Items.Consumables
{
	public class DuelistsGauntlet : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<SerMirrin>();
		protected override bool ValidSpot(Player player) => Main.hardMode && (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight);

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.LightRed;
		}

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.IronBar, 10).AddIngredient(ItemID.SoulofLight, 4).AddIngredient(ItemID.SoulofNight, 4)
				.AddIngredient<EchoCrystal>(2).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
