using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Lines;
using NotOriginal.Content.NPCs.DuneSovereign;

namespace NotOriginal.Content.Items.Consumables
{
	public class CartoucheOfKings : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<DuneSovereign>();
		protected override bool ValidSpot(Player player) => NPC.downedGolemBoss && Main.dayTime && (player.ZoneDesert || player.ZoneUndergroundDesert);

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Yellow;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LihzahrdPowerCell).AddIngredient(ItemID.SandBlock, 30).AddIngredient(ItemID.GoldBar, 5).AddCondition(ProgressionLines.Holding(ModContent.ItemType<AnnotatedIndex>())).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.LihzahrdPowerCell).AddIngredient(ItemID.SandBlock, 30).AddIngredient(ItemID.PlatinumBar, 5).AddCondition(ProgressionLines.Holding(ModContent.ItemType<AnnotatedIndex>())).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
