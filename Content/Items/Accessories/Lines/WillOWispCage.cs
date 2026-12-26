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
	/// <summary>Will-o'-Wisp Cage, made from the Wisps in a Cage: everything it does, stronger, and more.</summary>
	public class WillOWispCage : WispsInACage
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Speed, 0.06f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 5f, () => Kit.Spirits(p, Kit.Power(p, 3, 0.6f, W5Style.Lunar), 2, 5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispsInACage>().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
