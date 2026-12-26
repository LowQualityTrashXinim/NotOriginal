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
	/// <summary>Killing an enemy gives you +10% Potency for 5s.</summary>
	public class NecroticLedger : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.3f);
			Kit.Give(p, Stat.Potency, 0.12f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Boost(p, Stat.Potency, 0.1f, 5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.ShroomiteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
