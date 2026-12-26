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
	/// <summary>Every 2s, inflicts 2 Burn on every enemy within 12 tiles.</summary>
	public class CursedFlameCenser : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Miasma(p, 12f, Affliction.Burn, 2, 3));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LivingFireBlock, 15).AddIngredient(ItemID.SpiderFang, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
