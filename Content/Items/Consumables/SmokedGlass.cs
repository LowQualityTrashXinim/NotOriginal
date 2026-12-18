using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.NPCs.Penumbra;

namespace NotOriginal.Content.Items.Consumables
{
	public class SmokedGlass : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<Penumbra>();
		protected override bool ValidSpot(Player player) => NPC.downedAncientCultist && !Main.dayTime;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Cyan;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Glass, 20).AddIngredient(ItemID.SoulofNight, 10).AddIngredient(ItemID.Ectoplasm, 5).AddIngredient(ItemID.FragmentNebula, 2)
				.AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
