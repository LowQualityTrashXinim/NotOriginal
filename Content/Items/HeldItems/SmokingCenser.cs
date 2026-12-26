using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: inflicts 4 Burn on every enemy within 12 tiles.</summary>
	public class SmokingCenser : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 12f, Affliction.Burn, 4, 1);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Miasma(p, 8f, Affliction.Burn, 1, 1));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.Lens, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
