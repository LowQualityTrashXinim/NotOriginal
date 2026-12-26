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
	/// <summary>Killing an enemy bursts the enemy with spore, dealing 25 damage within 6 tiles, inflicting 3 Rot.</summary>
	public class GraverotCandle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.08f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Blast(p, target, Kit.Power(p, 2, 0.9f, W5Style.Spore, Affliction.Rot, 3), 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.JungleSpores, 8).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.JungleSpores, 8).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
