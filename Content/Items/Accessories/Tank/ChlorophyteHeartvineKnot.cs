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
	/// <summary>Getting hit roots non-boss enemies within 10 tiles for 2s and inflicts 3 Toxin on every enemy within 10 tiles (CD: 5s).</summary>
	public class ChlorophyteHeartvineKnot : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
			Kit.Give(p, Stat.Regen, 2f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 5f)) { Kit.Root(p, 10f, 2f); Kit.Miasma(p, 10f, Affliction.Toxin, 3, 4); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.SpectreBar, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
