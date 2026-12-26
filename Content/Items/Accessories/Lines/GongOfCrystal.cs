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
	/// <summary>Gong of Crystal, made from the Gong of Brimstone: everything it does, stronger, and more.</summary>
	public class GongOfCrystal : GongOfBrimstone
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 1, 5f, () => Kit.Nova(p, Kit.Thorn(p, 3, 0.7f, W5Style.Music), 10f));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Nova(p, Kit.Thorn(p, 3, 1.2f, W5Style.Light), 10f, 7f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GongOfBrimstone>().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.MythrilBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<GongOfBrimstone>().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.OrichalcumBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
