using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Heartbloom;

namespace NotOriginal.Content.Items.Consumables
{
	public class WitheredBloom : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Heartbloom>();
		protected override bool ValidSpot(Player player) => NPC.downedPlantBoss && player.ZoneJungle && (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight);

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Lime;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 6).AddIngredient<WitheredPetal>(3).AddIngredient(ItemID.LifeFruit).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
