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
	/// <summary>Killing an enemy inflicts 2 Toxin on every enemy within 7 tiles.</summary>
	public class RatTailKnot : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.15f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 7f, Affliction.Toxin, 2, 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddIngredient(ItemID.Cobweb, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
