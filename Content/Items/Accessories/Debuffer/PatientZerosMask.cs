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
	/// <summary>Killing an enemy spreads 100% of its afflictions to enemies within 18 tiles.</summary>
	public class PatientZerosMask : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Stacks, 2f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 18f, 1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
