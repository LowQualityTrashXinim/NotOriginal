using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.NPCs.Gloomcap;

namespace NotOriginal.Content.Items.Consumables
{
	public class LuminousSporeBulb : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<GloomcapSovereign>();
		protected override bool ValidSpot(Player player) => NPC.downedBoss1 && player.ZoneGlowshroom;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 10);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.GlowingMushroom, 15)
				.AddIngredient(ItemID.Lens, 2)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
