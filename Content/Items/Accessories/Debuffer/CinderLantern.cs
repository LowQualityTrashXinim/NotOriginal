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
	/// <summary>Every 2.5s, inflicts 2 Burn on every enemy within 10 tiles.</summary>
	public class CinderLantern : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			if (Kit.Night(p)) Kit.Give(p, Stat.Potency, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.5f, () => Kit.Miasma(p, 10f, Affliction.Burn, 2, 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.VilePowder, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.ViciousPowder, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
