using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Unwritten;

namespace NotOriginal.Content.Items.Consumables
{
	/// <summary>Built around the Note. Summons The Unwritten at night, after The Original.</summary>
	public class UnansweredPrayer : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<TheUnwritten>();
		protected override bool ValidSpot(Player player) => DownedBossSystem.downedOriginal && !Main.dayTime;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Purple;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Note>().AddIngredient<OriginFragment>(20).AddIngredient<MirrorEssence>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
