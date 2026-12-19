using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Lines;
using NotOriginal.Content.NPCs.VerdantColossus;

namespace NotOriginal.Content.Items.Consumables
{
	public class MossyEffigy : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<VerdantColossus>();
		protected override bool ValidSpot(Player player) => NPC.downedBoss3 && player.ZoneJungle;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Orange;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.JungleSpores, 10).AddIngredient(ItemID.Stinger, 5).AddIngredient(ItemID.RichMahogany, 20).AddCondition(ProgressionLines.Holding(ModContent.ItemType<SporeHeart>())).AddTile(TileID.Anvils).Register();
		}
	}
}
