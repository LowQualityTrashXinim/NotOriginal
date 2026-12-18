using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Herald;

namespace NotOriginal.Content.Items.Consumables
{
	public class HeraldsBeacon : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<StarfallHerald>();
		protected override bool ValidSpot(Player player) => NPC.downedGolemBoss && player.ZoneSkyHeight;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 4);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.FallenStar, 15)
				.AddIngredient<EchoCrystal>(10)
				.AddIngredient(ItemID.BeetleHusk, 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
