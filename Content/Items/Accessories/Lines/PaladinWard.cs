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
	/// <summary>Paladin Ward, made from the Bonebound Ward: everything it does, stronger, and more.</summary>
	public class PaladinWard : BoneboundWard
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
		}

		public override bool Dodge(Player p, Player.HurtInfo info) {
			if (Kit.Block(p, 20f)) { Kit.Nova(p, Kit.Thorn(p, 3, 1.2f, W5Style.Light), 9f); return true; }
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BoneboundWard>().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.TitaniumBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<BoneboundWard>().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.AdamantiteBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
