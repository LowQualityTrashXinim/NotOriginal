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
	/// <summary>While standing still: +4 life regeneration per second.</summary>
	public class IronrootSeed : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Regen, 1f);
			if (Kit.Still(p)) Kit.Give(p, Stat.Regen, 4f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 6f)) Kit.Root(p, 8f, 1.5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.PixieDust, 10).AddIngredient(ItemID.MythrilBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.PixieDust, 10).AddIngredient(ItemID.OrichalcumBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.PixieDust, 10).AddIngredient(ItemID.MythrilBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.PixieDust, 10).AddIngredient(ItemID.OrichalcumBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
