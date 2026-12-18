using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.NPCs.Clockwork;

namespace NotOriginal.Content.Items.Consumables
{
	public class WindingKey : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<ClockworkTick>();
		protected override bool ValidSpot(Player player) => (NPC.downedMechBoss1 || NPC.downedMechBoss2 || NPC.downedMechBoss3) && !Main.dayTime;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Pink;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 6).AddIngredient(ItemID.Cog, 15).AddIngredient(ItemID.Wire, 20).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
