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
	/// <summary>Every 14 tiles you move, inflicts 2 Shock on every enemy within 9 tiles.</summary>
	public class StaticSockDoll : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 14f)) Kit.Miasma(p, 9f, Affliction.Shock, 2, 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Topaz, 6).AddIngredient(ItemID.Lens, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
