using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class MirrorglassPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<MirrorglassBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(235, 240, 255), new Color(190, 200, 230), new Color(255, 170, 220) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.CrystalShard).AddIngredient<SirenScale>().AddTile(TileID.Bottles).Register();
		}
	}

	public class MirrorglassBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.mirrorglass = true;
	}
}
