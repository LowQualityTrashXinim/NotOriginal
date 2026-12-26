using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>Drinking a healing potion heals 40 life over 8s.</summary>
	public class HoneyedHeart : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 25f);
		}

		public override void OnDrink(Player p) {
			Kit.Mend(p, 40f, 8f);
		}

		public override void ModifyPotion(Player p, ref int heal) {
			heal = (int)(heal * 1.1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ShadowScale, 6).AddIngredient(ItemID.Obsidian, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TissueSample, 6).AddIngredient(ItemID.Obsidian, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
