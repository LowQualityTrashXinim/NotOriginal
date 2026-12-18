using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.NPCs.Cinderbell;

namespace NotOriginal.Content.Items.Consumables
{
	public class TarnishedClapper : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Cinderbell>();
		protected override bool ValidSpot(Player player) => NPC.downedBoss3 && player.ZoneUnderworldHeight;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(silver: 50);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.HellstoneBar, 6)
				.AddIngredient(ItemID.Bone, 20)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
