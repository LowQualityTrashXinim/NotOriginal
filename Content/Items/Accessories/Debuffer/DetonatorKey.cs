using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>Every 8s, detonates all afflictions within 30 tiles, dealing 80% of their remaining damage at once.</summary>
	public class DetonatorKey : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 8f, () => Kit.DetonateAll(p, 30f, 0.8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DarkShard).AddIngredient(ItemID.CursedFlame, 10).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.DarkShard).AddIngredient(ItemID.Ichor, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
