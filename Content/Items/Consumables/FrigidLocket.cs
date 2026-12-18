using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.NPCs.Rimeheart;

namespace NotOriginal.Content.Items.Consumables
{
	public class FrigidLocket : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Rimeheart>();
		protected override bool ValidSpot(Player player) => Main.hardMode && player.ZoneSnow;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 2);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.IceBlock, 30)
				.AddIngredient(ItemID.HallowedBar, 5)
				.AddIngredient(ItemID.SoulofLight, 3)
				.AddIngredient(ItemID.SoulofNight, 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
