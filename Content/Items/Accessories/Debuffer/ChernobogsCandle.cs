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
	/// <summary>Every 2s, inflicts 3 Burn on every enemy within 14 tiles.</summary>
	public class ChernobogsCandle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.02f * Math.Min(10, Kit.Afflicted(p, 40f)));
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Miasma(p, 14f, Affliction.Burn, 3, 4));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.VialofVenom, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
