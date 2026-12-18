using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Original;

namespace NotOriginal.Content.Items.Consumables
{
	public class BlankPage : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<TheOriginal>();
		protected override bool ValidSpot(Player player) => DownedBossSystem.downedMimesis && !Main.dayTime;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Purple;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<MirrorEssence>(10)
				.AddIngredient<Heartwood>()
				.AddIngredient<GlowcapFiber>()
				.AddIngredient<MirageSilk>()
				.AddIngredient<EmberBronze>()
				.AddIngredient<SirenScale>()
				.AddIngredient<PrismShard>()
				.AddIngredient<RimeShard>()
				.AddIngredient<ArchiveFragment>()
				.AddIngredient<StarlitPlume>()
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
