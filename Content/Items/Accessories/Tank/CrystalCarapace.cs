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
	/// <summary>Getting hit bursts into 8 light rays 14 tiles long, dealing (20 + 120% of your defense) damage each (CD: 2s).</summary>
	public class CrystalCarapace : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Star(p, Kit.Thorn(p, 3, 0.8f, W5Style.Light), 8, 14f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.CobaltBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.PalladiumBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
