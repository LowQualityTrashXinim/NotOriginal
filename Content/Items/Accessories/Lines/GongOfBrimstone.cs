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
	/// <summary>Gong of Brimstone, made from the Gong of Tin: everything it does, stronger, and more.</summary>
	public class GongOfBrimstone : GongOfTin
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Nova(p, Kit.Thorn(p, 2, 1f, W5Style.Fire), 8f, 7f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GongOfTin>().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.Bone, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
