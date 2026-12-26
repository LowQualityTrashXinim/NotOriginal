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
	/// <summary>Killing an enemy spreads 60% of its afflictions to enemies within 14 tiles and heals 3 life.</summary>
	public class FesteringSkull : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 14f, 0.6f); Kit.Heal(p, 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DarkShard).AddIngredient(ItemID.SpiderFang, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
