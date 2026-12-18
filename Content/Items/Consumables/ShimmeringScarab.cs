using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.NPCs.Matriarch;

namespace NotOriginal.Content.Items.Consumables
{
	public class ShimmeringScarab : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<MirageMatriarch>();
		protected override bool ValidSpot(Player player) => NPC.downedBoss2 && player.ZoneDesert;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 30);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.AntlionMandible, 3)
				.AddIngredient(ItemID.SandBlock, 25)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
