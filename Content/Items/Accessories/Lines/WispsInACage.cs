using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Wisps in a Cage, made from the Wisp in a Cage: everything it does, stronger, and more.</summary>
	public class WispsInACage : WispInACage
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Speed, 0.04f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 5.5f, () => Kit.Spirits(p, Kit.Power(p, 2, 0.45f, W5Style.Lunar), 2, 4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispInACage>().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.Wire, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
